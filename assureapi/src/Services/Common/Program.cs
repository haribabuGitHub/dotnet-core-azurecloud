namespace Claims.CommonAPI
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using System;
    using Steeltoe.Management.Endpoint;
    using Microsoft.Extensions.Logging;
    using Serilog;

    public class Program
    {
        public static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("loggingsettings.json")
                .Build();
            try
            {
                CreateHostBuilder(args, configuration).Build().Run();
            }
            catch (Exception)
            {
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration) =>
            Host.CreateDefaultBuilder(args).UseSerilog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>().UseConfiguration(configuration);
                }).ConfigureLogging((hostBuilderContext, logging) => { logging.ClearProviders(); })
            .AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();
    }
}