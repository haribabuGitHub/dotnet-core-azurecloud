namespace ClaimsAPI
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Claims.Models;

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