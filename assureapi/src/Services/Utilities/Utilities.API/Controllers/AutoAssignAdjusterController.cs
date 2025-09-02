// <copyright file="AutoAssignAdjusterController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Common;

    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.AutoAssignAdjuster;
    using Utilities.Infrastructure;

    /// <summary>
    /// AutoAssignAdjusterController controller.
    /// </summary>
    /// <seealso cref="Utilities.API.Controllers.NonFdmBaseController" />
    [Route("autoassignadjuster")]
    [ApiController]
    public class AutoAssignAdjusterController : NonFdmBaseController
    {
        /// <summary>
        /// The IAdjusterScreensAdaptor adaptor.
        /// </summary>
        private readonly IAdjusterScreensAdaptor adjusterScreensAdaptor;

        /// <summary>
        /// The IAdjusterScreensAdaptor adaptor.
        /// </summary>
        private readonly IAdjusterScreenAdaptor adjusterScreenAdaptor;

        /// <summary>
        /// The non avail screen adaptor.
        /// </summary>
        private readonly INonAvailScreenAdaptor nonAvailScreenAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoAssignAdjusterController"/> class.
        /// </summary>
        /// <param name="adjusterScreensAdaptor">The adjuster adaptor.</param>
        /// <param name="adjusterScreenAdaptor">The adjusters adaptor.</param>
        /// <param name="nonAvailScreenAdaptor">The nonavailScreen adaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        public AutoAssignAdjusterController(
          IAdjusterScreenAdaptor adjusterScreenAdaptor, IAdjusterScreensAdaptor adjusterScreensAdaptor, INonAvailScreenAdaptor nonAvailScreenAdaptor, ISharedServices sharedServices)
           : base(sharedServices, null)
        {
            this.adjusterScreenAdaptor = adjusterScreenAdaptor ?? throw new ArgumentNullException(nameof(adjusterScreenAdaptor));
            this.adjusterScreensAdaptor = adjusterScreensAdaptor ?? throw new ArgumentNullException(nameof(adjusterScreensAdaptor));
            this.nonAvailScreenAdaptor = nonAvailScreenAdaptor ?? throw new ArgumentNullException(nameof(nonAvailScreenAdaptor));
        }

        /// <summary>
        /// Gets the automatic assign adjuster list.
        /// </summary>
        /// <returns>GetAutoAssignAdjusterList.</returns>
        [Route("", Name = "autoassignadjuster_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetAutoAssignAdjusterList()
        {
            AutoAssignAdjusterList autoAssignAdjusterList = AutoAssignAdjusterHelper.GetAutoAssignAdjusterList(this.UserLogin, this.adjusterScreensAdaptor);
            autoAssignAdjusterList.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, 10, this.HttpContextAccessor, autoAssignAdjusterList.Embedded.AutoAssignAdjuster.Count, this.Configuration);
            return this.Ok(autoAssignAdjusterList);
        }

        /// <summary>
        /// Gets Permissions.
        /// </summary>
        /// <returns>Permission Links.</returns>
        [Route("permissions", Name = "autoassignadjuster_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPermissions()
        {
            Options options = this.CreateAccessLinks("autoassignadjuster");
            return this.Ok(options);
        }

        /// <summary>
        /// Gets the automatic assign adjuster details.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>GetAutoAssignAdjusterDetails.</returns>
        [Route("{autoAssignId}", Name = "autoassignadjusterdetails_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult GetAutoAssignAdjusterDetails(string autoAssignId)
        {
            AutoAssignAdjusterDetails autoAssignAdjuster = AutoAssignAdjusterHelper.GetAutoAssignAdjusterDetails(this.UserLogin, this.adjusterScreenAdaptor, autoAssignId);
            return this.Ok(autoAssignAdjuster);
        }

        /// <summary>
        /// Deletes the automatic assign adjuster details.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>returnStatus.</returns>
        [Route("{autoAssignId}", Name = "autoassignadjusterdetails_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteAutoAssignAdjusterDetails(string autoAssignId)
        {
            bool returnStatus = AutoAssignAdjusterHelper.DeleteAutoAssignAdjusterDetails(this.UserLogin, this.adjusterScreenAdaptor, autoAssignId);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Saves the automatic assign adjuster details.
        /// </summary>
        /// <param name="adjusterDetails">The adjuster details.</param>
        /// <returns>returnStatus.</returns>
        [Route("", Name = "autoassignadjuster_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAutoAssignAdjusterDetails([FromBody] AutoAssignAdjusterDetails adjusterDetails)
        {
            bool returnStatus = AutoAssignAdjusterHelper.SaveAutoAssignAdjusterDetails(this.UserLogin, this.adjusterScreenAdaptor, adjusterDetails);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Reloads the non available plan.
        /// </summary>
        /// <param name="autoAssignId">The automatic assign identifier.</param>
        /// <returns>AutoAssignAdjusterDetails.</returns>
        [Route("reloadnaplan/{autoAssignId}", Name = "reloadnonavailplan_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult ReloadNonAvailablePlan(string autoAssignId)
        {
            AutoAssignAdjusterDetails autoAssignAdjuster = AutoAssignAdjusterHelper.ReloadNonAvailablePlan(this.UserLogin, this.adjusterScreenAdaptor, autoAssignId, this.Request);
            return this.Ok(autoAssignAdjuster);
        }

        /// <summary>
        /// Gets the na plan details.
        /// </summary>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterId">The adjuster identifier.</param>
        /// <returns>NAPlanDetails.</returns>
        [Route("naplan/rowId/{rowId}/adjusterId/{adjusterId}", Name = "naplan_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult GetNAPlanDetails(string rowId, string adjusterId)
        {
            ListrowNonAvailPlan nonAvailPlan = AutoAssignAdjusterHelper.GetNAPlanDetails(this.UserLogin, this.nonAvailScreenAdaptor, rowId, adjusterId);
            return this.Ok(nonAvailPlan);
        }

        /// <summary>
        /// Saves the na plan details.
        /// </summary>
        /// <param name="nonAvailPlan">The non avail plan.</param>
        /// <param name="adjusterId">The adjuster identifier.</param>
        /// <returns>returnStatus.</returns>
        [Route("naplan/adjusterId/{adjusterId}", Name = "naplan_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveNAPlanDetails([FromBody] ListrowNonAvailPlan nonAvailPlan, [FromRoute] string adjusterId)
        {
            bool returnStatus = AutoAssignAdjusterHelper.SaveNAPlanDetails(this.UserLogin, this.nonAvailScreenAdaptor, adjusterId, nonAvailPlan);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Deletes the na plan details.
        /// </summary>
        /// <param name="rowId">The row identifier.</param>
        /// <param name="adjusterId">The adjuster identifier.</param>
        /// <returns>returnStatus.</returns>
        [Route("naplan/rowId/{rowId}/adjusterId/{adjusterId}", Name = "naplan_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteNAPlanDetails(string rowId, string adjusterId)
        {
            bool returnStatus = AutoAssignAdjusterHelper.DeleteNAPlanDetails(this.UserLogin, this.nonAvailScreenAdaptor, rowId, adjusterId);
            return this.Ok(returnStatus);
        }
    }
}
