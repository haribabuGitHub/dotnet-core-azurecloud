namespace Claims.Core.Installers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using NetCore.AutoRegisterDi;

    public static class AutoRegisterDiExtensions
    {
        public static AutoRegisterData RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            List<Assembly> assemblies = new List<Assembly>();
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
#pragma warning disable S3885 // "Assembly.Load" should be used
            assemblies.AddRange(Directory.GetFiles(path, "*.dll")
                .Where(dll => FileVersionInfo.GetVersionInfo(dll).CompanyName.Equals("DXC Technology", StringComparison.InvariantCultureIgnoreCase)
                && !FileVersionInfo.GetVersionInfo(dll).Comments.Contains("Ignore", StringComparison.InvariantCultureIgnoreCase))
                .Select(dll => Assembly.LoadFrom(dll)));
#pragma warning restore S3885 // "Assembly.Load" should be used

            AutoRegisterData autoRegisterData = services
                .RegisterAssemblyPublicNonGenericClasses(assemblies.ToArray())
                .IgnoreThisInterface<IConnectionStringProvider>()
                .IgnoreThisInterface<IInstaller>();
            autoRegisterData.AsPublicImplementedInterfaces();
            services.InstallServicesInAssembly(configuration, typeof(Claims.Core.ConnectionStringProvider));
            return autoRegisterData;
        }
    }
}