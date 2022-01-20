// <copyright file="OshaAvailableReportsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;

    /// <summary>
    /// Osha Available Reports in Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class OshaAvailableReportsController : NonFdmBaseController
    {
        /// <summary>
        /// The oshaAvailableReportAdaptor Interface.
        /// </summary>
        private readonly IOshaAvailableReportAdaptor oshaAvailableReportAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="OshaAvailableReportsController"/> class.
        /// </summary>
        /// <param name="oshaAvailableRptAdaptor">The OshaAvailableReportAdaptor.</param>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="commonService">The commonService.</param>
        public OshaAvailableReportsController(IOshaAvailableReportAdaptor oshaAvailableRptAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.oshaAvailableReportAdaptor = oshaAvailableRptAdaptor ?? throw new ArgumentNullException(nameof(oshaAvailableRptAdaptor));
        }

        /// <summary>
        /// GetOshaAvailableReports.
        /// </summary>
        /// <returns>List of OSHA Available Report.</returns>
        [Route("", Name = "oshaavailablereports_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetOshaAvailableReports()
        {
            OshaAvailableReportList oshaAvailableReportsListResponse = OshaAvailableReportsHelper.GetOshaAvailableReports(this.UserLogin, this.Configuration, this.ConnectionStrings, this.oshaAvailableReportAdaptor);
            AvailableOshaReports objOshaReports = new AvailableOshaReports
            {
                Embedded = oshaAvailableReportsListResponse,
                Options = this.CreateAccessLinks("oshaavailablereports"),
            };
            return this.Ok(objOshaReports);
        }

        /// <summary>
        /// Get OSHA Available Reports For Download.
        /// </summary>
        /// <param name="reportId">The report Id.</param>
        /// <returns>GetcOSHA Available Reports By Id.</returns>
        [Route("{reportId}/download")]
        [HttpGet]
        public IActionResult GetOshaAvailableReportsById(int reportId)
        {
            DownloadReport downloadReportResponse = OshaAvailableReportsHelper.GetOshaAvailableReportsById(this.UserLogin, this.Configuration, this.ConnectionStrings, this.oshaAvailableReportAdaptor, reportId);
            return this.Ok(downloadReportResponse);
        }
    }
}
