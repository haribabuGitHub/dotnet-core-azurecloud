// <copyright file="AutoFroiAcordController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Controllers
{
    using System.Xml.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.AutoFroiAccord;

    /// <summary>
    /// AutoFroiAcordController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class AutoFroiAcordController : NonFdmBaseController
    {
        /// <summary>The automatic froi acord.</summary>
        private readonly IAutoFroiAcord autoFroiAcord;

        /// <summary>Initializes a new instance of the <see cref="AutoFroiAcordController" /> class.</summary>
        /// <param name="autoFroi">The automatic froi.</param>
        /// <param name="sharedServices">The shared services.</param>
        /// <param name="commonService">The common service.</param>
        public AutoFroiAcordController(
            IAutoFroiAcord autoFroi,
            ISharedServices sharedServices,
            ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.autoFroiAcord = autoFroi;
        }

        /// <summary>
        /// Gets the AutoFroiAccordSetup.
        /// </summary>
        /// <returns>autoFroiAccordSetup.</returns>
        [Route("", Name = "autofroiacord_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult AutoFroiAccordSetup()
        {
            XElement xmlTemplate = null;
            AutoFroiAcordSetup autoFroiAccordSetup = new AutoFroiAcordSetup();
            this.CallCWS("AutoFroiAcordAdaptor.Get", xmlTemplate, out _, true, true, autoFroiAccordSetup, "autofroiacord");
            this.autoFroiAcord.ExcAdjustersIncAdjustersList(autoFroiAccordSetup);
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(autoFroiAccordSetup);
        }

        /// <summary>
        /// Save AutoFroiAccordSetup.
        /// </summary>
        /// <param name="autoFroiAccordSetup">autoFroiAccordSetup.</param>
        /// <returns>Auto Froi Accord Setup.</returns>
        [Route("", Name = "autofroiacord_update")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult SaveAutoFroiAccordSetup([FromBody] AutoFroiAcordSetup autoFroiAccordSetup)
        {
            XElement xmlTemplate = null;
            this.autoFroiAcord.SaveExcAdjustersIncAdjustersList(autoFroiAccordSetup);
            this.CallCWS("AutoFroiAcordAdaptor.Save", xmlTemplate, out _, true, false, autoFroiAccordSetup, "autofroiacord");
            if (this.Errors?.Count > 0)
            {
                throw new RMAppException(this.Errors[0].ErrorDescription);
            }

            return new OkObjectResult(autoFroiAccordSetup);
        }
    }
}