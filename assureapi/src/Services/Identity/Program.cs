using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ClaimsAPI
{
    public class Program
    {
        //public static IConfigurationRoot Configuration { get; set; }
        public static void Main(string[] args)
        {
            //var builder = new ConfigurationBuilder()
            //    .SetBasePath(Directory.GetCurrentDirectory())
            //    .AddJsonFile("connectionString.json");
            //Configuration = builder.Build();

            CreateHostBuilder(args).Build()
                .Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    //.ConfigureSettings();
                });
    }

    //public static class SettingsinstallerExtensions
    //{
    //    public static IWebHostBuilder ConfigureSettings(this IWebHostBuilder builder)
    //    {
    //        return builder.ConfigureServices((context, services) =>
    //        {
    //            var config = context.Configuration;
    //            bool isCloudDeployed = config.GetValue<bool>("CloudDeployed");
    //            services.Configure<ConnectionStrings>(config.GetSection("ConnectionStrings"));
    //            services.AddSingleton<ConnectionStrings>(
    //                ctx => ctx.GetService<IOptions<ConnectionStrings>>().Value);
    //        });
    //    }
    //}
}