// <copyright file="JurisOptionsController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Xml.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Utilities.API.Helpers;
    using Utilities.Application.Models;
    using Utilities.Application.Models.JurisOptions;

    /// <summary>
    /// JurisOptionsController Helper Class.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class JurisOptionsController : NonFdmBaseController
    {
        /// <summary>
        /// logger.
        /// </summary>
        private readonly ILogger<JurisOptionsController> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="JurisOptionsController"/> class.
        /// </summary>
        
  /// <param name="sharedServices">The shared services.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="commonService">The commonService.</param>
        public JurisOptionsController(ISharedServices sharedServices, ILogger<JurisOptionsController> logger, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Gets the Juris Options Drop down Details.
        /// </summary>
        /// <returns>The Juris Options Drop Down Details.</returns>
        [Route("JurisOptionsDetails", Name = "jurisoptions_view2")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisOptionsDropDownDetails()
        {
            JurisOptionsModel jurisOptions = new JurisOptionsModel();
            FroiJursiOptionsHelper.LoadDropDownListsJurisOptions(jurisOptions, this.UserLogin, this.Configuration, this.AuthenticationToken);
            return new OkObjectResult(jurisOptions);
        }

        /// <summary>
        /// Gets the Juris Options Details.
        /// </summary>
        /// <returns>The juris Options Details.</returns>
        [Route("", Name = "jurisoptions_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisOptions()
        {
            JurisOptionsModel jurisOptions = new JurisOptionsModel();
            XElement xmlTemplate = JurisOptionsHelper.GetMessageTemplate();
            this.CallCWS("FROIOptionsAdaptor.GetFROIOptions", xmlTemplate, out string sreturnValue, true, true, jurisOptions);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            FroiJursiOptionsHelper.LoadDropDownListsJurisOptions(jurisOptions, this.UserLogin, this.Configuration, this.AuthenticationToken);
            JurisOptionsHelper.FillJurisOptionModel(jurisOptions, sreturnValue, this.UserLogin);
            return new OkObjectResult(jurisOptions);
        }

        /// <summary>
        /// Get Juris Option.
        /// </summary>
        /// <param name="rowId">Row Id for Delete.</param>
        /// <returns>Get the Juris Option.</returns>
        [Route("{rowId}", Name = "jurisoptions_view3")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetJurisOption([FromRoute] string rowId)
        {
            JurisOption jurisOption = new JurisOption();
            XElement xmlTemplate = JurisOptionsHelper.GetMessageTemplateWithKey(rowId);
            this.CallCWS("FROIOptionsAdaptor.GetFROIOptions", xmlTemplate, out string sreturnValue, false, true, jurisOption);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            JurisOptionsHelper.SetSearchItem(jurisOption, sreturnValue);
            JurisOptionsHelper.SetALLJurisOrg(jurisOption);
            return new OkObjectResult(jurisOption);
        }

        /// <summary>
        /// Delete Juris Option Row.
        /// </summary>
        /// <param name="rowId">Row Id for Delete.</param>
        /// <returns>Delete the Juris Option Row.</returns>
        [Route("{rowId}", Name = "jurisoptions_update3")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult DeleteJurisOption([FromRoute] string rowId)
        {
            JurisOptionsModel jurisOptionsModel = new JurisOptionsModel();
            XElement xmlTemplate = JurisOptionsHelper.GetMessageTemplateWithKey(rowId);
            this.CallCWS("FROIOptionsAdaptor.Delete", xmlTemplate, out string sreturnValue, false, false, jurisOptionsModel);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }

        /// <summary>
        /// Get Juris Options History.
        /// </summary>
        /// <param name="jurisOptionsModel">Juris Option Model.</param>
        /// <returns>Get the Juris History.</returns>
        [Route("New", Name = "jurisoptions_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveNewJurisOptions([FromBody] JurisOptionsModel jurisOptionsModel)
        {
            XElement xmlTemplate = JurisOptionsHelper.GetMessageTemplateForNew(jurisOptionsModel);
            this.CallCWS("FROIOptionsAdaptor.New", xmlTemplate, out string sreturnValue, true, false, jurisOptionsModel);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }

        /// <summary>
        /// Saves the Juris Options Details.
        /// </summary>
        /// <param name="jurisOption"> Juris Options For Save.</param>
        /// <returns>The Juris Options Details save.</returns>
        [Route("", Name = "jurisoptions_update1")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveJurisOptions([FromBody] JurisOption jurisOption)
        {
            XElement xmlTemplate = JurisOptionsHelper.GetMessageTemplateForEdit(jurisOption);
            this.CallCWS("FROIOptionsAdaptor.Save", xmlTemplate, out string sreturnValue, true, false, jurisOption);
            if (this.Errors.Count > 0)
            {
                this.logger.LogError(this.Errors[0].ErrorDescription);
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(true);
        }
    }
}
