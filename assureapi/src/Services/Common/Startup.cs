namespace Claims.CommonAPI
{
    using System;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces.ThirdPartySetup;
    using Claims.CodesAPI.Helpers;
    using Claims.CommonAPI.Infrastructure;
    using Claims.Core.Handlers;
    using Claims.Core.Installers;
    using Claims.OrganisationHierarchyAPI.OrgHierarchy;
    using Claims.ResourceAPI.Helpers;
    using Claims.ResourceAPI.Resources;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Serilog;
    using Serilog.Extensions.Logging;
    using SettingsAPI.Helper;
    using Utilities.API;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.LocalizationSetup;
    using Utilities.API.Helpers.Scripts;
    using Utilities.Application;
    using Utilities.Application.Interfaces;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Global360;
    using Utilities.Infrastructure.Interfaces;
     using Search.API.Helpers;
    using Search.Infrastructure.Interface;

    /// <summary>
    /// The startup class.
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public Startup(IConfiguration configuration)
        {
            this.Configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <value>
        /// The configuration.
        /// </value>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        /// </summary>
        /// <param name="services">Service collection interface.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IScript, ScriptEditor>();
            services.AddTransient<IScriptModel, ScriptModel>();
            services.AddTransient<IScriptService, ScriptService>();
            services.AddTransient<IScriptTemplate, ScriptTemplate>();
            services.AddTransient<IQueryDesignerAdaptor, QueryDesignerAdaptor>();
            services.AddTransient<ISearchWizardAdaptor, SearchWizardAdaptor>();
            services.AddTransient<IGlobal360, Global360Helper>();
            services.AddTransient<ISupplementalDataAdaptor, SupplementalDataAdaptor>();
            services.AddTransient<IAdministrativeTrackingAdaptor, AdministrativeTrackingAdaptor>();
            services.AddTransient<IMaintenanceModeAdaptor, MaintenanceModeAdaptor>();
            services.AddTransient<ITableManagerAdaptor, TableManagerAdaptor>();
            services.AddTransient<IJurisdictionalDataAdaptor, JurisdictionalDataAdaptor>();
            services.AddTransient<ICodesListManager, CodesListManager>();
            services.AddTransient<IUsersGroups, UsersGroups>();
            services.AddTransient<IOrganisationHierarchy, OrganisationHierarchy>();
            services.AddTransient<IResources, ResourceProvider>();
            services.AddTransient<ITPACodeMappingAdaptor, TPACodeMappingAdaptor>();
            services.AddTransient<ITPSProcessCodeMappingAdaptor, TPSProcessCodeMappingAdaptor>();
            services.AddScoped<ILocalization, LocalizationSetup>();
            services.AddTransient<IHelper, Helper>();
            services.AddTransient<IClientInformationSetup, ClientInformationSetup>();
            services.AddTransient<IJurisPreparerInfoAdaptor, JurisPreparerInfoAdaptor>();
            services.AddTransient<IOccurenceParameter, OccurenceParmHelper>();
            services.AddTransient<IFroiPreparerInfoAdaptor, FroiPreparerInfoAdaptor>();
            services.AddTransient<IFLMaxRate, FLMaxRateHelper>();
            services.InstallServicesInAssembly(this.Configuration, typeof(Claims.Core.ConnectionStringProvider));
            services.AddTransient<ICommonService, CommonService>();
            services.AddTransient<IClaimTypeChangeOptionsAdaptor, ClaimTypeChangeOptionsAdaptor>();
            services.AddTransient<IClaimTypeChangeOptionAdaptor, ClaimTypeChangeOptionAdaptor>();
            services.AddTransient<IClaimsActivityLog, ClaimsActivityLogHelper>();
            services.AddTransient<IAutoFroiAcord, AutoFroiSetupHelper>();
			services.AddTransient<ISearchHelper, SearchHelper>();
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app">The application builder application.</param>
        /// <param name="env">The web host environment.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, IServiceProvider serviceProvider)
        {
            if (Configuration.GetValue<bool>("CloudDeployed") && !(Configuration.GetValue<string>("loggerName") is null) && Configuration.GetValue<string>("loggerName").Equals("filelog", StringComparison.InvariantCultureIgnoreCase))
            {
                IHttpContextAccessor contextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
                CustomLoggerProvider customLoggerProvider = new CustomLoggerProvider(Configuration, contextAccessor);
                loggerFactory.AddProvider(customLoggerProvider);
            }
            else
            {
                var serilogLogger = new LoggerConfiguration()
                .ReadFrom.Configuration(Configuration)
                .CreateLogger();

                SerilogLoggerProvider serilogLoggerProvider = new SerilogLoggerProvider(serilogLogger);
                loggerFactory.AddProvider(serilogLoggerProvider);
            }
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMiddleware<ExceptionHandler>();
            app.UseCors();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
