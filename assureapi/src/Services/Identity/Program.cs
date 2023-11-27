using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Steeltoe.Management.Endpoint;
using Microsoft.Extensions.Logging;
using Serilog;

namespace ClaimsAPI
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("loggingsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            CreateHostBuilder(args, configuration).Build().Run();
        }
        public static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration) =>
            Host.CreateDefaultBuilder(args)
            .UseSerilog()
            .UseDefaultServiceProvider((context, options) => { options.ValidateScopes = true; })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>().UseConfiguration(configuration);
                }).ConfigureLogging((hostBuilderContext, logging) => { logging.ClearProviders(); })
            .AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();
    }

}

  
