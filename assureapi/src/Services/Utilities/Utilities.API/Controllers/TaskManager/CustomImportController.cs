// <copyright file="CustomImportController.cs" company="PlaceholderCompany">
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
    /// CustomImportController.
    /// </summary>
    [Route("")]
    [Authorize]
    [ApiController]
    public class CustomImportController : NonFdmBaseController
    {
        private readonly ICustomImport customImport;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomImportController"/> class.
        /// customImportController.
        /// </summary>
        /// <param name="customImport">customImport.</param>
        /// <param name="sharedServices">shared.</param>
        /// <param name="commonService">commonservice.</param>
        public CustomImportController(ICustomImport customImport, ISharedServices sharedServices, ICommonService commonService)
           : base(sharedServices, commonService)
        {
            this.customImport = customImport;
        }

        /// <summary>
        /// CreatecustomImport.
        /// </summary>
        /// <param name="oCustomImport">OcustomImport.</param>
        /// <returns>true or flase.</returns>
        [Route("customimport", Name = "customimport_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]

        public IActionResult CreateCustomImport(CustomImport oCustomImport)
        {
            int iScheduleId = 0;
            this.customImport.SaveCustomImport(iScheduleId, oCustomImport, this.UserLogin, this.Configuration);
            return this.Ok(oCustomImport);
        }

        /// <summary>
        /// UpdateCustomImport.
        /// </summary>
        /// <param name="scheduleId">scheduleId.</param>
        /// <param name="ocustomImport">ocustomImport.</param>
        /// <returns>true or flase.</returns>
        [Route("customimport/{scheduleId:int}", Name = "customimport_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult UpdateCustomImport([FromRoute] int scheduleId, CustomImport ocustomImport)
        {
            UserLogin oUser = this.UserLogin;
            this.customImport.SaveCustomImport(scheduleId, ocustomImport, oUser, this.Configuration);
            return this.Ok(ocustomImport);
        }

        /// <summary>
        /// customImportData.
        /// </summary>
        /// <param name="optionsetId">optionset.</param>
        /// <returns>true or false.</returns>
        [Route("customimport/{optionsetId:int}", Name = "GetCustomImportData")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult GetCustomImportData(int optionsetId)
        {
            CustomImport customImportObj = this.customImport.GetCustomImportData(optionsetId, this.UserLogin, string.Empty, string.Empty);
            return this.Ok(customImportObj);
        }
    }
}
