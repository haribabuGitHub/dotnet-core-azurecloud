// <copyright file="MbrController.cs" company="PlaceholderCompany">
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
        private const string MBRUXJobName = "MBR";
        /// <summary>
        /// The mbr.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="MbrController"/> class.
        /// Initializes a new instance of the<see cref="TaskManagerController"/> class.
        /// </summary>
        /// <param name="mbr">mbr.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        /// 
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
        public IActionResult CreateMBR(MBR oMBR)
        {
            this.mbr.SaveMBR(oMBR, this.UserLogin, this.Configuration);
            return this.Ok(oMBR);
        }

        /// <summary>
        /// Save MBR data.
        /// </summary>
        /// <param name="oMBR">oMBR.</param>
        /// <returns>model of MBR class.</returns>
        [Route("mbr", Name = "mbr_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateMBR(MBR oMBR)
        {
            UserLogin oUser = this.UserLogin;
            this.mbr.SaveMBR(oMBR, oUser, this.Configuration);
            return this.Ok(oMBR);
        }

        /// <summary>
        /// MBR Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of RM1099 class.</returns>
        [Route("mbr/{optionsetId:int}", Name = "MBRData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult MBRData(int optionsetId)
        {
            MBR mbrObj = this.mbr.GetMBRData(optionsetId, this.UserLogin, this.Configuration, string.Empty, string.Empty);
            return this.Ok(mbrObj);
        }
    }
}
