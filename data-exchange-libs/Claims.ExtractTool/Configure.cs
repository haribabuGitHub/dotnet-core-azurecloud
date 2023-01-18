using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Claims.ExtractTool.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace Claims.ExtractTool
{
    public static class Configure
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration config)
        {
            string mode = config.GetValue<string>("Module");
            var childern = config.GetSection($"Tools:{mode.ToUpper()}:MappingArray").GetChildren().AsEnumerable();
            MappingCollection mappingColl = new MappingCollection();
            if (childern.Any())
            {
                config.GetSection($"Tools:{mode.ToUpper()}").Bind(mappingColl);
            }
            else
            {
                Mapping mapping = new Mapping();
                config.GetSection($"Tools:{mode.ToUpper()}").Bind(mapping);
                mappingColl.MappingArray.Add(mapping);                
            }
            RootNode root = new RootNode();
            config.GetSection($"JsonMappingConfig:{mode.ToUpper()}:RootNode").Bind(root);
            services.AddSingleton(root);
            services.AddSingleton(mappingColl);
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

