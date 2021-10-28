// <copyright file="OshaReportsQueueController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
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
        [Route("", Name = "oshareportsqueue_view")]
        [HttpGet]
        public IActionResult GetReportsInQueue()
        {
            OshaReportQueueHelper oshaReportQueueHelper = new OshaReportQueueHelper(this.UserLogin, this.ConnectionStrings);
            string type = "adminreportqueue";
            OshaReports objreport = oshaReportQueueHelper.GetOshaReportQueue(type, this.oshaReportAdaptor);
            return this.Ok(objreport);
        }

        /// <summary>
        /// OshaReportsQueue_delete.
        /// </summary>
        /// <param name="jobId">The  maximum rate.</param>
        /// <returns>delete OSHA Report queue.</returns>
        [Route("{jobId:int}", Name = "oshareportsqueue_delete")]
        [HttpDelete]
        public IActionResult DeleteReport([FromRoute] int jobId)
        {
            OshaReportQueueHelper oshaReportQueueHelper = new OshaReportQueueHelper(this.UserLogin, this.ConnectionStrings);
            bool isDeleted = oshaReportQueueHelper.DeleteOshaReportQueue(jobId, this.oshaReportAdaptor);
            return new OkObjectResult(isDeleted);
        }
    }
}
