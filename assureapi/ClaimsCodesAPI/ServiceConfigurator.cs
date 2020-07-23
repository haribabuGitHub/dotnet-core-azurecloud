// <copyright file="ServiceConfigurator.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace ClaimsCodesAPI
{
    using Claims.Model;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Service Configurator.
    /// </summary>
    public static class ServiceConfigurator
    {
        /// <summary>
        /// ConfigureServices.
        /// </summary>
        /// <param name="services">services.</param>
        /// <param name="configuration">configuration.</param>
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
