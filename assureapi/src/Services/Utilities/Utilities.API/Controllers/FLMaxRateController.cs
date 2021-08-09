// <copyright file="FLMaxRateController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Claims.Common;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Utilities.API.Handlers.AccessHandler;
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

        /// <summary>The configuration keys.</summary>
        private readonly IConfiguration configKeys;

        /// <summary>the httpContextAccessor. </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>Initializes a new instance of the <see cref="FLMaxRateController" /> class.</summary>
        /// <param name="maxRateSetup">The maximum rate setup.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        /// <param name="hostingEnv">The hosting env.</param>
        /// <param name="actionDescriptorProvider">The action descriptor provider.</param>
        /// <param name="fileProvider">The file provider.</param>
        /// <param name="commonService">The common service.</param>
        /// <exception cref="ArgumentNullException">maxRateSetup.</exception>
        public FLMaxRateController(
          IFLMaxRate maxRateSetup, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hostingEnv, IActionDescriptorCollectionProvider actionDescriptorProvider, IFileProvider fileProvider, ICommonService commonService)
           : base(configuration, connectionStringProvider, hostingEnv, actionDescriptorProvider, httpContextAccessor, fileProvider, commonService)
        {
            this.fLMaxRateSetup = maxRateSetup ?? throw new ArgumentNullException(nameof(maxRateSetup));
            this.configKeys = configuration;
            this.httpContextAccessor = httpContextAccessor;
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
            objMaxRateMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, recordCount, this.httpContextAccessor, recordCount, this.configKeys, format);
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
        /// <param name="rateId">The  maximum rate.</param>
        /// <param name="fLMaxRateSetup">The  maximum rate object.</param>
        /// <returns>Updated maximum rate object.</returns>
        [Route("{rateId:int}", Name = "flmaxrate_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateMaxRate([FromRoute] int rateId, [FromBody] FLMaxRate fLMaxRateSetup)
        {
            FLMaxRate objfLMaxRateSetup = this.fLMaxRateSetup.UpdateMaxRate(rateId, fLMaxRateSetup, this.UserLogin);
            return new OkObjectResult(objfLMaxRateSetup);
        }
    }
}