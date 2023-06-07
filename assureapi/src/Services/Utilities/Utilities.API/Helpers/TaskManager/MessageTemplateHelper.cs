// <copyright file="MessageTemplateHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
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
    using Quartz;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// MessageTemplate Helper Class.
    /// </summary>
    public class MessageTemplateHelper
    {
        private const string RMXTMPWD = "NOPWD4TM";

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
            TaskManagers taskManagers = new TaskManagers();
            if (!string.IsNullOrEmpty(returnValue))
            {
                TaskManagerSettings taskManagerSettings = returnValue.DeserializeXML<TaskManagerSettings>();
                taskManagers.TaskTypeList = taskManagerSettings.Document.Details.TaskType;
                taskManagers.TaskTypeList = taskManagers.TaskTypeList.OrderBy(x => x.Label != "None").ThenBy(x => x.Label).ToList();
                taskManagers.TaskTypeFilteredList = taskManager.GetTaskList(userLogin, configJson, connectionStringKeys, true);
                taskManagers.SendEmailOptionsList = taskManager.GetTMNotificationStatusList(connectionStringKeys, configJson, userLogin);
                taskManagers.DiaryNotificationOptionsList = taskManager.GetTMNotificationStatusList(connectionStringKeys, configJson, userLogin);
                taskManagers.IsMultiCovOn = taskManagerSettings.Document.Details.IsMultiCovOn != "0";
                taskManagers.SystemTimeZone = taskManagerSettings.Document.Details.SystemTimeZone;
                taskManagers.TimeZoneOffset = taskManagerSettings.Document.Details.TimeZoneOffset;
                taskManagers.SendNotificationTo = taskManagerSettings.Document.Details.SendNotificationTo;
                taskManagers.SendEmailNotification = taskManagerSettings.Document.Details.SendEmailNotification.Equals(1);
                taskManagers.SendEmailOptions = taskManagerSettings.Document.Details.SendEmailOptions;
                taskManagers.SendJobFilesInEmail = taskManagerSettings.Document.Details.SendJobFilesInEmail.Equals(1);
                taskManagers.TaskType = -1;
                taskManagers.SubTaskId = 0;
                taskManagers.SubTaskType = string.Empty;
                taskManagers.DiaryNotification = taskManagerSettings.Document.Details.DiaryNotification.Equals(1);
                taskManagers.SendAutoDiary = taskManagerSettings.Document.Details.SendAutoDiary.Equals(1);
                taskManagers.SendAutoDiaryTo = taskManagerSettings.Document.Details.SendDiaryNotificationTo;
                taskManagers.DiaryNotificationOptions = taskManagerSettings.Document.Details.SendAutoDiaryOptions;
                taskManagers.OracleInCase = Conversion.ConvertStrToBool(taskManagerSettings.Document.Details.OracleCaseIn);
                if (taskManagers.OracleInCase)
                {
                    List<TaskTypeOption> taskTypeList1 = new List<TaskTypeOption>();
                    List<TaskTypeOption> taskTypeList2 = new List<TaskTypeOption>
                    {
                        taskManagers.TaskTypeList[0],
                    };
                    for (int i = 1; i < taskManagers.TaskTypeList.Count; i++)
                    {
                        bool lower = char.IsLower(taskManagers.TaskTypeList[i].Label, 0);
                        if (lower)
                        {
                            TaskTypeOption taskTypeOption = new TaskTypeOption()
                            {
                                Label = taskManagers.TaskTypeList[i].Label,
                                Value = taskManagers.TaskTypeList[i].Value,
                                SystemModuleName = taskManagers.TaskTypeList[i].SystemModuleName,
                            };
                            taskTypeList1.Add(taskTypeOption);
                        }
                        else
                        {
                            TaskTypeOption taskTypeOption = new TaskTypeOption()
                            {
                                Label = taskManagers.TaskTypeList[i].Label,
                                Value = taskManagers.TaskTypeList[i].Value,
                                SystemModuleName = taskManagers.TaskTypeList[i].SystemModuleName,
                            };
                            taskTypeList2.Add(taskTypeOption);
                        }
                    }

                    taskManagers.TaskTypeList = taskTypeList2.Concat(taskTypeList1).ToList();
                }
            }

            return taskManagers;
        }

        /// <summary>
        /// Gets the message template.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="userLogin">The userLogin.</param>
        /// <param name="pageParm">The paging options.</param>
        /// <param name="lookupSearchFilter">the lookupsearch filter.</param>
        /// <param name="sortExpression">the sort expression.</param>
        /// <param name="authenticationToken">the authentication Token.</param>
        /// <param name="jobStateId">Job State Id.</param>
        /// <returns>object of XElement.</returns>
        internal XElement GetMessageTemplate(long jobId, UserLogin userLogin, Dictionary<string, int> pageParm = null, string lookupSearchFilter = "", string sortExpression = "", string authenticationToken = "", string jobStateId = "")
        {
            int pageNumber = 1;
            int pageSize = 50;
            if (pageParm != null)
            {
                pageNumber = pageParm["start"];
                pageSize = pageParm["pageSize"];
            }

            StringBuilder sXml = new StringBuilder("<Message><Authorization></Authorization><Call><Function></Function></Call><Document><Status><SelectedRow>");
            sXml = sXml.Append(jobId);
            sXml = sXml.Append("</SelectedRow><LangCodeID>");
            sXml = sXml.Append(userLogin.objUser.NlsCode);
            sXml = sXml.Append("</LangCodeID><AuthenticationToken>");
            sXml = sXml.Append(authenticationToken);
            sXml = sXml.Append("</AuthenticationToken><PageNumber>");
            sXml = sXml.Append(pageNumber);
            sXml = sXml.Append("</PageNumber><SortExpression>");
            sXml = sXml.Append(sortExpression);
            sXml = sXml.Append("</SortExpression><SearchFilter>");
            sXml = sXml.Append(lookupSearchFilter);
            sXml = sXml.Append("</SearchFilter><PageSize>");
            sXml = sXml.Append(pageSize);
            sXml = sXml.Append("</PageSize><JobStateId>");
            sXml = sXml.Append(jobStateId);
            sXml = sXml.Append("</JobStateId></Status></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Gets the message template for setting.
        /// </summary>
        /// <returns>XElement.</returns>
        internal XElement GetMessageTemplateForSetting()
        {
            StringBuilder sXml = new StringBuilder("<Message><Authorization></Authorization><Call><Function></Function></Call><Document><TaskType/><TaskTypeText /><SubTaskType/><SubTaskTypeText/><ScheduleType /><ScheduleTypeText /></Document></Message>");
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
            StringBuilder sXml = new StringBuilder("<Message><Authorization></Authorization><Call><Function></Function></Call><Document><Status><JobId>");
            sXml = sXml.Append(jobId);
            sXml = sXml.Append("</JobId><StatusDetails/></Status></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Messages template for task.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <param name="jobDetails">The job details.</param>
        /// <param name="userlogin">The userlogin.</param>
        /// <returns>XElement.</returns>
        internal XElement MessageTemplateByTaskName(string taskName, dynamic jobDetails, UserLogin userlogin)
        {
            StringBuilder sXml = new StringBuilder("<Message><Authorization>27551b50-b2f4-4381-a669-d514e21ce3cf</Authorization><Call><Function ></Function></Call><Document><Details><ScheduleTypeId></ScheduleTypeId><ScheduleTypeText></ScheduleTypeText><LangCode>");
            sXml = sXml.Append(userlogin.objUser.NlsCode);
            sXml = sXml.Append("</LangCode><CronExpression>");
            sXml = sXml.Append(jobDetails.TaskManager.CronExpression);
            sXml = sXml.Append("</CronExpression><CronType>");
            sXml = sXml.Append(jobDetails.TaskManager.CronType);
            sXml = sXml.Append("</CronType><TaskTypeText>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskName);
            sXml = sXml.Append("</TaskTypeText><TaskNameLabel>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskLabel);
            sXml = sXml.Append("</TaskNameLabel><SubTaskNameLabel>");
            sXml = sXml.Append(jobDetails.TaskManager.SubTaskLabel);
            sXml = sXml.Append("</SubTaskNameLabel><ScheduleId>");
            sXml = sXml.Append(jobDetails.TaskManager.ScheduleId);
            sXml = sXml.Append("</ScheduleId><chkAdd_EmailNotification>");
            sXml = sXml.Append(jobDetails.TaskManager.SendEmailNotification);
            sXml = sXml.Append("</chkAdd_EmailNotification><rbStatus_TMEmailNotification>");
            sXml = sXml.Append(jobDetails.TaskManager.SendEmailOptions);
            sXml = sXml.Append("</rbStatus_TMEmailNotification><LoginUserNameToEmail>");
            sXml = sXml.Append(jobDetails.TaskManager.SendNotificationTo);
            sXml = sXml.Append("</LoginUserNameToEmail><chkRemove_JobFiles>");
            sXml = sXml.Append(jobDetails.TaskManager.SendJobFilesInEmail);
            sXml = sXml.Append("</chkRemove_JobFiles><TaskType>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskType);
            sXml = sXml.Append("</TaskType><TaskName>");
            sXml = sXml.Append(jobDetails.TaskManager.TaskName);
            sXml = sXml.Append("</TaskName><SubTaskValue>");
            sXml = sXml.Append(jobDetails.TaskManager.SubTaskType);
            sXml = sXml.Append("</SubTaskValue>");
            sXml = sXml.Append("<SubTaskId>");
            sXml = sXml.Append(jobDetails.TaskManager.SubTaskId);
            sXml = sXml.Append("</SubTaskId><OptionsetId>");
            sXml = sXml.Append(jobDetails.TaskManager.OptionSetId);
            sXml = sXml.Append("</OptionsetId><SystemModuleName>");
            sXml = sXml.Append(jobDetails.TaskManager.SystemModuleName);
            sXml = sXml.Append("</SystemModuleName><IsDataIntegratorTask>");
            sXml = sXml.Append(jobDetails.TaskManager.IsDataIntegratorTask ? "-1" : "0");
            sXml = sXml.Append("</IsDataIntegratorTask><StartDate>");
            sXml = sXml.Append(string.IsNullOrEmpty(jobDetails.TaskManager.StartDate) ? string.Empty : jobDetails.TaskManager.StartDate);
            sXml = sXml.Append("</StartDate><EndDate>");
            sXml = sXml.Append(string.IsNullOrEmpty(jobDetails.TaskManager.EndDate) ? string.Empty : jobDetails.TaskManager.EndDate);
            sXml.Append("</EndDate><chkAdd_DiaryNotification>");
            sXml.Append(jobDetails.TaskManager.DiaryNotification);
            sXml.Append("</chkAdd_DiaryNotification><chkAdd_SendDiaryNotification>");
            sXml.Append(jobDetails.TaskManager.SendAutoDiary);
            sXml.Append("</chkAdd_SendDiaryNotification><txtDiaryEmailToAddr>");
            sXml.Append(string.IsNullOrEmpty(jobDetails.TaskManager.SendAutoDiaryTo) ? string.Empty : jobDetails.TaskManager.SendAutoDiaryTo);
            sXml.Append("</txtDiaryEmailToAddr><rbStatus_TMDiaryNotification>");
            sXml.Append(jobDetails.TaskManager.DiaryNotificationOptions);
            sXml.Append("</rbStatus_TMDiaryNotification>");
            sXml = this.UpdateXmlByTaskName(taskName, jobDetails, userlogin, sXml);
            sXml = sXml.Append("<saved></saved></Details></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            return oTemplate;
        }

        /// <summary>
        /// Message Template For Task manager.
        /// </summary>
        /// <param name="jobDetails">jobDetails.</param>
        /// <param name="userlogin">userlogin.</param>
        /// <returns>string value.</returns>
        internal string MessageTemplateForTaskManager(TaskManagers jobDetails, UserLogin userlogin)
        {
            StringBuilder sXml = new StringBuilder("<Details><ScheduleTypeId></ScheduleTypeId><ScheduleTypeText></ScheduleTypeText>");
            sXml.Append("<LangCode>");
            sXml.Append(userlogin.objUser.NlsCode);
            sXml.Append("</LangCode><LoginUserNameToEmail>");
            sXml.Append(userlogin.objUser.Email);
            sXml.Append("</LoginUserNameToEmail><CronExpression>");
            sXml.Append(jobDetails.CronExpression);
            sXml.Append("</CronExpression><CronType>");
            sXml.Append(jobDetails.CronType);
            sXml.Append("</CronType><TaskTypeText>");
            sXml.Append(jobDetails.TaskName);
            sXml.Append("</TaskTypeText><TaskNameLabel>");
            sXml.Append(jobDetails.TaskLabel);
            sXml.Append("</TaskNameLabel><SubTaskNameLabel>");
            sXml.Append(jobDetails.SubTaskLabel);
            sXml.Append("</SubTaskNameLabel><ScheduleId>");
            sXml.Append(jobDetails.ScheduleId);
            sXml.Append("</ScheduleId><chkAdd_EmailNotification>");
            sXml.Append(jobDetails.SendEmailNotification);
            sXml.Append("</chkAdd_EmailNotification><rbStatus_TMEmailNotification>");
            sXml.Append(jobDetails.SendEmailOptions);
            sXml.Append("</rbStatus_TMEmailNotification><LoginUserNameToEmail>");
            sXml.Append(jobDetails.SendNotificationTo);
            sXml.Append("</LoginUserNameToEmail><chkRemove_JobFiles>");
            sXml.Append(jobDetails.SendJobFilesInEmail);
            sXml.Append("</chkRemove_JobFiles><TaskType>");
            sXml.Append(jobDetails.TaskType);
            sXml.Append("</TaskType><TaskName>");
            sXml.Append(jobDetails.TaskName);
            sXml.Append("</TaskName><SubTaskValue>");
            sXml.Append(jobDetails.SubTaskType);
            sXml.Append("</SubTaskValue>");
            sXml.Append("<SubTaskId>");
            sXml.Append(jobDetails.SubTaskId);
            sXml.Append("</SubTaskId><OptionsetId>");
            sXml.Append(jobDetails.OptionSetId);
            sXml.Append("</OptionsetId><SystemModuleName>");
            sXml.Append(jobDetails.SystemModuleName);
            sXml.Append("</SystemModuleName><StartDate>");
            sXml.Append(string.IsNullOrEmpty(jobDetails.StartDate) ? string.Empty : jobDetails.StartDate);
            sXml.Append("</StartDate><EndDate>");
            sXml.Append(string.IsNullOrEmpty(jobDetails.EndDate) ? string.Empty : jobDetails.EndDate);
            sXml.Append("</EndDate><IsDataIntegratorTask>");
            sXml.Append(-1);
            sXml.Append("</IsDataIntegratorTask><chkAdd_DiaryNotification>");
            sXml.Append(jobDetails.DiaryNotification);
            sXml.Append("</chkAdd_DiaryNotification><chkAdd_SendDiaryNotification>");
            sXml.Append(jobDetails.SendAutoDiary);
            sXml.Append("</chkAdd_SendDiaryNotification><txtDiaryEmailToAddr>");
            sXml.Append(jobDetails.SendAutoDiaryTo);
            sXml.Append("</txtDiaryEmailToAddr><rbStatus_TMDiaryNotification>");
            sXml.Append(jobDetails.DiaryNotificationOptions);
            sXml.Append("</rbStatus_TMDiaryNotification><saved></saved></Details>");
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
            int recordsPerPage = Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.ArchivedTaskInfoList.PageSize).Equals(default) ? pageSize : Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.ArchivedTaskInfoList.PageSize);
            objJob.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, recordsPerPage, this.httpContextAccessor, Conversion.ConvertStrToLong(objJobs.Document.TaskDocument.ArchivedTaskInfoList.TotalRecords), this.configKeys, format);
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
                objScheduledJobs.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, objScheduledJob.Document.TaskInfoList.PageSize, this.httpContextAccessor, objScheduledJob.Document.TaskInfoList.TotalRecords, this.configKeys, format);
                objScheduledJobs.Links.Item = itmHref;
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
            int recordsPerPage = Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.ArchivedTaskInfoList.PageSize).Equals(default) ? pageSize : Conversion.ConvertStrToInteger(objJobs.Document.TaskDocument.ArchivedTaskInfoList.PageSize);
            objJob.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.request), start, recordsPerPage, this.httpContextAccessor, Conversion.ConvertStrToLong(objJobs.Document.TaskDocument.ArchivedTaskInfoList.TotalRecords), this.configKeys, format);
            return objJob;
        }

        /// <summary>
        /// Get Cron Description.
        /// </summary>
        /// <param name="cronExpression">the cronExpression.</param>
        /// <param name="startDate">the start Date.</param>
        /// <param name="endDate">the end Date.</param>
        /// <param name="userLogin">the user login.</param>
        /// <returns>string value.</returns>
        internal TaskOccurrence GetCronDescription(string cronExpression, string startDate, string endDate, UserLogin userLogin)
        {
            DateTime currentDateTime = Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            DateTime dateTime = DateTime.MinValue;
            if (!string.IsNullOrEmpty(startDate))
            {
                dateTime = Conversion.ToDate(startDate).AddSeconds(-1);
            }

            DateTime effectiveStartDateTime = currentDateTime > dateTime ? currentDateTime : dateTime;
            DateTime effectiveEndDate = !string.IsNullOrEmpty(endDate) ? Conversion.ToDate(endDate).AddDays(1).AddSeconds(-1) : DateTime.MaxValue;
            TaskOccurrence occrList = new TaskOccurrence();

            try
            {
                _ = new CronExpression(cronExpression).GetNextValidTimeAfter(effectiveStartDateTime).Value.LocalDateTime;
                occrList = this.GetNextOccurrence(effectiveStartDateTime, cronExpression, effectiveEndDate, userLogin, 0, occrList);
                occrList.CronDescription = this.FormatCronDescription(cronExpression, effectiveStartDateTime.AddSeconds(1), effectiveEndDate, userLogin);
            }
            catch
            {
                occrList.CronDescription = Globalization.GetString("invalidCronExpression", userLogin.ClientId);
            }

            return occrList;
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
            taskList.ForEach(taskType =>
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
            });
        }

        private string FormatCronDescription(string cronExpression, DateTime startDate, DateTime endDate, UserLogin userLogin)
        {
            string formatedCronDescription = ExpressionDescriptor.GetDescription(cronExpression);
            if (startDate != DateTime.MinValue)
            {
                formatedCronDescription += $" {CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblStarting", 0, "650", userLogin.ClientId), userLogin.Configuration)} {Conversion.GetUIDate(startDate.ToShortDateString(), userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings)}";
            }

            if (endDate != DateTime.MaxValue)
            {
                formatedCronDescription += $" {CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("lblEnding", 0, "650", userLogin.ClientId), userLogin.Configuration)} {Conversion.GetUIDate(endDate.ToShortDateString(), userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings)}";
            }

            return formatedCronDescription;
        }

        /// <summary>
        /// return the next occurance.
        /// </summary>
        /// <param name="dateTime">current time.</param>
        /// <param name="cronExpression">Cron expression.</param>
        /// <param name="enddateTime">end Date Time.</param>
        /// <param name="occrcount">Occurance count.</param>
        /// <param name="taskOccurrence">Occurance.</param>
        /// <returns>list of occurances.</returns>
        private TaskOccurrence GetNextOccurrence(DateTime dateTime, string cronExpression, DateTime enddateTime, UserLogin userLogin, int occrcount = 0, TaskOccurrence taskOccurrence = null)
        {
            int count = occrcount;
            TaskType occurrence = new TaskType();
            try
            {
                DateTime nextUtc1 = new CronExpression(cronExpression).GetNextValidTimeAfter(Convert.ToDateTime(dateTime)).Value.LocalDateTime;
                if (nextUtc1.Date <= enddateTime.Date && count < 10)
                {
                    occurrence.Value = count + 1;
                    occurrence.Label = Conversion.GetUIDateWithTime(nextUtc1, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, this.configKeys, userLogin.ConnectionStrings);
                    taskOccurrence.OccurrenceList.Add(occurrence);
                    this.GetNextOccurrence(nextUtc1, cronExpression, enddateTime, userLogin, count + 1, taskOccurrence);
                }
            }
            catch
            {
                taskOccurrence.OccurrenceList = null;
            }

            return taskOccurrence;
        }

        private StringBuilder UpdateXmlByTaskName(string taskName, dynamic jobDetails, UserLogin userlogin, StringBuilder sXml)
        {
            switch (taskName.ToLower())
            {
                case "bes scheduler":
                    {
                        sXml.Append("<AdminLogin>");
                        string adminLogin = !string.IsNullOrEmpty(jobDetails.AdminLogin) ? jobDetails.AdminLogin : string.Empty;
                        sXml.Append(adminLogin);
                        sXml.Append("</AdminLogin><AdminPassword>");
                        string adminPassword = !string.IsNullOrEmpty(jobDetails.AdminPassword) ? jobDetails.AdminPassword : string.Empty;
                        sXml.Append(adminPassword);
                        sXml.Append("</AdminPassword><chkFirstTimeExecuteAfterUpgrade>");
                        sXml.Append(jobDetails.FirstTimeExecuteAfterUpgrade);
                        sXml.Append("</chkFirstTimeExecuteAfterUpgrade>");
                    }

                    break;
                case "financial history processing":
                    {
                        sXml = this.SetFinancialHistoryParameter(jobDetails, sXml);
                    }

                    break;
                case "custom":
                    {
                        sXml = this.CustomUpdateMessageTemplate(jobDetails, userlogin, sXml);
                    }

                    break;
                case "reserve balance":
                    {
                        sXml = this.ReserveBalanceUpdateMessageTemplate(jobDetails, sXml);
                    }

                    break;

                case "claim balancing":
                    {
                        sXml = this.GetClaimBalaningXml(sXml, jobDetails);
                    }

                    break;
                case "history tracking":
                    {
                        sXml = this.HistoryTrackingUpdateMessageTemplate(jobDetails, sXml);
                    }

                    break;
            }

            return sXml;
        }

        private StringBuilder CustomUpdateMessageTemplate(dynamic jobDetails, UserLogin userlogin, StringBuilder sXml)
        {
            Dictionary<string, string> inputDict = jobDetails.CustomParameter;
            Dictionary<string, string>.KeyCollection keys = inputDict.Keys;
            sXml = sXml.Append("<customparameter><Args>");
            foreach (string key in keys)
            {
                sXml = sXml.Append(string.Format($"<arg key=\"{key}\" value=\"{inputDict[key]}\" ></arg>"));
            }

            sXml = sXml.Append($"<arg key=\"datasource\" value=\"{userlogin.objRiskmasterDatabase.DataSourceName}\"></arg><arg key=\"loginname\" value=\"{userlogin.LoginName}\"></arg><arg key=\"password\" value=\"{Claims.Security.Encryption.RMCryptography.EncryptString(RMXTMPWD)}\"></arg><arg key=\"clientid\" value=\"{userlogin.ClientId}\"></arg></Args></customparameter>");
            return sXml;
        }

        private StringBuilder ReserveBalanceUpdateMessageTemplate(dynamic jobDetails, StringBuilder sXml)
        {
            sXml.Append("<ResbalOption>");
            string resbalOption = !string.IsNullOrEmpty(jobDetails.ResbalOption) ? jobDetails.ResbalOption : string.Empty;
            sXml.Append(resbalOption);
            sXml.Append("</ResbalOption><ResbalClaimNumber>");
            string resbalClaimNumber = !string.IsNullOrEmpty(jobDetails.ResbalClaimNumber) ? jobDetails.ResbalClaimNumber : string.Empty;
            sXml.Append(resbalClaimNumber);
            sXml.Append("</ResbalClaimNumber><CorrectReserveHistory>");
            sXml.Append(jobDetails.CorrectReserveHistory);
            sXml.Append("</CorrectReserveHistory><FromDate>");
            string fromDate = !string.IsNullOrEmpty(jobDetails.FromDate) ? jobDetails.FromDate : string.Empty;
            sXml.Append(fromDate);
            sXml.Append("</FromDate><ToDate>");
            string toDate = !string.IsNullOrEmpty(jobDetails.ToDate) ? jobDetails.ToDate : string.Empty;
            sXml.Append(toDate);
            sXml.Append("</ToDate>");
            return sXml;
        }

        private StringBuilder HistoryTrackingUpdateMessageTemplate(dynamic jobDetails, StringBuilder sXml)
        {
            sXml.Append("<AdminLogin>");
            string adminLogin = !string.IsNullOrEmpty(jobDetails.AdminLogin) ? jobDetails.AdminLogin : string.Empty;
            sXml.Append(adminLogin);
            sXml.Append("</AdminLogin><AdminPassword>");
            string adminPassword = !string.IsNullOrEmpty(jobDetails.AdminPassword) ? jobDetails.AdminPassword : string.Empty;
            sXml.Append(adminPassword);
            sXml.Append("</AdminPassword>");
            return sXml;
        }

        private StringBuilder GetClaimBalaningXml(StringBuilder sXml, dynamic jobDetails)
        {
            sXml.Append("<AdminLogin>");
            string adminLogin = !string.IsNullOrEmpty(jobDetails.AdminLogin) ? jobDetails.AdminLogin : string.Empty;
            sXml.Append(adminLogin);
            sXml.Append("</AdminLogin><AdminPassword>");
            string adminPassword = !string.IsNullOrEmpty(jobDetails.AdminPassword) ? jobDetails.AdminPassword : string.Empty;
            sXml.Append(adminPassword);
            sXml.Append("</AdminPassword><PolicySystemsClaimsBalancing>");
            string policySystemsClaimsBalancing = !string.IsNullOrEmpty(jobDetails.PolicySystemsClaimsBalancing) ? jobDetails.PolicySystemsClaimsBalancing : string.Empty;
            sXml.Append(policySystemsClaimsBalancing);
            sXml.Append("</PolicySystemsClaimsBalancing><ClaimBalancingClaimType>");
            sXml.Append(jobDetails.ClaimBalancingClaimType.Id);
            sXml.Append("</ClaimBalancingClaimType><ClmBalanceDate>");
            string clmBalanceDate = !string.IsNullOrEmpty(jobDetails.ClmBalanceDate) ? jobDetails.ClmBalanceDate : string.Empty;
            sXml.Append(clmBalanceDate);
            sXml.Append("</ClmBalanceDate><RowsPerSheet>");
            int rowsPerSheet = (jobDetails.RowsPerSheet > 0) ? jobDetails.RowsPerSheet : 0;
            sXml.Append(rowsPerSheet);
            sXml.Append("</RowsPerSheet><ShowClosedClaimsInGrey>");
            sXml.Append(jobDetails.ShowClosedClaimsInGrey);
            sXml.Append("</ShowClosedClaimsInGrey><OnlyOOBSheetNoPull>");
            sXml.Append(jobDetails.OnlyOOBSheetNoPull);
            sXml.Append("</OnlyOOBSheetNoPull><ExcludeMasterCo>");
            sXml.Append(jobDetails.ExcludeMasterCo);
            sXml.Append("</ExcludeMasterCo><AdditionalEmailId>");
            string additionalEmailId = !string.IsNullOrEmpty(jobDetails.AdditionalEmailId) ? jobDetails.AdditionalEmailId : string.Empty;
            sXml.Append(additionalEmailId);
            sXml.Append("</AdditionalEmailId><BatchSize>");
            int batchSize = (jobDetails.BatchSize > 0) ? jobDetails.BatchSize : 0;
            sXml.Append(batchSize);
            sXml.Append("</BatchSize>");
            return sXml;
        }

        private StringBuilder SetFinancialHistoryParameter(dynamic jobDetails, StringBuilder sXml)
        {
            string userArguments = string.Empty;
            if (jobDetails.ZeroBasedFinHist)
            {
                if (jobDetails.ZeroBasedFinHistOptionValue == "1")
                {
                    userArguments = "-zerobasedfinhist zerobasedcrit=claim";
                }
                else if (jobDetails.ZeroBasedFinHistOptionValue == "2")
                {
                    userArguments = "-zerobasedfinhist zerobasedcrit=event";
                }
            }

            if (jobDetails.ReCreateFinHist)
            {
                userArguments = !string.IsNullOrEmpty(userArguments) ? $"{userArguments} -full" : "-full";
            }

            sXml = sXml.Append("<ZeroBasedFinHistOptionValue>");
            string zeroBasedFinHistOptionValue = !string.IsNullOrEmpty(jobDetails.ZeroBasedFinHistOptionValue) ? jobDetails.ZeroBasedFinHistOptionValue : string.Empty;
            sXml = sXml.Append(zeroBasedFinHistOptionValue);
            sXml = sXml.Append("</ZeroBasedFinHistOptionValue><UserArguments>");
            sXml = sXml.Append(userArguments);
            sXml = sXml.Append("</UserArguments>");
            return sXml;
        }
    }
}
