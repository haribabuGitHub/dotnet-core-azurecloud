// <copyright file="JobsController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Primitives;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// Jobs Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("")]
    [Authorize]
    [ApiController]
    public class JobsController : NonFdmBaseController
    {
        /// <summary>
        /// Task manager.
        /// </summary>
        private const int TASKMANGERFUNCID = 59170;

        /// <summary>
        /// The page size.
        /// </summary>
        private readonly int recordPerPage = 50;

        /// <summary>
        /// The task manager.
        /// </summary>
        private readonly ITaskManager taskManager;

        /// <summary>
        /// The view XML convert.
        /// </summary>
        private XslCompiledTransform viewXMLConvert = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="JobsController"/> class.
        /// </summary>
        /// <param name="taskManager">The task manager.</param>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public JobsController(ITaskManager taskManager, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.taskManager = taskManager;
        }

        /// <summary>
        /// Gets the view ml convert.
        /// </summary>
        /// <value>
        /// The view ml convert.
        /// </value>
        private XslCompiledTransform XslJsonTransform
        {
            get
            {
                if (this.viewXMLConvert == default(XslCompiledTransform))
                {
                    this.viewXMLConvert = new XslCompiledTransform();
                    this.viewXMLConvert.Load(Path.Combine(this.HostEnvironment.ContentRootPath, Path.Combine("App_Data", "TaskManagerJsonTransformer.xslt")));
                }

                return this.viewXMLConvert;
            }
        }

        /// <summary>
        /// Gets the task manager connection string.
        /// </summary>
        /// <value>
        /// The task manager connection string.
        /// </value>
        private string TaskManagerConnectionString => this.ConnectionStrings.TaskManagerDataSource;

        /// <summary>
        /// Organizations the hierarchy options.
        /// </summary>
        /// <returns>The schema.</returns>
        [HttpOptions]
        [Route("jobs", Name = "JobsViewOptions")]
        public IActionResult JobsOptions()
        {
            var taskmanagerSchema = NJsonSchema.JsonSchema.FromType<TaskManagers>();
            List<Link> links = new List<Link>();
            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "scheduler",
                Href = CommonFunctions.FormatHref(this.Url.Link("TaskManagerSettingsOption", null), this.Configuration, this.IsHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Get All Task Model",
            };
            links.Add(link);

            new MessageTemplateHelper().GetJobsLink(links, this.ConnectionStrings.TaskManagerDataSource, this.Url, this.Configuration, this.IsHttps);

            link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "Get all archived jobs",
                Href = CommonFunctions.FormatHref(this.Url.Link("jobsview", null), this.Configuration, this.IsHttps) + "?type=archivejobs",
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "All Archived Jobs",
            };
            links.Add(link);

            new MessageTemplateHelper().CreateJobsLink(links, this.Url, this.Configuration, this.ConnectionStrings, this.UserLogin, this.IsHttps);

            return this.Ok(new { links, properties = taskmanagerSchema.ActualProperties, title = "Jobs" });
        }

        /// <summary>
        /// GetJobDetailsViewOption.
        /// </summary>
        /// <param name="jobid">the jobid.</param>
        /// <returns>model of particular task.</returns>
        [Route("jobs/{jobid}", Name = "GetJobDetailsViewOption")]
        [HttpOptions]
        public IActionResult GetJobDetailsViewOption(long jobid)
        {
            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            var taskmanagerSchema = NJsonSchema.JsonSchema.FromType<TaskManagers>();
            List<Link> links = new List<Link>();
            string type = CommonFunctions.GetQueryString(this.Request, "type") != string.Empty ? CommonFunctions.GetQueryString(this.Request, "type") : "scheduledtorun";
            if (type.Equals("scheduledtorun"))
            {
                TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
                links = taskManagerHelper.GetScheduledJobsLinks(string.Empty, links, this.Configuration, this.Url, this.IsHttps, this.ConnectionStrings.TaskManagerDataSource, jobid);
            }
            else
            {
                Link link = new Link
                {
                    Method = HttpMethod.Get.Method,
                    Rel = "fetch",
                    Href = CommonFunctions.FormatHref(this.Url.Link("GetJobDetailsView", new { jobid }), this.Configuration, this.IsHttps),
                    Schema = new { properties = defaultSchema.ActualProperties },
                    Title = "Get Jobs",
                };
                links.Add(link);

                link = new Link
                {
                    Method = HttpMethod.Delete.Method,
                    Rel = "Abort",
                    Href = CommonFunctions.FormatHref(this.Url.Link("AbortJob", new { jobid }), this.Configuration, this.IsHttps),
                    Schema = new { properties = defaultSchema.ActualProperties },
                    Title = "Abort Job",
                };
                links.Add(link);
            }

            return this.Ok(new { links, properties = taskmanagerSchema.ActualProperties, title = "Jobs Details" });
        }

        /// <summary>
        /// Gets the task manager jobs.
        /// </summary>
        /// <returns>The task manager jobs.</returns>
        [Route("jobs", Name = "jobsview")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult Jobs()
        {
            string sortExpression = string.Empty;
            Dictionary<string, int> paging = new Dictionary<string, int>();
            if (!string.IsNullOrEmpty(CommonFunctions.GetQueryString(this.Request, "_sort")))
            {
                JobsRequestParam p_objRequest = new JobsRequestParam();
                string sortColumn = CommonFunctions.GetQueryString(this.Request, "_sort");
                p_objRequest.Sort = sortColumn;
                sortExpression = TaskRequestParamHelper.SortingExpression(p_objRequest);
            }

            string filter = CommonFunctions.GetQueryString(this.Request, "type") ?? string.Empty;
            string jobStateId = CommonFunctions.GetQueryString(this.Request, "jobstateid");
            RequestParmaHelper.ProcessQueryData(this.Request, this.recordPerPage, out string format, out int pageSize, out int start);
            string lookupSearchFilter = TaskRequestParamHelper.GetLookupFilter(CommonFunctions.GetQueryStrings(this.Request), this.UserLogin, this.Configuration, this.ConnectionStrings);
            string returnValue;
            paging.Add("start", start);
            paging.Add("pageSize", pageSize);
            MessageTemplateHelper messageTemplateHelper = new MessageTemplateHelper(this.Configuration, this.Request, this.HttpContextAccessor, this.Url);
            XElement xmlTemplate = messageTemplateHelper.GetMessageTemplate(default, this.UserLogin, paging, lookupSearchFilter, sortExpression, this.UserLogin.AuthToken, jobStateId);
            switch (filter.ToLower())
            {
                case "":
                case "scheduledtorun":
                    {
                        ScheduledJob scheduledJob = new ScheduledJob();
                        this.CallCWS("TaskManagementAdaptor.GetScheduledJobs", xmlTemplate, out returnValue, false, true, scheduledJob);
                        if (this.Errors.Count > 0)
                        {
                            return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
                        }

                        return this.Ok(messageTemplateHelper.FormatData(returnValue, format, pageSize, this.IsHttps, start, this.UserLogin.IsAllowedEx(TASKMANGERFUNCID, 2)));
                    }

                case "running":
                    {
                        Jobs job = new Jobs();
                        this.CallCWS("TaskManagementAdaptor.GetJobs", xmlTemplate, out returnValue, false, true, job);
                        if (this.Errors.Count > 0)
                        {
                            return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
                        }

                        return this.Ok(messageTemplateHelper.FormatRunningJobsResponse(returnValue, format, pageSize, this.IsHttps, start, this.UserLogin.IsAllowedEx(TASKMANGERFUNCID, 2)));
                    }

                case "completed":
                case "completedwitherror":
                case "completedwithvalidationerrors":
                case "aborted":
                case "archivejobs":
                    {
                        Jobs job = new Jobs();
                        this.CallCWS("TaskManagementAdaptor.GetJobs", xmlTemplate, out returnValue, false, true, job);
                        if (this.Errors.Count > 0)
                        {
                            return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
                        }

                        return this.Ok(messageTemplateHelper.FormatArchivedJobsResponse(returnValue, format, pageSize, this.IsHttps, start, filter, this.UserLogin.IsAllowedEx(TASKMANGERFUNCID, 2)));
                    }
            }

            return this.Ok(true);
        }

        /// <summary>
        /// Dashboard Data By Task Type.
        /// </summary>
        /// <param name="taskTypeId">taskTypeId.</param>
        /// <param name="jobsInterval">jobsInterval.</param>
        /// <returns>dashboard data.</returns>
        [Route("jobs/tasktypes/{taskTypeId}/interval/{jobsInterval}/graph", Name = "dashboarddataBytasktype_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult DashboardDataByTaskType(long taskTypeId, string jobsInterval = "w")
        {
            return this.Ok(new TaskManagerHelper().GetDashboardDataByTaskType(this.UserLogin, taskTypeId, jobsInterval, this.UserLogin.AuthToken));
        }

        /// <summary>
        /// gets the task manager job details.
        /// </summary>
        /// <param name="jobid">the job Id.</param>
        /// <returns>The task manager job details.</returns>
        [Route("jobs/dashboard", Name = "dashboarddetails_view")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult AllJobsDashboardData()
        {
            return this.Ok(new TaskManagerHelper().GetAllJobsDashboardData(this.UserLogin));
        }

        /// <summary>
        /// gets the task manager job details.
        /// </summary>
        /// <param name="jobid">the job Id.</param>
        /// <returns>The task manager job details.</returns>
        [Route("jobs/{jobid}", Name = "GetJobDetailsView")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult GetJobDetail(long jobid)
        {
            TaskManagerHelper helper = new TaskManagerHelper(this.UserLogin);
            XElement xmlTemplate = new MessageTemplateHelper().MessageTemplateForTask(jobid, this.TaskManagerConnectionString);
            Jobs objJobs = new Jobs();
            this.CallCWS("TaskManagementAdaptor.EditOneTime", xmlTemplate, out string returnValue, false, false, objJobs);

            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(helper.GetJobsFormatedResponse(returnValue, jobid, this.IsHttps, this.Configuration, this.ConnectionStrings, this.Url, this.XslJsonTransform));
        }

        /// <summary>
        /// update the schedule job immediatly.
        /// </summary>
        /// <param name="scheduleId">the job Id.</param>
        /// <returns>The task manager job details.</returns>
        [Route("runimmediate/{scheduleId}", Name = "RunImmediateJob")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult RunImmediateJob(int scheduleId)
        {
            return this.Ok(this.taskManager.RunImmediateScheduledJob(scheduleId, this.ClientId, this.UserLogin, this.Configuration, this.ConnectionStrings));
        }

        /// <summary>
        /// gets the task manager job status.
        /// </summary>
        /// <param name="jobid">the job Id.</param>
        /// <returns>The task manager job status.</returns>
        [Route("jobs/{jobid}/status", Name = "JobStatusView")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult GetJobsStatus(long jobid)
        {
            string[] arrStatus = default;
            Jobs objJobs = new Jobs();
            this.CallCWS("TaskManagementAdaptor.GetStatusDetails", new MessageTemplateHelper().GetMessageTemplateForJobStatus(jobid), out string returnValue, false, false, objJobs);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            if (!string.IsNullOrEmpty(returnValue))
            {
                JobStatus objJobStatus = returnValue.DeserializeXML<JobStatus>();
                arrStatus = objJobStatus.Document.Status.StatusDetails.Split("\n");
                return this.Ok(arrStatus);
            }

            return this.Ok(arrStatus);
        }

        /// <summary>
        /// abort the task manager job.
        /// </summary>
        /// <param name="jobid">the job Id.</param>
        /// <returns>true/false.</returns>
        [Route("jobs/{jobid}/abort", Name = "AbortJob")]
        [HttpPatch]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult AbortJob(long jobid)
        {
            bool success = true;
            MessageTemplateHelper messageTemplateHelper = new MessageTemplateHelper();
            XElement xmlTemplate = messageTemplateHelper.GetMessageTemplate(jobid, this.UserLogin);
            Jobs objJobs = new Jobs();
            this.CallCWS("TaskManagementAdaptor.KillTask", xmlTemplate, out _, false, false, objJobs);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(success);
        }

        /// <summary>
        /// download the task manager job file.
        /// </summary>
        /// <param name="jobid">the job Id.</param>
        /// <returns>object of jobfile class object.</returns>
        [Route("jobs/{jobid}/download", Name = "DownloadJob")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult DownloadJob(long jobid)
        {
            JobFile objFile = this.taskManager.RetrieveJobFile(jobid, this.TaskManagerConnectionString, this.UserLogin.ClientId);
            return this.Ok(objFile);
        }

        /// <summary>
        /// delete the task manager job.
        /// </summary>
        /// <returns>The task manager job.</returns>
        [Route("jobs", Name = "DeleteJob")]
        [HttpDelete]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult DeleteJob()
        {
            string jobids = this.Request.Query.TryGetValue("Ids", out StringValues account) ? Convert.ToString(account) : string.Empty;
            bool success = this.taskManager.DeleteSchedule(jobids, this.UserLogin, this.TaskManagerConnectionString);
            return this.Ok(success);
        }

        /// <summary>
        /// Get Cron Description.
        /// </summary>
        /// <param name="cronExpression">the cronExpression.</param>
        /// <param name="startDate">the start Date.</param>
        /// <param name="endDate">the end Date.</param>
        /// <returns>cron description.</returns>
        [Route("crondescription", Name = "GetCronDescription")]
        [HttpGet]
        public IActionResult GetCronDescription([FromQuery] string cronExpression, [FromQuery] string startDate, [FromQuery] string endDate)
        {
            return this.Ok(new MessageTemplateHelper().GetCronDescription(cronExpression, startDate, endDate, this.UserLogin));
        }

        /// <summary>
        /// Create Job BES Scheduler.
        /// </summary>
        /// <param name="bESSchedular">the bESSchedular.</param>
        /// <returns>model of BESSchedular.</returns>
        [Route("besscheduler", Name = "BESScheduler_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateJobBESScheduler(BesSchedular bESSchedular)
        {
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("BES Scheduler", bESSchedular, this.UserLogin), out _, false, false, bESSchedular);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(bESSchedular);
        }

        /// <summary>
        /// Update Job BES Scheduler.
        /// </summary>
        /// <param name="bESSchedular">the bESSchedular.</param>
        /// <returns>model of BESSchedular.</returns>
        [Route("besscheduler", Name = "BESScheduler_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult SaveJobBESScheduler(BesSchedular bESSchedular)
        {
            XElement element = new MessageTemplateHelper().MessageTemplateByTaskName("BES Scheduler", bESSchedular, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", element, out _, false, false, bESSchedular);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(bESSchedular);
        }

        /// <summary>
        /// Create custom task.
        /// </summary>
        /// <param name="customTask">the customTask.</param>
        /// <returns>model of custom task.</returns>
        [Route("customtask", Name = "custom_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "customtasks")]
        public IActionResult CreateCustomTask(CustomTask customTask)
        {
            CustomTaskHelper objCustomTaskHelper = new CustomTaskHelper();
            objCustomTaskHelper.ProcessCustomTask(customTask, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("custom", customTask, this.UserLogin), out _, false, false, customTask);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(customTask);
        }

        /// <summary>
        /// Update custom task.
        /// </summary>
        /// <param name="customTask">the customTask.</param>
        /// <returns>model of custom task.</returns>
        [Route("customtask", Name = "custom_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "customtasks")]
        public IActionResult SaveCustomTask(CustomTask customTask)
        {
            CustomTaskHelper objCustomTaskHelper = new CustomTaskHelper();
            string customTaskType = objCustomTaskHelper.ProcessCustomTask(customTask, this.UserLogin);
            XElement xElement = new MessageTemplateHelper().MessageTemplateByTaskName("custom", customTask, this.UserLogin, customTaskType);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", xElement, out _, false, false, customTask);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(customTask);
        }

        /// <summary>
        /// Create Job Reserve Balance.
        /// </summary>
        /// <param name="reserveBalance">the reserveBalance.</param>
        /// <returns>model of reserveBalance.</returns>
        [Route("reservebalance", Name = "ReserveBalance_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateJobReserveBalance(ReserveBalance reserveBalance)
        {
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("Reserve Balance", reserveBalance, this.UserLogin), out _, false, false, reserveBalance);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(reserveBalance);
        }

        /// <summary>
        /// Create Job Claim Balancing.
        /// </summary>
        /// <param name="claimBalancing">the claimBalancing.</param>
        /// <returns>model of ClaimBalancing.</returns>
        [Route("claimbalancing", Name = "ClaimBalancing_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateJobClaimBalancing(ClaimBalancing claimBalancing)
        {
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("Claim Balancing", claimBalancing, this.UserLogin), out _, false, false, claimBalancing);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(claimBalancing);
        }

        /// <summary>
        /// Update Job Reserve Balance.
        /// </summary>
        /// <param name="reserveBalance">the reservebalance.</param>
        /// <returns>model of reservebalance.</returns>
        [Route("reservebalance", Name = "ReserveBalance_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult SaveJobReserveBalance(ReserveBalance reserveBalance)
        {
            XElement element = new MessageTemplateHelper().MessageTemplateByTaskName("Reserve Balance", reserveBalance, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", element, out _, false, false, reserveBalance);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(reserveBalance);
        }

        /// <summary>
        /// Create Job Financial History Processing.
        /// </summary>
        /// <param name="financialHistoryProcessing">the financialHistoryProcessing.</param>
        /// <returns>model of financialHistoryProcessing.</returns>
        [Route("financialhistoryprocessing", Name = "FinancialHistoryProcessing_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateJobFinancialHistoryProcessing(FinancialHistoryProcessing financialHistoryProcessing)
        {
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("Financial History Processing", financialHistoryProcessing, this.UserLogin), out _, false, false, financialHistoryProcessing);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(financialHistoryProcessing);
        }

        /// <summary>
        /// Update Job Financial History Processing.
        /// </summary>
        /// <param name="financialHistoryProcessing">the financialHistoryProcessing.</param>
        /// <returns>model of financialHistoryProcessing.</returns>
        [Route("financialhistoryprocessing", Name = "FinancialHistoryProcessing_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult SaveJobFinancialHistoryProcessing(FinancialHistoryProcessing financialHistoryProcessing)
        {
            XElement element = new MessageTemplateHelper().MessageTemplateByTaskName("Financial History Processing", financialHistoryProcessing, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", element, out _, false, false, financialHistoryProcessing);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(financialHistoryProcessing);
        }

        /// <summary>
        /// Update Job Claim Balancing.
        /// </summary>
        /// <param name="claimBalancing">the Claim Balancing.</param>
        /// <returns>model of ClaimBalancing.</returns>
        [Route("claimbalancing", Name = "ClaimBalancing__Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult SaveJobClaimBalancing(ClaimBalancing claimBalancing)
        {
            XElement element = new MessageTemplateHelper().MessageTemplateByTaskName("Claim Balancing", claimBalancing, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", element, out _, false, false, claimBalancing);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(claimBalancing);
        }

        /// <summary>
        /// Create Job History Tracking.
        /// </summary>
        /// <param name="historyTracking">the history tracking.</param>
        /// <returns>model of history tracking.</returns>
        [Route("historytrackingtask", Name = "HistoryTrackingTask_Create")]
        [HttpPost]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult CreateJobHistoryTracking(HistoryTrackingOptions historyTracking)
        {
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", new MessageTemplateHelper().MessageTemplateByTaskName("history tracking", historyTracking, this.UserLogin), out _, false, false, historyTracking);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(historyTracking);
        }

        /// <summary>
        /// Update Job History Tracking.
        /// </summary>
        /// <param name="historyTracking">the history tracking.</param>
        /// <returns>model of history tracking.</returns>
        [Route("historytrackingtask", Name = "HistoryTrackingTask_Save")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update", smsFunctionName: "taskmanager")]
        public IActionResult SaveJobHistoryTracking(HistoryTrackingOptions historyTracking)
        {
            XElement element = new MessageTemplateHelper().MessageTemplateByTaskName("history tracking", historyTracking, this.UserLogin);
            this.CallCWS("TaskManagementAdaptor.SaveOneTimeSettings", element, out _, false, false, historyTracking);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(historyTracking);
        }
    }
}