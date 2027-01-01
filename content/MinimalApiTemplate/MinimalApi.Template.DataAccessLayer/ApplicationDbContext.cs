using Microsoft.EntityFrameworkCore;
#if (UseSample)
using MinimalApi.Template.DataAccessLayer.Products;
#endif

namespace MinimalApi.Template.DataAccessLayer;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Picks up every IEntityTypeConfiguration<T> defined in this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
#if (UseSample)

    public DbSet<Product> Products => Set<Product>();
#endif
}
