using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Claims.Core.Handlers.CustomDefaultPolicyHandler;

namespace Claims.Core.Installers
{
    public class ServicesInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            //services.AddTransient<IUserInfo, AuthProvider>();
            //services.AddTransient<ICodesListManager, CodesListManager>();
            //services.AddTransient<IUsersGroups, UsersGroups>();
            //services.AddTransient<IOrganisationHierarchy, OrganisationHierarchy>();
            //services.AddTransient<IResources, ResourceProvider>();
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
            services.AddAuthorization(x =>
            {
                x.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                // .AddRequirements(new HasScopeRequirement("Claimsapi/all"))
                .Build();
            });
            services.AddSingleton<IAuthorizationHandler, HasScopeHandler>();
        }
    }
}
