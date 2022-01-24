// <copyright file="TaskManagerController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.API.Controllers.Taskmanager
{
    using System;
    using System.Collections.Generic;
    using System.IO;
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
                    //// Schema = new TaskManagerHelper().GetSchema(taskType.Label),
                    Title = $"{taskType.Label} Model",
                };
                links.Add(link);
            }

            return new OkObjectResult(new { links, title = "TaskManager" });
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
            return new OkObjectResult(new { links, title = "Taskmanager Model" });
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

            return new OkObjectResult(new MessageTemplateHelper().FormatResponseForTaskData(this.UserLogin, this.Configuration, this.taskManager, this.ConnectionStrings, returnValue));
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
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            switch (taskTypeText.ToLower())
            {
                case "financialhistoryprocessing":
                    {
                        return this.Ok(new Scheduler<FinancialHistory>(new FinancialHistory()));
                    }

                case "billingscheduler":
                    {
                        BillingSchedular billingSchedular = new BillingSchedular
                        {
                            BillingOptionList = taskManagerHelper.BindListData("billingschedular"),
                        };
                        return this.Ok(new Scheduler<BillingSchedular>(billingSchedular));
                    }

                case "besscheduler":
                case "historytracking":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanagerxml/BES.xml"));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        TMImpl obj2 = new TMImpl(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        Scheduler<BesSchedular> scheduler = new Scheduler<BesSchedular>(new BesSchedular());
                        scheduler.Models.Options.Links = this.UpdateLinks("CreateJobBESScheduler");
                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return new OkObjectResult(scheduler);
                    }

                case "printbatchfroiacord":
                    {
                        return this.Ok(new Scheduler<PrintBatchFroiAcord>(new PrintBatchFroiAcord()));
                    }

                case "processoverduediaries":
                    {
                        return this.Ok(new Scheduler<ProcessOverdueDiaries>(new ProcessOverdueDiaries()));
                    }

                case "policysystemupdate":
                    {
                        PolicySystemUpdate policySystemUpdate = new PolicySystemUpdate
                        {
                            PolicySystemList = taskManagerHelper.GetPolicySystemsList(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId),
                        };
                        return this.Ok(new Scheduler<PolicySystemUpdate>(policySystemUpdate));
                    }

                case "printcheckbatch":
                    {
                        return this.Ok(new Scheduler<PrintCheckBatch>(new PrintCheckBatch()));
                    }

                case "claimbalancing":
                    {
                        ClaimBalancing claimBalancing = new ClaimBalancing
                        {
                            PolicySystemList = taskManagerHelper.GetPolicySystemsList(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId),
                        };
                        return this.Ok(new Scheduler<ClaimBalancing>(claimBalancing));
                    }

                case "fraudanalyticsscheduler":
                    {
                        XmlDocument viewXmlDoc = new XmlDocument();
                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanagerxml/FAS.xml"));
                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                        XsltArgumentList xsltArgs = new XsltArgumentList();
                        TMImpl obj2 = new TMImpl(document);
                        StringWriter sw = new StringWriter();
                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                        RMConfigurator objRMConfig = new RMConfigurator(this.Configuration);
                        Scheduler<FraudAnalyticsScheduler> scheduler = new Scheduler<FraudAnalyticsScheduler>(new FraudAnalyticsScheduler
                        {
                            AvailableLossComponentsList = taskManagerHelper.GetCodesList(1002, this.UserLogin.objRiskmasterDatabase.ConnectionString),
                            AvailableCTypeComponentsList = taskManagerHelper.GetCodesList(1023, this.UserLogin.objRiskmasterDatabase.ConnectionString),
                            RMALocation = objRMConfig.BasePath + @"\userdata",
                        });

                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                        return new OkObjectResult(scheduler);
                    }

                case "automailmerge":
                    {
                        return this.Ok(new Scheduler<AutoMailMerge>(new AutoMailMerge()));
                    }

                case "reservebalance":
                    {
                        ReserveBalance reserveBalance = new ReserveBalance
                        {
                            ListReserveBalance = taskManagerHelper.BindListData("reserveBalance"),
                        };
                        return this.Ok(new Scheduler<ReserveBalance>(reserveBalance));
                    }

                case "gmailsync":
                    {
                        return this.Ok(new Scheduler<GmailSync>(new GmailSync()));
                    }

                case "wcrecalcutility":
                    {
                        return this.Ok(new Scheduler<WCRecalcUtility>(new WCRecalcUtility()));
                    }

                case "printbatcheob":
                    {
                        return this.Ok(new Scheduler<PrintBatchEob>(new PrintBatchEob()));
                    }

                case "autocheckbatch":
                    {
                        AutoCheckBatch autoCheckBatch = new AutoCheckBatch
                        {
                            ListAccounts = taskManagerHelper.GetAccountList(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId),
                        };
                        return this.Ok(new Scheduler<AutoCheckBatch>(autoCheckBatch));
                    }

                case "importpackage":
                    {
                        return this.Ok(new Scheduler<ImportPackage>(new ImportPackage()));
                    }

                case "downsizeutility":
                    {
                        return this.Ok(new Scheduler<DownSizeUtlity>(new DownSizeUtlity()));
                    }

                case "upsizeutility":
                    {
                        return this.Ok(new Scheduler<UpSizeUtlity>(new UpSizeUtlity()));
                    }

                case "fdftopdfconverter":
                    {
                        FdfToPdfConverter fDFToPDFConverter = new FdfToPdfConverter
                        {
                            ListDurationorRecords = taskManagerHelper.BindListData("fdftopdfconverter"),
                        };
                        return this.Ok(new Scheduler<FdfToPdfConverter>(fDFToPDFConverter));
                    }

                case "updaterecentevents":
                    {
                        return this.Ok(new Scheduler<UpdateRecentEvents>(new UpdateRecentEvents()));
                    }

                case "docTortf":
                    {
                        DocToRtf docToRtf = new DocToRtf
                        {
                            Servers = taskManagerHelper.BindListData("doctortf"),
                        };
                        return this.Ok(new Scheduler<DocToRtf>(docToRtf));
                    }

                case "emailtracking":
                    {
                        return this.Ok(new Scheduler<EmailTracking>(new EmailTracking()));
                    }

                case "xybionmbr":
                    {
                        return this.Ok(new Scheduler<XybionMbr>(new XybionMbr()));
                    }

                case "syncelasticsearchdocuments":
                    {
                        return this.Ok(new Scheduler<ElasticSearch>(new ElasticSearch()));
                    }

                case "importeob":
                    {
                        return this.Ok(new Scheduler<ImportEob>(new ImportEob()));
                    }

                case "currencyexchangeinterface":
                    {
                        CurrencyExchange currencyExchange = new CurrencyExchange
                        {
                            FilePath = this.UserLogin.objRiskmasterDatabase.GlobalDocPath,
                        };
                        return this.Ok(new Scheduler<CurrencyExchange>(currencyExchange));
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
                                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanageroptionsetxml/1099-MISCAndNEC.xml"));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        TMImpl obj2 = new TMImpl(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        RM1099 rM1099 = new RM1099();
                                        DataIntegratorScheduler<RM1099> scheduler = new DataIntegratorScheduler<RM1099>(rM1099);
                                        scheduler.Models.Options.Links = this.UpdateLinks("tenmisc_save");
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return new OkObjectResult(scheduler);
                                    }

                                case "claimdeletiontool":
                                    {
                                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanageroptionsetxml/ClaimDeletion.xml"));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        TMImpl obj2 = new TMImpl(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        DataIntegratorScheduler<ClaimDeletionData> scheduler = new DataIntegratorScheduler<ClaimDeletionData>(new ClaimDeletionData()
                                        {
                                            LobList = taskManagerHelper.BindLOBList(this.UserLogin.objRiskmasterDatabase.ConnectionString),
                                            MarkClaimForDeletionList = taskManagerHelper.BindMarkClaimForDeletionListData(),
                                        });
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return new OkObjectResult(scheduler);
                                    }

                                case "datevalidationtool":
                                    {
                                        viewXmlDoc.Load(Path.Combine("App_Data", "taskmanageroptionsetxml/DateValidation.xml"));
                                        XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
                                        TMImpl obj2 = new TMImpl(document);
                                        xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
                                        DataIntegratorScheduler<DateValidation> scheduler = new DataIntegratorScheduler<DateValidation>(new DateValidation());
                                        this.XslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
                                        scheduler.View = Newtonsoft.Json.JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
                                        return new OkObjectResult(scheduler);
                                    }

                                case "wordmergedoctodocx":
                                    {
                                        return this.Ok(new DataIntegratorScheduler<WordMergeDocToDocx>(new WordMergeDocToDocx()));
                                    }

                                default:
                                    {
                                        return this.Ok(true);
                                    }
                            }
                        }
                        else
                        {
                            return this.Ok(new Scheduler<object>(new object()));
                        }
                    }
            }
        }

        /// <summary>
        /// Gets check batch print settings.
        /// </summary>
        /// <param name="accountkey">the account Key.</param>
        /// <returns>The task manager job status.</returns>
        [Route("checkbatchprintsettings", Name = "CheckBatchPrintSettings")]
        [HttpGet]
        [ModuleAuthorize(permissionType: "view", smsFunctionName: "taskmanager")]
        public IActionResult CheckBatchPrintSettings([FromQuery] string accountkey)
        {
            PrintCheckBatchSettingsList printCheckBatchSettings = new PrintCheckBatchSettingsList();
            this.CallCWS("TaskManagementAdaptor.GetBankAccList", new MessageTemplateHelper().GetMessageTemplateForBankAccList(accountkey), out string returnValue, false, true, printCheckBatchSettings);
            if (this.Errors.Count > 0)
            {
                return this.Ok(new ApiMessage() { Message = this.Errors[0].ErrorDescription, Type = MessageType.ERROR });
            }

            return new OkObjectResult(new MessageTemplateHelper().FormatResponse(returnValue, this.UserLogin.objRiskmasterDatabase.ConnectionString));
        }

        /// <summary>
        /// Update Links.
        /// </summary>
        /// <param name="url">the url.</param>
        /// <returns>List of link.</returns>
        private List<Link> UpdateLinks(string url)
        {
            List<Link> lstLink = new List<Link>();
            if (this.UserLogin.IsAllowedEx(TASKMANGERFUNCID, 2))
            {
                Link link = new Link()
                {
                    Href = CommonFunctions.FormatHref(this.Url.Link(url, null), this.Configuration, this.IsHttps),
                    Method = HttpMethod.Post.Method,
                    Rel = "Save",
                    Title = "Save Task",
                };
                lstLink.Add(link);
            }

            return lstLink;
        }
    }
}