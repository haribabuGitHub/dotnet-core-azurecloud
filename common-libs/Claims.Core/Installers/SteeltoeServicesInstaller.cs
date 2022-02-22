namespace Claims.Core.Installers
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Steeltoe.Management.Tracing;

    public class SteeltoeServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // @psarin2 This may not do anything as of now. This is for future
            services.AddDistributedTracing(configuration);
        }
    }
}