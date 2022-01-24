// <copyright file="MessageTemplateHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using CronExpressionDescriptor;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// MessageTemplate Helper Class.
    /// </summary>
    public class MessageTemplateHelper
    {
        /// <summary>
        /// configKeys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// request.
        /// </summary>
        private readonly HttpRequest request;

        /// <summary>
        /// httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// url.
        /// </summary>
        private readonly IUrlHelper url;

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageTemplateHelper"/> class.
        /// </summary>
        public MessageTemplateHelper()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageTemplateHelper"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="httpContext">httpContext.</param>
        /// <param name="urlHelper">urlHelper.</param>
        public MessageTemplateHelper(IConfiguration configuration, HttpRequest httpRequest, IHttpContextAccessor httpContext, IUrlHelper urlHelper)
        {
            this.url = urlHelper;
            this.configKeys = configuration;
            this.request = httpRequest;
            this.httpContextAccessor = httpContext;
        }

        /// <summary>
        /// Formats the response.
        /// </summary>
        /// <param name="returnValue">The return value.</param>
        /// <param name="connectionString">The connection string.</param>
        /// <returns>objec of PrintCheckBatchSettingsListFormat.</returns>
        internal PrintCheckBatchSettingsListFormat FormatResponse(string returnValue, string connectionString)
        {
            TaskManagerHelper objHelper = new TaskManagerHelper();
            PrintCheckBatchSettingsListFormat printCheckBatchSettingsListFormat = new PrintCheckBatchSettingsListFormat();
            if (!string.IsNullOrEmpty(returnValue))
            {
                PrintCheckBatchSettingsList printCheckBatchSettingsList = returnValue.DeserializeXML<PrintCheckBatchSettingsList>();
                printCheckBatchSettingsListFormat.HashKeyValue = printCheckBatchSettingsList.Document.BankAccountList.AccountId;
                printCheckBatchSettingsListFormat.DistributionTypeList = printCheckBatchSettingsList.Document.BankAccountList.DistributionTypes.DistributionType;
                printCheckBatchSettingsListFormat.AccountList = printCheckBatchSettingsList.Document.BankAccountList.Account.AccountList;
                printCheckBatchSettingsListFormat.StockList = printCheckBatchSettingsList.Document.BankAccountList.Stock.StockList;
                printCheckBatchSettingsListFormat.OrgHierarchyLevelList = objHelper.GetOrgLevelList(connectionString);
                printCheckBatchSettingsListFormat.PostCheckReportList = objHelper.PostcheckRegisterReportTypeList();
                printCheckBatchSettingsListFormat.OrderFieldList = objHelper.GetOrderFieldDataList();
            }

            return printCheckBatchSettingsListFormat;
        }

        /// <summary>
        /// Format Response For TaskData.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="taskManager">taskManager.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="returnValue">returnValue.</param>
        /// <returns>object of TaskManagers.</returns>
        internal TaskManagers FormatResponseForTaskData(UserLogin userLogin, IConfiguration configJson, ITaskManager taskManager, ConnectionStrings connectionStringKeys, string returnValue)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            TaskManagers taskManagers = new TaskManagers();
            if (!string.IsNullOrEmpty(returnValue))
            {
                TaskManagerSettings taskManagerSettings = returnValue.DeserializeXML<TaskManagerSettings>();
                taskManagers.TaskTypeList = taskManagerSettings.Document.Details.TaskType;
                taskManagers.TaskTypeFilteredList = taskManager.GetTaskList(userLogin, configJson, connectionStringKeys, true);
                taskManagers.SendEmailOptionsList = taskManagerHelper.GetEmailOptionList();
                taskManagers.SubTaskList = taskManagerHelper.BindSubTaskListData();
                taskManagers.IsMultiCovOn = taskManagerSettings.Document.Details.IsMultiCovOn != "0";
                taskManagers.SystemTimeZone = taskManagerSettings.Document.Details.SystemTimeZone;
                taskManagers.TimeZoneOffset = taskManagerSettings.Document.Details.TimeZoneOffset;
                taskManagers.SendNotificationTo = taskManagerSettings.Document.Details.SendNotificationTo;
                taskManagers.SendEmailNotification = taskManagerSettings.Document.Details.SendEmailNotification.Equals(1);
                taskManagers.SendEmailOptions = taskManagerSettings.Document.Details.SendEmailOptions;
                taskManagers.SendJobFilesInEmail = taskManagerSettings.Document.Details.SendJobFilesInEmail.Equals(1);
            }

            return taskManagers;
        }

        /// <summary>
        /// Gets the message template for bank acc list.
        /// </summary>
        /// <param name="accountkey">The accountkey.</param>
        /// <returns>XElement.</returns>
        internal XElement GetMessageTemplateForBankAccList(string accountkey)
        {
            XElement oTemplate = XElement.Parse(@"
            <Message>
                <Authorization></Authorization> 
                    <Call>
                        <Function>TaskManagementAdaptor.GetBankAccList</Function> 
                    </Call>
                    <Document>
                        <BankAccountList>
                            <AccountId>" + accountkey + @"</AccountId>
                            <Account></Account>
                            <Stock></Stock>
                            <DistributionTypes></DistributionTypes>
                            <EFTDistributionType></EFTDistributionType>
                            <OrghierarchyLevelPre></OrghierarchyLevelPre>
                        </BankAccountList>
                    </Document>
            </Message>
            ");

            return oTemplate;
        }

        /// <summary>
        /// Gets the message template.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="lookupSearchFilter">the lookupsearch filter.</param>
        /// <param name="sortExpression">the sort expression.</param>
        /// <param name="authenticationToken">the authentication Token.</param>
        /// <returns>object of XElement.</returns>
        internal XElement GetMessageTemplate(long jobId, UserLogin userLogin, int pageNumber = 1, int pageSize = 50, string lookupSearchFilter = "", string sortExpression = "", string authenticationToken = "")
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization></Authorization>");
            sXml = sXml.Append("<Call><Function></Function></Call><Document><Status><SelectedRow>");
            sXml = sXml.Append(jobId);
            sXml = sXml.Append("</SelectedRow><LangCodeID>");
            sXml = sXml.Append(userLogin.objUser.NlsCode);
            sXml = sXml.Append("</LangCodeID>");
            sXml = sXml.Append("<AuthenticationToken>");
            sXml = sXml.Append(authenticationToken);
            sXml = sXml.Append("</AuthenticationToken>");
            sXml = sXml.Append("<PageNumber>");
            sXml = sXml.Append(pageNumber);
            sXml = sXml.Append("</PageNumber>");
            sXml = sXml.Append("<SortExpression>");
            sXml = sXml.Append(sortExpression);
            sXml = sXml.Append("</SortExpression>");
            sXml = sXml.Append("<SearchFilter>");
            sXml = sXml.Append(lookupSearchFilter);
            sXml = sXml.Append("</SearchFilter>");
            sXml = sXml.Append("<PageSize>");
            sXml = sXml.Append(pageSize);
            sXml = sXml.Append("</PageSize>");
            sXml = sXml.Append("</Status></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the message template for setting.
        /// </summary>
        /// <returns>XElement.</returns>
        internal XElement GetMessageTemplateForSetting()
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization></Authorization>");
            sXml = sXml.Append("<Call><Function></Function></Call><Document><TaskType/><TaskTypeText /><SubTaskType/><SubTaskTypeText/><ScheduleType /><ScheduleTypeText /> ");
            sXml = sXml.Append("</Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the message template for job status.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <returns>XElement.</returns>
        internal XElement GetMessageTemplateForJobStatus(long jobId)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization></Authorization>");
            sXml = sXml.Append("<Call><Function></Function></Call><Document><Status><JobId>");
            sXml = sXml.Append(jobId);
            sXml = sXml.Append("</JobId><StatusDetails/></Status></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Messages the template for create BES task.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <param name="jobDetails">The job details.</param>
        /// <param name="userlogin">The userlogin.</param>
        /// <returns>XElement.</returns>
        internal XElement MessageTemplateByTaskName(string taskName, dynamic jobDetails, UserLogin userlogin)
        {
            StringBuilder sXml = new StringBuilder("<Message>");
            sXml = sXml.Append("<Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization><Call><Function ></Function></Call><Document><Details>");
            sXml = sXml.Append("<ScheduleTypeId></ScheduleTypeId>");
            sXml = sXml.Append("<ScheduleTypeText></ScheduleTypeText>");
            sXml = sXml.Append("<LangCode>");
            sXml = sXml.Append(userlogin.objUser.NlsCode);
            sXml = sXml.Append("</LangCode>");
            sXml = sXml.Append("<CronExpression>");
            sXml = sXml.Append(jobDetails.TaskManager.CronExpression);
            sXml = sXml.Append("</CronExpression>");
            sXml = sXml.Append("<TaskTypeText>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskName);
            sXml = sXml.Append("</TaskTypeText>");
            sXml = sXml.Append("<TaskNameLabel>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskLabel);
            sXml = sXml.Append("</TaskNameLabel>");
            sXml = sXml.Append("<SubTaskNameLabel>");
            sXml = sXml.Append(jobDetails.TaskManager.SubTaskLabel);
            sXml = sXml.Append("</SubTaskNameLabel>");
            sXml = sXml.Append("<ScheduleId>");
            sXml = sXml.Append(jobDetails.TaskManager.ScheduleId);
            sXml = sXml.Append("</ScheduleId>");
            sXml = sXml.Append("<chkAdd_EmailNotification>");
            sXml = sXml.Append(jobDetails.TaskManager.SendEmailNotification);
            sXml = sXml.Append("</chkAdd_EmailNotification>");
            sXml = sXml.Append("<rbStatus_TMEmailNotification>");
            sXml = sXml.Append(jobDetails.TaskManager.SendEmailOptions);
            sXml = sXml.Append("</rbStatus_TMEmailNotification>");
            sXml = sXml.Append("<LoginUserNameToEmail>");
            sXml = sXml.Append(jobDetails.TaskManager.SendNotificationTo);
            sXml = sXml.Append("</LoginUserNameToEmail>");
            sXml = sXml.Append("<chkRemove_JobFiles>");
            sXml = sXml.Append(jobDetails.TaskManager.SendJobFilesInEmail);
            sXml = sXml.Append("</chkRemove_JobFiles>");
            sXml = sXml.Append("<TaskType>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskType);
            sXml = sXml.Append("</TaskType>");
            sXml = sXml.Append("<TaskName>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskName);
            sXml = sXml.Append("</TaskName>");
            sXml = sXml.Append("<SubTaskValue>");
            sXml = sXml.Append(jobDetails.TaskManager.SubTaskType);
            sXml = sXml.Append("</SubTaskValue>");
            sXml = sXml.Append("<OptionsetId>");
            sXml = sXml.Append(jobDetails.TaskManager.OptionSetId);
            sXml = sXml.Append("</OptionsetId>");
            sXml = sXml.Append("<SystemModuleName>");
            sXml = sXml.Append(jobDetails.TaskManager.SystemModuleName);
            sXml = sXml.Append("</SystemModuleName>");
            sXml = sXml.Append("<IsDataIntegratorTask>");
            sXml = sXml.Append(jobDetails.TaskManager.IsDataIntegratorTask ? "-1" : "0");
            sXml = sXml.Append("</IsDataIntegratorTask>");
            switch (taskName.ToLower())
            {
                case "bes scheduler":
                    {
                        sXml = sXml.Append("<AdminLogin>");
                        sXml = sXml.Append(jobDetails.AdminLogin);
                        sXml = sXml.Append("</AdminLogin>");
                        sXml = sXml.Append("<AdminPassword>");
                        sXml = sXml.Append(jobDetails.AdminPassword);
                        sXml = sXml.Append("</AdminPassword>");
                        sXml = sXml.Append("<chkFirstTimeExecuteAfterUpgrade>");
                        sXml = sXml.Append(jobDetails.FirstTimeExecuteAfterUpgrade);
                        sXml = sXml.Append("</chkFirstTimeExecuteAfterUpgrade>");
                    }

                    break;
                case "financial history processing":
                    {
                        sXml = sXml.Append("<ZeroBasedFinHist>");
                        sXml = sXml.Append(jobDetails.ZeroBasedFinHist);
                        sXml = sXml.Append("</ZeroBasedFinHist>");
                        sXml = sXml.Append("<ClaimBasedFinHist>");
                        sXml = sXml.Append(jobDetails.ClaimBasedFinHist);
                        sXml = sXml.Append("</ClaimBasedFinHist>");
                        sXml = sXml.Append("<EventBasedFinHist>");
                        sXml = sXml.Append(jobDetails.EventBasedFinHist);
                        sXml = sXml.Append("</EventBasedFinHist>");
                        sXml = sXml.Append("<RecreateFinHist>");
                        sXml = sXml.Append(jobDetails.ReCreateFinHist);
                        sXml = sXml.Append("</RecreateFinHist>");
                    }

                    break;
            }

            sXml = sXml.Append("<saved></saved></Details></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message Template For OptionSet.
        /// </summary>
        /// <param name="jobDetails">jobDetails.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <returns>string value.</returns>
        internal string MessageTemplateForOptionSet(TaskManagers jobDetails, UserLogin userlogin)
        {
            StringBuilder sXml = new StringBuilder("<Details>");
            sXml = sXml.Append("<ScheduleTypeId></ScheduleTypeId>");
            sXml = sXml.Append("<ScheduleTypeText></ScheduleTypeText>");
            sXml = sXml.Append("<LangCode>");
            sXml = sXml.Append(userlogin.objUser.NlsCode);
            sXml = sXml.Append("</LangCode>");
            sXml = sXml.Append("<LoginUserNameToEmail>");
            sXml = sXml.Append(userlogin.objUser.Email);
            sXml = sXml.Append("</LoginUserNameToEmail>");
            sXml = sXml.Append("<CronExpression>");
            sXml = sXml.Append(jobDetails.CronExpression);
            sXml = sXml.Append("</CronExpression>");
            sXml = sXml.Append("<TaskTypeText>");
            sXml = sXml.Append(jobDetails.TaskName);
            sXml = sXml.Append("</TaskTypeText>");
            sXml = sXml.Append("<TaskNameLabel>");
            sXml = sXml.Append(jobDetails.TaskLabel);
            sXml = sXml.Append("</TaskNameLabel>");
            sXml = sXml.Append("<SubTaskNameLabel>");
            sXml = sXml.Append(jobDetails.SubTaskLabel);
            sXml = sXml.Append("</SubTaskNameLabel>");
            sXml = sXml.Append("<ScheduleId>");
            sXml = sXml.Append(jobDetails.ScheduleId);
            sXml = sXml.Append("</ScheduleId>");
            sXml = sXml.Append("<chkAdd_EmailNotification>");
            sXml = sXml.Append(jobDetails.SendEmailNotification);
            sXml = sXml.Append("</chkAdd_EmailNotification>");
            sXml = sXml.Append("<rbStatus_TMEmailNotification>");
            sXml = sXml.Append(jobDetails.SendEmailOptions);
            sXml = sXml.Append("</rbStatus_TMEmailNotification>");
            sXml = sXml.Append("<LoginUserNameToEmail>");
            sXml = sXml.Append(jobDetails.SendNotificationTo);
            sXml = sXml.Append("</LoginUserNameToEmail>");
            sXml = sXml.Append("<chkRemove_JobFiles>");
            sXml = sXml.Append(jobDetails.SendJobFilesInEmail);
            sXml = sXml.Append("</chkRemove_JobFiles>");
            sXml = sXml.Append("<TaskType>");
            sXml = sXml.Append(jobDetails.TaskType);
            sXml = sXml.Append("</TaskType>");
            sXml = sXml.Append("<TaskName>");
            sXml = sXml.Append(jobDetails.TaskName);
            sXml = sXml.Append("</TaskName>");
            sXml = sXml.Append("<SubTaskValue>");
            sXml = sXml.Append(jobDetails.SubTaskType);
            sXml = sXml.Append("</SubTaskValue>");
            sXml = sXml.Append("<OptionsetId>");
            sXml = sXml.Append(jobDetails.OptionSetId);
            sXml = sXml.Append("</OptionsetId>");
            sXml = sXml.Append("<SubTaskValue>");
            sXml = sXml.Append(jobDetails.SystemModuleName);
            sXml = sXml.Append("</SubTaskValue>");
            sXml = sXml.Append("<IsDataIntegratorTask>");
            sXml = sXml.Append(-1);
            sXml = sXml.Append("</IsDataIntegratorTask>");
            sXml = sXml.Append("<saved></saved><SystemModuleName></SystemModuleName></Details>");
            return sXml.ToString();
        }

        /// <summary>
        /// Messages the template for task.
        /// </summary>
        /// <param name="jobid">The jobid.</param>
        /// <param name="tmConnectionString">The tm connection string.</param>
        /// <returns>XElement.</returns>
        internal XElement MessageTemplateForTask(long jobid, string tmConnectionString)
        {
            string systemModuleName = new TaskManagerHelper().GetTaskTypeDetailsByColumnName(jobid, tmConnectionString, "SYSTEM_MODULE_NAME");
            return XElement.Parse(@"<Message>
                  <Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization>
                  <Call>
                    <Function></Function>
                  </Call>
                  <Document>
                  <Details>                  
                  <ScheduleId>" + jobid + @"</ScheduleId>
                  <SystemModuleName>" + systemModuleName + @"</SystemModuleName>
                  <LangCode>1033</LangCode>
                </Details>
              </Document>
            </Message>");
        }

        /// <summary>
        /// Formats the archived jobs response.
        /// </summary>
        /// <param name="returnValue">The return value.</param>
        /// <param name="format">The format.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="isHttps">the isHttps.</param>
        /// <param name="start">The start.</param>
        /// <param name="filter">The type.</param>
        /// <param name="isAllowed">is allowed.</param>
        /// <returns>object of Job model class.</returns>
        internal Job FormatArchivedJobsResponse(string returnValue, string format, int pageSize, bool isHttps, int start, string filter, bool isAllowed)
        {
            Jobs objJobs = new Jobs();
            if (!string.IsNullOrEmpty(returnValue))
            {
                objJobs = returnValue.DeserializeXML<Jobs>();
            }

            List<Link> lstLink = default;
            Job objJob = new Job();
            start--;
            List<JobOption> jobsData = filter.Equals("archivejobs", System.StringComparison.InvariantCultureIgnoreCase) ? objJobs.Document.TaskDocument.ArchivedTaskInfoList.Option : objJobs.Document.TaskDocument.ArchivedTaskInfoList.Option.FindAll(p => p.TaskState.Replace(" ", string.Empty).Trim().Equals(filter, System.StringComparison.InvariantCultureIgnoreCase));
            jobsData.ForEach(x =>
            {
                lstLink = new List<Link>();
                Link link = new Link()
                {
                    Rel = "status",
                    Method = HttpMethod.Get.Method,
                    Href = CommonFunctions.FormatHref(this.url.Link("JobStatusView", new { jobid = x.JobId }), this.configKeys, isHttps),
                    Title = "Jobs Status",
                };
                lstLink.Add(link);
                if (isAllowed)
                {
                    Link downloadLink = new Link()
                    {
                        Rel = "download",
                        Method = HttpMethod.Get.Method,
                        Href = CommonFunctions.FormatHref(this.url.Link("DownloadJob", new { jobid = x.JobId }), this.configKeys, isHttps),
                        Title = "Download Job Files",
                    };
                    lstLink.Add(downloadLink);
                }

                x.Links = lstLink;
            });
            objJob.Embedded = new JobsList() { Jobs = jobsData };
            objJob.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.ArchivedTaskInfoList.PageSize), this.httpContextAccessor, Conversion.ConvertStrToLong(objJobs.Document.TaskDocument.ArchivedTaskInfoList.TotalRecords), this.configKeys, format);
            return objJob;
        }

        /// <summary>
        /// Formats the Schedule task data.
        /// </summary>
        /// <param name="returnValue">The return value.</param>
        /// <param name="format">the format.</param>
        /// <param name="pageSize">The record per page.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="start">the start.</param>
        /// <param name="isDeleteAllowed">is delete allowed.</param>
        /// <returns>object of ScheduledJobs.</returns>
        internal ScheduledJobs FormatData(string returnValue, string format, int pageSize, bool isHttps, int start, bool isDeleteAllowed)
        {
            ScheduledJobs objScheduledJobs;
            List<Link> lstLink = default;
            Link link = default;
            start--;
            if (!string.IsNullOrEmpty(returnValue))
            {
                List<HrefLink> itmHref = new List<HrefLink>();
                ScheduledJob objScheduledJob = returnValue.DeserializeXML<ScheduledJob>();
                string hreflink = string.Empty;
                objScheduledJob.Document.TaskInfoList.Option.ForEach(x =>
                {
                    lstLink = new List<Link>();
                    link = new Link
                    {
                        Rel = "self",
                        Method = HttpMethod.Get.Method,
                    };
                    hreflink = CommonFunctions.FormatHref(this.url.Link("GetJobDetailsView", new { jobid = x.ScheduleId }), this.configKeys, isHttps);
                    link.Href = hreflink;
                    link.Title = "Scheduled Task";
                    lstLink.Add(link);
                    itmHref.Add(new HrefLink() { Href = hreflink });
                    if (isDeleteAllowed)
                    {
                        link = new Link
                        {
                            Rel = "delete",
                            Method = HttpMethod.Delete.Method,
                        };
                        hreflink = CommonFunctions.FormatHref(this.url.Link("DownloadJob", new { jobid = x.ScheduleId }), this.configKeys, isHttps);
                        link.Href = hreflink;
                        link.Title = "Delete Scheduled Task";
                        lstLink.Add(link);
                        itmHref.Add(new HrefLink() { Href = hreflink });
                    }

                    x.Links = lstLink;
                });

                objScheduledJobs = new ScheduledJobs
                {
                    Embedded = new ScheduledJobsList() { Jobs = objScheduledJob.Document.TaskInfoList.Option },
                };
                objScheduledJobs.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, objScheduledJob.Document.TaskInfoList.PageSize, this.httpContextAccessor, objScheduledJob.Document.TaskInfoList.TotalRecords, this.configKeys, format, itmHref);
            }
            else
            {
                objScheduledJobs = new ScheduledJobs
                {
                    Embedded = new ScheduledJobsList() { Jobs = new List<Option>() },
                };
                objScheduledJobs.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, pageSize, this.httpContextAccessor, 0, this.configKeys, format);
            }

            return objScheduledJobs;
        }

        /// <summary>
        /// Formats the running jobs response.
        /// </summary>
        /// <param name="returnValue">returnValue.</param>
        /// <param name="format">format.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="start">start.</param>
        /// <param name="isAllowed">isAllowed.</param>
        /// <returns>object of job.</returns>
        internal Job FormatRunningJobsResponse(string returnValue, string format, int pageSize, bool isHttps, int start, bool isAllowed)
        {
            Jobs objJobs = new Jobs();
            if (!string.IsNullOrEmpty(returnValue))
            {
                objJobs = returnValue.DeserializeXML<Jobs>();
            }

            List<Link> lstLink = default;
            Job objJob = new Job();
            start--;
            List<JobOption> options = objJobs.Document.TaskDocument.TaskInfoList.Option.FindAll(p => p.TaskState.Equals("running", System.StringComparison.InvariantCultureIgnoreCase));
            options.ForEach(x =>
            {
                lstLink = new List<Link>();
                Link link = new Link()
                {
                    Rel = "status",
                    Method = HttpMethod.Get.Method,
                    Href = CommonFunctions.FormatHref(this.url.Link("JobStatusView", new { jobid = x.JobId }), this.configKeys, isHttps),
                    Title = "Jobs Status",
                };
                lstLink.Add(link);
                if (isAllowed)
                {
                    Link abortLink = new Link()
                    {
                        Rel = "abort",
                        Method = HttpMethod.Patch.Method,
                        Href = CommonFunctions.FormatHref(this.url.Link("AbortJob", new { jobid = x.JobId }), this.configKeys, isHttps),
                        Title = "Abort Jobs",
                    };
                    lstLink.Add(abortLink);
                }

                x.Links = lstLink;
            });
            objJob.Embedded = new JobsList() { Jobs = options };
            objJob.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.TaskInfoList.PageSize), this.httpContextAccessor, Conversion.ConvertStrToLong(objJobs.Document.TaskDocument.TaskInfoList.TotalRecords), this.configKeys, format);
            return objJob;
        }

        /// <summary>
        /// Get Cron Description.
        /// </summary>
        /// <param name="cronExpression">the cronExpression.</param>
        /// <returns>string value.</returns>
        internal string GetCronDescription(string cronExpression)
        {
            string cronDescription;
            try
            {
                cronDescription = ExpressionDescriptor.GetDescription(cronExpression);
            }
            catch
            {
                cronDescription = "Invalid Cron Expression.";
            }

            return cronDescription;
        }

        /// <summary>
        /// Get Jobs Link.
        /// </summary>
        /// <param name="links">links.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="url">url.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="isHttps">isHttps.</param>
        internal void GetJobsLink(List<Link> links, string connectionString, IUrlHelper url, IConfiguration configuration, bool isHttps)
        {
            List<string> taskList = new TaskManagerHelper().GetTaskStatusList(connectionString);
            foreach (string taskName in taskList)
            {
                Link link = new Link
                {
                    Method = HttpMethod.Get.Method,
                    Rel = $"Get All {taskName} Jobs",
                    Href = CommonFunctions.FormatHref(url.Link("jobsview", null), configuration, isHttps) + $"?type={taskName.Trim().Replace(" ", string.Empty).ToLower()}",
                    Schema = new { properties = NJsonSchema.JsonSchema.FromType<object>().ActualProperties },
                    Title = $"Get {taskName} Jobs",
                };
                links.Add(link);
            }
        }

        /// <summary>
        /// Create Jobs Link.
        /// </summary>
        /// <param name="links">links.</param>
        /// <param name="url">url.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="isHttps">isHttps.</param>
        internal void CreateJobsLink(List<Link> links, IUrlHelper url, IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, bool isHttps)
        {
            TaskManagerHelper taskManagerHelper = new TaskManagerHelper();
            List<TaskTypeOption> taskList = new TaskManagerImplementation().GetTaskList(userLogin, configuration, connectionStrings);
            foreach (TaskTypeOption taskType in taskList)
            {
                Link link = new Link
                {
                    Method = HttpMethod.Post.Method,
                    Rel = "Create",
                    Href = CommonFunctions.FormatHref(url.Link($"CreateJob{taskType.Label.Replace(" ", string.Empty)}", null), configuration, isHttps),
                    Schema = taskManagerHelper.GetSchema(taskType.Label),
                    Title = $"Create {taskType.Label}",
                };
                links.Add(link);
            }
        }
    }
}
