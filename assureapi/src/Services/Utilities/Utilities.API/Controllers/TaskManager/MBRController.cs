// <copyright file="MBRController.cs" company="PlaceholderCompany">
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
    public class MbrController : NonFdmBaseController
    {
        /// <summary>
        /// The mbr.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="MbrController"/> class.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        private readonly IMbr mbr;

        /// <summary>
        /// Initializes a new instance of the <see cref="MbrController"/> class.
        /// MBR Controller.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public MbrController(IMbr mbr, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.mbr = mbr;
        }

        /// <summary>
        /// Create rM1099 data.
        /// </summary>
        /// <param name="oMBR">oMBR.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("mbr", Name = "mbr_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateMBR(Mbr oMBR)
        {
            int iScheduleId = 0;
            this.mbr.SaveMBR(iScheduleId, oMBR, this.UserLogin, this.Configuration);
            return this.Ok(oMBR);
        }

        /// <summary>
        /// Save MBR data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oMBR">oMBR.</param>
        /// <returns>model of MBR class.</returns>
        [Route("mbr/{scheduleId:int}", Name = "mbr_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateMBR([FromRoute] int scheduleId, Mbr oMBR)
        {
            UserLogin oUser = this.UserLogin;
            this.mbr.SaveMBR(scheduleId, oMBR, oUser, this.Configuration);
            return this.Ok(oMBR);
        }

        /// <summary>
        /// MBR Data.]
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of mbr class.</returns>
        [Route("mbr/{optionsetId:int}", Name = "MBRData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult MBRData(int optionsetId)
        {
            Mbr mbrObj = this.mbr.GetMBRData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(mbrObj);
        }
    }
}
