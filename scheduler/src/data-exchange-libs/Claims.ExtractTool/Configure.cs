using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Claims.ExtractTool.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Claims.ExtractTool
{
    public static class Configure
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration config)
        {            
            string mode = config.GetValue<string>("Module");
            string exportType = config.GetValue<string>($"Tools:{mode.ToUpper()}:exporttype");
            services.Configure<Mapping>(config.GetSection($"Tools:{mode.ToUpper()}"));                        
            services.Configure<ModificationProfile>(config.GetSection(nameof(ModificationProfile))); 
            services.AddSingleton<IAssureClaimsService, AssureClaimsService>();
            services.AddSingleton<IHelperService, HelperService>();
            services.AddSingleton<IExtractToolService, ExtractToolService>();
            services.AddSingleton<ISftpService, SftpService>();
            services.AddSingleton<IFileService, FileService>();
            services.AddSingleton<IS3Service, S3Service>();
            services.AddSingleton<ICommon, CommonService>();

            switch (exportType.ToUpper())
            {
                case "CSV":
                    {
                        services.AddSingleton<IFormatterService, CsvFormatterService>();
                        break;
                    }

                case "FIXEDLENGTH":
                    {
                        services.AddSingleton<IFormatterService, FixedLengthFormtterService>();
                        break;
                    }
                case "JSON":
                    {
                        services.AddSingleton<IFormatterService, JsonFormatterService>();
                        break;
                    }
            }

            return services;
        }
    }

}

