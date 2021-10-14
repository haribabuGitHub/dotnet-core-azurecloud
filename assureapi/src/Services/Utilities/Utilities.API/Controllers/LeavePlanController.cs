// <copyright file="LeavePlanController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.LeavePlan;
    using Utilities.Infrastructure;

    /// <summary>
    /// LeavePlan Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LeavePlanController : NonFdmBaseController
    {
        /// <summary>
        /// The leavePlanAdaptor Interface.
        /// </summary>
        private readonly ILeavePlanAdaptor leavePlanAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeavePlanController"/> class.
        /// </summary>
        /// <param name="leavePlanAdaptor">The leavePlanAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        /// <exception cref="ArgumentNullException">maxRateSetup.</exception>
        public LeavePlanController(ILeavePlanAdaptor leavePlanAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.leavePlanAdaptor = leavePlanAdaptor ?? throw new ArgumentNullException(nameof(leavePlanAdaptor));
        }

        /// <summary>
        /// LoadLeavePlans.
        /// </summary>
        /// <returns>List of Supplementals.</returns>
        [Route("", Name = "leaveplan_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult LoadLeavePlans()
        {
            LeavePlanList leavePlanListResponse = LeavePlanHelper.LoadLeavePlans(this.UserLogin, this.Configuration, this.ConnectionStrings, this.leavePlanAdaptor);
            leavePlanListResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(leavePlanListResponse);
        }

        /// <summary>
        /// UpdateLeaveRecords.
        /// </summary>
        /// <param name="leavePlanListResponse">leavePlanListResponse.</param>
        /// <returns>Update Leave Records Data.</returns>
        [Route("updateleavehistory", Name = "leaveplan_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateLeaveHistory(LeavePlanList leavePlanListResponse)
        {
            bool result;

            result = LeavePlanHelper.UpdateLeaveHistory(this.UserLogin, this.Configuration, this.ConnectionStrings, this.leavePlanAdaptor, leavePlanListResponse.PlanId);

            return this.Ok(result);
        }

        /// <summary>
        /// UpdateLeaveRecords.
        /// </summary>
        /// <param name="leavePlanListResponse">leavePlanListResponse.</param>
        /// <returns>Update Leave Records Data.</returns>
        [Route("updateleaverecords")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateLeaveRecords(LeavePlanList leavePlanListResponse)
        {
            bool result;

            result = LeavePlanHelper.UpdateLeaveRecords(this.UserLogin, this.Configuration, this.ConnectionStrings, this.leavePlanAdaptor, leavePlanListResponse.PlanId);

            return this.Ok(result);
        }
    }
}