using AppEngine.EFCore.Endpoints;
using MinimalApi.Template.BusinessLayer.Products;
using MinimalApi.Template.DataAccessLayer;
using MinimalApi.Template.DataAccessLayer.Products;

namespace MinimalApi.Template.Api.Endpoints;

public class ProductEndpoints : IEndpointRouteHandlerBuilder
{
    public static void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.NewVersionedApi("Products")
            .MapGroup("api/v{version:apiVersion}")
            .HasApiVersion(1.0);
#if (UseJwt)

        // Reads and writes both need a token: remove this line only for data that is meant to be public.
        api.RequireAuthorization();
#endif

        // Paged list, get by id, create, update and delete come from AppEngine.EFCore.
        api.MapCrudEndpoints<Product, int, ProductDto, CreateProductDto, UpdateProductDto, ApplicationDbContext>(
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
    }

    private static ProductDto ToDto(Product product) => new(product.Id, product.Name, product.Price);
}
