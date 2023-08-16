// <copyright file="PusController.cs" company="PlaceholderCompany">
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
    public class PusController : NonFdmBaseController
    {
        /// <summary>
        /// The pus.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="PusController"/> class.
        /// </summary>
        /// <param name="pus">pus.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        private readonly IPus pus;

        /// <summary>
        /// Initializes a new instance of the <see cref="PusController"/> class.
        /// MBR Controller.
        /// </summary>
        /// <param name="pus">pus.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public PusController(IPus pus, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.pus = pus;
        }

        /// <summary>
        /// Create pus data.
        /// </summary>
        /// <param name="oPus">oPus.</param>
        /// <returns>model of PUS class.</returns>
        [Route("pus", Name = "pus_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreatePUS(Pus oPus)
        {
            int iScheduleId = 0;
            this.pus.SavePUS(iScheduleId, oPus, this.UserLogin, this.Configuration);
            return this.Ok(oPus);
        }

        /// <summary>
        /// Save PUS data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oPus">oPus.</param>
        /// <returns>model of PUS class.</returns>
        [Route("pus/{scheduleId:int}", Name = "pus_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdatePUS([FromRoute] int scheduleId, Pus oPus)
        {
            UserLogin oUser = this.UserLogin;
            this.pus.SavePUS(scheduleId, oPus, oUser, this.Configuration);
            return this.Ok(oPus);
        }

        /// <summary>
        /// PUS Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of pus class.</returns>
        [Route("pus/{optionsetId:int}", Name = "PUSData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult PUSData(int optionsetId)
        {
            Pus pusObj = this.pus.GetPUSData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(pusObj);
        }
    }
}
