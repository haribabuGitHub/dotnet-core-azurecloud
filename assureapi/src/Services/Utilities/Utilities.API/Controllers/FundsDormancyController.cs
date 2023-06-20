// <copyright file="FundsDormancyController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.FundsDormancy;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    ///  FundsDormancyController.
    /// </summary>
    [Route("fundsdormancy")]
    [ApiController]

    public class FundsDormancyController : NonFdmBaseController
    {
        /// <summary>
        /// The fundsDormancyAdaptor Interface.
        /// </summary>
        private readonly IFundsDormancySetup fundsDormancyAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="FundsDormancyController"/> class.
        /// </summary>
        /// <param name="fundsDormancySetup">The funds dormancy adaptor.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public FundsDormancyController(
          IFundsDormancySetup fundsDormancySetup, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.fundsDormancyAdaptor = fundsDormancySetup ?? throw new ArgumentNullException(nameof(fundsDormancySetup));
        }

        /// <summary>
        /// Gets the funds dormancy.
        /// </summary>
        /// <returns>FundsDormancy List.</returns>
        [Route("", Name = "fundsdormancy_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "paymentparameter")]
        public IActionResult GetFundsDormancy()
        {
            FundsDormancyMapping objFundsDormancyMapping = FundsDormancyHelper.GetFundsDormancyList(this.UserLogin, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.fundsDormancyAdaptor);
            objFundsDormancyMapping.Options = this.CreateAccessLinks("fundsdormancy");
            return this.Ok(objFundsDormancyMapping);
        }

        /// <summary>
        /// Creates the fundsdormancy.
        /// </summary>
        /// <param name="fundsdormancysetup">The funds dormancy object.</param>
        /// <returns>Newly Created funds dormancy object.</returns>
        [Route("", Name = "fundsdormancy_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "paymentparameter")]
        public IActionResult CreateFundsDormancy([FromBody] FundsDormancy fundsdormancysetup)
        {
            fundsdormancysetup.DormancyRowId = 0;
            FundsDormancy objFundsDormancy = FundsDormancyHelper.SaveFundsDormancy(this.UserLogin, this.ClientId, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.fundsDormancyAdaptor, fundsdormancysetup);
            return this.Ok(objFundsDormancy);
        }

        /// <summary>
        /// Deletes the funds dormancy.
        /// </summary>
        /// <param name="dormancyrowId">The rowid identifier.</param>
        /// <returns>Delete Funds Dormancy.</returns>
        [Route("{dormancyrowId:int}", Name = "dormancyrowId_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "paymentparameter")]
        public IActionResult DeleteFundsDormancy([FromRoute] int dormancyrowId)
        {
            bool success;
            success = FundsDormancyHelper.DeleteFundsDormancy(this.UserLogin, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.fundsDormancyAdaptor, dormancyrowId);
            return this.Ok(success);
        }

        /// <summary>
        /// Updates the fundsdormancy.
        /// </summary>
        /// <param name="dormancyrowId">Row Id.</param>
        /// <param name="fundsdormancysetup">The fundsdormancysetup.</param>
        /// <returns>Update fundsdormancy.</returns>
        [Route("{dormancyrowId:int}", Name = "fundsdormancy_edit")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "paymentparameter")]
        public IActionResult UpdateFundsDormancy([FromRoute] int dormancyrowId, [FromBody] FundsDormancy fundsdormancysetup)
        {
            fundsdormancysetup.DormancyRowId = dormancyrowId;
            FundsDormancy objExchangeRateSetup = FundsDormancyHelper.UpdateFundsDormancy(this.UserLogin, this.ClientId, this.Configuration, this.UserLogin.objRiskmasterDatabase.ConnectionString, this.fundsDormancyAdaptor, dormancyrowId, fundsdormancysetup);
            return this.Ok(objExchangeRateSetup);
        }
    }
}