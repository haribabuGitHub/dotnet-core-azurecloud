namespace Claims.CommonAPI
{
    using System;
    using Claims.Application.CodeList.CodesManager;
    using Claims.CodesAPI.UserGroupList;
    using Claims.CommonAPI.Handlers;
    using Claims.CommonAPI.Installers;
    using Claims.Models;
    using Claims.OrganisationHierarchyAPI.OrgHierarchy;
    using Claims.ResourceAPI.Helpers;
    using Claims.ResourceAPI.Resources;
    using Claims.UtilitiesAPI.Helpers.Scripts;
    using Claims.UtilitiesAPI.Scripts.Interfaces;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Serilog;
    using Serilog.Extensions.Logging;

    /// <summary>
    /// 
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        /// <value>
        /// The configuration.
        /// </value>
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.InstallServicesInAssembly(Configuration);
            services.AddScoped<IScript>(x =>
                       new ScriptEditor(x.GetRequiredService<IConfiguration>(), x.GetRequiredService<IConnectionStringProvider>()));
            services.AddScoped<IScriptTemplate>(x => new ScriptTemplate(x.GetRequiredService<IConfiguration>(),
                x.GetRequiredService<IWebHostEnvironment>(), x.GetRequiredService<IHttpContextAccessor>()));
            services.AddScoped<IScriptModel>(x => new ScriptModel(x.GetRequiredService<IConfiguration>(),
                x.GetRequiredService<IWebHostEnvironment>(), x.GetRequiredService<IHttpContextAccessor>()));
            services.AddScoped<IScriptService, ScriptService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, IServiceProvider serviceProvider)
        {
            if (!Configuration.GetValue<bool>("CloudDeployed") || (Configuration.GetValue<bool>("CloudDeployed") && !Configuration.GetValue<string>("loggerName").Equals("filelog", StringComparison.InvariantCultureIgnoreCase)))
            {
                var serilogLogger = new LoggerConfiguration()
                .ReadFrom.Configuration(Configuration)
                .CreateLogger();

                SerilogLoggerProvider serilogLoggerProvider = new SerilogLoggerProvider(serilogLogger);
                loggerFactory.AddProvider(serilogLoggerProvider);
            }
            else
            {
                IHttpContextAccessor contextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
                CustomLoggerProvider customLoggerProvider = new CustomLoggerProvider(Configuration, contextAccessor);
                loggerFactory.AddProvider(customLoggerProvider);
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