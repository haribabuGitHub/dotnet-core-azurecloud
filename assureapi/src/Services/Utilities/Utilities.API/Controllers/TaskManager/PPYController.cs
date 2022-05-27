// <copyright file="PPYController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.TaskManager.PPY
{
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Security;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.Application.Interfaces;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// PPYController.
    /// </summary>
    [Route("")]
    [Authorize]
    [ApiController]
    public class PPYController : NonFdmBaseController
    {
        private readonly IPpy ppy;

        /// <summary>
        /// Initializes a new instance of the <see cref="PPYController"/> class.
        /// PPYController.
        /// </summary>
        /// <param name="ppy">ppy.</param>
        /// <param name="sharedServices">shared.</param>
        /// <param name="commonService">commonservice.</param>

        public PPYController(IPpy ppy, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.ppy = ppy;
        }

        /// <summary>
        /// CreatePPY.
        /// </summary>
        /// <param name="oPPY">OPPy.</param>
        /// <returns>true or flase.</returns>
        [Route("positivepay", Name = "ppy_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]

        public IActionResult CreatePPY(Ppy oPPY)
        {
            int iScheduleId = 0;
            this.ppy.SavePPY(iScheduleId, oPPY, this.UserLogin, this.Configuration);
            return this.Ok(oPPY);
        }

        /// <summary>
        /// Save PPY data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oPPY">oPPy.</param>
        /// <returns>model of PPY class.</returns> 
        [Route("positivepay/{scheduleId:int}", Name = "ppy_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdatePPY([FromRoute] int scheduleId, Ppy oPPY)
        {
            UserLogin oUser = this.UserLogin;
            this.ppy.SavePPY(scheduleId, oPPY, oUser, this.Configuration);
            return this.Ok(oPPY);
        }

        /// <summary>
        /// PPYData.
        /// </summary>
        /// <param name="optionsetId">optionset.</param>
        /// <returns>true or false.</returns>
        [Route("positivepay/{optionsetId:int}", Name = "GetPPYData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult GetPPYData(int optionsetId)
        {
            Ppy ppyObj = this.ppy.GetPPYData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(ppyObj);
        }
    }
}
