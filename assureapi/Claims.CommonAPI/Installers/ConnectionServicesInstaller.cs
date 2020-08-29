using Claims.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.CommonAPI.Installers
{
    public class ConnectionServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<IISServerOptions>(options =>
            {
                options.AutomaticAuthentication = false;
            });

            if (configuration.GetValue<bool>("CloudDeployed"))
            {
                services.AddSingleton<IConnectionStringProvider, MTConnectionStringProvider>();
            }
            else
            {
                services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
            }
        }
    }
}
