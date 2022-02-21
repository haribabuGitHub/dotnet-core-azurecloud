namespace Claims.Scheduler
{
    using Claims.Scheduler.Interfaces;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Serilog;
    using Steeltoe.Management.Endpoint;
    using System;

    /// <summary>
    /// 
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// 
        /// </summary>
        public static IConfiguration Configuration;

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
                    services.AddHostedService<ClaimsJobsHostedService>();
                    services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
                    services.AddSingleton<IClaimsJob, ClaimsJob>();
                    services.AddConnectionServices(config);
                }).AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();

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