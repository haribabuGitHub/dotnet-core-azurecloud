// <copyright file="TaskManagerHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Xsl;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using NJsonSchema;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// TaskManager Helper Class.
    /// </summary>
    public partial class TaskManagerHelper
    {
        /// <summary>
        /// page Identifier.
        /// </summary>
        private const int PageIdentifier = 650;

        private readonly Dictionary<string, string> dashboardColor = new Dictionary<string, string>()
        {
            { "completed", "#198722" },
            { "completedwitherror", "#DC3506" },
            { "aborted", "#6C757D" },
            { "archivejobs", "#0DCAF0" },
            { "completedwithvalidationerrors", "#8DDB9F" },
        };

        /// <summary>
        /// JobDashboardColor.
        /// </summary>
        private readonly Dictionary<string, string> jobDashboardColor = new Dictionary<string, string>()
        {
            { "scheduledtorun", "primary" },
            { "running", "warning" },
            { "completed", "success" },
            { "completedwitherror", "danger" },
            { "completedwithvalidationerrors", "validation" },
            { "aborted", "secondary" },
            { "archivejobs", "info" },
        };

        private bool? showNonMigratedTMJobs;

        /// <summary>
        /// BindSubTaskListData.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="taskTypeID">TaskTypeID.</param>
        /// <returns>lstBindList.</returns>
        public List<SubTaskType> BindSubTaskListData(UserLogin userLogin, int taskTypeID)
        {
            List<SubTaskType> lstBindList = new List<SubTaskType>();
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "taskTypeID", taskTypeID },
            };
            SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);

            StringBuilder sql = new StringBuilder();
            sql.Append(@"SELECT TM_SUB_TASK_TYPE.SUB_TASK_NAME , TM_SUB_TASK_TYPE.SUB_TASK_NAME_ID,TM_TASK_TYPE.NAME  from TM_SUB_TASK_TYPE ");
            sql.Append(@"INNER JOIN  TM_TASK_TYPE on TM_SUB_TASK_TYPE.TASK_TYPE_ID =TM_TASK_TYPE.TASK_TYPE_ID ");
            sql.Append("WHERE TM_SUB_TASK_TYPE.TASK_TYPE_ID = ~taskTypeID~");

            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sql.ToString(), dictParams))
            {
                while (reader.Read())
                {
                    SubTaskType objBindList = new SubTaskType();
                    objBindList = this.BindSubTask(reader, objBindList, objSettings);
                    if (objBindList.Value != null && objBindList.Label != null)
                    {
                        lstBindList.Add(objBindList);
                    }
                }
            }

            return lstBindList;
        }

        /// <summary>
        /// Gets the system modulename.
        /// </summary>
        /// <param name="jobId">The job identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <param name="columnName">columnName.</param>
        /// <returns>system module name.</returns>
        public string GetTaskTypeDetailsByColumnName(long jobId, string taskmanagerConnectionString, string columnName)
        {
            string systemModuleName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "jobId", jobId },
            };
            string sql = $"SELECT {columnName} FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = (SELECT TASK_TYPE_ID FROM TM_SCHEDULE where SCHEDULE_ID = ~jobId~)";

            using (DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams))
            {
                if (reader.Read())
                {
                    systemModuleName = reader.GetString(columnName);
                }
            }

            return systemModuleName;
        }

        /// <summary>
        /// Get All Jobs Dashboard Data.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>JobState list.</returns>
        public List<JobState> GetAllJobsDashboardData(UserLogin userLogin)
        {
            List<JobState> lstBindList = new List<JobState>();
            string[] graphLabel = this.GetDates();
            using LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            string[] graphDescription =
            {
                this.GetMLText("lblScheduledJobInfo", PageIdentifier, userLogin, localCache),
                this.GetMLText("lblCompletedJobInfo", PageIdentifier,  userLogin, localCache),
                this.GetMLText("lblErrorJobInfo", PageIdentifier,  userLogin, localCache),
                this.GetMLText("lblAbortedJobInfo", PageIdentifier,  userLogin, localCache),
                this.GetMLText("lblValidationErrorJobInfo", PageIdentifier,  userLogin, localCache),
                this.GetMLText("lblArchivedJobInfo", PageIdentifier,  userLogin, localCache),
            };

            DateTime startDateTime = DateTime.Today;
            DateTime endDateTime = DateTime.Today.AddDays(1).AddTicks(-1);
            List<DateTime> dateTimes = this.GetAllScheduledJobs(userLogin);
            lstBindList.Add(new JobState()
            {
                IsVisibleInDashboard = true,
                Name = "scheduledtorun",
                DashboardTitle = this.GetMLText("lblScheduledTaskToday", PageIdentifier, userLogin, localCache),
                Title = this.GetMLText("lblScheduledTask", PageIdentifier, userLogin, localCache),
                TodayJobCount = dateTimes.Where(x => x.Date >= startDateTime && x.Date <= endDateTime).Select(y => y.Date).ToList().Count,
                Count = dateTimes.Count,
            });

            string sSQL = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (2,3,4,6,8)";
            var jobStates = new List<(int jobStateId, string state)>();
            using (DbReader reader = DbFactory.GetDbReader(userLogin.ConnectionStrings.TaskManagerDataSource, sSQL))
            {
                while (reader.Read())
                {
                    jobStates.Add((reader.GetInt("JOB_STATE_ID"), reader.GetString("JOB_STATE")));
                }
            }

            List<(int jobStatus, int jobCount)> jobCountByStatus = this.GetJobsCount(userLogin);

            int count = 0;
            jobStates.ForEach(jobState =>
            {
                string state = this.GetMLText($"tm_{jobState.state.Replace(" ", "-")}", PageIdentifier, userLogin, localCache);
                var backColor = this.dashboardColor.Where(e => e.Key == state.Trim().Replace(" ", string.Empty).ToLower()).ToDictionary(item => item.Key, item => item.Value).FirstOrDefault();
                JobState objBindList = new JobState()
                {
                    IsVisibleInDashboard = !state.Equals("running", StringComparison.InvariantCultureIgnoreCase),
                    Name = state.Trim().Replace(" ", string.Empty).ToLower(),
                    Title = state,
                    Count = jobCountByStatus.FirstOrDefault(x => x.jobStatus == jobState.jobStateId).jobCount,
                    GraphData = new DashboardJobDatasets
                    {
                        Datasets = new List<DashboardJobData>
                        {
                            new DashboardJobData
                            {
                                Data = this.GetWeekJobsCountByJobStatus(jobState.jobStateId, userLogin),
                                Label = "archivejobs",
                                BackgroundColor = new List<string> { backColor.Value },
                            },
                        },
                        Labels = graphLabel,
                    },
                    Description = graphDescription[count],
                    Id = jobState.jobStateId,
                };
                lstBindList.Add(objBindList);
                count++;
            });

            lstBindList.Add(new JobState()
            {
                IsVisibleInDashboard = true,
                Name = "archivejobs",
                Title = this.GetMLText("lblTotalJobsExecuted", PageIdentifier, userLogin, localCache),
                Count = jobCountByStatus.FirstOrDefault(x => x.jobStatus == 0).jobCount,
                GraphData = new DashboardJobDatasets
                {
                    Datasets = new List<DashboardJobData>
                        {
                            new DashboardJobData
                            {
                                Data = this.GetWeekJobsCountByJobStatus(0, userLogin),
                                Label = "archivejobs",
                                BackgroundColor = new List<string> { "#0DCAF0" },
                            },
                        },
                    Labels = graphLabel,
                },
                Description = graphDescription[5],
            });

            lstBindList.ForEach(x => x.Color = this.jobDashboardColor[x.Name]);

            return lstBindList;
        }

        /// <summary>
        /// Get DashboardData By TaskType.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="taskTypeId">taskTypeId.</param>
        /// <param name="jobsIntervalType">jobsIntervalType.</param>
        /// <param name="token">token.</param>
        /// <returns>object of DashBoardJobData.</returns>
        public DashBoardJobData GetDashboardDataByTaskType(UserLogin userLogin, long taskTypeId, string jobsIntervalType, string token)
        {
            DashBoardJobData objDashBoardJobData = new DashBoardJobData();
            int jobsInterval = this.GetInterval(jobsIntervalType);
            string sSQL = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (3,4,6,8)";
            using LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            using (DbReader objDbReader = DbFactory.GetDbReader(userLogin.ConnectionStrings.TaskManagerDataSource, sSQL))
            {
                List<int> lstStringData = new List<int>();
                List<DashboardJobData> lstJobData = new List<DashboardJobData>();
                List<string> jobLabels = new List<string>();
                List<string> lstBackColor = new List<string>();
                while (objDbReader.Read())
                {
                    lstStringData.Add(this.GetJobsCountByTaskAndInterval(objDbReader.GetInt32("JOB_STATE_ID"), jobsInterval, userLogin, taskTypeId));
                    jobLabels.Add(this.GetMLText($"tm_{objDbReader.GetString("JOB_STATE").Replace(" ", "-")}", PageIdentifier, userLogin, localCache));
                    objDashBoardJobData.FilteredJobsName.Add(objDbReader.GetString("JOB_STATE").Replace(" ", string.Empty).Trim().ToLower());
                }

                lstJobData.Add(new DashboardJobData { Data = lstStringData, Label = this.GetTaskName(taskTypeId, userLogin.ConnectionStrings.TaskManagerDataSource), BackgroundColor = new List<string> { "#198722", "#DC3506", "#6C757D", "#8DDB9F" } });
                objDashBoardJobData.FilteredJobsData = new DashboardJobDatasets
                {
                    Datasets = lstJobData,
                    Labels = jobLabels.ToArray(),
                };
            }

            return objDashBoardJobData;
        }

        /// <summary>
        /// Gets the previously saved settings SQL.
        /// </summary>
        /// <param name="optionsetId">Option Set Identifier.</param>
        /// <param name="strParmName">Settings Identifier.</param>
        /// <returns>
        /// Generated SQL to get the saved Settings.
        /// </returns>
        public string GetSQLforSavedXML(int optionsetId = 0, string strParmName = "")
        {
            StringBuilder sql = new StringBuilder();

            if (optionsetId > 0)
            {
                sql.Append(@"SELECT OPTIONSET_NAME, XML_STRING AS SETTINGS_XML, 'edit' FROM DATA_INTEGRATOR ");
                sql.AppendFormat("WHERE OPTIONSET_ID = {0} AND IS_UX_JOB =1", optionsetId);
            }
            else
            {
                sql.AppendFormat(@"SELECT NULL, STR_PARM_VALUE_LARGE_TEXT AS SETTINGS_XML, PARM_NAME FROM PARMS_NAME_VALUE WHERE UPPER(PARM_NAME) IN ('{0}')", strParmName.ToUpper());
            }

            return sql.ToString();
        }

        /// <summary>
        /// Gets the name of the task.
        /// </summary>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <returns>string value.</returns>
        public string GetTaskName(long taskTypeId, string taskmanagerConnectionString)
        {
            string taskName = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "taskTypeId", taskTypeId },
            };
            string sql = "SELECT NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = ~taskTypeId~";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams);
            if (reader.Read())
            {
                taskName = reader.GetString("NAME");
            }

            return taskName;
        }

        /// <summary>
        /// Get TaskId By TaskName.
        /// </summary>
        /// <param name="taskType">taskType.</param>
        /// <param name="taskmanagerConnectionString">taskmanagerConnectionString.</param>
        /// <returns>long value.</returns>
        public long GetTaskIdByTaskName(string taskType, string taskmanagerConnectionString)
        {
            long taskId = default;
            Dictionary<string, object> dictParams = new Dictionary<string, object>
            {
                { "name", taskType },
            };
            string sql = "SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME = ~name~";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql, dictParams);
            if (reader.Read())
            {
                taskId = reader.GetInt32("TASK_TYPE_ID");
            }

            return taskId;
        }

        /// <summary>
        /// Gets the name of the task.
        /// </summary>
        /// <param name="taskmanagerConnectionString">The tm connection string.</param>
        /// <returns>string list.</returns>
        public List<string> GetTaskStatusList(string taskmanagerConnectionString)
        {
            List<string> lstString = new List<string>();
            string sql = "SELECT JOB_STATE,JOB_STATE_ID FROM TM_JOB_STATE WHERE JOB_STATE_ID IN (1,2,3,4,6)";

            using DbReader reader = DbFactory.ExecuteReader(taskmanagerConnectionString, sql);
            while (reader.Read())
            {
                lstString.Add(reader.GetString("JOB_STATE"));
            }

            return lstString;
        }

        /// <summary>
        /// GetSchema by name.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <returns>object.</returns>
        public object GetSchema(string taskName)
        {
            JsonSchema schema = taskName.Replace(" ", string.Empty).ToLower() switch
            {
                "besscheduler" => JsonSchema.FromType<BesSchedular>(),
                "1099-miscandnec" => JsonSchema.FromType<RM1099>(),
                _ => JsonSchema.FromType<BesSchedular>(),
            };

            return new { properties = schema.ActualProperties.Where(x => x.Key != "_options" && x.Key != "_links").ToDictionary(x => x.Key, x => x.Value) };
        }

        /// <summary>
        /// Get Scheduled Jobs Links.
        /// </summary>
        /// <param name="taskName">taskName.</param>
        /// <param name="links">links.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="url">url.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <param name="jobid">jobid.</param>
        /// <returns>link list.</returns>
        public List<Link> GetScheduledJobsLinks(string taskName, List<Link> links, IConfiguration configuration, IUrlHelper url, bool isHttps, string connectionString, long jobid = 0)
        {
            if (jobid.Equals(0))
            {
                jobid = this.GetTaskIdByTaskName(taskName, connectionString);
            }

            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "fetch",
                Href = CommonFunctions.FormatHref(url.Link("GetJobDetailsView", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Get Scheduled Jobs",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Put.Method,
                Rel = "Update",
                Href = CommonFunctions.FormatHref(url.Link("UpdateJob", null), configuration, isHttps),
                Schema = this.GetSchema(taskName),
                Title = "Update Scheduled Task",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Delete.Method,
                Rel = "Delete",
                Href = CommonFunctions.FormatHref(url.Link("DeleteJob", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Delete Scheduled Task",
            };
            links.Add(link);

            return links;
        }

        /// <summary>
        /// Get JobsLinks.
        /// </summary>
        /// <param name="jobid">jobid.</param>
        /// <param name="links">links.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="url">url.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="connectionString">connectionString.</param>
        /// <returns>link list.</returns>
        public List<Link> GetJobsLinks(long jobid, List<Link> links, IConfiguration configuration, IUrlHelper url, bool isHttps, string connectionString)
        {
            var defaultSchema = NJsonSchema.JsonSchema.FromType<object>();
            Link link = new Link
            {
                Method = HttpMethod.Get.Method,
                Rel = "self",
                Href = CommonFunctions.FormatHref(url.Link("GetJobDetailsView", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Get Scheduled Jobs",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Put.Method,
                Rel = "Update",
                Href = CommonFunctions.FormatHref(url.Link("UpdateJob", null), configuration, isHttps),
                Schema = new { properties = this.GetSchema(this.GetTaskName(jobid, connectionString)) },
                Title = "Update Scheduled Task",
            };
            links.Add(link);

            link = new Link
            {
                Method = HttpMethod.Delete.Method,
                Rel = "Delete",
                Href = CommonFunctions.FormatHref(url.Link("DeleteJob", new { jobid }), configuration, isHttps),
                Schema = new { properties = defaultSchema.ActualProperties },
                Title = "Delete Scheduled Task",
            };
            links.Add(link);

            return links;
        }

        /// <summary>
        /// Get Jobs Formated Response.
        /// </summary>
        /// <param name="returnValue">returnValue.</param>
        /// <param name="jobid">jobid.</param>
        /// <param name="isHttps">isHttps.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringKeys">connectionStringKeys.</param>
        /// <param name="url">url.</param>
        /// <param name="xslJsonTransform">xslJsonTransform.</param>
        /// <returns>object.</returns>
        public dynamic GetJobsFormatedResponse(string returnValue, long jobid, bool isHttps, IConfiguration configuration, ConnectionStrings connectionStringKeys, IUrlHelper url, XslCompiledTransform xslJsonTransform)
        {
            List<Link> links = new List<Link>();
            string formatedData = string.Empty;
            CommonJobDocumentResultMessage commonJobDocumentResultMessage = returnValue.DeserializeXML<CommonJobDocumentResultMessage>();
            string taskTypeText = !string.IsNullOrEmpty(commonJobDocumentResultMessage.Document.Details.TaskTypeText) ? commonJobDocumentResultMessage.Document.Details.TaskTypeText.Replace(" ", string.Empty) : string.Empty;
            string subTaskType = commonJobDocumentResultMessage.Document.Details.SubTaskType;

            if (!string.IsNullOrEmpty(taskTypeText))
            {
                new TaskManagerHelper().GetJobsLinks(jobid, links, configuration, url, isHttps, connectionStringKeys.TaskManagerDataSource);
                if (this.IsDAJob(taskTypeText))
                {
                    TaskManagerCommonModel taskManagerCommonModel = new TaskManagerCommonModel();
                    this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, taskManagerCommonModel);
                    taskManagerCommonModel.View = this.GetTaskView(taskTypeText, xslJsonTransform, subTaskType);
                    return taskManagerCommonModel;
                }
                else
                {
                    switch (taskTypeText.ToLower())
                    {
                        case "besscheduler":
                            {
                                BesSchedular bESSchedular = new BesSchedular
                                {
                                    AdminPassword = commonJobDocumentResultMessage.Document.Details.AdminPassword,
                                    AdminLogin = commonJobDocumentResultMessage.Document.Details.AdminLogin,
                                    FirstTimeExecuteAfterUpgrade = commonJobDocumentResultMessage.Document.Details.FirstTimeExecuteAfterUpgrade,
                                };
                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, bESSchedular);
                                bESSchedular.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return bESSchedular;
                            }

                        case "reservebalance":
                            {
                                ReserveBalance reserveBalance = new ReserveBalance
                                {
                                    ToDate = commonJobDocumentResultMessage.Document.Details.ToDate,
                                    FromDate = commonJobDocumentResultMessage.Document.Details.FromDate,
                                    CorrectReserveHistory = commonJobDocumentResultMessage.Document.Details.CorrectReserveHistory.Equals("True"),
                                    ResbalClaimNumber = commonJobDocumentResultMessage.Document.Details.ResbalClaimNumber,
                                    ResbalOption = commonJobDocumentResultMessage.Document.Details.ResbalOption,
                                    ReserveBalanceOptionsList = new TaskManagerHelper().GetReserveBalanceOptionList(connectionStringKeys, configuration, this.userLogin),
                                };

                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, reserveBalance);
                                reserveBalance.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return reserveBalance;
                            }

                        case "financialhistoryprocessing":
                            {
                                FinancialHistoryProcessing financialHistoryProcessing = new FinancialHistoryProcessing
                                {
                                    ZeroBasedFinHist = commonJobDocumentResultMessage.Document.Details.ZeroBasedFinHist.Equals("True"),
                                    ZeroBasedFinHistOptionValue = commonJobDocumentResultMessage.Document.Details.ZeroBasedFinHistOptionValue,
                                    ReCreateFinHist = commonJobDocumentResultMessage.Document.Details.ReCreateFinHist.Equals("True"),
                                    ZeroBasedFinHistOptionsList = new TaskManagerHelper().GetFinancialHistoryOptionList(connectionStringKeys, configuration, this.userLogin),
                                };

                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, financialHistoryProcessing);
                                financialHistoryProcessing.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return financialHistoryProcessing;
                            }

                        case "claimbalancing":
                            {
                                ClaimBalancing claimbalancing = new ClaimBalancing
                                {
                                    ClmBalanceDate = commonJobDocumentResultMessage.Document.Details.ClmBalanceDate,
                                    ClaimType = commonJobDocumentResultMessage.Document.Details.ClaimBalancingClaimType,
                                    PolicySystemsClaimsBalancing = commonJobDocumentResultMessage.Document.Details.PolicySystemsClaimsBalancing,
                                    AdminLogin = commonJobDocumentResultMessage.Document.Details.AdminLogin,
                                    AdminPassword = commonJobDocumentResultMessage.Document.Details.AdminPassword,
                                    PolicySystemsClaimsBalancingList = new TaskManagerHelper().GetPolicySystemsForCreate(connectionStringKeys, configuration, this.userLogin),
                                    ClaimBalancingClaimType = new TaskManagerHelper().Getcodes(Conversion.ConvertStrToInteger(commonJobDocumentResultMessage.Document.Details.ClaimBalancingClaimType), this.userLogin),
                                    RowsPerSheet = commonJobDocumentResultMessage.Document.Details.RowsPerSheet,
                                    ShowClosedClaimsInGrey = commonJobDocumentResultMessage.Document.Details.ShowClosedClaimsInGrey.Equals("True"),
                                    OnlyOOBSheetNoPull = commonJobDocumentResultMessage.Document.Details.OnlyOOBSheetNoPull.Equals("True"),
                                    ExcludeMasterCo = commonJobDocumentResultMessage.Document.Details.ExcludeMasterCo.Equals("True"),
                                    AdditionalEmailId = commonJobDocumentResultMessage.Document.Details.AdditionalEmailId,
                                    BatchSize = commonJobDocumentResultMessage.Document.Details.BatchSize,
                                };

                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, claimbalancing);
                                claimbalancing.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return claimbalancing;
                            }

                        case "historytracking":
                            {
                                HistoryTrackingOptions historytracking = new HistoryTrackingOptions
                                {
                                    AdminLogin = commonJobDocumentResultMessage.Document.Details.AdminLogin,
                                    AdminPassword = commonJobDocumentResultMessage.Document.Details.AdminPassword,
                                };

                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, historytracking);
                                historytracking.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return historytracking;
                            }

                        case "ivans":
                            {
                                Ivans ivansOptions = new ();
                                this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, ivansOptions);
                                ivansOptions.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                return ivansOptions;
                            }
                        default:
                            {
                                if (commonJobDocumentResultMessage.Document.Details.SystemModuleName.Equals("custom"))
                                {
                                    CustomTask customTask = new CustomTask
                                    {
                                        CustomParameter = commonJobDocumentResultMessage.Document.Details.CustomParameter.Task.Args.Arg.Where(x => !x.Key.Equals("datasource") && !x.Key.Equals("loginname") && !x.Key.Equals("password") && !x.Key.Equals("clientid")).ToDictionary(x => x.Key, x => x.Value),
                                    };
                                    this.AssignCommonData(this.userLogin, configuration, connectionStringKeys, links, commonJobDocumentResultMessage, customTask);
                                    customTask.View = this.GetTaskView(taskTypeText, xslJsonTransform);
                                    return customTask;
                                }
                                else
                                {
                                    var jsonSerializerSettings = new JsonSerializerSettings
                                    {
                                        Formatting = Newtonsoft.Json.Formatting.Indented,
                                        ContractResolver = new CamelCasePropertyNamesContractResolver(),
                                    };
                                    var interimObject = JsonConvert.DeserializeObject<ExpandoObject>(JsonConvert.SerializeXNode(XDocument.Parse(returnValue)));
                                    var myJsonOutput = JsonConvert.SerializeObject(interimObject, jsonSerializerSettings);
                                    return Regex.Replace(myJsonOutput, "(?<=\")(@)(?!.*\":\\s )", string.Empty, RegexOptions.IgnoreCase);
                                }
                            }
                    }
                }
            }

            return formatedData;
        }

        /// <summary>
        /// Get All Scheduled Jobs.
        /// </summary>
        /// <param name="userLogin">userlogin.</param>
        /// <returns>datetime list.</returns>
        public List<DateTime> GetAllScheduledJobs(UserLogin userLogin)
        {
            List<DateTime> lstJobs = new List<DateTime>();
            string subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(NEXT_RUN_DTTM,'0') <> '0'" : "ISNULL(NEXT_RUN_DTTM,'0') <> '0'";
            string sql;
            if (this.GetShowNonMigratedTMJobs(userLogin))
            {
                sql = $"SELECT NEXT_RUN_DTTM FROM TM_SCHEDULE WHERE {subQuery} AND IS_UX_JOB = 1 AND (TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0)";
            }
            else
            {
                sql = $"SELECT NEXT_RUN_DTTM FROM TM_SCHEDULE WHERE {subQuery} AND IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId}";
            }

            using DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sql);
            while (reader.Read())
            {
                lstJobs.Add(Conversion.ToDate(reader.GetString("NEXT_RUN_DTTM")));
            }

            return lstJobs;
        }

        /// <summary>
        /// Get Xml Scheduler Task.
        /// </summary>
        /// <param name="taskName">The taskName.</param>
        /// <param name="userLogin">userlogin.</param>
        /// <returns>Task Xml.</returns>
        public string GetXmlSchedulerTask(string taskName, UserLogin userLogin)
        {
            string baseLangCode = userLogin.Configuration.GetValue<string>("RMABaseLangCodeWithCulture").Split("|")[0];

            Dictionary<string, object> parms = new Dictionary<string, object>
            {
                { "LANGCODE", userLogin.objUser.NlsCode },
                { "TASKNAME", taskName },
            };

            string sql = "SELECT TASK_XML FROM SCHEDULER_TASK_VIEWS WHERE LANGUAGE_CODE = ~LANGCODE~ AND TASK_NAME = ~TASKNAME~";
            string result = string.Empty;
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.ViewDataSource, sql, parms))
            {
                while (reader.Read())
                {
                    result = reader.GetString("TASK_XML");
                }
            }

            if (string.IsNullOrEmpty(result))
            {
                parms["LANGCODE"] = baseLangCode;
                using DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.ViewDataSource, sql, parms);
                while (reader.Read())
                {
                    result = reader.GetString("TASK_XML");
                }
            }

            return result;
        }

        /// <summary>
        /// Get Reserve Balance Options List.
        /// </summary>
        /// <param name="connectionStrings">The Connection Strings.</param>
        /// <param name="configuration">The Configrations.</param>
        /// <param name="userLogin">The UserLogin.</param>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetReserveBalanceOptionList(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            List<TaskType> lstOption = new List<TaskType>
            {
                new TaskType { Label = this.GetMLText("reservebalance.optionone", PageIdentifier, userLogin), Value = 1 },
                new TaskType { Label = this.GetMLText("reservebalance.optiontwo", PageIdentifier, userLogin), Value = 2 },
                new TaskType { Label = this.GetMLText("reservebalance.optionthree", PageIdentifier, userLogin), Value = 3 },
            };

            return lstOption;
        }

        /// <summary>
        /// Get Policy Systems ClaimsBalancingList.
        /// </summary>
        /// <param name="connectionStrings">The Connection Strings.</param>
        /// <param name="configuration">The Configrations.</param>
        /// <param name="userLogin">The UserLogin.</param>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetPolicySystemsForCreate(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            bool isRecordsFound = false;
            string sSQL;
            sSQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
            List<TaskType> lstBindList = new List<TaskType>();
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sSQL))
            {
                while (reader.Read())
                {
                    isRecordsFound = true;
                    TaskType objBindList = new TaskType() { Label = reader.GetValue(1).ToString(), Value = Claims.Common.Conversion.ConvertObjToInt(reader.GetValue(0), 0) };
                    lstBindList.Add(objBindList);
                }
            }

            if (!isRecordsFound)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", userLogin.ClientId));
            }

            return lstBindList;
        }

        /// <summary>
        /// getting codes.
        /// </summary>
        /// <param name="claimType">The Connection Strings.</param>
        /// <param name="userLogin">The Configrations.</param>
        /// <returns>codes.</returns>
        public Codes Getcodes(int claimType, UserLogin userLogin)
        {
            Codes claimBalancing = new Codes();
            claimBalancing.Id = claimType;
            using LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            claimBalancing.ShortCode = localCache.GetShortCode(claimType).Trim();
            claimBalancing.Desc = localCache.GetCodeDesc(claimType).Trim();
            return claimBalancing;
        }

        /// <summary>
        /// Get Financial History Option List.
        /// </summary>
        /// <param name="connectionStrings">The Connection Strings.</param>
        /// <param name="configuration">The Configrations.</param>
        /// <param name="userLogin">The UserLogin.</param>
        /// <returns>TaskType list.</returns>
        public List<TaskType> GetFinancialHistoryOptionList(ConnectionStrings connectionStrings, IConfiguration configuration, UserLogin userLogin)
        {
            List<TaskType> lstOption = new List<TaskType>
            {
                new TaskType { Label = this.GetMLText("financialhistory.optionone", PageIdentifier, userLogin), Value = 1 },
                new TaskType { Label = this.GetMLText("financialhistory.optiontwo", PageIdentifier, userLogin), Value = 2 },
            };

            return lstOption;
        }

        /// <summary>
        /// Returns task name combined with subtask if any.
        /// </summary>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="subTaskType">subTask name id.</param>
        /// <returns>task name.</returns>
        public string GetTaskNameForSchedulerXML(string taskTypeText, string subTaskType)
        {
            taskTypeText = taskTypeText.Replace(" ", string.Empty);
            subTaskType = subTaskType.Replace(" ", string.Empty);
            return string.IsNullOrEmpty(subTaskType) ? taskTypeText : taskTypeText + "-" + subTaskType;
        }

        /// <summary>
        /// Get ML Text.
        /// </summary>
        /// <param name="key">key.</param>
        /// <param name="pageId">pageId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>string value.</returns>
        internal string GetMLText(string key, int pageId, UserLogin userLogin)
        {
            using LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            string sKey = string.Format("local_{0}_{1}_{2}", pageId, userLogin.ClientId, userLogin.objUser.NlsCode);
            Dictionary<string, object> valuePairs = localCache.GetLocalResourcesByPage(sKey, pageId, string.Empty, userLogin.objUser.NlsCode.ToString());
            return ((Resource)valuePairs.FirstOrDefault(x => x.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase)).Value).Description;
        }

        /// <summary>
        /// Get the multilingual text.
        /// </summary>
        /// <param name="key">The resource key.</param>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLogin">The user login.</param>
        /// <param name="localCache">The local cache.</param>
        /// <returns>The multilingual text.</returns>
        internal string GetMLText(string key, int pageId, UserLogin userLogin, LocalCache localCache)
        {
            string sKey = string.Format("local_{0}_{1}_{2}", pageId, userLogin.ClientId, userLogin.objUser.NlsCode);
            Dictionary<string, object> valuePairs = localCache.GetLocalResourcesByPage(sKey, pageId, string.Empty, userLogin.objUser.NlsCode.ToString());
            return ((Resource)valuePairs.FirstOrDefault(x => x.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase)).Value).Description;
        }

        private string[] GetDates()
        {
            List<string> dates = new List<string>();
            for (int i = 0; i < 7; i++)
            {
                dates.Add(DateTime.Now.AddDays(-i).ToString("dd MMM"));
            }

            return dates.ToArray();
        }

        private SubTaskType BindSubTask(DbReader reader, SubTaskType objBindList, SysSettings objSettings)
        {
            switch (reader.GetString("NAME").ToLower())
            {
                case "mbr":
                case "mmsea":
                case "positivepay":
                case "hr_interface":
                    {
                        if (reader.GetString("SUB_TASK_NAME_ID").ToUpper() == TMConstants.SubTaskImport && objSettings.EnableImportTool)
                        {
                            objBindList.Label = reader.GetString("SUB_TASK_NAME");
                            objBindList.Value = reader.GetString("SUB_TASK_NAME_ID");
                        }

                        if (reader.GetString("SUB_TASK_NAME_ID").ToUpper() == TMConstants.SubTaskExtract && objSettings.EnableExtractTool)
                        {
                            objBindList.Label = reader.GetString("SUB_TASK_NAME");
                            objBindList.Value = reader.GetString("SUB_TASK_NAME_ID");
                        }

                        return objBindList;
                    }

                default:
                    {
                        objBindList.Label = reader.GetString("SUB_TASK_NAME");
                        objBindList.Value = reader.GetString("SUB_TASK_NAME_ID");
                        return objBindList;
                    }
            }
        }

        private void GetTaxIdAndLastName(UserLogin userlogin, ref string taxId, ref string lastName, string sql)
        {
            using DbReader reader = DbFactory.ExecuteReader(userlogin.objRiskmasterDatabase.ConnectionString, sql);
            if (reader.Read())
            {
                taxId = reader.GetString("TAX_ID");
                lastName = reader.GetString("LAST_NAME");
            }
        }

        /// <summary>
        /// Get Scheduled Task View.
        /// </summary>
        /// <param name="taskTypeText">taskTypeText.</param>
        /// <param name="xslJsonTransform">xslJsonTransform.</param>
        /// <returns>object.</returns>
        private dynamic GetTaskView(string taskTypeText, XslCompiledTransform xslJsonTransform, string subTaskType = "")
        {
            XmlDocument viewXmlDoc = new XmlDocument();
            taskTypeText = this.GetTaskNameForSchedulerXML(taskTypeText, subTaskType);
            viewXmlDoc.LoadXml(this.GetXmlSchedulerTask(taskTypeText, this.userLogin));
            XDocument document = XDocument.Parse(viewXmlDoc.InnerXml);
            XsltArgumentList xsltArgs = new XsltArgumentList();
            JobsImplementation obj2 = new JobsImplementation(document);
            StringWriter sw = new StringWriter();
            xsltArgs.AddExtensionObject("urn:UXImpl", obj2);
            xslJsonTransform.Transform(document.CreateReader(), xsltArgs, sw);
            dynamic view = JsonConvert.DeserializeObject(Convert.ToString(sw).Replace("$$^^$$,", string.Empty));
            return view;
        }

        private void AssignCommonData(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStringKeys, List<Link> links, CommonJobDocumentResultMessage commonJobDocumentResultMessage, dynamic data)
        {
            data.TaskManager.SendEmailOptionsList = new TaskManagerImplementation().GetTMNotificationStatusList(connectionStringKeys, configuration, userLogin);
            data.TaskManager.TaskTypeList = new TaskManagerImplementation().GetTaskList(userLogin, configuration, connectionStringKeys);
            data.Options.Links = links;
            if (links.Where(x => x.Rel.Equals("self")).Select(x => x.Href).Any())
            {
                data.HalLinks.Add("self", new LinkObject(links.Where(x => x.Rel.Equals("self")).Select(x => x.Href).ToList()[0].ToString()));
            }

            data.TaskManager.OptionSetId = commonJobDocumentResultMessage.Document.Details.OptionSetId;
            data.TaskManager.IsDataIntegratorTask = commonJobDocumentResultMessage.Document.Details.IsDataIntegratorTask;
            data.TaskManager.ScheduleId = commonJobDocumentResultMessage.Document.Details.ScheduleId;
            data.TaskManager.CronExpression = commonJobDocumentResultMessage.Document.Details.CronExpression;
            data.TaskManager.SendEmailNotification = commonJobDocumentResultMessage.Document.Details.SendEmailNotification;
            data.TaskManager.SendEmailOptions = commonJobDocumentResultMessage.Document.Details.SendEmailOptions;
            data.TaskManager.SendJobFilesInEmail = commonJobDocumentResultMessage.Document.Details.SendJobFilesInEmail;
            data.TaskManager.SendNotificationTo = commonJobDocumentResultMessage.Document.Details.SendNotificationTo;
            data.TaskManager.SubTaskLabel = commonJobDocumentResultMessage.Document.Details.SubTaskLabel;
            data.TaskManager.TaskLabel = commonJobDocumentResultMessage.Document.Details.TaskLabel;
            data.TaskManager.TaskName = commonJobDocumentResultMessage.Document.Details.TaskName;
            data.TaskManager.SubTaskType = commonJobDocumentResultMessage.Document.Details.SubTaskType;
            data.TaskManager.TaskType = commonJobDocumentResultMessage.Document.Details.TaskType;
            data.TaskManager.TaskTypeText = commonJobDocumentResultMessage.Document.Details.TaskTypeText;
            data.TaskManager.SystemModuleName = commonJobDocumentResultMessage.Document.Details.SystemModuleName;
            data.TaskManager.SystemTimeZone = commonJobDocumentResultMessage.Document.Details.SystemTimeZone;
            data.TaskManager.StartDate = commonJobDocumentResultMessage.Document.Details.StartDate;
            data.TaskManager.EndDate = commonJobDocumentResultMessage.Document.Details.EndDate;
            data.TaskManager.DiaryNotification = commonJobDocumentResultMessage.Document.Details.DiaryNotification;
            data.TaskManager.SendAutoDiary = commonJobDocumentResultMessage.Document.Details.SendAutoDiary;
            data.TaskManager.DiaryNotificationOptions = commonJobDocumentResultMessage.Document.Details.DiaryNotificationOptions;
            data.TaskManager.SendAutoDiaryTo = commonJobDocumentResultMessage.Document.Details.SendAutoDiaryTo;
        }

        private int GetInterval(string type)
        {
            int interval = 7;
            switch (type)
            {
                case "d":
                    {
                        interval = 1;
                    }

                    break;
                case "w":
                    {
                        interval = 7;
                    }

                    break;
                case "m":
                    {
                        interval = 30;
                    }

                    break;
                case "y":
                    {
                        interval = 365;
                    }

                    break;
            }

            return interval;
        }

        /// <summary>
        /// Gets the jobs count.
        /// </summary>
        /// <param name="userLogin">The user login .</param>
        /// <returns>int value.</returns>
        private List<(int jobStatus, int jobCount)> GetJobsCount(UserLogin userLogin)
        {
            List<(int jobStatus, int jobCount)> jobCountByStatus = new List<(int jobStatus, int jobCount)>();
            string whereClause = this.GetShowNonMigratedTMJobs(userLogin) ? $"(TMT.TM_DSNID = {userLogin.objRiskmasterDatabase.DataSourceId} OR TMT.TM_DSNID = 0)" : $"TMT.TM_DSNID = {userLogin.objRiskmasterDatabase.DataSourceId}";
            string sql = $"SELECT JOB_STATE_ID, COUNT(1) JOBS_COUNT FROM TM_JOBS_HIST TMT INNER JOIN TM_TASK_TYPE TT ON TT.TASK_TYPE_ID = TMT.TASK_TYPE_ID WHERE TMT.IS_UX_JOB = 1 AND {whereClause} GROUP BY TMT.JOB_STATE_ID";
            this.PopulateJobCount(userLogin, sql, jobCountByStatus);
            jobCountByStatus.Add((0, jobCountByStatus.Sum(x => x.jobCount)));

            sql = $"SELECT JOB_STATE_ID, COUNT(1) JOBS_COUNT FROM TM_JOBS TMT INNER JOIN TM_TASK_TYPE TT ON TT.TASK_TYPE_ID = TMT.TASK_TYPE_ID WHERE TMT.IS_UX_JOB=1 AND {whereClause} GROUP BY TMT.JOB_STATE_ID";
            this.PopulateJobCount(userLogin, sql, jobCountByStatus);

            sql = $"SELECT SCHEDULE_STATE JOB_STATE_ID, COUNT(1) JOBS_COUNT FROM TM_SCHEDULE TMT INNER JOIN TM_TASK_TYPE TT ON TT.TASK_TYPE_ID = TMT.TASK_TYPE_ID WHERE TMT.IS_UX_JOB=1 AND {whereClause} GROUP BY TMT.SCHEDULE_STATE";
            this.PopulateJobCount(userLogin, sql, jobCountByStatus);

            return jobCountByStatus;
        }

        private void PopulateJobCount(UserLogin userLogin, string sql, List<(int jobStatus, int jobCount)> jobCountByStatus)
        {
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sql))
            {
                while (reader.Read())
                {
                    jobCountByStatus.Add((reader.GetInt("JOB_STATE_ID"), reader.GetInt32("JOBS_COUNT")));
                }
            }
        }

        /// <summary>
        /// Gets the TM jobs count.
        /// </summary>
        /// <param name="userLogin">UserLogin.</param>
        /// <returns>Sql Query.</returns>
        private bool GetShowNonMigratedTMJobs(UserLogin userLogin)
        {
            if (this.showNonMigratedTMJobs.HasValue)
            {
                return this.showNonMigratedTMJobs.Value;
            }

            this.showNonMigratedTMJobs = string.Equals(RMConfigurationManager.GetAppSetting(userLogin.Configuration, "ShowNonMigratedTMJobs", userLogin.ClientId, userLogin.objUser.NlsCode, userLogin.AuthToken), "true", StringComparison.OrdinalIgnoreCase);
            return this.showNonMigratedTMJobs.Value;
        }

        private List<int> GetWeekJobsCountByJobStatus(int jobStateId, UserLogin userLogin)
        {
            int[] days = { 0, 1, 2, 3, 4, 5, 6 };
            List<int> jobs = new List<int>();
            List<string> jobsInLastSevenDays = this.GetJobsCountByJobStatus(jobStateId, userLogin);
            DateTime endDateTime = Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings);
            foreach (var day in days)
            {
                jobs.Add(jobsInLastSevenDays.FindAll(x => x.Equals(endDateTime.AddDays(-day).ToString("yyyyMMdd"))).ToList().Count);
            }

            return jobs;
        }

        /// <summary>
        /// Get Jobs Count By Job Status.
        /// </summary>
        /// <param name="jobStateId">The job identifier.</param>
        /// <param name="userLogin">The userlogin.</param>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <returns>jobs count.</returns>
        private List<string> GetJobsCountByJobStatus(int jobStateId, UserLogin userLogin, long taskTypeId = 0)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sql = this.UpdateQuery(jobStateId, userLogin);

            if (jobStateId > 0)
            {
                if (jobStateId == 1)
                {
                    dictParams.Add("schedule_state", jobStateId);
                    sql += " AND SCHEDULE_STATE = ~schedule_state~";
                }
                else
                {
                    dictParams.Add("jobStateId", jobStateId);
                    sql += " AND JOB_STATE_ID = ~jobStateId~";
                }
            }

            if (taskTypeId > 0)
            {
                dictParams.Add("tasktypeid", taskTypeId);
                sql += " AND TM.TASK_TYPE_ID = ~tasktypeid~";
            }

            string endDateTime = Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).AddDays(-6).Date.AddSeconds(-1).ToString("yyyyMMddHHmmss");
            dictParams.Add("endDate", endDateTime);
            sql += " AND TM.END_DTTM > ~endDate~";

            List<string> lstJobs = new List<string>();
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sql, dictParams))
            {
                while (reader.Read())
                {
                    lstJobs.Add(Conversion.ToDate(reader.GetString("JOBS")).ToString("yyyyMMdd"));
                }
            }

            return lstJobs;
        }

        private string UpdateQuery(int jobStateId, UserLogin userLogin)
        {
            string sql;
            string subQuery;
            switch (jobStateId)
            {
                case 2:
                case 6:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(START_DTTM,'0') <> '0'" : "ISNULL(START_DTTM,'0') <> '0'";
                        sql = $"SELECT START_DTTM JOBS FROM TM_JOBS TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND TM.IS_UX_JOB = 1";
                    }

                    break;
                case 1:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(NEXT_RUN_DTTM,'0') <> '0'" : "ISNULL(NEXT_RUN_DTTM,'0') <> '0'";
                        if (this.GetShowNonMigratedTMJobs(userLogin))
                        {
                            sql = $"SELECT NEXT_RUN_DTTM JOBS FROM TM_SCHEDULE TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND TM.IS_UX_JOB = 1 AND (TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0)";
                        }
                        else
                        {
                            sql = $"SELECT NEXT_RUN_DTTM JOBS FROM TM_SCHEDULE TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND TM.IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} ";
                        }
                    }

                    break;
                default:
                    {
                        subQuery = DbFactory.IsOracleDatabase(userLogin.objRiskmasterDatabase.ConnectionString) ? "NVL(END_DTTM,'0') <> '0'" : "ISNULL(END_DTTM,'0') <> '0'";
                        if (this.GetShowNonMigratedTMJobs(userLogin))
                        {
                            sql = $"SELECT END_DTTM JOBS FROM TM_JOBS_HIST TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND TM.IS_UX_JOB = 1 AND (TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} OR TM_DSNID = 0) ";
                        }
                        else
                        {
                            sql = $"SELECT END_DTTM JOBS FROM TM_JOBS_HIST TM INNER JOIN TM_TASK_TYPE ON TM_TASK_TYPE.TASK_TYPE_ID = TM.TASK_TYPE_ID WHERE {subQuery} AND TM.IS_UX_JOB = 1 AND TM_DSNID= {userLogin.objRiskmasterDatabase.DataSourceId} ";
                        }
                    }

                    break;
            }

            return sql;
        }

        /// <summary>
        /// Get Jobs Count By Job Status.
        /// </summary>
        /// <param name="jobStateId">The job identifier.</param>
        /// <param name="jobsInterval">The jobs interval.</param>
        /// <param name="userLogin">The userlogin.</param>
        /// <param name="taskTypeId">The task type identifier.</param>
        /// <returns>jobs count.</returns>
        private int GetJobsCountByTaskAndInterval(int jobStateId, int jobsInterval, UserLogin userLogin, long taskTypeId = 0)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sql = this.UpdateQuery(jobStateId, userLogin);

            if (jobStateId > 0)
            {
                if (jobStateId == 1)
                {
                    dictParams.Add("schedule_state", jobStateId);
                    sql += " AND SCHEDULE_STATE = ~schedule_state~";
                }
                else
                {
                    dictParams.Add("jobStateId", jobStateId);
                    sql += " AND JOB_STATE_ID = ~jobStateId~";
                }
            }

            if (taskTypeId > 0)
            {
                dictParams.Add("tasktypeid", taskTypeId);
                sql += " AND TM.TASK_TYPE_ID = ~tasktypeid~";
            }

            List<long> lstJobs = new List<long>();
            using (DbReader reader = DbFactory.ExecuteReader(userLogin.ConnectionStrings.TaskManagerDataSource, sql, dictParams))
            {
                while (reader.Read())
                {
                    lstJobs.Add(Conversion.ConvertStrToLong(Conversion.ToDate(reader.GetString("JOBS")).ToString("yyyyMMdd")));
                }
            }

            long endDateTime = Conversion.ConvertStrToLong(Conversion.GetOverRideDate(userLogin.ClientId, userLogin.Configuration, userLogin.ConnectionStrings).AddDays(-jobsInterval).ToString("yyyyMMdd"));
            return lstJobs.FindAll(x => x > endDateTime).ToList().Count;
        }

        private bool IsDAJob(string taskName)
        {
            taskName = taskName.Replace(" ", string.Empty);
            List<string> daJobsTaskNames = new List<string>() { "mbr", "positivepay", "customimport", "1099-miscandnec", "mmsea", "pus", "hr_interface", "edi-us" };
            return daJobsTaskNames.IndexOf(taskName.ToLower()) >= 0;
        }
    }
}
