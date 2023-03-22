namespace Claims.Scheduler.HistoryTrackingScheduler
{
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Scheduler.HistoryTrackingScheduler.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;

    public class HistoryTrackingScheduler
    {
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStrings;
        private string strAdminDBUId;
        private string strAdminDBPWD;
        private readonly AppGlobal global;
        private readonly HistoryTrackingManager htManager;
        public HistoryTrackingScheduler(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
        {
            //// args = new string[7];
            //// args[0] = "-dsCloudClient1";
            //// args[1] = "-rucsc";
            //// args[2] = "-rpaa033d71749e5f2a";
            //// args[3] = "-ausa";
            //// args[4] = "-aprisk@123";
            //// args[5] = "-st1";
            //// args[6] = "-ci1";
            global = new AppGlobal();
            this.configKeys = configuration;
            this.connectionStrings = connectionStrings;
            this.InputData(parms, configuration, connectionStrings, logger);
            this.htManager = new HistoryTrackingManager(this.global);
        }

        private void InputData(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
        {
            if (parms != null && parms.Count > 0)
            {
                this.global.IsError = false;
                this.global.ClientId = Convert.ToInt32(parms["clientid"]);
                this.global.DSN = parms["datasource"];
                this.global.User = parms["loginname"];
                this.global.Password = parms["password"];
                this.global.SubTaskValue = parms["subtasktype"];
                this.global.CDCAdminUID = parms["adminlogin"];
                this.global.CDCAdminPwd = parms["adminpassword"];
                this.global.JobId = Convert.ToInt32(parms["jobid"]);
                this.global.ConfigJson = configuration;
                this.global.ConnectionStrings = connectionStrings;
                this.global.Logger = logger;
                this.global.UserLogin = new UserLogin(this.global.User, this.global.DSN, this.global.ClientId, this.configKeys, this.connectionStrings);
                if (string.IsNullOrEmpty(connectionStrings.HistoryDataSource))
                {
                    this.global.LogMessage("Missing history tracking connection.", Mode.Error);
                }
            }
        }

        public string Execute()
        {
            this.global.UserLogin = new UserLogin(this.global.User, this.global.DSN, this.global.ClientId, this.configKeys, this.connectionStrings);//Add clientId by kuladeep for Cloud Jira-1124
            try
            {
                if (this.global.UserLogin.DatabaseId <= 0)
                {
                    throw new RMAppException(global.GlobalString("Claims.Scheduler.HistoryTracking.AuthentiCationFailureMsg"));
                }
                else
                {
                    SetupDbParameters();
                }

                ProcessTask();

                Common.FinishCDCProcess(this.global);

                if (this.global.IsError)
                {
                    this.global.Log("Claims.Scheduler.HistoryTracking.CDCManagerProcessAborted", Mode.Error);
                }
            }
            catch (Exception exc)
            {
                FormatAndDisplayExcMsg(exc.Message);
                throw;
            }

            return String.Empty;
        }

        private void SetupDbParameters()
        {
            this.global.ClaimsDBConnstring = this.global.UserLogin.objRiskmasterDatabase.ConnectionString;
            this.global.DatabaseType = this.global.UserLogin.objRiskmasterDatabase.DbType;
            Common.GetDatabaseNameAndID(global);

            if (!string.IsNullOrEmpty(this.global.CDCAdminUID) && !string.IsNullOrEmpty(this.global.CDCAdminPwd))
            {
                Common.CreateAdminConnStr(this.global);
            }
            else
            {
                this.global.ClaimsAdminConnstring = this.global.ClaimsDBConnstring;
                Common.GetUIdPwdFromConString(this.global.ClaimsAdminConnstring, ref strAdminDBUId, ref strAdminDBPWD, global);
                this.global.CDCAdminUID = strAdminDBUId;
                this.global.CDCAdminPwd = strAdminDBPWD;

            }

            SetDbo();
        }

        private void SetDbo()
        {
            switch (global.DatabaseType)
            {
                case Db.eDatabaseType.DBMS_IS_SQLSRVR:
                    Common.SetRMDBO(global);
                    break;
                default:
                    global.DBOUserId = global.UserLogin.objRiskmasterDatabase.RMUserId;
                    break;
            }
        }

        private void ProcessTask()
        {
            if (this.global.SubTaskValue == "REBUILD")
            {
                this.htManager.RebuildHistoryTracking();
            }

            if (this.global.SubTaskValue == "SETUPANDPOPULATEDATA" || this.global.SubTaskValue == "1")
            {
                this.htManager.PopulateAuditTables();
                this.htManager.ProcessCDCSetup();
            }

            if (this.global.SubTaskValue == "PURGEDATA" || this.global.SubTaskValue == "2")
            {
                this.htManager.PurgeDataFromAuditTables();
            }

            if (this.global.SubTaskValue == "SETUPPOPULATEANDPURGE" || this.global.SubTaskValue == "3" || this.global.SubTaskValue == "")
            {
                this.htManager.PopulateAuditTables();
                this.htManager.ProcessCDCSetup();
                this.htManager.PurgeDataFromAuditTables();
            }
        }

        /// <summary>
        /// Format Exception Message returned from Stored Procedure.
        /// </summary>
        /// <param name="smsg">Exception Message</param>
        private void FormatAndDisplayExcMsg(string smsg)
        {
            string[] sMsgArray = smsg.Split('\n');

            int iLengthofArray = sMsgArray.Length;
            for (int i = 0; i < iLengthofArray; i++)
            {
                this.global.Logger.LogError(sMsgArray[i].Replace("'", "").Replace("-", " "));
            }
        }
    }
}
