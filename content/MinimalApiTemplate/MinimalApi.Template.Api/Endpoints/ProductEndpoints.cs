using AppEngine.EFCore.Endpoints;
using AppEngine.EFCore.Repositories.Interfaces;
using MinimalApi.Template.BusinessLayer.Products;
using MinimalApi.Template.DataAccessLayer.Products;

namespace MinimalApi.Template.Api.Endpoints;

public class ProductEndpoints : IEndpointRouteHandlerBuilder
{
    private const int MaxPageSize = 100;

    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.NewVersionedApi("Products")
            .MapGroup("api/v{version:apiVersion}")
            .HasApiVersion(1.0);

        // Get all, get by id, create, update and delete come from AppEngine.EFCore.
        var products = api.MapCrudEndpoints<Product, int, ProductDto, CreateProductDto, UpdateProductDto>(
            routePrefix: "products",
            tags: "Products",
            validationGroupName: "Products",
            idSelector: product => product.Id,
            toReadDto: ToDto,
            toEntityFromCreate: dto => new Product { Name = dto.Name, Price = dto.Price },
            applyUpdate: (product, dto) =>
            {
                product.Name = dto.Name;
                product.Price = dto.Price;
            });

        products.MapGet("/paged", async (IRepository<Product, int> repository, CancellationToken cancellationToken, int page = 1, int pageSize = 20) =>
            {
                var result = await repository.GetPagedAsync(Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize), cancellationToken);

                return TypedResults.Ok(new ProductPage(result.Items.Select(ToDto).ToList(), result.PageNumber, result.PageSize, result.TotalCount));
            })
            .WithName("Products_GetPaged")
            .WithSummary("Gets one page of products.");
    }

    private static ProductDto ToDto(Product product) => new(product.Id, product.Name, product.Price);

    private sealed record ProductPage(IList<ProductDto> Items, int PageNumber, int PageSize, int TotalCount);
}
