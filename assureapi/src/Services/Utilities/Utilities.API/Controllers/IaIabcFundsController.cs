// <copyright file="IaIabcFundsController.cs" company="PlaceholderCompany">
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
    using Utilities.Application.Models.IAIABCFunds;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// IAIABCFundsController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class IaIabcFundsController : NonFdmBaseController
    {
        /// <summary>
        /// The IAIABCFunds Interface.
        /// </summary>
        private readonly IIaIabcFunds iIAIABCFunds;

        /// <summary>
        /// Initializes a new instance of the <see cref="IaIabcFundsController"/> class.
        /// </summary>
        /// <param name="iIAIABC">The exchangeRateSetup.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public IaIabcFundsController(IIaIabcFunds iIAIABC, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.iIAIABCFunds = iIAIABC ?? throw new ArgumentNullException(nameof(iIAIABC));
        }

        /// <summary>
        /// Gets the iaiabc funds.
        /// </summary>
        /// <returns>IAIABC Funds List.</returns>
        [Route("", Name = "iaiabcfunds_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetIAIABCFunds()
        {
            IaIabcFundsMapping objiaiabcfundsMapping = IaIabcFundsHelper.Get(this.UserLogin, this.Configuration, this.ConnectionStrings, this.iIAIABCFunds);
            return this.Ok(objiaiabcfundsMapping);
        }

        /// <summary>
        /// Gets the iaiabc funds permission links.
        /// </summary>
        /// <returns>Permission links.</returns>
        [Route("permissions", Name = "iaiabcfunds_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetIAIABCFundsPermissions()
        {
            Options options = this.CreateAccessLinks("iaiabcfunds");
            return this.Ok(options);
        }

        /// <summary>
        /// Creates the IAIABC Funds Benifits.
        /// </summary>
        /// <param name="fundsBenifits">The Funds Benifits.</param>
        /// <returns>IAIABC Funds Benifits.</returns>
        [Route("", Name = "iaiabcfunds_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateIAIABCFundsBenefits([FromBody] IaIabcFundsBenifits fundsBenifits)
        {
            fundsBenifits.BenefitsRowId = 0;
            IaIabcFundsBenifits objfunds = IaIabcFundsHelper.SaveFundsBenefits(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.iIAIABCFunds, fundsBenifits);
            return this.Ok(objfunds);
        }

        /// <summary>
        /// Creates the IAIABC Funds Transaction.
        /// </summary>
        /// <param name="fundsTransaction">The Funds Transaction.</param>
        /// <returns>IAIABC Funds Transaction.</returns>
        [Route("fundstransaction", Name = "iaiabcfunds_transact_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult CreateIAIABCFundsTransaction([FromBody] IaIabcFundsPtdType fundsTransaction)
        {
            fundsTransaction.PaidToDatRowId = 0;
            IaIabcFundsPtdType objfunds = IaIabcFundsHelper.SaveFundsTransaction(this.UserLogin, this.ClientId, this.Configuration, this.ConnectionStrings, this.iIAIABCFunds, fundsTransaction);
            return this.Ok(objfunds);
        }

        /// <summary>
        /// Deletes the IAIABC Benefits Funds.
        /// </summary>
        /// <param name="rowId">The benefits identifier.</param>
        /// <returns>Delete IAIABC Benifits Funds.</returns>
        [Route("fundsbenifits/{rowId:int}", Name = "iaiabcfunds_benefits_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteIaIabcFundsBenefits([FromRoute] int rowId)
        {
            bool success;
            success = IaIabcFundsHelper.DeleteIaIabcFundsBenefits(this.UserLogin, this.Configuration, this.ConnectionStrings, this.iIAIABCFunds, rowId);
            return this.Ok(success);
        }

        /// <summary>
        /// Deletes the IAIABC Transaction Funds.
        /// </summary>
        /// <param name="rowId">The Transaction identifier.</param>
        /// <returns>Delete IAIABC Transaction Funds.</returns>
        [Route("fundstransaction/{rowId:int}", Name = "iaiabcfunds_transact_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteIaIabcFundsTransaction([FromRoute] int rowId)
        {
            bool success;
            success = IaIabcFundsHelper.DeleteIaIabcFundsTransaction(this.UserLogin, this.Configuration, this.ConnectionStrings, this.iIAIABCFunds, rowId);
            return this.Ok(success);
        }
    }
}
