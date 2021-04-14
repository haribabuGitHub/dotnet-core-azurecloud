// <copyright file="ServicesInstaller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.CommonAPI.Installers
{
    using Claims.Application.CodeList.CodesManager;
    using Claims.BusinessAdaptor.RMUtilities;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces;
    using Claims.CodesAPI.UserGroupList;
    using Claims.OrganisationHierarchyAPI.OrgHierarchy;
    using Claims.ResourceAPI.Helpers;
    using Claims.ResourceAPI.Resources;
using Claims.UtilitiesAPI.Global360;
    using Claims.UtilitiesAPI.Handlers.AccessHandler;
	using Claims.UtilitiesAPI.Interfaces;
    using Claims.UtilitiesAPI.Helpers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    public class ServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ICodesListManager, CodesListManager>();
            services.AddTransient<IUsersGroups, UsersGroups>();
            services.AddTransient<IGlobal360, Global360Helper>();
            services.AddTransient<IOrganisationHierarchy, OrganisationHierarchy>();
            services.AddTransient<ITableManagerAdaptor, TableManagerAdaptor>();
            services.AddTransient<IAdministrativeTrackingAdaptor, AdministrativeTrackingAdaptor>();
            services.AddTransient<ISupplementalDataAdaptor, SupplementalDataAdaptor>();
            services.AddTransient<IJurisdictionalDataAdaptor, JurisdictionalDataAdaptor>();
            services.AddTransient<IResources, ResourceProvider>();
            services.AddTransient<IDataVerificationHelper, DataVerificationHelper>();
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
            services.AddScoped <IAuthorizationPolicyProvider, ModulePolicyProvider>();
            services.AddScoped <IAuthorizationHandler, ModuleAuthorizationHandler>();
        }
    }
}