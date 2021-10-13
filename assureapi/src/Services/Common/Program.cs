namespace Claims.CommonAPI
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Steeltoe.Management.Endpoint;

    public static class Program
    {
        public static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("loggingsettings.json")
                .Build();
                CreateHostBuilder(args, configuration).Build().Run();
        }
 
        public static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration) =>
            Host.CreateDefaultBuilder(args)
            .UseDefaultServiceProvider((context, options)=> { options.ValidateScopes = true; })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>().UseConfiguration(configuration);
                }).ConfigureLogging((hostBuilderContext, logging) => { logging.ClearProviders(); })
            .AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();
    }
}