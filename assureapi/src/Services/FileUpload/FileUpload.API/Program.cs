// <copyright file="Program.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace FileUpload.API
{
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Steeltoe.Management.Endpoint;

    /// <summary>
    /// Program Class.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Main Method.
        /// </summary>
        /// <param name="args">args array.</param>
        public static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("loggingsettings.json")
                .Build();
            CreateHostBuilder(args, configuration).Build().Run();
        }

        /// <summary>
        /// CreateHost Builder.
        /// </summary>
        /// <param name="args">args array.</param>
        /// <returns>return host.</returns>
        public static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration) =>
            Host.CreateDefaultBuilder(args)
               .UseDefaultServiceProvider((context, options) => { options.ValidateScopes = true; })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>().UseConfiguration(configuration);
                }).ConfigureLogging((hostBuilderContext, logging) => { logging.ClearProviders(); })
            .AddHealthActuator().AddInfoActuator().AddLoggersActuator().AddMetricsActuator();
    }
}
