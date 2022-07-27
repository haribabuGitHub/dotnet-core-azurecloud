// <copyright file="PolicyCodeMappingController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.PolicyCodeMapping;
    using Utilities.Infrastructure;

    /// <summary>
    /// PolicyCodeMappingController  Controller.
    /// </summary>
    [Route("policycodemapping")]
    [ApiController]
    [Authorize]
    public class PolicyCodeMappingController : NonFdmBaseController
    {
        /// <summary>
        /// The IPolicyCodeMappingAdaptor Interface.
        /// </summary>
        private readonly IPolicyCodeMappingAdaptor policyCodeMappingAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PolicyCodeMappingController"/> class.
        /// </summary>
        /// <param name="policyCodeMappingAdaptor">policyCodeMappingAdaptor.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public PolicyCodeMappingController(
            IPolicyCodeMappingAdaptor policyCodeMappingAdaptor,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.policyCodeMappingAdaptor = policyCodeMappingAdaptor ?? throw new ArgumentNullException(nameof(policyCodeMappingAdaptor));
        }

        /// <summary>
        /// GetPolicycodemapping.
        /// </summary>
        /// <returns>List of policySystemList.</returns>
        [HttpGet]
        [Route("", Name = "policycodemapping_view")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetPolicycodemapping()
        {
            PolicyCodeMapping policyCodeMappingList = new PolicyCodeMapping();
            PolicySystem policySystemList = PolicyCodeMappingHelper.GetPolicySystemList(this.policyCodeMappingAdaptor, this.UserLogin);
            policyCodeMappingList.PolicySystemList = policySystemList.PolicySystemList;
            policyCodeMappingList.PolicySystem = policySystemList.DefaultPolicySystem;
            policyCodeMappingList.CodeTypeList = PolicyCodeMappingHelper.GetCodesTypes(this.policyCodeMappingAdaptor, this.UserLogin, policySystemList.DefaultPolicySystem);
            policyCodeMappingList.CodeType = policyCodeMappingList.CodeTypeList.Count > 0 ? policyCodeMappingList.CodeTypeList[0].Value : null;
            CodeDetailsMapping codeDetails = PolicyCodeMappingHelper.GetCodeDetails(this.policyCodeMappingAdaptor, this.UserLogin, policySystemList.DefaultPolicySystem, policyCodeMappingList.CodeType);
            policyCodeMappingList.AssureClaimsCodesList = codeDetails.RMCodes;
            policyCodeMappingList.PolicySystemInterfaceCodesList = codeDetails.PolicySysCodes;
            policyCodeMappingList.IsClaimType = codeDetails.IsClaimType;
            policyCodeMappingList.AssureClaimsCodes = codeDetails.RMCodes.Count > 0 ? codeDetails.RMCodes[0].Value : null;
            policyCodeMappingList.PolicySystemInterfaceCodes = codeDetails.PolicySysCodes.Count > 0 ? codeDetails.PolicySysCodes[0].Value : null;
            policyCodeMappingList.ClaimTypesList = PolicyCodeMappingHelper.GetClaimTypes(this.policyCodeMappingAdaptor, this.UserLogin);
            policyCodeMappingList.ClaimTypes = policyCodeMappingList.ClaimTypesList.Count > 0 ? policyCodeMappingList.ClaimTypesList[0].Value : null;

            return this.Ok(policyCodeMappingList);
        }

        /// <summary>
        /// Gets Code Types.
        /// </summary>
        /// <param name="policySystemCode">policySystemCode.</param>
        /// <returns>codeTypeList.</returns>
        [HttpGet]
        [Route("policy/{policySystemCode}", Name = "policycodemappingcodetypes_view")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetCodeTypes([FromRoute] string policySystemCode)
        {
            PolicySystemTypeDetailList policySystemTypeDetailList = new PolicySystemTypeDetailList
            {
                CodeTypeList = PolicyCodeMappingHelper.GetCodesTypes(this.policyCodeMappingAdaptor, this.UserLogin, policySystemCode),
                ClaimTypesList = PolicyCodeMappingHelper.GetClaimTypes(this.policyCodeMappingAdaptor, this.UserLogin),
            };
            return this.Ok(policySystemTypeDetailList);
        }

        /// <summary>
        /// Gets Code Details.
        /// </summary>
        /// <param name="policySystemCode">policySystemCode.</param>
        /// <param name="codeType">codeType.</param>
        /// <returns>codeDetails.</returns>
        [HttpGet]
        [Route("policy/{policySystemCode}/code/{codeType}", Name = "policycodemappingcodedetails_view")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetCodeDetails([FromRoute] string policySystemCode, [FromRoute] string codeType)
        {
            CodeTypeDetailList codeTypeDetailList = new CodeTypeDetailList();
            CodeDetailsMapping codeDetails = PolicyCodeMappingHelper.GetCodeDetails(this.policyCodeMappingAdaptor, this.UserLogin, policySystemCode, codeType);
            codeTypeDetailList.AssureClaimsCodesList = codeDetails.RMCodes;
            codeTypeDetailList.PolicySystemInterfaceCodesList = codeDetails.PolicySysCodes;
            codeTypeDetailList.IsClaimType = codeDetails.IsClaimType;
            codeTypeDetailList.ClaimTypesList = PolicyCodeMappingHelper.GetClaimTypes(this.policyCodeMappingAdaptor, this.UserLogin);
            return this.Ok(codeTypeDetailList);
        }

        /// <summary>
        /// Get Grid Data.
        /// </summary>
        /// <param name="policySystemCode">policySystemCode.</param>
        /// <param name="codeType">codeType.</param>
        /// <returns>Grid list.</returns>
        [HttpGet]
        [Route("{policySystemCode}/code/{codeType}", Name = "getgriddata")]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "policyinterfacesettings")]
        public IActionResult GetGridData([FromRoute] string policySystemCode, [FromRoute] string codeType)
        {
            CodeDetailsMapping codeDetails = PolicyCodeMappingHelper.GetCodeDetails(this.policyCodeMappingAdaptor, this.UserLogin, policySystemCode, codeType);
            return this.Ok(codeDetails);
        }

        /// <summary>Saves the mapping.</summary>
        /// <param name="policyCodeMapping">The save policy code mapping model.</param>
        /// <returns>
        ///   Empty object.
        /// </returns>
        [HttpPost]
        [Route("", Name = "policycodemapping_update")]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyinterfacesettings")]
        public IActionResult SaveMapping([FromBody] PolicyCodeMapping policyCodeMapping)
        {
            bool returnStatus = PolicyCodeMappingHelper.SavePolicyCodeMapping(this.policyCodeMappingAdaptor, this.UserLogin, policyCodeMapping);
            return this.Ok(returnStatus);
        }

        /// <summary>
        /// Deletes the mapping.
        /// </summary>
        /// <param name="rowId">acordFormCode.</param>
        /// <returns>Return status.</returns>
        [HttpDelete]
        [Route("rowId/{rowId:int}", Name = "policycodemapping_delete")]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "policyinterfacesettings")]
        public IActionResult DeleteMapping([FromRoute] int rowId)
        {
            bool returnStatus = PolicyCodeMappingHelper.DeletePolicyCodeMapping(this.policyCodeMappingAdaptor, this.UserLogin, rowId);
            return this.Ok(returnStatus);
        }
    }
}