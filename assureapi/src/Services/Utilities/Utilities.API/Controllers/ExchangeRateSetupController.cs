// <copyright file="ExchangeRateSetupController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// ExchangeRateSetupController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]

    public class ExchangeRateSetupController : NonFdmBaseController
    {
        /// <summary>
        /// The  exchange rate setup interface.
        /// </summary>
        private readonly IExchangeRateSetup exchangerate;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExchangeRateSetupController"/> class.
        /// </summary>
        /// <param name="exchangeRateSetup">The exchangeRateSetup.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The common service.</param>
        public ExchangeRateSetupController(IExchangeRateSetup exchangeRateSetup, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.exchangerate = exchangeRateSetup ?? throw new ArgumentNullException(nameof(exchangeRateSetup));
        }

        /// <summary>
        /// Gets the exchange rates.
        /// </summary>
        /// <returns>ExchangeRate List.</returns>
        [Route("", Name = "exchangeratesetup_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMultiCurrency()
        {
            string format = "all";
            ExchangeRateMapping objExchangeRateMapping = new ExchangeRateMapping();
            List<ExchangeRateSetup> currencylist;
            LocalCache objCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.Configuration, this.ConnectionStrings);
            currencylist = this.exchangerate.GetMultiCurrency(this.UserLogin, objCache);
            objExchangeRateMapping.Embedded = new ExchangeRateSetupList() { ExchangeRateSetups = currencylist };
            int listCount = (currencylist != null) ? currencylist.Count : 0;
            objExchangeRateMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            objExchangeRateMapping.Options = this.CreateAccessLinks("exchangeratesetup");
            return new OkObjectResult(objExchangeRateMapping);
        }

        /// <summary>
        /// Creates the exchange rate.
        /// </summary>
        /// <param name="exchangeratesetup">The  exchange rate object.</param>
        /// <returns>Exchange Rate.</returns>
        [Route("", Name = "exchangeratesetup_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateExchangeRate([FromBody] ExchangeRateSetup exchangeratesetup)
        {
            ExchangeRateSetup objExchangeRateSetup = this.exchangerate.CreateExchangeRate(exchangeratesetup, this.UserLogin);
            return new OkObjectResult(objExchangeRateSetup);
        }

        /// <summary>
        /// Deletes the exchange rate.
        /// </summary>
        /// <param name="rowId">The rate identifier.</param>
        /// <returns>Delete Exchange Rate.</returns>
        [Route("{rowId:int}", Name = "exchangeratesetup_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteExchangeRate([FromRoute] int rowId)
        {
            this.exchangerate.DeleteExchangeRate(rowId, this.UserLogin);
            return new OkObjectResult(true);
        }

        /// <summary>
        /// Updates the exchange rate.
        /// </summary>
        /// <param name="rowId">Row Id.</param>
        /// <param name="exchangeratesetup">The  exchange rate object.</param>
        /// <returns>Update exchange rate.</returns>
        [Route("{rowId:int}", Name = "exchangeratesetup_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateExchangeRate([FromRoute] int rowId, [FromBody] ExchangeRateSetup exchangeratesetup)
        {
            ExchangeRateSetup objExchangeRateSetup = this.exchangerate.UpdateExchangeRate(rowId, exchangeratesetup, this.UserLogin);
            return new OkObjectResult(objExchangeRateSetup);
        }
    }
}