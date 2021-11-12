// <copyright file="ClaimTypeVsAcordFormController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.ClaimTypeVsAcordForm;
    using Utilities.Infrastructure;

    /// <summary>
    /// ClaimTypeVsAcordFormController  Controller.
    /// </summary>
    [Route("claimtypevsacordforms")]
    [ApiController]
    public class ClaimTypeVsAcordFormController : NonFdmBaseController
    {
        /// <summary>
        /// The ClaimTypeVsAcordFormAdaptor Interface.
        /// </summary>
        private readonly IClaimTypeVsAcordFormSetupAdaptor claimTypeVsAcordFormSetupAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimTypeVsAcordFormController"/> class.
        /// </summary>
        /// <param name="claimTypeVsAcordFormSetupAdaptor">claimTypeVsAcordFormSetupAdaptor.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public ClaimTypeVsAcordFormController(
            IClaimTypeVsAcordFormSetupAdaptor claimTypeVsAcordFormSetupAdaptor,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.claimTypeVsAcordFormSetupAdaptor = claimTypeVsAcordFormSetupAdaptor;
        }

        /// <summary>
        /// GetClaimTypeVsAcordForms.
        /// </summary>
        /// <returns>List of ClaimTypeVsAcordForms.</returns>
        [HttpGet]
        [Route("", Name = "claimtypevsacordform_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetClaimTypeVsAcordForms()
        {
            ClaimTypeVsAcordFormMapping claimTypeVsAcordFormMapping;
            string format = "all";
            claimTypeVsAcordFormMapping = ClaimTypeVsAcordFormHelper.GetClaimTypeVsAcordForms(this.claimTypeVsAcordFormSetupAdaptor, this.UserLogin, this.Configuration, this.ConnectionStrings);
            int listCount = (claimTypeVsAcordFormMapping.Embedded.ClaimTypeVsAcordForms != null) ? claimTypeVsAcordFormMapping.Embedded.ClaimTypeVsAcordForms.Count : 0;
            claimTypeVsAcordFormMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), 0, listCount, this.HttpContextAccessor, listCount, this.Configuration, format);
            claimTypeVsAcordFormMapping.Options = this.CreateAccessLinks("claimtypevsacordform");
            return this.Ok(claimTypeVsAcordFormMapping);
        }

        /// <summary>Saves the mapping.</summary>
        /// <param name="claimTypeVsAcordForm">The claim type vs acord form mapping.</param>
        /// <returns>
        ///   Empty object.
        /// </returns>
        [HttpPost]
        [Route("", Name = "claimtypevsacordform_update")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveMapping(ClaimTypeVsAcordForm claimTypeVsAcordForm)
        {
            ClaimTypeVsAcordForm claimTypeVsAcordFormOut = ClaimTypeVsAcordFormHelper.SaveClaimTypeVsAcordForms(this.claimTypeVsAcordFormSetupAdaptor, claimTypeVsAcordForm, this.UserLogin, this.Configuration, this.ConnectionStrings);
            return this.Ok(claimTypeVsAcordFormOut);
        }

        /// <summary>
        /// Deletes the mapping.
        /// </summary>
        /// <param name="acordFormCode">acordFormCode.</param>
        /// <param name="claimTypeCode">claimTypeCode.</param>
        /// <returns>Return status.</returns>
        [HttpDelete]
        [Route("acordFormCode/{acordFormCode:int}/claimTypeCode/{claimTypeCode:int}", Name = "claimtypevsacordform_delete")]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteMapping([FromRoute] int acordFormCode, [FromRoute] int claimTypeCode)
        {
            bool returnStatus = ClaimTypeVsAcordFormHelper.DeleteClaimTypeVsAcordForms(this.claimTypeVsAcordFormSetupAdaptor, this.UserLogin, this.Configuration, this.ConnectionStrings, acordFormCode.ToString(), claimTypeCode.ToString());
            return this.Ok(returnStatus);
        }
    }
}