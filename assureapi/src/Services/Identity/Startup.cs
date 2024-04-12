namespace ClaimsAPI
{
    using Claims.Core.Handlers;
    using Claims.Core.Installers;
    using Claims.Core.Middleware;
    using Claims.Identity.Infrastructure;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.HttpOverrides;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Serilog;
    using Serilog.Extensions.Logging;
    using System;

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
            services.RegisterServices(this.Configuration);
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app">The application builder application.</param>
        /// <param name="env">The web host environment.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, IServiceProvider serviceProvider)
        {
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedProto
            });
            if (Configuration.GetValue<bool>("CloudDeployed") && !(Configuration.GetValue<string>("loggerName") is null) && Configuration.GetValue<string>("loggerName").Equals("filelog", StringComparison.InvariantCultureIgnoreCase) && !string.IsNullOrEmpty(Configuration.GetValue<string>("Region")) && !string.IsNullOrEmpty(Configuration.GetValue<string>("AWSAccessKey")) && !string.IsNullOrEmpty(Configuration.GetValue<string>("AWSSecretKey")))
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
            app.UseSerilogRequestLogging();
            //New Change for including Identity
            app.UsePathBase(new PathString("/identity"));
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseOpenConnectionLogs(this.Configuration);
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
