namespace Claims.Scheduler
{
    using Claims.Scheduler.Interfaces;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Serilog;
    using Steeltoe.Management.Endpoint;
    using Steeltoe.Management.Endpoint.Health;
    using Steeltoe.Management.Endpoint.Info;
    using Steeltoe.Management.Endpoint.Loggers;
    using Steeltoe.Management.Endpoint.Metrics;
    using System;

    /// <summary>
    /// 
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void  Main(string[] args)
        {
            try
            {
                CreateHostBuilder(args).Build().Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "The application failed to start.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args);
            host.UseWindowsService();

            host.ConfigureServices((hostContext, services) =>
                {
                    var config = hostContext.Configuration;
                    services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
                    services.ConfigureServices(config);
                    services.AddSingleton<IClaimsJob, ClaimsJob>();
                    services.AddHostedService<ClaimsJobsHostedService>();
                    services.AddHealthActuator(config);
                    services.AddInfoActuator(config);
                    services.AddLoggersActuator(config);
                    services.AddMetricsActuator(config);
                });

            host.ConfigureLogging(
                loggingBuilder =>
                {
                    var configuration = new ConfigurationBuilder()
                   .AddJsonFile("loggingsettings.json")
                   .Build();

                    var logger = new LoggerConfiguration()
                    .ReadFrom.Configuration(configuration)
                    .CreateLogger();
                    loggingBuilder.AddSerilog(logger, dispose: true);
                });

            return host;
        }
    }
}