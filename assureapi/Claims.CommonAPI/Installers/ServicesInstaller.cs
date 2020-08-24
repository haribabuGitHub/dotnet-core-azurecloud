using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Claims.Application.CodeList.CodesManager;
using Claims.CodesAPI.UserGroupList;
using Claims.OrganisationHierarchyAPI.OrgHierarchy;
using Microsoft.AspNetCore.Http;
using Claims.ResourceAPI.Resources;
using Claims.ResourceAPI.Helpers;

namespace Claims.CommonAPI.Installers
{
    public class ServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ICodesListManager, CodesListManager>();
            services.AddTransient<IUsersGroups, UsersGroups>();
            services.AddTransient<IOrganisationHierarchy, OrganisationHierarchy>();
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
        }
    }
}
