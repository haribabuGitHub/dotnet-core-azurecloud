// <copyright file="FLMaxRateController.cs" company="DXC">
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
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models;

    /// <summary>
    ///  FLMaxRateSetupController.
    /// </summary>
    [Route("flmaxrates")]
    [ApiController]
    public class FLMaxRateController : NonFdmBaseController
    {
        /// <summary>The  maximum rate setup interface.</summary>
        private readonly IFLMaxRate fLMaxRateSetup;

        /// <summary>Initializes a new instance of the <see cref="FLMaxRateController" /> class.</summary>
        /// <param name="maxRateSetup">The maximum rate setup.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        /// <exception cref="ArgumentNullException">maxRateSetup.</exception>
        public FLMaxRateController(
          IFLMaxRate maxRateSetup, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.fLMaxRateSetup = maxRateSetup ?? throw new ArgumentNullException(nameof(maxRateSetup));
        }

        /// <summary>Gets the maximum rates.</summary>
        /// <returns>MaxRate List.</returns>
        [Route("", Name = "flmaxrate_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMaxRates()
        {
            List<FLMaxRate> objfLMaxRateSetupList = this.fLMaxRateSetup.GetMaxRates(this.UserLogin);
            string format = "all";
            FLMaxRateMapping objMaxRateMapping = new FLMaxRateMapping();
            int recordCount = (objfLMaxRateSetupList != null) ? objfLMaxRateSetupList.Count : 0;
            objMaxRateMapping.Embedded = new FLMaxRateList() { FLMaxRates = objfLMaxRateSetupList?.OrderBy(x => x.Year).ToList() };
            objMaxRateMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, recordCount, this.HttpContextAccessor, recordCount, this.Configuration, format);
            objMaxRateMapping.Options = this.CreateAccessLinks("flmaxrate");
            return new OkObjectResult(objMaxRateMapping);
        }

        /// <summary>Gets the maximum rate.</summary>
        /// <param name="rateId">The rate identifier.</param>
        /// <returns>
        ///    Maximum rate object.
        /// </returns>
        [Route("{rateId:int}", Name = "flmaximumrate_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetMaxRate([FromRoute] int rateId)
        {
            FLMaxRate objfLMaxRateSetup = this.fLMaxRateSetup.GetMaxRate(rateId, this.UserLogin);
            return new OkObjectResult(objfLMaxRateSetup);
        }

        /// <summary>Deletes the maximum rate.</summary>
        /// <param name="rateId">The rate identifier.</param>
        /// <returns>
        ///   <br />
        /// </returns>
        [Route("{rateId:int}", Name = "flmaxrate_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteMaxRate([FromRoute] int rateId)
        {
            this.fLMaxRateSetup.DeleteMaxRate(rateId, this.UserLogin);
            return new OkObjectResult(true);
        }

        /// <summary>Creates the maximum rate.</summary>
        /// <param name="fLMaxRateSetup">The  maximum rate object.</param>
        /// <returns>Newly Created maximum rate object.</returns>
        [Route("", Name = "flmaxrate_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateMaxRate([FromBody] FLMaxRate fLMaxRateSetup)
        {
            FLMaxRate objfLMaxRateSetup = this.fLMaxRateSetup.CreateMaxRate(fLMaxRateSetup, this.UserLogin);
            return new OkObjectResult(objfLMaxRateSetup);
        }

        /// <summary>Updates the maximum rate.</summary>
        /// <param name="fLMaxRateSetup">The  maximum rate object.</param>
        /// <param name="rateId">The  maximum rate.</param>
        /// <returns>Updated maximum rate object.</returns>
        [Route("{rateId:int}", Name = "flmaxrate_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateMaxRate([FromBody] FLMaxRate fLMaxRateSetup, [FromRoute] int rateId)
        {
            FLMaxRate objfLMaxRateSetup = this.fLMaxRateSetup.UpdateMaxRate(rateId, fLMaxRateSetup, this.UserLogin);
            return new OkObjectResult(objfLMaxRateSetup);
        }
    }
}