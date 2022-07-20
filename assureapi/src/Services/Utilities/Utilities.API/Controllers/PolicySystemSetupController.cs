// <copyright file="PolicySystemSetupController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.PolicySystemSetup;
    using Utilities.Application.Models;
    using Utilities.Application.Models.PolicySystemSetup;
    using Utilities.Application.Models.Supplements;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.PolicySystemSetup;

    /// <summary>
    /// Policy System Setup Controller.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class PolicySystemSetupController : NonFdmBaseController
    {
        /// <summary>
        /// The setUpPolicySystemAdaptor Interface.
        /// </summary>
        private readonly ISetUpPolicySystemAdaptor setUpPolicySystemAdaptor;

        /// <summary>
        /// The page size.
        /// </summary>
        private readonly int recordPerPage = 10;

        private readonly ISecurityAdaptor securityAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="PolicySystemSetupController"/> class.
        /// </summary>
        /// <param name="setUpPolicySysAdaptor">The setUpPolicySysAdaptor.</param>
        /// <param name="securityIAdaptor">The securityIAdaptor.</param>
        /// <param name="sharedServices">The shared service.</param>
        /// <param name="commonService">The commonService.</param>
        public PolicySystemSetupController(ISetUpPolicySystemAdaptor setUpPolicySysAdaptor, ISecurityAdaptor securityIAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.setUpPolicySystemAdaptor = setUpPolicySysAdaptor ?? throw new ArgumentNullException(nameof(setUpPolicySysAdaptor));
            this.securityAdaptor = securityIAdaptor ?? throw new ArgumentNullException(nameof(securityIAdaptor));
        }

        /// <summary>
        /// GetPolicySystemSetupList.
        /// </summary>
        /// <returns>List of Policy System Setup.</returns>
        [Route("", Name = "policysystemsetup_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPolicySystemSetupList()
        {
            PolicySystemSetupMapping policySystemSetupMapping = new PolicySystemSetupMapping();
            RequestParmaHelper.ProcessQueryData(this.Request, this.recordPerPage, out string format, out int pageSize, out int start);
            PolicySystemList policySystemListResponse = SetUpPolicySystemHelper.GetPolicySystemList(0, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor, pageSize, start);
            if (policySystemListResponse != null)
            {
                policySystemSetupMapping.Embedded = policySystemListResponse;
                start--;
                policySystemSetupMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, policySystemListResponse.PageSize, this.HttpContextAccessor, policySystemListResponse.TotalRecords, this.Configuration, format);
                policySystemSetupMapping.Options = this.CreateAccessLinks("policysystemsetup");
            }

            return this.Ok(policySystemSetupMapping);
        }

        /// <summary>
        /// RefreshPolicySystems.
        /// </summary>
        /// <returns>bool.</returns>
        [Route("refreshpolicysystems", Name = "refreshpolicysystems")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult RefreshPolicySystems()
        {
            bool bResult;
            bResult = SetUpPolicySystemHelper.RefreshPolicySystems(this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            return this.Ok(bResult);
        }

        /// <summary>
        /// Delete.
        /// </summary>
        /// <param name="policysysid">policysysid.</param>
        /// <returns>bool.</returns>
        [Route("{policysysid:int}", Name = "deletepolicysystem")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeletePolicySystem([FromRoute] int policysysid)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            bool returnStatus = SetUpPolicySystemHelper.Delete(policysysid, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            if (returnStatus)
            {
                SuccessResponse successResponse = new SuccessResponse()
                {
                    MsgStatus = new MsgStatus() { MsgStatusCd = "success" },
                };
                return this.Ok(successResponse);
            }
            else
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// SavePolicySystemSetup.
        /// </summary>
        /// <param name="policySystemModel">policySystemModel.</param>
        /// <returns>bool.</returns>
        [Route("SavePolicySystemSetup", Name = "policysystemsetup_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SavePolicySystemSetup([FromBody] PolicySystemModel policySystemModel)
        {
            int policySystemId = 0;
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);
            bool returnStatus = SetUpPolicySystemHelper.Save(ref policySystemId, policySystemModel, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            if (returnStatus)
            {
                policySystemModel.PolicySystemId = Conversion.ConvertObjToStr(policySystemId);
                return this.Ok(policySystemModel);
            }
            else
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// Update Password.
        /// </summary>
        /// <param name="policySystemModel">policySystemModel.</param>
        /// <returns>bool.</returns>
        [Route("updatepassword", Name = "updatepassword")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdatePassword([FromBody] PolicySystemModel policySystemModel)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(this.ClientId);

            bool returnStatus = SetUpPolicySystemHelper.UpdatePassword(policySystemModel, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            if (returnStatus)
            {
                SuccessResponse successResponse = new SuccessResponse()
                {
                    MsgStatus = new MsgStatus() { MsgStatusCd = "success" },
                };
                return this.Ok(successResponse);
            }
            else
            {
                return this.Ok(businessAdaptorErrors);
            }
        }

        /// <summary>
        /// ValidatePolicyDsn.
        /// </summary>
        /// <param name="validationTemplateModel">validationTemplateModel.</param>
        /// <returns>bool.</returns>
        [Route("validatepolicydsn", Name = "validatepolicydsn")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult ValidatePolicyDsn(ValidationTemplateModel validationTemplateModel)
        {
            validationTemplateModel = SetUpPolicySystemHelper.ValidatePolicyDsn(validationTemplateModel, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            return this.Ok(validationTemplateModel);
        }

        /// <summary>
        /// GetDsnDetailById.
        /// </summary>
        /// <param name="policysysid">policysysid.</param>
        /// <param name="dsntype">dsntype.</param>
        /// <returns>bool.</returns>
        [Route("getdsndetailbyid/{policysysid}/{dsntype}", Name = "getdsndetailbyid")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetDsnDetailById([FromRoute] string policysysid, [FromRoute] string dsntype)
        {
            PolicyInterface policyInterface = SetUpPolicySystemHelper.GetDsnDetailById(policysysid, dsntype, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            return this.Ok(policyInterface);
        }

        /// <summary>
        /// GetPolicySystemSetupById.
        /// </summary>
        /// <param name="policysysid">policysysid.</param>
        /// <returns>bool.</returns>
        [Route("getpolicysystemsetupbyid/{policysysid}", Name = "getpolicysystemsetupbyid")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetPolicySystemSetupById([FromRoute] int policysysid)
        {
            PolicySystemSetupMapping policySystemSetupMapping = new PolicySystemSetupMapping();
            RequestParmaHelper.ProcessQueryData(this.Request, this.recordPerPage, out string format, out int pageSize, out int start);
            PolicySystemList policySystemListResponse = SetUpPolicySystemHelper.GetPolicySystemList(policysysid, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor, pageSize, start);
            if (policySystemListResponse != null)
            {
                policySystemSetupMapping.Embedded = policySystemListResponse;
                start--;
                policySystemSetupMapping.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, policySystemListResponse.PageSize, this.HttpContextAccessor, policySystemListResponse.TotalRecords, this.Configuration, format);
                policySystemSetupMapping.Options = this.CreateAccessLinks("policysystemsetup");
            }

            return this.Ok(policySystemSetupMapping);
        }

        /// <summary>
        /// GetVersionInfo.
        /// </summary>
        /// <param name="policysystemtypecode">policysystemtypecode.</param>
        /// <returns>bool.</returns>
        [Route("getversioninfo/{policysystemtypecode}", Name = "getversioninfo")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetVersionInfo([FromRoute]string policysystemtypecode)
        {
            List<VersionMappingModel> versionList = SetUpPolicySystemHelper.GetVersionInfo(policysystemtypecode, this.UserLogin, this.Configuration, this.ConnectionStrings, this.setUpPolicySystemAdaptor);
            return this.Ok(versionList);
        }

        /// <summary>
        /// GetDriverList.
        /// </summary>
        /// <returns>bool.</returns>
        [Route("getdriverlist", Name = "getdriverlist")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetDriverList()
        {
            DbDriverList dbDriverList = SetUpPolicySystemHelper.GetDriverList(this.UserLogin, this.Configuration, this.ConnectionStrings, this.securityAdaptor);
            return this.Ok(dbDriverList);
        }

        /// <summary>
        /// Get the Financial Key.
        /// </summary>
        /// <param name="policysysid">The policysysid.</param>
        /// <returns>True if deleted.</returns>
        [Route("getfinancialkey/{policysysid}", Name = "getfinancialkey")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFinancialKey(int policysysid)
        {
            FinancialKeyModel financialKey = new FinancialKeyModel();
            XmlDocument oFDMPageDom = new XmlDocument();
            string result = this.CallCWSService(PaymentMessageTemplate.GetMessageTemplateForLoad(0, policysysid));
            if (!string.IsNullOrEmpty(result))
            {
                oFDMPageDom.LoadXml(result);
                XmlNode oInstanceNode = oFDMPageDom.SelectSingleNode("/ResultMessage/Document");
                XElement oMessageRespElement = XElement.Parse(oInstanceNode.OuterXml);
                this.BindDataToControl(oMessageRespElement, financialKey);
            }

            return new OkObjectResult(financialKey);
        }
    }
}
