using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Claims.ExtractTool.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

namespace Claims.ExtractTool
{
    public static class Configure
    {
        
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration config)
        {            
            string mode = config.GetValue<string>("Module");
            var childern = config.GetSection($"Tools:{mode.ToUpper()}:mappingarray").GetChildren().AsEnumerable();
            if (childern.Any())
            {   
                var mapping_section = config.GetSection($"Tools:{mode.ToUpper()}");
                MappingCollection objMapping = mapping_section.Get<MappingCollection>();
                services.AddSingleton(objMapping);
            }
            else
            {
                var mapping_section = config.GetSection($"Tools:{mode.ToUpper()}");
                Mapping objMapping = mapping_section.Get<Mapping>();
                List<Mapping> mappingArray = new List<Mapping>();
                mappingArray.Add(objMapping);
                MappingCollection objMappingColl = new MappingCollection() { MappingArray = mappingArray };             
                services.AddSingleton(objMappingColl);
            }

            
            services.Configure<ModificationProfile>(config.GetSection(nameof(ModificationProfile)));
            services.Configure<ApiLink>(config.GetSection(nameof(ApiLink)));
            services.AddSingleton<IAssureClaimsService, AssureClaimsService>();
            services.AddSingleton<IHelperService, HelperService>();
            services.AddSingleton<IExtractToolService, ExtractToolService>();
            services.AddSingleton<ISftpService, SftpService>();
            services.AddSingleton<IFileService, FileService>();
            services.AddSingleton<IS3Service, S3Service>();
            services.AddSingleton<ICommon, CommonService>();
            
            return services;
        }
    }

}

