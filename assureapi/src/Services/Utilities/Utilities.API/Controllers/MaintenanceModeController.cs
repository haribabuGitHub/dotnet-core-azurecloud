// <copyright file="MaintenanceModeController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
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
        /// <summary>
        /// The maintenanceModeAdaptor Interface.
        /// </summary>
        private readonly IMaintenanceModeAdaptor maintenanceModeAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaintenanceModeController"/> class.
        /// </summary>
        /// <param name="maintenanceModeAdaptor">The maintenanceModeAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public MaintenanceModeController(IMaintenanceModeAdaptor maintenanceModeAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.maintenanceModeAdaptor = maintenanceModeAdaptor ?? throw new ArgumentNullException(nameof(maintenanceModeAdaptor));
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
            MaintenanceMode maintenanceModeListResponse = MaintenanceModeHelper.GetMaintenanceMode(this.UserLogin, this.Configuration, this.ConnectionStrings, this.maintenanceModeAdaptor);
            maintenanceModeListResponse.Options = this.CreateAccessLinks("maintenancemode");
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

            result = MaintenanceModeHelper.SaveMaintenanceStatus(this.UserLogin, this.Configuration, this.ConnectionStrings, this.maintenanceModeAdaptor, maintenanceModeSave);

            return this.Ok(result);
        }
    }
}