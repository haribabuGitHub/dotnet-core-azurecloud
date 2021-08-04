// <copyright file="MaintenanceModeController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.API.Handlers.AccessHandler;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.MaintenanceMode;
    using Utilities.Infrastructure;

    /// <summary>
    /// MaintenanceMode Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class MaintenanceModeController : NonFdmBaseController
    {
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The maintenanceModeAdaptor Interface.
        /// </summary>
        private readonly IMaintenanceModeAdaptor maintenanceModeAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceModeController"/> class.
        /// </summary>
        /// <param name="maintenanceModeAdaptor">The maintenanceModeAdaptor.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connectionStringProvider.</param>
        /// <param name="hostingEnv">The hostingEnv.</param>
        /// <param name="actionDescriptorProvider">The actionDescriptorProvider.</param>
        /// <param name="fileProvider">The fileProvider.</param>
        /// <param name="commonService">The common service.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Constructor has 8 parameters, which is greater than the 7 authorized.", Justification = "Don't count base constructor parameter in the threshold.")]
        public MaintenanceModeController(IMaintenanceModeAdaptor maintenanceModeAdaptor, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
            : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.maintenanceModeAdaptor = maintenanceModeAdaptor ?? throw new ArgumentNullException(nameof(maintenanceModeAdaptor));
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// GetMaintenanceStatus.
        /// </summary>
        /// <returns>List of Supplementals.</returns>
        [Route("", Name = "maintenancemode_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMaintenance()
        {
            MaintenanceMode maintenanceModeListResponse = MaintenanceModeHelper.GetMaintenanceMode(this.UserLogin, this.configKeys, this.connectionStringKeys, this.maintenanceModeAdaptor);
            return this.Ok(maintenanceModeListResponse);
        }

        /// <summary>
        /// SaveMaintenanceStatus.
        /// </summary>
        /// <param name="maintenanceModeSave">maintenance Mode Save Input.</param>
        /// <returns>Maintenance Mode Data.</returns>
        [Route("", Name = "maintenancemode_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveMaintenanceStatus(MaintenanceModeSave maintenanceModeSave)
        {
            bool result;

            result = MaintenanceModeHelper.SaveMaintenanceStatus(this.UserLogin, this.configKeys, this.connectionStringKeys, this.maintenanceModeAdaptor, maintenanceModeSave);

            return this.Ok(result);
        }
    }
}