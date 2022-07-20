namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// TaskManager class.
    /// </summary>
    public partial class TaskManager
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManager"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        public TaskManager(UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.ConnectionString = connectionStringKeys.TaskManagerDataSource;
            this.connectionStrSecurity = connectionStringKeys.RMXSecurity;
            this.dataSourceName = userLogin.objRiskmasterDatabase.DataSourceName;
            this.loginName = userLogin.LoginName;
            this.password = userLogin.Password;
            this.dataBaseConnstring = userLogin.objRiskmasterDatabase.ConnectionString;
            this.clientId = clientId;
            this.dataSourceId = userLogin.objRiskmasterDatabase.DataSourceId;
            this.languageCode = userLogin.objUser.NlsCode.ToString();
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskManager"/> class.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configJson">The configuration json.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        public TaskManager(int clientId, IConfiguration configJson, ConnectionStrings connectionStringKeys)
        {
            this.ConnectionString = connectionStringKeys.TaskManagerDataSource;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = connectionStringKeys;
        }

        readonly string adminDbConnstring = string.Empty;
        string adminUserName = string.Empty;
        readonly string dataBaseConnstring = string.Empty;
        readonly string connectionStrSecurity = string.Empty;
        readonly string loginName = string.Empty;
        string password = string.Empty;
        readonly string dataSourceName = string.Empty;
        readonly int clientId = 0;
        const int TASK_WPA = 1;
        const int TASK_FINHIST = 2;
        const int TASK_BILL = 3;
        const string TASK_ELASTIC_SEARCH = "DocumentSearch";
        const string TASK_PRINT_SCH_CHECK_BATCH = "PrintCheckBatch";
        const string TASK_NOTIFY_DIARY = "ProcessOverDueDiary";
        const string TASK_BES = "BES";
        const string TASK_HIST_TRACK = "HistoryTracking";
        const string TASK_BATCH_PRINT = "PrintBatchFroi";
        const string TASK_IMPORT_PACKAGE = "ImportPackage";
        const string TASK_POLICY_SYSTEM_UPDATE = "PolicySystemUpdate";
        const string TASK_AUTO_MAIL_MERGE = "AutoMailMerge";
        const string TASK_XYBION_MBR = "XybionMBR";
        const string TASK_CURRENCY_EXCHANGE_INTERFACE = "CurrencyExchangeInterface";
        const string TASK_CLAIM_BALANCING = "ClaimBalancing";
        const string RMX_TM_PWD = "NOPWD4TM";
        const string TASK_FAS = "FASScheduler";
        const string TASK_RESERVE_BALANCE = "Resbal";
        const string TASK_WCRECALC_UTILITY = "Wcrecalc";
        const string TASK_OSHA = "OSHA";
        const string TASK_PRINT_REGULAR_EOB_BATCH = "PrintBatchEOB";
        const string TASK_AUTOFUNDSBATCH = "AutoCheckBatch";
        public const int RMA_TASK_MANAGER = 110000;
        const string TASK_EXEC_SUMM = "ExecutiveSummaryScheduler";
        const string TASK_SUBPROAMALI = "SubproAmali";
        const string TASK_VIEWPOST = "Viewpost";
        const string TASK_GMAILSYNC = "GmailSync";
        const string TASK_DOWNSIZEUTILITY = "DownsizeUtility";
        const string TASK_UPSIZEUtility = "UpsizeUtility";
        const string TASK_Comments2EnhcNotes = "Comments2EnhcNotes";
        const string TASK_FDFToPDFConverter = "FDFToPDFConverter";
        const string TASK_DateValidation = "Date Validation Tool";
        const string TASK_ClaimDeletionTool = "Claim Deletion Tool";
        const string TASK_WordMergeDocToDocx = "Word Merge Doc To Docx";
        const string TASK_UPDATERECENTEVENTS = "UpdateRecentEvents";
        const string TASK_DOCTORTF = "DocToRtf";
        const string TASK_AUTOMAILMERGE = "AutoMailMerge";
        const string TASK_MERGE_RTFTODOC = "Merge_RtfToDoc";
        string claimStatusList = string.Empty;
        string claimTypeList = string.Empty;
        readonly int dataSourceId = default;
        readonly string languageCode = string.Empty;

        /// <summary>
        /// IConfiguration Service.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        public string ConnectionString { get; }

        /// <summary>
        /// Gets the is multi coverage.
        /// </summary>
        /// <value>
        /// The is multi coverage.
        /// </value>
        private string IsMultiCoverage
        {
            get
            {
                if (!string.IsNullOrEmpty(this.dataBaseConnstring))
                {
                    string sql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= 'MULTI_COVG_CLM'";
                    using DbReader dbReader = DbFactory.GetDbReader(this.dataBaseConnstring, sql);
                    return dbReader.Read() ? dbReader.GetString("STR_PARM_VALUE") : "0";
                }
                else
                {
                    return "0";
                }
            }
        }

        /// <summary>
        /// This method updates the tm_jobs table and sets the state to Schedule to Run.
        /// </summary>
        /// <param name="xmlDocument">Xml document containing the schedule id.</param>
        public void KillTask(XmlDocument xmlDocument)
        {
            using DbConnection objConn = DbFactory.GetDbConnection(this.ConnectionString);
            objConn.Open();
            using DbCommand objCommand = objConn.CreateCommand();
            string querySQL = "UPDATE TM_JOBS SET JOB_STATE_ID = 5 WHERE JOB_ID = " + xmlDocument.SelectSingleNode("//SelectedRow").InnerText;
            objCommand.CommandText = querySQL;
            objCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Binds the claim bal data for edit.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        /// <param name="tempXmlDoc">The object temporary XML document.</param>
        /// <param name="languageCode">The s language code.</param>
        /// <param name="isForUpdate">if set to <c>true</c> [b for update].</param>
        public void BindClaimBalDataForEdit(ref XmlDocument xmlDocument, ref XmlDocument tempXmlDoc, string languageCode, bool isForUpdate = false)
        {
            try
            {
                XmlElement objRootElement;
                XmlElement objClmBalanceDate;
                XmlElement objClaimType;
                XmlElement objPolicySystemsClaimsBalancing;
                XmlElement childXmlElement;
                if (!isForUpdate)
                {
                    objRootElement = (XmlElement)xmlDocument.SelectSingleNode("Details");
                    //Fill objClmBalanceDate
                    childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ClmBalanceDate']");
                    if (childXmlElement != null && childXmlElement.InnerText != string.Empty)
                    {
                        objClmBalanceDate = xmlDocument.CreateElement("ClmBalanceDate");
                        objClmBalanceDate.InnerText = Conversion.ToDate(childXmlElement.InnerText, languageCode, this.clientId, this.configKeys, this.connectionStrings);
                        objRootElement.AppendChild(objClmBalanceDate);
                    }

                    //Fill ClaimType
                    childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ClaimType']");
                    if (childXmlElement != null && childXmlElement.InnerText != string.Empty)
                    {
                        XmlElement objClaimBalance = xmlDocument.CreateElement("ClaimBalance");
                        objRootElement.AppendChild(objClaimBalance);
                        objClaimType = xmlDocument.CreateElement("ClaimType");
                        objClaimType.SetAttribute("name", "ClaimBalancingClaimType");
                        objClaimType.SetAttribute("value", childXmlElement.InnerText);
                        using (LocalCache localCache = new LocalCache(this.dataBaseConnstring, this.clientId, this.configKeys, this.connectionStrings))
                        {
                            objClaimType.InnerText = localCache.GetShortCode(Conversion.ConvertObjToInt(childXmlElement.InnerText, this.clientId)).Trim() + "  " + localCache.GetCodeDesc(Conversion.ConvertObjToInt(childXmlElement.InnerText, this.clientId)).Trim();
                        }

                        objClaimBalance.AppendChild(objClaimType);
                    }

                    childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='policySystem']");
                    if (childXmlElement != null && childXmlElement.InnerText != string.Empty)
                    {
                        var ob = (XmlElement)xmlDocument.SelectSingleNode("//PolicySystemList");
                        if (ob != null)
                        {
                            objPolicySystemsClaimsBalancing = xmlDocument.CreateElement("PolicySystemsClaimsBalancing");
                            objPolicySystemsClaimsBalancing.InnerText = childXmlElement.InnerText;
                            ob.AppendChild(objPolicySystemsClaimsBalancing);
                        }
                    }
                }
                else
                {
                    this.SetClaimBalanceData(xmlDocument, tempXmlDoc, out objRootElement, out objClmBalanceDate, out objClaimType, out objPolicySystemsClaimsBalancing, out childXmlElement);
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        private void SetClaimBalanceData(XmlDocument xmlDocument, XmlDocument tempXmlDoc, out XmlElement objRootElement, out XmlElement objClmBalanceDate, out XmlElement objClaimType, out XmlElement objPolicySystemsClaimsBalancing, out XmlElement childXmlElement)
        {
            objRootElement = (XmlElement)tempXmlDoc.SelectSingleNode("//Args");
            var getArgsDescendants = objRootElement?.ChildNodes;
            childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ClmBalanceDate']");
            objClmBalanceDate = (XmlElement)xmlDocument.SelectSingleNode("//ClmBalanceDate");
            if (objClmBalanceDate != null && childXmlElement != null)
            {
                childXmlElement.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
            }
            else if (objClmBalanceDate != null)
            {
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    var obClmBalanceDate = (XmlElement)getArgsDescendants[4];
                    obClmBalanceDate.SetAttribute("type", "ClmBalanceDate");
                    obClmBalanceDate.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
                }
                else
                {
                    var objArgElement = tempXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClmBalanceDate");
                    objArgElement.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
                    if (objRootElement != null)
                        objRootElement.AppendChild(objArgElement);
                }
            }

            this.SetClaimBalacingClaimType(xmlDocument, tempXmlDoc, objRootElement, out objClaimType, getArgsDescendants);
            this.SetPolicySystemsClaimsBalancing(xmlDocument, tempXmlDoc, objRootElement, objClaimType, out objPolicySystemsClaimsBalancing, out childXmlElement, getArgsDescendants);
        }

        private void SetPolicySystemsClaimsBalancing(XmlDocument xmlDocument, XmlDocument tempXmlDoc, XmlElement objRootElement, XmlElement objClaimType, out XmlElement objPolicySystemsClaimsBalancing, out XmlElement childXmlElement, XmlNodeList getArgsDescendants)
        {
            childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='policySystem']");
            objPolicySystemsClaimsBalancing = (XmlElement)xmlDocument.SelectSingleNode("//PolicySystemsClaimsBalancing");
            if (childXmlElement != null && childXmlElement.InnerText != string.Empty)
            {
                childXmlElement.InnerText = objPolicySystemsClaimsBalancing.InnerText;
            }
            else if (objClaimType != null && childXmlElement == null)
            {
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    var obpolicySystem = (XmlElement)getArgsDescendants[3]; // we are saving 3rd Node as PolicySystemId (when starting index is 0)
                    obpolicySystem.SetAttribute("type", "policySystem"); // Add a type for identification
                    obpolicySystem.InnerText = objPolicySystemsClaimsBalancing.InnerText;
                }
                else
                {
                    var objArgElement = tempXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "policySystem");
                    objArgElement.InnerText = objPolicySystemsClaimsBalancing.InnerText;
                    objRootElement.AppendChild(objArgElement);
                }
            }
        }

        private void SetClaimBalacingClaimType(XmlDocument xmlDocument, XmlDocument tempXmlDoc, XmlElement objRootElement, out XmlElement objClaimType, XmlNodeList getArgsDescendants)
        {
            XmlElement childXmlElement = (XmlElement)tempXmlDoc.SelectSingleNode("//arg[@type='ClaimType']");
            objClaimType = (XmlElement)xmlDocument.SelectSingleNode("//ClaimType[@name='ClaimBalancingClaimType']");
            if (objClaimType != null && childXmlElement != null)
            {
                childXmlElement.InnerText = objClaimType.GetAttribute("codeid") ?? string.Empty;
            }
            else if (objClaimType != null)
            {
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    var obClaimType = (XmlElement)getArgsDescendants[5]; // we are saving 5th Node as ClaimType (when starting index is 0)
                    obClaimType.SetAttribute("type", "ClaimType"); // Add a type for identification
                    obClaimType.InnerText = objClaimType.GetAttribute("codeid") ?? string.Empty;
                }
                else
                {
                    var objArgElement = tempXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClaimType");
                    objArgElement.InnerText = objClaimType.GetAttribute("codeid") ?? string.Empty;
                    if (objRootElement != null)
                        objRootElement.AppendChild(objArgElement);
                }
            }
        }

        /// <summary>
        /// Gets the policy systems for edit.
        /// </summary>
        /// <param name="xmlDocument">The object XML document.</param>
        public void GetPolicySystemsForEdit(ref XmlDocument xmlDocument)
        {
            bool isRecordsFound = false;
            XmlElement objChild = null;
            try
            {
                string querySQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
                using (DbReader objDbReader = DbFactory.GetDbReader(this.dataBaseConnstring, querySQL))
                {
                    XmlElement objRootElement = (XmlElement)xmlDocument.SelectSingleNode("Details");
                    XmlElement childXmlElement = xmlDocument.CreateElement("PolicySystemList");
                    objRootElement.AppendChild(childXmlElement);

                    objChild = xmlDocument.CreateElement("PolicySystems");
                    childXmlElement.AppendChild(objChild);

                    while (objDbReader.Read())
                    {
                        isRecordsFound = true;
                        XmlElement objOptionXmlElement = xmlDocument.CreateElement("option");
                        objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetInt("POLICY_SYSTEM_ID")));
                        objOptionXmlElement.InnerText = objDbReader.GetString("POLICY_SYSTEM_NAME");
                        objChild.AppendChild(objOptionXmlElement);
                    }
                }

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", this.clientId));
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.PolicySysFetchingError", this.clientId), p_objException);
            }
        }

        /// <summary>
        /// Deletes the selected schedule.
        /// </summary>
        /// <param name="xmlDocument">contains Schedule id.</param>
        public void DeleteSchedule(XmlDocument xmlDocument)
        {
            try
            {
                using DbConnection dbConnection = DbFactory.GetDbConnection(this.ConnectionString);
                dbConnection.Open();
                using DbCommand objCommand = dbConnection.CreateCommand();
                this.DeleteDAStagingDatabaseEntries(xmlDocument.SelectSingleNode("//ScheduleId").InnerText, objCommand);
                string querySQL = "DELETE FROM TM_SCHEDULE WHERE SCHEDULE_ID = " + xmlDocument.SelectSingleNode("//ScheduleId").InnerText;
                objCommand.CommandText = querySQL;
                objCommand.ExecuteNonQuery();
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Deletes the schedule.
        /// </summary>
        /// <param name="taskName">Name of the task.</param>
        /// <param name="policySystemID">The policy system identifier.</param>
        /// <param name="intervalType">The intervaltype.</param>
        /// <param name="interval">The interval.</param>
        /// <param name="dataSource">The DSN.</param>
        /// <exception cref="RMAppException"></exception>
        public void DeleteSchedule(string taskName, string policySystemID, string intervalType, string interval, string dataSource)
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            eDatabaseType databaseType = 0;

            using (DbConnection objConn = DbFactory.GetDbConnection(this.dataBaseConnstring))
            {
                objConn.Open();
                databaseType = objConn.DatabaseType;
            }

            try
            {
                string querySQL;
                if (databaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    querySQL = string.Format("DELETE FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1} AND INTERVAL <= {2} AND TM_DSN = {3} AND cast(config as XML).value('(/Task/Args/arg)[3]','VARCHAR(100)')=  {4}", "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");
                    dictParams.Add("TaskName", taskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervalType);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", dataSource);
                    dictParams.Add("POLICYSYSTEMID", policySystemID);
                    DbFactory.ExecuteNonQuery(this.ConnectionString, querySQL, dictParams);
                }
                else if (databaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    querySQL = string.Format("DELETE FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1} AND INTERVAL <= {2} AND TM_DSN = {3} AND extractvalue(xmltype(config), '(/Task/Args/arg)[3]') = {4}", "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");
                    dictParams.Add("TaskName", taskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervalType);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", dataSource);
                    dictParams.Add("POLICYSYSTEMID", policySystemID);
                    DbFactory.ExecuteNonQuery(this.ConnectionString, querySQL, dictParams);
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// This method gets the interval types from db
        /// in case of schedule type Periodical.
        /// </summary>
        /// <returns>A node containing interval type options.</returns>
        public XmlNode GetIntervalType()
        {
            XmlDocument xmlDocument;
            try
            {
                xmlDocument = new XmlDocument();
                XmlElement objTmpElement = xmlDocument.CreateElement("Data");
                xmlDocument.AppendChild(objTmpElement);
                XmlElement tempXmlElement = xmlDocument.CreateElement("IntervalType");
                objTmpElement.AppendChild(tempXmlElement);

                objTmpElement = xmlDocument.CreateElement("option");
                objTmpElement.InnerText = string.Empty;
                objTmpElement.SetAttribute("value", string.Empty);
                tempXmlElement.AppendChild(objTmpElement);
                string querySQL = "SELECT INTERVAL_TYPE_ID, INTERVAL_TYPE FROM TM_SCHEDULE_INTERVAL";
                using DbReader objReader = DbFactory.GetDbReader(this.ConnectionString, querySQL);
                while (objReader.Read())
                {
                    objTmpElement = xmlDocument.CreateElement("option");
                    objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1));
                    objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                    tempXmlElement.AppendChild(objTmpElement);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetIntervalType.Error", this.clientId), objException);
            }

            return xmlDocument.SelectSingleNode("//IntervalType");
        }

        /// <summary>
        /// Gets the tasks for task manager diary.
        /// </summary>
        /// <param name="xmlDocument">The XML document.</param>
        /// <param name="isTaskExist">if set to <c>true</c> [is task exist].</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        public XmlDocument GetTasksForTaskMgrDiary(XmlDocument xmlDocument, out bool isTaskExist)
        {
            int iCounter = 0;
            string sDSNID = string.Empty;
            string dsnIdSelected = string.Empty;
            try
            {
                isTaskExist = false;
                StringBuilder querySql = new StringBuilder();
                querySql.Append("SELECT SCHEDULE_ID,TASK_NAME FROM TM_SCHEDULE WHERE TM_USER IS NULL AND TM_DSN IS NULL");
                XmlDocument objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("ScheduledTasks");
                objDOM.AppendChild(objElemParent);
                XmlElement childXmlElement = objDOM.CreateElement("Tasks");
                objDOM.FirstChild.AppendChild(childXmlElement);
                XmlElement tempXmlElement;
                using DbReader objReader = DbFactory.GetDbReader(this.ConnectionString, querySql.ToString());
                while (objReader.Read())
                {
                    isTaskExist = true;
                    tempXmlElement = objDOM.CreateElement("option");
                    tempXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID")));
                    string taskName = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                    tempXmlElement.InnerText = taskName;
                    childXmlElement.AppendChild(tempXmlElement);
                }

                if (xmlDocument != null)
                {
                    querySql.Length = 0;
                    querySql.Append("SELECT DSNID,DSN FROM DATA_SOURCE_TABLE ORDER BY DSN");
                    childXmlElement = objDOM.CreateElement("control");
                    childXmlElement.SetAttribute("name", "DataSources");
                    childXmlElement.SetAttribute("type", "combobox");
                    objDOM.FirstChild.AppendChild(childXmlElement);
                    string name;
                    using DbReader reader = DbFactory.GetDbReader(this.connectionStrSecurity, querySql.ToString());
                    while (reader.Read())
                    {
                        name = Conversion.ConvertObjToStr(reader.GetValue("DSN"));
                        sDSNID = Conversion.ConvertObjToStr(reader.GetValue("DSNID"));

                        if (iCounter == 0)
                        {
                            dsnIdSelected = sDSNID;
                        }

                        tempXmlElement = objDOM.CreateElement("option");
                        tempXmlElement.SetAttribute("value", sDSNID);
                        tempXmlElement.InnerText = name;
                        childXmlElement.AppendChild(tempXmlElement);
                        iCounter++;
                    }

                    dsnIdSelected = this.GetSelectedDSN(xmlDocument, dsnIdSelected);

                    if (!string.IsNullOrEmpty(sDSNID))
                    {
                        querySql.Length = 0;
                        querySql.Append("SELECT DISTINCT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME,USER_DETAILS_TABLE.DSNID");
                        querySql.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND DSNID = " + dsnIdSelected);
                        querySql.Append(" ORDER BY USER_DETAILS_TABLE.LOGIN_NAME");
                        childXmlElement = objDOM.CreateElement("control");
                        childXmlElement.SetAttribute("name", "Users");
                        childXmlElement.SetAttribute("type", "combobox");
                        objDOM.FirstChild.AppendChild(childXmlElement);

                        using DbReader dbreader = DbFactory.GetDbReader(this.connectionStrSecurity, querySql.ToString());
                        while (dbreader.Read())
                        {
                            string lastName = Conversion.ConvertObjToStr(dbreader.GetValue("LAST_NAME"));
                            string firstName = Conversion.ConvertObjToStr(dbreader.GetValue("FIRST_NAME"));
                            lastName = firstName + " " + lastName;
                            name = Conversion.ConvertObjToStr(dbreader.GetValue("LOGIN_NAME"));
                            tempXmlElement = objDOM.CreateElement("option");
                            tempXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(dbreader.GetValue("USER_ID")));
                            tempXmlElement.InnerText = $"{name} ( {lastName} )";
                            childXmlElement.AppendChild(tempXmlElement);
                        }
                    }
                }

                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.GetTasksForTaskMgrDiary.Error", this.clientId), ex);
            }
        }

        private string GetSelectedDSN(XmlDocument xmlDocument, string dsnIdSelected)
        {
            XmlNode objNode = xmlDocument.SelectSingleNode("/ScheduledTasks/DataSourceID");
            if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
            {
                dsnIdSelected = objNode.InnerText;
            }

            return dsnIdSelected;
        }

        /// <summary>
        /// Checks for duplicate schedule.
        /// </summary>
        /// <param name="taskName">Name of the task.</param>
        /// <param name="policySystemID">The policy system identifier.</param>
        /// <param name="intervaltype">The intervaltype.</param>
        /// <param name="interval">The interval.</param>
        /// <param name="dataSource">The data source.</param>
        /// <returns></returns>
        public bool CheckForDuplicateSchedule(string taskName, string policySystemID, string intervaltype, string interval, string dataSource)
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            eDatabaseType databaseType = 0;

            using (DbConnection objConn = DbFactory.GetDbConnection(this.dataBaseConnstring))
            {
                objConn.Open();
                databaseType = objConn.DatabaseType;
            }

            try
            {
                string querySQL;
                if (databaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    querySQL = string.Format("SELECT CONFIG FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1} AND INTERVAL <= {2} AND TM_DSN = {3} AND cast(config as XML).value('(/Task/Args/arg)[3]','VARCHAR(100)')=  {4}", "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");
                    dictParams.Add("TaskName", taskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", dataSource);
                    dictParams.Add("POLICYSYSTEMID", policySystemID);

                    using DbReader objReader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams);
                    if (objReader.Read())
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (databaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    querySQL = $"SELECT SCHEDULE_ID FROM TM_SCHEDULE WHERE TASK_NAME = {"~TaskName~"} AND INTERVAL_TYPE_ID = {"~INTERVAL_TYPE_ID~"} AND INTERVAL <= {"~INTERVAL~"} AND TM_DSN = {"~DSN~"} AND extractvalue(xmltype(config), '(/Task/Args/arg)[3]') = {"~POLICYSYSTEMID~"}";
                    dictParams.Add("TaskName", taskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", dataSource);
                    dictParams.Add("POLICYSYSTEMID", policySystemID);
                    using DbReader objReader = DbFactory.ExecuteReader(this.ConnectionString, querySQL, dictParams);
                    if (objReader.Read())
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }

            return true;
        }

        /// <summary>
        /// Update Existing Tasks for Task Manager Diary.
        /// </summary>
        /// <param name="xmlDocument"></param>
        public void UpdateTasksForTaskMgrDiary(XmlDocument xmlDocument)
        {
            string[] arrTasks = null;
            string sUser = string.Empty;
            string sDataSource = string.Empty;
            try
            {
                ArrayList objQuery = new ArrayList();
                XmlNode objTempNode = xmlDocument.SelectSingleNode("/ScheduledTasks/Tasks");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    arrTasks = objTempNode.InnerText.Split(" ".ToCharArray());
                }

                objTempNode = xmlDocument.SelectSingleNode("/ScheduledTasks/User");
                if (objTempNode != null)
                {
                    sUser = objTempNode.InnerText;
                }

                objTempNode = xmlDocument.SelectSingleNode("/ScheduledTasks/DataSourceName");
                if (objTempNode != null)
                {
                    sDataSource = objTempNode.InnerText;
                }

                if (arrTasks != null)
                {
                    for (int i = 0; i < arrTasks.Length; i++)
                    {
                        string querySQL = "UPDATE TM_SCHEDULE SET TM_USER = '" + sUser + "'" + ",TM_DSN = '" + sDataSource + "'" + " WHERE SCHEDULE_ID = " + arrTasks[i];
                        objQuery.Add(querySQL);
                    }
                }

                UTILITY.Save(objQuery, this.ConnectionString, this.clientId);
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }
        }

        /// <summary>
        /// Updates the task arguments.
        /// </summary>
        /// <param name="systemModuleName">Name of the system module.</param>
        /// <param name="xmlElement">The object temporary argument element.</param>
        /// <param name="tempXmlElement">The object temporary.</param>
        public void UpdateTaskArguments(string systemModuleName, XmlElement xmlElement, ref XmlElement tempXmlElement)
        {
            foreach (XmlNode objTmpNode in xmlElement.ChildNodes)
            {
                string sParamsType = objTmpNode.Attributes["type"] != null ? objTmpNode.Attributes["type"].Value : string.Empty;
                if (!((sParamsType.ToLower() == "clientid" || sParamsType.ToLower() == "token") && (systemModuleName == TASK_GMAILSYNC)))
                {
                    tempXmlElement.InnerText = $"{tempXmlElement.InnerText}  {objTmpNode.InnerText} ";
                }
            }
        }

        /// <summary>
        /// Gets the name of the user identifier for login.
        /// </summary>
        /// <param name="sLoginName">Name of the s login.</param>
        /// <returns></returns>
        public int GetUserIdForLoginName(string sLoginName)
        {
            int p_iUserId = 0;
            try
            {
                using DbReader objReader = DbFactory.GetDbReader(this.connectionStrings.RMXSecurity, string.Format("Select * from USER_DETAILS_TABLE where LOGIN_NAME = '{0}'", sLoginName));
                if (objReader.Read())
                {
                    p_iUserId = objReader.GetInt("USER_ID");
                    objReader.Close();
                }

                objReader.Close();
            }
            catch (RMAppException p_objRMExp)
            {
                RMAppException p_objRMExp1 = p_objRMExp;
                throw p_objRMExp1;
            }

            return p_iUserId;
        }

        /// <summary>
        /// Saves the dir trig settings.
        /// </summary>
        /// <param name="xmlDocument">The p object XML document.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException"></exception>
        public XmlDocument SaveDirTrigSettings(XmlDocument xmlDocument)
        {
            ScheduleDetails objSchedule;
            try
            {
                objSchedule = new ScheduleDetails
                {
                    ScheduleId = 1,
                    ScheduleState = 1,
                    ScheduleTypeId = 1,
                    TaskTypeId = Conversion.ConvertStrToInteger(xmlDocument.SelectSingleNode("//TaskType").InnerText),
                    IntervalTypeId = 0,
                    Interval = 0,
                    TrigDirectory = string.Empty,
                    TimeToRun = Conversion.GetTime(xmlDocument.SelectSingleNode("//Time").InnerText),
                    DayOfMonth = 0,
                    NextRunDTTM = Conversion.GetDateTime(xmlDocument.SelectSingleNode("//Date").InnerText + " " + xmlDocument.SelectSingleNode("//Time").InnerText),
                    FinalRunDTTM = string.Empty
                };

                string querySQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + objSchedule.TaskTypeId.ToString();
                using (DbReader objReader = DbFactory.GetDbReader(this.ConnectionString, querySQL))
                {
                    while (objReader.Read())
                    {
                        objSchedule.Config = objReader.GetString("CONFIG");
                    }
                }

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
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.SaveDirTrigSettings.Error", this.clientId), ex);
            }

            return xmlDocument;
        }

        /// <summary>
        /// This method saves the values entered in all the schedule types to db.
        /// </summary>
        /// <param name="scheduleDetails">A structure which is filled according to the schedule type and passed to
        /// this method to save it to db.</param>
        public void SaveSettings(ScheduleDetails scheduleDetails)
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                using DbConnection dbConnection = DbFactory.GetDbConnection(this.ConnectionString);
                dbConnection.Open();
                using DbCommand objCommand = dbConnection.CreateCommand();
                string querySQL = string.Format("INSERT INTO TM_SCHEDULE (SCHEDULE_ID, SCHEDULE_STATE, SCHEDULE_TYPE_ID, TASK_TYPE_ID, "
                    + "INTERVAL_TYPE_ID, INTERVAL, TRIGGER_DIRECTORY, TIME_TO_RUN, DAY_OF_MON_TO_RUN, NEXT_RUN_DTTM, "
                    + "FINAL_RUN_DTTM, CONFIG, MON_RUN, TUE_RUN, WED_RUN, THU_RUN, FRI_RUN, SAT_RUN, SUN_RUN, JAN_RUN, "
                    + "FEB_RUN, MAR_RUN, APR_RUN, MAY_RUN, JUN_RUN, JUL_RUN, AUG_RUN, SEP_RUN, OCT_RUN, NOV_RUN, DEC_RUN, TASK_NAME, OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID,CRON_EXPRESSION,IS_UX_JOB,CRON_DESCRIPTION, SUB_TASK_ID, START_DATE, END_DATE) VALUES(" +
                this.GetNextUID("TM_SCHEDULE").ToString() + ", {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}," +
                "{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40}",
                "~ScheduleState~", "~ScheduleTypeId~", "~TaskTypeId~", "~IntervalTypeId~", "~Interval~", "~TrigDirectory~", "~TimeToRun~",
                "~DayOfMonth~", "~NextRunDTTM~", "~FinalRunDTTM~", "~Config~", "~Mon~", "~Tue~", "~Wed~", "~Thu~", "~Fri~", "~Sat~", "~Sun~", "~Jan~", "~Feb~"
                , "~Mar~", "~Apr~", "~May~", "~Jun~", "~Jul~", "~Aug~", "~Sep~", "~Oct~", "~Nov~", "~Dec~", "~TaskName~", "~OptionsetId~",
                "~m_sLoginName~", "~m_sDataSourceName~", "~m_iDataSourceId~", "~cron_expression~", "~is_ux_job~", "~cron_description~" ,"~Sub_task_id~", "~start_date~", "~end_date~" + ")");
                dictParams.Add("ScheduleState", scheduleDetails.ScheduleState.ToString());
                dictParams.Add("ScheduleTypeId", scheduleDetails.ScheduleTypeId);
                dictParams.Add("TaskTypeId", scheduleDetails.TaskTypeId.ToString());
                dictParams.Add("IntervalTypeId", scheduleDetails.IntervalTypeId.ToString());
                dictParams.Add("Interval", scheduleDetails.Interval.ToString());
                dictParams.Add("TrigDirectory", scheduleDetails.TrigDirectory);
                dictParams.Add("TimeToRun", scheduleDetails.TimeToRun);
                dictParams.Add("DayOfMonth", scheduleDetails.DayOfMonth.ToString());
                dictParams.Add("NextRunDTTM", scheduleDetails.NextRunDTTM);
                dictParams.Add("FinalRunDTTM", scheduleDetails.FinalRunDTTM);
                dictParams.Add("Config", scheduleDetails.Config);
                dictParams.Add("Mon", scheduleDetails.Mon);
                dictParams.Add("Tue", scheduleDetails.Tue);
                dictParams.Add("Wed", scheduleDetails.Wed);
                dictParams.Add("Thu", scheduleDetails.Thu);
                dictParams.Add("Fri", scheduleDetails.Fri);
                dictParams.Add("Sat", scheduleDetails.Sat);
                dictParams.Add("Sun", scheduleDetails.Sun);
                dictParams.Add("Jan", scheduleDetails.Jan);
                dictParams.Add("Feb", scheduleDetails.Feb);
                dictParams.Add("Mar", scheduleDetails.Mar);
                dictParams.Add("Apr", scheduleDetails.Apr);
                dictParams.Add("May", scheduleDetails.May);
                dictParams.Add("Jun", scheduleDetails.Jun);
                dictParams.Add("Jul", scheduleDetails.Jul);
                dictParams.Add("Aug", scheduleDetails.Aug);
                dictParams.Add("Sep", scheduleDetails.Sep);
                dictParams.Add("Oct", scheduleDetails.Oct);
                dictParams.Add("Nov", scheduleDetails.Nov);
                dictParams.Add("Dec", scheduleDetails.Dec);
                dictParams.Add("TaskName", scheduleDetails.TaskName);
                dictParams.Add("OptionsetId", scheduleDetails.OptionsetId.ToString());
                dictParams.Add("m_sLoginName", this.loginName);
                dictParams.Add("m_sDataSourceName", this.dataSourceName);
                dictParams.Add("m_iDataSourceId", this.dataSourceId);
                dictParams.Add("cron_expression", scheduleDetails.CronExpression);

                if (scheduleDetails.TaskTypeId.Equals(9) && scheduleDetails.TaskName.Equals("Policy System Update"))
                {
                    dictParams.Add("is_ux_job", 0);
                }
                else
                {
                    dictParams.Add("is_ux_job", 1);
                }                
                dictParams.Add("cron_description", scheduleDetails.CronDescription);
                dictParams.Add("Sub_task_id", scheduleDetails.SubTaskId);
				dictParams.Add("start_date", scheduleDetails.StartDate);
                dictParams.Add("end_date", scheduleDetails.EndDate);
                
                objCommand.CommandText = querySQL;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, querySQL, dictParams);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Claims.Application.RMUtilities.TaskManager.SaveSettings.Error", this.clientId), ex);
            }
        }

        /// <summary>
        /// This method saves the user entered settings in case of Periodical Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SavePeriodicalSettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;
            DbReader objReader = null;
            XmlDocument objXmlDoc;
            XmlElement objTmpElement;
            XmlElement objArgElement;
            string sConfig;
            string[] sArgs = null;
            string sSQL;
            string sModulename;
            string sLangCode;

            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = SetScheduleDetails(p_objXmlDoc, this.languageCode);

                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    sSQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + objSchedule.TaskTypeId.ToString();
                    objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                    if (objReader.Read())
                    {
                        sConfig = objReader.GetString("CONFIG");
                        objXmlDoc = new XmlDocument();
                        objXmlDoc.LoadXml(sConfig);
                        // Prepare the arguments based on the Task Type.
                        SetValuesByTaskType(p_objXmlDoc, ref objSchedule, objXmlDoc, out objTmpElement, out objArgElement, ref sArgs, this.languageCode);
                    }
                    //MGaba2:R7:In case of History Tracking,SysAdmin rights are required
                    //while in case of BES,SysAdmin/SysSecurity both are allowed
                    sModulename = p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText;
                    //changed by nadim for BES                 
                    SaveSettings(objSchedule);
                    //changed by nadim for BES
                }
                else
                {
                    sSQL = "SELECT CONFIG FROM TM_SCHEDULE WHERE SCHEDULE_ID = " + objSchedule.ScheduleId.ToString();
                    objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                    if (objReader.Read())
                    {
                        sConfig = objReader.GetString("CONFIG");
                        objXmlDoc = new XmlDocument();
                        objXmlDoc.LoadXml(sConfig);
                        objSchedule = SetValueForUpdateTask(p_objXmlDoc, objSchedule, objXmlDoc, out objTmpElement, out objArgElement);
                    }
                    //MGaba2:R7:In case of History Tracking,SysAdmin rights are required
                    //while in case of BES,SysAdmin/SysSecurity both are allowed
                    sModulename = p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText;
                    //changed by nadim for BES                 
                    UpdateSettings(objSchedule);
                    //changed by nadim for BES
                }
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Riskmaster.Application.RMUtilities.TaskManager.SavePeriodicalSettings.Error", this.clientId), objException);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
            }
        }

        private ScheduleDetails SetValueForUpdateTask(XmlDocument p_objXmlDoc, ScheduleDetails objSchedule, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            switch (objSchedule.TaskTypeId)
            {
                case TASK_WPA:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

                    objTmpElement = objXmlDoc.CreateElement("Args");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.dataSourceName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.loginName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "password");
                    //psaiteja MITS - 33592 - 08/26/2013
                    //TM Changes for Password
                    objArgElement.InnerText = RMCryptography.EncryptString(this.password);
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = "1";
                    objTmpElement.AppendChild(objArgElement);

                    // The arg mentioned below makes sure that WPA is not running for the infinite time.
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = "1";
                    objTmpElement.AppendChild(objArgElement);

                    //Add by kuladeep for WPA-Cloud-Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);
                    //Add by kuladeep for WPA-Cloud-End
                    //Jira 34767 start 
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Jira 34767 end

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 End

                    objSchedule.Config = objXmlDoc.OuterXml;
                    break;

                case TASK_FINHIST:
                case TASK_BILL:
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

                    objTmpElement = objXmlDoc.CreateElement("Args");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.dataSourceName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.loginName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "password");
                    objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                    objTmpElement.AppendChild(objArgElement);

                    //Add by kuladeep for Cloud-Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);
                    //Add by kuladeep for Cloud-End

                    if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                    {
                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.SetAttribute("type", "user");
                        objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText;
                        objTmpElement.AppendChild(objArgElement);
                    }
                    //Jira 34767 start 
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Jira 34767 end

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 End

                    objSchedule.Config = objXmlDoc.OuterXml;
                    break;
                default:
                    //rkulavil:RMA-49357 starts
                    if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE && objXmlDoc.SelectNodes("//arg")[2] is object)
                    {
                        objXmlDoc.SelectNodes("//arg")[2].InnerText = p_objXmlDoc.SelectSingleNode("//PolicySystems").InnerText;
                        objXmlDoc.SelectNodes("//arg")[6].InnerText = p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText;
                    }
                    //rkulavil:RMA-49357 ends

                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 End

                    objSchedule.Config = objXmlDoc.OuterXml;
                    //Jira 34767 end
                    break;
            }

            return objSchedule;
        }

        private void SetValuesByTaskType(XmlDocument p_objXmlDoc, ref ScheduleDetails objSchedule, XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement, ref string[] sArgs, string m_langCode)
        {
            switch (objSchedule.TaskTypeId)
            {
                case TASK_WPA:
                    objTmpElement = objXmlDoc.CreateElement("Args");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.dataSourceName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.loginName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "password");
                    //TM Changes for Password
                    //psaiteja MITS - 33592 - 08/26/2013
                    objArgElement.InnerText = RMCryptography.EncryptString(this.password);
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = "1";
                    objTmpElement.AppendChild(objArgElement);

                    // The arg mentioned below makes sure that WPA is not running for the infinite time.
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = "1";
                    objTmpElement.AppendChild(objArgElement);

                    //Add by kuladeep for WPA-Cloud-Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");//psharma206
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);
                    //Add by kuladeep for WPA-Cloud-End
                    //Jira 34767 start 

                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Jira 34767 end

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 Start

                    objSchedule.Config = objXmlDoc.OuterXml;
                    break;
                case TASK_FINHIST:
                case TASK_BILL:
                    objTmpElement = objXmlDoc.CreateElement("Args");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.dataSourceName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = this.loginName;
                    objTmpElement.AppendChild(objArgElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "password");
                    objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                    objTmpElement.AppendChild(objArgElement);

                    //Add by kuladeep for Cloud-Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");
                    objArgElement.InnerText = Convert.ToString(this.clientId);
                    objTmpElement.AppendChild(objArgElement);
                    //Add by kuladeep for Cloud-End

                    if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                    {
                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.SetAttribute("type", "user");
                        objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText;
                        objTmpElement.AppendChild(objArgElement);
                    }
                    //Jira 34767 start 
                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Jira 34767 end

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 End

                    objSchedule.Config = objXmlDoc.OuterXml;
                    break;
                default:

                    if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE)
                    {
                        objTmpElement = objXmlDoc.CreateElement("Args");
                        objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = this.dataSourceName;
                        objTmpElement.AppendChild(objArgElement);

                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = this.loginName;
                        objTmpElement.AppendChild(objArgElement);

                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//PolicySystems").InnerText;
                        objTmpElement.AppendChild(objArgElement);

                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = "0";
                        objTmpElement.AppendChild(objArgElement);
                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = "false";
                        objTmpElement.AppendChild(objArgElement);

                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.SetAttribute("type", "print");
                        // We will replace the jobid with the actual value from the 
                        // Task Manager Service at runtime, once it is available.
                        objArgElement.InnerText = "-j jobid";
                        objTmpElement.AppendChild(objArgElement);
                        objArgElement = objXmlDoc.CreateElement("arg");
                        if (!string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText))
                            objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText, m_langCode, this.clientId, this.configKeys, this.connectionStrings));//nagarwal42 RMA-48028
                        objTmpElement.AppendChild(objArgElement);
                        objSchedule.Config = objXmlDoc.OuterXml;

                    }
                    //mbegum6 for RMA-66072  - end 
                    
                    else if (p_objXmlDoc.SelectSingleNode("//bParams").InnerText != "") // Not a DI task.
                    {
                        objTmpElement = objXmlDoc.CreateElement("Args");
                        objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                        sArgs = p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
                        for (int count = 0; count < sArgs.Length; count++)
                        {
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = sArgs[count];
                            objTmpElement.AppendChild(objArgElement);
                        }
                    }
                    //Jira 34767 start 
                    objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                    objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailSend");
                    objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);

                    //RMA-41019 start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailTaskStatus");
                    objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //RMA-41019 end

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EmailToAddr");
                    objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Jira 34767 end

                    //Sdalvi3 59378 Start
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "JobFilesSend");
                    objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, this.clientId).ToString();
                    objTmpElement.AppendChild(objArgElement);
                    //Sdalvi3 59378 End

                    objSchedule.Config = objXmlDoc.OuterXml;
                    break;
            }
        }

        private ScheduleDetails SetScheduleDetails(XmlDocument p_objXmlDoc, string m_langCode)
        {
            ScheduleDetails objSchedule = new ScheduleDetails();
            if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
            {
                objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
            }
            //JIRA 34767 start
            if (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != ""))
            {
                objSchedule.EmailSend = true;
            }
            else
            {
                objSchedule.EmailSend = false;
            }

            //RMA-41019 start
            if (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != ""))
            {
                objSchedule.EmailTaskStatus = 0;
            }
            else
            {
                objSchedule.EmailTaskStatus = 1;
            }
            //RMA-41019 end
            if (p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null)
            {
                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText;
            }
            else
            {
                objSchedule.EmailToUser = string.Empty;
            }

            //Sdalvi3 59378 Start
            if (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != ""))
            {
                objSchedule.JobFilesSend = true;
            }
            else
            {
                objSchedule.JobFilesSend = false;
            }
            //Sdalvi3 59378 End

            //JIRA 34767 end
            objSchedule.ScheduleState = 1;
            objSchedule.ScheduleTypeId = 2;
            objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
            objSchedule.IntervalTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//IntervalTypeId").InnerText);
            objSchedule.Interval = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Interval").InnerText);
            objSchedule.TrigDirectory = "";
            objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
            objSchedule.DayOfMonth = 0;
            //nagarwal42 RMA-44284 starts
            string nextrundttm = Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, this.clientId, this.configKeys, this.connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
            objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);
            //nagarwal42 RMA-44284 ends
            objSchedule.FinalRunDTTM = "";

            //Adding subtask name with Task name : ukusvaha
            if (p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel") != null && (p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText != "None" && p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText.Trim() != ""))
            {
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//TaskName").InnerText + " - " + p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText;
            }
            else
            {
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;
            }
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
            return objSchedule;
        }

        private void CreateProcessOverviewDiary(XmlDocument xmlDocument, XmlDocument xmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = xmlDoc.CreateElement("Args");
            xmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "OverDueDays");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//OverDueDays").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "CreateSysDiary");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//CreateSysDiary").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "SendEmailNotify");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//SendEmailNotify").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "BothDiaryAndEmail");
            objArgElement.InnerText = xmlDocument.SelectSingleNode("//BothDiaryAndEmail").InnerText;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = xmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private void CreateAutoMailMerge(XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "AutoMerge");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private void CreateOSHA(XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            object oSMTP = DbFactory.ExecuteScalar(this.dataBaseConnstring, "SELECT SMTP_SERVER FROM SYS_PARMS");
            objArgElement.InnerText = oSMTP.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = RMConfigurationManager.GetAppSetting(this.configKeys, "SMDataPath");
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "connectionstring");
            objArgElement.InnerText = RMCryptography.EncryptString(this.ConnectionString);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "connectionstring");
            objArgElement.InnerText = RMCryptography.EncryptString(this.dataBaseConnstring);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }

        private void SetParameters(XmlDocument objXmlDoc, out XmlElement objTmpElement, out XmlElement objArgElement)
        {
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.dataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = this.loginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(this.password);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = Convert.ToString(this.clientId);
            objTmpElement.AppendChild(objArgElement);
        }
    }
}