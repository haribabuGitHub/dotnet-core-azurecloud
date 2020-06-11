using Claims.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClaimsCodesAPI
{
    public static class ServiceConfigurator
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            if (configuration.GetValue<bool>("CloudDeployed"))
            {
                services.AddScoped<IConnectionStringProvider, MTConnectionStringProvider>();
            }
            else
            {
                services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
            }
        }
    }
}
