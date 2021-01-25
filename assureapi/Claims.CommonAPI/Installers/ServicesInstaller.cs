using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Claims.Application.CodeList.CodesManager;
using Claims.CodesAPI.UserGroupList;
using Claims.OrganisationHierarchyAPI.OrgHierarchy;
using Microsoft.AspNetCore.Http;
using Claims.ResourceAPI.Resources;
using Claims.ResourceAPI.Helpers;
using Claims.UtilitiesAPI.Handlers.AccessHandler;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.RMUtilities;
using Claims.BusinessAdaptor.RMUtilities.Intefaces;

namespace Claims.CommonAPI.Installers
{
    public class ServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ICodesListManager, CodesListManager>();
            services.AddTransient<IUsersGroups, UsersGroups>();
            services.AddTransient<IOrganisationHierarchy, OrganisationHierarchy>();
            services.AddTransient<ITableManagerAdaptor, TableManagerAdaptor>();
            services.AddTransient<IAdministrativeTrackingAdaptor, AdministrativeTrackingAdaptor>();
            services.AddTransient<ISupplementalDataAdaptor, SupplementalDataAdaptor>();
            services.AddTransient<IJurisdictionalDataAdaptor, JurisdictionalDataAdaptor>();
            services.AddTransient<IResources, ResourceProvider>();
            services.AddControllers().AddNewtonsoftJson();
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin();
                    policy.AllowAnyMethod();
                    policy.AllowAnyHeader();
                });
            });

            // As always, handlers must be provided for the requirements of the authorization policies
            services.AddSingleton<IAuthorizationPolicyProvider, ModulePolicyProvider>();
            services.AddSingleton<IAuthorizationHandler, ModuleAuthorizationHandler>();
        }
    }
}
