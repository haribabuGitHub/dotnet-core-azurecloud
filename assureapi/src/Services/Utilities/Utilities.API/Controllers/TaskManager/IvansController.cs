// <copyright file="IvansController.cs" company="PlaceholderCompany">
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
    public class IvansController : NonFdmBaseController
    {
        /// <summary>
        /// The Ivans.
        /// </summary>

        /// <summary>
        /// Initializes a new instance of the <see cref="IvansController"/> class.
        /// </summary>
        /// <param name="Ivans">Ivans.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        private readonly IIvans ivans;

        /// <summary>
        /// Initializes a new instance of the <see cref="IvansController"/> class.
        /// Ivans Controller.
        /// </summary>
        /// <param name="ivans">Ivans.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public IvansController(IIvans ivans, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.ivans = ivans;
        }

        /// <summary>
        /// Create Ivans data.
        /// </summary>
        /// <param name="oIvans">oIvans.</param>
        /// <returns>model of Ivans class.</returns>
        [Route("ivans", Name = "ivans_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateIvans(Ivans oIvans)
        {
            int iScheduleId = 0;
            this.ivans.SaveIvans(iScheduleId, oIvans, this.UserLogin, this.Configuration);
            return this.Ok(oIvans);
        }

        /// <summary>
        /// Save Ivans data.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="oIvans">oIvans.</param>
        /// <returns>model of Ivans class.</returns>
        [Route("ivans/{scheduleId:int}", Name = "ivans_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateIvavns([FromRoute] int scheduleId, Ivans oIvans)
        {
            UserLogin oUser = this.UserLogin;
            this.ivans.SaveIvans(scheduleId, oIvans, oUser, this.Configuration);
            return this.Ok(oIvans);
        }

        /// <summary>
        /// Ivans Data.
        /// </summary>
        /// <param name="optionsetId">the optionsetId.</param>
        /// <returns>model of Ivans class.</returns>
        [Route("ivans/{optionsetId:int}", Name = "IvansData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult IvansData(int optionsetId)
        {
            Ivans ivansObj = this.ivans.GetIvansData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(ivansObj);
        }
    }
}
