using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Claims.Core.Handlers.CustomDefaultPolicyHandler;
using Microsoft.Extensions.FileProviders;
using System.IO;
using System.Reflection;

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
            // IFileProvider physicalFileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), configuration.GetSection("BasePath").Value));
            IFileProvider physicalFileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory()));
            IFileProvider embeddedFileProvider = new EmbeddedFileProvider(Assembly.GetEntryAssembly());
            IFileProvider compositeFileProvider = new CompositeFileProvider(physicalFileProvider, embeddedFileProvider);
            services.AddSingleton<IFileProvider>(compositeFileProvider);
            services.AddSingleton<IAuthorizationHandler, HasScopeHandler>();
        }
    }
}
