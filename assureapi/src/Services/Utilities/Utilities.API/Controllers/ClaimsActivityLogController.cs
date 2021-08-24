// <copyright file="ClaimsActivityLogController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using Claims.Cache;
    using Claims.Common;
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

        /// <summary>
        /// AppSetting keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection string list.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// Connection String List.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>Initializes a new instance of the <see cref="ClaimsActivityLogController" /> class.</summary>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="hostingEnv">The hosting env.</param>
        /// <param name="actionDescriptorProvider">The action descriptor provider.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="commonService">The common service.</param>
        public ClaimsActivityLogController(IClaimsActivityLog claimsActivityLog, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IHttpContextAccessor httpContextAccessor, ICommonService commonService)
    : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, null, commonService)
        {
            this.claimsActivityLogSetup = claimsActivityLog;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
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
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            List<ClaimsActivityLog> listClaimsActivityLogs = this.claimsActivityLogSetup.GetClaimsActivityLogs(this.UserLogin, objCache);
            List<ClaimsActivityLogTable> listClaimActivityLogSTable = this.claimsActivityLogSetup.GetClaimsActivityLogTables(this.UserLogin);
            objClaimsActivityLogMapping.Embedded = new ClaimsActivityLogList() { ClaimsActivityLogs = listClaimsActivityLogs };
            objClaimsActivityLogMapping.Tables = new ClaimsTableList() { ClaimsTablelist = listClaimActivityLogSTable };
            int listCount = (listClaimsActivityLogs != null) ? listClaimsActivityLogs.Count : 0;
            objClaimsActivityLogMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.httpContextAccessor, listCount, this.configKeys, format);
            objClaimsActivityLogMapping.Options = this.CreateAccessLinks("claimsactivitylog");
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
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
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
        /// <param name="logId">The log identifier.</param>
        /// <param name="claimsActivityLog">The claims activity log.</param>
        /// <returns>
        ///   New ClaimsActivityLog Object.
        /// </returns>
        [Route("{logId:int}", Name = "claimsactivitylog_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]

        public IActionResult EditClaimsActivityLog([FromRoute] int logId, [FromBody] ClaimsActivityLog claimsActivityLog)
        {
            ClaimsActivityLog objclaimsActivityLog = this.claimsActivityLogSetup.EditClaimsActivityLog(logId, claimsActivityLog, this.UserLogin);
            return new OkObjectResult(objclaimsActivityLog);
        }
    }
}
