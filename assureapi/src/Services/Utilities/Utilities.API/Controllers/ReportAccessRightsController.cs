// <copyright file="ReportAccessRightsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.ReportAccessRights;
    using Utilities.Infrastructure;

    /// <summary>
    /// ReportAccessRightsController Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ReportAccessRightsController : NonFdmBaseController
    {
        /// <summary>
        /// The GrantReportAccessAdaptor Interface.
        /// </summary>
        private readonly IGrantReportAccessRightsAdaptor grantReportAccessRightsAdaptor;

        /// <summary>
        /// The RemoveReportAccessAdaptor Interface.
        /// </summary>
        private readonly IRemoveReportAccessRightsAdaptor removeReportAccessRightsAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportAccessRightsController"/> class.
        /// </summary>
        /// <param name="grantReportAccessRightsAdaptor">The grantReportAccessRightsAdaptor.</param>
        /// <param name="removeReportAccessRightsAdaptor">The removeReportAccessRightsAdaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public ReportAccessRightsController(IGrantReportAccessRightsAdaptor grantReportAccessRightsAdaptor, IRemoveReportAccessRightsAdaptor removeReportAccessRightsAdaptor, ISharedServices sharedServices, ICommonService commonService)
        : base(sharedServices, commonService)
        {
            this.grantReportAccessRightsAdaptor = grantReportAccessRightsAdaptor ?? throw new ArgumentNullException(nameof(grantReportAccessRightsAdaptor));
            this.removeReportAccessRightsAdaptor = removeReportAccessRightsAdaptor ?? throw new ArgumentNullException(nameof(removeReportAccessRightsAdaptor));
        }

        /// <summary>
        /// GetGrantReportAccess.
        /// </summary>
        /// <returns>List of GrantReportAccess.</returns>
        [Route("grant", Name = "reportaccessrights_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetGrantReportAccess()
        {
            GrantReportAccessRightsList grantReportAccessResponse = GrantReportAccessRightsHelper.GetGrantReportAccess(this.UserLogin, this.Configuration, this.ConnectionStrings, this.grantReportAccessRightsAdaptor);
            return this.Ok(grantReportAccessResponse);
        }

        /// <summary>
        /// SaveGrantReportAccess.
        /// </summary>
        /// <param name="reportAccessResponse">reportAccessResponse.</param>
        /// <returns>Update GrantReportAccess Records Data.</returns>
        [Route("", Name = "reportaccessrights_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveGrantReportAccess(SaveGrantReportAccessRights reportAccessResponse)
        {
            bool result = GrantReportAccessRightsHelper.SaveGrantReportAccess(this.UserLogin, this.Configuration, this.ConnectionStrings, this.grantReportAccessRightsAdaptor, reportAccessResponse);
            return this.Ok(result);
        }

        /// <summary>
        /// GetRemoveReportAccess.
        /// </summary>
        /// <returns>List of GetRemoveReportAccess.</returns>
        [Route("remove", Name = "reportaccessrights_view1")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetRemoveReportAccess()
        {
            RemoveReportAccessRightsMapping removeReportAccessResponse = RemoveReportAccessRightsHelper.GetRemoveReportAccess(this.UserLogin, this.Configuration, this.ConnectionStrings, this.removeReportAccessRightsAdaptor);
            removeReportAccessResponse.Options = this.CreateAccessLinks(string.Empty);
            return this.Ok(removeReportAccessResponse);
        }

        /// <summary>Deletes the remove report access.</summary>
        /// <param name="userId">The userId.</param>
        /// <param name="reportId">The reportId.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [Route("{userId}/{reportId}", Name = "reportaccessrights_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteRemoveReportAccessRights([FromRoute] int userId, [FromRoute] int reportId)
        {
            bool result = RemoveReportAccessRightsHelper.DeleteRemoveReportAccessRights(this.UserLogin, this.Configuration, this.ConnectionStrings, this.removeReportAccessRightsAdaptor, userId, reportId);
            return this.Ok(result);
        }
    }
}