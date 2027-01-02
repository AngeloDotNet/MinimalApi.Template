using AppEngine.EFCore.UnitOfWork.Interfaces;
using Microsoft.Extensions.DependencyInjection;
#if (UseSample)
using AppEngine.EFCore.Repositories.Interfaces;
using MinimalApi.Template.DataAccessLayer.Products;
#endif

namespace MinimalApi.Template.Tests;

public class RepositoryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public void Unit_of_work_is_registered()
    {
        using var scope = factory.Services.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IUnitOfWork>());
    }
#if (UseSample)

    [Fact]
    public void Product_repository_is_registered()
    {
        using var scope = factory.Services.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IRepository<Product, int>>());
    }
#endif
}
