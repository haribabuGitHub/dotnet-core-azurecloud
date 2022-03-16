namespace Claims.CommonAPI
{
    using Claims.CodesAPI.Helpers;
    using Claims.Core;
    using Claims.Core.Installers;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.Controllers;
    using Claims.ResourceAPI.Controllers;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using NetCore.AutoRegisterDi;
    using Search.API.Controllers;
    using SettingsAPI.Helper;
    using System.Reflection;
    using Utilities.API.Controllers.Scripts;
    using Utilities.Application;
    using Utilities.Infrastructure.Common;
    using DataAnalytics.API.Controllers;
    using ImportTool.API.Controllers;

    public static class NetCoreDiSetupExtensions
    {
        public static void RegisterServiceLayerDi(this IServiceCollection services, IConfiguration configuration)
        {
            Assembly[] assemblies = new Assembly[]
            { Assembly.GetAssembly(typeof(ScriptsController))
            ,Assembly.GetAssembly(typeof(BusinessAdaptorBase))
            ,Assembly.GetAssembly(typeof(CodesListManager))
            ,Assembly.GetAssembly(typeof(OrgHierarchyController))
            ,Assembly.GetAssembly(typeof(ResourceController))
            ,Assembly.GetAssembly(typeof(SettingsHelper))
            ,Assembly.GetAssembly(typeof(SharedServices))
            ,Assembly.GetAssembly(typeof(SearchController))
            ,Assembly.GetAssembly(typeof(ExtractToolsOptionsetController))
            ,Assembly.GetAssembly(typeof(PostgreController))
            };

            services
                .RegisterAssemblyPublicNonGenericClasses(assemblies)
                .IgnoreThisInterface<IBusinessAdaptor>()
                .IgnoreThisInterface<IConnectionStringProvider>()
                .IgnoreThisInterface<IInstaller>()
                .AsPublicImplementedInterfaces(); 
            services.InstallServicesInAssembly(configuration, typeof(Claims.Core.ConnectionStringProvider));
        }
    }
}