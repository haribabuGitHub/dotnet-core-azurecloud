// <copyright file="OshaReportsQueueController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// Osha Reports in Queue Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class OshaReportsQueueController : NonFdmBaseController
    {
        /// <summary>
        /// The oshaReportAdaptor Interface.
        /// </summary>
        private readonly IOshaReportAdaptor oshaReportAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="OshaReportsQueueController"/> class.
        /// </summary>
        /// <param name="oshaRptAdaptor">The froiPreparerInfoAdaptor.</param>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="commonService">The commonService.</param>
        public OshaReportsQueueController(IOshaReportAdaptor oshaRptAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.oshaReportAdaptor = oshaRptAdaptor ?? throw new ArgumentNullException(nameof(oshaRptAdaptor));
        }

        /// <summary>
        /// GetOshareportQueue.
        /// </summary>
        /// <returns>List of OSHA Report queue.</returns>
        [Route("", Name = "oshareportqueue_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetReportsInQueue()
        {
            OshaReportQueueHelper oshaReportQueueHelper = new OshaReportQueueHelper(this.UserLogin, this.ConnectionStrings, this.Configuration);
            string type = "adminreportqueue";
            List<Job> objreport = oshaReportQueueHelper.GetOshaReportQueue(type, this.oshaReportAdaptor);
            string format = "all";
            OshaReportsSetups objOshaReports = new OshaReportsSetups();
            int recordCount = (objreport != null) ? objreport.Count : 0;
            objOshaReports.Embedded = new OshaReportsList() { OshaReportsSetups = objreport?.OrderByDescending(x => x.JobId).ToList() };
            objOshaReports.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, recordCount, this.HttpContextAccessor, recordCount, this.Configuration, format);
            objOshaReports.Options = this.CreateAccessLinks("oshareportqueue");
            return this.Ok(objOshaReports);
        }

        /// <summary>
        /// GetReportsInQueuePermission.
        /// </summary>
        /// <returns>Gets the OSHA Report queue permissions.</returns>
        [Route("permission", Name = "oshareportqueue_permission")]
        [HttpGet]
        public IActionResult GetReportsInQueuePermission()
        {
            string format = "all";
            OshaReportsSetups objOshaReports = new OshaReportsSetups();
            int recordCount = 0;
            objOshaReports.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, recordCount, this.HttpContextAccessor, recordCount, this.Configuration, format);
            objOshaReports.Options = this.CreateAccessLinks("oshareportqueue");
            return this.Ok(objOshaReports);
        }

        /// <summary>
        /// OshaReportQueue_delete.
        /// </summary>
        /// <param name="jobId">The  maximum rate.</param>
        /// <returns>delete OSHA Report queue.</returns>
        [Route("{jobId:int}", Name = "oshareportqueue_update")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteReport([FromRoute] int jobId)
        {
            OshaReportQueueHelper oshaReportQueueHelper = new OshaReportQueueHelper(this.UserLogin, this.ConnectionStrings, this.Configuration);
            bool isDeleted = oshaReportQueueHelper.DeleteOshaReportQueue(jobId, this.oshaReportAdaptor);
            return new OkObjectResult(isDeleted);
        }

        /// <summary>
        /// Gets the dowloaded file base code.
        /// </summary>
        /// <param name="jobId">JobId identifier.</param>
        /// <param name="fileName">File name to be downloaded.</param>
        /// <returns>Return downloaded file object.</returns>
        [Route("{jobId:int}/download")]
        [HttpGet]
        public IActionResult GetCodeListTypes([FromRoute] int jobId, [FromQuery] string fileName)
        {
            OshaReportQueueHelper oshaReportQueueHelper = new OshaReportQueueHelper(this.UserLogin, this.ConnectionStrings, this.Configuration);
            OshaReport documentOut = oshaReportQueueHelper.DownloadOshaReportQueue(jobId, fileName, this.oshaReportAdaptor);
            return this.Ok(documentOut);
        }
    }
}
