
namespace Claims.Scheduler
{    
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Scheduler.Interfaces;
    using Claims.Scheduler.Logger;
    using Claims.Scheduler.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Quartz;
    using Serilog.Context;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;

    public class ClaimsJob : IClaimsJob
    {
        private readonly ISet<int> runningJobIdentifier = null;
        private static readonly List<Task> taskList = new List<Task>();
        private static readonly List<string> taskInQueue = new List<string>();
        private readonly IConfiguration configuration;
        private readonly Dictionary<int, ConnectionStrings> connectionStringsCollection;
        private readonly ILogger<ClaimsJobsHostedService> logger;
        private static readonly List<JobConfiguration> jobConfigurations = new List<JobConfiguration>();

        public ClaimsJob(IConfiguration configJson, ISchedulerConnectionStringProvider connectionStringProvider, ILogger<ClaimsJobsHostedService> logger)
        {
            try
            {
                if (jobConfigurations.Count == 0)
                {
                    configJson.GetSection("JobConfigurations").Bind(jobConfigurations);
                }
                runningJobIdentifier = new HashSet<int>();
                this.configuration = configJson;
                this.connectionStringsCollection = connectionStringProvider.GetConnectionStrings();
                this.logger = logger;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Processes the claims job.
        /// </summary>
        /// <param name="_configuration">The configuration.</param>
        /// <param name="_connectionStrings">The connection string keys.</param>
        /// <returns></returns>
        public void ProcessClaimsJob()
        {
            foreach (KeyValuePair<int, ConnectionStrings> keyValuePair in this.connectionStringsCollection)
            {
                try
                {
                    int clientId = keyValuePair.Key;
                    ConnectionStrings connectionString = keyValuePair.Value;
                    LookForRunningJobs(clientId, connectionString);
                    System.Threading.Thread.Sleep(configuration.GetValue<int>("JobTablePollTime"));
                    CheckForKilling(clientId, connectionString);
                    LookForJob(clientId, connectionString);
                    System.Threading.Thread.Sleep(configuration.GetValue<int>("ScheduleTablePollTime"));
                    CheckSchedule(clientId, connectionString);

                    if (configuration.GetValue<bool>("ArchiveJobs"))
                    {
                        CheckArchive(clientId, connectionString);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, ex.Message);
                }
            }
        }

        /// <summary>
        /// This method will check db to see if the Archive needs to be deleted.
        /// </summary>
        private void CheckArchive(int iClientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            ArrayList objArrToDel = new ArrayList();
            string sSQL = "SELECT JOB_ID, JOB_HIST_ID, START_DTTM, END_DTTM FROM TM_JOBS_HIST WHERE IS_UX_JOB=1 ORDER BY JOB_ID ASC";
            DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            using (DbReader objReader = objConn.ExecuteReader(sSQL))
            {
                while (objReader.Read())
                {
                    TimeSpan objTimeStamp = Conversion.GetOverRideDate(iClientId, configuration, connectionStrings).Date - Conversion.ToDate(objReader.GetString("END_DTTM"));
                    if (objTimeStamp.Days >= configuration.GetValue<int>("ArchiveDays"))
                    {
                        objArrToDel.Add(objReader.GetValue("JOB_ID"));
                    }
                }
            }

            objConn.Close();
            if (objArrToDel.Count > 0)
            {
                sSQL = "DELETE FROM TM_JOBS_HIST WHERE IS_UX_JOB=1 AND JOB_ID BETWEEN " + objArrToDel[0].ToString() + " AND " + objArrToDel[^1].ToString();
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objConn.Close();
                sSQL = "DELETE FROM TM_JOB_LOG WHERE IS_UX_JOB=1 AND JOB_ID BETWEEN " + objArrToDel[0].ToString() + " AND " + objArrToDel[^1].ToString();
                objConn.Open();
                objConn.ExecuteNonQuery(sSQL);
                objConn.Close();
            }
        }

        private void LookForRunningJobs(int clientId, ConnectionStrings connectionString)
        {
            if (runningJobIdentifier.Contains(clientId))
            {
                return;
            }
            int runningJobStatus = 2;
            string sConnectionString = connectionStringsCollection[clientId].TaskManagerDataSource;
            runningJobIdentifier.Add(clientId);
            using DbConnection objConnection = DbFactory.GetDbConnection(sConnectionString);
            objConnection.Open();
            string sSQL = $"SELECT JOB_ID,JOB_NAME,TM_USER,TM_DSN FROM TM_JOBS WHERE IS_UX_JOB =1 AND JOB_STATE_ID = {runningJobStatus} AND START_DTTM IS NOT NULL";
            using DbReader objReader = objConnection.ExecuteReader(sSQL);
            while (objReader.Read())
            {
                int iJobId = objReader.GetInt32("JOB_ID");
                GenerateDiary(iJobId, false, clientId, connectionString, runningJobStatus);
            }

            DbFactory.ExecuteNonQuery(sConnectionString, "UPDATE TM_JOBS SET JOB_STATE_ID=1,START_DTTM = NULL WHERE JOB_STATE_ID = 2");
        }

        private void LookForJob(int clientId, ConnectionStrings connectionStrings)
        {
            bool bRepeat = false;
            Job m_objJob = null;
            int iJobId;
            string sJobName = string.Empty;
            string sConnectionString = connectionStrings.TaskManagerDataSource;

            do
            {
                string sSQL = "SELECT * FROM TM_JOBS WHERE IS_UX_JOB = 1 and JOB_STATE_ID = 1";
                sSQL = sSQL + " AND (START_DTTM IS NULL OR START_DTTM  = '' OR START_DTTM <= " + Conversion.GetDateTime(Conversion.GetOverRideDate(clientId, configuration, connectionStrings).ToString()) + ")";
                using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
                objConn.Open();
                using DbReader objReader = objConn.ExecuteReader(sSQL);
                if (objReader.Read())
                {
                    iJobId = objReader.GetInt32("JOB_ID");
                    int iTaskTypeId = objReader.GetInt32("TASK_TYPE_ID");
                    string sConfig = objReader.GetString("CONFIG");
                    sJobName = objReader.GetString("JOB_NAME");
                    if (objConn.State == ConnectionState.Open)
                    {
                        objConn.Close();
                    }

                    objConn.Open();
                    int iCount = Conversion.ConvertObjToInt(objConn.ExecuteNonQuery(String.Format("UPDATE TM_JOBS SET JOB_STATE_ID=2, TARGET_HOST='" + System.Environment.MachineName + "', START_DTTM = '" + Conversion.GetDateTime(Conversion.GetOverRideDate(clientId, configuration, connectionStrings).ToString()) + "' WHERE JOB_ID={0} AND IS_UX_JOB = 1 AND JOB_STATE_ID=1", iJobId)), clientId);

                    if (iCount >= 1)
                    {
                        m_objJob = new Job
                        {
                            Config = sConfig,
                            JobId = iJobId,
                            TaskTypeId = iTaskTypeId,
                            ClientId = clientId,
                        };
                        bRepeat = false;
                    }
                    else
                    {
                        bRepeat = true;
                    }
                }
                else
                {
                    return;
                }
            } while (bRepeat);

            string sXml = m_objJob.Config;
            if (!string.IsNullOrEmpty(sXml))
            {
                XmlDocument xmlJob = new XmlDocument();
                xmlJob.LoadXml(sXml);
                Microsoft.Extensions.Logging.ILogger jobLogger = new JobLogProvider(configuration, connectionStrings).GetJobLogger().GenerateJobLogger(iJobId);
                RunJobs(iJobId, sJobName, xmlJob, clientId, connectionStrings, jobLogger);
            }
        }

        private void RunJobs(int jobID, string sJobName, XmlDocument xmlJob, int clientId, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger jobLogger)
        {
            taskInQueue.Add($"{sJobName}_{clientId}");

            taskList.Add(Task.Factory.StartNew((task) =>
            {
                try
                {
                    Dictionary<string, string> args = GetArgs(xmlJob);
                    sJobName = this.GetTaskName(xmlJob);
                    string customTaskType = GetCustomTaskType(xmlJob);
                    if (args.Count > 0 && !string.IsNullOrEmpty(sJobName))
                    {
                        JobConfiguration jobConfiguration;
                        Assembly assembly;
                        Type type;
                        MethodInfo method;
                        jobConfiguration = jobConfigurations.FirstOrDefault(x => x.Name.Equals(sJobName));
                        bool isDataAnalyticJob = default;
                        int returnValue = 3;
                        if (jobConfiguration == null)
                        {
                            string assemblyName = this.CheckTaskName(sJobName, customTaskType).Replace(" ", "");
#pragma warning disable S3885 // "Assembly.Load" should be used
                            assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + $"Claims.Scheduler.{assemblyName}.dll");
#pragma warning restore S3885 // "Assembly.Load" should be used
                            type = assembly.GetType($"Claims.Scheduler.{assemblyName}.{assemblyName}", true);
                            method = type.GetMethod("Execute");
                            SetDataAnalyticJob(assemblyName, ref isDataAnalyticJob);
                        }
                        else
                        {
#pragma warning disable S3885 // "Assembly.Load" should be used
                            assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + jobConfiguration.Assembly);
#pragma warning restore S3885 // "Assembly.Load" should be used
                            type = assembly.GetType(jobConfiguration.Class, true);
                            method = type.GetMethod(jobConfiguration.Method);
                            isDataAnalyticJob = true;
                        }

                        AddJobId(jobID, args);
                        AddLanguageCode(jobID, args, clientId);
                        object[] parms = { args, configuration, connectionStrings, jobLogger };
                        object classObject = Activator.CreateInstance(type, parms);
                        if (isDataAnalyticJob)
                        {
                            returnValue = (int)method.Invoke(classObject, new object[] { });
                        }
                        else
                        {
                            method.Invoke(classObject, new object[] { });
                        }

                        ArchiveJob(jobID, returnValue, configuration, connectionStrings, logger, clientId);
                    }
                }
                catch (Exception e)
                {
                    ArchiveJob(jobID, 4, configuration, connectionStrings, logger, clientId);
                    logger.LogError(e, e.Message);
                }
            }, TaskCreationOptions.LongRunning));

            taskInQueue.Remove($"{sJobName}_{clientId}");
        }

        private static void SetDataAnalyticJob(string assemblyName, ref bool isDataAnalyticJob)
        {
            if (assemblyName == "ImportTools" || assemblyName == "ExtractTool")
            {
                isDataAnalyticJob = true;
            }
        }

        private string CheckTaskName(string sJobName, string CustomTaskType)
        {
            if (!string.IsNullOrEmpty(CustomTaskType))
            {
                return CheckCustomTaskType(CustomTaskType);
            }
            else
            {
                switch (sJobName.ToLower())
                {
                    case "finhist":
                        {
                            sJobName = "FinancialHistoryProcessing";
                        }
                        break;
                }
                return sJobName;
            }
        }
        private string CheckCustomTaskType(string CustomTaskType)
        {
            string sJobName = string.Empty;
            switch (CustomTaskType.ToUpper())
            {
                case "EXTRACT":
                    {
                        sJobName = "ExtractTool";
                    }
                    break;
            }

            return sJobName;
        }

        private void AddLanguageCode(int jobID, Dictionary<string, string> args, int clientId)
        {
            string userName = string.Empty;
            string jobName = string.Empty;
            string dataSourceName = string.Empty;
            GetTaskDetails(jobID, ref jobName, ref userName, ref dataSourceName, this.connectionStringsCollection[clientId].TaskManagerDataSource);
            if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(dataSourceName))
            {
                UserLogin userLogin = new UserLogin(userName, dataSourceName, clientId, configuration, connectionStringsCollection[clientId]);
                args.Add("languageCode", userLogin.objUser.NlsCode.ToString());
            }
        }

        private void AddJobId(int jobID, Dictionary<string, string> args)
        {
            if (!args.ContainsKey("jobid"))
            {
                args.Add("jobid", jobID.ToString());
            }
        }

        private string GetTaskName(XmlDocument xmlJob)
        {
            return xmlJob.SelectSingleNode("//Task")?.Attributes["Name"]?.Value;
        }

        private string GetCustomTaskType(XmlDocument xmlJob)
        {
            return xmlJob.SelectSingleNode("//Task")?.Attributes["CustomTaskType"]?.Value;
        }

        private int GetNextUID(string p_sTableName, ConnectionStrings connectionStrings)
        {
            DbConnection objConn = null;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            int iRows = 0;

            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                do
                {
                    string sSQL = "SELECT NEXT_ID FROM TM_IDS WHERE TABLE_NAME = '" + p_sTableName + "'";
                    objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource);
                    objConn.Open();
                    using DbReader objReader = objConn.ExecuteReader(sSQL);
                    if (!objReader.Read())
                    {
                        objReader.Close();
                        throw new RMAppException("error occured");
                    }

                    int iNextUID = objReader.GetInt("NEXT_ID");
                    objReader.Close();

                    int iOrigUID = iNextUID;
                    iNextUID = iOrigUID != 0 ? iNextUID + 1 : 2;
                    sSQL = "UPDATE TM_IDS SET NEXT_ID = " + iNextUID + " WHERE TABLE_NAME = '" + p_sTableName + "'";
                    if (iOrigUID != 0)
                        sSQL += " AND NEXT_ID = " + iOrigUID;
                    ExecuteUpdate(objConn, ref iErrRetryCount, ref iRows, sSQL);

                    if (iRows == 1)
                    {
                        objConn.Close();
                        return iNextUID - 1;
                    }
                    else
                    {
                        iCollisionRetryCount++;
                    }

                } while ((iErrRetryCount < ERROR_RETRY_COUNT) && (iCollisionRetryCount < COLLISION_RETRY_COUNT));

                if (iCollisionRetryCount >= COLLISION_RETRY_COUNT)
                {
                    objConn.Close();
                    throw new RMAppException("error occured");
                }
                objConn.Close();
                return 0;
            }
            finally
            {
                if (objConn != null && objConn.State == System.Data.ConnectionState.Open)
                {
                    objConn.Close();
                }
                objConn.Dispose();
            }
        }

        private void ArchiveJob(int p_iJobId, int p_iJobStateId, IConfiguration configKeys, ConnectionStrings connectionStrings, ILogger<ClaimsJobsHostedService> logger, int clientId)
        {
            bool bInsertJobsHist = true;
            int iResult = 0;
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            int iTaskType = GetTaskTypeId(p_iJobId, sConnectionString, clientId);

            try
            {
                GenerateDiary(p_iJobId, true, clientId, connectionStrings, p_iJobStateId);
                try
                {
                    SendEmailNotification(p_iJobId, p_iJobStateId, clientId);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex.Message);
                }
                if (p_iJobStateId == 3)
                {
                    bInsertJobsHist = CreateJobHist(iTaskType, clientId, connectionStrings);
                }

                string sSQL;
                using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
                if (bInsertJobsHist)
                {
                    int iJobHistId = GetNextUID("TM_JOBS_HIST", connectionStrings); //Add & change by kuladeep for Cloud

                    sSQL = "INSERT INTO TM_JOBS_HIST (JOB_HIST_ID,JOB_ID,TASK_TYPE_ID,JOB_STATE_ID,START_DTTM,END_DTTM,CONFIG,TARGET_HOST,MESSAGE,JOB_NAME,OPTIONSET_ID,TM_DSNID,IS_UX_JOB)";
                    sSQL = sSQL + " SELECT " + iJobHistId + ",JOB_ID,TASK_TYPE_ID," + p_iJobStateId + ",START_DTTM,'" + Conversion.GetDateTime(Conversion.GetOverRideDate(clientId, configKeys, connectionStrings).ToString()) + "',CONFIG,TARGET_HOST,MESSAGE,JOB_NAME,OPTIONSET_ID,TM_DSNID,1 FROM TM_JOBS WHERE JOB_ID=" + p_iJobId;

                    objConn.Open();

                    iResult = objConn.ExecuteNonQuery(sSQL);

                    if (objConn.State == ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                }

                if (iResult == 1 || !bInsertJobsHist)
                {
                    sSQL = "DELETE FROM TM_JOBS WHERE IS_UX_JOB =1 AND JOB_ID=" + p_iJobId;
                    objConn.Open();
                    objConn.ExecuteNonQuery(sSQL);
                    if (objConn.State == ConnectionState.Open)
                    {
                        objConn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                throw;
            }
        }

        private bool CreateJobHist(int iTaskType, int clientId, ConnectionStrings connectionStrings)
        {
            return !this.IsDocumentSearch(iTaskType, clientId, connectionStrings) || !configuration.GetValue<string>("DisableJobHist").Contains("DocumentSearch");
        }

        private static int GetTaskTypeId(int p_iJobId, string sConnectionString, int iClientId = 0)
        {
            string sSQL = "SELECT TASK_TYPE_ID FROM TM_JOBS WHERE JOB_ID = " + p_iJobId;

            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();

            return Conversion.ConvertObjToInt(objConn.ExecuteScalar(sSQL), iClientId);
        }

        /// <summary>
        /// This method will look for the job to be killed in the TM_JOBS table.
        /// </summary>
        private void CheckForKilling(int iClientId, ConnectionStrings connectionStrings)
        {
            DbReader objReader = null;
            DbConnection objConn = null;
            bool bRepeat = false;
            try
            {
                string sConnectionString = connectionStrings.TaskManagerDataSource;
                string sSQL;
                do
                {   //pmadan2 for 787
                    sSQL = "SELECT * FROM TM_JOBS WHERE IS_UX_JOB=1 AND JOB_STATE_ID=5 AND (START_DTTM IS NULL OR START_DTTM <= " + Conversion.GetDateTime(Conversion.GetOverRideDate(iClientId, configuration, connectionStrings).ToString()) + ")";
                    objConn = DbFactory.GetDbConnection(sConnectionString);
                    objConn.Open();

                    using (objReader = objConn.ExecuteReader(sSQL))
                    {
                        if (objReader.Read())
                        {
                            int iJobId = objReader.GetInt32("JOB_ID");

                            if (objConn.State == ConnectionState.Open)
                            {
                                objConn.Close();
                            }

                            objConn.Open();

                            int iCount = Conversion.ConvertObjToInt(objConn.ExecuteNonQuery(String.Format("UPDATE TM_JOBS SET JOB_STATE_ID=6, TARGET_HOST='" + System.Environment.MachineName + "' WHERE JOB_ID={0} AND JOB_STATE_ID=5 and IS_UX_JOB=1", iJobId)), iClientId);

                            if (iCount >= 1)
                            {
                                bRepeat = false;
                            }
                            else
                            {
                                bRepeat = true;
                            }
                        }
                        else
                        {
                            return;
                        }
                    }
                } while (bRepeat);

            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
        }

        private void CheckSchedule(int clientId, ConnectionStrings connectionStrings)
        {
            string tmScheduleSql = $"SELECT SCHEDULE_ID,TASK_TYPE_ID,NEXT_RUN_DTTM,CONFIG,TM_DSN,TASK_NAME,CRON_EXPRESSION, END_DATE FROM TM_SCHEDULE WHERE SCHEDULE_STATE<> 10 AND IS_UX_JOB = 1 AND CRON_EXPRESSION IS NOT NULL";
            using DbReader objReader = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, tmScheduleSql);
            while (objReader.Read())
            {
                int iScheduleId = objReader.GetInt32("SCHEDULE_ID");
                int iTaskTypeId = objReader.GetInt32("TASK_TYPE_ID");
                string sExeName = string.Empty;
                bool bIsSingleTon = CheckForSingleTon(iTaskTypeId, out sExeName, connectionStrings);
                if (bIsSingleTon && taskInQueue.Contains(sExeName))
                {
                    continue;
                }

                string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");
                string sConfig = objReader.GetString("CONFIG");

                if (DateTime.Compare(DateTime.Now, Conversion.ToDate(sNextRunDttm)) < 0)
                {
                    continue;
                }

                string endDate = objReader.GetString("END_DATE");
                DateTime endDateTime = string.IsNullOrEmpty(endDate) ? DateTime.MaxValue : Conversion.ToDate(endDate).AddDays(1).AddSeconds(-1);
                sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToLongTimeString();
                string cronExpressionString = objReader.GetString("CRON_EXPRESSION");
                string sNewNextRunDttm = string.Empty;
                GetNextRunTime(clientId, connectionStrings, sNextRunDttm, ref sNewNextRunDttm, cronExpressionString, endDateTime);
                MoveJobForPick(clientId, connectionStrings, sNewNextRunDttm, iScheduleId, iTaskTypeId, ref sConfig, sNextRunDttm);
            }
        }

        private void MoveJobForPick(int clientId, ConnectionStrings connectionStrings, string sNewNextRunDttm, int iScheduleId, int iTaskTypeId, ref string config, string sNextRunDttm)
        {
            if (!string.IsNullOrEmpty(sNewNextRunDttm))
            {
                MovePreodicJob(clientId, connectionStrings, sNewNextRunDttm, iScheduleId, iTaskTypeId, ref config, sNextRunDttm);
            }
            else
            {
                MoveOneTimeJob(clientId, connectionStrings, iScheduleId, iTaskTypeId, ref config, ref sNextRunDttm);
            }
        }

        private void MoveOneTimeJob(int clientId, ConnectionStrings connectionStrings, int iScheduleId, int iTaskTypeId, ref string config, ref string sNextRunDttm)
        {
            sNextRunDttm = Conversion.ToDbDateTime(Convert.ToDateTime(sNextRunDttm));
            int jobId = GetNextUID("TM_JOBS", connectionStrings);
            LogContext.PushProperty("JobId", jobId);

            if (IsDetailedStatusDisabled(iTaskTypeId, clientId) || IsPrintCheckBatch(iTaskTypeId, clientId, connectionStrings) || IsAutoMailMerge(iTaskTypeId, clientId, connectionStrings) || IsCurrencyExchange(iTaskTypeId, clientId, connectionStrings) || IsAutoCheckBatch(iTaskTypeId, clientId, connectionStrings) || IsClaimBalancing(iTaskTypeId, clientId, connectionStrings) || IsPackageImportTask(iTaskTypeId, clientId, connectionStrings) || IsAPIRedirection(iTaskTypeId, clientId, connectionStrings) || IsClaimDeletion(iTaskTypeId, clientId) || IsAPIRedirection(iTaskTypeId, clientId, connectionStrings) || IsDocumentSearch(iTaskTypeId, clientId, connectionStrings))
            {
                config = UpdateConfig(config, jobId);
            }

            string sSQL = "INSERT INTO TM_JOBS (JOB_ID,TASK_TYPE_ID,JOB_STATE_ID,START_DTTM,END_DTTM,TARGET_HOST,CONFIG,MESSAGE,JOB_NAME,OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID,IS_UX_JOB)";
            sSQL = $"{sSQL} SELECT {jobId},TASK_TYPE_ID,1,'{sNextRunDttm}',NULL,'{System.Environment.MachineName}','{config}',NULL,TASK_NAME,OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID,1 FROM TM_SCHEDULE WHERE SCHEDULE_ID={iScheduleId}";
            using DbConnection objConnection = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource);
            objConnection.Open();
            if (objConnection.ExecuteNonQuery(sSQL) == 1)
            {
                RemoveJob(iScheduleId, objConnection);
            }
            if (objConnection.State.Equals(ConnectionState.Open))
            {
                objConnection.Close();
            }
        }

        private void RemoveJob(int iScheduleId, DbConnection objConnection)
        {
            string sSQL = "DELETE FROM TM_SCHEDULE WHERE SCHEDULE_ID=" + iScheduleId;
            objConnection.ExecuteNonQuery(sSQL);
        }

        private void MovePreodicJob(int clientId, ConnectionStrings connectionStrings, string sNewNextRunDttm, int iScheduleId, int iTaskTypeId, ref string config, string sNextRunDttm)
        {
            string sSQL = $"UPDATE TM_SCHEDULE SET NEXT_RUN_DTTM='{sNewNextRunDttm}' WHERE SCHEDULE_ID={iScheduleId} AND NEXT_RUN_DTTM='{Conversion.ToDbDateTime(Convert.ToDateTime(sNextRunDttm))}'";
            using DbConnection objConnection = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource);
            objConnection.Open();
            if (objConnection.ExecuteNonQuery(sSQL) == 1)
            {
                sNextRunDttm = Conversion.ToDbDateTime(Convert.ToDateTime(sNextRunDttm));
                int jobId = GetNextUID("TM_JOBS", connectionStrings);

                if (IsDetailedStatusDisabled(iTaskTypeId, clientId) || IsPrintCheckBatch(iTaskTypeId, clientId, connectionStrings) || IsAutoMailMerge(iTaskTypeId, clientId, connectionStrings) || IsCurrencyExchange(iTaskTypeId, clientId, connectionStrings) || IsAutoCheckBatch(iTaskTypeId, clientId, connectionStrings) || IsClaimBalancing(iTaskTypeId, clientId, connectionStrings) || IsPackageImportTask(iTaskTypeId, clientId, connectionStrings) || IsAPIRedirection(iTaskTypeId, clientId, connectionStrings) || IsClaimDeletion(iTaskTypeId, clientId) || IsAPIRedirection(iTaskTypeId, clientId, connectionStrings) || IsDocumentSearch(iTaskTypeId, clientId, connectionStrings))
                {
                    config = UpdateConfig(config, jobId);
                }

                sSQL = "INSERT INTO TM_JOBS (JOB_ID,TASK_TYPE_ID,JOB_STATE_ID,START_DTTM,END_DTTM,TARGET_HOST,CONFIG,MESSAGE,JOB_NAME,OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID,IS_UX_JOB)";
                sSQL = $"{sSQL} SELECT {jobId},TASK_TYPE_ID,1,'{sNextRunDttm}',NULL,'{System.Environment.MachineName}','{config}',NULL,TASK_NAME,OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID,1 FROM TM_SCHEDULE WHERE SCHEDULE_ID={iScheduleId}";

                objConnection.ExecuteNonQuery(sSQL);
            }

            if (objConnection.State.Equals(ConnectionState.Open))
            {
                objConnection.Close();
            }
        }

        private void GetNextRunTime(int clientId, ConnectionStrings connectionStrings, string sNextRunDttm, ref string sNewNextRunDttm, string cronExpressionString, DateTime endDateTime)
        {
            CronExpression cronExpression = new CronExpression(cronExpressionString);
            bool isRecurringJob;
            string sTempDTTM = Conversion.GetOverRideDate(clientId, configuration, connectionStrings).ToShortDateString() + " " + Conversion.GetOverRideDate(clientId, configuration, connectionStrings).ToShortTimeString();

            DateTime nextDateTime = Convert.ToDateTime(sNextRunDttm);
            isRecurringJob = GetNextValidTime(ref nextDateTime, sTempDTTM, cronExpression) && endDateTime > Convert.ToDateTime(sTempDTTM) && endDateTime > nextDateTime;

            if (isRecurringJob)
            {
                sNewNextRunDttm = nextDateTime.ToString("yyyyMMddHHmmss");
            }
        }

        private bool GetNextValidTime(ref DateTime nextDateTime, string sTempDTTM, CronExpression cronExpression)
        {
            DateTime currentSystemDateTime = Convert.ToDateTime(sTempDTTM);
            try
            {
                if (nextDateTime <= currentSystemDateTime)
                {
                    nextDateTime = cronExpression.GetNextValidTimeAfter(currentSystemDateTime).Value.LocalDateTime;
                    GetNextValidTime(ref nextDateTime, sTempDTTM, cronExpression);
                }
                else
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        internal bool IsPrintCheckBatch(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME IN('PrintCheckBatch','PolicySystemUpdate','XybionMBR','ImportTools','ImportEOB','Digital360Meeting')";
            using DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsAutoCheckBatch(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'AutoCheckBatch'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsCurrencyExchange(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'CurrencyExchangeInterface'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        /// <summary>
        /// added for RMA-36251
        ///
        /// </summary>
        /// <param name="p_iTaskTypeId"></param>
        /// <param name="clientId"></param>
        /// <returns></returns>
        internal bool IsClaimBalancing(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'ClaimBalancing'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsAutoMailMerge(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'AutoMailMerge'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsPackageImportTask(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'ImportPackage'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsAPIRedirection(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'ToolsPageAPIRedirection'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsClaimDeletion(int p_iTaskTypeId, int clientId)
        {
            string sConnectionString = this.connectionStringsCollection[clientId].TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'ToolsPageAPIRedirection'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        internal bool IsDocumentSearch(int p_iTaskTypeId, int clientId, ConnectionStrings connectionStrings)
        {
            string sConnectionString = connectionStrings.TaskManagerDataSource;
            string sSQL = "SELECT 1 FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME = 'DocumentSearch'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        private bool CheckForSingleTon(int iTaskTypeId, out string sExeName, ConnectionStrings connectionStrings)
        {
            sExeName = string.Empty;
            string sSQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID =  " + iTaskTypeId.ToString();
            using DbConnection objConn = DbFactory.GetDbConnection(connectionStrings.TaskManagerDataSource);
            objConn.Open();

            XDocument xd = XDocument.Parse((objConn.ExecuteScalar(sSQL).ToString()));
            objConn.Close();
            XElement xe = xd.XPathSelectElement("//Task");
            if (xe != null && xe.Value != null && xe.Attribute("IsSingleTon") != null)
            {
                string sAttr = xe.Attribute("IsSingleTon").Value;
                if (Conversion.CastToType<bool>(sAttr, out bool bSuccess))
                {
                    sExeName = xe.Attribute("Name").Value;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private static void ExecuteUpdate(DbConnection objConn, ref int iErrRetryCount, ref int iRows, string sSQL)
        {
            try
            {
                iRows = objConn.ExecuteNonQuery(sSQL);
            }
            catch (Exception)
            {
                iErrRetryCount++;
                if (iErrRetryCount >= 5)
                {
                    objConn.Close();
                    throw;
                }
            }
        }

        private string UpdateConfig(string p_sConfig, int p_iJobId)
        {
            XElement objXElement = XElement.Parse(p_sConfig);

            var jobIdElement = objXElement.Descendants("arg").FirstOrDefault(x => x.Attribute("key").Value.Equals("jobid"));
            if (jobIdElement != null)
            {
                jobIdElement.Value = p_iJobId.ToString();
            }

            return objXElement.ToString();
        }

        internal bool IsDetailedStatusDisabled(int p_iTaskTypeId, int clientId)
        {
            string sConnectionString = connectionStringsCollection[clientId].TaskManagerDataSource;
            string sSQL = "SELECT DISABLE_DETAILED_STATUS FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId + " AND SYSTEM_MODULE_NAME <> 'ImportEOB' AND SYSTEM_MODULE_NAME <> 'ImportTools' AND SYSTEM_MODULE_NAME <> 'XybionMBR' AND SYSTEM_MODULE_NAME <> 'PrintCheckBatch' AND SYSTEM_MODULE_NAME <> 'PolicySystemUpdate'  AND SYSTEM_MODULE_NAME <> 'ImportPackage' AND SYSTEM_MODULE_NAME <> 'CurrencyExchangeInterface' AND SYSTEM_MODULE_NAME <> 'ToolsPageAPIRedirection' AND SYSTEM_MODULE_NAME <> 'DocumentSearch' AND SYSTEM_MODULE_NAME <> 'Digital360Meeting'";
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            return Conversion.ConvertObjToBool(objConn.ExecuteScalar(sSQL), clientId);
        }

        private Dictionary<string, string> GetArgs(XmlDocument p_objXML)
        {
            Dictionary<string, string> args = new Dictionary<string, string>();
            if (p_objXML == null)
                return args;

            XmlNodeList objArgs = p_objXML.SelectNodes("//Args//arg");
            if (objArgs != null)
            {
                foreach (XmlNode objArg in objArgs)
                {
                    string key = objArg.Attributes["key"]?.Value;
                    string value = objArg.Attributes["type"]?.Value == "password" || objArg.Attributes["type"]?.Value == "connectionstring" ?
                        RMCryptography.DecryptString(objArg.InnerText) : objArg.InnerText;
                    value = string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(objArg.Attributes["value"]?.Value) ? objArg.Attributes["value"]?.Value : value;
                    args.Add(key, value);
                }
            }

            return args;
        }

        private void SendEmailNotification(int sJobId, int p_jobStateId, int clientId)
        {
            string sFromName = string.Empty;
            string sDSNName = string.Empty;
            string sEmailIDFrom = string.Empty;
            UserLogin objuserLogin = null;
            string sConfig = string.Empty;
            string sConnectionString = connectionStringsCollection[clientId].TaskManagerDataSource;
            string sJobName = string.Empty;
            string sStartDate = string.Empty;

            Dictionary<int, string> objDicTMState = new Dictionary<int, string>();
            using (DbReader objReader = DbFactory.ExecuteReader(sConnectionString, "SELECT JOB_STATE_ID,JOB_STATE FROM TM_JOB_STATE"))
            {
                while (objReader.Read())
                {
                    objDicTMState.Add(Convert.ToInt16(objReader.GetValue("JOB_STATE_ID")), Convert.ToString(objReader.GetValue("JOB_STATE")));
                }
            }

            using (DbReader objReader = DbFactory.ExecuteReader(sConnectionString, "SELECT JOB_NAME,TM_USER,TM_DSN,START_DTTM , CONFIG FROM TM_JOBS WHERE IS_UX_JOB =1 AND JOB_ID =" + sJobId))
            {
                if (objReader.Read())
                {
                    sFromName = Convert.ToString(objReader.GetValue("TM_USER"));
                    sJobName = Convert.ToString(objReader.GetValue("JOB_NAME"));
                    sDSNName = Convert.ToString(objReader.GetValue("TM_DSN"));
                    sConfig = Convert.ToString(objReader.GetValue("CONFIG"));
                    objuserLogin = new UserLogin(sFromName, sDSNName, clientId, configuration, connectionStringsCollection[clientId]);
                    string startDttm = objReader.GetString("START_DTTM");
                    sStartDate = FormatStartDate(clientId, objuserLogin, sStartDate, startDttm);
                }
            }

            objuserLogin ??= new UserLogin(sFromName, sDSNName, clientId, configuration, connectionStringsCollection[clientId]);
            string sJobState = objDicTMState[p_jobStateId];
            string sConnectionStringSec = connectionStringsCollection[clientId].RMXSecurity;
            XmlDocument objTmpXmlDoc = new XmlDocument();
            objTmpXmlDoc.LoadXml(sConfig);
            bool bEmailSend = GetEmailSend(objTmpXmlDoc);
            bool bJobFilesSend = GetJobFileSend(objTmpXmlDoc);

            if (bEmailSend)
            {
                string sEmailTaskStatus = GetEmailTaskStatus(objTmpXmlDoc);
                string sEmailIdTo = GetEmailTo(objTmpXmlDoc);
                sEmailIDFrom = GetFromEmailId(sEmailIDFrom, sConnectionStringSec);
                ValidateEmailId(sEmailIDFrom, sEmailIdTo);
                string sEndDate = Conversion.GetDateTime(Conversion.GetOverRideDate(clientId, configuration, connectionStringsCollection[clientId]).ToString());
                string sLangCode = Convert.ToString(objuserLogin.objUser.NlsCode);
                sEndDate = $"{Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(sEndDate).ToShortDateString()), sLangCode, clientId, configuration, connectionStringsCollection[clientId])} {Conversion.GetUITime(Conversion.GetTime(Conversion.ToDate(sEndDate).ToShortTimeString()), sLangCode, clientId, configuration, connectionStringsCollection[clientId])}";
                if (sEmailTaskStatus == "1")
                {
                    Mailer objMail = new Mailer(clientId, connectionStringsCollection[clientId])
                    {
                        IsBodyHtml = true,
                        To = sEmailIdTo,
                        From = sEmailIDFrom,
                    };

                    if (checkStatusForError(p_jobStateId))
                    {
                        objMail.Subject = "Error occurred in : Job Name :" + sJobName + " , Status :" + sJobState + " , Datasource Name :" + sDSNName;
                        objMail.Body = "Error occurred while running the job. Please find the details below: <br/> Job State: " + sJobState + "<br/> Job Name: " + sJobName
                        + "<br/> Job Id: " + sJobId + "<br/> Job Start Date and Time: " + sStartDate + "<br/> Job End Date and Time: " + sEndDate + " <br/> Datasource Name: " + sDSNName + " <br/> Job Scheduled By: " + sFromName;
                    }
                    else
                    {
                        objMail.Subject = "Job Name :" + sJobName + " , Status :" + sJobState + " , Datasource Name :" + sDSNName;
                        objMail.Body = "Task manager Email Notification sent by Assure Claims<br/><br/> Job Name :" + sJobName + "<br/> Job Id: " + sJobId + "<br/> Status :" + sJobState + "<br/> Job Start Date and Time: " + sStartDate + "<br/> Job End Date and Time: " + sEndDate + " <br/> Datasource Name :" + sDSNName + " <br/> Job Scheduled By: " + sFromName;
                    }

                    AddAttachment(sJobId, sConnectionString, bJobFilesSend, objMail);
                    objMail.SendMail();
                }
                else
                {
                    if (checkStatusForError(p_jobStateId))
                    {
                        Mailer objMail = new Mailer(clientId, connectionStringsCollection[clientId])
                        {
                            IsBodyHtml = true,
                            To = sEmailIdTo,
                            From = sEmailIDFrom,
                            Subject = "Error occurred in : Job Name :" + sJobName + " , Status :" + sJobState + " , Datasource Name :" + sDSNName,
                            Body = "Error occurred while running the job. Please find the details below: <br/> Job State: " + sJobState + "<br/> Job Name: " + sJobName
                        + "<br/> Job Id: " + sJobId + "<br/> Job Start Date and Time: " + sStartDate + "<br/> Job End Date and Time: " + sEndDate + " <br/>  Datasource Name: " + sDSNName + " <br/> Job Scheduled By: " + sFromName
                        };

                        AddAttachment(sJobId, sConnectionString, bJobFilesSend, objMail);
                        objMail.SendMail();
                    }
                }
            }
        }

        private string FormatStartDate(int clientId, UserLogin objuserLogin, string sStartDate, string startDttm)
        {
            if (!string.IsNullOrEmpty(startDttm))
            {
                string sLangCode = Convert.ToString(objuserLogin.objUser.NlsCode);
                sStartDate = string.Format("{0} {1}", Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(startDttm).ToShortDateString()), sLangCode, clientId, configuration, connectionStringsCollection[clientId]), Conversion.GetUITime(Conversion.GetTime(Conversion.ToDate(startDttm).ToShortTimeString()), sLangCode, clientId, configuration, connectionStringsCollection[clientId]));
            }

            return sStartDate;
        }

        private static bool GetEmailSend(XmlDocument objTmpXmlDoc)
        {
            bool bEmailSend = false;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//EmailNotificationArgs//arg[@type='EmailSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                string sbEmailSend = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                bEmailSend = Conversion.ConvertStrToBool(sbEmailSend);
            }

            return bEmailSend;
        }

        private static bool GetDiaryNotification(XmlDocument objTmpXmlDoc)
        {
            bool bdiaryNotification = false;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//DiaryNotificationArgs//arg[@type='DiaryNotification']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                string diaryNotification = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                bdiaryNotification = Conversion.ConvertStrToBool(diaryNotification);
            }

            return bdiaryNotification;
        }

        private static bool GetJobFileSend(XmlDocument objTmpXmlDoc)
        {
            bool bJobFilesSend = false;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//EmailNotificationArgs//arg[@type='JobFilesSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                string sbJobFilesSend = objTmpArgElement.InnerText.Contains("-JFS") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                bJobFilesSend = Conversion.ConvertStrToBool(sbJobFilesSend);
            }

            return bJobFilesSend;
        }

        private static int GetDiaryNotificationStatus(XmlDocument objTmpXmlDoc)
        {
            int diaryNotificationStatus = 0;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//DiaryNotificationArgs//arg[@type='DiaryTaskStatus']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                string sDiaryNotificationStatus = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                diaryNotificationStatus = Convert.ToInt32(sDiaryNotificationStatus);
            }

            return diaryNotificationStatus;
        }

        private static string GetDiaryNotificationAssignedUser(XmlDocument objTmpXmlDoc)
        {
            string sAssignedUser = string.Empty;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//DiaryNotificationArgs//arg[@type='DiaryToAddr']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                sAssignedUser = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
            }

            return sAssignedUser;
        }

        private static string GetEmailTaskStatus(XmlDocument objTmpXmlDoc)
        {
            string sEmailTaskStatus = string.Empty;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//EmailNotificationArgs//arg[@type='EmailTaskStatus']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                sEmailTaskStatus = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
            }

            return sEmailTaskStatus;
        }

        private static string GetEmailTo(XmlDocument objTmpXmlDoc)
        {
            string sEmailIdTo = string.Empty;
            XmlElement objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//EmailNotificationArgs//arg[@type='EmailToAddr']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                sEmailIdTo = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
            }

            return sEmailIdTo;
        }

        readonly Predicate<int> checkStatusForError = (status) => status == 4 || status == 7 || status == 8;

        private static void AddAttachment(int sJobId, string sConnectionString, bool bJobFilesSend, Mailer objMail)
        {
            if (bJobFilesSend)
            {
                return;
            }

            using DbReader objReader = DbFactory.ExecuteReader(sConnectionString, "SELECT FILE_DATA, FILE_NAME FROM TM_JOBS_DOCUMENT WHERE JOB_ID = '" + sJobId + "'");
            string p_sFileName;
            string sFilePath = string.Empty;
            BinaryWriter binaryWrtr = null;
            byte[] bytes = null;
            if (objReader.Read())
            {
                bytes = objReader.GetAllBytes("FILE_DATA");
                p_sFileName = Conversion.ConvertObjToStr(objReader.GetValue("FILE_NAME"));
                if (bytes != null)
                {
                    sFilePath = Path.GetTempPath() + p_sFileName;
                }

                FileStream objFileStream = new FileStream(sFilePath, FileMode.Create);
                binaryWrtr = new BinaryWriter(objFileStream);
                binaryWrtr.Write(bytes);
                binaryWrtr.Close();
                objFileStream.Close();
                objMail.AddAttachment(sFilePath);
            }
        }

        private static void ValidateEmailId(string sEmailIDFrom, string sEmailIdTo)
        {
            if (string.IsNullOrEmpty(sEmailIDFrom) || string.IsNullOrEmpty(sEmailIdTo))
            {
                throw new InvalidOperationException();
            }
        }

        private static string GetFromEmailId(string sEmailIDFrom, string sConnectionStringSec)
        {
            using (DbReader objReader = DbFactory.ExecuteReader(sConnectionStringSec, "SELECT EMAIL_PROVIDER_PROTOCOL,ADMIN_EMAIL_ADDRESS,ADMIN_EMAIL_ADDR FROM SETTINGS"))
            {
                if (objReader.Read())
                {
                    sEmailIDFrom = Convert.ToString(objReader.GetValue("EMAIL_PROVIDER_PROTOCOL")).Equals((Mailer.EmailProviderProtocolTypes.API).ToString().ToLower()) ? Convert.ToString(objReader.GetValue("ADMIN_EMAIL_ADDRESS")) : Convert.ToString(objReader.GetValue("ADMIN_EMAIL_ADDR"));
                }
            }

            return sEmailIDFrom;
        }

        private void GenerateDiary(int p_iJobId, bool bArchiveJob, int clientId, ConnectionStrings connectionStrings, int p_iJobStateId)
        {
            ILogger jobLogger = new JobLogProvider(configuration, connectionStrings).GetJobLogger().GenerateJobLogger(p_iJobId);
            string sJobName = string.Empty;
            string sJobUserLoginName = string.Empty;
            string sJobDataSourceName = string.Empty;
            string sConfig = string.Empty;
            try
            {
                string sEntryNotes;
                string sConnectionString = connectionStringsCollection[clientId].TaskManagerDataSource;
                sEntryNotes = GetEntryNotes(bArchiveJob, p_iJobStateId);
                GetTaskDetails(p_iJobId, ref sJobName, ref sJobUserLoginName, ref sJobDataSourceName, sConnectionString);
                sConfig = GetTaskConfiguration(p_iJobId, sConfig, sConnectionString);

                if (!string.IsNullOrEmpty(sJobUserLoginName) && !string.IsNullOrEmpty(sJobDataSourceName))
                {
                    UserLogin objLogin = new UserLogin(sJobUserLoginName, sJobDataSourceName, clientId, configuration, connectionStringsCollection[clientId]);
                    bool diaryNotification = Conversion.ConvertStrToBool(this.GetParmNameValue("TM_DIR_NOTI", objLogin.objRiskmasterDatabase.ConnectionString, clientId).ToString());

                    XmlDocument objTmpXmlDoc = new XmlDocument();
                    objTmpXmlDoc.LoadXml(sConfig);
                    bool isDiaryNotify = GetDiaryNotification(objTmpXmlDoc);
                    int diaryNotificationStatus = GetDiaryNotificationStatus(objTmpXmlDoc);

                    if ((diaryNotification && isDiaryNotify))
                    {
                        if (diaryNotificationStatus.Equals(0) && !checkStatusForError(p_iJobStateId))
                        {
                            return;
                        }
                        CreateDiary(objTmpXmlDoc, sJobDataSourceName, clientId, sJobName, sEntryNotes, p_iJobId, sJobUserLoginName);
                    }
                }
                else
                {
                    throw new RMAppException(Globalization.GetString("Riskmaster.Service.TaskManagement.GenerateDiary.JobUserUndefined", clientId));
                }
            }
            catch (Exception ex)
            {
                jobLogger.LogError(ex.Message);
            }
        }

        private void CreateDiary(XmlDocument objTmpXmlDoc, string sJobDataSourceName, int clientId, string sJobName, string sEntryNotes, int p_iJobId, string sJobUserLoginName)
        {
            string[] users;
            UserLogin objLogin;
            string assignedUser = GetDiaryNotificationAssignedUser(objTmpXmlDoc);
            if (!string.IsNullOrEmpty(assignedUser))
            {
                users = assignedUser.Split(',');
                foreach (string user in users) 
                {
                    objLogin = new UserLogin(user, sJobDataSourceName, clientId, configuration, connectionStringsCollection[clientId]);
                    string sUsrMgrLoginName = objLogin.objUser.GetManagerLoginName(objLogin.objUser.ManagerId, objLogin.DatabaseId);
                    DataModelFactory objDMF = new DataModelFactory(objLogin, clientId);
                    WpaDiaryEntry objWPADiary = (WpaDiaryEntry)objDMF.GetDataModelObject("WpaDiaryEntry", false);
                    objWPADiary.EntryId = 0;
                    objWPADiary.EntryName = sJobName;
                    objWPADiary.EntryNotes = sEntryNotes;
                    objWPADiary.CreateDate = Conversion.ToDbDateTime(Conversion.GetOverRideDate(clientId, configuration, connectionStringsCollection[clientId]));
                    objWPADiary.CompleteTime = Conversion.ToDbTime(DateTime.Now);
                    objWPADiary.CompleteDate = Conversion.ToDbDate(Conversion.GetOverRideDate(clientId, configuration, connectionStringsCollection[clientId]));
                    objWPADiary.AttachRecordid = p_iJobId;
                    objWPADiary.AttachTable = "TM_JOB_LOG";
                    objWPADiary.AssignedUser = user;
                    objWPADiary.AssigningUser = sJobUserLoginName;
                    objWPADiary.StatusOpen = true;
                    objWPADiary.Priority = 1;
                    objWPADiary.Save();
                    if (sUsrMgrLoginName != "")
                    {
                        objWPADiary.EntryId = 0;
                        objWPADiary.AssignedUser = sUsrMgrLoginName;
                        objWPADiary.Save();
                    }

                }
            }

        }

        private static string GetTaskConfiguration(int p_iJobId, string sConfig, string sConnectionString)
        {
            using (DbReader objReader = DbFactory.ExecuteReader(sConnectionString, "SELECT CONFIG FROM TM_JOBS WHERE IS_UX_JOB =1 AND JOB_ID =" + p_iJobId))
            {
                if (objReader.Read())
                {
                    sConfig = Convert.ToString(objReader.GetValue("CONFIG"));
                }
            }

            return sConfig;
        }

        private int GetParmNameValue(string parmName, string connectionString, int clientId)
        {
            int value = default;
            using DbReader objReader = DbFactory.ExecuteReader(connectionString, $"select STR_PARM_VALUE from PARMS_NAME_VALUE where PARM_NAME ='{parmName}'");
            if (objReader.Read())
            {
                value = Conversion.ConvertObjToInt(objReader.GetValue("STR_PARM_VALUE"), clientId);
            }

            return value;
        }

        private static void GetTaskDetails(int p_iJobId, ref string sJobName, ref string sJobUserLoginName, ref string sJobDataSourceName, string sConnectionString)
        {
            using DbConnection objConn = DbFactory.GetDbConnection(sConnectionString);
            objConn.Open();
            DbReader objReader = objConn.ExecuteReader("SELECT JOB_NAME,TM_USER,TM_DSN FROM TM_JOBS WHERE IS_UX_JOB=1 AND JOB_ID = " + p_iJobId);
            if (objReader.Read())
            {
                sJobUserLoginName = Convert.ToString(objReader.GetValue("TM_USER"));
                sJobDataSourceName = Convert.ToString(objReader.GetString("TM_DSN"));
                sJobName = Convert.ToString(objReader.GetString("JOB_NAME"));
            }
        }

        private string GetEntryNotes(bool bArchiveJob, int p_iJobStateId)
        {
            string sEntryNotes;
            if (p_iJobStateId.Equals(3))
            {
                sEntryNotes = "Task Completed Successfully.";
            }
            else
            {
                sEntryNotes = bArchiveJob ?
                    "Error occured while executing the task. (Click on the attached record to view details) " : "Some hardware failure occured while executing the task. Task has been rescheduled.";
            }

            return sEntryNotes;
        }
    }
}