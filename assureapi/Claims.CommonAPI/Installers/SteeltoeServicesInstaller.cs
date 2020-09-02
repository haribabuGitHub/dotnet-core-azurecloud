using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Steeltoe.Management.Tracing;
namespace Claims.CommonAPI.Installers
{
    public class SteeltoeServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            //@psarin2 This may not do anything as of now. This is for future
            services.AddDistributedTracing(configuration);
        }
    }
}
