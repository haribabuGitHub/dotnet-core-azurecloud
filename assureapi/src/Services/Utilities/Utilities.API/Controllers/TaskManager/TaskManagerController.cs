// <copyright file="TaskManagerController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    using Claims.Common;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.API.Helpers.TaskManager;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TaskManager Controller class.
    /// </summary>
    /// <seealso cref="Claims.UtilitiesAPI.Controllers.NonFdmBaseController" />
    [Route("taskmanager")]
    [ApiController]
    [Authorize]
    public class TaskManagerController : NonFdmBaseController
    {
        /// <summary>
        /// CUSTOM TASK.
        /// </summary>
        private const int CUSTOMTASKFUNCID = 59180;

        /// <summary>
        /// Task manager.
        /// </summary>
        private const int TASKMANGERFUNCID = 59170;

        /// <summary>
        /// The task manager.
        /// </summary>
        private readonly ITaskManager taskManager;

        /// <summary>
        /// The view XML convert.
        /// </summary>
        private XslCompiledTransform viewXMLConvert = default;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManagerController"/> class.
        /// </summary>
        /// <param name="taskManager">The taskmanager.</param>
        /// <param name="sharedServices">The sharedServices.</param>
        /// <param name="commonService">The commonService.</param>
        public TaskManagerController(ITaskManager taskManager, ISharedServices sharedServices, ICommonService commonService)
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
        /// TaskManager Settings.
        /// </summary>
        /// <returns>TaskManager Settings page model.</returns>
        [HttpOptions]
        [Route("scheduler", Name = "TaskManagerSettingsOption")]
        public IActionResult TaskManagerOptionSetModelOptions()
        {
            List<Link> links = new List<Link>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "self",
                Href = CommonFunctions.FormatHref(this.Url.Link("TaskManagerSettings", null), this.Configuration, this.IsHttps),
                Title = "TaskManager Model",
                Schema = NJsonSchema.JsonSchema.FromType<object>().ActualProperties,
            };
            links.Add(link);

            List<TaskTypeOption> taskList = new TaskManagerImplementation().GetTaskList(this.UserLogin, this.Configuration, this.ConnectionStrings);
            foreach (TaskTypeOption taskType in taskList)
            {
                link = new Link
                {
                    Method = HttpMethod.Get.Method,
                    Rel = "fetch",
                    Href = CommonFunctions.FormatHref(this.Url.Link("TaskManagerModel", new { taskTypeText = taskType.Label.Replace(" ", string.Empty).ToLower() }), this.Configuration, this.IsHttps),
                    Schema = NJsonSchema.JsonSchema.FromType<object>().ActualProperties,
                    Title = $"{taskType.Label} Model",
                };

                links.Add(link);

                link = new Link
                {
                    Method = HttpMethod.Get.Method,
                    Rel = "fetch",
                    Href = CommonFunctions.FormatHref(this.Url.Link("SubTaskList", new { tasktypeid = taskType.Value.Replace(" ", string.Empty).ToLower() }), this.Configuration, this.IsHttps),
                    Schema = NJsonSchema.JsonSchema.FromType<object>().ActualProperties,
                    Title = $"{taskType.Label} Model",
                };

                links.Add(link);
            }

            return this.Ok(new { links, title = "TaskManager" });
        }

        /// <summary>
        /// TaskManager Model Options.
        /// </summary>
        /// <param name="taskTypeText">task Type Text.</param>
        /// <returns>model of particular task.</returns>
        [HttpOptions]
        [Route("tasktypes/{taskTypeText}/models", Name = "TaskManagerModelOption")]
        public IActionResult TaskManagerModelOptions(string taskTypeText)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            List<Link> links = new List<Link>();
            taskManagerHelper.GetScheduledJobsLinks(taskTypeText, links, this.Configuration, this.Url, this.IsHttps, this.ConnectionStrings.TaskManagerDataSource);
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "self",
                Href = CommonFunctions.FormatHref(this.Url.Link("TaskManagerModel", new { taskTypeText }), this.Configuration, this.IsHttps),
                Title = "Taskmanager Model",
                Schema = taskManagerHelper.GetSchema(taskTypeText),
            };
            links.Add(link);
            return this.Ok(new { links, title = "Taskmanager Model" });
        }

        /// <summary>
        /// Gets the task manager settings data.
        /// </summary>
        /// <returns>The task manager settings data.</returns>
        [Route("scheduler", Name = "TaskManagerSettings")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult TaskManagerSettings()
        {
            TaskManagerSettings taskManagerSettings = new TaskManagerSettings();
            this.CallCWS("TaskManagementAdaptor.GetDetails", new MessageTemplateHelper().GetMessageTemplateForSetting(), out string returnValue, false, true, taskManagerSettings);

            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return this.Ok(new MessageTemplateHelper().FormatResponseForTaskData(this.UserLogin, this.Configuration, this.taskManager, this.ConnectionStrings, returnValue));
        }

        /// <summary>
        /// Tasks manager model.
        /// </summary>
        /// <param name="taskTypeText">The taskTypeText.</param>
        /// <returns>model of a task.</returns>
        [Route("tasktypes/{taskTypeText}/models", Name = "TaskManagerModel")]
        [HttpGet]
        public IActionResult TaskManagerModel(string taskTypeText)
        {
            string subTaskType = CommonFunctions.GetQueryString(this.Request, "SubTaskType");
            string configName = CommonFunctions.GetQueryString(this.Request, "ConfigName");
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            switch (taskTypeText.ToLower())
            {
                case "besscheduler":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        JobsImplementation obj2 = new JobsImplementation(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        Scheduler<BesSchedular> scheduler = new Scheduler<BesSchedular>(new BesSchedular());
                        scheduler.Models.Options.Links = this.UpdateLinks("BESScheduler");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return this.Ok(scheduler);
                    }

                case "historytracking":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        JobsImplementation obj2 = new JobsImplementation(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        Scheduler<HistoryTrackingOptions> scheduler = new Scheduler<HistoryTrackingOptions>(new HistoryTrackingOptions());
                        scheduler.Models.Options.Links = this.UpdateLinks("historytracking");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return this.Ok(scheduler);
                    }

                case "reservebalance":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        JobsImplementation obj2 = new JobsImplementation(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        ReserveBalance reserveBalance = new ReserveBalance
                        {
                            ReserveBalanceOptionsList = new TaskManagerHelper().GetReserveBalanceOptionList(this.ConnectionStrings, this.Configuration, this.UserLogin),
                        };
                        Scheduler<ReserveBalance> scheduler = new Scheduler<ReserveBalance>(reserveBalance);
                        scheduler.Models.Options.Links = this.UpdateLinks("ReserveBalance");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return this.Ok(scheduler);
                    }

                case "financialhistoryprocessing":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        JobsImplementation obj2 = new JobsImplementation(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        FinancialHistoryProcessing financialHistoryProcessing = new FinancialHistoryProcessing
                        {
                            ZeroBasedFinHistOptionsList = new TaskManagerHelper().GetFinancialHistoryOptionList(this.ConnectionStrings, this.Configuration, this.UserLogin),
                        };
                        Scheduler<FinancialHistoryProcessing> scheduler = new Scheduler<FinancialHistoryProcessing>(financialHistoryProcessing);
                        scheduler.Models.Options.Links = this.UpdateLinks("FinancialHistoryProcessing");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return this.Ok(scheduler);
                    }

                case "claimbalancing":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        JobsImplementation obj2 = new JobsImplementation(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        List<TaskType> lstBindList;
                        lstBindList = new TaskManagerHelper().GetPolicySystemsForCreate(this.ConnectionStrings, this.Configuration, this.UserLogin);
                        ClaimBalancing claimBalancing = new ClaimBalancing()
                        {
                            PolicySystemsClaimsBalancingList = lstBindList,
                            PolicySystemsClaimsBalancing = lstBindList[0].Value.ToString(),
                        };
                        Scheduler<ClaimBalancing> scheduler = new Scheduler<ClaimBalancing>(claimBalancing);
                        scheduler.Models.Options.Links = this.UpdateLinks("ClaimBalancing");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return this.Ok(scheduler);
                    }

                default:
                    {
                        if (taskManagerHelper.IsOptionSetAllowed(taskTypeText, this.UserLogin, this.Configuration, this.ConnectionStrings))
                        {
                            XmlDocument viewXmlDoc = new XmlDocument();
                            XsltArgumentList xsltArgs = new XsltArgumentList();
                            StringWriter sw = new StringWriter();

                            switch (taskTypeText.ToLower())
                            {
                                case "1099-miscandnec":
                                    {
                                        int optionSetId = 0;
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        TenMiscHelper tenMiscHelper = new TenMiscHelper();
                                        RM1099 rM1099 = tenMiscHelper.Get1099Data(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<RM1099> scheduler = new DataIntegratorScheduler<RM1099>(rM1099);
                                        scheduler.Models.Options.Links = this.UpdateLinks("tenmisc");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "mbr":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);

                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        MbrHelper mbrHelper = new MbrHelper();
                                        Mbr mbr = mbrHelper.GetMBRData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<Mbr> scheduler = new DataIntegratorScheduler<Mbr>(mbr);
                                        scheduler.Models.Options.Links = this.UpdateLinks("mbr");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "positivepay":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        PositivePayHelper ppyHelper = new PositivePayHelper();
                                        PositivePay ppy = ppyHelper.GetPositivePayData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<PositivePay> scheduler = new DataIntegratorScheduler<PositivePay>(ppy);
                                        scheduler.Models.Options.Links = this.UpdateLinks("positivepay");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "hr_interface":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        HRInterfaceHelper hrHelper = new HRInterfaceHelper();
                                        HRInterface hr = hrHelper.GetHrData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<HRInterface> scheduler = new DataIntegratorScheduler<HRInterface>(hr);
                                        scheduler.Models.Options.Links = this.UpdateLinks("hr_interface");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "customimport":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        CustomImportHelper customImportHelper = new CustomImportHelper();
                                        CustomImport customImport = customImportHelper.GetCustomImportData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<CustomImport> scheduler = new DataIntegratorScheduler<CustomImport>(customImport);
                                        scheduler.Models.Options.Links = this.UpdateLinks("customImport");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "mmsea":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        MmseaHelper mmseaHelper = new MmseaHelper();
                                        Mmsea mmsea = mmseaHelper.GetMMSEAData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<Mmsea> scheduler = new DataIntegratorScheduler<Mmsea>(mmsea);
                                        scheduler.Models.Options.Links = this.UpdateLinks("mmsea");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "ivans":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        IvansHelper ivansHelper = new IvansHelper();
                                        Ivans ivans = ivansHelper.GetIvansData(optionSetId, this.UserLogin );
                                        DataIntegratorScheduler<Ivans> scheduler = new DataIntegratorScheduler<Ivans>(ivans);
                                        scheduler.Models.Options.Links = this.UpdateLinks("ivans");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "pus":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        PusHelper pusHelper = new PusHelper();
                                        Pus pus = pusHelper.GetPUSData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<Pus> scheduler = new DataIntegratorScheduler<Pus>(pus);
                                        scheduler.Models.Options.Links = this.UpdateLinks("pus");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                case "edi-us":
                                    {
                                        int optionSetId = 0;
                                        taskTypeText = taskManagerHelper.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
                                        viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        JobsImplementation obj2 = new JobsImplementation(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        EdiUSHelper ediHelper = new EdiUSHelper();
                                        EdiUS ediUS = ediHelper.GetEdiUSData(optionSetId, this.UserLogin, subTaskType, configName);
                                        DataIntegratorScheduler<EdiUS> scheduler = new DataIntegratorScheduler<EdiUS>(ediUS);
                                        scheduler.Models.Options.Links = this.UpdateLinks("ediUS");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return this.Ok(scheduler);
                                    }

                                default:
                                    {
                                        return this.Ok(true);
                                    }
                            }
                        }
                        else
                        {
                            List<string> lstTaskTypeId = new TaskManagerImplementation().GetTaskList(this.UserLogin, this.Configuration, this.ConnectionStrings).Where(x => x.Label.Replace(" ", string.Empty).Equals(taskTypeText, StringComparison.InvariantCultureIgnoreCase)).Select(x => x.Value).ToList();
                            XmlDocument viewXmlDoc = new XmlDocument();
                            viewXmlDoc.LoadXml(taskManagerHelper.GetXmlSchedulerTask(taskTypeText, this.UserLogin));
                            XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                            XsltArgumentList xsltArgs = new XsltArgumentList();
                            JobsImplementation obj2 = new JobsImplementation(document);
                            StringWriter sw = new StringWriter();
                            xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                            Scheduler<CustomTask> scheduler = new Scheduler<CustomTask>(new CustomTask());
                            scheduler.Models.JobsParameter.CustomParameter = new TaskManagerHelper().GetCustomTaskDetails(Convert.ToInt32(lstTaskTypeId[0]), this.ConnectionStrings.TaskManagerDataSource, this.UserLogin).Arguments;
                            scheduler.Models.Options.Links = this.UpdateLinks("custom", true);
                            this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                            scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                            return this.Ok(scheduler);
                        }
                    }
            }
        }

        /// <summary>
        /// GetJobsPermission.
        /// </summary>
        /// <returns>Gets the job edit/delete permissions.</returns>
        [Route("permission", Name = "taskmanager_permission")]
        [HttpGet]
        public IActionResult GetJobsPermission()
        {
            UtilitiesHelper utilityHelper = new UtilitiesHelper();
            Dictionary<string, bool> objpermissions = new Dictionary<string, bool>();
            var permissionNodeName = utilityHelper.GetSecurityPrefix("taskmanager", this.RouteData, this.UserLogin);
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

        /// <summary>
        /// Tasks manager model.
        /// </summary>
        /// <param name="taskTypeId">The taskTypeId.</param>
        /// <returns>model of a task.</returns>
        [Route("tasktypes/{taskTypeId}/subtasktypes", Name = "SubTaskList")]
        [HttpGet]
        public IActionResult SubTaskList(int taskTypeId)
        {
            TaskManagers taskManagers = new TaskManagers();
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            taskManagers.SubTaskList = taskManagerHelper.BindSubTaskListData(this.UserLogin, taskTypeId);
            return this.Ok(taskManagers.SubTaskList);
        }

        /// <summary>
        /// Update Links.
        /// </summary>
        /// <param name="url">the url.</param>
        /// <param name="isCustomTask">the is custom task.</param>
        /// <returns>List of link.</returns>
        private List<Link> UpdateLinks(string url, bool isCustomTask = false)
        {
            List<Link> lstLink = new List<Link>();
            if (this.UserLogin.IsAllowedEx(isCustomTask ? CUSTOMTASKFUNCID : TASKMANGERFUNCID, 2))
            {
                Link link = new Link()
                {
                    Href = CommonFunctions.FormatHref(this.Url.Link($"{url}_Create", null), this.Configuration, this.IsHttps),
                    Method = HttpMethod.Post.Method,
                    Rel = "Save",
                    Title = "Save Task",
                };
                lstLink.Add(link);
                link = new Link()
                {
                    Href = CommonFunctions.FormatHref(this.Url.Link($"{url}_Save", null), this.Configuration, this.IsHttps),
                    Method = HttpMethod.Put.Method,
                    Rel = "Update",
                    Title = "Update Task",
                };
                lstLink.Add(link);
            }

            return lstLink;
        }
    }
}