#if (UseSample)
using AppEngine.EFCore.DependencyInjection;
using AppEngine.EFCore.Interceptors;
#endif
#if (UseRepository)
#if (UseSample)
using AppEngine.EFCore.Repositories.DependencyInjection;
#endif
using AppEngine.EFCore.UnitOfWork.DependencyInjection;
#endif
using AppEngine.HealthChecks;
using EntityFramework.Exceptions.SqlServer;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Template.DataAccessLayer;
#if (UseRepository && UseSample)
using MinimalApi.Template.DataAccessLayer.Products;
#endif

namespace MinimalApi.Template.Api.Extensions;

internal static class PersistenceExtensions
{
    public static WebApplicationBuilder AddPersistence(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("SqlConnection")
            ?? throw new InvalidOperationException("Connection string 'SqlConnection' is not configured.");

#if (UseSample)
        builder.Services.AddInterceptors();

#endif
        builder.Services.AddDbContext<ApplicationDbContext>((services, options) =>
        {
            options.UseSqlServer(connectionString, sqlServer =>
            {
                sqlServer.CommandTimeout(60);
                sqlServer.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                sqlServer.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                sqlServer.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);

                // 150 = SQL Server 2019, 160 = SQL Server 2022, 170 = SQL Server 2025.
                sqlServer.UseCompatibilityLevel(160/*sql-compatibility-level*/);
            });

            if (builder.Environment.IsDevelopment())
            {
                options.EnableDetailedErrors();
                options.EnableSensitiveDataLogging();
            }

            options.UseExceptionProcessor();
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
#if (UseSample)
            options.AddInterceptors(
                services.GetRequiredService<SoftDeleteInterceptor>(),
                services.GetRequiredService<AuditSaveChangesInterceptor>());
#endif
        });

#if (UseRepository)
        // The repository never saves: call the unit of work (or the context) to persist the changes.
        builder.Services.AddUnitOfWork<ApplicationDbContext>();
#if (UseSample)

        // Only these names are accepted as sort order; the first one is the default.
        builder.Services.AddPersistence<Product, int, ApplicationDbContext>(sort => sort
            .Add("name", product => product.Name)
            .Add("price", product => product.Price));
#endif

#endif
        builder.Services.AddEngineHealthChecks(builder.Configuration)
            .AddEngineDatabaseCheck<ApplicationDbContext>();

        return builder;
    }
}
