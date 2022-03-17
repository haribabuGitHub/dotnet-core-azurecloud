namespace Claims.Scheduler.BESScheduler
{
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;

    /// <summary>
    /// BES Scheduler.
    /// </summary>
#pragma warning disable S101 // Types should be named in PascalCase
    public class BESScheduler
#pragma warning restore S101 // Types should be named in PascalCase
    {
        string m_sDataSource = string.Empty;
        string m_sLoginName = string.Empty;
        string m_sAdminUserName = string.Empty;
        string m_sAdminPassword = string.Empty;
        string m_sDbConnstring = string.Empty;
        string m_sDbConnstringGlobal = string.Empty;
        string m_sAdminDbConnstring = string.Empty;
        string m_sDSNID = string.Empty;
        string m_sDBOUserId = string.Empty;
        string m_sDefaultTableSpaceForOracle = string.Empty;
        string m_sTempTableSpaceForOracle = string.Empty;
        int m_iBES;
        int m_iDeffered;
        int m_iConfRec;
        int m_iClientId = 0;
        bool m_bCheckvalue = true;
        DbConnection m_objDbConnection = null;
        DbConnection m_objDbConnectionGlobal = null;
        DbConnection m_objSecDbConnection = null;
        DbCommand m_objCmd = null;
        eDatabaseType m_sDatabaseType = 0;
        private readonly Dictionary<string, string> parms;
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly Microsoft.Extensions.Logging.ILogger jobLogger;
        int languageCode = 1033;

        public BESScheduler(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger logger)
        {
            this.parms = parms;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStrings;
            this.jobLogger = logger;
        }
        public string Execute()
        {
            GetParameters();
            UserLogin oUserLogin;
            if (this.parms.Count > 0)
            {
                oUserLogin = new UserLogin(m_sLoginName, m_sDataSource, m_iClientId, configKeys, connectionStringKeys);
                if (oUserLogin.DatabaseId <= 0)
                {
                    throw new RMAppException("Authentication failure.");
                }
                languageCode = oUserLogin.objUser.NlsCode;
                Initalize(oUserLogin);
                //creating connection string using admin userid and password.
                if (!string.IsNullOrEmpty(m_sAdminUserName) && !string.IsNullOrEmpty(m_sAdminPassword))
                {
                    SetAdminParams(m_sAdminUserName, m_sAdminPassword);
                }
                else
                {
                    m_sAdminDbConnstring = m_sDbConnstring;
                }
            }

            OpenAdminDbConnection();

            if (m_bCheckvalue)
            {
                SetBesConfAndDeffFlag();
            }

            GetBesConfAndDeffFlag(Conversion.CastToType<int>(m_sDSNID, out _), ref m_iBES, ref m_iDeffered, ref m_iConfRec);
            ProcessBESGroups();
            jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.ProcessCompleted", this.m_iClientId, languageCode.ToString()));
            return "success";
        }

        private string GetBaseConnectionString(string strConnectionString)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";

            //Get the Match for the string
            Match regExMatch = Regex.Match(strConnectionString, strRegExpr, RegexOptions.IgnoreCase);

            //Get the matching value for the specified group name
            string strMatchValue = regExMatch.Groups[GROUP_NAME].Value;

            return strMatchValue;
        }

        /// <summary>
        /// Starting Point of calling of stored Procedure on the 
        /// basis of OrgSecflag and DefBesFlag
        /// </summary>
        private void ProcessBESGroups()
        {
            if (m_iBES == -1 && m_iDeffered == 0)
            {
                if (m_bCheckvalue)
                {
                    ProcessBESCleanUP();
                }

                ProcessBESGroupsFirstTime();
            }
            else if (m_iBES == -1 && m_iDeffered == -1)//it will run during add/edit group
            {
                ProcessBESGroupOnAddEdit();
            }
            else if (m_iBES == 0 && m_iDeffered == 0)//it will run during disable BES
            {
                ProcessDisableBes(true);
            }
            else if (m_iBES == 0 && m_iDeffered == -1)//client is new and running first time
            {
                ProceeNewBESSetUp();
            }

            ProcessDeletedGroups();
        }

        /// <summary>
        /// Build Existing BES Groups in RMX R6  
        /// </summary>
        private void ProcessBESGroupsFirstTime()
        {
            RebuildFirstTime();
            string sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG = -1 WHERE SUPER_GROUP_ID IN (SELECT GROUP_ID FROM ORG_SECURITY WHERE GROUP_MAP.SUPER_GROUP_ID = ORG_SECURITY.GROUP_ID" +
        " AND ORG_SECURITY.GROUP_ENTITIES NOT LIKE '%<ALL>%') AND DELETED_FLAG=0 ";
            RunSql(sSQL, m_objDbConnectionGlobal);
            sSQL = "UPDATE ORG_SECURITY SET UPDATED_FLAG=-1 WHERE GROUP_ENTITIES NOT LIKE '%<ALL>%' AND DELETED_FLAG=0";
            RunSql(sSQL, m_objDbConnectionGlobal);
            CallUSP();
        }

        /// <summary>
        /// Process BES CleanUp Changed by ProcessBESCleanUP
        /// </summary>
        private void ProcessBESCleanUP()
        {
            DbReader objDbReader = null;

            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL;
                string serr_msg;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    sSQL = "SELECT COUNT(*) FROM ALL_OBJECTS WHERE OBJECT_TYPE='SYNONYM' AND OWNER = 'PUBLIC' AND (OBJECT_NAME='ACCOUNT' OR OBJECT_NAME='FUNDS_AUTO' OR OBJECT_NAME='ORG_HIERARCHY' OR OBJECT_NAME='WPA_DIARY_LOG')";
                    using (objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL))
                    {
                        if (objDbReader != null)
                        {
                            while (objDbReader.Read())
                            {
                                int iCount = objDbReader.GetInt32(0);
                                if (iCount > 0)
                                {
                                    m_bCheckvalue = false;
                                    serr_msg = Globalization.GetString("Claims.Scheduler.BesScheduler.BesIsAlreadyOn", this.m_iClientId);
                                    jobLogger.LogError(serr_msg);
                                    throw new RMAppException(serr_msg);
                                }
                            }
                        }
                    }
                }
                else
                {
                    sSQL = "USP_CLEANUP_BES";
                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParamout = null;

                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                    jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CleanUpBes", this.m_iClientId, languageCode.ToString()));
                    m_objCmd.ExecuteNonQuery();
                    serr_msg = objParamout.Value.ToString();

                    if (!string.IsNullOrEmpty(serr_msg))
                    {
                        throw new RMAppException(serr_msg);
                    }
                    jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CleanUpBesSuccessfull", this.m_iClientId, languageCode.ToString()));
                }
            }
            finally
            {
                if (m_objCmd != null)
                    m_objCmd = null;
            }

        }

        /// <summary>
        /// Process BES groups on Edit of existing group or Add new groups  
        /// </summary>
        private void ProcessBESGroupOnAddEdit()
        {
            CallUSP();
        }

        /// <summary>
        /// Disable BES set up
        /// </summary>
        /// <param name="bDropTriggers"> True : if Full Disable</param>
        private void ProcessDisableBes(bool bDropTriggers)
        {
            StringBuilder sGroupIds = null;
            bool bDelete = false;

            //sSQL = "SELECT * FROM ORG_SECURITY WHERE GROUP_ID > 0 AND DELETED_FLAG =-1 AND GROUP_ENTITIES NOT LIKE '%<ALL>%'"; //pmittal5
            string sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE GROUP_ID > 0 AND DELETED_FLAG =-1";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL))
            {
                if (objDbReader != null)
                {
                    sGroupIds = new StringBuilder();
                    sGroupIds.Append("(");
                    while (objDbReader.Read())
                    {
                        int iGroupId = objDbReader.GetInt32("GROUP_ID");
                        string sUserNameNew = FormatBESUserName(Conversion.CastToType<int>(m_sDSNID, out _), iGroupId);
                        USP_DisableBes(sUserNameNew, "");
                        sGroupIds.Append(iGroupId);
                        sGroupIds.Append(",");
                        bDelete = true;
                    }

                    sGroupIds.Remove(sGroupIds.Length - 1, 1);
                    sGroupIds.Append(")");
                }

            }

            if (bDelete)
            {
                //sSQL = "DELETE FROM ORG_SECURITY WHERE GROUP_ID IN " + sGroupIds;  //pmittal5
                sSQL = "DELETE FROM GROUP_MAP WHERE GROUP_ID IN " + sGroupIds;
                RunSql(sSQL, m_objDbConnectionGlobal);
                if (bDropTriggers)
                {//Delete all the remaining groups
                    sSQL = "DELETE FROM ORG_SECURITY ";
                    RunSql(sSQL, m_objDbConnectionGlobal);
                    sSQL = "DELETE FROM GROUP_MAP "; //pmittal5
                    RunSql(sSQL, m_objDbConnectionGlobal);
                    USP_DropTriggers();
                }
            }
        }

        /// <summary>
        /// Process BES groups in case of new BES setup
        /// </summary>
        private void ProceeNewBESSetUp()
        {
            CallUSP();
        }

        /// <summary>
        /// Process groups which have been deleted from UI.
        /// </summary>
        private void ProcessDeletedGroups()
        {
            int iResult = 0;
            int iDeletedGroupId = 0;

            GetDeletedGroup(ref iResult, ref iDeletedGroupId);

            if (iResult == -1 && (!(m_iBES == 0 && m_iDeffered == 0)))
            {
                ProcessDisableBes(false);

            }
        }

        /// <summary>
        /// Rebuild UserID, Password for all the BES group in new format 
        /// using old metadata
        /// </summary>
        private void RebuildFirstTime()
        {
            int iGroup_ID;
            string BES_COMPLEX_PASSWORD = "R1$km@5ter";
            string sSQL = "SELECT GROUP_MAP.GROUP_ID FROM GROUP_MAP,ORG_SECURITY WHERE GROUP_MAP.SUPER_GROUP_ID = ORG_SECURITY.GROUP_ID" +
                    " AND ORG_SECURITY.GROUP_ENTITIES NOT LIKE '%<ALL>%' AND GROUP_MAP.DELETED_FLAG=0";
            using DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL);
            if (objDbReader != null)
            {
                while (objDbReader.Read())
                {
                    iGroup_ID = objDbReader.GetInt32("GROUP_ID");
                    string sUID = FormatBESUserName(Conversion.CastToType<int>(m_sDSNID, out _), iGroup_ID);
                    sSQL = "UPDATE ENTITY_MAP_USER SET USER_NAME='" + sUID + "' WHERE GROUP_ID=" + iGroup_ID;
                    RunSql(sSQL, m_objDbConnectionGlobal);
                    string sPassword = m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR
                        ? RMCryptography.EncryptString(BES_COMPLEX_PASSWORD + string.Format("{0:00000}", iGroup_ID))
                        : RMCryptography.EncryptString(sUID);
                    sUID = RMCryptography.EncryptString(sUID);
                    sSQL = "UPDATE USER_ORGSEC SET DB_UID='" + sUID + "', DB_PWD='" + sPassword + "' WHERE GROUP_ID=" + iGroup_ID + " AND DSN_ID=" + m_sDSNID;
                    RunSql(sSQL, m_objSecDbConnection);
                    if ((m_iBES == -1 && m_iDeffered == -1) && (m_bCheckvalue))
                    {
                        sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG = -1 WHERE SUPER_GROUP_ID IN (SELECT GROUP_ID FROM ORG_SECURITY WHERE GROUP_MAP.SUPER_GROUP_ID = ORG_SECURITY.GROUP_ID" +
                                " AND ORG_SECURITY.GROUP_ENTITIES NOT LIKE '%<ALL>%') AND DELETED_FLAG=0 ";
                        RunSql(sSQL, m_objDbConnectionGlobal);
                        sSQL = "UPDATE ORG_SECURITY SET UPDATED_FLAG=-1 WHERE GROUP_ENTITIES NOT LIKE '%<ALL>%' AND DELETED_FLAG=0";
                        RunSql(sSQL, m_objDbConnectionGlobal);
                    }
                }
            }
        }

        /// <summary>
        /// Call all the User Stored Procedure.
        /// </summary>
        private void CallUSP()
        {
            string sSQL;
            if ((m_iBES == 0 && m_iDeffered == -1) || (m_iBES == -1 && m_iDeffered == 0)) //call stored proc in case of already enabled BES and exe is running first time   or BES is getting enabled firs time.
            {
                if (m_bCheckvalue)
                {
                    RebuilAllGroups();
                }
                USP_EnableBES();
                USP_CreateTriggers();
                USP_CreateBesRole();
                sSQL = "UPDATE DATA_SOURCE_TABLE SET ORGSEC_FLAG = -1, DEF_BES_FLAG = -1 WHERE DSNID = " + m_sDSNID;
                RunSql(sSQL, m_objSecDbConnection);
                USP_BuildEntityMapBes();
            }
            else if (m_iBES == -1)//Call BuilEntityMap store proc in case of new/edit group
            {
                UpdateDeletedGroup();
                RebuilAllGroups();
                USP_CreateBesRole();
                USP_BuildEntityMapBes();
            }
        }

        private void UpdateDeletedGroup()
        {
            int iResult = 0;
            int iDeletedGroupId = 0;

            GetDeletedGroup(ref iResult, ref iDeletedGroupId);
            if (iResult == -1)
            {
                string sSQL = "SELECT COUNT(GROUP_ID) FROM GROUP_MAP WHERE SUPER_GROUP_ID NOT IN (SELECT GROUP_ID FROM ORG_SECURITY WHERE GROUP_ENTITIES LIKE '%<ALL>%') " +
                    " AND UPDATED_FLAG =-1 AND DELETED_FLAG=0";
                using DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL);
                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        m_bCheckvalue = objDbReader.GetInt32(0) > 0;
                    }
                }
            }

            if (m_bCheckvalue)
            {
                string sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG = -1 WHERE SUPER_GROUP_ID NOT IN (SELECT GROUP_ID FROM ORG_SECURITY WHERE GROUP_ENTITIES LIKE '%<ALL>%') " +
                       " AND DELETED_FLAG=0";
                RunSql(sSQL, m_objDbConnectionGlobal);
            }
        }

        /// <summary>
        /// Create database User name for BES groups.        
        /// </summary>
        /// <param name="iDSNId"> DSN ID in Data_Source_Table</param>
        /// <param name="iGroupID">Group Id of BES group</param>
        /// <returns>New Database User Name</returns>
        private string FormatBESUserName(int iDSNId, int iGroupID)
        {
            int iDbId = GetDatabaseID();
            string sUserName = "BES" + string.Format("{0:0000}", iDbId) + string.Format("{0:0000}", iDSNId) + string.Format("{0:00000}", iGroupID);
            return sUserName;
        }

        /// <summary>
        /// Get group Id which has to be deleted.
        /// </summary>
        /// <param name="iResult">-1 : if any group has to be deleted</param>
        /// <param name="iGroupId">BES group ID</param>
        private void GetDeletedGroup(ref int iResult, ref int iGroupId)
        {
            string sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE GROUP_ID > 0 AND DELETED_FLAG =-1";
            using DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL);
            if (objDbReader != null)
            {
                while (objDbReader.Read())
                {
                    iGroupId = objDbReader.GetInt32("GROUP_ID");
                    iResult = -1;
                }
            }
        }

        /// <summary>
        /// Execute EnableBES stored Proc.
        /// </summary>
        private void USP_EnableBES()
        {
            DbParameter objParamout = null;
            DbCommand objCmd = null;
            string serr_msg = string.Empty;
            int iUpdateBulkConfRec = 0; //pmittal5
            try
            {
                int iUpdateBulkSecDpt = -1;
                if (m_iBES == -1 && m_iDeffered == 0)
                    iUpdateBulkSecDpt = 0;
                if (m_iConfRec == -1)  //pmittal5
                    iUpdateBulkConfRec = -1;

                m_objCmd = m_objDbConnection.CreateCommand();

                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_ENABLE_BES( '" + m_sDBOUserId + "'," + iUpdateBulkSecDpt + "," + iUpdateBulkConfRec + "); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    sSQL = "USP_ENABLE_BES";
                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParam = null;
                    objParamout = null;

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sRm_USERID";
                    objParam.Value = m_sDBOUserId;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.Int32;
                    objParam.ParameterName = "@iUpdateBulkSecDpt";
                    objParam.Value = iUpdateBulkSecDpt;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.Int32;
                    objParam.ParameterName = "@iUpdateBulkConfRec";
                    objParam.Value = iUpdateBulkConfRec;
                    m_objCmd.Parameters.Add(objParam);
                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.EnableBes", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.EnableBesSuccessfull", this.m_iClientId, languageCode.ToString()));
            }
            finally
            {
                if (objCmd != null)
                    m_objCmd = null;
            }
        }

        private void USP_CreateTriggers()
        {
            DbParameter objParamout = null;
            DbCommand objCmd = null;
            string serr_msg = string.Empty;

            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();

                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_CREATE_TRIGGERS( '" + m_sDBOUserId + "'," + m_iConfRec + "); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    sSQL = "USP_CREATE_TRIGGERS";
                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParam = null;
                    objParamout = null;

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sRm_USERID";
                    objParam.Value = m_sDBOUserId;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.Int32;
                    objParam.ParameterName = "@iConfRec";
                    objParam.Value = m_iConfRec;
                    m_objCmd.Parameters.Add(objParam);

                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CreateTriggers", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CreateTriggerSuccessfull", this.m_iClientId, languageCode.ToString()));
            }
            finally
            {
                if (objCmd != null)
                    m_objCmd = null;
            }
        }

        /// <summary>
        /// Execute CreateBesRole stored Proc.
        /// </summary>
        private void USP_CreateBesRole()
        {
            string serr_msg = string.Empty;
            DbParameter objParamout = null;

            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                int iDbId = GetDatabaseID();
                string sBesRole = "BESROLE" + iDbId.ToString();
                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_CREATE_BES_ROLE('" + sBesRole + "'); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    string stored_proc = configKeys.GetSection("StoredProcExecutePermission4SQL").Value;
                    sSQL = "USP_CREATE_BES_ROLE";

                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParam = null;
                    objParamout = null;

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sRM_userID";
                    objParam.Value = m_sDBOUserId;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 50;
                    objParam.ParameterName = "@sBesRole";
                    objParam.Value = sBesRole;
                    m_objCmd.Parameters.Add(objParam);

                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 2000;
                    objParam.ParameterName = "@sStoredproc";
                    objParam.Value = stored_proc.ToString().Trim();
                    m_objCmd.Parameters.Add(objParam);
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CreateBesRole", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.CreateBesRoleSuccessfull", this.m_iClientId, languageCode.ToString()));
            }
            catch (Exception)
            {
                if (m_sDatabaseType != eDatabaseType.DBMS_IS_ORACLE)
                {
                    throw;
                }
            }
            finally
            {
                if (m_objCmd != null)
                    m_objCmd = null;
            }
        }

        /// <summary>
        /// Execute BuildEntityMapBes stored Proc.
        /// </summary>
        private void USP_BuildEntityMapBes()
        {
            int iGroupID;
            int iDbId;
            DbParameter objParamout = null;
            string sUserId = string.Empty;    //pmittal5
            bool bBesProcessed = false;
            try
            {
                string sSQL = "SELECT SUPER_GROUP_ID,GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID NOT IN (SELECT GROUP_ID FROM ORG_SECURITY WHERE GROUP_ENTITIES LIKE '%<ALL>%') " +
                        " AND UPDATED_FLAG =-1 AND DELETED_FLAG=0";
                DbReader objDbReader;
                using (objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            string sUID = string.Empty;
                            string sPassword = string.Empty;
                            int iPwd_Changed = 0;
                            string sGroup_name = string.Empty;
                            iDbId = 0;
                            string sBes_Role = string.Empty;
                            m_objCmd = m_objDbConnection.CreateCommand();
                            iGroupID = objDbReader.GetInt32("GROUP_ID");
                            int iSuperGroupId = objDbReader.GetInt32("SUPER_GROUP_ID");
                            GetUserOrgSecDetails(iGroupID, ref sUserId, ref sUID, ref sPassword, ref iPwd_Changed);
                            string sSubordinateList = GetSubordinateList(sUserId);
                            sGroup_name = GetGroupName(iSuperGroupId);
                            iDbId = GetDatabaseID();
                            sBes_Role = "BESROLE" + iDbId.ToString();
                            string serr_msg;
                            try
                            {
                                CreateCommand(iGroupID, ref objParamout, sSubordinateList, sUID, sPassword, iPwd_Changed, sBes_Role);
                                jobLogger.LogInformation(string.Format(Globalization.GetString("Claims.Scheduler.BesScheduler.BuildEntityMap", this.m_iClientId, languageCode.ToString())), sGroup_name, iGroupID);

                                m_objCmd.ExecuteNonQuery();
                                serr_msg = objParamout?.Value.ToString();
                                if (!string.IsNullOrEmpty(serr_msg))
                                {
                                    throw new RMAppException(serr_msg);
                                }

                                bBesProcessed = true;
                                jobLogger.LogInformation(string.Format(Globalization.GetString("Claims.Scheduler.BesScheduler.BuildEntityMapSuccessfull", this.m_iClientId, languageCode.ToString())), sGroup_name, iGroupID);
                                if (iPwd_Changed == -1)
                                {
                                    sSQL = "UPDATE USER_ORGSEC SET PWD_CHANGED_FLAG = 0 WHERE GROUP_ID =" + iGroupID + " AND DSN_ID = " + m_sDSNID;
                                    RunSql(sSQL, m_objSecDbConnection);
                                }
                            }
                            catch (Exception)
                            {
                                sSQL = "UPDATE GROUP_MAP SET STATUS_FLAG = -1 WHERE GROUP_ID =" + iGroupID;
                                RunSql(sSQL, m_objDbConnectionGlobal);
                                sSQL = "UPDATE ORG_SECURITY SET STATUS_FLAG = -1 WHERE GROUP_ID = " + iSuperGroupId;
                                RunSql(sSQL, m_objDbConnectionGlobal);
                                jobLogger.LogError(string.Format(Globalization.GetString("Claims.Scheduler.BesScheduler.BuildEntityMapError", this.m_iClientId, languageCode.ToString())), sGroup_name, iGroupID);
                                throw;
                            }
                        }
                    }
                }
                if (bBesProcessed)
                {
                    DbFactory.ExecuteNonQuery(m_sAdminDbConnstring, "UPDATE DOCUMENT_ATTACH SET INDEXED=-2 WHERE INDEXED=-1");
                }
            }
            finally
            {
                if (m_objCmd != null)
                    m_objCmd = null;
            }
        }

        private void CreateCommand(int iGroupID, ref DbParameter objParamout, string sSubordinateList, string sUID, string sPassword, int iPwd_Changed, string sBes_Role)
        {
            string sSQL;
            if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                m_sDBOUserId = m_sDBOUserId.ToUpper();
                string stored_proc = this.configKeys.GetValue<string>("StoredProcExecutePermission4Oracle");
                bool bEnhanceBES = GetSettingofEnhanceBES();
                bool bViewOnlyBES = GetSettingofViewOnlyBES();
                m_sDefaultTableSpaceForOracle = m_sDefaultTableSpaceForOracle.ToUpper();
                m_sTempTableSpaceForOracle = m_sTempTableSpaceForOracle.ToUpper();
                sSQL = " BEGIN " + m_sDBOUserId + ".USP_BUILD_ENTITY_MAP(" + iGroupID + ",'" + sUID + "','" + sPassword + "','" + sBes_Role + "','" + m_sDBOUserId + "'," + iPwd_Changed + "," + bEnhanceBES + "," + bViewOnlyBES + ",'" + m_sDefaultTableSpaceForOracle + "','" + m_sTempTableSpaceForOracle + "'," + m_iConfRec + ",'" + sSubordinateList + "','" + stored_proc + "'); END;";
                m_objCmd.CommandText = sSQL;
            }
            else
            {
                sSQL = "USP_BUILD_ENTITY_MAP";
                m_objCmd.CommandText = sSQL;
                m_objCmd.CommandType = CommandType.StoredProcedure;
                DbParameter objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int16;
                objParam.ParameterName = "@iGroupId";
                objParam.Value = iGroupID;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 100;
                objParam.ParameterName = "@SQLUSER";
                objParam.Value = sUID;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 50;
                objParam.ParameterName = "@BES_COMPLEX_PASSWORD";
                objParam.Value = sPassword;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 50;
                objParam.ParameterName = "@sBesRole";
                objParam.Value = sBes_Role;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.Size = 50;
                objParam.ParameterName = "@sRm_UserId";
                objParam.Value = m_sDBOUserId;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int16;
                objParam.ParameterName = "@iPwd_Changed";
                objParam.Value = iPwd_Changed;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.Int16;
                objParam.ParameterName = "@iConfRec";
                objParam.Value = m_iConfRec;
                m_objCmd.Parameters.Add(objParam);

                objParam = m_objCmd.CreateParameter();
                objParam.Direction = System.Data.ParameterDirection.Input;
                objParam.DbType = DbType.String;
                objParam.ParameterName = "@sSubordinateList";
                objParam.Value = sSubordinateList;
                m_objCmd.Parameters.Add(objParam);

                objParamout = m_objCmd.CreateParameter();
                objParamout.Direction = System.Data.ParameterDirection.Output;
                objParamout.DbType = DbType.String;
                objParamout.Size = 500;
                objParamout.ParameterName = "@out_err";
                m_objCmd.Parameters.Add(objParamout);
                m_objCmd.CommandText = sSQL;
            }
        }

        private string GetSubordinateList(string sUserId)
        {
            string sSubordinateList = string.Empty;
            switch (m_iConfRec)
            {
                case -1:
                    sSubordinateList = ConfRecSupervisor(sUserId);
                    break;
                case -2:
                    sSubordinateList = sUserId;
                    break;
            }

            return sSubordinateList;
        }

        private void GetUserOrgSecDetails(int iGroupID, ref string sUserId, ref string sUID, ref string sPassword, ref int iPwd_Changed)
        {
            string sSqlUid = "SELECT USER_ID, DB_UID, DB_PWD,PWD_CHANGED_FLAG FROM USER_ORGSEC WHERE GROUP_ID=" + iGroupID + " AND DSN_ID=" + m_sDSNID;
            using DbReader objReaderUid = DbFactory.GetDbReader(connectionStringKeys.RMXSecurity, sSqlUid);
            if (objReaderUid.Read())
            {
                sUserId = Conversion.ConvertObjToStr(objReaderUid.GetInt32("USER_ID"));  //pmittal5
                sUID = RMCryptography.DecryptString(objReaderUid.GetString("DB_UID"));
                sPassword = RMCryptography.DecryptString(objReaderUid.GetString("DB_PWD"));
                iPwd_Changed = objReaderUid.GetInt32("PWD_CHANGED_FLAG");
            }
        }

        private string ConfRecSupervisor(string p_sUserId)
        {
            string sUserID = string.Empty;
            string sManagerID = p_sUserId;
            while (sManagerID != "")
            {
                string sSQL = "SELECT USER_ID FROM USER_TABLE WHERE MANAGER_ID IN (" + sManagerID + ")";
                using (DbReader objRdManager = DbFactory.ExecuteReader(connectionStringKeys.RMXSecurity, sSQL))
                {
                    sUserID = sManagerID + "," + sUserID;
                    sManagerID = "";
                    if (objRdManager != null)
                    {
                        while (objRdManager.Read())
                        {
                            string sTmp = Conversion.ConvertObjToStr(objRdManager.GetValue("USER_ID"));
                            if (sUserID.Split(',').Any(x => x == sTmp))
                            {
                                sTmp = "";
                                break;
                            }

                            if (sTmp != "")
                                sManagerID = sTmp + "," + sManagerID;
                        }
                    }
                }
                sManagerID = sManagerID.TrimEnd(',');
            }
            sUserID = sUserID.TrimEnd(',');
            return sUserID;
        }

        /// <summary>
        /// Execute DisableBes stored Proc.
        /// </summary>
        /// <param name="sUserNameNew">DB user having format like sg0000x</param>
        /// <param name="sUserNameOld">DB user having format like BES000015789008</param>
        private void USP_DisableBes(string sUserNameNew, string sUserNameOld)
        {
            string serr_msg = string.Empty;
            DbParameter objParamout = null;

            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    sUserNameNew = sUserNameNew.ToUpper();
                    sUserNameOld = sUserNameOld.ToUpper();
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_DISABLE_BES( '" + m_sDBOUserId + "','" + sUserNameNew + "','" + sUserNameOld + "'); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    sSQL = "USP_DISABLE_BES";
                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParam = null;
                    objParamout = null;

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sRm_USERID";
                    objParam.Value = m_sDBOUserId;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sUserNameNew";
                    objParam.Value = sUserNameNew;
                    m_objCmd.Parameters.Add(objParam);

                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sUserNameOld";
                    objParam.Value = sUserNameOld;
                    m_objCmd.Parameters.Add(objParam);

                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.DisableBes", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation("Procedure USP_DISABLE_BES executed successfully");
            }
            finally
            {
                if (m_objCmd != null)
                    m_objCmd = null;
            }
        }


        /// <summary>
        /// Execute DisableBes stored Proc.
        /// </summary>
        private void USP_DropTriggers()
        {
            DbParameter objParamout = null;
            string serr_msg = string.Empty;
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_DROP_TRIGGERS( '" + m_sDBOUserId + "'); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    sSQL = "USP_DROP_TRIGGERS";

                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    objParamout = null;

                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                    m_objCmd.CommandText = sSQL;
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.DropTriggers", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.DropTriggerSuccessfull", this.m_iClientId, languageCode.ToString()));
            }
            finally
            {
                if (m_objCmd != null)
                    m_objCmd = null;
            }
        }

        /// <summary>
        /// Get Database ID
        /// </summary>
        /// <returns>DatabaseId</returns>
        private int GetDatabaseID()
        {
            int iDbId = 0;
            int iPos1;
            int iPos2;

            string sMainDbName;
            string sSql;
            if ((m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR))
            {
                iPos1 = m_sDbConnstringGlobal.IndexOf("Database=");
                iPos2 = m_sDbConnstringGlobal.IndexOf("UID=");
                sMainDbName = m_sDbConnstringGlobal.Substring(iPos1 + 9, iPos2 - iPos1 - 10);
                sSql = "SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='" + sMainDbName + "'";
            }
            else
            {
                iPos1 = m_sDbConnstringGlobal.IndexOf("UID=");
                iPos2 = m_sDbConnstringGlobal.IndexOf("PWD=");
                sMainDbName = m_sDbConnstringGlobal.Substring(iPos1 + 4, iPos2 - iPos1 - 5);
                sSql = "SELECT USER_ID FROM ALL_USERS WHERE USERNAME='" + sMainDbName.ToUpper() + "'";
            }

            using (DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSql))
            {

                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        iDbId = m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR ? objDbReader.GetInt32("DATABASE_ID") : objDbReader.GetInt32("USER_ID");
                    }
                }
            }

            return iDbId;
        }

        /// <summary>
        /// Get Orgsec and DefBESFlag
        /// </summary>
        /// <param name="iDSNId">DSN Id </param>
        /// <param name="iBES">-1/0  -1 :if set </param>
        /// <param name="iDeffered">-1/0  -1 :if set</param>
        private void GetBesConfAndDeffFlag(int iDSNId, ref int iBES, ref int iDeffered, ref int iConfRec)
        {
            string sSQL = "SELECT ORGSEC_FLAG, DEF_BES_FLAG, CONF_FLAG FROM DATA_SOURCE_TABLE WHERE DSNID = " + iDSNId;
            using DbReader objDbReader = DbFactory.GetDbReader(connectionStringKeys.RMXSecurity, sSQL);
            if (objDbReader.Read())
            {
                iBES = Conversion.CastToType<int>(objDbReader.GetValue("ORGSEC_FLAG").ToString(), out _);
                iDeffered = Conversion.CastToType<int>(objDbReader.GetValue("DEF_BES_FLAG").ToString(), out _);
                iConfRec = Conversion.CastToType<int>(objDbReader.GetValue("CONF_FLAG").ToString(), out _);
            }
        }

        /// <summary>
        /// Set Orgsec and DefBESFlag : Changed by Abhijit
        /// </summary>      
        /// <param name="m_sDSNID">-1/0  -1 :if set </param>        
        private void SetBesConfAndDeffFlag()
        {
            string sSQL = "UPDATE DATA_SOURCE_TABLE SET ORGSEC_FLAG = -1, DEF_BES_FLAG = 0 WHERE DSNID = " + m_sDSNID;
            RunSql(sSQL, m_objSecDbConnection);
        }

        /// <summary>
        /// Execute Sql statement
        /// </summary>
        /// <param name="p_sSql">statement to be executed</param>
        /// <param name="p_objConnection">Riskmaster or security database connection object</param>
        private void RunSql(string p_sSql, DbConnection p_objConnection)
        {
            p_objConnection.ExecuteNonQuery(p_sSql);
        }

        /// <summary>
        /// Get Setting of Enhance BES
        /// </summary>
        /// <returns>true/false</returns>
        private bool GetSettingofEnhanceBES()
        {
            bool bEnhanceBes = false;
            bool bEnhanceBesFromSession = false;
            bool bEnhanceBesFromUtilities = false;
            XmlDocument objXmlDoc = new XmlDocument();
            //Get value of bEnhanceBesFromSession
            string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(strContent))
            {
                objXmlDoc.LoadXml(strContent);
                XmlNode objXmlNode = objXmlDoc.SelectSingleNode("//SpecialSettings/EnhanceBES");
                if (objXmlNode != null && objXmlNode.InnerText == "-1")
                {
                    bEnhanceBesFromSession = true;
                }
            }

            //Get value of bEnhanceBesFromUtilities
            string sSQL = "SELECT ENH_BES  FROM SYS_PARMS";

            using (DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSQL))
            {
                if (objDbReader.Read())
                {
                    bEnhanceBesFromUtilities = Conversion.CastToType<bool>(objDbReader.GetValue("ENH_BES").ToString(), out _);
                }
            }

            //Determine value of bEnhanceBes
            if (bEnhanceBesFromUtilities)
            {
                bEnhanceBes = true;
            }
            if (!string.IsNullOrEmpty(strContent))
            {
                bEnhanceBes = bEnhanceBesFromSession;
            }

            return bEnhanceBes;
        }

        /// <summary>
        /// Get Setting of ViewOnlyBES 
        /// </summary>
        /// <returns>true/false</returns>
        private bool GetSettingofViewOnlyBES()
        {
            bool bViewOnlyBES = false;
            XmlDocument objXmlDoc = new XmlDocument();
            string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(strContent))
            {
                objXmlDoc.LoadXml(strContent);
                XmlNode objXmlNode = objXmlDoc.SelectSingleNode("//SpecialSettings/ViewOnlyBES");
                bViewOnlyBES = objXmlNode != null && objXmlNode.InnerText == "-1";
            }

            return bViewOnlyBES;
        }

        /// <summary>
        /// Get parameters sent from command line
        /// </summary>
        /// <param name="p_args">Array of argument sent from Command line</param>

        private void GetParameters()
        {
            m_sDataSource = this.parms["datasource"];
            m_sLoginName = this.parms["loginname"];
            m_iClientId = Conversion.ConvertStrToInteger(this.parms["clientid"]);

            if (this.parms.ContainsKey("adminlogin"))
            {
                m_sAdminUserName = this.parms["adminlogin"];
            }

            if (this.parms.ContainsKey("adminpassword"))
            {
                m_sAdminPassword = this.parms["adminpassword"];
            }

            if (this.parms.ContainsKey("fullupgrade"))
            {
                int sAfterUpgrade = Conversion.ConvertStrToInteger(this.parms["fullupgrade"]);
                m_bCheckvalue = sAfterUpgrade == 1;
            }
        }

        /// <summary>
        /// Call stored Procedure USP_REBUILD_ORG_HIERARCHY
        /// which update Entity_Map and set UPDATED_FLAG of 
        /// all the BES groups
        /// </summary>
        private void RebuilAllGroups()
        {
            DbParameter objParamout = null;
            DbCommand objCmd = null;
            string serr_msg = string.Empty;
            try
            {
                m_objCmd = m_objDbConnection.CreateCommand();
                string sSQL;
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    m_sDBOUserId = m_sDBOUserId.ToUpper();
                    sSQL = "BEGIN " + m_sDBOUserId + ".USP_REBUILD_ORG_HIERARCHY( '" + m_sDBOUserId + "'); END;";
                    m_objCmd.CommandText = sSQL;
                }
                else
                {
                    sSQL = "USP_REBUILD_ORG_HIERARCHY";
                    m_objCmd.CommandText = sSQL;
                    m_objCmd.CommandType = CommandType.StoredProcedure;
                    DbParameter objParam = null;
                    objParamout = null;
                    objParam = m_objCmd.CreateParameter();
                    objParam.Direction = System.Data.ParameterDirection.Input;
                    objParam.DbType = DbType.String;
                    objParam.Size = 100;
                    objParam.ParameterName = "@sRm_USERID";
                    objParam.Value = m_sDBOUserId;
                    m_objCmd.Parameters.Add(objParam);
                    objParamout = m_objCmd.CreateParameter();
                    objParamout.Direction = System.Data.ParameterDirection.Output;
                    objParamout.DbType = DbType.String;
                    objParamout.Size = 500;
                    objParamout.ParameterName = "@out_err";
                    m_objCmd.Parameters.Add(objParamout);
                }

                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.RebuildOrgHierarchy", this.m_iClientId, languageCode.ToString()));
                m_objCmd.ExecuteNonQuery();
                if (objParamout != null)
                {
                    serr_msg = objParamout.Value.ToString();
                }
                if (!string.IsNullOrEmpty(serr_msg))
                {
                    throw new RMAppException(serr_msg);
                }
                jobLogger.LogInformation(Globalization.GetString("Claims.Scheduler.BesScheduler.RebuildOrgHierarchySuccessfull", this.m_iClientId, languageCode.ToString()));
            }
            finally
            {
                if (objCmd != null)
                    m_objCmd = null;
            }
        }

        private void OpenAdminDbConnection()
        {
            m_objDbConnection = DbFactory.GetDbConnection(m_sAdminDbConnstring);
            m_objDbConnectionGlobal = DbFactory.GetDbConnection(m_sDbConnstringGlobal);
            m_objDbConnectionGlobal.Open();
            m_objDbConnection.Open();
            m_sDatabaseType = m_objDbConnection.DatabaseType;
            m_objSecDbConnection = DbFactory.GetDbConnection(connectionStringKeys.RMXSecurity);
            m_objSecDbConnection.Open();
        }

        /// <summary>
        /// Initialze Global Varriables.
        /// </summary>
        /// <param name="p_oUserLogin">User Login Object</param>
        private void Initalize(UserLogin p_oUserLogin)
        {
            m_sDSNID = p_oUserLogin.DatabaseId.ToString();
            m_sDBOUserId = p_oUserLogin.objRiskmasterDatabase.RMUserId;
            m_sDbConnstring = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
            m_objDbConnection = DbFactory.GetDbConnection(m_sDbConnstring);
            m_sDbConnstringGlobal = p_oUserLogin.objRiskmasterDatabase.ConnectionString;
            try
            {
                m_objDbConnection.Open();
                m_sDatabaseType = m_objDbConnection.DatabaseType;
                m_objDbConnection.Close();
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    SetTableSpaceForOracle();
                }
            }
            finally
            {
                m_objDbConnection.Close();
            }

        }
        /// <summary>
        /// Set Table space for oracle
        /// </summary>

        private void SetTableSpaceForOracle()
        {
            string sSql = "SELECT DEFAULT_TABLESPACE,TEMPORARY_TABLESPACE FROM USER_USERS";
            using DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSql);
            if (objDbReader != null)
            {
                while (objDbReader.Read())
                {
                    m_sDefaultTableSpaceForOracle = objDbReader.GetString("DEFAULT_TABLESPACE");
                    m_sTempTableSpaceForOracle = objDbReader.GetString("TEMPORARY_TABLESPACE");
                }
            }
        }

        /// <summary>
        /// Create Admin connection string.
        /// </summary>
        /// <param name="p_sAdminUserName">Admin DbUser Name</param>
        /// <param name="p_sAdminPassword">Admin DbUser Password</param>
        private void SetAdminParams(string p_sAdminUserName, string p_sAdminPassword)
        {
            if (!string.IsNullOrEmpty(p_sAdminUserName) && !string.IsNullOrEmpty(p_sAdminPassword))
            {
                m_sDbConnstring = GetBaseConnectionString(m_sDbConnstring);
                m_sAdminDbConnstring = m_sDbConnstring + "UID=" + p_sAdminUserName + ";PWD=" + p_sAdminPassword + ";";
            }
            else
            {
                m_sAdminDbConnstring = m_sDbConnstring;
                m_sAdminUserName = m_sDBOUserId;
            }
        }

        private string GetGroupName(int iSuperGroupId)
        {
            string sGroupName = string.Empty;
            string sSql = "SELECT GROUP_NAME FROM ORG_SECURITY WHERE GROUP_ID = " + iSuperGroupId;
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstringGlobal, sSql))
            {

                if (objDbReader != null)
                {
                    while (objDbReader.Read())
                    {
                        sGroupName = objDbReader.GetString(0);
                    }
                }
            }

            return sGroupName;
        }
    }
}
