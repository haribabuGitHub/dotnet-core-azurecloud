using Claims.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Claims.Scheduler
{
    public static class ServiceExtention
    {
        public static void AddConnectionServices(this IServiceCollection services, IConfiguration configuration)
        {
            if (configuration.GetValue<bool>("CloudDeployed"))
            {
                services.AddScoped<ISchedulerConnectionStringProvider, MTConnectionStringProvider>();
            }
            else
            {
                services.AddSingleton<ISchedulerConnectionStringProvider, ConnectionStringProvider>();
            }

            ConnectionStrings connectionStrings = new ConnectionStrings();
            configuration.Bind("ConnectionStrings", connectionStrings);
            services.AddSingleton(connectionStrings);
        }
    }
}
