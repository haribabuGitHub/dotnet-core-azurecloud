// <copyright file="PositivePayController.cs" company="PlaceholderCompany">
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
    /// PPYController.
    /// </summary>
    [Route("")]
    [Authorize]
    [ApiController]
    public class PositivePayController : NonFdmBaseController
    {
        private readonly IPositivePay ppy;

        /// <summary>
        /// Initializes a new instance of the <see cref="PositivePayController"/> class.
        /// PPYController.
        /// </summary>
        /// <param name="ppy">ppy.</param>
        /// <param name="sharedServices">shared.</param>
        /// <param name="commonService">commonservice.</param>

        public PositivePayController(IPositivePay ppy, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.ppy = ppy;
        }

        /// <summary>
        /// CreatePPY.
        /// </summary>
        /// <param name="oPPY">OPPy.</param>
        /// <returns>true or flase.</returns>
        [Route("positivepay", Name = "positivepay_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]

        public IActionResult CreatePositivePay(PositivePay oPPY)
        {
            int iScheduleId = 0;
            this.ppy.SavePositivePay(iScheduleId, oPPY, this.UserLogin, this.Configuration);
            return this.Ok(oPPY);
        }

        /// <summary>
        /// Save PPY data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oPPY">oPPy.</param>
        /// <returns>model of PPY class.</returns> 
        [Route("positivepay/{scheduleId:int}", Name = "positivepay_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdatePositivePay([FromRoute] int scheduleId, PositivePay oPPY)
        {
            UserLogin oUser = this.UserLogin;
            this.ppy.SavePositivePay(scheduleId, oPPY, oUser, this.Configuration);
            return this.Ok(oPPY);
        }

        /// <summary>
        /// PPYData.
        /// </summary>
        /// <param name="optionsetId">optionset.</param>
        /// <returns>true or false.</returns>
        [Route("positivepay/{optionsetId:int}", Name = "GetPositivePayData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult GetPPYGetPositivePayDataData(int optionsetId)
        {
            PositivePay ppyObj = this.ppy.GetPositivePayData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(ppyObj);
        }
    }
}
