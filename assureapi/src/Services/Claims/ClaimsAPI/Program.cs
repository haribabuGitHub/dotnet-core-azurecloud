namespace ClaimsAPI
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Steeltoe.Management.Endpoint;

    public static class Program
    {
        public static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration)
        {
            return Host.CreateDefaultBuilder(args)
                .UseDefaultServiceProvider((context, options) => { options.ValidateScopes = true; })
                .ConfigureLogging((hostBuilderContext, logging) => { logging.ClearProviders(); })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>().UseConfiguration(configuration);
                })
                .AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();
        }

        public static void Main(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .Build();

            CreateHostBuilder(args, configuration).Build().Run();
        }
    }
}