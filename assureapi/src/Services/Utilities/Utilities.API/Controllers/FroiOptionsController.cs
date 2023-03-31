// <copyright file="FroiOptionsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Collections.Generic;
    using System.Xml.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.FroiOptions;

    /// <summary>
    /// FroiOptionsController Helper Class.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class FroiOptionsController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<FroiOptionsController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="FroiOptionsController"/> class.
        /// </summary>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The commonService.</param>
        public FroiOptionsController(ISharedServices sharedServices, ILogger<FroiOptionsController> logger, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Gets the froi options links.
        /// </summary>
        /// <returns>Permission links.</returns>
        [Route("permissions", Name = "froioptions_permissions")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFroioptionsPermissions()
        {
            Options options = this.CreateAccessLinks("froiOptions");
            return this.Ok(options);
        }

        /// <summary>
        /// Gets the Froi Options Drop down Details.
        /// </summary>
        /// <returns>The Froi Options Drop Down Details.</returns>
        [Route("froioptionsDetails", Name = "froioptions_view1")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFroiOptionsDropDownDetails()
        {
            FroiOptionsModel froiOptionsModel = new FroiOptionsModel();
            FroiJursiOptionsHelper.LoadDropDownListsFroiOptions(froiOptionsModel, this.UserLogin, this.Configuration, this.AuthenticationToken);
            return new OkObjectResult(froiOptionsModel);
        }

        /// <summary>
        /// Gets the Froi Options Details.
        /// </summary>
        /// <returns>The Froi Options Details.</returns>
        [Route("", Name = "froioptions_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFroiOptions()
        {
            FroiOptionsModel froiOptions = new FroiOptionsModel();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplate();
            this.CallCWS("FROIOptionsAdaptor.GetFROIOptions", xmlTemplate, out string sreturnValue, true, true, froiOptions, "froioptions");
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            FroiJursiOptionsHelper.LoadDropDownListsFroiOptions(froiOptions, this.UserLogin, this.Configuration, this.AuthenticationToken);
            FroiOptionsHelper.FillFroiOptionModel(froiOptions, sreturnValue, this.UserLogin);
            return new OkObjectResult(froiOptions);
        }

        /// <summary>
        /// Gets the Filtered Froi Options Details.
        /// </summary>
        /// <param name="orgId"> Organization Id.</param>
        /// <param name="jurisId"> Jurisdiction Id.</param>
        /// <returns>The Filtered Froi Options Details.</returns>
        [Route("{orgId}/{jurisId}", Name = "froioptions_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFilteredFroiOptions([FromRoute] int orgId, [FromRoute] int jurisId)
        {
            FroiOptionsModel froiOptions = new FroiOptionsModel();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplateForFilter(orgId, jurisId);
            this.CallCWS("FROIOptionsAdaptor.GetFROIOptions", xmlTemplate, out string sreturnValue, false, true, froiOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            FroiOptionsHelper.FillFroiOptionModel(froiOptions, sreturnValue, this.UserLogin);
            return new OkObjectResult(froiOptions);
        }

        /// <summary>
        /// Get Froi Option.
        /// </summary>
        /// <param name="rowId">Row Id for Delete.</param>
        /// <returns>Get the Froi Option.</returns>
        [Route("{rowId}", Name = "froioptions_view3")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFroiOption([FromRoute] string rowId)
        {
            FroiOption froiOptions = new FroiOption();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplateWithKey(rowId);
            this.CallCWS("FROIOptionsAdaptor.GetFROIOptions", xmlTemplate, out string sreturnValue, false, true, froiOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            FroiOptionsHelper.SetSearchItem(froiOptions, sreturnValue);
            FroiOptionsHelper.SetALLJurisOrg(froiOptions);
            return new OkObjectResult(froiOptions);
        }

        /// <summary>
        /// Delete Froi Option Row.
        /// </summary>
        /// <param name="rowId">Row Id for Delete.</param>
        /// <returns>Delete the Froi Option Row.</returns>
        [Route("{rowId}", Name = "froioptions_delete")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteFroiOption([FromRoute] string rowId)
        {
            FroiOptionsModel froiOptions = new FroiOptionsModel();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplateWithKey(rowId);
            this.CallCWS("FROIOptionsAdaptor.Delete", xmlTemplate, out string sreturnValue, false, false, froiOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }

        /// <summary>
        /// Get Froi Options History.
        /// </summary>
        /// <param name="formId">Form Id for Get Froi history.</param>
        /// <returns>Get the Froi History.</returns>
        [Route("froiHistory/{formId}")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetFroiOptionsHistory([FromRoute] string formId)
        {
            FroiOptionsModel froiOptions = new FroiOptionsModel();
            froiOptions.Embedded = new FroiOptionList();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplateForFroiHistory(formId);
            this.CallCWS("FROIOptionsAdaptor.GetFROIHistory", xmlTemplate, out string sreturnValue, false, true, froiOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            froiOptions.Embedded.FroiHistoryList = FroiOptionsHelper.FillFroiHistoryModel(sreturnValue, this.UserLogin);
            return new OkObjectResult(froiOptions);
        }

        /// <summary>
        /// Get Froi Options History.
        /// </summary>
        /// <param name="froiOptionsModel">Froi Option Model.</param>
        /// <returns>Get the Froi History.</returns>
        [Route("New", Name = "froioptions_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveNewFroiOptions([FromBody] FroiOptionsModel froiOptionsModel)
        {
            FroiOptionsModel froiOptions = new FroiOptionsModel();
            XElement xmlTemplate = FroiOptionsHelper.GetMessageTemplateForNew(froiOptionsModel);
            this.CallCWS("FROIOptionsAdaptor.New", xmlTemplate, out string sreturnValue, true, false, froiOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }

        /// <summary>
        /// Saves the Froi Options Details.
        /// </summary>
        /// <param name="froiOption"> Froi Option For Save.</param>
        /// <returns>The Froi Options Details save.</returns>
        [Route("", Name = "froioptions_update2")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveFroiOptions([FromBody] FroiOption froiOption)
        {
            XElement xmlHelper = FroiOptionsHelper.GetMessageTemplateForEdit(froiOption);
            this.CallCWS("FROIOptionsAdaptor.Save", xmlHelper, out string sreturnValue, true, false, froiOption);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }
    }
}
