using System.Net;
#if (UseJwt)
using System.Net.Http.Headers;
#endif
using System.Net.Http.Json;
using System.Text.Json;
#if (UseJwt)
using AppEngine.Auth.Interfaces;
#endif
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Template.DataAccessLayer;

namespace MinimalApi.Template.Tests;

/// <summary>
/// Integration tests against a real SQL Server. Set TEST_SQL_CONNECTION to run them, for example
/// "Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True". A temporary database is created and then deleted.
/// </summary>
public class ProductEndpointTests
{
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

#if (UseJwt)
    [Theory]
    [InlineData("GET", "/api/v1/products?pageNumber=1&pageSize=10")]
    [InlineData("GET", "/api/v1/products/1")]
    [InlineData("POST", "/api/v1/products")]
    [InlineData("PUT", "/api/v1/products/1")]
    [InlineData("DELETE", "/api/v1/products/1")]
    public async Task Anonymous_product_requests_are_rejected(string method, string url)
    {
        await using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), url);

        if (method is "POST" or "PUT")
        {
            request.Content = JsonContent.Create(new { name = "Keyboard", price = 49.90m });
        }

        using var response = await client.SendAsync(request, CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

#endif
    [Fact]
    public async Task Product_lifecycle()
    {
        var server = Environment.GetEnvironmentVariable("TEST_SQL_CONNECTION");
        Assert.SkipWhen(string.IsNullOrWhiteSpace(server), "TEST_SQL_CONNECTION is not set.");

        await using var factory = new ApiFactory().WithWebHostBuilder(builder => builder.UseSetting(
            "ConnectionStrings:SqlConnection", $"{server!.TrimEnd(';')};Initial Catalog=ProductTests_{Guid.NewGuid():N}"));

        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database;
        await database.MigrateAsync(CancellationToken);

        try
        {
            using var client = factory.CreateClient();
#if (UseJwt)
            var token = await scope.ServiceProvider.GetRequiredService<IJwtBearerService>().CreateTokenAsync("tester");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
#endif

            using var invalid = await client.PostAsJsonAsync("/api/v1/products", new { name = "", price = -1 }, CancellationToken);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

            using var created = await client.PostAsJsonAsync("/api/v1/products", new { name = "Keyboard", price = 49.90m }, CancellationToken);
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            var id = (await created.Content.ReadFromJsonAsync<JsonElement>(CancellationToken)).GetProperty("id").GetInt32();

            using var updated = await client.PutAsJsonAsync($"/api/v1/products/{id}", new { name = "Mouse", price = 19.90m }, CancellationToken);
            Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

            var page = await client.GetFromJsonAsync<JsonElement>("/api/v1/products?pageNumber=1&pageSize=10", CancellationToken);
            Assert.Equal("Mouse", Assert.Single(page.GetProperty("items").EnumerateArray()).GetProperty("name").GetString());

            using var tooLarge = await client.GetAsync("/api/v1/products?pageNumber=1&pageSize=101", CancellationToken);
            Assert.Equal(HttpStatusCode.BadRequest, tooLarge.StatusCode);

            using var deleted = await client.DeleteAsync($"/api/v1/products/{id}", CancellationToken);
            Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);

            using var missing = await client.GetAsync($"/api/v1/products/{id}", CancellationToken);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }
        finally
        {
            await database.EnsureDeletedAsync(CancellationToken);
        }
    }
}
