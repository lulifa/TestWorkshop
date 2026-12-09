namespace TestWorkshop;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Async(c => c.File(
                "Logs/log-.txt", 
                rollingInterval: RollingInterval.Day, 
                retainedFileCountLimit: 120, 
                retainedFileTimeLimit: TimeSpan.FromDays(90), 
                fileSizeLimitBytes: 50 * 1024 * 1024, 
                rollOnFileSizeLimit: true
                ))
            .WriteTo.Async(c => c.Console())
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting TestWorkshop.HttpApi.Host.");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host
                .AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    loggerConfiguration
                    #if DEBUG
                        .MinimumLevel.Debug()
                    #else
                        .MinimumLevel.Warning()
                        .MinimumLevel.Override("TestWorkshop", LogEventLevel.Information)
                    #endif
                        .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                        .MinimumLevel.Override(
                            "Microsoft.AspNetCore.Hosting.Diagnostics",
                            LogEventLevel.Warning)
                        .MinimumLevel.Override(
                            "Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker",
                            LogEventLevel.Warning)
                        .MinimumLevel.Override(
                            "Microsoft.AspNetCore.Mvc.Infrastructure.ObjectResultExecutor",
                            LogEventLevel.Warning)
                        .MinimumLevel.Override(
                            "Microsoft.AspNetCore.Routing.EndpointMiddleware",
                            LogEventLevel.Warning)
                        .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                        .Enrich.FromLogContext()
                        .WriteTo.Async(c => c.File(
                            "Logs/log-.txt", 
                            rollingInterval: RollingInterval.Day, 
                            retainedFileCountLimit: 120, 
                            retainedFileTimeLimit: TimeSpan.FromDays(90), 
                            fileSizeLimitBytes: 50 * 1024 * 1024, 
                            rollOnFileSizeLimit: true
                            ))
                        .WriteTo.Async(c => c.Console());
                });
            await builder.AddApplicationAsync<TestWorkshopHttpApiHostModule>();
            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
