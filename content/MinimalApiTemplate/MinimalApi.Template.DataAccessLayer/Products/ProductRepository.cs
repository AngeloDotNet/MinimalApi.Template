using AppEngine.EFCore.Common;
using AppEngine.EFCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MinimalApi.Template.DataAccessLayer.Products;

public class ProductRepository(ApplicationDbContext dbContext) : Repository<Product, int, ApplicationDbContext>(dbContext)
{
    // Paging needs a stable order, otherwise rows can be repeated or skipped between pages.
    public override async Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var totalCount = await DbSet.CountAsync(cancellationToken);
        var items = await DbSet.OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Product>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
