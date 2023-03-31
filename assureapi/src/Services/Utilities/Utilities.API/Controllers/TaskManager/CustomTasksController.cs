// <copyright file="CustomTasksController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Linq;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Custom Tsks Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("customtasks")]
    [ApiController]
    [Authorize]
    public class CustomTasksController : NonFdmBaseController
    {
        /// <summary>
        /// The task manager.
        /// </summary>
        private readonly ITaskManager taskManager;
        private readonly ICustomTaskManager customTaskManager;


        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTasksController"/> class.
        /// </summary>
        /// <param name="taskManager">The taskmanager.</param>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        /// <param name="customTaskManager">The customTaskManager.</param>
        public CustomTasksController(ITaskManager taskManager, ISharedServices sharedServices, ICommonService commonService, ICustomTaskManager customTaskManager)
            : base(sharedServices, commonService)
        {
            this.taskManager = taskManager;
            this.customTaskManager = customTaskManager;
        }

        /// <summary>
        /// Create the task type.
        /// </summary>
        /// <param name="tasks">tasks.</param>
        /// <returns>tasks data.</returns>
        [Route("", Name = "createtasks")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "customtasks")]
        public IActionResult CreateTasks(Tasks tasks)
        {
            this.customTaskManager.CreateTaskType(tasks, this.ConnectionStrings, this.UserLogin);
            return this.Ok(tasks);
        }

        /// <summary>
        /// Update the task type.
        /// </summary>
        /// <param name="tasks">tasks.</param>
        /// <returns>tasks data.</returns>
        [Route("", Name = "updatetasks")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "customtasks")]
        public IActionResult UpdateTasks(Tasks tasks)
        {
            return this.Ok(this.customTaskManager.UpdateTaskType(tasks, this.ConnectionStrings, this.UserLogin));
        }

        /// <summary>
        /// Get Custom Task List.
        /// </summary>
        /// <returns>custom tasks list.</returns>
        [Route("", Name = "customtasks")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "customtasks")]
        public IActionResult GetCustomTaskList()
        {
            CustomTasks customTasks = this.taskManager.GetCustomTaskList(this.ConnectionStrings.TaskManagerDataSource);
            return this.Ok(customTasks);
        }

        /// <summary>
        /// Get Custom Task details.
        /// </summary>
        /// <param name="taskid">the task id.</param>
        /// <returns>custom tasks details.</returns>
        [Route("{taskid}", Name = "customtaskdetails")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "customtasks")]
        public IActionResult GetCustomTaskDetails(int taskid)
        {
            return this.Ok(new TaskManagerHelper().GetCustomTaskDetails(taskid, this.ConnectionStrings.TaskManagerDataSource, this.UserLogin));
        }

        /// <summary>
        /// Delete Custom Task.
        /// </summary>
        /// <param name="taskid">tasks id.</param>
        /// <returns>tasks data.</returns>
        [Route("{taskid}", Name = "deletecustomtasks")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "customtasks")]
        public IActionResult DeleteCustomTask(int taskid)
        {
            bool success = this.taskManager.DeleteCustomTask(taskid, this.ConnectionStrings.TaskManagerDataSource);
            return this.Ok(success);
        }

        /// <summary>
        /// Get custom task Permission.
        /// </summary>
        /// <returns>Gets the job edit/delete permissions.</returns>
        [Route("permission", Name = "customtask_permission")]
        [HttpGet]
        public IActionResult GetJobsPermission()
        {
            UtilitiesHelper utilityHelper = new UtilitiesHelper();
            Dictionary<string, bool> objpermissions = new Dictionary<string, bool>();
            var permissionNodeName = utilityHelper.GetSecurityPrefix("customtasks", this.RouteData, this.UserLogin);
            var parentNode = this.SecurityPermissions.Descendants().Where(e => e.Attribute("funcid") != null && e.Name == permissionNodeName.ToLower()).Select(e => e);
            var permissionNodes = parentNode.Descendants().Where(p => p.Name == "item").Select(q => q).ToDictionary(e => utilityHelper.Path(e), e => e.Attribute("funcid").Value);
            foreach (KeyValuePair<string, string> entry in permissionNodes)
            {
                if (utilityHelper.GetSecuritySettings(Convert.ToInt32(entry.Value), 0, this.ClientId, this.UserLogin))
                {
                    objpermissions.Add(entry.Key, true);
                }
            }

            return this.Ok(objpermissions);
        }
    }
}