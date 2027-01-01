using MinimalApi.Template.Api.Extensions;

namespace MinimalApi.Template.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        //builder.Configuration.AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true);

        builder.AddObservability();
        builder.AddPersistence();
        var appSettings = builder.AddApiServices();

        var app = builder.Build();

        app.UseApiPipeline(appSettings);
        app.Run();
    }
}
