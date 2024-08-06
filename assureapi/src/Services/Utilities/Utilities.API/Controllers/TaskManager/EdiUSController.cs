// <copyright file="EdiUSController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.TaskManager
{
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Security;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Jobs Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("")]
    [Authorize]
    [ApiController]
    public class EdiUSController : NonFdmBaseController
    {
        /// <summary>
        /// The EdiUS.
        /// </summary>
        private readonly IEdiUS ediUS;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdiUSController"/> class.
        /// EDI US Controller.
        /// </summary>
        /// <param name="ediUS">ediUS.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public EdiUSController(IEdiUS ediUS, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.ediUS = ediUS;
        }

        /// <summary>
        /// Create rM1099 data.
        /// </summary>
        /// <param name="oEdi">oEdi.</param>
        /// <returns>model of EDI class.</returns>
        [Route("edi-us", Name = "edi-us")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateEDI(EdiUS oEdi)
        {
            int iScheduleId = 0;
            this.ediUS.SaveEdiUS(iScheduleId, oEdi, this.UserLogin, this.Configuration);
            return this.Ok(oEdi);
        }

        /// <summary>
        /// Save EDI data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oEdi">oEdi.</param>
        /// <returns>model of EDI class.</returns>
        [Route("edi-us/{scheduleId:int}", Name = "edi_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateEDI([FromRoute] int scheduleId, EdiUS oEdi)
        {
            UserLogin oUser = this.UserLogin;
            this.ediUS.SaveEdiUS(scheduleId, oEdi, oUser, this.Configuration);
            return this.Ok(oEdi);
        }

        /// <summary>
        /// EDI US Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of EDI class.</returns>
        [Route("edi-us/{optionsetId:int}", Name = "EDIData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult EDIData(int optionsetId)
        {
            EdiUS ediObj = this.ediUS.GetEdiUSData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(ediObj);
        }
    }
}
