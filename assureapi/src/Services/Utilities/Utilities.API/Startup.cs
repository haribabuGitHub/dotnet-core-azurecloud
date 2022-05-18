// <copyright file="Startup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API
{
    using Claims.BusinessAdaptor;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces.ThirdPartySetup;
    using Claims.Core;
    using Claims.Core.Handlers;
    using Claims.Core.Installers;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Serilog;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.LocalizationSetup;
    using Utilities.API.Helpers.Scripts;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application;
    using Utilities.Application.Interfaces;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Global360;
    using Utilities.Infrastructure.Interfaces;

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
        /// For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940.
        /// </summary>
        /// <param name="services">Service collection interface.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IScript, ScriptEditor>();
            services.AddTransient<IScriptModel, ScriptModel>();
            services.AddTransient<IScriptService, ScriptService>();
            services.AddTransient<IScriptTemplate, ScriptTemplate>();
            services.AddTransient<IGlobal360, Global360Helper>();
            services.AddTransient<IQueryDesignerAdaptor, QueryDesignerAdaptor>();
            services.AddTransient<IOshaAvailableReportAdaptor, OshaAvailableReportAdaptor>();
            services.AddTransient<IAutoDiaryAdaptor, WpaAutoDiaryAdaptor>();
            services.AddTransient<IAutoDiaryWizardAdaptor, WpaAutoDiarySetupAdaptor>();
            services.AddTransient<IAutoDiaryFilterWizardAdaptor, WpaAutoDiaryFilterSetupAdaptor>();
            services.AddTransient<ISearchWizardAdaptor, SearchWizardAdaptor>();
            services.AddTransient<ISupplementalDataAdaptor, SupplementalDataAdaptor>();
            services.AddTransient<IAdministrativeTrackingAdaptor, AdministrativeTrackingAdaptor>();
            services.AddTransient<ITableManagerAdaptor, TableManagerAdaptor>();
            services.AddTransient<IMaintenanceModeAdaptor, MaintenanceModeAdaptor>();
            services.AddTransient<ILeavePlanAdaptor, LeavePlanAdaptor>();
            services.AddTransient<IGrantReportAccessRightsAdaptor, GrantReportAccessAdaptor>();
            services.AddTransient<IRemoveReportAccessRightsAdaptor, ReportAccessMgmtAdaptor>();
            services.AddTransient<IJurisdictionalDataAdaptor, JurisdictionalDataAdaptor>();
            services.AddScoped<ILocalization, LocalizationSetup>();
            services.AddTransient<ITPACodeMappingAdaptor, TPACodeMappingAdaptor>();
            services.AddTransient<IExchangeRateSetup, MultiCurrencyAdaptor>();
            services.AddTransient<IWorkLossRestrictions, WorkLossRestrictionsAdaptor>();
            services.AddTransient<IWorkLossRestriction, WorkLossRestrictionAdaptor>();
            services.AddTransient<ITPSProcessCodeMappingAdaptor, TPSProcessCodeMappingAdaptor>();
            services.AddTransient<INcciStateManagersAdaptor, NcciStateManagersAdaptor>();
            services.AddTransient<IJurisPreparerInfoAdaptor, JurisPreparerInfoAdaptor>();
            services.AddTransient<IFLMaxRate, FLMaxRateHelper>();
            services.AddTransient<IOccurenceParameter, OccurenceParmHelper>();
            services.AddTransient<IFroiPreparerInfoAdaptor, FroiPreparerInfoAdaptor>();
            services.AddTransient<IClientInformationSetup, ClientInformationSetup>();
            services.AddTransient<IClaimTypeChangeOptionsAdaptor, ClaimTypeChangeOptionsAdaptor>();
            services.AddTransient<IClaimTypeChangeOptionAdaptor, ClaimTypeChangeOptionAdaptor>();
            services.AddTransient<IClaimsActivityLog, ClaimsActivityLogHelper>();
            services.AddTransient<IAutoFroiAcord, AutoFroiSetupHelper>();
            services.InstallServicesInAssembly(this.Configuration, typeof(Claims.Core.ConnectionStringProvider));
            services.AddTransient<ICommonService, CommonService>();
            services.AddSingleton<ISharedServices, SharedServices>();
            services.AddTransient<ITransReserveMappingAdaptor, AutoDiscTransReserveMappingAdapter>();
            services.AddTransient<ITransReserveMapping, TransReserveTypeMapppingHelper>();
            services.AddTransient<ICheckStubTextsAdaptor, CheckStubTextsAdaptor>();
            services.AddTransient<ICheckStubTextAdaptor, CheckStubTextAdaptor>();
            services.AddTransient<IClaimTypeVsAcordFormSetupAdaptor, ClaimTypeVsAcordFormSetupAdaptor>();
            services.AddTransient<IOshaReportAdaptor, OshaReportAdaptor>();
            services.AddTransient<IIaIabcFunds, IaiabcFundsTransMappingAdaptor>();
            services.AddTransient<ITaskManager, TaskManagerImplementation>();
            services.AddTransient<IAutoAssignAdjusterCustomization, AutoAssignAdjusterCustomizationAdaptor>();
            services.AddTransient<ITenMisc, DataAnalyticsImplementation>();
            services.AddTransient<IFundsDormancySetup, FundsDormancyAdaptor>();
            services.AddTransient<IRebuildGlossaryValues, RmUtilAdaptor>();
            services.AddTransient<IRebuildOrghLookupValues, RmUtilAdaptor>();
            services.AddTransient<IHolidaysSetupAdaptor, HolidaysAdaptor>();
            services.AddTransient<IHolidaySetupAdaptor, HolidayAdaptor>();
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app">The application builder application.</param>
        /// <param name="env">The web host environment.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseMiddleware<ExceptionHandler>();
            app.UseCors();

            app.UseHttpsRedirection();
            app.UseSerilogRequestLogging();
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