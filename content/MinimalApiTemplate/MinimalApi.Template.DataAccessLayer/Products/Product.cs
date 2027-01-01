using AppEngine.EFCore.Entities;

namespace MinimalApi.Template.DataAccessLayer.Products;

/// <summary>
/// Sample entity. Audit fields and soft delete are filled in by the AppEngine interceptors.
/// </summary>
public class Product : BaseSoftDelete<int>
{
    public required string Name { get; set; }
    public decimal Price { get; set; }
}
