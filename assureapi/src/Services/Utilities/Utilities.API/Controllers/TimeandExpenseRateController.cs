// <copyright file="TimeandExpenseRateController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Cache;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.TimeandExpenseRate;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// TimeandExpenseRateController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class TimeandExpenseRateController : NonFdmBaseController
    {
        /// <summary>
        /// The timeandexpenserate interface.
        /// </summary>
        private readonly ITimeandExpenseRate itimeandExpenseRate;

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeandExpenseRateController"/> class.
        /// </summary>
        /// <param name="timeandexpenserate">The timeandexpenserate.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The common service.</param>
        public TimeandExpenseRateController(ITimeandExpenseRate timeandexpenserate, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.itimeandExpenseRate = timeandexpenserate ?? throw new ArgumentNullException(nameof(timeandexpenserate));
        }

        /// <summary>
        /// Gets the time and expense rates.
        /// </summary>
        /// <returns>time and expense rate List.</returns>
        [Route("", Name = "timeandexpenserate_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTimeandExpense()
        {
            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                TimeandExpenseRateMapping objMapping = TimeandExpenseRateHelper.GetTimeandExpense(this.UserLogin, objCache, this.itimeandExpenseRate);
                objMapping.Options = this.CreateAccessLinks("timeandexpenserate");
                return this.Ok(objMapping);
            }
        }

        /// <summary>
        /// Creates the time and expense rate table.
        /// </summary>
        /// <param name="timeandExpense">The time and expense rate.</param>
        /// <returns>saves time and expense rate table.</returns>
        [Route("", Name = "timeandexpenserate_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateTimeandExpense([FromBody] TimeandExpenseRate timeandExpense)
        {
            TimeandExpenseRate timeandExpenseRate = TimeandExpenseRateHelper.CreateTimeandExpense(this.UserLogin, this.itimeandExpenseRate, timeandExpense);
            return this.Ok(timeandExpenseRate);
        }

        /// <summary>
        /// Creates the time and expense rate table.
        /// </summary>
        /// <param name="id">cust Id.</param>
        /// <param name="rates">The time and expense rate.</param>
        /// <returns>updates time and expense rate table.</returns>
        [Route("{id:int}", Name = "timeandexpenserate_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateTimeandExpense([FromRoute] int id, [FromBody] TimeandExpenseRate rates)
        {
            TimeandExpenseRate objmapping = TimeandExpenseRateHelper.UpdateTimeandExpense(this.UserLogin, this.itimeandExpenseRate, id, rates);
            return this.Ok(objmapping);
        }

        /// <summary>
        /// Deletes the time and expense rate table.
        /// </summary>
        /// <param name="rateid">The time and expense rate Id.</param>
        /// <returns>deletes time and expense rate table.</returns>
        [Route("{rateId:int}", Name = "timeandexpenserate_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteTimeandExpense([FromRoute] int rateid)
        {
            TimeandExpenseRateHelper.DeleteTimeandExpense(this.UserLogin, this.itimeandExpenseRate, rateid);
            return this.Ok(true);
        }

        /// <summary>
        /// Gets the rate details.
        /// </summary>
        /// <param name="id">The rate ID.</param>
        /// <returns>rate details List.</returns>
        [Route("{id:int}", Name = "ratedetails_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetRateDetails([FromRoute] int id)
        {
            using (LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings))
            {
                RateTableDetailsMapping objMapping = TimeandExpenseRateHelper.GetRateDetails(this.UserLogin, objCache, this.itimeandExpenseRate, id);
                return this.Ok(objMapping);
            }
        }

        /// <summary>
        /// Creates the rate details.
        /// </summary>
        /// <param name="id">The time and expense rate ID.</param>
        /// <param name="rates">The rate details.</param>
        /// <returns>saves time and expense rate table.</returns>
        [Route("{id:int}/ratedetails", Name = "ratedetails_create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateRateDetails([FromRoute] int id, [FromBody] RateTable rates)
        {
            RateTable ratedetails = TimeandExpenseRateHelper.CreateRateDetails(this.UserLogin, this.itimeandExpenseRate, id, rates);
            return this.Ok(ratedetails);
        }

        /// <summary>
        /// Updates the rate details.
        /// </summary>
        /// <param name="custId">The cust Id.</param>
        /// <param name="id">The rate Id.</param>
        /// <param name="rates">The Rate details.</param>
        /// <returns>saves rate details.</returns>
        [Route("{custId:int}/ratedetails/{id}", Name = "ratedetails_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateRateDetails([FromRoute] int custId, [FromRoute] int id, [FromBody] RateTable rates)
        {
            RateTable objmapping = TimeandExpenseRateHelper.UpdateRateDetails(this.UserLogin, this.itimeandExpenseRate, custId, id, rates);
            return this.Ok(objmapping);
        }

        /// <summary>
        /// Deletes the rate details.
        /// </summary>
        /// <param name="rateid">The rate Id.</param>
        /// <returns>deletes rate details.</returns>
        [Route("ratedetails/{rateId:int}", Name = "ratedetails_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteRate([FromRoute] int rateid)
        {
            TimeandExpenseRateHelper.DeleteRate(this.UserLogin, this.itimeandExpenseRate, rateid);
            return this.Ok(true);
        }
    }
}