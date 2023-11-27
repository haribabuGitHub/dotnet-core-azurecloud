// <copyright file="HRInterfaceController.cs" company="PlaceholderCompany">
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
    public class HRInterfaceController : NonFdmBaseController
    {
        /// <summary>
        /// The hr.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="HRInterfaceController"/> class.
        /// </summary>
        /// <param name="HR">hr.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        private readonly IHRInterface hr;

        /// <summary>
        /// Initializes a new instance of the <see cref="HRInterfaceController"/> class.
        /// MBR Controller.
        /// </summary>
        /// <param name="hr">hr.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public HRInterfaceController(IHRInterface hr, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.hr = hr;
        }

        /// <summary>
        /// Create HR_INTERFACE data.
        /// </summary>
        /// <param name="oHr">oHr.</param>
        /// <returns>model of HR_INTERFACE class.</returns>
        [Route("hr_interface", Name = "hr_interface_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateHR(HRInterface oHr)
        {
            int iScheduleId = 0;
            this.hr.SaveHr(iScheduleId, oHr, this.UserLogin, this.Configuration);
            return this.Ok(oHr);
        }

        /// <summary>
        /// Save HR_INTERFACE data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oHr">oHR.</param>
        /// <returns>model of HR_INTERFACE class.</returns>
        [Route("hr_interface/{scheduleId:int}", Name = "hr_interface_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateHR([FromRoute] int scheduleId, HRInterface oHr)
        {
            UserLogin oUser = this.UserLogin;
            this.hr.SaveHr(scheduleId, oHr, oUser, this.Configuration);
            return this.Ok(oHr);
        }

        /// <summary>
        /// HR Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of HR_INTERFACE class.</returns>
        [Route("hr_interface/{optionsetId:int}", Name = "GetHrData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult HRData(int optionsetId)
        {
            HRInterface hrObj = this.hr.GetHrData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(hrObj);
        }
    }
}