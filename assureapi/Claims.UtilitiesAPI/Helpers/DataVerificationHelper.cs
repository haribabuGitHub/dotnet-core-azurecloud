namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using Claims.Application.RMUtilities;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Interfaces;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// DataVerificationHelper class.
    /// </summary>
    public class DataVerificationHelper : IDataVerificationHelper
    {
        /// <summary>
        /// IHttpContextAccessor.
        /// </summary>
        private IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// IHttpContextAccessor.
        /// </summary>
        private LinkGenerator linkGenerator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataVerificationHelper"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <param name="generator">LinkGenerator.</param>
        public DataVerificationHelper(IHttpContextAccessor httpContextAccessor, LinkGenerator generator)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.linkGenerator = generator;
        }

        /// <inheritdoc/>
        public ImportToolList GetErroredRecords(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, string importType, int? jobid)
        {
            List<ImportTool> records = null;
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);
            MongoDbHelper<ImportTool> mongoDb = new MongoDbHelper<ImportTool>(sysSettings.ImportToolStagingConnectionStr, sysSettings.ImportToolStagingDatabase);
            if (jobid > 0 && jobid != null)
            {
                records = mongoDb.GetRecords(importType, x => (!x.IsValidObject || x.ImportError) && !x.RecordImported && x.IsValidating && !x.ValidationDone && x.JobId == jobid);
            }
            else
            {
                records = mongoDb.GetRecords(importType, x => (!x.IsValidObject || x.ImportError) && !x.RecordImported && x.IsValidating && !x.ValidationDone);
            }

            ImportToolList importToolList = new ImportToolList();
            importToolList.Embedded.Records = records;
            importToolList.Embedded.Options.Links = this.GenerateLinks(configKeys);

            return importToolList;
        }

        /// <inheritdoc/>
        public bool UpdateRecords(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, List<ImportTool> records)
        {
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);
            MongoDbHelper<ImportTool> mongoDb = new MongoDbHelper<ImportTool>(sysSettings.ImportToolStagingConnectionStr, sysSettings.ImportToolStagingDatabase);
            int optionsetId = 0;

            records.ForEach(record =>
            {
                if (optionsetId == 0)
                {
                    optionsetId = record.Optionset.OptionsetId;
                }

                record.IsValidObject = record.RecordImported = record.ImportError = record.IsValidating = record.ValidationDone = record.IsImporting = record.ImportWarning = false;
                record.Revalidate = true;
                record.JobId = 0;
                record.Errors?.Clear();
                var status = mongoDb.UpdateRecord(record.ImportType, x => x.Id == record.Id, record);
            });

            if (optionsetId > 0)
            {
                this.CreateTMEntry(userLogin, configKeys, connectionStrings, optionsetId);
            }

            return true;
        }

        /// <inheritdoc/>
        public long DeleteRecord(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, string importType, string record, int jobid)
        {
            SysSettings sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);
            MongoDbHelper<ImportTool> mongoDb = new MongoDbHelper<ImportTool>(sysSettings.ImportToolStagingConnectionStr, sysSettings.ImportToolStagingDatabase);
            long deleteCount = 0;

            if (jobid > 0)
            {
                deleteCount = mongoDb.DeleteRecords(importType, x => x.JobId == jobid);
            }
            else
            {
                deleteCount = mongoDb.DeleteRecords(importType, x => x.Id == record);
            }

            return deleteCount;
        }

        #region Private methods
        private void CreateTMEntry(UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStrings, int iOptionsetId)
        {
            TaskManager objTaskManager = null;
            ScheduleDetails objSchedule;
            SysSettings sysSettings = null;
            string sModule = string.Empty;
            string sReportType = string.Empty;
            try
            {
                objTaskManager = new TaskManager(userLogin.ClientId, configKeys, connectionStrings);
                sysSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStrings);
                int iTypeId = 0;
                objSchedule = new ScheduleDetails();
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 1;

                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE LOWER(SYSTEM_MODULE_NAME)  = 'importtools' ";

                using (DbReader objRdr = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, sSql))
                {
                    if (objRdr.Read())
                    {
                        int.TryParse(objRdr[0].ToString(), out iTypeId);
                    }
                    else
                    {
                        throw new Exception("TM Task Id not found");
                    }
                }

                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = string.Empty;
                objSchedule.FinalRunDTTM = string.Empty;
                objSchedule.TaskName = "ImportTools";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;

                string config = $"<Task Name=\"ImportTools\" cmdline=\"yes\">" +
                    $"<Path>ImportTools.exe</Path>" +
                    $"<Args>" +
                    $"<arg>false</arg>" +
                    $"<arg>true</arg>" +
                    $"<arg>{userLogin.objRiskmasterDatabase.DataSourceName}</arg>" +
                    $"<arg>{userLogin.LoginName}</arg>" +
                    $"<arg>{userLogin.Password}</arg>" +
                    $"<arg>{(userLogin.ClientId > 0 ? RMCryptography.EncryptString(Convert.ToString(userLogin.ClientId)) : Convert.ToString(userLogin.ClientId))}</arg>" +
                    $"<arg>{sysSettings.ImportToolSharedLocation}</arg>" +
                    $"<arg>{this.GetImportToolFileLocation(sysSettings)}</arg>" +
                    $"<arg type=\"AutoMerge\">-j jobid</arg>" +
                    $"<arg>{sysSettings.ImportToolStagingConnectionStr}</arg>" +
                    $"<arg>{sysSettings.ImportToolStagingDatabase}</arg>" +
                    $"<arg>{iOptionsetId}</arg>" +
                    $"</Args>" +
                    $"</Task>";

                objSchedule.Config = config;

                #region Duplicacy check

                int iAlreadyScheduledCount = 0;
                Regex regex = new Regex(@"^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$", RegexOptions.IgnoreCase);
                if (regex.Match(connectionStrings.TaskManagerDataSource).Success)
                {
                    //for Oracle db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('" + objSchedule.Config + "'))";
                }
                else
                {
                    //for sql serevr db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('" + objSchedule.Config + "')";
                }

                using (DbReader objRdr = DbFactory.ExecuteReader(connectionStrings.TaskManagerDataSource, sSql))
                {
                    if (objRdr.Read())
                    {
                        int.TryParse(objRdr[0].ToString(), out iAlreadyScheduledCount);
                    }
                }

                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return;
                }

                #endregion


                //#region Offline Hours check

                //string sOfflineHoursStart;
                //bool bSuccess = false;
                //DateTime dtOfflineHoursStart;
                //sOfflineHoursStart = RMConfigurationManager.GetAppSetting(this.configKeys, "ExecSummaryOfflineHours", this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId);

                //bSuccess = DateTime.TryParse(sOfflineHoursStart, out dtOfflineHoursStart);
                //if (bSuccess)
                //{
                //    //when the Offline Hours are defined
                //    objSchedule.TimeToRun = Conversion.GetTime(dtOfflineHoursStart.ToString());
                //    objSchedule.NextRunDTTM = Conversion.ToDbDateTime(dtOfflineHoursStart);
                //}
                //else
                //{
                //when the Offline Hours are Not defined. 25 sec are added to curretn DT and the task is scheduled to it.
                objSchedule.TimeToRun = Conversion.GetTime(DateTime.Now.TimeOfDay.Add(new TimeSpan(25000)).ToString());
                objSchedule.NextRunDTTM = Conversion.ToDbDateTime(DateTime.Now);
                //}

                objSchedule.DayOfMonth = 0;

                //#endregion

                objTaskManager.SaveSettings(objSchedule);

            }
            catch (Exception e)
            {
                throw new Exception("CheckThresHoldLimit Exception", e.InnerException);
            }
        }

        private string GetImportToolFileLocation(SysSettings sysSettings)
        {
            if (sysSettings.ImportToolFileLocSelection.Equals("SFTP", StringComparison.InvariantCultureIgnoreCase))
            {
                return sysSettings.ImportToolServer + "--" + sysSettings.ImportToolUserId + "--" + sysSettings.ImportToolPassword + "--" + sysSettings.ImportToolFolder;
            }

            return sysSettings.ImportToolSharedLocation;
        }

        private List<Link> GenerateLinks(IConfiguration configKeys)
        {
            bool isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
            var updateurl = this.linkGenerator.GetUriByRouteValues(this.httpContextAccessor.HttpContext, "Update_ImportToolErroredRecords", null);
            var deleteurl = this.linkGenerator.GetUriByRouteValues(this.httpContextAccessor.HttpContext, "Delete_ImportToolErroredRecords", null);

            List<Link> lstLink = new List<Link>();
            lstLink.Add(new Link()
            {
                Href = CommonFunctions.FormatHref(updateurl, configKeys, isHttps),
                Method = "POST",
                Rel = "SAVE",
            });

            lstLink.Add(new Link()
            {
                Href = CommonFunctions.FormatHref(deleteurl, configKeys, isHttps),
                Method = "DELETE",
                Rel = "DELETE",
            });

            return lstLink;
        }

        #endregion
    }
}
