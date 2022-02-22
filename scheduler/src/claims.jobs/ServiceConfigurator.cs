namespace Claims.Scheduler
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public static class ServiceConfigurator
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            if (configuration.GetValue<bool>("CloudDeployed"))
            {
                services.AddSingleton<ISchedulerConnectionStringProvider, MTConnectionStringProvider>();
            }
            else
            {
                services.AddSingleton<ISchedulerConnectionStringProvider, ConnectionStringProvider>();
            }
        }
    }
}