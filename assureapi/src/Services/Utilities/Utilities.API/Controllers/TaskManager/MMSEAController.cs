// <copyright file="MmseaController.cs" company="PlaceholderCompany">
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
    public class MmseaController : NonFdmBaseController
    {
        /// <summary>
        /// The mmsea.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="MmseaController"/> class.
        /// </summary>
        /// <param name="mmsea">mmsea.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        private readonly IMmsea mmsea;

        /// <summary>
        /// Initializes a new instance of the <see cref="MmseaController"/> class.
        /// MMSEA Controller.
        /// </summary>
        /// <param name="mmsea">mmsea.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public MmseaController(IMmsea mmsea, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.mmsea = mmsea;
        }

        /// <summary>
        /// Create MMSEA data.
        /// </summary>
        /// <param name="oMmsea">oMmsea.</param>
        /// <returns>model of Mmsea class.</returns>
        [Route("mmsea", Name = "mmsea_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateMMSEA(Mmsea oMmsea)
        {
            int iScheduleId = 0;
            this.mmsea.SaveMMSEA(iScheduleId, oMmsea, this.UserLogin, this.Configuration);
            return this.Ok(oMmsea);
        }

        /// <summary>
        /// Save MMSEA data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oMmsea">oMmsea.</param>
        /// <returns>model of MMSEA class.</returns>
        [Route("mmsea/{scheduleId:int}", Name = "mmsea_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateMMSEA([FromRoute] int scheduleId, Mmsea oMmsea)
        {
            UserLogin oUser = this.UserLogin;
            this.mmsea.SaveMMSEA(scheduleId, oMmsea, oUser, this.Configuration);
            return this.Ok(oMmsea);
        }

        /// <summary>
        /// MMSEA Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of MMSEA class.</returns>
        [Route("mmsea/{optionsetId:int}", Name = "MMSEAData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult MMSEAData(int optionsetId)
        {
            Mmsea mmseaObj = this.mmsea.GetMMSEAData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(mmseaObj);
        }
    }
}
