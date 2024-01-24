// <copyright file="DetailSummaryController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using Claims.Core;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.DetailSummary;

    /// <summary>
    /// DetailSummaryController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class DetailSummaryController : NonFdmBaseController
    {
        private readonly IDetailSummary idetailsummary;

        /// <summary>
        /// Initializes a new instance of the <see cref="DetailSummaryController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        /// <param name="logger">Logger service.</param>
        /// <param name="idetailsummary">Interface.</param>
        public DetailSummaryController(ISharedServices sharedServices, ICommonService commonService, IDetailSummary idetailsummary)
            : base(sharedServices, commonService)
        {
            this.idetailsummary = idetailsummary;
        }

        /// <summary>
        /// Gets the Grid state.
        /// </summary>
        /// <param name="objCustomModel">The Detailed summary parameters.</param>
        /// <returns>Summary report.</returns>
        [HttpPost]
        [Route("grid/state", Name = "grid_view")]
        public IActionResult GetDetailSummaryResult(QueryParameterModel objCustomModel)
        {
            DetailSummaryHelper detailsummary = new ();
            GridColumnResult objResponse = detailsummary.GetDetailSummaryResult(objCustomModel, this.UserLogin, this.idetailsummary);
            return this.Ok(JsonConvert.SerializeObject(objResponse));
        }

        /// <summary>
        /// Gets the Detailed summary report.
        /// </summary>
        /// <param name="objCustomModel">The Detailed summary parameters.</param>
        /// <returns>Summary report.</returns>
        [HttpPost]
        [Route("getQueryData", Name = "summaryreport_view")]
        public IActionResult GetQueryData(QueryParameterModel objCustomModel)
        {
            DetailSummaryHelper detailsummary = new ();
            DetailSummaryList objResponse = detailsummary.GetQueryData(objCustomModel, this.UserLogin, this.idetailsummary);
            return this.Ok(objResponse);
        }
    }
}