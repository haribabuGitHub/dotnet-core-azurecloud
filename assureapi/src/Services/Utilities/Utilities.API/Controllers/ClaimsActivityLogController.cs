// <copyright file="ClaimsActivityLogController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.ClaimActivityLog;

    /// <summary>
    ///   ClaimsActivityLogController.
    /// </summary>
    [Route("claimsactivitylogs")]
    [ApiController]
    public class ClaimsActivityLogController : NonFdmBaseController
    {
        private readonly IClaimsActivityLog claimsActivityLogSetup;

        /// <summary>Initializes a new instance of the <see cref="ClaimsActivityLogController" /> class.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public ClaimsActivityLogController(IClaimsActivityLog claimsActivityLog, ISharedServices sharedServices, ICommonService commonService)
    : base(sharedServices, commonService)
        {
            this.claimsActivityLogSetup = claimsActivityLog;
        }

        /// <summary>Gets the claims activity logs.</summary>
        /// <returns>
        ///   ClaimsActivityLog List.
        /// </returns>
        [Route("", Name = "claimsactivitylog_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]

        public IActionResult GetClaimsActivityLogs()
        {
            string format = "all";
            ClaimsActivityLogMapping objClaimsActivityLogMapping = new ClaimsActivityLogMapping();
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
            List<ClaimsActivityLog> listClaimsActivityLogs = this.claimsActivityLogSetup.GetClaimsActivityLogs(this.UserLogin, objCache);
            objClaimsActivityLogMapping.Embedded = new ClaimsActivityLogList() { ClaimsActivityLogs = listClaimsActivityLogs };
            int listCount = (listClaimsActivityLogs != null) ? listClaimsActivityLogs.Count : 0;
            objClaimsActivityLogMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            objClaimsActivityLogMapping.Options = this.CreateAccessLinks("claimsactivitylog");
            return new OkObjectResult(objClaimsActivityLogMapping);
        }

        /// <summary>Gets the claims activity logs table.</summary>
        /// <returns>
        ///   ClaimsActivityLog List.
        /// </returns>
        [Route("tables", Name = "claimsactivitylogtable_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]

        public IActionResult GetClaimsActivityLogsTables()
        {
            ClaimsActivityLogMapping objClaimsActivityLogMapping = new ClaimsActivityLogMapping();
            List<ClaimsActivityLogTable> listClaimActivityLogSTable = this.claimsActivityLogSetup.GetClaimsActivityLogTables(this.UserLogin);
            objClaimsActivityLogMapping.Tables = new ClaimsTableList() { ClaimsTablelist = listClaimActivityLogSTable };
            return new OkObjectResult(objClaimsActivityLogMapping);
         }

        /// <summary>Gets the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <returns>
        ///   ClaimsActivityLog Object.
        /// </returns>
        [Route("{logId:int}", Name = "claimsactivitylogobject_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]

        public IActionResult GetClaimsActivityLog([FromRoute] int logId)
        {
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
            ClaimsActivityLog claimsActivityLog = this.claimsActivityLogSetup.GetClaimsActivityLog(logId, this.UserLogin, objCache);
            return new OkObjectResult(claimsActivityLog);
        }

        /// <summary>Creates the claims activity log.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <returns>
        ///   New ClaimsActivityLog Object.
        /// </returns>
        [Route("", Name = "claimsactivitylog_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult CreateClaimsActivityLog([FromBody] ClaimsActivityLog claimsActivityLog)
        {
            ClaimsActivityLog objclaimsActivityLog = this.claimsActivityLogSetup.CreateClaimsActivityLog(claimsActivityLog, this.UserLogin);
            return new OkObjectResult(objclaimsActivityLog);
        }

        /// <summary>Deletes the claims activity log.</summary>
        /// <param name="logId">The log identifier.</param>
        /// <returns>
        ///   True.
        /// </returns>
        [Route("{logId:int}", Name = "claimsactivitylog_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult DeleteClaimsActivityLog([FromRoute] int logId)
        {
            this.claimsActivityLogSetup.DeleteClaimsActivityLog(logId, this.UserLogin);
            return new OkObjectResult(true);
        }

        /// <summary>Edits the claims activity log.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="logId">The log identifier.</param>
        /// <returns>
        ///   New ClaimsActivityLog Object.
        /// </returns>
        [Route("{logId:int}", Name = "claimsactivitylog_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult EditClaimsActivityLog([FromBody] ClaimsActivityLog claimsActivityLog, [FromRoute] int logId)
        {
            ClaimsActivityLog objclaimsActivityLog = this.claimsActivityLogSetup.EditClaimsActivityLog(logId, claimsActivityLog, this.UserLogin);
            return new OkObjectResult(objclaimsActivityLog);
        }
    }
}
