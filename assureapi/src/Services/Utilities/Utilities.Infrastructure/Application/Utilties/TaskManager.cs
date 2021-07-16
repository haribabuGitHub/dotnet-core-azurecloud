using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Security.Encryption;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using Claims.Cache;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Claims.Models;
using Conversion = Claims.Common.Conversion;
using RMConfigurationManager = Claims.Common.RMConfigurationManager;
using RMConfigurator = Claims.Common.RMConfigurator;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    public class TaskManager
    {
        #region Constructor
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objUserLogin"></param>
        /// <param name="ClientId"></param>
        public TaskManager(UserLogin p_objUserLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectionString = ConnectionStringKeys.TaskManagerDataSource;
            m_sConnectionStrSecurity = ConnectionStringKeys.RMXSecurity;
            m_sDataSourceName = p_objUserLogin.objRiskmasterDatabase.DataSourceName;
            m_sDbUserName = p_objUserLogin.objRiskmasterDatabase.RMUserId;
            m_sLoginName = p_objUserLogin.LoginName;
            m_sPassword = p_objUserLogin.Password;
            m_sDbConnstring = p_objUserLogin.objRiskmasterDatabase.ConnectionString;            
            m_iClientId = p_iClientId;
            m_iDataSourceId = p_objUserLogin.objRiskmasterDatabase.DataSourceId;
            m_langCode = p_objUserLogin.objUser.NlsCode.ToString();
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        public TaskManager(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sConnectionString = ConnectionStringKeys.TaskManagerDataSource;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
        }
        #endregion

        # region private variables
        string m_sAdminDbConnstring = string.Empty;
        string m_sAdminUserName = string.Empty;
        string m_sAdminPassword = string.Empty;
        readonly string m_sDbConnstring = string.Empty;
        readonly string m_sDbUserName = string.Empty;
        readonly string m_sConnectionStrSecurity = string.Empty;
        readonly string m_sConnectionString;
        readonly string m_sLoginName = String.Empty;
        string m_sPassword = String.Empty;
        readonly string m_sDataSourceName = String.Empty;
        readonly int m_iClientId = 0;
        const int TASK_WPA = 1;
        const int TASK_FINHIST = 2;
        const int TASK_BILL = 3;
        const string TASK_PRINT_SCH_CHECK_BATCH = "PrintCheckBatch";
        const string TASK_NOTIFY_DIARY = "ProcessOverDueDiary";  
        const string TASK_BES = "BES";
        const string TASK_HIST_TRACK = "HistoryTracking"; 
        const string TASK_BATCH_PRINT = "PrintBatchFroi"; 
        const string TASK_POLICY_SYSTEM_UPDATE = "PolicySystemUpdate";
        const string TASK_AUTO_MAIL_MERGE = "AutoMailMerge";
        const string TASK_CURRENCY_EXCHANGE_INTERFACE = "CurrencyExchangeInterface";
        const string TASK_CLAIM_BALANCING = "ClaimBalancing";
        const string RMX_TM_PWD = "NOPWD4TM";
        const string TASK_FAS = "FASScheduler";
        const string TASK_RESERVE_BALANCE = "Resbal";
        const string TASK_WCRECALC_UTILITY = "Wcrecalc";         
        const string TASK_OSHA = "OSHA"; 
        const string TASK_OSHA_REPORTS = "OSHA Reports";        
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
        const string TASK_MERGE_RTFTODOC = "Merge_RtfToDoc";
        const string TASK_IMPORT_TOOLS = "ImportTools";
        # endregion
        string sClmStatusLst = string.Empty;
        string sClmTypeLst = string.Empty;
        readonly int m_iDataSourceId = default(int);
        readonly string m_langCode = string.Empty;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;
        #region Properties
        public string ConnectionString
        {
            get
            {
                return m_sConnectionString;
            }
        }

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
                if (!string.IsNullOrEmpty(this.m_sDbConnstring))
                {   
                    string sql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME= 'MULTI_COVG_CLM'";
                    using (DbReader dbReader = DbFactory.GetDbReader(this.m_sDbConnstring, sql))
                    {
                        return dbReader.Read() ? dbReader.GetString("STR_PARM_VALUE") : "0";
                    }
                }
                else
                {
                    return "0";
                }
            }
        }

        #endregion

        #region Public Functions

        /// <summary>
        /// This method saves the user entered settings in case of OneTime Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SaveOneTimeSettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;                        
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = new ScheduleDetails();
                if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
                {
                    objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
                }
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 1;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;

                string nextrundttm = Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);
                objSchedule.FinalRunDTTM = "";
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel") != null && (p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText != "None" && p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText.Trim() != "")
                    ? p_objXmlDoc.SelectSingleNode("//TaskName").InnerText + " - " + p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText
                    : p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;
                objSchedule.EmailSend = p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != "");

                objSchedule.EmailTaskStatus = p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != "")
                    ? 0
                    : 1;
                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null
                    ? p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText
                    : string.Empty;

                objSchedule.JobFilesSend = p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != "");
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

                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    SaveScheduleTaskTypeSettings(objSchedule, p_objXmlDoc);                    
                }
                else
                {
                    SaveScheduleTaskTypeOtherSettings(objSchedule,p_objXmlDoc);
                }
            }           
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveOneTimeSettings.Error", m_iClientId), objException);
            }            
        }

        /// <summary>
        /// SaveScheduleTaskTypeSettings
        /// </summary>
        /// <param name="sSQL"></param>
        /// <param name="objSchedule"></param>
        /// <param name="p_objXmlDoc"></param>
        public void SaveScheduleTaskTypeSettings(ScheduleDetails objSchedule, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            XmlDocument objXmlDoc = null;
            string sConfig = "";
            string sSQL = "";
            string sModulename = string.Empty;

            sSQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + objSchedule.TaskTypeId.ToString();

            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    sConfig = objReader.GetString("CONFIG");
                    objXmlDoc = new XmlDocument();
                    objXmlDoc.LoadXml(sConfig);

                    switch (objSchedule.TaskTypeId)
                    {
                        case TASK_WPA:
                            objTmpElement = objXmlDoc.CreateElement("Args");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sDataSourceName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sLoginName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "password");
                            objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = "1";
                            objTmpElement.AppendChild(objArgElement);

                            // The arg mentioned below makes sure that WPA is not running for the infinite time.
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = "1";
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "clientid");
                            objArgElement.InnerText = Convert.ToString(m_iClientId);
                            objTmpElement.AppendChild(objArgElement);
                            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailSend");
                            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailTaskStatus");
                            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailToAddr");
                            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                            objTmpElement.AppendChild(objArgElement);
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "JobFilesSend");
                            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);
                            objSchedule.Config = objXmlDoc.OuterXml;
                            break;
                        case TASK_FINHIST:
                        case TASK_BILL:
                            objTmpElement = objXmlDoc.CreateElement("Args");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                            
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sDataSourceName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sLoginName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "password");
                            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "clientid");
                            objArgElement.InnerText = Convert.ToString(m_iClientId);
                            objTmpElement.AppendChild(objArgElement);

                            if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                            {
                                objArgElement = objXmlDoc.CreateElement("arg");
                                objArgElement.SetAttribute("type", "user");
                                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText;
                                objTmpElement.AppendChild(objArgElement);
                            }

                            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailSend");
                            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailTaskStatus");
                            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                            objTmpElement.AppendChild(objArgElement);
                            
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailToAddr");
                            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "JobFilesSend");
                            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objSchedule.Config = objXmlDoc.OuterXml;
                            break;

                        default:
                            SaveScheduleTaskTypeDefaultSettings(objSchedule, p_objXmlDoc, objXmlDoc);                           
                            break;
                    }

                }
            }

            sModulename = p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText;
            bool dbaRequired = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configKeys, "IsDBARequired", m_sDbConnstring, m_iClientId));

            if (sModulename == TASK_BES || (sModulename == TASK_HIST_TRACK && p_objXmlDoc.SelectSingleNode("//SubTaskValue").InnerText != "2" && dbaRequired && DbFactory.GetDbConnection(m_sDbConnstring).DatabaseType != eDatabaseType.DBMS_IS_ORACLE) || string.Equals(sModulename, TASK_CLAIM_BALANCING, StringComparison.OrdinalIgnoreCase))
            {
                if (IsLoginAdmin(sModulename))
                {
                    SaveSettings(objSchedule);
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.IsloginAdmin.Error", m_iClientId), sModulename));
                }
            }
            else
                SaveSettings(objSchedule);
        }

        public void SaveScheduleTaskTypeDefaultSettings(ScheduleDetails objSchedule, XmlDocument p_objXmlDoc, XmlDocument objXmlDoc)
        {   
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (!object.ReferenceEquals(p_objXmlDoc.SelectSingleNode("//IsDataIntegratorTask"), null) && p_objXmlDoc.SelectSingleNode("//IsDataIntegratorTask").InnerText == "-1" && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != "ImportPackage" && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_PRINT_SCH_CHECK_BATCH && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_POLICY_SYSTEM_UPDATE && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_CLAIM_BALANCING && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_CURRENCY_EXCHANGE_INTERFACE && p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText != TASK_DateValidation && p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText != TASK_ClaimDeletionTool && p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText != TASK_WordMergeDocToDocx && p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_IMPORT_TOOLS)
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);

                objSchedule.OptionsetId = iOptionsetId;

                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "di");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-o " + p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = "-c " + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);
            }
            else if (p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_DateValidation || p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_ClaimDeletionTool || p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_WordMergeDocToDocx || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_SCH_CHECK_BATCH || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BATCH_PRINT || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FAS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_IMPORT_TOOLS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_NOTIFY_DIARY)
            {
                SetTaskNameAttribute(objSchedule, objXmlDoc, p_objXmlDoc);                
            }
            
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_VIEWPOST)
            {
                CreatesAmaliViewpostOption(objXmlDoc, p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI ? "subpro" : "VIEWPOST");
            }

            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_Comments2EnhcNotes || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_MERGE_RTFTODOC || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BES || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == "ImportPackage" || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTO_MAIL_MERGE)
            {
                SetSystemModuleNameMoreAttribute(objSchedule,objXmlDoc, p_objXmlDoc);
            }

            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == "ImportPackage" || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTO_MAIL_MERGE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_RESERVE_BALANCE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_WCRECALC_UTILITY || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_EXEC_SUMM || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_OSHA)
            {
                SetSystemModuleNameAttribute(objSchedule, objXmlDoc, p_objXmlDoc);                
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_REGULAR_EOB_BATCH || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTOFUNDSBATCH || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOWNSIZEUTILITY || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPSIZEUtility || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FDFToPDFConverter || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPDATERECENTEVENTS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOCTORTF)
            {
                SetModuleNameAttribute(objXmlDoc, p_objXmlDoc);                
            }
            else // Not a DI task.
            {
                SetSystemArgNameAttribute(objXmlDoc, p_objXmlDoc);                
            }            
            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailSend");
            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailTaskStatus");
            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailToAddr");
            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "JobFilesSend");
            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objSchedule.Config = objXmlDoc.OuterXml;

        }

        public void SetTaskNameAttribute(ScheduleDetails objSchedule,XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

           if (p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_DateValidation)
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);
                objSchedule.OptionsetId = iOptionsetId;

                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-oi" + p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "taskmanagertool");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_ClaimDeletionTool)
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);
                objSchedule.OptionsetId = iOptionsetId;

                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-oi" + p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "taskmanagertool");
                objArgElement.InnerText = "-jbjobid";
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//TaskNameLabel").InnerText == TASK_WordMergeDocToDocx)
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);
                objSchedule.OptionsetId = iOptionsetId;

                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "taskmanagertool");
                // We will replace the jobid with the actual value from the 
                // Task Manager Service at runtime, once it is available.
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_SCH_CHECK_BATCH)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "print");
                // We will replace the jobid with the actual value from the 
                // Task Manager Service at runtime, once it is available.
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "user");
                    objArgElement.InnerXml = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerXml;
                    objTmpElement.AppendChild(objArgElement);
                }

                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BATCH_PRINT)//for TASK_BATCH_PRINT PRINT
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IsFroiBatch").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IsAcordBatch").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

            }
           else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FAS)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                m_sPassword = "-rp" + RMX_TM_PWD;
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimTypeCode");

                if (p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']") != null)
                {
                    objArgElement.InnerText = "-ny" + p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']").InnerText;
                }
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimStatusCode");
                if (p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedComponents']") != null)
                {
                    objArgElement.InnerText = "-ns" + p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedComponents']").InnerText;
                }
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "FASFromDate");
                objArgElement.InnerText = "-nf" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//FASFromDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "FASToDate");
                objArgElement.InnerText = "-nt" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//FASToDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UFromDate");
                objArgElement.InnerText = "-nm" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//UFromDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UToDate");
                objArgElement.InnerText = "-nn" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//UToDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_IMPORT_TOOLS)
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);
                objSchedule.OptionsetId = iOptionsetId;
                this.ScheduleImportToolTask(objXmlDoc, p_objXmlDoc);
                objSchedule.Config = objXmlDoc.OuterXml;
            }
           else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE)
            {
                SettingsForSaveCurrencyExchangeInterface(p_objXmlDoc, objXmlDoc, ref objTmpElement, ref objArgElement);
            }
           else 
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "OverDueDays");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//OverDueDays").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "CreateSysDiary");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//CreateSysDiary").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "SendEmailNotify");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//SendEmailNotify").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "BothDiaryAndEmail");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//BothDiaryAndEmail").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                objSchedule.Config = objXmlDoc.OuterXml;


            }
        }

        public void SetSystemModuleNameAttribute(ScheduleDetails objSchedule,XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING)
            {   
                //Ankit Start for Point Balancing
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                m_sPassword = "-rp" + RMX_TM_PWD;
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "policySystem");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//PolicySystemsClaimsBalancing").InnerText;
                objTmpElement.AppendChild(objArgElement);

                if (string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//ClmBalanceDate").InnerText))
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClmBalanceDate");
                    objArgElement.InnerText = "0";
                    objTmpElement.AppendChild(objArgElement);

                }
                else
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClmBalanceDate");
                    objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//ClmBalanceDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                    objTmpElement.AppendChild(objArgElement);
                }

                if (string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//ClaimBalance/ClaimType").Attributes["codeid"].Value))
                {

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClaimType");
                    objArgElement.InnerText = "0";
                    objTmpElement.AppendChild(objArgElement);
                }
                else
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClaimType");
                    objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//ClaimBalance/ClaimType").Attributes["codeid"].Value;
                    objTmpElement.AppendChild(objArgElement);
                }


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText != ""
                    ? "-au" + p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText
                    : p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                m_sAdminUserName = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText != ""
                    ? RMCryptography.EncryptString("-ap" + p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText)
                    : RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText);
                m_sAdminPassword = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText;

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "print");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }            
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_RESERVE_BALANCE)
            {
                this.GetUserDateFormat(p_objXmlDoc);
                this.CreateResbalOption(objXmlDoc, p_objXmlDoc);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_WCRECALC_UTILITY)
                this.CreateWcRecalcOption(objXmlDoc, p_objXmlDoc);
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_EXEC_SUMM)
                this.CreateExecSummOption(objXmlDoc);
            else 
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                object oSMTP = DbFactory.ExecuteScalar(m_sDbConnstring, "SELECT SMTP_SERVER FROM SYS_PARMS");
                objArgElement.InnerText = oSMTP.ToString();
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = RMConfigurationManager.GetAppSetting(configKeys, "SMDataPath");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "connectionstring");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sConnectionString);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "connectionstring");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sDbConnstring);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

            }
        }

        public void SetModuleNameAttribute(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_REGULAR_EOB_BATCH)
            { 
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ProcessManualcheckFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//ProcessManualcheckFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimStatuses");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimStatuses").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IgnoreCheckNoforNonZeroPymnts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IgnoreCheckNoforNonZeroPymnts").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeEFTPymnts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeEFTPymnts").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimTypes");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimTypes").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimPolicyLOBs");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimPolicyLOBs").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                string sNoOfDays = "1";
                if (!p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Equals(string.Empty))
                    sNoOfDays = p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim();
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = sNoOfDays;
                objTmpElement.AppendChild(objArgElement);

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTOFUNDSBATCH)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "AutoCheckBatch");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeCombinedPyasFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeCombinedPyasFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UseAdjusterLimitFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UseAdjusterLimitFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeAccounts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeAccounts").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeDistributiontypes");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//IncludeDistributiontypes").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC)
            {
                UpdateGmailSyncTask(p_objXmlDoc, ref objXmlDoc);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOWNSIZEUTILITY)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fp" + (p_objXmlDoc.SelectSingleNode("//control[@name='DownsizeFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sf" + (p_objXmlDoc.SelectSingleNode("//control[@name='SingleFileName']").InnerText);
                objTmpElement.AppendChild(objArgElement);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPSIZEUtility)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-dr" + '"' + (p_objXmlDoc.SelectSingleNode("//DriversOption").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-tn" + (p_objXmlDoc.SelectSingleNode("//control[@name='TNSService']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sr" + (p_objXmlDoc.SelectSingleNode("//control[@name='Server']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-db" + (p_objXmlDoc.SelectSingleNode("//control[@name='Database']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-du" + (p_objXmlDoc.SelectSingleNode("//control[@name='UserName']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-dp" + RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText);
                objTmpElement.AppendChild(objArgElement);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FDFToPDFConverter)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='NumberofRecords']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='Duration']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//DurationorRecords").InnerText;
                objTmpElement.AppendChild(objArgElement);

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPDATERECENTEVENTS)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");

                string sLoginName = p_objXmlDoc.SelectSingleNode("//control[@name='UserId']").InnerText;
                int iUserId = GetUserIdForLoginName(sLoginName);
                if (iUserId > 0)
                {
                    objArgElement.InnerText = iUserId.ToString();
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveOneTimeSettings.UserNameError", m_iClientId), sLoginName));
                }

                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='RecordId']").InnerText;
                objTmpElement.AppendChild(objArgElement);
            }
            else
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sl" + '"' + (p_objXmlDoc.SelectSingleNode("//Serverlist").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fs" + (p_objXmlDoc.SelectSingleNode("//control[@name='SourceFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fd" + (p_objXmlDoc.SelectSingleNode("//control[@name='DestFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-db" + '"' + (p_objXmlDoc.SelectSingleNode("//control[@name='DbServer']").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);
            }

        }

        public void SetSystemModuleNameMoreAttribute(ScheduleDetails objSchedule, XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_Comments2EnhcNotes || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_MERGE_RTFTODOC)
              {                
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BES || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == "ImportPackage")
            {
                SetImportPackageAttribute(objSchedule, objXmlDoc, p_objXmlDoc);                
            }
            
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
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
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                if (!string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText))
                    objArgElement.InnerText = Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;


            }
            else 
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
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
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                objSchedule.Config = objXmlDoc.OuterXml;

            }
        }

        public void SetImportPackageAttribute(ScheduleDetails objSchedule, XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            LocalCache objCache = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BES || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK)
            {   
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                m_sPassword = "-rp" + RMX_TM_PWD;
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText != ""
                    ? "-au" + p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText
                    : p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                m_sAdminUserName = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText != ""
                    ? RMCryptography.EncryptString("-ap" + p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText)
                    : RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText);
                m_sAdminPassword = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText;
                objTmpElement.AppendChild(objArgElement);
                //Adding argument for subtask . It is applicable only for history tracking.
                if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "subTaskType");
                    objArgElement.InnerText = "-st" + p_objXmlDoc.SelectSingleNode("//SubTaskValue").InnerText;
                    objTmpElement.AppendChild(objArgElement);
                }

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

            }
            else
            {
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-a" + objCache.GetShortCode(Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ImportPackage/FuncType").Attributes["codeid"].Value));
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-b" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-c" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-d" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim();
                objTmpElement.AppendChild(objArgElement);

                byte[] bytes = Convert.FromBase64String(p_objXmlDoc.SelectSingleNode("//ImportPackage/Base64Content").InnerText);
                RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                if (File.Exists(objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText))
                {
                    File.Delete(objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText);
                }
                File.WriteAllBytes(objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText, bytes);
                int iRowId = CommonFunctions.InsertFileIntoDB(p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim(), objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText.Trim(), m_sDbConnstring, m_iClientId);

                if (File.Exists(objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText))
                {
                    File.Delete(objRMConfig.TempPath + "\\packageimport\\" + p_objXmlDoc.SelectSingleNode("//ImportPackage/FileName").InnerText);
                }
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-e" + iRowId;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-f" + m_iClientId;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "print");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
        }

        public void SetSystemArgNameAttribute(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            string[] sArgs = null;

            if (p_objXmlDoc.SelectSingleNode("//bParams").InnerText != "")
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
        }

        public void SaveScheduleTaskTypeOtherSettings(ScheduleDetails objSchedule, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;            
            string sConfig = "";
            string sSQL = "";
            string sModulename = string.Empty;
            XmlDocument objXmlDoc = null;
            sSQL = "SELECT CONFIG FROM TM_SCHEDULE WHERE SCHEDULE_ID = " + objSchedule.ScheduleId.ToString();

            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    sConfig = objReader.GetString("CONFIG");
                    objXmlDoc = new XmlDocument();
                    objXmlDoc.LoadXml(sConfig);

                    switch (objSchedule.TaskTypeId)
                    {
                        case TASK_WPA:
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

                            objTmpElement = objXmlDoc.CreateElement("Args");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sDataSourceName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sLoginName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "password");

                            objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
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
                            objArgElement.InnerText = Convert.ToString(m_iClientId);
                            objTmpElement.AppendChild(objArgElement);


                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailSend");
                            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);


                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailTaskStatus");
                            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailToAddr");
                            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "JobFilesSend");
                            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);

                            objSchedule.Config = objXmlDoc.OuterXml;
                            break;

                        case TASK_FINHIST:
                        case TASK_BILL:
                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

                            objTmpElement = objXmlDoc.CreateElement("Args");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sDataSourceName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.InnerText = m_sLoginName;
                            objTmpElement.AppendChild(objArgElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "password");
                            objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                            objTmpElement.AppendChild(objArgElement);

                            //Add by kuladeep for WPA-Cloud-Start
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "clientid");
                            objArgElement.InnerText = Convert.ToString(m_iClientId);
                            objTmpElement.AppendChild(objArgElement);


                            if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                            {
                                objArgElement = objXmlDoc.CreateElement("arg");
                                objArgElement.SetAttribute("type", "user");
                                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText;
                                objTmpElement.AppendChild(objArgElement);
                            }

                            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
                            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
                            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailSend");
                            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);


                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailTaskStatus");
                            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
                            objTmpElement.AppendChild(objArgElement);


                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "EmailToAddr");
                            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
                            objTmpElement.AppendChild(objArgElement);


                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "JobFilesSend");
                            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
                            objTmpElement.AppendChild(objArgElement);


                            objSchedule.Config = objXmlDoc.OuterXml;
                            break;
                        default:
                            SaveScheduleTaskTypeDefaultOtherSettings(objSchedule, objXmlDoc, p_objXmlDoc);                            
                            break;
                    }
                }
            }            

            sModulename = p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText;
            bool dbaRequired = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting(configKeys, "IsDBARequired", m_sDbConnstring, m_iClientId));

            if (sModulename == TASK_BES || (sModulename == TASK_HIST_TRACK && p_objXmlDoc.SelectSingleNode("//SubTaskValue").InnerText != "2" && dbaRequired && DbFactory.GetDbConnection(m_sDbConnstring).DatabaseType != eDatabaseType.DBMS_IS_ORACLE))
            {
                if (IsLoginAdmin(sModulename))
                {
                    UpdateSettings(objSchedule);
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.IsloginAdmin.Error", m_iClientId), sModulename));
                }
            }
            else
                UpdateSettings(objSchedule);

        }

        public void SaveScheduleTaskTypeDefaultOtherSettings(ScheduleDetails objSchedule, XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            // Check if it a Data Integrator task.
            if (p_objXmlDoc.SelectSingleNode("//IsDataIntegratorTask").InnerText != "-1")
            {
                if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BES || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FAS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BATCH_PRINT || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTOFUNDSBATCH)
                {
                    SetSystemModuleNameAttributeOther(objSchedule, p_objXmlDoc, objXmlDoc);
                }
                else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_RESERVE_BALANCE)
                {
                    this.UpdateResbalOption(objXmlDoc, p_objXmlDoc);
                }
                else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_WCRECALC_UTILITY)
                    this.UpdateWcRecalcOption(objXmlDoc, p_objXmlDoc);
                else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_EXEC_SUMM)
                    this.UpdateExecSummOption(objXmlDoc);

                else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_REGULAR_EOB_BATCH || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOWNSIZEUTILITY || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPSIZEUtility || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FDFToPDFConverter || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPDATERECENTEVENTS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOCTORTF)
                {
                    SetModuleNameAttributeOther(objSchedule, p_objXmlDoc, objXmlDoc);                   
                }                
                ////END VB
                else
                {
                    SetOtherArgAttribute(objXmlDoc, p_objXmlDoc);                    
                }
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_SCH_CHECK_BATCH || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_IMPORT_TOOLS || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_VIEWPOST)
            {
                SetSystemArgNameAttributeOther(objSchedule, p_objXmlDoc, objXmlDoc);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE && !object.ReferenceEquals(objXmlDoc.SelectNodes("//arg")[2], null))
            {
                objXmlDoc.SelectNodes("//arg")[2].InnerText = p_objXmlDoc.SelectSingleNode("//PolicySystems").InnerText;
                objXmlDoc.SelectNodes("//arg")[6].InnerText = p_objXmlDoc.SelectSingleNode("//dtActivity").InnerText;
            }
                       

            objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//EmailNotificationArgs"));
            objTmpElement = objXmlDoc.CreateElement("EmailNotificationArgs");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailSend");
            objArgElement.InnerText = "-ES " + Conversion.ConvertBoolToInt(objSchedule.EmailSend, m_iClientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailTaskStatus");
            objArgElement.InnerText = "-ETT " + objSchedule.EmailTaskStatus.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "EmailToAddr");
            objArgElement.InnerText = "-EToAdd " + objSchedule.EmailToUser.ToString();
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "JobFilesSend");
            objArgElement.InnerText = "-JFS " + Conversion.ConvertBoolToInt(objSchedule.JobFilesSend, m_iClientId).ToString();
            objTmpElement.AppendChild(objArgElement);

            objSchedule.Config = objXmlDoc.OuterXml;
        }

        public void SetSystemArgNameAttributeOther(ScheduleDetails objSchedule,XmlDocument p_objXmlDoc, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_SCH_CHECK_BATCH)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "print");
                // We will replace the jobid with the actual value from the 
                // Task Manager Service at runtime, once it is available.
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                if (p_objXmlDoc.SelectSingleNode("//UserArguments").InnerText != "")
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "user");
                    objArgElement.InnerXml = p_objXmlDoc.SelectSingleNode("//UserArguments").InnerXml;
                    objTmpElement.AppendChild(objArgElement);
                }
                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE)
            {
                SettingsForSaveCurrencyExchangeInterface(p_objXmlDoc, objXmlDoc, ref objTmpElement, ref objArgElement);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC)
            {
                UpdateGmailSyncTask(p_objXmlDoc, ref objXmlDoc, true);
            }            
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_VIEWPOST)
            {
                CreatesAmaliViewpostOption(objXmlDoc, p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_SUBPROAMALI ? "subpro" : "VIEWPOST");
            }
            else
            {
                int iOptionsetId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//OptionsetId").InnerText);
                objSchedule.OptionsetId = iOptionsetId;
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                this.ScheduleImportToolTask(objXmlDoc, p_objXmlDoc);
                objSchedule.Config = objXmlDoc.OuterXml;
            }
        }

        public void SetModuleNameAttributeOther(ScheduleDetails objSchedule,XmlDocument p_objXmlDoc, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            string sLangCode = string.Empty;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_PRINT_REGULAR_EOB_BATCH)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ProcessManualcheckFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//ProcessManualcheckFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimStatuses");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimStatuses").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IgnoreCheckNoforNonZeroPymnts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IgnoreCheckNoforNonZeroPymnts").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeEFTPymnts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeEFTPymnts").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimTypes");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimTypes").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ExcludeClaimPolicyLOBs");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//ExcludeClaimPolicyLOBs").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                string sNoOfDays = "1";
                if (!p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Equals(string.Empty))
                    sNoOfDays = p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim();
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = sNoOfDays;
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_DOWNSIZEUTILITY)
            {

                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fp" + (p_objXmlDoc.SelectSingleNode("//control[@name='DownsizeFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sf" + (p_objXmlDoc.SelectSingleNode("//control[@name='SingleFileName']").InnerText);
                objTmpElement.AppendChild(objArgElement);
                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPSIZEUtility)
            {

                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-dr" + '"' + (p_objXmlDoc.SelectSingleNode("//DriversOption").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-tn" + (p_objXmlDoc.SelectSingleNode("//control[@name='TNSService']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sr" + (p_objXmlDoc.SelectSingleNode("//control[@name='Server']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-db" + (p_objXmlDoc.SelectSingleNode("//control[@name='Database']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-du" + (p_objXmlDoc.SelectSingleNode("//control[@name='UserName']").InnerText);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-dp" + RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText);
                objTmpElement.AppendChild(objArgElement);
                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING)
            {
                BindClaimBalDataForEdit(ref p_objXmlDoc, ref objXmlDoc, sLangCode, true);
                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_GMAILSYNC)
            {
                UpdateGmailSyncTask(p_objXmlDoc, ref objXmlDoc, true);
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FDFToPDFConverter)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='NumberofRecords']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='Duration']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//DurationorRecords").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_UPDATERECENTEVENTS)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='UserId']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//control[@name='RecordId']").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else 
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-sl" + '"' + (p_objXmlDoc.SelectSingleNode("//Serverlist").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fs" + (p_objXmlDoc.SelectSingleNode("//control[@name='SourceFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-fd" + (p_objXmlDoc.SelectSingleNode("//control[@name='DestFileLocation']").InnerText).Replace(@"\", @"\\");
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-db" + '"' + (p_objXmlDoc.SelectSingleNode("//control[@name='DbServer']").InnerText) + '"';
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
        }

        public void SetSystemModuleNameAttributeOther(ScheduleDetails objSchedule, XmlDocument p_objXmlDoc, XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;

            if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BES || p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                m_sPassword = "-rp" + RMX_TM_PWD;
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "user");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText != ""
                    ? "-au" + p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText
                    : p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                m_sAdminUserName = p_objXmlDoc.SelectSingleNode("//AdminLogin").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.SetAttribute("role", "admin");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText != ""
                    ? RMCryptography.EncryptString("-ap" + p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText)
                    : RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText);
                m_sAdminPassword = p_objXmlDoc.SelectSingleNode("//AdminPassword").InnerText;
                objTmpElement.AppendChild(objArgElement);
                if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_HIST_TRACK)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "subTaskType");
                    objArgElement.InnerText = "-st" + p_objXmlDoc.SelectSingleNode("//SubTaskValue").InnerText;
                    objTmpElement.AppendChild(objArgElement);
                }

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_FAS)//FOR FAS 
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ds" + m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ru" + m_sLoginName;
                objTmpElement.AppendChild(objArgElement);



                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                m_sPassword = "-rp" + RMX_TM_PWD;
                objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimTypeCode");

                if (p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']") != null)
                {
                    objArgElement.InnerText = "-ny" + p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedCTypeComponents']").InnerText
;
                }
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ClaimStatusCode");
                if (p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedComponents']") != null)
                {
                    objArgElement.InnerText = "-ns" + p_objXmlDoc.SelectSingleNode("//control[@name='txtRelatedComponents']").InnerText
;
                }
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "FASFromDate");
                objArgElement.InnerText = "-nf" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//FASFromDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));

                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "FASToDate");
                objArgElement.InnerText = "-nt" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//FASToDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));

                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UFromDate");
                objArgElement.InnerText = "-nm" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//UFromDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));

                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UToDate");
                objArgElement.InnerText = "-nn" + Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDoc.SelectSingleNode("//UToDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));

                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;
            }
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_BATCH_PRINT)//FOR TASK_BATCH_PRINT
            {

                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IsFroiBatch").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IsAcordBatch").InnerText;
                objTmpElement.AppendChild(objArgElement);


                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);



            }//FOR TASK_BATCH_PRINT
            
            else if (p_objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_AUTOFUNDSBATCH)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "password");
                objArgElement.InnerText = RMCryptography.EncryptString(RMX_TM_PWD);
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "AutoCheckBatch");
                // We will replace the jobid with the actual value from the 
                // Task Manager Service at runtime, once it is available.
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeCombinedPyasFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeCombinedPyasFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "UseAdjusterLimitFlag");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//UseAdjusterLimitFlag").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeAccounts");
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//IncludeAccounts").InnerText;
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "IncludeDistributiontypes");
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//IncludeDistributiontypes").Attributes["codeid"].Value + "\"";
                objTmpElement.AppendChild(objArgElement);

                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "clientid");
                objArgElement.InnerText = Convert.ToString(m_iClientId);
                objTmpElement.AppendChild(objArgElement);

                objSchedule.Config = objXmlDoc.OuterXml;

            }
            
        }

        public void SetOtherArgAttribute(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            string[] sArgs = null;

            if (p_objXmlDoc.SelectSingleNode("//Arguments").InnerText != "")
            {
                sArgs = p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
            }
            objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Args");
            if (sArgs != null && sArgs.Length != 0 && objTmpElement != null)
            {
                SetOtherArgDeleteAttribute(objXmlDoc, objTmpElement, sArgs);
            }
            else if (objTmpElement != null && (sArgs == null || sArgs.Length == 0))
            {
                objXmlDoc.DocumentElement.RemoveChild(objTmpElement);
            }
            else if (sArgs != null && sArgs.Length != 0 && objTmpElement == null)
            {
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                for (int count = 0; count < sArgs.Length; count++)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = sArgs[count];
                    objTmpElement.AppendChild(objArgElement);
                }
            }
        }

        public void SetOtherArgDeleteAttribute(XmlDocument objXmlDoc,XmlElement objTmpElement, string[] sArgs)
        {   
            XmlElement objArgElement = null;
            ArrayList objArrToDelete = null;
            

            int count = 0;
            objArrToDelete = new ArrayList();
            foreach (XmlNode objTmpNode in objTmpElement.ChildNodes)
            {
                if (count < sArgs.Length)
                {
                    objTmpNode.InnerText = sArgs[count++];
                }
                else
                {
                    objArrToDelete.Add(objTmpNode);
                }
            }

            if (objArrToDelete != null)
            {
                for (int i = 0; i < objArrToDelete.Count; i++)
                {
                    objTmpElement.RemoveChild((XmlElement)objArrToDelete[i]);
                }
            }
            if (count < sArgs.Length)
            {
                for (int i = count; i < sArgs.Length; i++)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.InnerText = sArgs[i];
                    objTmpElement.AppendChild(objArgElement);
                }
            }
        }


        /// <summary>
        /// This method saves the user entered settings in case of Periodical Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SavePeriodicalSettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = new ScheduleDetails();
                if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
                {
                    objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
                }
                
                objSchedule.EmailSend = p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != "");


                objSchedule.EmailTaskStatus = p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != "")
                    ? 0
                    : 1;

                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null
                    ? p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText
                    : string.Empty;


                objSchedule.JobFilesSend = p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != "");
                                             
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 2;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//IntervalTypeId").InnerText);
                objSchedule.Interval = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Interval").InnerText);
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;
                
                string nextrundttm = Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);
                objSchedule.FinalRunDTTM = "";

                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel") != null && (p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText != "None" && p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText.Trim() != "")
                    ? p_objXmlDoc.SelectSingleNode("//TaskName").InnerText + " - " + p_objXmlDoc.SelectSingleNode("//SubTaskNameLabel").InnerText
                    : p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;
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
                                
                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    SaveScheduleTaskTypeSettings(objSchedule, p_objXmlDoc);                   
                }
                else
                {
                    SaveScheduleTaskTypeOtherSettings(objSchedule, p_objXmlDoc);
                }
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SavePeriodicalSettings.Error", m_iClientId), objException);
            }
        }


        /// <summary>
        /// This method saves the user entered settings in case of Weekly Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SaveWeeklySettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;            
            DateTime dttm;
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = new ScheduleDetails();
                if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
                {
                    objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
                }
                
                objSchedule.EmailSend = p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != "");

                objSchedule.EmailTaskStatus = p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != "")
                    ? 0
                    : 1;

                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null
                    ? p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText
                    : string.Empty;


                objSchedule.JobFilesSend = p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != "");


                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 3;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;
                string nextrundttm = Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);
                objSchedule.FinalRunDTTM = "";
                objSchedule.Mon = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Mon_Run").InnerText);
                objSchedule.Tue = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Tue_Run").InnerText);
                objSchedule.Wed = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Wed_Run").InnerText);
                objSchedule.Thu = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Thu_Run").InnerText);
                objSchedule.Fri = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Fri_Run").InnerText);
                objSchedule.Sat = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Sat_Run").InnerText);
                objSchedule.Sun = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Sun_Run").InnerText);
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
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;

                if (objSchedule.TaskName == TASK_OSHA_REPORTS) 
                {
                    objSchedule.ScheduleTypeId = 7; 
                }
                dttm = DateTime.Parse(Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings));

                CalculateDttmForSaveWeekly(objSchedule, dttm, p_objXmlDoc);

                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    SaveScheduleTaskTypeSettings(objSchedule, p_objXmlDoc);
                }
                else
                {
                    SaveScheduleTaskTypeOtherSettings(objSchedule, p_objXmlDoc);
                }
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveWeeklySettings.Error", m_iClientId), objException);
            }            
        }

        public void CalculateDttmForSaveWeekly(ScheduleDetails objSchedule, DateTime dttm, XmlDocument p_objXmlDoc)
        {
            bool bError = false;

            if ((dttm.DayOfWeek == DayOfWeek.Monday && objSchedule.Mon == 0) || (dttm.DayOfWeek == DayOfWeek.Tuesday && objSchedule.Tue == 0) || (dttm.DayOfWeek == DayOfWeek.Wednesday && objSchedule.Wed == 0) || (dttm.DayOfWeek == DayOfWeek.Thursday && objSchedule.Thu == 0))
            {
                bError = true;
                dttm = CalculateDttmForSaveWeeklyDays(objSchedule, dttm);                
            }            
            else if (dttm.DayOfWeek == DayOfWeek.Friday && objSchedule.Fri == 0)
            {
                bError = true;
                dttm = CalculateDttmForSaveWeeklyDaysSat(objSchedule, dttm);
            }
            else if (dttm.DayOfWeek == DayOfWeek.Saturday && objSchedule.Sat == 0)
            {
                bError = true;
                dttm = CalculateDttmForSaveWeeklyDaysSun(objSchedule, dttm);                
            }
            else if (dttm.DayOfWeek == DayOfWeek.Sunday && objSchedule.Sun == 0)
            {
                bError = true;
                dttm = CalculateDttmForSaveWeeklyDaysMon(objSchedule, dttm);                
            }
            else if (objSchedule.Mon == 0 && objSchedule.Tue == 0 && objSchedule.Wed == 0 && objSchedule.Thu == 0 &&
                objSchedule.Fri == 0 && objSchedule.Sat == 0 && objSchedule.Sun == 0)
            {
                bError = true;
                dttm = new DateTime(0, 0, 0);
            }
            if (bError)
            {
                objSchedule.NextRunDTTM = Conversion.GetDateTime(dttm.ToShortDateString() + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText);
            }

        }

        public DateTime CalculateDttmForSaveWeeklyDaysMon(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Tue == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Wed == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Thu == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Fri == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Sat == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDaysSat(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Sat == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Sun == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Tue == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Wed == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Thu == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDaysSun(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Sun == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Tue == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Wed == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Thu == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Fri == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDaysFri(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Fri == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Sat == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Sun == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Tue == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Wed == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDaysWed(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Thu == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Fri == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Sat == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Sun == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Tue == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDays(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (dttm.DayOfWeek == DayOfWeek.Monday && objSchedule.Mon == 0)
            {   
                if (objSchedule.Tue == -1)
                {
                    dttm = dttm.AddDays(1);
                }
                else if (objSchedule.Wed == -1)
                {
                    dttm = dttm.AddDays(2);
                }
                else if (objSchedule.Thu == -1)
                {
                    dttm = dttm.AddDays(3);
                }
                else if (objSchedule.Fri == -1)
                {
                    dttm = dttm.AddDays(4);
                }
                else if (objSchedule.Sat == -1)
                {
                    dttm = dttm.AddDays(5);
                }
                else if (objSchedule.Sun == -1)
                {
                    dttm = dttm.AddDays(6);
                }
            }
            else if (dttm.DayOfWeek == DayOfWeek.Tuesday && objSchedule.Tue == 0)
            {
                dttm = CalculateDttmForSaveWeeklyDaysTue(objSchedule, dttm);                
            }
            else if (dttm.DayOfWeek == DayOfWeek.Wednesday && objSchedule.Wed == 0)
            {
                dttm = CalculateDttmForSaveWeeklyDaysWed(objSchedule, dttm);
            }
            else if (dttm.DayOfWeek == DayOfWeek.Thursday && objSchedule.Thu == 0)
            {                
                dttm = CalculateDttmForSaveWeeklyDaysFri(objSchedule, dttm);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveWeeklyDaysTue(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Wed == -1)
            {
                dttm = dttm.AddDays(1);
            }
            else if (objSchedule.Thu == -1)
            {
                dttm = dttm.AddDays(2);
            }
            else if (objSchedule.Fri == -1)
            {
                dttm = dttm.AddDays(3);
            }
            else if (objSchedule.Sat == -1)
            {
                dttm = dttm.AddDays(4);
            }
            else if (objSchedule.Sun == -1)
            {
                dttm = dttm.AddDays(5);
            }
            else if (objSchedule.Mon == -1)
            {
                dttm = dttm.AddDays(6);
            }
            return dttm;
        }


        /// <summary>
        /// This method saves the user entered settings in case of Monthly Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SaveMonthlySettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;            
            DateTime dttm;
            DateTime dttmNow;
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = new ScheduleDetails();
                if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
                {
                    objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
                }
                
                objSchedule.EmailSend = p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != "");


                objSchedule.EmailTaskStatus = p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != "")
                    ? 0
                    : 1;

                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null
                    ? p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText
                    : string.Empty;


                objSchedule.JobFilesSend = p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != "");


                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 4;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;
                
                objSchedule.FinalRunDTTM = "";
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
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;

                dttmNow = DateTime.Now;
                dttm = dttmNow.Month > Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Month").InnerText)
                    ? new DateTime(dttmNow.Year + 1, Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Month").InnerText), Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//DayOfMonth").InnerText))
                    : new DateTime(dttmNow.Year, Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Month").InnerText), Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//DayOfMonth").InnerText));

                string nextrundttm = Conversion.GetDateInServerFormat(dttm.ToShortDateString(), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);

                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    SaveScheduleTaskTypeSettings(objSchedule, p_objXmlDoc);
                }
                else
                {
                    SaveScheduleTaskTypeOtherSettings(objSchedule, p_objXmlDoc);
                }
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveMonthlySettings.Error", m_iClientId), objException);
            }            
        }

        /// <summary>
        /// This method saves the user entered settings in case of Yearly Schedule Type.
        /// </summary>
        /// <param name="p_objXmlDoc">XmlIn containing user entered values</param>
        public void SaveYearlySettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;            
            DateTime dttm;
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlDoc.SelectSingleNode("//LangCode") != null ? p_objXmlDoc.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objSchedule = new ScheduleDetails();
                if (p_objXmlDoc.SelectSingleNode("//ScheduleId") != null)
                {
                    objSchedule.ScheduleId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//ScheduleId").InnerText);
                }
                
                objSchedule.EmailSend = p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkAdd_EmailNotification").InnerText.Trim() != "");


                objSchedule.EmailTaskStatus = p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification") != null && (p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText == "0" && p_objXmlDoc.SelectSingleNode("//rbStatus_TMEmailNotification").InnerText.Trim() != "")
                    ? 0
                    : 1;

                objSchedule.EmailToUser = p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail") != null
                    ? p_objXmlDoc.SelectSingleNode("//LoginUserNameToEmail").InnerText
                    : string.Empty;


                objSchedule.JobFilesSend = p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles") != null && (p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText == "True" && p_objXmlDoc.SelectSingleNode("//chkRemove_JobFiles").InnerText.Trim() != "");


                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 5;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;
                string nextrundttm = Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(nextrundttm);
                objSchedule.FinalRunDTTM = "";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Jan_Run").InnerText);
                objSchedule.Feb = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Feb_Run").InnerText);
                objSchedule.Mar = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Mar_Run").InnerText);
                objSchedule.Apr = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Apr_Run").InnerText);
                objSchedule.May = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//May_Run").InnerText);
                objSchedule.Jun = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Jun_Run").InnerText);
                objSchedule.Jul = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Jul_Run").InnerText);
                objSchedule.Aug = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Aug_Run").InnerText);
                objSchedule.Sep = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Sep_Run").InnerText);
                objSchedule.Oct = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Oct_Run").InnerText);
                objSchedule.Nov = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Nov_Run").InnerText);
                objSchedule.Dec = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//Dec_Run").InnerText);
                objSchedule.TaskName = p_objXmlDoc.SelectSingleNode("//TaskName").InnerText;

                dttm = DateTime.Parse(Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//Date").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings));

                CalculateDttmForSaveYearly(objSchedule, dttm, p_objXmlDoc);

                if (objSchedule.ScheduleId.ToString() == "" || objSchedule.ScheduleId <= 0)
                {
                    SaveScheduleTaskTypeSettings(objSchedule, p_objXmlDoc);
                }
                else
                {
                    SaveScheduleTaskTypeOtherSettings(objSchedule, p_objXmlDoc);
                }
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveYearlySettings.Error", m_iClientId), objException);
            }            
        }

        public void CalculateDttmForSaveYearly(ScheduleDetails objSchedule, DateTime dttm, XmlDocument p_objXmlDoc)
        {
            bool bError = false;

            if ((dttm.Month == 1 && objSchedule.Jan == 0) || (dttm.Month == 2 && objSchedule.Feb == 0) || (dttm.Month == 3 && objSchedule.Mar == 0) || (dttm.Month == 4 && objSchedule.Apr == 0) || (dttm.Month == 5 && objSchedule.May == 0) || (dttm.Month == 6 && objSchedule.Jun == 0) || (dttm.Month == 7 && objSchedule.Jul == 0))
            {
                bError = true;
                dttm = CalculateDttmForSaveYearlyJanToJul(objSchedule, dttm);
            }
            else if (GetConditionToVerify(objSchedule, dttm))
            {
                bError = true;
                dttm = CalculateDttmForSaveYearlyAugToDec(objSchedule, dttm);
            }
            else if (objSchedule.Jan == 0 && objSchedule.Feb == 0 && objSchedule.Mar == 0 && objSchedule.Apr == 0 &&
                    objSchedule.May == 0 && objSchedule.Jun == 0 && objSchedule.Jul == 0 && objSchedule.Aug == 0 &&
                    objSchedule.Sep == 0 && objSchedule.Oct == 0 && objSchedule.Nov == 0 && objSchedule.Dec == 0)
            {
                bError = true;
                dttm = new DateTime(0, 0, 0);
            }
            if (bError)
            {
                objSchedule.NextRunDTTM = Conversion.GetDateTime(dttm.ToShortDateString() + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText);
            }
        }        

        public bool GetConditionToVerify(ScheduleDetails objSchedule, DateTime dttm)
        {
            bool bCheck = false;

            if (dttm.Month == 8 && objSchedule.Aug == 0)
            {
                bCheck = true;
            }
            else if (dttm.Month == 9 && objSchedule.Sep == 0)
            {
                bCheck = true;
            }
            else if (dttm.Month == 10 && objSchedule.Oct == 0)
            {
                bCheck = true;
            }
            else if (dttm.Month == 11 && objSchedule.Nov == 0)
            {
                bCheck = true;
            }
            else if (dttm.Month == 12 && objSchedule.Dec == 0)
            {
                bCheck = true;
            }
            return bCheck;
        }

        public DateTime CalculateDttmForSaveYearlyAugToDec(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (dttm.Month == 8 && objSchedule.Aug == 0)
            {   
                dttm = CalculateDttmForSaveYearlyAug(objSchedule, dttm);
            }
            else if (dttm.Month == 9 && objSchedule.Sep == 0)
            {
                dttm = CalculateDttmForSaveYearlySep(objSchedule, dttm);
            }
            else if (dttm.Month == 10 && objSchedule.Oct == 0)
            {
                dttm = CalculateDttmForSaveYearlyOct(objSchedule, dttm);
            }
            else if (dttm.Month == 11 && objSchedule.Nov == 0)
            {
                dttm = CalculateDttmForSaveYearlyNov(objSchedule, dttm);
            }
            else if (dttm.Month == 12 && objSchedule.Dec == 0)
            {
                dttm = CalculateDttmForSaveYearlyDec(objSchedule, dttm);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyJanToJul(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (dttm.Month == 1 && objSchedule.Jan == 0)
            {                
                dttm = CalculateDttmForSaveYearlyJan(objSchedule, dttm);                
            }
            else if (dttm.Month == 2 && objSchedule.Feb == 0)
            {
                dttm = CalculateDttmForSaveYearlyFeb(objSchedule, dttm);
            }
            else if (dttm.Month == 3 && objSchedule.Mar == 0)
            {
                dttm = CalculateDttmForSaveYearlyMar(objSchedule, dttm);
            }
            else if (dttm.Month == 4 && objSchedule.Apr == 0)
            {
                dttm = CalculateDttmForSaveYearlyApr(objSchedule, dttm);
            }
            else if (dttm.Month == 5 && objSchedule.May == 0)
            {
                dttm = CalculateDttmForSaveYearlyMay(objSchedule, dttm);
            }
            else if (dttm.Month == 6 && objSchedule.Jun == 0)
            {
                dttm = CalculateDttmForSaveYearlyJun(objSchedule, dttm);
            }
            else if (dttm.Month == 7 && objSchedule.Jul == 0)
            {   
                dttm = CalculateDttmForSaveYearlyJul(objSchedule, dttm);
            }

            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyJan(ScheduleDetails objSchedule, DateTime dttm) 
        {
            if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyFeb(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyMar(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyApr(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyMay(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyJun(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyJul(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyAug(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlySep(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyOct(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyNov(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Dec == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public DateTime CalculateDttmForSaveYearlyDec(ScheduleDetails objSchedule, DateTime dttm)
        {
            if (objSchedule.Jan == -1)
            {
                dttm = dttm.AddMonths(1);
            }
            else if (objSchedule.Feb == -1)
            {
                dttm = dttm.AddMonths(2);
            }
            else if (objSchedule.Mar == -1)
            {
                dttm = dttm.AddMonths(3);
            }
            else if (objSchedule.Apr == -1)
            {
                dttm = dttm.AddMonths(4);
            }
            else if (objSchedule.May == -1)
            {
                dttm = dttm.AddMonths(5);
            }
            else if (objSchedule.Jun == -1)
            {
                dttm = dttm.AddMonths(6);
            }
            else if (objSchedule.Jul == -1)
            {
                dttm = dttm.AddMonths(7);
            }
            else if (objSchedule.Aug == -1)
            {
                dttm = dttm.AddMonths(8);
            }
            else if (objSchedule.Sep == -1)
            {
                dttm = dttm.AddMonths(9);
            }
            else if (objSchedule.Oct == -1)
            {
                dttm = dttm.AddMonths(10);
            }
            else if (objSchedule.Nov == -1)
            {
                dttm = dttm.AddMonths(11);
            }
            return dttm;
        }

        public XmlDocument SaveDirTrigSettings(XmlDocument p_objXmlDoc)
        {
            ScheduleDetails objSchedule;
            DbReader objReader = null;
            string sSQL = "";
            try
            {
                objSchedule = new ScheduleDetails();
                objSchedule.ScheduleId = 1;
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 1;
                objSchedule.TaskTypeId = Conversion.ConvertStrToInteger(p_objXmlDoc.SelectSingleNode("//TaskType").InnerText);
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.TimeToRun = Conversion.GetTime(p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.DayOfMonth = 0;
                objSchedule.NextRunDTTM = Conversion.GetDateTime(p_objXmlDoc.SelectSingleNode("//Date").InnerText + " " + p_objXmlDoc.SelectSingleNode("//Time").InnerText);
                objSchedule.FinalRunDTTM = "";

                sSQL = "SELECT CONFIG FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + objSchedule.TaskTypeId.ToString();
                objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                while (objReader.Read())
                {
                    objSchedule.Config = objReader.GetString("CONFIG");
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
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveDirTrigSettings.Error", m_iClientId), objException);
            }

            return p_objXmlDoc;
        }

        /// <summary>
        /// This method saves the values entered in all the schedule types to db.
        /// </summary>
        /// <param name="p_objSchedule">A structure which is filled according to the schedule type and passed to
        /// this method to save it to db.</param>
        public void SaveSettings(ScheduleDetails p_objSchedule)
        {
            
            DbCommand objCommand = null;
            DbConnection objConn = null;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string sSQL = "";
            try
            {


                objConn = DbFactory.GetDbConnection(ConnectionString);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                sSQL = string.Format("INSERT INTO TM_SCHEDULE (SCHEDULE_ID, SCHEDULE_STATE, SCHEDULE_TYPE_ID, TASK_TYPE_ID, "
                    + "INTERVAL_TYPE_ID, INTERVAL, TRIGGER_DIRECTORY, TIME_TO_RUN, DAY_OF_MON_TO_RUN, NEXT_RUN_DTTM, "
                    + "FINAL_RUN_DTTM, CONFIG, MON_RUN, TUE_RUN, WED_RUN, THU_RUN, FRI_RUN, SAT_RUN, SUN_RUN, JAN_RUN, "
                    + "FEB_RUN, MAR_RUN, APR_RUN, MAY_RUN, JUN_RUN, JUL_RUN, AUG_RUN, SEP_RUN, OCT_RUN, NOV_RUN, DEC_RUN, TASK_NAME, OPTIONSET_ID,TM_USER,TM_DSN,TM_DSNID) VALUES(" +
                GetNextUID("TM_SCHEDULE").ToString() + ", {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}," +
                "{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34}",
                "~ScheduleState~", "~ScheduleTypeId~", "~TaskTypeId~", "~IntervalTypeId~", "~Interval~", "~TrigDirectory~", "~TimeToRun~",
                "~DayOfMonth~", "~NextRunDTTM~", "~FinalRunDTTM~", "~Config~", "~Mon~", "~Tue~", "~Wed~", "~Thu~", "~Fri~", "~Sat~", "~Sun~", "~Jan~", "~Feb~"
                , "~Mar~", "~Apr~", "~May~", "~Jun~", "~Jul~", "~Aug~", "~Sep~", "~Oct~", "~Nov~", "~Dec~", "~TaskName~", "~OptionsetId~",
                "~m_sLoginName~", "~m_sDataSourceName~", "~m_iDataSourceId~" + ")");
                dictParams.Add("ScheduleState", p_objSchedule.ScheduleState.ToString());
                dictParams.Add("ScheduleTypeId", p_objSchedule.ScheduleTypeId.ToString());
                dictParams.Add("TaskTypeId", p_objSchedule.TaskTypeId.ToString());
                dictParams.Add("IntervalTypeId", p_objSchedule.IntervalTypeId.ToString());
                dictParams.Add("Interval", p_objSchedule.Interval.ToString());
                dictParams.Add("TrigDirectory", p_objSchedule.TrigDirectory);
                dictParams.Add("TimeToRun", p_objSchedule.TimeToRun);
                dictParams.Add("DayOfMonth", p_objSchedule.DayOfMonth.ToString());
                dictParams.Add("NextRunDTTM", p_objSchedule.NextRunDTTM);
                dictParams.Add("FinalRunDTTM", p_objSchedule.FinalRunDTTM);
                dictParams.Add("Config", p_objSchedule.Config);
                dictParams.Add("Mon", p_objSchedule.Mon);
                dictParams.Add("Tue", p_objSchedule.Tue);
                dictParams.Add("Wed", p_objSchedule.Wed);
                dictParams.Add("Thu", p_objSchedule.Thu);
                dictParams.Add("Fri", p_objSchedule.Fri);
                dictParams.Add("Sat", p_objSchedule.Sat);
                dictParams.Add("Sun", p_objSchedule.Sun);
                dictParams.Add("Jan", p_objSchedule.Jan);
                dictParams.Add("Feb", p_objSchedule.Feb);
                dictParams.Add("Mar", p_objSchedule.Mar);
                dictParams.Add("Apr", p_objSchedule.Apr);
                dictParams.Add("May", p_objSchedule.May);
                dictParams.Add("Jun", p_objSchedule.Jun);
                dictParams.Add("Jul", p_objSchedule.Jul);
                dictParams.Add("Aug", p_objSchedule.Aug);
                dictParams.Add("Sep", p_objSchedule.Sep);
                dictParams.Add("Oct", p_objSchedule.Oct);
                dictParams.Add("Nov", p_objSchedule.Nov);
                dictParams.Add("Dec", p_objSchedule.Dec);
                dictParams.Add("TaskName", p_objSchedule.TaskName.ToString());
                dictParams.Add("OptionsetId", p_objSchedule.OptionsetId.ToString());
                dictParams.Add("m_sLoginName", m_sLoginName);
                dictParams.Add("m_sDataSourceName", m_sDataSourceName);
                dictParams.Add("m_iDataSourceId", m_iDataSourceId);
                objCommand.CommandText = sSQL;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSQL, dictParams);
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.SaveSettings.Error", m_iClientId), objException);
            }
            finally
            {
                if (objConn != null)
                    objConn.Dispose();
            }
        }

        /// <summary>
        /// This method updates the edited values to db.
        /// </summary>
        /// <param name="p_objSchedule">A structure which is filled according to the schedule type and passed to
        /// this method to save it to db.</param>
        private void UpdateSettings(ScheduleDetails p_objSchedule)
        {
            DbReader objReader = null;
            DbCommand objCommand = null;
            DbConnection objConn = null;
            string sSQL = "";
            try
            {

                objConn = DbFactory.GetDbConnection(ConnectionString);
                objConn.Open();
                objCommand = objConn.CreateCommand();

                sSQL = "UPDATE TM_SCHEDULE " +
                    "SET SCHEDULE_STATE = " + p_objSchedule.ScheduleState.ToString() + ", " +
                    "SCHEDULE_TYPE_ID = " + p_objSchedule.ScheduleTypeId.ToString() + ", " +
                    "TASK_TYPE_ID = " + p_objSchedule.TaskTypeId.ToString() + ", " +
                    "INTERVAL_TYPE_ID = " + p_objSchedule.IntervalTypeId.ToString() + ", " +
                    "INTERVAL = " + p_objSchedule.Interval.ToString() + ", " +
                    "TRIGGER_DIRECTORY = '" + p_objSchedule.TrigDirectory.ToString() + "', " +
                    "TIME_TO_RUN = '" + p_objSchedule.TimeToRun.ToString() + "', " +
                    "DAY_OF_MON_TO_RUN = " + p_objSchedule.DayOfMonth.ToString() + ", " +
                    "NEXT_RUN_DTTM = '" + p_objSchedule.NextRunDTTM.ToString() + "', " +
                    "FINAL_RUN_DTTM = '" + p_objSchedule.FinalRunDTTM.ToString() + "', " +
                    "CONFIG = '" + p_objSchedule.Config.ToString() + "', " +
                    "MON_RUN = " + p_objSchedule.Mon.ToString() + ", " +
                    "TUE_RUN = " + p_objSchedule.Tue.ToString() + ", " +
                    "WED_RUN = " + p_objSchedule.Wed.ToString() + ", " +
                    "THU_RUN = " + p_objSchedule.Thu.ToString() + ", " +
                    "FRI_RUN = " + p_objSchedule.Fri.ToString() + ", " +
                    "SAT_RUN = " + p_objSchedule.Sat.ToString() + ", " +
                    "SUN_RUN = " + p_objSchedule.Sun.ToString() + ", " +
                    "JAN_RUN = " + p_objSchedule.Jan.ToString() + ", " +
                    "FEB_RUN = " + p_objSchedule.Feb.ToString() + ", " +
                    "MAR_RUN = " + p_objSchedule.Mar.ToString() + ", " +
                    "APR_RUN = " + p_objSchedule.Apr.ToString() + ", " +
                    "MAY_RUN = " + p_objSchedule.May.ToString() + ", " +
                    "JUN_RUN = " + p_objSchedule.Jun.ToString() + ", " +
                    "JUL_RUN = " + p_objSchedule.Jul.ToString() + ", " +
                    "AUG_RUN = " + p_objSchedule.Aug.ToString() + ", " +
                    "SEP_RUN = " + p_objSchedule.Sep.ToString() + ", " +
                    "OCT_RUN = " + p_objSchedule.Oct.ToString() + ", " +
                    "NOV_RUN = " + p_objSchedule.Nov.ToString() + ", " +
                    "DEC_RUN = " + p_objSchedule.Dec.ToString() + ", " +
                    "TASK_NAME = '" + p_objSchedule.TaskName.ToString() + "' ," +
                    "TM_DSNID = " + m_iDataSourceId +
                    " WHERE SCHEDULE_ID = " + p_objSchedule.ScheduleId.ToString();

                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery();
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.UpdateSettings.Error", m_iClientId), objException);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
                if (objConn != null)
                    objConn.Dispose();
            }
        }

        private bool IsDetailedStatusDisabled(int p_iTaskTypeId)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(m_sConnectionString))
            {
                objConn.Open();
                return Conversion.ConvertObjToBool(objConn.ExecuteScalar("SELECT DISABLE_DETAILED_STATUS FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId), m_iClientId);

            }
        }
        
        /// <summary>
        /// For getting the System Module Name of the task scheduled.
        /// </summary>
        /// <param name="p_iTaskTypeId">Task Id of the task</param>
        /// <returns>System Module Name of the task</returns>
        private string GetSystemModuleName(int p_iTaskTypeId)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(m_sConnectionString))
            {
                objConn.Open();
                return Convert.ToString(objConn.ExecuteScalar("SELECT SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + p_iTaskTypeId));

            }
        }

        /// <summary>
        /// Binds the claim bal data for edit.
        /// </summary>
        /// <param name="objXmlDocument">The object XML document.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        /// <param name="sLangCode">The s language code.</param>
        /// <param name="bForUpdate">if set to <c>true</c> [b for update].</param>
        public void BindClaimBalDataForEdit(ref XmlDocument objXmlDocument, ref XmlDocument objTmpXmlDoc, string sLangCode, bool bForUpdate = false)
        {
            XmlElement objRootElement = null;
            XmlElement objClmBalanceDate = null;
            XmlElement objClaimBalance = null;
            XmlElement objClaimType = null;
            XmlElement objPolicySystemsClaimsBalancing = null;
            LocalCache objCache = null;

            XmlElement objChild1 = null;
            try
            {
                if (!bForUpdate)
                {
                    objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                    objRootElement = (XmlElement)objXmlDocument.SelectSingleNode("Details");
                    //Fill objClmBalanceDate
                    objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClmBalanceDate']");
                    if (objChild1 != null && objChild1.InnerText != string.Empty)
                    {
                        objClmBalanceDate = objXmlDocument.CreateElement("ClmBalanceDate");
                        objClmBalanceDate.InnerText = Conversion.ToDate(objChild1.InnerText, sLangCode, m_iClientId, configKeys, connectionStrings);
                        objRootElement.AppendChild(objClmBalanceDate);
                    }

                    //Fill ClaimType
                    objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimType']");
                    if (objChild1 != null && objChild1.InnerText != string.Empty)
                    {
                        objClaimBalance = objXmlDocument.CreateElement("ClaimBalance");
                        objRootElement.AppendChild(objClaimBalance);

                        objClaimType = objXmlDocument.CreateElement("ClaimType");
                        objClaimType.SetAttribute("name", "ClaimBalancingClaimType");
                        objClaimType.SetAttribute("value", objChild1.InnerText);
                        objClaimType.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(objChild1.InnerText, m_iClientId)).Trim() + "  " + objCache.GetCodeDesc(Conversion.ConvertObjToInt(objChild1.InnerText, m_iClientId)).Trim();
                        objClaimBalance.AppendChild(objClaimType);
                    }

                    //Fill PolicySystemId objPolicySystemsClaimsBalancing
                    objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='policySystem']");
                    var ob = (XmlElement)objXmlDocument.SelectSingleNode("//PolicySystemList");
                    if (objChild1 != null && objChild1.InnerText != string.Empty && ob != null)
                    {

                        objPolicySystemsClaimsBalancing = objXmlDocument.CreateElement("PolicySystemsClaimsBalancing");
                        objPolicySystemsClaimsBalancing.InnerText = objChild1.InnerText;
                        ob.AppendChild(objPolicySystemsClaimsBalancing);

                    }
                }
                else
                {
                    //Fill objClmBalanceDate
                    objRootElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//Args");
                    XmlNodeList getArgsDescendants = objRootElement != null ? objRootElement.ChildNodes : null;
                    FillClaimBalance(objTmpXmlDoc, objXmlDocument, objRootElement, getArgsDescendants);

                    //Fill ClaimType
                    FillClaimType(objTmpXmlDoc, objXmlDocument, objRootElement, getArgsDescendants);

                    //Fill PolicySystemId objPolicySystemsClaimsBalancing
                    FillPolicySystemId(objTmpXmlDoc, objXmlDocument, objRootElement, getArgsDescendants, objClaimType);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.BindClaimBalDataForEdit.DataBinding", m_iClientId), p_objException);
            }
            finally
            {
                objRootElement = null;
                objClmBalanceDate = null;
                objClaimBalance = null;
                objClaimType = null;
                objPolicySystemsClaimsBalancing = null;
                objChild1 = null;
            }
        }

        private void FillClaimBalance(XmlDocument objTmpXmlDoc, XmlDocument objXmlDocument, XmlElement objRootElement, XmlNodeList getArgsDescendants)
        {
            //Fill objClmBalanceDate

            XmlElement objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClmBalanceDate']");
            XmlElement objClmBalanceDate = (XmlElement)objXmlDocument.SelectSingleNode("//ClmBalanceDate");
            if (objClmBalanceDate != null && objChild1 != null)
            {
                objChild1.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
            }
            else if (objChild1 == null && objClmBalanceDate != null)
            {
                //for TASK_CLAIM_BALANCING (we are adding 7+ nodes in Args),and sequence of node is fixed, but from now onwards 
                //we are adding typr for identification
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    //Update Nodes                                                        
                    var obClmBalanceDate = (XmlElement)(getArgsDescendants[4]);// we are saving 4th Node as ClmBalanceDate (when starting index is 0)
                    obClmBalanceDate.SetAttribute("type", "ClmBalanceDate");//Add a type for identification
                    obClmBalanceDate.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
                }
                else
                {
                    //Create Node 'ClmBalanceDate' with Type
                    var objArgElement = objTmpXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClmBalanceDate");
                    objArgElement.InnerText = Conversion.ToDbDate(DateTime.Parse(objClmBalanceDate.InnerText));
                    objRootElement.AppendChild(objArgElement);
                }
            }

        }

        private void FillClaimType(XmlDocument objTmpXmlDoc, XmlDocument objXmlDocument, XmlElement objRootElement, XmlNodeList getArgsDescendants)
        {
            XmlElement objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimType']");
            XmlElement objClaimType = (XmlElement)objXmlDocument.SelectSingleNode("//ClaimType[@name='ClaimBalancingClaimType']");
            if (objClaimType != null && objChild1 != null)
            {
                AssignChildText(objChild1, objClaimType);
            }
            else if (objChild1 == null && objClaimType != null)
            {
                //for TASK_CLAIM_BALANCING (we are adding 7+ nodes in Args),and sequence of node is fixed, but from now onwards 
                //we are adding typr for identification
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    //Update Nodes                                                        
                    var obClaimType = (XmlElement)(getArgsDescendants[5]);// we are saving 5th Node as ClaimType (when starting index is 0)
                    obClaimType.SetAttribute("type", "ClaimType");//Add a type for identification
                    obClaimType.InnerText = objClaimType.GetAttribute("codeid") != null ? objClaimType.GetAttribute("codeid") : string.Empty;
                }
                else
                {
                    //Create Node 'ClaimType' with Type
                    var objArgElement = objTmpXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ClaimType");
                    objArgElement.InnerText = objClaimType.GetAttribute("codeid") != null ? objClaimType.GetAttribute("codeid") : string.Empty;
                    objRootElement.AppendChild(objArgElement);
                }
            }
        }


        private void FillPolicySystemId(XmlDocument objTmpXmlDoc, XmlDocument objXmlDocument, XmlElement objRootElement, XmlNodeList getArgsDescendants, XmlElement objClaimType)
        {
            XmlElement objChild1 = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='policySystem']");
            XmlElement objPolicySystemsClaimsBalancing = (XmlElement)objXmlDocument.SelectSingleNode("//PolicySystemsClaimsBalancing");
            if (objChild1 != null && objChild1.InnerText != string.Empty)
            {
                objChild1.InnerText = objPolicySystemsClaimsBalancing.InnerText;
            }
            else if (objClaimType != null && objChild1 == null)
            {
                //for TASK_CLAIM_BALANCING (we are adding 7+ nodes in Args during SAVE),and sequence of node is fixed, but from now onwards 
                //we are adding type for identification
                if (getArgsDescendants != null && getArgsDescendants.Count > 6)
                {
                    //Update Nodes                            
                    var obpolicySystem = (XmlElement)(getArgsDescendants[3]);// we are saving 3rd Node as PolicySystemId (when starting index is 0)
                    obpolicySystem.SetAttribute("type", "policySystem");//Add a type for identification
                    obpolicySystem.InnerText = objPolicySystemsClaimsBalancing.InnerText;
                }
                else
                {
                    //Create Node 'ClaimType' with Type
                    var objArgElement = objTmpXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "policySystem");
                    objArgElement.InnerText = objPolicySystemsClaimsBalancing.InnerText;
                    objRootElement.AppendChild(objArgElement);
                }
            }
        }

        private void AssignChildText(XmlElement objChild1, XmlElement objClaimType)
        {
            objChild1.InnerText = objClaimType.GetAttribute("codeid") != null ? objClaimType.GetAttribute("codeid") : string.Empty;
        }

        /// <summary>
        /// Gets the policy systems for edit.
        /// </summary>
        /// <param name="objXmlDocument">The object XML document.</param>
        public void GetPolicySystemsForEdit(ref XmlDocument objXmlDocument, XmlDocument objTmpXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objOptionXmlElement = null;
            XmlElement objRootElement = null;
            string sSQL = string.Empty;
            DbReader objDbReader = null;
            bool isRecordsFound = false;
            XmlElement objChild = null;
            XmlElement objChild1 = null;
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            try
            {
                objTmp = objXmlDocument.CreateElement("Arguments");
                objTmp.InnerText = "";

                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//Args");
                if (objTmpArgElement != null)
                {
                    string sSystemModuleName = objXmlDocument.SelectSingleNode("//SystemModuleName") != null ? objXmlDocument.SelectSingleNode("//SystemModuleName").InnerText : "";
                    UpdateTaskArguments(sSystemModuleName, objTmpArgElement, ref objTmp);
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDocument.CreateElement("bParams");
                    objTmp.InnerText = "True";
                    objTmpElement.AppendChild(objTmp);
                }
                else
                {
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDocument.CreateElement("bParams");
                    objTmp.InnerText = "False";
                    objTmpElement.AppendChild(objTmp);
                }

                sSQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
                objDbReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL);

                objRootElement = (XmlElement)objXmlDocument.SelectSingleNode("Details");
                objChild1 = objXmlDocument.CreateElement("PolicySystemList");
                objRootElement.AppendChild(objChild1);

                objChild = objXmlDocument.CreateElement("PolicySystems");
                objChild1.AppendChild(objChild);

                while (objDbReader.Read())
                {
                    isRecordsFound = true;
                    objOptionXmlElement = objXmlDocument.CreateElement("option");
                    objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetInt("POLICY_SYSTEM_ID")));
                    objOptionXmlElement.InnerText = objDbReader.GetString("POLICY_SYSTEM_NAME");
                    objChild.AppendChild(objOptionXmlElement);
                    objOptionXmlElement = null;
                }

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", m_iClientId));
                }
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.PolicySysFetchingError", m_iClientId), p_objException);
            }
            finally
            {
                if (objDbReader != null)
                    objDbReader.Dispose();
                objOptionXmlElement = null;
                objRootElement = null;
                objChild = null;
                objChild1 = null;
            }
        }

        /// <summary>
        /// Gets the xml for editing a OneTime schedule.
        /// </summary>
        /// <param name="p_objXmlin">Contains Schedule id</param>
        /// <returns>Xml containing the details of the schedule</returns>
        public XmlDocument EditOneTime(XmlDocument p_objXmlin)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            ArrayList objArrayList = null;
            XmlDocument objTmpXmlDoc = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            string sConfig = "";
            string sTaskType = "";
            string sScheduleType = "";
            string sTaskName = string.Empty;
            string sSubTaskName = "None";
            int iSubTaskValue = 0;
            string sSQL = "";
            string sLangCode = string.Empty;
            try
            {
                objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objArrayList = new ArrayList();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;

                sSQL = "SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, CONFIG, TASK_NAME, OPTIONSET_ID FROM TM_SCHEDULE"
                    + " WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("ScheduleId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskType");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        //seperate Task Nmae and SubTask name.
                        sTaskName = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));

                        iSubTaskValue = this.GetSubTaskId(ref sTaskName, ref sSubTaskName);

                        objTmp = objXmlDoc.CreateElement("TaskName");
                        objTmp.InnerText = sTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskNameLabel");
                        objTmp.InnerText = sTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("SubTaskNameLabel");
                        objTmp.InnerText = sSubTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("SubTaskValue");
                        objTmp.InnerText = iSubTaskValue.ToString();
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("ScheduleTypeId");
                        objTmp.InnerText = "1";
                        sScheduleType = "1";
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Date");
                        objTmp.InnerText = Conversion.GetUIDate(objReader.GetString("NEXT_RUN_DTTM"), sLangCode, m_iClientId, configKeys, connectionStrings);
                        objTmpElement.AppendChild(objTmp);

                        string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");

                        sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToShortTimeString();

                        objTmp = objXmlDoc.CreateElement("Time");
                        objTmp.InnerText = Conversion.ToDbTime(Convert.ToDateTime(sNextRunDttm));
                        objTmpElement.AppendChild(objTmp);

                        sConfig = objReader.GetString("CONFIG");
                        objTmpXmlDoc = new XmlDocument();
                        objTmpXmlDoc.LoadXml(sConfig);

                        objTmp = objXmlDoc.CreateElement("OptionsetId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
                        objTmpElement.AppendChild(objTmp);



                        objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
                        if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
                        {
                            objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                            objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                            objTmpElement.AppendChild(objTmp);
                        }


                        EditSetXmlDoc2( objTmpXmlDoc, objXmlDoc, objTmpElement);


                        bool bIsDataIntegratorTask = IsDetailedStatusDisabled(Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId));
                        sSQL = "SELECT NAME,DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + sTaskType;
                        EditSetXmlDocSysMod(sTaskType, objXmlDoc, objTmpElement);

                        switch (Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId))
                        {
                            case TASK_WPA:
                                break;

                            case TASK_BILL:
                                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");
                                CaseTASK_BILLEdit(objTmpArgElement, objXmlDoc, objTmpElement);
                                break;
                            case TASK_FINHIST:
                                CaseTASK_FINHISTEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                                break;

                            default:
                                DefaultCaseEdit(objXmlDoc, bIsDataIntegratorTask, p_objXmlin, objTmpXmlDoc);
                                break;


                        }
                    }
                }
                this.AddScheduleType(objXmlDoc, sScheduleType, sTaskType);
                this.AddTimeZoneDetails(objXmlDoc);
            }

            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.Edit.Error", m_iClientId), objException);
            }
            finally
            {

                if (objSysSettings != null)
                    objSysSettings = null;
            }
            return objXmlDoc;
        }

        /// <summary>
        /// Get Sub Task Id
        /// </summary>
        /// <param name="sTaskName"></param>
        /// <param name="sSubTaskName"></param>
        /// <returns></returns>
        private int GetSubTaskId(ref string sTaskName, ref string sSubTaskName)
        {
            int iSubTaskValue = default(int);
            if (sTaskName.Contains("-"))
            {
                string[] sTask = sTaskName.Split('-');
                string originalTaskName = sTaskName;
                sTaskName = string.Join("-", sTask, 0, sTask.Length - 1);
                sSubTaskName = sTask.LastOrDefault();
                switch (sSubTaskName.Trim())
                {
                    case "Setup and Populate Data":
                        iSubTaskValue = 1;
                        break;
                    case "Purge Data":
                        iSubTaskValue = 2;
                        break;
                    case "Setup,Populate and Purge":
                        iSubTaskValue = 3;
                        break;
                    default:
                        sTaskName = originalTaskName;
                        sSubTaskName = "None";
                        break;
                }
            }
            return iSubTaskValue;
        }


        /// <summary>
        /// Gets the xml for editing a Weekly schedule.
        /// </summary>
        /// <param name="p_objXmlin">Contains Schedule id</param>
        /// <returns>Xml containing the details of the schedule</returns>
        public XmlDocument EditWeekly(XmlDocument p_objXmlin)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            ArrayList objArrayList = null;
            XmlElement objTmpArgElement = null;
            XmlDocument objTmpXmlDoc = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            string sTaskType = "";
            string sScheduleType = "";
            string sSQL = "";
            string sLangCode = string.Empty;
            try
            {
                objArrayList = new ArrayList();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;
                if (p_objXmlin.SelectSingleNode("//ScheduleId") != null && p_objXmlin.SelectSingleNode("//ScheduleId").InnerText != "")
                {
                    sSQL = "SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM,"
                        + " MON_RUN, TUE_RUN, WED_RUN, THU_RUN, FRI_RUN, SAT_RUN, SUN_RUN, CONFIG, TASK_NAME, OPTIONSET_ID FROM TM_SCHEDULE"
                        + " WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                    using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                    {
                        if (objReader.Read())
                        {
                            objTmp = objXmlDoc.CreateElement("ScheduleId");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskType");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                            sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskName");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskNameLabel");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("ScheduleTypeId");
                            objTmp.InnerText = "3";
                            sScheduleType = "3";
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("Date");
                            objTmp.InnerText = Conversion.GetUIDate(objReader.GetString("NEXT_RUN_DTTM"), sLangCode, m_iClientId, configKeys, connectionStrings);
                            objTmpElement.AppendChild(objTmp);
                            EditSetXmlDocWeekly(objXmlDoc, objTmpElement, objReader, ref objTmpXmlDoc);
                            EditSetXmlDoc2(objTmpXmlDoc, objXmlDoc, objTmpElement);

                            bool bIsDataIntegratorTask = IsDetailedStatusDisabled(Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId));
                            EditSetXmlDocSysMod(sTaskType, objXmlDoc, objTmpElement);

                            switch (Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId))
                            {
                                case TASK_WPA:
                                    break;

                                case TASK_BILL:
                                    objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");
                                    CaseTASK_BILLEdit(objTmpArgElement, objXmlDoc, objTmpElement);
                                    break;

                                case TASK_FINHIST:
                                    CaseTASK_FINHISTEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                                    break;

                                default:

                                    DefaultCaseEdit(objXmlDoc, bIsDataIntegratorTask, p_objXmlin, objTmpXmlDoc);
                                    break;
                            }

                        }
                    }
                    this.AddScheduleType(objXmlDoc, sScheduleType, sTaskType);
                }
                else
                {
                    this.SetXmdocScheduleIdNull(objXmlDoc, objTmpElement);

                }

                this.AddTimeZoneDetails(objXmlDoc);

            }

            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.Edit.Error", m_iClientId), objException);
            }
            finally
            {


                if (objSysSettings != null)
                    objSysSettings = null;
            }
            return objXmlDoc;
        }

        private void SetXmdocScheduleIdNull(XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            string sSQL = "";
            objTmp = objXmlDoc.CreateElement("ScheduleTypeText");
            objTmp.InnerText = "Weekly";
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("ScheduleType");
            objTmpElement.AppendChild(objTmp);

            sSQL = "SELECT SCHEDULE_TYPE_ID, SCHEDULE_TYPE FROM TM_SCHEDULE_TYPE";
            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1));
                    objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                    objTmp.AppendChild(objTmpElement);
                }
            }
        }


        /// <summary>
        /// Gets the xml for editing an Yearly schedule.
        /// </summary>
        /// <param name="p_objXmlin">Contains Schedule id</param>
        /// <returns>Xml containing the details of the schedule</returns>
        public XmlDocument EditYearly(XmlDocument p_objXmlin)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            ArrayList objArrayList = null;
            XmlElement objTmpArgElement = null;
            XmlDocument objTmpXmlDoc = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            string sTaskType = "";
            string sScheduleType = "";
            string sSQL = "";
            string sLangCode = string.Empty;
            try
            {
                objArrayList = new ArrayList();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;

                if (p_objXmlin.SelectSingleNode("//ScheduleId") != null && p_objXmlin.SelectSingleNode("//ScheduleId").InnerText != "")
                {
                    sSQL = "SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM,"
                        + " JAN_RUN, FEB_RUN, MAR_RUN, APR_RUN, MAY_RUN, JUN_RUN, JUL_RUN, "
                        + " AUG_RUN, SEP_RUN, OCT_RUN, NOV_RUN, DEC_RUN, CONFIG, TASK_NAME, OPTIONSET_ID FROM TM_SCHEDULE"
                        + " WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                    using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                    {
                        if (objReader.Read())
                        {
                            objTmp = objXmlDoc.CreateElement("ScheduleId");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskType");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                            sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskName");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("TaskNameLabel");
                            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("ScheduleTypeId");
                            objTmp.InnerText = "5";
                            sScheduleType = "5";
                            objTmpElement.AppendChild(objTmp);

                            objTmp = objXmlDoc.CreateElement("Date");
                            objTmp.InnerText = Conversion.GetUIDate(objReader.GetString("NEXT_RUN_DTTM"), sLangCode, m_iClientId, configKeys, connectionStrings);
                            objTmpElement.AppendChild(objTmp);


                            EditSetXmlDocYearly(objXmlDoc, objTmpElement, objReader, ref objTmpXmlDoc);

                            EditSetXmlDoc2(objTmpXmlDoc, objXmlDoc, objTmpElement);

                            bool bIsDataIntegratorTask = IsDetailedStatusDisabled(Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId));
                            EditSetXmlDocSysMod(sTaskType, objXmlDoc, objTmpElement);

                            switch (Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId))
                            {
                                case TASK_WPA:
                                    break;

                                case TASK_BILL:
                                    objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");
                                    CaseTASK_BILLEdit(objTmpArgElement, objXmlDoc, objTmpElement);
                                    break;

                                case TASK_FINHIST:
                                    CaseTASK_FINHISTEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                                    break;

                                default:
                                    DefaultCaseEdit(objXmlDoc, bIsDataIntegratorTask, p_objXmlin, objTmpXmlDoc);
                                    break;
                            }

                        }
                    }
                    this.AddScheduleType(objXmlDoc, sScheduleType, sTaskType);

                }
                else
                {
                    SetXmdocScheduleIdNull(objXmlDoc, objTmpElement);
                }

                this.AddTimeZoneDetails(objXmlDoc);
            }

            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.Edit.Error", m_iClientId), objException);
            }
            finally
            {

                if (objSysSettings != null)
                    objSysSettings = null;
            }
            return objXmlDoc;
        }

        private void EditSetXmlDocYearly(XmlDocument objXmlDoc, XmlElement objTmpElement, DbReader objReader, ref XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            string sConfig = "";
            string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");

            sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToShortTimeString();

            objTmp = objXmlDoc.CreateElement("Time");
            objTmp.InnerText = Conversion.ToDbTime(Convert.ToDateTime(sNextRunDttm));
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Jan_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("JAN_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Feb_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("FEB_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Mar_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("MAR_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Apr_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("APR_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("May_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("MAY_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Jun_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("JUN_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Jul_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("JUL_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Aug_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("AUG_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Sep_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("SEP_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Oct_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("OCT_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Nov_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("NOV_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Dec_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("DEC_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Arguments");
            objTmp.InnerText = "";

            sConfig = objReader.GetString("CONFIG");
            objTmpXmlDoc = new XmlDocument();
            objTmpXmlDoc.LoadXml(sConfig);

            objTmp = objXmlDoc.CreateElement("OptionsetId");
            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
            objTmpElement.AppendChild(objTmp);



            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// Gets the xml for editing a Monthly schedule.
        /// </summary>
        /// <param name="p_objXmlin">Contains Schedule id</param>
        /// <returns>Xml containing the details of the schedule</returns>
        public XmlDocument EditMonthly(XmlDocument p_objXmlin)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            ArrayList objArrayList = null;
            XmlElement objTmpArgElement = null;
            XmlDocument objTmpXmlDoc = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            string sConfig = "";
            string sTaskType = "";
            string sScheduleType = "";
            string sSQL = "";
            string sLangCode = string.Empty;
            try
            {
                sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;
                objArrayList = new ArrayList();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);

                sSQL = "SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, CONFIG, TASK_NAME, OPTIONSET_ID FROM TM_SCHEDULE"
                    + " WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("ScheduleId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskType");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskName");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskNameLabel");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("ScheduleTypeId");
                        objTmp.InnerText = "4";
                        sScheduleType = "4";
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Month");
                        objTmp.InnerText = Conversion.ToDate(objReader.GetString("NEXT_RUN_DTTM")).Month.ToString();
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("DayOfMonth");
                        objTmp.InnerText = Conversion.ToDate(objReader.GetString("NEXT_RUN_DTTM")).Day.ToString();
                        objTmpElement.AppendChild(objTmp);

                        string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");

                        sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToShortTimeString();

                        objTmp = objXmlDoc.CreateElement("Time");
                        objTmp.InnerText = Conversion.ToDbTime(Convert.ToDateTime(sNextRunDttm));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Arguments");
                        objTmp.InnerText = "";

                        sConfig = objReader.GetString("CONFIG");
                        objTmpXmlDoc = new XmlDocument();
                        objTmpXmlDoc.LoadXml(sConfig);

                        objTmp = objXmlDoc.CreateElement("OptionsetId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
                        objTmpElement.AppendChild(objTmp);
                        objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
                        if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
                        {
                            objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                            objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                            objTmpElement.AppendChild(objTmp);
                        }

                        EditSetXmlDoc2(objTmpXmlDoc, objXmlDoc, objTmpElement);

                        bool bIsDataIntegratorTask = IsDetailedStatusDisabled(Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId));
                        this.EditSetXmlDocSysMod(sTaskType, objXmlDoc, objTmpElement);
                        switch (Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId))
                        {
                            case TASK_WPA:
                                break;
                            case TASK_BILL:
                                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");
                                CaseTASK_BILLEdit(objTmpArgElement, objXmlDoc, objTmpElement);
                                break;

                            case TASK_FINHIST:
                                CaseTASK_FINHISTEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                                break;
                            default:
                                DefaultCaseEdit(objXmlDoc, bIsDataIntegratorTask, p_objXmlin, objTmpXmlDoc);
                                break;
                        }

                    }
                }

                this.AddScheduleType(objXmlDoc, sScheduleType, sTaskType);
                this.AddTimeZoneDetails(objXmlDoc);

            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.Edit.Error", m_iClientId), objException);
            }
            finally
            {

                if (objSysSettings != null)
                    objSysSettings = null;
            }
            return objXmlDoc;
        }

        /// <summary>
        /// CaseTASK_BILLEdit
        /// </summary>
        /// <param name="objTmpArgElement"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void CaseTASK_BILLEdit(XmlElement objTmpArgElement, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("BillingOption");
                objTmp.InnerText = objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }

        }

        /// <summary>
        /// EditSetXmlDocSysMod
        /// </summary>
        /// <param name="sTaskType"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void EditSetXmlDocSysMod(string sTaskType, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            string sSQL = "SELECT NAME,DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + sTaskType;
            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    objTmp = objXmlDoc.CreateElement("TaskTypeText");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NAME"));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("IsDataIntegratorTask");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DISABLE_DETAILED_STATUS"));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("SystemModuleName");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"));
                    objTmpElement.AppendChild(objTmp);
                }
            }
        }

        private void EditSetXmlDocWeekly(XmlDocument objXmlDoc, XmlElement objTmpElement, DbReader objReader,ref XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            
            string sConfig = "";

            string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");

            sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToShortTimeString();

            objTmp = objXmlDoc.CreateElement("Time");
            objTmp.InnerText = Conversion.ToDbTime(Convert.ToDateTime(sNextRunDttm));
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Mon_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("MON_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Tue_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("TUE_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Wed_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("WED_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Thu_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("THU_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Fri_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("FRI_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Sat_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("SAT_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);
            objTmp = objXmlDoc.CreateElement("Sun_Run");
            objTmp.InnerText = Conversion.ConvertObjToBool(objReader.GetValue("SUN_RUN"), m_iClientId).ToString();
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Arguments");
            objTmp.InnerText = "";

            sConfig = objReader.GetString("CONFIG");
            objTmpXmlDoc = new XmlDocument();
            objTmpXmlDoc.LoadXml(sConfig);

            objTmp = objXmlDoc.CreateElement("OptionsetId");
            objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
            objTmpElement.AppendChild(objTmp);



            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// EditSetXmlDoc2
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void EditSetXmlDoc2(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;


            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailTaskStatus']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ETT") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailToAddr']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("LoginUserNameToEmail");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-EToAdd") ? objTmpArgElement.InnerText.Remove(0, 7).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }



            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JobFilesSend']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("chkRemove_JobFiles");
                objTmp.InnerText = objTmpArgElement.InnerText.Contains("-JFS") ? objTmpArgElement.InnerText.Remove(0, 4).Trim() : objTmpArgElement.InnerText;
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// CaseTASK_FINHISTEdit
        /// </summary>
        /// <param name="objTmpArgElement"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void CaseTASK_FINHISTEdit(XmlDocument objXmlDoc, XmlDocument objTmpXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("zerobasedfinhist"))
            {
                CaseTASK_FINHISTEdit2(objXmlDoc, objTmpElement, objTmpArgElement);

            }
            else if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("-full"))
            {
                objTmp = objXmlDoc.CreateElement("RecreateFinHist");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);

                if (objTmpArgElement.InnerText.Contains("-log"))
                {
                    objTmp = objXmlDoc.CreateElement("CreateLog");
                    objTmp.InnerText = "True";
                    objTmpElement.AppendChild(objTmp);
                }
            }
            else if (objTmpArgElement != null && objTmpArgElement.InnerText.Contains("-log"))
            {
                objTmp = objXmlDoc.CreateElement("CreateLog");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);
            }
            else
            {
                objTmp = objXmlDoc.CreateElement("ZeroBasedFinHist");
                objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("RecreateFinHist");
                objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);
            }

        }

        /// <summary>
        /// CaseTASK_FINHISTEdit2
        /// </summary>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objTmpArgElement"></param>
        private void CaseTASK_FINHISTEdit2(XmlDocument objXmlDoc, XmlElement objTmpElement, XmlElement objTmpArgElement)
        {
            XmlElement objTmp = null;
            const string CLAIM_BASED_FIN_HIST = "-zerobasedfinhist zerobasedcrit=claim";


            objTmp = objXmlDoc.CreateElement("ZeroBasedFinHist");
            objTmp.InnerText = "True";
            objTmpElement.AppendChild(objTmp);

            if (objTmpArgElement.InnerText.ToLower().Contains(CLAIM_BASED_FIN_HIST))
            {
                objTmp = objXmlDoc.CreateElement("ClaimBasedFinHist");
                objTmp.InnerText = "1";
            }
            else
            {
                objTmp = objXmlDoc.CreateElement("EventBasedFinHist");
                objTmp.InnerText = "2";
            }
            objTmpElement.AppendChild(objTmp);

            if (objTmpArgElement.InnerText.Contains("-full"))
            {
                objTmp = objXmlDoc.CreateElement("RecreateFinHist");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);
            }
            if (objTmpArgElement.InnerText.Contains("-log"))
            {
                objTmp = objXmlDoc.CreateElement("CreateLog");
                objTmp.InnerText = "True";
                objTmpElement.AppendChild(objTmp);
            }
        }

        /// <summary>
        /// DefaultCaseEdit
        /// </summary>
        /// <param name="objXmlDoc"></param>
        /// <param name="bIsDataIntegratorTask"></param>
        /// <param name="p_objXmlin"></param>
        /// <param name="objTmpXmlDoc"></param>
        private void DefaultCaseEdit(XmlDocument objXmlDoc, bool bIsDataIntegratorTask, XmlDocument p_objXmlin, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp = null;
            string sLangCode = string.Empty;
            XmlElement objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
            sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;


            if (bIsDataIntegratorTask && objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText != TASK_PRINT_SCH_CHECK_BATCH)
            {
                CaseTASKPRINTSCH_CHECK_BATCHDataIntTaskEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
            }
            switch (objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText)
            {
                case "TASK_FAS":
                    CaseTASK_FASEdit(objTmpXmlDoc, objTmpElement, objXmlDoc);
                    break;
                case "TASK_RESERVE_BALANCE":
                    this.GetUserDateFormat(objXmlDoc);
                    this.LoadResbalOptions(objXmlDoc, objTmpElement, objTmpXmlDoc);
                    break;
                case "TASK_WCRECALC_UTILITY":
                    this.LoadWcRecalcOptions(objXmlDoc, objTmpElement, objTmpXmlDoc);
                    break;
                case "TASK_PRINT_SCH_CHECK_BATCH":
                    CaseTASK_PRINTSCHCHECK_BATCHEdit(objXmlDoc, objTmpElement, objTmpXmlDoc);
                    break;
                case "TASK_BES":
                    CaseTASK_BESEdit(objTmpXmlDoc, objTmpElement, objXmlDoc);
                    break;

                case "TASK_PRINT_REGULAR_EOB_BATCH":
                    CaseTASK_PRINT_REGULAR_EOB_BATCHEdit(objTmpXmlDoc, objXmlDoc, objTmpElement);
                    break;
                case "TASK_AUTOFUNDSBATCH":
                    CaseTASK_AUTOFUNDSBATCHEdit(objTmpXmlDoc, objXmlDoc, objTmpElement);
                    break;
                case "TASK_DOWNSIZEUTILITY":
                    objTmp = objXmlDoc.CreateElement("DownsizeFileLocation");
                    objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[4].InnerText).Replace(@"\\", @"\").Trim().Substring(3));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("SingleFileName");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[5].InnerText).Trim().Substring(3);
                    objTmpElement.AppendChild(objTmp);
                    break;
                case "TASK_UPSIZEUtility":
                    CaseTASK_UPSIZEUtilityEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                    break;
                case "TASK_FDFToPDFConverter":
                    objTmp = objXmlDoc.CreateElement("NumberofRecords");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[4].InnerText);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("Duration");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[5].InnerText);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("DurationorRecords");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[6].InnerText);
                    objTmpElement.AppendChild(objTmp);
                    break;
                case "TASK_UPDATERECENTEVENTS":
                    objTmp = objXmlDoc.CreateElement("UserId");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[4].InnerText);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("RecordId");
                    objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[5].InnerText);
                    objTmpElement.AppendChild(objTmp);
                    break;
                case "TASK_DOCTORTF":

                    objTmp = objXmlDoc.CreateElement("Serverlist");
                    objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[4].InnerText).Trim().Substring(3)).Replace("\"", string.Empty);
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("SourceFileLocation");
                    objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[5].InnerText).Replace(@"\\", @"\").Trim().Substring(3));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("DestFileLocation");
                    objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[6].InnerText).Replace(@"\\", @"\").Trim().Substring(3));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("DbServer");
                    objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[7].InnerText).Trim().Substring(3)).Replace("\"", string.Empty);
                    objTmpElement.AppendChild(objTmp);
                    break;
                default:
                    GetPolicySystemsForEdit(ref objXmlDoc, objTmpXmlDoc, objTmpElement);
                    BindClaimBalDataForEdit(ref objXmlDoc, ref objTmpXmlDoc, sLangCode);
                    break;
            }


        }

        private void CaseTASK_UPSIZEUtilityEdit(XmlDocument objXmlDoc, XmlDocument objTmpXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            objTmp = objXmlDoc.CreateElement("DriversOption");
            objTmp.InnerText = ((objTmpXmlDoc.SelectNodes("//arg")[4].InnerText).Trim().Substring(3)).Replace("\"", string.Empty);
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("TNSService");
            objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[5].InnerText).Trim().Substring(3);
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Server");
            objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[6].InnerText).Trim().Substring(3);
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Database");
            objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[7].InnerText).Trim().Substring(3);
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("UserName");
            objTmp.InnerText = (objTmpXmlDoc.SelectNodes("//arg")[8].InnerText).Trim().Substring(3);
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("Password");
            objTmp.InnerText = RMCryptography.EncryptString((objTmpXmlDoc.SelectNodes("//arg")[9].InnerText).Trim().Substring(3));
            objTmpElement.AppendChild(objTmp);
        }

        private void CaseTASK_PRINTSCHCHECK_BATCHEdit(XmlDocument objXmlDoc, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//DocumentElement");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("DocumentElement");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

        }

        /// <summary>
        /// CaseTASK_AUTOFUNDSBATCHEdit
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void CaseTASK_AUTOFUNDSBATCHEdit(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='IncludeCombinedPyasFlag']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("IncludeCombinedPyasFlag");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='UseAdjusterLimitFlag']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("UseAdjusterLimitFlag");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='IncludeDistributiontypes']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {

                objTmp = objXmlDoc.CreateElement("IncludeDistributiontypes");
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemParent = null;
                XmlElement objElemTemp = null;
                string strCodeId = string.Empty;
                string sCodeValue = string.Empty;

                strCodeId = objTmpArgElement.InnerXml.Replace("\"", string.Empty);
                strCodeId = strCodeId.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(strCodeId))
                {
                    objElemParent = objXmlDoc.CreateElement("IncludeDistributiontype");
                    objTmp.AppendChild(objElemParent);

                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (" + strCodeId + ")");

                    using (DbReader objReader2 = DbFactory.GetDbReader(m_sDbConnstring, sbSql.ToString()))
                    {

                        while (objReader2.Read())
                        {
                            objElemTemp = objXmlDoc.CreateElement("Distributiontype");

                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID")));
                            objElemTemp.InnerText = objReader2.GetString("SHORT_CODE") + " " + objReader2.GetString("CODE_DESC");
                            objElemParent.AppendChild(objElemTemp);

                            sCodeValue = sCodeValue + " " + Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID"));
                        }
                    }

                }
                sCodeValue = sCodeValue.TrimStart(' ');
                objTmp.SetAttribute("codeid", sCodeValue);
                objTmpElement.AppendChild(objTmp);

            }
            CaseTASK_AUTOFUNDSBATCHEdit2(objTmpXmlDoc, objXmlDoc, objTmpElement);

        }

        /// <summary>
        /// CaseTASK_AUTOFUNDSBATCHEdit2
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void CaseTASK_AUTOFUNDSBATCHEdit2(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='IncludeAccounts']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {

                objTmp = objXmlDoc.CreateElement("IncludeAccounts");
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemTemp = null;
                string strCodeId = string.Empty;
                

                strCodeId = objTmpArgElement.InnerXml.Replace("|^|", " ");
                strCodeId = strCodeId.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(strCodeId))
                {
                    sbSql.Append(" SELECT ACCOUNT_ID,ACCOUNT_NAME FROM ACCOUNT WHERE ACCOUNT_ID IN (" + strCodeId + ")");

                    using (DbReader objReader2 = DbFactory.GetDbReader(m_sDbConnstring, sbSql.ToString()))
                    {

                        while (objReader2.Read())
                        {
                            objElemTemp = objXmlDoc.CreateElement("option");
                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader2.GetValue("ACCOUNT_ID")));
                            objElemTemp.InnerText = objReader2.GetString("ACCOUNT_NAME");
                            objTmp.AppendChild(objElemTemp);
                        }
                    }
                }

                objTmpElement.AppendChild(objTmp);

            }
        }

        /// <summary>
        /// CaseTASK_PRINT_REGULAR_EOB_BATCHEdit
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        private void CaseTASK_PRINT_REGULAR_EOB_BATCHEdit(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ProcessManualcheckFlag']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("ProcessManualcheckFlag");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimStatuses']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {

                objTmp = objXmlDoc.CreateElement("ExcludeClaimStatuses");
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemParent = null;
                XmlElement objElemTemp = null;
                string strCodeId = string.Empty;
                string sCodeValue = string.Empty;

                strCodeId = objTmpArgElement.InnerXml.Replace("\"", string.Empty);
                strCodeId = strCodeId.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(strCodeId))
                {
                    objElemParent = objXmlDoc.CreateElement("ExcludeClaimStatus");
                    objTmp.AppendChild(objElemParent);

                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (" + strCodeId + ")");

                    using (DbReader objReader2 = DbFactory.GetDbReader(m_sDbConnstring, sbSql.ToString()))
                    {

                        while (objReader2.Read())
                        {
                            objElemTemp = objXmlDoc.CreateElement("ClaimType");

                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID")));
                            objElemTemp.InnerText = objReader2.GetString("SHORT_CODE") + " " + objReader2.GetString("CODE_DESC");
                            objElemParent.AppendChild(objElemTemp);

                            sCodeValue = sCodeValue + " " + Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID"));
                        }
                    }

                }

                sCodeValue = sCodeValue.TrimStart(' ');
                objTmp.SetAttribute("codeid", sCodeValue);

                objTmpElement.AppendChild(objTmp);

            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='IgnoreCheckNoforNonZeroPymnts']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("IgnoreCheckNoforNonZeroPymnts");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='IncludeEFTPymnts']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("IncludeEFTPymnts");
                objTmp.InnerXml = objTmpArgElement.InnerXml;
                objTmpElement.AppendChild(objTmp);
            }

            CaseTASK_PRINT_REGULAR_EOB_BATCHEdit2(objTmpXmlDoc, objTmpElement, objXmlDoc);


            CaseTASK_PRINT_REGULAR_EOB_BATCHEdit3(objTmpXmlDoc, objTmpElement, objXmlDoc);

        }

        private void CaseTASK_PRINT_REGULAR_EOB_BATCHEdit2(XmlDocument objTmpXmlDoc, XmlElement objTmpElement, XmlDocument objXmlDoc)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimPolicyLOBs']");

            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {

                objTmp = objXmlDoc.CreateElement("ExcludeClaimPolicyLOBs");
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemParent = null;
                XmlElement objElemTemp = null;
                string strCodeId = string.Empty;
                string sCodeValue = string.Empty;

                strCodeId = objTmpArgElement.InnerXml.Replace("\"", string.Empty);
                strCodeId = strCodeId.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(strCodeId))
                {
                    objElemParent = objXmlDoc.CreateElement("ExcludeClaimPolicyLOBs");
                    objTmp.AppendChild(objElemParent);

                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (" + strCodeId + ")");

                    using (DbReader objReader2 = DbFactory.GetDbReader(m_sDbConnstring, sbSql.ToString()))
                    {

                        while (objReader2.Read())
                        {
                            objElemTemp = objXmlDoc.CreateElement("ClaimPolicyLobs");

                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID")));
                            objElemTemp.InnerText = objReader2.GetString("SHORT_CODE") + " " + objReader2.GetString("CODE_DESC");
                            objElemParent.AppendChild(objElemTemp);
                            sCodeValue = sCodeValue + " " + Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID"));
                        }
                    }

                }

                sCodeValue = sCodeValue.TrimStart(' ');
                objTmp.SetAttribute("codeid", sCodeValue);

                objTmpElement.AppendChild(objTmp);

            }
        }

        private void CaseTASK_PRINT_REGULAR_EOB_BATCHEdit3(XmlDocument objTmpXmlDoc, XmlElement objTmpElement, XmlDocument objXmlDoc)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ExcludeClaimTypes']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {

                objTmp = objXmlDoc.CreateElement("ExcludeClaimTypes");
                StringBuilder sbSql = new StringBuilder();
                XmlElement objElemParent = null;
                XmlElement objElemTemp = null;
                string strCodeId = string.Empty;
                string sCodeValue = string.Empty;

                strCodeId = objTmpArgElement.InnerXml.Replace("\"", string.Empty);
                strCodeId = strCodeId.Trim().Replace(" ", ",");
                if (!string.IsNullOrWhiteSpace(strCodeId))
                {
                    objElemParent = objXmlDoc.CreateElement("ExcludeClaimTypes");
                    objTmp.AppendChild(objElemParent);

                    sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
                    sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                    sbSql.Append(" AND CODES.CODE_ID IN (" + strCodeId + ")");

                    using (DbReader objReader2 = DbFactory.GetDbReader(m_sDbConnstring, sbSql.ToString()))
                    {
                        while (objReader2.Read())
                        {
                            objElemTemp = objXmlDoc.CreateElement("ClaimTypes");

                            objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID")));
                            objElemTemp.InnerText = objReader2.GetString("SHORT_CODE") + " " + objReader2.GetString("CODE_DESC");
                            objElemParent.AppendChild(objElemTemp);
                            sCodeValue = sCodeValue + " " + Conversion.ConvertObjToStr(objReader2.GetValue("CODE_ID"));
                        }
                    }

                }

                sCodeValue = sCodeValue.TrimStart(' ');
                objTmp.SetAttribute("codeid", sCodeValue);

                objTmpElement.AppendChild(objTmp);

            }
        }

        /// <summary>
        /// CaseTASK_BESEdit
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objXmlDoc"></param>
        private void CaseTASK_BESEdit(XmlDocument objTmpXmlDoc, XmlElement objTmpElement, XmlDocument objXmlDoc)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user' and @role='admin']");
            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("AdminLogin");
                objTmp.InnerText = objTmpArgElement.InnerText;
                if (objTmp.InnerText.Contains("-au"))
                    objTmp.InnerText = objTmp.InnerText.Remove(0, 3);
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='password' and @role='admin']");

            if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("AdminPassword");
                objTmp.InnerText = RMCryptography.DecryptString(objTmpArgElement.InnerText);
                if (objTmp.InnerText.Contains("-ap"))
                    objTmp.InnerText = objTmp.InnerText.Remove(0, 3);
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void CaseTASKPRINTSCH_CHECK_BATCHDataIntTaskEdit(XmlDocument objXmlDoc, XmlDocument objTmpXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmp = null;
            if (objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE || objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CLAIM_BALANCING)
            {

                if (objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_POLICY_SYSTEM_UPDATE && !object.ReferenceEquals(objTmpXmlDoc.SelectNodes("//arg")[2], null))
                {
                    objTmp = objXmlDoc.CreateElement("PolicySystemId");
                    objTmp.InnerText = objTmpXmlDoc.SelectNodes("//arg")[2].InnerText;
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("dtActivity");
                    objTmp.InnerText = objTmpXmlDoc.SelectNodes("//arg")[6].InnerText;
                    objTmpElement.AppendChild(objTmp);
                }

                XmlDocument objdoc = GetPolicySystems();

                
                XmlNode objNewPolicyListNode = objXmlDoc.CreateElement("PolicySystemList");
                objNewPolicyListNode.AppendChild(objXmlDoc.ImportNode(objdoc.SelectSingleNode("//PolicySystems"), true));
            }

            else if (objXmlDoc.SelectSingleNode("//SystemModuleName").InnerText == TASK_CURRENCY_EXCHANGE_INTERFACE)
            {
                SettingsForEditCurrencyExchangeInterface(objXmlDoc, objTmpElement, objTmpXmlDoc);
            }
        }

        /// <summary>
        /// CaseTASK_FASEdit
        /// </summary>
        /// <param name="objTmpXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objXmlDoc"></param>
        private void CaseTASK_FASEdit(XmlDocument objTmpXmlDoc, XmlElement objTmpElement, XmlDocument objXmlDoc)
        {
            XmlElement objTmp = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            XmlElement objTmpArgElement = null;
            objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
            objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);

            CaseTASK_FASEdit2(objTmpXmlDoc, objXmlDoc, objTmpElement, objCache);


            CaseTASK_FASEdit3(objTmpXmlDoc, objXmlDoc, objTmpElement, objCache);

            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "FASFolder");
            objTmp.InnerXml = objSysSettings.FASFolder;
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "FASServer");
            objTmp.InnerXml = objSysSettings.FASServer;
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "FASPassword");
            objTmp.InnerXml = objSysSettings.FASPassword;
            objTmpElement.AppendChild(objTmp);

            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "FASUserId");
            objTmp.InnerXml = objSysSettings.FASUserId;
            objTmpElement.AppendChild(objTmp);

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='FASToDate']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("FASToDate");

                if (objTmpArgElement.InnerText.Contains("-nt"))
                {

                    objTmp.InnerXml = (objTmpArgElement.InnerXml.Contains("/")) ? objTmp.InnerXml.Remove(0, 3) : Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), m_langCode, m_iClientId, configKeys, connectionStrings);
                }

                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='FASFromDate']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("FASFromDate");

                if (objTmpArgElement.InnerText.Contains("-nf"))
                {
                    objTmp.InnerXml = (objTmpArgElement.InnerXml.Contains("/")) ? objTmp.InnerXml.Remove(0, 3) : Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), m_langCode, m_iClientId, configKeys, connectionStrings);
                }

                objTmpElement.AppendChild(objTmp);
            }
            CaseTASK_FASEdit4(objTmpXmlDoc, objXmlDoc, objTmpElement);
        }

        private void CaseTASK_FASEdit4(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;



            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='UFromDate']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("UFromDate");

                if (objTmpArgElement.InnerText.Contains("-nm"))
                {

                    objTmp.InnerXml = (objTmpArgElement.InnerXml.Contains("/")) ? objTmp.InnerXml.Remove(0, 3) : Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), m_langCode, m_iClientId, configKeys, connectionStrings);
                }

                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='UToDate']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty)
            {
                objTmp = objXmlDoc.CreateElement("UToDate");

                if (objTmpArgElement.InnerText.Contains("-nn"))
                {

                    objTmp.InnerXml = (objTmpArgElement.InnerXml.Contains("/")) ? objTmp.InnerXml.Remove(0, 3) : Conversion.GetUIDate(objTmpArgElement.InnerXml.Remove(0, 3), m_langCode, m_iClientId, configKeys, connectionStrings);
                }

                objTmpElement.AppendChild(objTmp);
            }
        }

        private void CaseTASK_FASEdit3(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement, LocalCache objCache)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            XmlElement objTmpChild = null;
            StringBuilder sbSql = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimStatusCode']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty && (objTmpArgElement.InnerText.Contains("-ns")))
            {
                objTmpArgElement.InnerXml = objTmpArgElement.InnerXml.Remove(0, 3);
                if (!string.IsNullOrEmpty(objTmpArgElement.InnerXml))
                {
                    string[] lstClmStatus = objTmpArgElement.InnerText.Split(',');
                    objTmp = objXmlDoc.CreateElement("control");
                    objTmp.SetAttribute("name", "txtRelatedComponents");

                    for (int Icount = 0; Icount < lstClmStatus.Length; Icount++)
                    {
                        objTmp.InnerText = (Icount.Equals(0)) ? lstClmStatus[Icount] : objTmp.InnerText + "," + lstClmStatus[Icount];
                    }
                    objTmpElement.AppendChild(objTmp);                    
                    objTmp = objXmlDoc.CreateElement("control");
                    objTmp.SetAttribute("name", "lstRelatedLossComponents");

                    for (int Icount = 0; Icount < lstClmStatus.Length; Icount++)
                    {
                        sClmStatusLst = sClmStatusLst + "," + lstClmStatus[Icount] + ",";
                        objTmpChild = objXmlDoc.CreateElement("option");
                        objTmpChild.SetAttribute("value", lstClmStatus[Icount]);
                        objTmpChild.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(lstClmStatus[Icount], m_iClientId)).Trim() + " - " + objCache.GetCodeDesc(Conversion.ConvertObjToInt(lstClmStatus[Icount], m_iClientId)).Trim();
                        objTmp.AppendChild(objTmpChild);
                    }
                    objTmpElement.AppendChild(objTmp);
                }
            }

            //Start Claim Status Not Related List box
            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "lstAvailableLossComponents");

            sbSql = new StringBuilder();
            sbSql.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND CODES.TABLE_ID=1002");
            sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");

            CaseTASK_FASEdit5(sbSql, objXmlDoc, ref objTmp);

            objTmpElement.AppendChild(objTmp);
            //End Claim Status Not Related List box
        }

        private void CaseTASK_FASEdit5(StringBuilder sbSql, XmlDocument objXmlDoc, ref XmlElement objTmp)
        {
            XmlElement objTmpChild = null;
            using (DataSet objDS = DbFactory.GetDataSet(m_sDbConnstring, sbSql.ToString(), m_iClientId))
            {
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    if (!sClmStatusLst.Contains("," + Conversion.ConvertObjToStr(dr["CODE_ID"]) + ","))
                    {
                        objTmpChild = objXmlDoc.CreateElement("option");
                        objTmpChild.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objTmpChild.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                            + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objTmp.AppendChild(objTmpChild);
                    }
                }
            }
        }

        private void CaseTASK_FASEdit2(XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc, XmlElement objTmpElement, LocalCache objCache)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            XmlElement objTmpChild = null;
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimTypeCode']");
            if (objTmpArgElement != null && objTmpArgElement.InnerXml != string.Empty && objTmpArgElement.InnerText.Contains("-ny"))
            {
                objTmpArgElement.InnerXml = objTmpArgElement.InnerXml.Remove(0, 3);

                string[] lstClmType = objTmpArgElement.InnerText.Split(',');

                objTmp = objXmlDoc.CreateElement("control");
                objTmp.SetAttribute("name", "txtRelatedCTypeComponents");

                for (int Icount = 0; Icount < lstClmType.Length; Icount++)
                {

                    objTmp.InnerText = (Icount.Equals(0)) ? lstClmType[Icount] : objTmp.InnerText + "," + lstClmType[Icount];

                }
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("control");
                objTmp.SetAttribute("name", "lstRelatedCTypeComponents");

                for (int Icount = 0; Icount < lstClmType.Length; Icount++)
                {
                    sClmTypeLst = sClmTypeLst + "," + lstClmType[Icount] + ",";
                    objTmpChild = objXmlDoc.CreateElement("option");
                    objTmpChild.SetAttribute("value", lstClmType[Icount]);
                    objTmpChild.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(lstClmType[Icount], m_iClientId)).Trim() + " - " + objCache.GetCodeDesc(Conversion.ConvertObjToInt(lstClmType[Icount], m_iClientId)).Trim();
                    objTmp.AppendChild(objTmpChild);
                }

                objTmpElement.AppendChild(objTmp);
            }

            objTmp = objXmlDoc.CreateElement("control");
            objTmp.SetAttribute("name", "lstAvailableCTypeComponents");

            StringBuilder sbSql = new StringBuilder();
            sbSql.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC FROM CODES, CODES_TEXT ");
            sbSql.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID");
            sbSql.Append(" AND CODES.TABLE_ID=1023");
            sbSql.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033");

            using (DataSet objDS = DbFactory.GetDataSet(m_sDbConnstring, sbSql.ToString(), m_iClientId))
            {
                foreach (DataRow dr in objDS.Tables[0].Rows)
                {
                    if (!sClmTypeLst.Contains("," + Conversion.ConvertObjToStr(dr["CODE_ID"]) + ","))
                    {
                        objTmpChild = objXmlDoc.CreateElement("option");
                        objTmpChild.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objTmpChild.InnerText = Conversion.ConvertObjToStr(dr["SHORT_CODE"]).Trim() + " - "
                            + Conversion.ConvertObjToStr(dr["CODE_DESC"]).Trim();
                        objTmp.AppendChild(objTmpChild);
                    }
                }
            }
            objTmpElement.AppendChild(objTmp);
        }

        private void AddScheduleType(XmlDocument objXmlDoc, string sScheduleType, string sTaskType)
        {
            string sSQL = "";
            XmlElement objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
            XmlElement objTmp = null;

            sSQL = "SELECT NAME,DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = " + sTaskType;
            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    objTmp = objXmlDoc.CreateElement("TaskTypeText");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NAME"));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("IsDataIntegratorTask");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DISABLE_DETAILED_STATUS"));
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("SystemModuleName");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"));
                    objTmpElement.AppendChild(objTmp);
                }
            }

            sSQL = "SELECT SCHEDULE_TYPE FROM TM_SCHEDULE_TYPE WHERE SCHEDULE_TYPE_ID = " + sScheduleType;
            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                if (objReader.Read())
                {
                    objTmp = objXmlDoc.CreateElement("ScheduleTypeText");
                    objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_TYPE"));
                    objTmpElement.AppendChild(objTmp);
                }
            }
            objTmp = objXmlDoc.CreateElement("ScheduleType");

            sSQL = "SELECT SCHEDULE_TYPE_ID, SCHEDULE_TYPE FROM TM_SCHEDULE_TYPE";
            using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1));
                    objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                    objTmp.AppendChild(objTmpElement);
                }
            }
        }

        /// <summary>
        /// Gets the xml for editing a Periodical schedule.
        /// </summary>
        /// <param name="p_objXmlin">Contains Schedule id</param>
        /// <returns>Xml containing the details of the schedule</returns>
        public XmlDocument EditPeriodical(XmlDocument p_objXmlin)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            ArrayList objArrayList = null;
            XmlElement objTmpArgElement = null;
            XmlDocument objTmpXmlDoc = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            string sConfig = "";
            string sTaskType = "";
            string sScheduleType = "";
            string sTaskName = string.Empty;
            string sSubTaskName = "None";
            int iSubTaskValue = 0;
            string sSQL = "";
            string sLangCode = string.Empty;
            try
            {
                objArrayList = new ArrayList();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);
                objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objSysSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                sLangCode = p_objXmlin.SelectSingleNode("//LangCode") != null ? p_objXmlin.SelectSingleNode("//LangCode").InnerText : string.Empty;
                sSQL = "SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, INTERVAL_TYPE_ID, INTERVAL, CONFIG, TASK_NAME, OPTIONSET_ID FROM TM_SCHEDULE"
                    + " WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                using (DbReader objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {

                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("ScheduleId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskType");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        sTaskType = Conversion.ConvertObjToStr(objReader.GetValue("TASK_TYPE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        sTaskName = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));

                        iSubTaskValue = this.GetSubTaskId(ref sTaskName, ref sSubTaskName);

                        objTmp = objXmlDoc.CreateElement("TaskName");

                        objTmp.InnerText = sTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("TaskNameLabel");
                        objTmp.InnerText = sTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("SubTaskNameLabel");
                        objTmp.InnerText = sSubTaskName;
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("SubTaskValue");
                        objTmp.InnerText = iSubTaskValue.ToString();
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("ScheduleTypeId");
                        objTmp.InnerText = "2";
                        sScheduleType = "2";
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Date");
                        objTmp.InnerText = Conversion.GetUIDate(objReader.GetString("NEXT_RUN_DTTM"), sLangCode, m_iClientId, configKeys, connectionStrings);
                        objTmpElement.AppendChild(objTmp);

                        string sNextRunDttm = objReader.GetString("NEXT_RUN_DTTM");

                        sNextRunDttm = Conversion.ToDate(sNextRunDttm).ToShortDateString() + " " + Conversion.ToDate(sNextRunDttm).ToShortTimeString();

                        objTmp = objXmlDoc.CreateElement("Time");
                        objTmp.InnerText = Conversion.ToDbTime(Convert.ToDateTime(sNextRunDttm));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("IntervalTypeId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INTERVAL_TYPE_ID"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Interval");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INTERVAL"));
                        objTmpElement.AppendChild(objTmp);

                        objTmp = objXmlDoc.CreateElement("Arguments");
                        objTmp.InnerText = "";

                        sConfig = objReader.GetString("CONFIG");
                        objTmpXmlDoc = new XmlDocument();
                        objTmpXmlDoc.LoadXml(sConfig);

                        objTmp = objXmlDoc.CreateElement("OptionsetId");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("OPTIONSET_ID"));
                        objTmpElement.AppendChild(objTmp);


                        objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EmailSend']");
                        if (objTmpArgElement != null && objTmpArgElement.InnerText != string.Empty)
                        {
                            objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                            objTmp.InnerText = objTmpArgElement.InnerText.Contains("-ES") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                            objTmpElement.AppendChild(objTmp);
                        }
                        EditSetXmlDoc2(objTmpXmlDoc, objXmlDoc, objTmpElement);

                        bool bIsDataIntegratorTask = IsDetailedStatusDisabled(Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId));
                        EditSetXmlDocSysMod(sTaskType, objXmlDoc, objTmpElement);

                        switch (Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId))
                        {
                            case TASK_WPA:
                                break;

                            case TASK_BILL:
                                objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='user']");
                                CaseTASK_BILLEdit(objTmpArgElement, objXmlDoc, objTmpElement);
                                break;

                            case TASK_FINHIST:
                                CaseTASK_FINHISTEdit(objXmlDoc, objTmpXmlDoc, objTmpElement);
                                break;

                            default:
                                DefaultCaseEdit(objXmlDoc, bIsDataIntegratorTask, p_objXmlin, objTmpXmlDoc);
                                break;
                        }

                    }
                }

                this.AddScheduleType(objXmlDoc, sScheduleType, sTaskType);
                this.AddTimeZoneDetails(objXmlDoc);

            }

            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.Edit.Error", m_iClientId), objException);
            }
            finally
            {

                if (objSysSettings != null)
                    objSysSettings = null;
            }
            return objXmlDoc;

        }


        /// <summary>
        /// This function takes argument from in XML and generate XML for Save
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objArgElement"></param>
        private void SettingsForSaveCurrencyExchangeInterface(XmlDocument p_objXmlDoc, XmlDocument objXmlDoc, ref XmlElement objTmpElement, ref XmlElement objArgElement)
        {
            string sDefaultPort = "21";

            if (objXmlDoc.SelectSingleNode("//Args") != null)
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
            }
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);


            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ds" + m_sDataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = "-ru" + m_sLoginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            m_sPassword = "-rp" + RMX_TM_PWD;
            objArgElement.InnerText = RMCryptography.EncryptString(m_sPassword);
            objTmpElement.AppendChild(objArgElement);

            //For Cloud-Start
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = "-ci" + Convert.ToString(m_iClientId);
            objTmpElement.AppendChild(objArgElement);
            //For Cloud-End

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "currencyexchange");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "filesource");
            string sFileSource = "";
            if (p_objXmlDoc.SelectSingleNode("//FileSource") != null)
            {
                sFileSource = p_objXmlDoc.SelectSingleNode("//FileSource").InnerText;
                objArgElement.InnerText = sFileSource;
            }
            objTmpElement.AppendChild(objArgElement);

            switch (sFileSource)
            {
                case "1":
                    //New argument for file path and File name

                    objArgElement = objXmlDoc.CreateElement("arg");
                    GetArgumentForFilePath(objXmlDoc, p_objXmlDoc, objTmpElement, objArgElement);
                    break;

                case "2":
                    //New argument for FTP Server Name, Port, uname and pass

                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ftpservername");
                    GetArgumentForFTPserverName(objXmlDoc, p_objXmlDoc, objTmpElement, objArgElement, sDefaultPort);
                    break;
            }

        }

        private void GetArgumentForFilePath(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc, XmlElement objTmpElement, XmlElement objArgElement)
        {
            objArgElement.SetAttribute("type", "filepath");
            if (p_objXmlDoc.SelectSingleNode("//FilePath") != null)
            {
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//FilePath").InnerText + "\"";
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "filename");
            if (p_objXmlDoc.SelectSingleNode("//FileName") != null)
            {
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//FileName").InnerText + "\"";
            }
            objTmpElement.AppendChild(objArgElement);
        }

        private void GetArgumentForFTPserverName(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc, XmlElement objTmpElement, XmlElement objArgElement, string sDefaultPort)
        {
            if (p_objXmlDoc.SelectSingleNode("//FTPServerName") != null)
            {
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//FTPServerName").InnerText;
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverport");

            if (p_objXmlDoc.SelectSingleNode("//FTPPort") != null)
            {
                objArgElement.InnerText = string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//FTPPort").InnerText) ? sDefaultPort : p_objXmlDoc.SelectSingleNode("//FTPPort").InnerText;
            }
            else
            {
                objArgElement.InnerText = sDefaultPort;
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverusername");
            if (p_objXmlDoc.SelectSingleNode("//FTPUserName") != null)
            {
                objArgElement.InnerText = p_objXmlDoc.SelectSingleNode("//FTPUserName").InnerText;
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpserverpassword");
            if (p_objXmlDoc.SelectSingleNode("//FTPPassword") != null)
            {
                objArgElement.InnerText = RMCryptography.EncryptString(p_objXmlDoc.SelectSingleNode("//FTPPassword").InnerText);
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpfilepath");
            if (p_objXmlDoc.SelectSingleNode("//FTPFilePath") != null)
            {
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//FTPFilePath").InnerText + "\"";
            }
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "ftpfilename");
            if (p_objXmlDoc.SelectSingleNode("//FTPFileName") != null)
            {
                objArgElement.InnerText = "\"" + p_objXmlDoc.SelectSingleNode("//FTPFileName").InnerText + "\"";
            }
            objTmpElement.AppendChild(objArgElement);
        }

        /// <summary>
        /// This function takes argument from in XML and generate XML for to show on UI
        /// </summary>
        /// <param name="objXmlDoc"></param>
        /// <param name="objTmpElement"></param>
        /// <param name="objTmp"></param>
        /// <param name="objTmpXmlDoc"></param>
        /// <returns></returns>
        private void SettingsForEditCurrencyExchangeInterface(XmlDocument objXmlDoc, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlNodeList objXmlNodeList = objTmpXmlDoc.SelectNodes("//arg");
            XmlElement objTmp = null;

            if (objXmlNodeList != null)
            {
                foreach (XmlNode objXmlNode in objXmlNodeList)
                {
                    if (objXmlNode.Attributes["type"] != null)
                    {
                        switch (objXmlNode.Attributes["type"].Value.ToString())
                        {
                            case "filesource":
                                objTmp = objXmlDoc.CreateElement("FileSource");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "filepath":
                                objTmp = objXmlDoc.CreateElement("FilePath");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "filename":
                                objTmp = objXmlDoc.CreateElement("FileName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            //For FTP
                            case "ftpservername":
                                objTmp = objXmlDoc.CreateElement("FTPServerName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverport":
                                objTmp = objXmlDoc.CreateElement("FTPPort");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverusername":
                                objTmp = objXmlDoc.CreateElement("FTPUserName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpserverpassword":
                                objTmp = objXmlDoc.CreateElement("FTPPassword");
                                if (!string.IsNullOrEmpty(objXmlNode.InnerText))
                                {
                                    objTmp.InnerText = RMCryptography.DecryptString(objXmlNode.InnerText);
                                }
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpfilepath":
                                objTmp = objXmlDoc.CreateElement("FTPFilePath");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            case "ftpfilename":
                                objTmp = objXmlDoc.CreateElement("FTPFileName");
                                objTmp.InnerText = objXmlNode.InnerText;
                                objTmpElement.AppendChild(objTmp);
                                break;
                            default:
                                break;
                        }

                    }
                }
            }

        }
        
        //JIRA RMA-4606 nshah28 end
        /// <summary>
        /// Deletes the selected schedule.
        /// </summary>
        /// <param name="p_objXmlin">contains Schedule id</param>
        public void DeleteSchedule(XmlDocument p_objXmlin)
        {
            DbCommand objCommand = null;
            DbConnection objConn = null;
            string sSQL = "";
            try
            {
                objConn = DbFactory.GetDbConnection(ConnectionString);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                
                DeleteDAStagingDatabaseEntries(p_objXmlin.SelectSingleNode("//ScheduleId").InnerText, objCommand);
                
                sSQL = "DELETE FROM TM_SCHEDULE WHERE SCHEDULE_ID = " + p_objXmlin.SelectSingleNode("//ScheduleId").InnerText;
                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery();

            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.DeleteSchedule.Error", m_iClientId), objException);
            }
            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                }
            }
        }

        /// <summary>
        /// Deletes scheduled task.
        /// </summary>
        /// <param name="Task Name"></param>
        /// <param name="Policy System ID"></param>
        /// <param name="Interval Type"></param>
        /// <param name="interval"></param>
        /// <param name="Data Source Nanme"</param>
        /// <returns></returns>

        public void DeleteSchedule(string TaskName, string PolicySystemID, string intervaltype, string interval, string DSN)
        {
            string sSQL = string.Empty;            
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            DbConnection objConn = null;
            eDatabaseType m_sDatabaseType = 0;

            objConn = DbFactory.GetDbConnection(m_sDbConnstring);
            objConn.Open();
            m_sDatabaseType = objConn.DatabaseType;
            try
            {
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sSQL = string.Format("DELETE FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1} AND INTERVAL <= {2} AND TM_DSN = {3}" +
                       " AND cast(config as XML).value('(/Task/Args/arg)[3]','VARCHAR(100)')=  {4}"
                       , "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");
                    dictParams.Add("TaskName", TaskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", DSN);
                    dictParams.Add("POLICYSYSTEMID", PolicySystemID);

                    DbFactory.ExecuteNonQuery(ConnectionString, sSQL, dictParams);
                }
                else if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    sSQL = string.Format("DELETE FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1}"
                   + " AND INTERVAL <= {2} AND TM_DSN = {3}"
                   + " AND extractvalue(xmltype(config), '(/Task/Args/arg)[3]') = {4}"
                   , "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");

                    dictParams.Add("TaskName", TaskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", DSN);
                    dictParams.Add("POLICYSYSTEMID", PolicySystemID);

                    DbFactory.ExecuteNonQuery(ConnectionString, sSQL, dictParams);
                }
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.DeleteSchedule.Error", m_iClientId), objException);
            }
        }
        
        private void DeleteDAStagingDatabaseEntries(string sScheduleId, DbCommand objCommand)
        {
            
            int iOptionSetID = 0;
            string sSQL = string.Empty;
            string sAccessStagingDataSource = string.Empty;

            try
            {
                sAccessStagingDataSource = connectionStrings.AccessStagingDataSource;//rkaur27

                sSQL = "SELECT OPTIONSET_ID FROM TM_SCHEDULE WHERE (TASK_TYPE_ID = (SELECT TASK_TYPE_ID FROM TM_TASK_TYPE WHERE NAME = 'DIS' ))"
                       + " AND SCHEDULE_ID = " + sScheduleId;

                objCommand.CommandText = sSQL;

                iOptionSetID = Conversion.ConvertStrToInteger(objCommand.ExecuteScalar().ToString());

                if (iOptionSetID > 0)
                {
                    sSQL = "SELECT NAME FROM SYS.TABLES";

                    using (DbReader objDbreader = DbFactory.ExecuteReader(sAccessStagingDataSource, sSQL))
                    {
                        while (objDbreader.Read())
                        {
                            sSQL = string.Format(@"DELETE FROM [{0}] WHERE OPTIONSET_ID = {1}", objDbreader.GetString("NAME"), iOptionSetID);

                            DbFactory.ExecuteNonQuery(sAccessStagingDataSource, sSQL);

                        }
                    }
                }
            }
            catch (Exception) {
                throw;
            }

        }

        /// <summary>
        /// This method gets the available task types and schedule types from db.
        /// </summary>
        /// <returns>The xml containing task type and schedule type options.</returns>
        public XmlDocument GetDetails(string sPageId)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            DbReader objReader = null;
            string sSQL = "";
            string sDisableStatusFlag = string.Empty;
            string sSystemModuleName = string.Empty;
            ArrayList objRemoveJobsList = null;
            SysSettings objsettings = null;
            try
            {
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Details");
                objXmlDoc.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("TaskType");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("option");
                objTmpElement.InnerText = "";
                objTmpElement.SetAttribute("value", "");
                objTmp.AppendChild(objTmpElement);
                objRemoveJobsList = new ArrayList();
                objsettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                if (!objsettings.UsePolicyInterface)
                {
                    objRemoveJobsList.Add("PolicySystemUpdate");

                    objRemoveJobsList.Add("ClaimBalancing");

                }
                objRemoveJobsList.Add("LossCodeMappingImport");
                if (!objsettings.ScheduleExecutiveSummaryInOfflineMode)
                    objRemoveJobsList.Add("ExecutiveSummaryScheduler");
                objRemoveJobsList.Add("OSHAReports");
                if (objsettings.UseMultiCurrency == 0)
                {
                    objRemoveJobsList.Add("CurrencyExchangeInterface");
                }
                if (!objsettings.RMXAMLEnable)
                {
                    objRemoveJobsList.Add("SubproAmali");
                }
                if (!objsettings.RMXVPEnable)
                {
                    objRemoveJobsList.Add("Viewpost");
                }

                sSQL = "SELECT TASK_TYPE_ID, NAME, DISABLE_DETAILED_STATUS, SYSTEM_MODULE_NAME FROM TM_TASK_TYPE";
                using (objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        if (objRemoveJobsList.Contains(Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"))))
                        {
                            continue;
                        }
                        objTmpElement = objXmlDoc.CreateElement("option");
                        objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1));
                        objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                        objTmp.AppendChild(objTmpElement);

                        UpdateModuleNameStatusFlag(ref sDisableStatusFlag, ref sSystemModuleName, objReader);
                    }
                }

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");

                objTmp = objXmlDoc.CreateElement("ScheduleType");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("option");
                objTmpElement.InnerText = "";
                objTmpElement.SetAttribute("value", "");
                objTmp.AppendChild(objTmpElement);

                sSQL = "SELECT SCHEDULE_TYPE_ID, SCHEDULE_TYPE FROM TM_SCHEDULE_TYPE";
                objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                while (objReader.Read())
                {
                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmpElement.InnerText = Globalization.GetLocalResourceString("li" + Conversion.ConvertObjToStr(objReader.GetValue(1)), 0, sPageId, m_iClientId);
                    objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                    objTmp.AppendChild(objTmpElement);
                }

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("DisableDetailedStatus");
                objTmp.InnerText = sDisableStatusFlag;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("SystemModuleName");
                objTmp.InnerText = sSystemModuleName;
                objTmpElement.AppendChild(objTmp);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                objTmp = objXmlDoc.CreateElement("IsMultiCovOn");
                objTmp.InnerText = this.IsMultiCoverage;
                objTmpElement.AppendChild(objTmp);

                this.AddTimeZoneDetails(objXmlDoc);

            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetDetails.Error", m_iClientId), objException);
            }
            finally
            {
                objsettings = null;
            }
            return objXmlDoc;
        }

        private void UpdateModuleNameStatusFlag(ref string sDisableStatusFlag, ref string sSystemModuleName, DbReader objReader)
        {
            if (String.IsNullOrEmpty(sDisableStatusFlag))
            {
                sDisableStatusFlag = Conversion.ConvertObjToStr(objReader.GetValue(2));
            }
            else
            {
                sDisableStatusFlag = sDisableStatusFlag + "^*^*^" + Conversion.ConvertObjToStr(objReader.GetValue(2));
            }

            if (String.IsNullOrEmpty(sSystemModuleName))
            {
                if (String.IsNullOrEmpty(Conversion.ConvertObjToStr(objReader.GetValue(3))))
                {
                    sSystemModuleName = "NoSystemModuleName";
                }
                else
                {
                    sSystemModuleName = Conversion.ConvertObjToStr(objReader.GetValue(3));
                }
            }
            else
            {
                if (String.IsNullOrEmpty(Conversion.ConvertObjToStr(objReader.GetValue(3))))
                {
                    sSystemModuleName = sSystemModuleName + "^*^*^" + "NoSystemModuleName";
                }
                else
                {
                    sSystemModuleName = sSystemModuleName + "^*^*^" + Conversion.ConvertObjToStr(objReader.GetValue(3));
                }
            }
        }

        /// <summary>
        /// This method gets the interval types from db
        /// in case of schedule type Periodical.
        /// </summary>
        /// <returns>A node containing interval type options</returns>
        public XmlNode GetIntervalType()
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            DbReader objReader = null;
            string sSQL = "";
            try
            {
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Data");
                objXmlDoc.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("IntervalType");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("option");
                objTmpElement.InnerText = "";
                objTmpElement.SetAttribute("value", ""); 
                objTmp.AppendChild(objTmpElement);

                sSQL = "SELECT INTERVAL_TYPE_ID, INTERVAL_TYPE FROM TM_SCHEDULE_INTERVAL";
                objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                while (objReader.Read())
                {
                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmpElement.InnerText = Conversion.ConvertObjToStr(objReader.GetValue(1));
                    objTmpElement.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));

                    objTmp.AppendChild(objTmpElement);
                }

            }
            catch (RMAppException ex)
            {
                throw ex;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetIntervalType.Error", m_iClientId), objException);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
            }
            return objXmlDoc.SelectSingleNode("//IntervalType");
        }

        /// <summary>
        /// In Case of History Tracking,Maximum limit for interval is fetched from web.config
        /// </summary>
        /// <param name="p_objXml"></param>
        /// <returns></returns>
        public XmlDocument GetMaxIntervalLimit(XmlDocument p_objXml)
        {
            XmlNode objNode = null;
            try
            {
                objNode = p_objXml.CreateElement("MaxIntervalLimit");
                if (objNode != null)
                {
                    objNode.InnerText = UTILITY.GetConfigUtilitySettings(m_sDbConnstring, m_iClientId, configKeys)["TMMaxIntervalHistoryTracking"].ToString();
                }
                p_objXml.FirstChild.AppendChild(objNode);
                return p_objXml;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetMaxIntervalLimit.Error", m_iClientId), p_objEx);
            }
        }

        
        /// <summary>
        /// Create Admin connection string and admin user id.
        /// </summary>
        /// <param name="p_sAdminUserName">Admin DbUser Name</param>
        /// <param name="p_sAdminPassword">Admin DbUser Password</param>
        private void SetAdminParams(string p_sAdminUserName, string p_sAdminPassword)
        {
            string sBaseConnstring = string.Empty;
            if (!string.IsNullOrEmpty(p_sAdminUserName) && !string.IsNullOrEmpty(p_sAdminPassword))
            {

                sBaseConnstring = GetBaseConnectionString(m_sDbConnstring);
                m_sAdminDbConnstring = sBaseConnstring + "UID=" + p_sAdminUserName + ";PWD=" + p_sAdminPassword + ";";

            }
            else
            {
                m_sAdminDbConnstring = m_sDbConnstring;
                m_sAdminUserName = m_sDbUserName;
            }


        }
        
        
        /// <summary>
        /// Get Base connection string by removing UID and PWD
        /// </summary>
        /// <param name="strConnectionString">Connection String</param>
        /// <returns>Connection String without UID and PWD </returns>
        private string GetBaseConnectionString(string strConnectionString)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";

            string strMatchValue = string.Empty;

            //Get the Match for the string
            Match regExMatch = Regex.Match(strConnectionString, strRegExpr, RegexOptions.IgnoreCase);

            //Get the matching value for the specified group name
            strMatchValue = regExMatch.Groups[GROUP_NAME].Value;

            return strMatchValue;
        }


        /// <summary>
        /// Checks the User for database access permissions. For SQL Server it 
        /// checks for dbo rola and for Oracle it checks for DBA role 
        /// </summary>
        /// <returns>True if User is dbo/DBA else otherwise</returns>
        private bool IsLoginAdmin(string p_sModuleName)
        {
            DbConnection objConn = null;
            DbReader objDbReader = null;
            string sSQL = string.Empty;
            const string DB_OWNER_ROLE = "db_owner";
            bool m_bIsAdmin = false;
            eDatabaseType m_sDatabaseType = 0;
            try
            {

                using (objConn = DbFactory.GetDbConnection(m_sDbConnstring))
                {
                    objConn.Open();
                    m_sDatabaseType = objConn.DatabaseType;
                }


                SetAdminParams(m_sAdminUserName, m_sAdminPassword);

                if (m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    if (IsSQLRoleMember(DB_OWNER_ROLE, p_sModuleName))
                        m_bIsAdmin = true;

                }
                else if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {

                    sSQL = "SELECT USERNAME,GRANTED_ROLE FROM USER_ROLE_PRIVS WHERE GRANTED_ROLE = 'DBA'";
                    using (objDbReader = DbFactory.GetDbReader(m_sAdminDbConnstring, sSQL))
                    {
                        m_bIsAdmin = AssignAdminFlag(objDbReader, m_bIsAdmin);
                    }

                }
                else if (m_sDatabaseType == eDatabaseType.DBMS_IS_DB2)
                {
                    m_bIsAdmin = true;
                }
            }

            // Oracle Login Exception message does not expose Credentials details ; So handle only SQL one.
            catch (System.Data.SqlClient.SqlException sqlEx)
            {
                if (sqlEx.Number == 18456)
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.IsloginAdmin.Error", m_iClientId), p_sModuleName));
                }
            }

            return m_bIsAdmin;

        }

        private bool AssignAdminFlag(DbReader objDbReader, bool m_bIsAdmin)
        {
            if (objDbReader != null)
            {
                if (objDbReader.Read())
                {
                    if (objDbReader["USERNAME"].ToString().Trim().Length > 0)
                        m_bIsAdmin = true;
                }
                else
                {
                    m_bIsAdmin = false;
                }

            }
            return m_bIsAdmin;
        }

        /// <summary>
        /// Determines whether the user is a member of a specified SQL
        /// Server role
        /// </summary>
        /// <param name="strConnString">string containing the database connection string</param>
        /// <param name="strRoleName">string containing the name of the role to verify membership</param>
        /// <returns>boolean indicating whether or not the specified user is a role member</returns>
        internal bool IsSQLRoleMember(string strRoleName, string p_sModuleName)
        {
            string SQL_ROLE_NAME = "sp_helprolemember '" + strRoleName + "'";
            const string MEMBER_NAME_COLUMN = "MemberName";
            bool blnIsDBO = false;
            string strUserName = string.Empty;
            const string SECURITYADMIN_ROLE = "securityadmin";
            const string SYSADMIN_ROLE = "sysadmin";
            DbReader objDbReader = null;


            using (objDbReader = DbFactory.GetDbReader(m_sAdminDbConnstring, SQL_ROLE_NAME))
            {

                while (objDbReader.Read())
                {
                    string strMemberName = objDbReader[MEMBER_NAME_COLUMN].ToString();
                    strUserName = m_sAdminUserName;
                    //in case of sa user , member name will be dbo
                    if ((strUserName.ToLower() == "sa" && strMemberName.ToLower() == "dbo") || strUserName.ToLower().Equals(strMemberName.ToLower()))
                    {
                        blnIsDBO = true;
                        break;
                    }
                }
            }

            if (blnIsDBO)
            {
                if (IsSQLServerRoleMember(SYSADMIN_ROLE))
                {
                    blnIsDBO = true;
                }
                else if (p_sModuleName != TASK_HIST_TRACK && IsSQLServerRoleMember(SECURITYADMIN_ROLE))
                {
                    blnIsDBO = true;
                }
                else
                {
                    blnIsDBO = false;
                }
            }

            return blnIsDBO;

        }


        ///// <summary>
        ///// Determines whether the user is a member of a specified SQL
        ///// Server server-level role
        ///// </summary>     
        ///// <param name="strRoleName">string containing the name of the role to verify membership</param>
        ///// <returns>boolean indicating whether or not the specified user is a role member</returns>
        internal bool IsSQLServerRoleMember(string strRoleName)
        {
            string SQL_ROLE_NAME = "sp_helpsrvrolemember '" + strRoleName + "'";
            const string MEMBER_NAME_COLUMN = "MemberName";
            bool blnIsSysAdmin = false;
            string strUserName = string.Empty;
            DbReader objDbReader = null;

            //Get a DataReader object
            using (objDbReader = DbFactory.GetDbReader(m_sAdminDbConnstring, SQL_ROLE_NAME))
            {
                while (objDbReader.Read())
                {
                    string strMemberName = objDbReader[MEMBER_NAME_COLUMN].ToString();
                    strUserName = m_sAdminUserName;
                    if (strUserName.ToLower().Equals(strMemberName.ToLower()))
                    {
                        blnIsSysAdmin = true;
                        break;
                    }
                }
            }

            return blnIsSysAdmin;

        }


        /// <summary>
        /// This method gets all the tasks that are running or completed.
        /// </summary>
        /// <returns>A node containing interval type options</returns>
        public XmlDocument GetJobs(int p_iPageNumber, string p_sPageId, string p_sLangCode, int FilterTaskTypeId = 0)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            DataSet objDataset = null;
            string sSQL = "";

            int iPageSize = 25;

            try
            {

                string sPageID = string.Empty;
                string sLangCode = string.Empty;
                sPageID = p_sPageId;
                sLangCode = p_sLangCode;

                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Document");
                objXmlDoc.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("TaskInfoList");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("taskname");

                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrJobName", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("description");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrDescription", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("taskstate");

                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrJobState", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("startdttm");

                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrStartdttm", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("enddttm");

                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrEnddttm", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("jobstateid");
                objTmp.InnerText = "Job State Id";
                objTmpElement.AppendChild(objTmp);

                if (string.Equals(RMConfigurationManager.GetAppSetting(configKeys, "ShowNonMigratedTMJobs", m_sDbConnstring, m_iClientId), "true", StringComparison.OrdinalIgnoreCase))
                {
                    sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS WHERE TM_DSNID = {0} OR TM_DSNID = 0 ORDER BY START_DTTM DESC", m_iDataSourceId);
                }
                else
                {
                    sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS WHERE TM_DSNID = {0} ORDER BY START_DTTM DESC", m_iDataSourceId);
                }

                objDataset = DbFactory.GetDataSet(ConnectionString, sSQL, m_iClientId);


                SetJobAttribute(objXmlDoc, objDataset, p_sLangCode);

                objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Document");

                objTmp = objXmlDoc.CreateElement("ArchivedTaskInfoList");
                objTmp.SetAttribute("rowstart", "");
                objTmp.SetAttribute("rowend", "");
                objTmp.SetAttribute("totalrecords", "");
                objTmp.SetAttribute("pagesize", "");
                objTmp.SetAttribute("pagenumber", "");
                objTmp.SetAttribute("totalpages", "");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("taskname");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrJobName", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("description");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrDescription", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("taskstate");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrJobState", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("startdttm");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrStartdttm", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("enddttm");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrEnddttm", 0, sPageID, m_iClientId), sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("dataintegratorjob");
                objTmp.InnerText = "Data Integrator Job";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("jobstateid");
                objTmp.InnerText = "Job State Id";
                objTmpElement.AppendChild(objTmp);


                if (string.Equals(RMConfigurationManager.GetAppSetting(configKeys, "ShowNonMigratedTMJobs", m_sDbConnstring, m_iClientId), "true", StringComparison.OrdinalIgnoreCase))

                {
                    if (FilterTaskTypeId.Equals(0))
                        sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST WHERE TM_DSNID= {0} OR TM_DSNID = 0 ORDER BY START_DTTM DESC", m_iDataSourceId);
                    else
                        sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST WHERE (TM_DSNID= {0} OR TM_DSNID = 0) AND TASK_TYPE_ID = {1} ORDER BY START_DTTM DESC", m_iDataSourceId, FilterTaskTypeId);
                }
                else
                {
                    if (FilterTaskTypeId.Equals(0))
                        sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST WHERE TM_DSNID= {0} ORDER BY START_DTTM DESC", m_iDataSourceId);
                    else
                        sSQL = string.Format("SELECT JOB_ID, TASK_TYPE_ID, JOB_STATE_ID, START_DTTM, END_DTTM, JOB_NAME FROM TM_JOBS_HIST WHERE TM_DSNID= {0} AND TASK_TYPE_ID= {1} ORDER BY START_DTTM DESC", m_iDataSourceId, FilterTaskTypeId);
                }


                objDataset = DbFactory.GetDataSet(ConnectionString, sSQL, m_iClientId);

                iPageSize = Conversion.ConvertObjToInt(UTILITY.GetConfigUtilitySettings(m_sDbConnstring, m_iClientId, configKeys)["TMPagingRecords"], m_iClientId);

                int iTotalRecords = objDataset.Tables[0].Rows.Count;

                if (p_iPageNumber == 0)
                {
                    p_iPageNumber = 1;
                }

                int iTotalPages = ((iTotalRecords - 1) / iPageSize) + 1;

                int iRowStart = (p_iPageNumber - 1) * iPageSize;
                int iRowEnd = iRowStart + iPageSize;
                if (iRowEnd > (iTotalRecords - 1))
                {
                    iRowEnd = iTotalRecords;
                }


                XmlNode objNode = objXmlDoc.SelectSingleNode("//ArchivedTaskInfoList");

                if (objNode != null)
                {
                    objNode.Attributes["rowstart"].Value = iRowStart.ToString();
                    objNode.Attributes["rowend"].Value = iRowEnd.ToString();
                    objNode.Attributes["totalrecords"].Value = iTotalRecords.ToString();
                    objNode.Attributes["pagesize"].Value = iPageSize.ToString();
                    objNode.Attributes["pagenumber"].Value = p_iPageNumber.ToString();
                    objNode.Attributes["totalpages"].Value = iTotalPages.ToString();
                }

                SetDataIntegratorjobAttribute(iRowStart, iRowEnd, objXmlDoc, objDataset, p_sLangCode);

            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetJobs.Error", m_iClientId), objException);
            }

            return objXmlDoc;
        }

        private void SetJobAttribute(XmlDocument objXmlDoc, DataSet objDataset, string p_sLangCode)
        {
            DbReader objReader = null;
            for (int i = 0; i < objDataset.Tables[0].Rows.Count; i++)
            {
                XmlElement objTmp = (XmlElement)objXmlDoc.SelectSingleNode("//TaskInfoList");

                XmlElement objTmpElement = objXmlDoc.CreateElement("option");
                objTmp.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("taskname");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_NAME"].ToString();
                objTmpElement.AppendChild(objTmp);

                string sSQL = "SELECT DESCRIPTION FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = "
                     + objDataset.Tables[0].Rows[i]["TASK_TYPE_ID"].ToString();
                using (objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("description");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DESCRIPTION"));
                        objTmpElement.AppendChild(objTmp);
                    }
                }


                sSQL = "SELECT JOB_STATE FROM TM_JOB_STATE WHERE JOB_STATE_ID = "
                   + objDataset.Tables[0].Rows[i]["JOB_STATE_ID"].ToString();
                using (objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("taskstate");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("JOB_STATE"));
                        objTmpElement.AppendChild(objTmp);
                    }
                }

                objTmp = objXmlDoc.CreateElement("startdttm");
                if (objDataset.Tables[0].Rows[i]["START_DTTM"].ToString() != "")
                {


                    string StartDate = objDataset.Tables[0].Rows[i]["START_DTTM"].ToString();
                    objTmp.InnerText = GetTMUIDate(StartDate, p_sLangCode, m_iClientId);
                }
                else
                    objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("enddttm");
                if (objDataset.Tables[0].Rows[i]["END_DTTM"].ToString() != "")
                {

                    string EndDate = objDataset.Tables[0].Rows[i]["END_DTTM"].ToString();
                    objTmp.InnerText = GetTMUIDate(EndDate, p_sLangCode, m_iClientId);

                }
                else
                    objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("jobid");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_ID"].ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("jobstateid");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_STATE_ID"].ToString();
                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetDataIntegratorjobAttribute(int iRowStart, int iRowEnd, XmlDocument objXmlDoc, DataSet objDataset, string p_sLangCode)
        {
            DbReader objReader = null;

            for (int i = iRowStart; i < iRowEnd; i++)
            {
                XmlElement objTmp = (XmlElement)objXmlDoc.SelectSingleNode("//ArchivedTaskInfoList");

                XmlElement objTmpElement = objXmlDoc.CreateElement("option");
                objTmp.AppendChild(objTmpElement);


                objTmp = objXmlDoc.CreateElement("taskname");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_NAME"].ToString();
                objTmpElement.AppendChild(objTmp);

                string sSQL = "SELECT DESCRIPTION FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = "
                     + objDataset.Tables[0].Rows[i]["TASK_TYPE_ID"].ToString();
                using (objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("description");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DESCRIPTION"));
                        objTmpElement.AppendChild(objTmp);
                    }
                }

                sSQL = "SELECT JOB_STATE FROM TM_JOB_STATE WHERE JOB_STATE_ID = "
                   + objDataset.Tables[0].Rows[i]["JOB_STATE_ID"].ToString();
                using (objReader = DbFactory.GetDbReader(ConnectionString, sSQL))
                {
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("taskstate");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("JOB_STATE"));
                        objTmpElement.AppendChild(objTmp);
                    }
                }

                objTmp = objXmlDoc.CreateElement("startdttm");
                if (objDataset.Tables[0].Rows[i]["START_DTTM"].ToString() != "")
                {
                    string StartDate = objDataset.Tables[0].Rows[i]["START_DTTM"].ToString();
                    objTmp.InnerText = GetTMUIDate(StartDate, p_sLangCode, m_iClientId);
                }
                else
                    objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("enddttm");
                if (objDataset.Tables[0].Rows[i]["END_DTTM"].ToString() != "")
                {

                    string EndDate = objDataset.Tables[0].Rows[i]["END_DTTM"].ToString();
                    objTmp.InnerText = GetTMUIDate(EndDate, p_sLangCode, m_iClientId);
                }
                else
                    objTmp.InnerText = "";
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("jobid");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_ID"].ToString();
                objTmpElement.AppendChild(objTmp);

                // This HIDDEN column will be used to determine whether it is a Data Integrator job or not.
                objTmp = objXmlDoc.CreateElement("dataintegratorjob");
                int iTaskTypeId = Conversion.ConvertObjToInt(objDataset.Tables[0].Rows[i]["TASK_TYPE_ID"], m_iClientId);

                string sSystemModuleName = GetSystemModuleName(iTaskTypeId);
                if ((string.Compare(sSystemModuleName, TASK_AUTO_MAIL_MERGE, true) == 0) || (string.Compare(sSystemModuleName, TASK_AUTOFUNDSBATCH, true) == 0) || (string.Compare(sSystemModuleName, TASK_CLAIM_BALANCING, true) == 0))
                {
                    objTmp.InnerText = "-1";
                }
                else
                {
                    objTmp.InnerText = Conversion.ConvertObjToStr(IsDetailedStatusDisabled(iTaskTypeId));
                }

                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("jobstateid");
                objTmp.InnerText = objDataset.Tables[0].Rows[i]["JOB_STATE_ID"].ToString();
                objTmpElement.AppendChild(objTmp);
            }
        }


        /// <summary>
        /// Get DateTime according to user format on Jobs View Screen
        /// </summary>             
        private string GetTMUIDate(string DbDate, string p_sLangCode, int m_iClientId)
        {
            string sUIDate = "";
            sUIDate = string.Format("{0} {1}", Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(DbDate).ToShortDateString()), p_sLangCode, m_iClientId, configKeys, connectionStrings), Conversion.GetUITime(Conversion.GetTime(Conversion.ToDate(DbDate).ToShortTimeString()), p_sLangCode, m_iClientId, configKeys, connectionStrings));
            return sUIDate;
        }

        /// <summary>
        /// This method gets all the tasks that are scheduled.
        /// </summary>
        /// <returns>XML document containing the scheduled task info.</returns>
        public XmlDocument GetScheduledJobs(string p_sPageId, string p_sLangCode)
        {
            XmlDocument objXmlDoc = null;
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            DbReader objReader = null;
            ArrayList objArrayList = null;
            ScheduleDetails objScheduleDetails;
            string sSQL = "";
            try
            {
                objScheduleDetails = new ScheduleDetails();
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Document");
                objXmlDoc.AppendChild(objTmpElement);

                objTmp = objXmlDoc.CreateElement("TaskInfoList");
                objTmpElement.AppendChild(objTmp);

                objTmpElement = objXmlDoc.CreateElement("listhead");
                objTmp.AppendChild(objTmpElement);
                objTmp = objXmlDoc.CreateElement("taskname");
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrTaskName", 0, p_sPageId, m_iClientId), p_sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("scheduletype");
                
                
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrScheduleType", 0, p_sPageId, m_iClientId), p_sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("nextrundttm");
                
                objTmp.InnerText = CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString("gvHdrNextrundttm", 0, p_sPageId, m_iClientId), p_sLangCode, configKeys);
                objTmpElement.AppendChild(objTmp);


                objArrayList = new ArrayList();
                sSQL = string.Equals(RMConfigurationManager.GetAppSetting(configKeys, "ShowNonMigratedTMJobs", m_sDbConnstring, m_iClientId), "true", StringComparison.OrdinalIgnoreCase)
                    ? string.Format("SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, TASK_NAME FROM TM_SCHEDULE WHERE TM_DSNID = {0} OR TM_DSNID = 0 ORDER BY TASK_NAME ", m_iDataSourceId)
                    : string.Format("SELECT SCHEDULE_ID, TASK_TYPE_ID, SCHEDULE_TYPE_ID, NEXT_RUN_DTTM, TASK_NAME FROM TM_SCHEDULE WHERE TM_DSNID = {0} ORDER BY TASK_NAME", m_iDataSourceId);

                objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                while (objReader.Read())
                {
                    objScheduleDetails.ScheduleId = Conversion.ConvertObjToInt(objReader.GetValue("SCHEDULE_ID"), m_iClientId);
                    objScheduleDetails.TaskTypeId = Conversion.ConvertObjToInt(objReader.GetValue("TASK_TYPE_ID"), m_iClientId);
                    objScheduleDetails.ScheduleTypeId = Conversion.ConvertObjToInt(objReader.GetValue("SCHEDULE_TYPE_ID"), m_iClientId);
                    objScheduleDetails.NextRunDTTM = objReader.GetString("NEXT_RUN_DTTM") != "" ? GetTMUIDate(objReader.GetString("NEXT_RUN_DTTM"), p_sLangCode, m_iClientId) : "";


                    objScheduleDetails.TaskName = objReader.GetString("TASK_NAME");
                    objArrayList.Add(objScheduleDetails);
                }
                if (objReader != null)
                    objReader.Close();

                for (int i = 0; i < objArrayList.Count; i++)
                {
                    objTmp = (XmlElement)objXmlDoc.SelectSingleNode("//TaskInfoList");

                    objTmpElement = objXmlDoc.CreateElement("option");
                    objTmp.AppendChild(objTmpElement);

                    objTmp = objXmlDoc.CreateElement("taskname");
                    objTmp.InnerText = ((ScheduleDetails)objArrayList[i]).TaskName.ToString();
                    objTmpElement.AppendChild(objTmp);

                    sSQL = "SELECT SCHEDULE_TYPE FROM TM_SCHEDULE_TYPE WHERE SCHEDULE_TYPE_ID = "
                       + ((ScheduleDetails)objArrayList[i]).ScheduleTypeId.ToString();
                    objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("scheduletype");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_TYPE"));
                        objTmpElement.AppendChild(objTmp);
                    }
                    sSQL = "SELECT SYSTEM_MODULE_NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID = "
                           + ((ScheduleDetails)objArrayList[i]).TaskTypeId.ToString();
                    objReader = DbFactory.GetDbReader(ConnectionString, sSQL);
                    if (objReader.Read())
                    {
                        objTmp = objXmlDoc.CreateElement("systemmodulename");
                        objTmp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SYSTEM_MODULE_NAME"));
                        objTmpElement.AppendChild(objTmp);

                    }

                    objReader.Close();

                    objTmp = objXmlDoc.CreateElement("nextrundttm");
                    objTmp.InnerText = ((ScheduleDetails)objArrayList[i]).NextRunDTTM;
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDoc.CreateElement("scheduletypeId");
                    objTmp.InnerText = ((ScheduleDetails)objArrayList[i]).ScheduleTypeId.ToString();
                    objTmpElement.AppendChild(objTmp);
                    objTmp = objXmlDoc.CreateElement("scheduleid");
                    objTmp.InnerText = ((ScheduleDetails)objArrayList[i]).ScheduleId.ToString();
                    objTmpElement.AppendChild(objTmp);
                }
                
                objTmp = (XmlElement)objXmlDoc.SelectSingleNode("//TaskInfoList");
                objTmpElement = objXmlDoc.CreateElement("option");
                objTmp.AppendChild(objTmpElement);
                objTmp = objXmlDoc.CreateElement("taskname");
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("scheduletype");
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("systemmodulename");
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("nextrundttm");
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("scheduletypeId");
                objTmpElement.AppendChild(objTmp);
                objTmp = objXmlDoc.CreateElement("scheduleid");
                objTmpElement.AppendChild(objTmp);


            }
            catch (RMAppException ex)
            {
                throw ex;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetScheduledJobs.Error", m_iClientId), objException);
            }
            finally
            {
                if (objReader != null)
                    objReader.Dispose();
            }
            return objXmlDoc;
        }

        public XmlDocument GetUserList(XmlDocument p_objXmlDocument)
        {
            XmlElement objTmpElement = null;
            XmlElement objTmp = null;
            XmlDocument objXmlDoc = null;
            string sEmailIdTo = string.Empty;
            SysParms objsys = new SysParms(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
            try
            {
                objXmlDoc = new XmlDocument();
                objTmpElement = objXmlDoc.CreateElement("Document");
                objXmlDoc.AppendChild(objTmpElement);

                if (objsys.SysSettings.TaskMgrEmail)
                {
                    sEmailIdTo = GetEmailIdTo();
                }

                objTmp = objXmlDoc.CreateElement("txtaEmailToAddr");
                objTmp.InnerText = sEmailIdTo;
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("chkAdd_EmailNotification");
                objTmp.InnerText = (Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmail, m_iClientId)).ToString();
                objTmpElement.AppendChild(objTmp);

                objTmp = objXmlDoc.CreateElement("rbStatus_TMEmailNotification");
                objTmp.InnerText = (Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrEmailNotification, m_iClientId)).ToString();
                objTmpElement.AppendChild(objTmp);


                objTmp = objXmlDoc.CreateElement("chkRemove_JobFiles");
                objTmp.InnerText = (Conversion.ConvertBoolToInt(objsys.SysSettings.TaskMgrJobFiles, m_iClientId)).ToString();
                objTmpElement.AppendChild(objTmp);

            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetScheduledJobs.Error", m_iClientId), objException);
            }

            return objXmlDoc;
        }

        private string GetEmailIdTo()
        {
            List<int> userIds = new List<int>();
            string sEmailIdTo = string.Empty;
            string sSql = string.Empty;


            sSql = "SELECT USER_MEMBERSHIP.USER_ID FROM USER_MEMBERSHIP JOIN TM_EMAIL_NOTIFICATION_USERLIST ON USER_MEMBERSHIP.GROUP_ID = TM_EMAIL_NOTIFICATION_USERLIST.USER_ID WHERE TM_EMAIL_NOTIFICATION_USERLIST.IS_GROUP = -1";
            using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(m_sDbConnstring, sSql))
            {
                while (objReader.Read())
                {
                    if (!objReader.IsDBNull("USER_ID"))
                    {
                        userIds.Add(objReader.GetInt("USER_ID"));
                    }
                }
            }

            // get users only
            sSql = "SELECT USER_ID FROM TM_EMAIL_NOTIFICATION_USERLIST WHERE IS_GROUP= 0";
            using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(m_sDbConnstring, sSql))
            {
                while (objReader.Read())
                {
                    if (!objReader.GetInt("USER_ID").Equals(default(int)))
                    {
                        userIds.Add(objReader.GetInt("USER_ID"));
                    }
                }
            }

            if (userIds.Count > 0)
            {
                string sUserIdCommaSeparated = string.Join(", ", userIds.Distinct());
                sSql = "SELECT EMAIL_ADDR FROM USER_TABLE INNER JOIN USER_DETAILS_TABLE ON USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND USER_DETAILS_TABLE.DSNID = " + m_iDataSourceId.ToString() + " WHERE  USER_TABLE.USER_ID IN (" + sUserIdCommaSeparated + ")";
                List<string> emailIds = new List<string>();
                using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(m_sConnectionStrSecurity, sSql))
                {
                    while (objReader.Read())
                    {
                        if (!string.IsNullOrEmpty(objReader.GetString("EMAIL_ADDR")))
                        {
                            emailIds.Add(objReader.GetString("EMAIL_ADDR"));
                        }
                    }
                }

                if (emailIds.Count > 0)
                {
                    sEmailIdTo = string.Join(",", emailIds.Distinct());
                }
            }
            return sEmailIdTo;
        }

        /// <summary>
        /// This method updates the tm_jobs table and sets the state to Schedule to Run.
        /// </summary>
        /// <param name="p_objXmlin">Xml document containing the schedule id.</param>
        public void KillTask(XmlDocument p_objXmlin)
        {
            string sJobId = "";
            DbCommand objCommand = null;
            DbConnection objConn = null;
            string sSQL = "";

            try
            {
                sJobId = p_objXmlin.SelectSingleNode("//SelectedRow").InnerText;

                objConn = DbFactory.GetDbConnection(ConnectionString);
                objConn.Open();
                objCommand = objConn.CreateCommand();

                sSQL = "UPDATE TM_JOBS SET JOB_STATE_ID = 5"
                + " WHERE JOB_ID = " + sJobId;

                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery();
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.KillTask.Error", m_iClientId), objException);
            }
            finally
            {
                if (objConn != null)
                    objConn.Dispose();
            }
        }

        /// <summary>
        /// This method gets the Status Details for a specific job id.
        /// </summary>
        /// <param name="p_objXmlin">Contains the job id for which the status is to be retrieved.</param>
        /// <returns>An Xml Document containing the Status Details</returns>
        public XmlDocument GetStatusDetails(XmlDocument p_objXmlin)
        {
            string sJobId = "";
            string sStatus = "";

            DbReader sName = null;

            XmlDocument objDoc = null;
            XmlElement objElement = null;
            DbReader objReader = null;
            StringBuilder sbStatus = null;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            StringBuilder sbSQL = null;

            string sColName = "MESSAGE";
            try
            {
                sbStatus = new StringBuilder();
                objDoc = new XmlDocument();

                sbSQL = new System.Text.StringBuilder();

                sJobId = p_objXmlin.SelectSingleNode("//JobId").InnerText;

                string sVal = "";
                string stSql = "SELECT NAME FROM TM_TASK_TYPE WHERE TASK_TYPE_ID IN(SELECT TASK_TYPE_ID FROM TM_JOBS WHERE JOB_ID= ~JOB_ID~)";
                dictParams.Add("JOB_ID", sJobId);

                sName = DbFactory.ExecuteReader(ConnectionString, stSql.ToString(), dictParams);
                if (sName.Read())
                {
                    sVal = sName.GetString("NAME");
                }
                if (sVal == "DIS" || sVal == "DDS" || sVal == "MBR")
                {
                    sStatus = ProcessStatus(sVal, dictParams);
                    p_objXmlin.SelectSingleNode("//StatusDetails").InnerText = sStatus;

                }

                else
                {

                    sbSQL.Append(string.Format("SELECT MESSAGE FROM TM_JOB_LOG WHERE JOB_ID ={0} ", "~JOB_ID~"));
                    using (objReader = DbFactory.ExecuteReader(ConnectionString, sbSQL.ToString(), dictParams))
                    {
                        if (objReader.Read())
                        {

                            sStatus = objReader.GetString(sColName);

                        }
                    }


                    if (!string.IsNullOrEmpty(sStatus))
                    {
                        objDoc.LoadXml(sStatus);

                        objElement = (XmlElement)objDoc.SelectSingleNode("//MessageList");
                        sbStatus = AppendDateTimeStatus(objElement);
                        p_objXmlin.SelectSingleNode("//StatusDetails").InnerText = AddAmparsand(sbStatus.ToString());
                    }
                }
            }            
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetStatusDetails.Error", m_iClientId), objException);
            }

            return p_objXmlin;
        }
        #endregion

        private string ProcessStatus(string sVal, Dictionary<string, string> dictParams)
        {
            int count = 0;
            string tcheck = string.Empty;
            string m_DAConnectionString = string.Empty;
            string sTname = string.Empty;
            string sStatus = string.Empty;

            using (DbConnection objConn = DbFactory.GetDbConnection(ConnectionString))
            {
                objConn.Open();

                if (objConn.DatabaseType.ToString() == "DBMS_IS_ORACLE")
                {
                    tcheck = "select count(*) from user_tables where table_name='DA_CONFIG'";

                }
                else
                {
                    tcheck = "select count (*) from information_schema.tables where table_name ='DA_CONFIG'";
                }
                count = Convert.ToInt32(objConn.ExecuteScalar(tcheck));
            }
            if (sVal == "DIS" || sVal == "DDS")
            {
                sTname = GetTaskName(dictParams, count, sVal);

            }
            else if (count > 0)
            {
                string sSQL1 = "SELECT StagingDataSource FROM DA_CONFIG WHERE DSNID = " + m_iDataSourceId;
                m_DAConnectionString = (String)DbFactory.ExecuteScalar(ConnectionString, sSQL1);
                sTname = "T_MBR_PROCESS_LOG";
            }
            else
            {
                m_DAConnectionString = connectionStrings.StagingDataSource;
                sTname = "T_MBR_PROCESS_LOG";
            }

            string sPlog = "SELECT PROCESS_DESC FROM " + sTname + " WHERE DISPLAY_ORDER=-11 AND JOBID=~JOB_ID~";
            string sColName = "PROCESS_DESC";

            using (DbReader objReader = DbFactory.ExecuteReader(m_DAConnectionString, sPlog.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    if (string.IsNullOrEmpty(sStatus))
                    {
                        sStatus = objReader.GetString(sColName);
                    }
                    else
                    {
                        StringBuilder sbStatus = new StringBuilder();
                        sbStatus.Append(sStatus);
                        sbStatus.Append(Environment.NewLine);
                        sbStatus.Append(objReader.GetString(sColName));
                        sStatus = Conversion.ConvertObjToStr(sbStatus);
                    }

                }
            }
            return sStatus;
        }

        private string GetTaskName(Dictionary<string, string> dictParams, int count, string sVal)
        {
            string sTname = string.Empty;
            string m_DAConnectionString = string.Empty;

            if (count > 0)
            {
                StringBuilder sSQL1 = new StringBuilder();
                sSQL1.Append("SELECT RMXStagingDataSource FROM DA_CONFIG WHERE DSNID = ");
                sSQL1.Append(m_iDataSourceId);

                m_DAConnectionString = (String)DbFactory.ExecuteScalar(ConnectionString, sSQL1.ToString());

            }
            else
            {
                m_DAConnectionString = connectionStrings.RMXStagingDataSource;
            }

            if (sVal == "DIS")
                sTname = "T_DIS_PROCESS_LOG";
            else
                sTname = "DDS_PROCESS_LOG_T";

            string sJobidv = "SELECT JOBID FROM DA_JOB_ID WHERE NEW_JOBID=~JOB_ID~";
            using (DbReader sjid = DbFactory.ExecuteReader(m_DAConnectionString, sJobidv.ToString(), dictParams))
            {
                if (sjid.Read())
                {
                    int sNewjid = sjid.GetInt32("JOBID");
                    if (!sNewjid.Equals(string.Empty))
                    {
                        string sJobId = sNewjid.ToString();
                        dictParams["JOB_ID"] = sJobId;
                    }
                }
            }
            return sTname;
        }

        private StringBuilder AppendDateTimeStatus(XmlElement objElement)
        {
            StringBuilder sbStatus = new StringBuilder();
            string[] objArrDelimiter = { "^*^*^" };

            foreach (XmlNode objTmpNode in objElement.ChildNodes)
            {
                int index = objTmpNode.InnerText.IndexOf("^*^*^");
                if (index > 0)
                {
                    if (Conversion.ConvertStrToLong((objTmpNode.InnerText.Split(objArrDelimiter, StringSplitOptions.None))[0]) > 0)
                    {

                        sbStatus.Append(Conversion.GetUIDate((objTmpNode.Attributes["date"].Value), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + Conversion.GetTimeAMPM(objTmpNode.Attributes["time"].Value)
                            + " - Error : " + (objTmpNode.InnerText.Split(objArrDelimiter, StringSplitOptions.None))[1] + Environment.NewLine + Environment.NewLine);
                    }
                    else
                    {

                        sbStatus.Append(Conversion.GetUIDate((objTmpNode.Attributes["date"].Value), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + Conversion.GetTimeAMPM(objTmpNode.Attributes["time"].Value)
                            + " - " + (objTmpNode.InnerText.Split(objArrDelimiter, StringSplitOptions.None))[1] + Environment.NewLine + Environment.NewLine);
                    }
                }
                else
                {

                    sbStatus.Append(Conversion.GetUIDate((objTmpNode.Attributes["date"].Value), m_langCode, m_iClientId, configKeys, connectionStrings) + " " + Conversion.GetTimeAMPM(objTmpNode.Attributes["time"].Value)
                            + " - " + (objTmpNode.InnerText) + Environment.NewLine + Environment.NewLine);
                }

            }
            return sbStatus;
        }

        /// <summary>
        /// Replace &amp; , &gt;, etc. from string
        /// </summary>
        /// <param name="p_sValue">string</param>
        /// <param name="p_iLength">length</param>
        /// <returns>string</returns>
        private static string AddAmparsand(string p_sValue)
        {
            p_sValue = p_sValue.Replace("&amp;", "&");
            p_sValue = p_sValue.Replace("&gt;", ">");
            p_sValue = p_sValue.Replace("&lt;", "<");
            p_sValue = p_sValue.Replace("&quot;", "-");
            p_sValue = p_sValue.Replace("&apos;", "'");
            return p_sValue;
        }

        
        /// <summary>
        /// Adds the time zone details.
        /// </summary>
        /// <param name="objXmlDoc">The obj XML doc.</param>
        private void AddTimeZoneDetails(XmlDocument objXmlDoc)
        {
            if (!object.ReferenceEquals(objXmlDoc, null))
            {
                XmlElement objTmpElement = (XmlElement)objXmlDoc.SelectSingleNode("//Details");
                if (!object.ReferenceEquals(objTmpElement, null))
                {
                    XmlElement objTmp = objXmlDoc.CreateElement("SystemTimeZone");
                    objTmp.InnerText = TimeZoneInfo.Local.StandardName;
                    objTmpElement.AppendChild(objTmp);

                    objTmp = objXmlDoc.CreateElement("TimeZoneOffset");
                    objTmp.InnerText = TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalMinutes.ToString();
                    objTmpElement.AppendChild(objTmp);
                }
            }
        }


        /// <summary>
        /// Gets the next UID from the TM_IDs table.
        /// </summary>
        /// <param name="p_sTableName"></param>
        /// <returns></returns>
        private int GetNextUID(string p_sTableName)
        {
            string sSQL = string.Empty;
            DbConnection objConn = null;
            int iOrigUID = 0;
            int iNextUID = 0;
            int iCollisionRetryCount = 0;
            int iErrRetryCount = 0;
            int iRows = 0;

            const int COLLISION_RETRY_COUNT = 1000;
            const int ERROR_RETRY_COUNT = 5;
            try
            {
                do
                {
                    sSQL = "SELECT NEXT_ID FROM TM_IDS WHERE TABLE_NAME = '" + p_sTableName + "'";

                    objConn = DbFactory.GetDbConnection(m_sConnectionString);
                    objConn.Open();

                    using (DbReader objReader = objConn.ExecuteReader(sSQL))
                    {
                        if (!objReader.Read())
                        {
                            objReader.Close();
                            throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetNextUID.NoSuchTable", m_iClientId));
                        }

                        iNextUID = objReader.GetInt("NEXT_ID");
                    }

                    // Compute next id
                    iOrigUID = iNextUID;
                    if (iOrigUID != 0)
                        iNextUID++;
                    else
                        iNextUID = 2;

                    // try to reserve id (searched update)
                    sSQL = "UPDATE TM_IDS SET NEXT_ID = " + iNextUID + " WHERE TABLE_NAME = '" + p_sTableName + "'";

                    // only add searched clause if no chance of a null originally
                    // in row (only if no records ever saved against table) 
                    StringBuilder sSbSql = new StringBuilder();
                    if (iOrigUID != 0)
                    {
                        sSbSql.Append(sSQL);
                        sSbSql.Append(" AND NEXT_ID = ");
                        sSbSql.Append(iOrigUID);
                    }

                    // Try update
                    sSQL = Conversion.ConvertObjToStr(sSbSql);
                    iRows = GetRowsvalue(objConn, ref iErrRetryCount, sSQL);
                    // if success, return
                    if (iRows == 1)
                    {
                        objConn.Close();
                        return iNextUID - 1;
                    }
                    else // collided with another user - try again (up to 1000 times)
                        iCollisionRetryCount++;



                } while ((iErrRetryCount < ERROR_RETRY_COUNT) && (iCollisionRetryCount < COLLISION_RETRY_COUNT));

                if (iCollisionRetryCount >= COLLISION_RETRY_COUNT)
                {
                    objConn.Close();
                    throw new RMAppException
                        (Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetNextUID.CollisionTimeout", m_iClientId));
                }
                objConn.Close();
                //shouldn't get here under normal conditions.
                return 0;

            }

            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetNextUID.Error", m_iClientId), p_objEx);
            }

            finally
            {
                if (objConn != null)
                {
                    objConn.Dispose();
                }
            }
        }


        private int GetRowsvalue(DbConnection objConn, ref int iErrRetryCount, string sSQL)
        {
            // Try update
            int iRows = 0;
            try
            {
                iRows = objConn.ExecuteNonQuery(sSQL);
            }
            catch (Exception e)
            {
                iErrRetryCount++;
                if (iErrRetryCount >= 5)
                {
                    objConn.Close();
                    throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetNextUID.ErrorModifyingDB", m_iClientId), e);
                }
            }
            return iRows;
        }

        /// <summary>
        /// Gets the existing tasks,dataSources and assigned users 
        /// </summary>
        /// <param name="p_objXmlin"></param>
        /// <returns></returns>

        public XmlDocument GetTasksForTaskMgrDiary(XmlDocument p_objXmlin, out bool p_blnIsTaskExist)
        {
            DbReader objReader = null;
            int iCounter = 0;
            string sTaskName = string.Empty;
            string sName = string.Empty;
            string sDSNID = string.Empty;
            string sDSNIdSelected = string.Empty;
            XmlDocument objDOM = null;
            StringBuilder sbSql = null;
            XmlElement objElemParent = null;
            XmlElement objElemChild = null;
            XmlElement objElemTemp = null;
            XmlNode objNode = null;

            try
            {
                //Get existing tasks from the Task Manager Database
                p_blnIsTaskExist = false;
                sbSql = new StringBuilder();
                sbSql.Append("SELECT SCHEDULE_ID,TASK_NAME FROM TM_SCHEDULE WHERE TM_USER IS NULL AND TM_DSN IS NULL");
                objDOM = new XmlDocument();

                objElemParent = objDOM.CreateElement("ScheduledTasks");
                objDOM.AppendChild(objElemParent);
                objElemChild = objDOM.CreateElement("Tasks");
                objDOM.FirstChild.AppendChild(objElemChild);
                using (objReader = DbFactory.GetDbReader(m_sConnectionString, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        p_blnIsTaskExist = true;
                        objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("SCHEDULE_ID")));
                        sTaskName = Conversion.ConvertObjToStr(objReader.GetValue("TASK_NAME"));
                        objElemTemp.InnerText = sTaskName;
                        objElemChild.AppendChild(objElemTemp);
                    }
                }


                //Get the list of dataSources from the Riskmaster Security Database
                if (p_objXmlin != null)
                {

                    sbSql.Length = 0;
                    sbSql.Append("SELECT DSNID,DSN FROM DATA_SOURCE_TABLE ORDER BY DSN");

                    objElemChild = objDOM.CreateElement("control");
                    objElemChild.SetAttribute("name", "DataSources");
                    objElemChild.SetAttribute("type", "combobox");
                    objDOM.FirstChild.AppendChild(objElemChild);

                    using (objReader = DbFactory.GetDbReader(m_sConnectionStrSecurity, sbSql.ToString()))
                    {
                        while (objReader.Read())
                        {
                            sName = Conversion.ConvertObjToStr(objReader.GetValue("DSN"));
                            sDSNID = Conversion.ConvertObjToStr(objReader.GetValue("DSNID"));

                            if (iCounter == 0)
                            {
                                sDSNIdSelected = sDSNID;
                            }
                            objElemTemp = objDOM.CreateElement("option");
                            objElemTemp.SetAttribute("value", sDSNID);
                            objElemTemp.InnerText = sName;
                            objElemChild.AppendChild(objElemTemp);
                            iCounter++;
                        }
                    }

                    objNode = p_objXmlin.SelectSingleNode("/ScheduledTasks/DataSourceID");
                    if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                    {

                        sDSNIdSelected = objNode.InnerText;
                    }


                    AppendUserDetailOnElement(sDSNID, objDOM, sDSNIdSelected);
                }

                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetTasksForTaskMgrDiary.Error", m_iClientId), p_objEx);
            }
            finally
            {

                objDOM = null;
                sbSql = null;
                objElemParent = null;
                objElemChild = null;
                objElemTemp = null;
            }
        }

        private void AppendUserDetailOnElement(string sDSNID, XmlDocument objDOM, string sDSNIdSelected)
        {
            StringBuilder sbSql = new StringBuilder();
            XmlElement objElemChild = null;
            if (!string.IsNullOrEmpty(sDSNID))
            {
                sbSql.Append("SELECT DISTINCT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME,USER_DETAILS_TABLE.DSNID");
                sbSql.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID AND DSNID = " + sDSNIdSelected);
                sbSql.Append(" ORDER BY USER_DETAILS_TABLE.LOGIN_NAME");

                objElemChild = objDOM.CreateElement("control");
                objElemChild.SetAttribute("name", "Users");
                objElemChild.SetAttribute("type", "combobox");
                objDOM.FirstChild.AppendChild(objElemChild);

                string sLName = string.Empty;
                string sFName = string.Empty;
                string sName = string.Empty;
                string sUserId = string.Empty;

                using (DbReader objReader = DbFactory.GetDbReader(m_sConnectionStrSecurity, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        sLName = Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME"));
                        sFName = Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME"));
                        sLName = sFName + " " + sLName;
                        sName = Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME"));
                        StringBuilder sbName = new StringBuilder();
                        sbName.Append(sName);
                        sbName.Append(" (");
                        sbName.Append(sLName);
                        sbName.Append(")");
                        sName = Conversion.ConvertObjToStr(sbName);
                        sUserId = Conversion.ConvertObjToStr(objReader.GetValue("USER_ID"));

                        XmlElement objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("value", sUserId);
                        objElemTemp.InnerText = sName;
                        objElemChild.AppendChild(objElemTemp);
                    }
                }
            }
        }

        /// <summary>
        /// Checks if duplicate task exists.
        /// </summary>
        /// <param name="TaskName"></param>
        /// <param name="PolicySystemID"></param>
        /// <param name="intervaltype"></param>
        /// <param name="interval"></param>
        /// <param name="DataSourceName"></param>
        /// <returns></returns>

        public bool CheckForDuplicateSchedule(string TaskName, string PolicySystemID, string intervaltype, string interval, string DSN)
        {
            string sSQL = string.Empty;
            
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            DbConnection objConn = null;
            eDatabaseType m_sDatabaseType = 0;

            objConn = DbFactory.GetDbConnection(m_sDbConnstring);
            objConn.Open();
            m_sDatabaseType = objConn.DatabaseType;
            
            try
            {
                if (m_sDatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sSQL = string.Format("SELECT CONFIG FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1} AND INTERVAL <= {2} AND TM_DSN = {3}" +
                        " AND cast(config as XML).value('(/Task/Args/arg)[3]','VARCHAR(100)')=  {4}"
                        , "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");
                    dictParams.Add("TaskName", TaskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", DSN);
                    dictParams.Add("POLICYSYSTEMID", PolicySystemID);

                    using (DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sSQL, dictParams))
                    {
                        if (objReader.Read())
                            return false;
                        else
                            return true;
                    }                       
                }
                else if (m_sDatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    sSQL = string.Format("SELECT SCHEDULE_ID FROM TM_SCHEDULE WHERE TASK_NAME = {0} AND INTERVAL_TYPE_ID = {1}"
                    + " AND INTERVAL <= {2} AND TM_DSN = {3}"
                    + " AND extractvalue(xmltype(config), '(/Task/Args/arg)[3]') = {4}"
                    , "~TaskName~", "~INTERVAL_TYPE_ID~", "~INTERVAL~", "~DSN~", "~POLICYSYSTEMID~");

                    dictParams.Add("TaskName", TaskName);
                    dictParams.Add("INTERVAL_TYPE_ID", intervaltype);
                    dictParams.Add("INTERVAL", interval);
                    dictParams.Add("DSN", DSN);
                    dictParams.Add("POLICYSYSTEMID", PolicySystemID);

                    using (DbReader objReader = DbFactory.ExecuteReader(ConnectionString, sSQL, dictParams))
                    {
                        if (objReader.Read())
                            return false;
                        else
                            return true;
                    }                        
                }

            }
            catch (RMAppException)
            {
                throw;
            }
            return true;

        }
        
        /// <summary>
        /// Update Existing Tasks for Task Manager Diary.
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        public void UpdateTasksForTaskMgrDiary(XmlDocument p_objXmlDocument)
        {
            ArrayList objQuery = null;
            XmlNode objTempNode = null;
            string[] arrTasks = null;
            string sUser = "";
            string sDataSource = "";
            string sSQL = "";

            try
            {
                objQuery = new ArrayList();
                objTempNode = p_objXmlDocument.SelectSingleNode("/ScheduledTasks/Tasks");
                if (objTempNode != null && objTempNode.InnerText != null)
                {
                    
                      arrTasks = objTempNode.InnerText.Split(" ".ToCharArray());
                    
                }
                objTempNode = p_objXmlDocument.SelectSingleNode("/ScheduledTasks/User");

                if (objTempNode != null)
                {
                    sUser = objTempNode.InnerText;
                }

                objTempNode = p_objXmlDocument.SelectSingleNode("/ScheduledTasks/DataSourceName");
                if (objTempNode != null)
                {
                    sDataSource = objTempNode.InnerText;
                }

                for (int i = 0; i < arrTasks.Length; i++)
                {
                    sSQL = "UPDATE TM_SCHEDULE SET TM_USER = '" + sUser + "'" + ",TM_DSN = '" + sDataSource + "'" +
                           " WHERE SCHEDULE_ID = " + arrTasks[i];

                    objQuery.Add(sSQL);
                }

                UTILITY.Save(objQuery, m_sConnectionString, m_iClientId);
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.UpdateTasksForTaskMgrDiary.Error", m_iClientId), objException);
            }
            finally
            {
                objQuery = null;
                objTempNode = null;
                arrTasks = null;
            }
        }
        public XmlDocument GetAccList(XmlDocument p_objXmlDocument)
        {
            XmlNode objTempNode = null;
            string sSQL = string.Empty;
            int iAccId = 0;
            int iEFTCodeId = 0;
            int iOrgHierarchyLevel = 0;
            bool bInSuccess = false;            
            XmlNode objNode = null;
            XmlElement objNewElm = null;
            XmlElement objTempElm = null;
            try
            {
                objTempNode = p_objXmlDocument.SelectSingleNode("//AccountId");
                if (objTempNode != null)
                {
                    iAccId = Conversion.CastToType<int>(objTempNode.InnerText, out bInSuccess);
                }
                objNode = p_objXmlDocument.SelectSingleNode("//Account");
                                
                sSQL = "SELECT ACCOUNT_ID, ACCOUNT_NAME,IS_EFT_ACCOUNT FROM ACCOUNT ORDER BY ACCOUNT_NAME";
                using (DbReader objReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        objTempElm = p_objXmlDocument.CreateElement("AccountList");
                        objNewElm = p_objXmlDocument.CreateElement("ACCOUNT_ID");
                        objNewElm.InnerText = objReader.GetInt32("ACCOUNT_ID").ToString();
                        if (iAccId == 0) iAccId = objReader.GetInt32("ACCOUNT_ID");
                        objTempElm.AppendChild(objNewElm);
                        objNewElm = p_objXmlDocument.CreateElement("ACCOUNT_NAME");
                        objNewElm.InnerText = objReader.GetString("ACCOUNT_NAME");
                        objTempElm.AppendChild(objNewElm);

                        objNewElm = p_objXmlDocument.CreateElement("IS_EFT_ACCOUNT");
                        objNewElm.InnerText = objReader.GetBoolean("IS_EFT_ACCOUNT").ToString();
                        objTempElm.AppendChild(objNewElm);

                        objNode.AppendChild(objTempElm);
                    }
                }                    
                
                objNode = p_objXmlDocument.SelectSingleNode("//Stock");
                sSQL = "SELECT STOCK_ID, STOCK_NAME FROM CHECK_STOCK WHERE ACCOUNT_ID = " + iAccId + " ORDER BY STOCK_NAME";

                using (DbReader objReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        objTempElm = p_objXmlDocument.CreateElement("StockList");
                        objNewElm = p_objXmlDocument.CreateElement("STOCK_ID");
                        objNewElm.InnerText = objReader.GetInt32("STOCK_ID").ToString();
                        objTempElm.AppendChild(objNewElm);
                        objNewElm = p_objXmlDocument.CreateElement("STOCK_NAME");
                        objNewElm.InnerText = objReader.GetString("STOCK_NAME");
                        objTempElm.AppendChild(objNewElm);
                        objNode.AppendChild(objTempElm);
                    }
                }

                objNode = p_objXmlDocument.SelectSingleNode("//DistributionTypes");
                sSQL = " Select C.CODE_ID, CT.CODE_DESC  from CHECK_PRINT_OPTIONS CPO inner join CODES C on CPO.DSTRBN_TYPE_CODE = C.CODE_ID iNNER JOIN CODES_TEXT CT on C.CODE_ID = CT.CODE_ID ORDER BY C.CODE_ID";

                using (DbReader objReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL))
                {
                    while (objReader.Read())
                    {
                        objTempElm = p_objXmlDocument.CreateElement("DistributionType");
                        objNewElm = p_objXmlDocument.CreateElement("DistributionTypeId");
                        objNewElm.InnerText = objReader.GetInt32("CODE_ID").ToString();
                        objTempElm.AppendChild(objNewElm);
                        objNewElm = p_objXmlDocument.CreateElement("DistributionTypeDesc");
                        objNewElm.InnerText = objReader.GetString("CODE_DESC");
                        objTempElm.AppendChild(objNewElm);
                        objNode.AppendChild(objTempElm);
                    }
                }
                    
                using (LocalCache objCache = new LocalCache(m_sDbConnstring, m_iClientId, configKeys, connectionStrings))
                {
                    iEFTCodeId = objCache.GetCodeId("EFT", "DISTRIBUTION_TYPE");

                    objTempElm = p_objXmlDocument.CreateElement("DistributionType");
                    objNewElm = p_objXmlDocument.CreateElement("DistributionTypeId");
                    objNewElm.InnerText = iEFTCodeId.ToString();
                    objTempElm.AppendChild(objNewElm);
                    objNewElm = p_objXmlDocument.CreateElement("DistributionTypeDesc");
                    objNewElm.InnerText = objCache.GetCodeDesc(iEFTCodeId);
                    objTempElm.AppendChild(objNewElm);
                    objNode.AppendChild(objTempElm);
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//EFTDistributionType");
                objNode.InnerText = iEFTCodeId.ToString();
                
                sSQL = "SELECT PRE_CHK_ORG_LEVEL FROM CHECK_OPTIONS";
                using (DbReader objReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL))
                {
                    if (objReader.Read())
                    {
                        iOrgHierarchyLevel = Claims.Common.Conversion.ConvertObjToInt(objReader.GetValue("PRE_CHK_ORG_LEVEL"), m_iClientId);
                    }
                }
                objNode = p_objXmlDocument.SelectSingleNode("//OrghierarchyLevelPre");
                objNode.InnerText = iOrgHierarchyLevel.ToString();
                
                return p_objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("Utilities.Infrastructure.UtilitiesAdaptor.TaskManager.GetAccList.Error", m_iClientId), objException);
            }
            finally
            {
                objTempNode = null;
                objNode = null;
                objNewElm = null;                
            }
        }
        public XmlDocument GetPolicySystems()
        {
            XmlDocument objXmlDocument = null;
            XmlElement objOptionXmlElement = null;
            XmlElement objRootElement = null;
            string sSQL = string.Empty;            
            bool isRecordsFound = false;
            XmlElement objChild = null;
            XmlElement objChild1 = null;
            try
            {
                objXmlDocument = new XmlDocument();
                sSQL = "SELECT POLICY_SYSTEM_ID,POLICY_SYSTEM_NAME FROM POLICY_X_WEB WHERE FINANCIAL_UPD_FLAG = -1 ORDER BY POLICY_SYSTEM_NAME ";
                
                objRootElement = objXmlDocument.CreateElement("Details");
                objXmlDocument.AppendChild(objRootElement);

                objChild1 = objXmlDocument.CreateElement("PolicySystemList");
                objRootElement.AppendChild(objChild1);

                objChild = objXmlDocument.CreateElement("PolicySystems");
                objChild1.AppendChild(objChild);

                using (DbReader objDbReader = DbFactory.GetDbReader(m_sDbConnstring, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        isRecordsFound = true;
                        objOptionXmlElement = objXmlDocument.CreateElement("option");
                        objOptionXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objDbReader.GetValue(0)));
                        objOptionXmlElement.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue(1));
                        objChild.AppendChild(objOptionXmlElement);
                        objOptionXmlElement = null;
                    }
                }                

                if (!isRecordsFound)
                {
                    throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.NoPolicySystemsDefined", m_iClientId));
                }
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("TaskManager.GetPolicySystem.PolicySysFetchingError", m_iClientId), p_objException);
            }
            
            return objXmlDocument;
        }

        
        /// <summary>
        /// Updates the Process Executive Summary option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void UpdateExecSummOption(XmlDocument objXmlDoc)
        {
            if (!object.ReferenceEquals(objXmlDoc.SelectSingleNode("//Args"), null))
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));

            this.CreateExecSummOption(objXmlDoc);
        }

        /// <summary>
        /// Creates the WcRecalc option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void CreateExecSummOption(XmlDocument objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ds{0}", m_sDataSourceName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ru{0}", m_sLoginName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-cs{0}", RMCryptography.EncryptString(m_sDbConnstring));
            objTmpElement.AppendChild(objArgElement);

            
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ci{0}", m_iClientId);
            objTmpElement.AppendChild(objArgElement);
            
        }
        
        
        /// <summary>
        /// Updates the WcRecalc option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void UpdateWcRecalcOption(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            if (!object.ReferenceEquals(objXmlDoc.SelectSingleNode("//Args"), null))
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
            this.CreateWcRecalcOption(objXmlDoc, p_objXmlDoc);
        }
        /// <summary>
        /// Creates the WcRecalc option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void CreateWcRecalcOption(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            XmlNode objNode = null;
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("{0}", 3);              //We have logic written in WCRecal for mode = 2 (silent mode) so we are passing seperate mode (3) just to run from Task Manager.
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ds {0}", m_sDataSourceName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ru {0}", m_sLoginName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = string.Format("-ci {0}", Convert.ToString(m_iClientId));
            objTmpElement.AppendChild(objArgElement);

            //start User Selection
            objNode = p_objXmlDoc.SelectSingleNode("//WorkWeekProcessWithNoReturnDate");
            if (objNode != null)
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "WorkWeekProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-wn {0}", objNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }
            objNode = p_objXmlDoc.SelectSingleNode("//RestrictionProcessWithNoReturnDate");
            if (objNode != null)
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "RestrictionProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-rn {0}", objNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }
            objNode = p_objXmlDoc.SelectSingleNode("//JurisdictionProcess");
            if (objNode != null)
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "JurisdictionProcess");
                objArgElement.InnerText = string.Format("-jp {0}", objNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }
            objNode = p_objXmlDoc.SelectSingleNode("//JurisdictionProcessWithNoReturnDate");
            if (objNode != null)
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "JurisdictionProcessWithNoReturnDate");
                objArgElement.InnerText = string.Format("-jn {0}", objNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }


            objNode = p_objXmlDoc.SelectSingleNode("//LimitByEventDt");
            if (objNode != null && string.Equals(objNode.InnerText.Trim(), "0"))
            {
                objNode = p_objXmlDoc.SelectSingleNode("//EventDateFilter");
                if (objNode != null)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "EventDateFilter");

                    objArgElement.InnerText = "-ef " + Conversion.GetDate(Conversion.GetDateInServerFormat(objNode.InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                    objTmpElement.AppendChild(objArgElement);
                }
            }

            objNode = p_objXmlDoc.SelectSingleNode("//rdblLimitByToDt");
            if (objNode != null && string.Equals(objNode.InnerText.Trim(), "0"))
            {

                objNode = p_objXmlDoc.SelectSingleNode("//ToDateFilter");
                if (objNode != null)
                {
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "ToDateFilter");

                    objArgElement.InnerText = "-tf " + Conversion.GetDate(Conversion.GetDateInServerFormat(objNode.InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));//nagarwal42 RMA-48290 
                    objTmpElement.AppendChild(objArgElement);
                }

            }
            //end User Selection
        }

        /// <summary>
        /// Loads the WcRecalc options.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        private void LoadWcRecalcOptions(XmlDocument objXmlDoc, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='WorkWeekProcessWithNoReturnDate']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("WorkWeekProcessWithNoReturnDate");
                SetXmlOnFlagType(objTmpArgElement, objTmp, "-wn");
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='RestrictionProcessWithNoReturnDate']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("RestrictionProcessWithNoReturnDate");
                SetXmlOnFlagType(objTmpArgElement, objTmp, "-rn");
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JurisdictionProcess']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("JurisdictionProcess");
                SetXmlOnFlagType(objTmpArgElement, objTmp, "-jp");
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='JurisdictionProcessWithNoReturnDate']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("JurisdictionProcessWithNoReturnDate");
                SetXmlOnFlagType(objTmpArgElement, objTmp, "-jn");
                objTmpElement.AppendChild(objTmp);
            }
            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='EventDateFilter']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("EventDateFilter");

                SetInnerXmlOnContainSlash(objTmpArgElement, objTmp, "-ef");

                objTmpElement.AppendChild(objTmp);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ToDateFilter']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {
                objTmp = objXmlDoc.CreateElement("ToDateFilter");

                SetInnerXmlOnContainSlash(objTmpArgElement, objTmp, "-tf");

                objTmpElement.AppendChild(objTmp);
            }
        }

        private void SetXmlOnFlagType(XmlElement objTmpArgElement, XmlElement objTmp, string ContainFlag)
        {
            objTmp.InnerXml = objTmpArgElement.InnerText.Contains(ContainFlag) ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;

        }

        private void SetInnerXmlOnContainSlash(XmlElement objTmpArgElement, XmlElement objTmp, string ContainFlag)
        {
            if (objTmp.InnerXml.Contains("/"))
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(ContainFlag) ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
            else
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(ContainFlag) ? Conversion.GetUIDate(objTmpArgElement.InnerText.Remove(0, 3).Trim(), m_langCode, m_iClientId, configKeys, connectionStrings) : Conversion.GetUIDate(objTmpArgElement.InnerText, m_langCode, m_iClientId, configKeys, connectionStrings);

        }

        /// <summary>
        /// Updates the resbal option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void UpdateResbalOption(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            if (!object.ReferenceEquals(objXmlDoc.SelectSingleNode("//Args"), null))
            {
                objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
            }

            this.CreateResbalOption(objXmlDoc, p_objXmlDoc);
        }

        /// <summary>
        /// Creates the resbal option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        private void CreateResbalOption(XmlDocument objXmlDoc, XmlDocument p_objXmlDoc)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ds {0}", m_sDataSourceName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = string.Format("-ru {0}", m_sLoginName);
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "password");
            objArgElement.InnerText = RMCryptography.EncryptString(string.Format("-rp {0}", RMX_TM_PWD));
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "Resbal");
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            XmlNode objNode = p_objXmlDoc.SelectSingleNode("//ResbalOption");
            if (objNode != null)
            {
                string resBalOption = objNode.InnerText;
                SetAttributeOnBalOptionNumber(objXmlDoc, objTmpElement, resBalOption, p_objXmlDoc);
            }


            objNode = p_objXmlDoc.SelectSingleNode("//CorrectReserveHistory");
            if (!object.ReferenceEquals(objNode, null))
            {
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "CorrectReserveHistory");
                objArgElement.InnerText = string.Format("-rh {0}", objNode.InnerText);
                objTmpElement.AppendChild(objArgElement);
            }

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = string.Format("-ci {0}", Convert.ToString(m_iClientId));
            objTmpElement.AppendChild(objArgElement);


        }


        private void SetAttributeOnBalOptionNumber(XmlDocument objXmlDoc, XmlElement objTmpElement, string resBalOption, XmlDocument p_objXmlDoc)
        {
            if (!string.IsNullOrEmpty(resBalOption))
            {
                XmlNode objNode = null;
                XmlElement objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "ResbalOption");
                objArgElement.InnerText = string.Format("-op {0}", resBalOption);
                objTmpElement.AppendChild(objArgElement);

                switch (resBalOption)
                {
                    case "1":
                        break;
                    case "2":
                        objNode = p_objXmlDoc.SelectSingleNode("//ResbalClaimNumber");
                        if (objNode != null)
                        {
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "ClaimNumber");
                            objArgElement.InnerText = string.Format("-cn {0}", "\"" + objNode.InnerText + "\"");
                            objTmpElement.AppendChild(objArgElement);
                        }
                        break;

                    case "3":
                        objNode = p_objXmlDoc.SelectSingleNode("//FromDate");
                        if (objNode != null)
                        {
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "FromDate");
                            objArgElement.InnerText = string.Format("-fd {0}", Conversion.GetDate(Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//FromDate").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings)));
                            objTmpElement.AppendChild(objArgElement);
                        }

                        objNode = p_objXmlDoc.SelectSingleNode("//ToDate");
                        if (objNode != null)
                        {
                            objArgElement = objXmlDoc.CreateElement("arg");
                            objArgElement.SetAttribute("type", "ToDate");
                            objArgElement.InnerText = string.Format("-td {0}", Conversion.GetDate(Conversion.GetDateInServerFormat((p_objXmlDoc.SelectSingleNode("//ToDate").InnerText), m_langCode, m_iClientId, configKeys, connectionStrings)));
                            objTmpElement.AppendChild(objArgElement);
                        }
                        break;
                    default:
                        break;
                }
            }
        }


        /// <summary>
        /// Creates the resbal option.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="module">The module</param>
        private void CreatesAmaliViewpostOption(XmlDocument objXmlDoc, string module)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            objTmpElement = objXmlDoc.CreateElement("Args");
            objXmlDoc.DocumentElement.AppendChild(objTmpElement);
            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", module);
            objArgElement.InnerText = "-j jobid";
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = m_sDataSourceName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = m_sLoginName;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.InnerText = m_sPassword;
            objTmpElement.AppendChild(objArgElement);

            objArgElement = objXmlDoc.CreateElement("arg");
            objArgElement.SetAttribute("type", "clientid");
            objArgElement.InnerText = Convert.ToString(m_iClientId);
            objTmpElement.AppendChild(objArgElement);

        }

        /// <summary>
        /// Loads the resbal options.
        /// </summary>
        /// <param name="objXmlDoc">The object XML document.</param>
        /// <param name="objTmpElement">The object temporary element.</param>
        /// <param name="objTmpXmlDoc">The object temporary XML document.</param>
        private void LoadResbalOptions(XmlDocument objXmlDoc, XmlElement objTmpElement, XmlDocument objTmpXmlDoc)
        {
            XmlElement objTmp = null;
            XmlElement objTmpArgElement = null;

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ResbalOption']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {

                string resbalOption = objTmpArgElement.InnerText.Contains("-op") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmp = objXmlDoc.CreateElement("ResbalOption");
                objTmp.InnerXml = resbalOption;
                objTmpElement.AppendChild(objTmp);

                SetTempElementAttribute(resbalOption, objTmpElement, objTmpXmlDoc, objXmlDoc);
            }

            objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='CorrectReserveHistory']");
            if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
            {

                string resHistOption = objTmpArgElement.InnerText.Contains("-rh") ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
                objTmp = objXmlDoc.CreateElement("CorrectReserveHistory");
                objTmp.InnerXml = resHistOption;
                objTmpElement.AppendChild(objTmp);
            }

            objTmp = objXmlDoc.CreateElement("IsMultiCovOn");
            objTmp.InnerXml = this.IsMultiCoverage;
            objTmpElement.AppendChild(objTmp);

        }

        private void SetTempElementAttribute(string resbalOption, XmlElement objTmpElement, XmlDocument objTmpXmlDoc, XmlDocument objXmlDoc)
        {
            XmlElement objTmpArgElement = null;
            XmlElement objTmp = null;
            switch (resbalOption)
            {
                case "1":
                    break;
                case "2":
                    objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ClaimNumber']");
                    if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
                    {
                        objTmp = objXmlDoc.CreateElement("ResbalClaimNumber");
                        SetXmlOnFlagType(objTmpArgElement, objTmp, "-cn");
                        objTmpElement.AppendChild(objTmp);
                    }
                    break;
                case "3":
                    objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='FromDate']");
                    if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
                    {
                        objTmp = objXmlDoc.CreateElement("FromDate");

                        SetInnerXmlOnTempArgSlash(objTmpArgElement, objTmp, "-fd");
                        objTmpElement.AppendChild(objTmp);
                    }

                    objTmpArgElement = (XmlElement)objTmpXmlDoc.SelectSingleNode("//arg[@type='ToDate']");
                    if (objTmpArgElement != null && !string.IsNullOrEmpty(objTmpArgElement.InnerXml))
                    {
                        objTmp = objXmlDoc.CreateElement("ToDate");

                        SetInnerXmlOnTempArgSlash(objTmpArgElement, objTmp, "-td");
                        objTmpElement.AppendChild(objTmp);
                    }
                    break;
            }
        }
        
        private void SetInnerXmlOnTempArgSlash(XmlElement objTmpArgElement, XmlElement objTmp, string ContainFlag)
        {
            if (objTmpArgElement.InnerXml.Contains("/"))
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(ContainFlag) ? objTmpArgElement.InnerText.Remove(0, 3).Trim() : objTmpArgElement.InnerText;
            else
                objTmp.InnerXml = objTmpArgElement.InnerText.Contains(ContainFlag) ? Conversion.GetUIDate(objTmpArgElement.InnerText.Remove(0, 3).Trim(), m_langCode, m_iClientId, configKeys, connectionStrings) : Conversion.GetUIDate(objTmpArgElement.InnerText, m_langCode, m_iClientId, configKeys, connectionStrings);

        }

        /// <summary>
        /// To get the date of user in a particular format
        /// </summary>
        /// <param name="p_objXmlDocument"></param>
        public void GetUserDateFormat(XmlDocument p_objXmlDocument)
        {
            ScheduleDetails objSchedule;
            XmlNode objNode = null;
            try
            {
                objSchedule = new ScheduleDetails();
                switch (objSchedule.TaskTypeId)
                {
                    case TASK_FINHIST:
                        break;
                    default:
                        if (p_objXmlDocument.SelectSingleNode("//SystemModuleName").InnerText == TASK_RESERVE_BALANCE)
                        {

                            string sFromDate = string.Empty;
                            string sToDate = string.Empty;
                            objNode = p_objXmlDocument.SelectSingleNode("//FromDate");
                            if (objNode != null)

                            {
                                sFromDate = Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDocument.SelectSingleNode("//FromDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                            }

                            objNode = p_objXmlDocument.SelectSingleNode("//ToDate");
                            if (objNode != null)
                            {
                                sToDate = Conversion.GetDate(Conversion.GetDateInServerFormat(p_objXmlDocument.SelectSingleNode("//ToDate").InnerText, m_langCode, m_iClientId, configKeys, connectionStrings));
                            }

                            if (Conversion.ToDate(sFromDate) > Conversion.ToDate(sToDate))
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalCompareBothDate", m_iClientId, m_langCode));
                            }
                            else if (Conversion.ToDate(sFromDate) > System.DateTime.Now.Date)
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalFromDateComp", m_iClientId, m_langCode));
                            }
                            else if (Conversion.ToDate(sToDate) > System.DateTime.Now.Date)
                            {
                                throw new RMAppException(Globalization.GetString("ValidResbalToDateComp", m_iClientId, m_langCode));
                            }
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        public void UpdateTaskArguments(string SystemModuleName, XmlElement objTmpArgElement, ref XmlElement objTmp)
        {
            foreach (XmlNode objTmpNode in objTmpArgElement.ChildNodes)
            {
                string sParamsType = objTmpNode.Attributes["type"] != null ? objTmpNode.Attributes["type"].Value : "";
                if (!((sParamsType.ToLower() == "clientid" || sParamsType.ToLower() == "token") && (SystemModuleName == TASK_GMAILSYNC)))
                {
                    objTmp.InnerText += objTmpNode.InnerText + " ";
                }
            }
        }

        private void UpdateGmailSyncTask(XmlDocument p_objXmlDoc, ref XmlDocument objXmlDoc, bool ShouldUpdate = false)
        {
            string[] sArgs = null;
            string tokenData = string.Empty;
            XmlElement objArgElement = null; 
            XmlElement objTmpElement = null;

            if (p_objXmlDoc.SelectSingleNode("//bParams").InnerText != "")
            {
                if (ShouldUpdate)
                {
                    objXmlDoc.DocumentElement.RemoveChild(objXmlDoc.SelectSingleNode("//Args"));
                }
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);
                if (p_objXmlDoc.SelectSingleNode("//Arguments") != null)
                {
                    sArgs = string.IsNullOrEmpty(p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim()) ? new string[0] : p_objXmlDoc.SelectSingleNode("//Arguments").InnerText.Trim().Split(' ');
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "token");
                    tokenData = getToken();
                    if (string.IsNullOrEmpty(tokenData))
                    {
                        throw new Exception();
                    }
                    objArgElement.InnerText = tokenData;
                    objTmpElement.AppendChild(objArgElement);
                    for (int count = 0; count < sArgs.Length; count++)
                    {
                        objArgElement = objXmlDoc.CreateElement("arg");
                        objArgElement.InnerText = sArgs[count];
                        objTmpElement.AppendChild(objArgElement);
                    }
                    objArgElement = objXmlDoc.CreateElement("arg");
                    objArgElement.SetAttribute("type", "clientid");
                    objArgElement.InnerText = Convert.ToString(m_iClientId);
                    objTmpElement.AppendChild(objArgElement);
                }
                
            }
        }

        /// <summary>
        /// Get session token 
        /// </summary>
        /// <returns></returns>
        private string getToken() 
        {
            string tokenValue = string.Empty;
            RMAUtility objrmaUtility = new RMAUtility(configKeys, connectionStrings)
            {
                ClientId = m_iClientId,
                DSNId = this.m_iDataSourceId.ToString(),
                DSN = this.m_sDataSourceName,
                UserName = this.m_sLoginName,
                Password = this.m_sPassword
            };
            if (objrmaUtility.UserSession())
            {
                tokenValue = objrmaUtility.SessionId;
            }            
            return tokenValue;
        }

        
        public int GetUserIdForLoginName(string sLoginName)
        {
            DbReader objReader = null;
            int p_iUserId = 0;
            try
            {
                objReader = DbFactory.GetDbReader(connectionStrings.RMXSecurity, String.Format("Select * from USER_DETAILS_TABLE where LOGIN_NAME = '{0}'", sLoginName));

                if (objReader.Read())
                {
                    p_iUserId = objReader.GetInt("USER_ID");
                    objReader.Close();
                }
                objReader.Close();
            }
            finally
            {
                if (objReader != null)
                {
                    objReader.Close();
                    objReader.Dispose();
                }
            }
            return p_iUserId;
        }
        
        private void ScheduleImportToolTask(XmlDocument objXmlDoc, XmlDocument inXML)
        {
            XmlElement objTmpElement = null;
            XmlElement objArgElement = null;
            SysSettings objSettings = null;
            string sTemp = string.Empty;
            
                objSettings = new SysSettings(m_sDbConnstring, m_iClientId, configKeys, connectionStrings);
                objTmpElement = objXmlDoc.CreateElement("Args");
                objXmlDoc.DocumentElement.AppendChild(objTmpElement);

                //silent mode
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = "false";
                objTmpElement.AppendChild(objArgElement);

                //dsn name
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sDataSourceName;
                objTmpElement.AppendChild(objArgElement);

                //login name
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sLoginName;
                objTmpElement.AppendChild(objArgElement);

                //password
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = m_sPassword;
                objTmpElement.AppendChild(objArgElement);

                //clientid
                objArgElement = objXmlDoc.CreateElement("arg");
                string sClientId = m_iClientId > 0 ? RMCryptography.EncryptString(Convert.ToString(m_iClientId)) : Convert.ToString(m_iClientId);
                objArgElement.InnerText = sClientId;
                objTmpElement.AppendChild(objArgElement);

                //import tool remote file config info
                objArgElement = objXmlDoc.CreateElement("arg");
                sTemp = objSettings.ImportToolFileLocSelection.Equals("SFTP", StringComparison.InvariantCultureIgnoreCase)
                    ? objSettings.ImportToolServer + "--" + objSettings.ImportToolUserId + "--" + objSettings.ImportToolPassword + "--" + objSettings.ImportToolFolder
                    : objSettings.ImportToolSharedLocation;
                objArgElement.InnerText = sTemp;
                objArgElement.InnerText = "some-shared-loc";
                objTmpElement.AppendChild(objArgElement);

                //import tool file loc section
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = objSettings.ImportToolFileLocSelection;
                objTmpElement.AppendChild(objArgElement);

                //jobid
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.SetAttribute("type", "AutoMerge");
                objArgElement.InnerText = "-j jobid";
                objTmpElement.AppendChild(objArgElement);


                //stagingconnectionstr
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = objSettings.ImportToolStagingConnectionStr;
                objTmpElement.AppendChild(objArgElement);

                //optionsetid
                objArgElement = objXmlDoc.CreateElement("arg");
                objArgElement.InnerText = inXML.SelectSingleNode("//OptionsetId").InnerText;
                objTmpElement.AppendChild(objArgElement);
            
        }
    }

    public struct ScheduleDetails
    {
        private int m_iScheduleId;
        private int m_iScheduleState;
        private int m_iTaskTypeId;
        private int m_iScheduleTypeId;
        private int m_iIntervalTypeId;
        private int m_iInterval;
        private string m_sTrigDirectory;
        private string m_sTimeToRun;
        private int m_iDayOfMonth;
        private string m_sNextRunDTTM;
        private string m_sFinalRunDTTM;
        private string m_sConfig;
        private int m_bMon;
        private int m_bTue;
        private int m_bWed;
        private int m_bThu;
        private int m_bFri;
        private int m_bSat;
        private int m_bSun;
        private int m_bJan;
        private int m_bFeb;
        private int m_bMar;
        private int m_bApr;
        private int m_bMay;
        private int m_bJun;
        private int m_bJul;
        private int m_bAug;
        private int m_bSep;
        private int m_bOct;
        private int m_bNov;
        private int m_bDec;
        private string m_sTaskName;
        private int m_iOptionsetId;
        private bool m_bEmailSend;
        private string m_sEmailToUser;
        private int m_EmailTaskStatus;
        private string m_systemmodulename;
        private bool m_bJobFilesSend; 

        public int ScheduleId { get { return m_iScheduleId; } set { m_iScheduleId = value; } }
        public int ScheduleState { get { return m_iScheduleState; } set { m_iScheduleState = value; } }
        public int TaskTypeId { get { return m_iTaskTypeId; } set { m_iTaskTypeId = value; } }
        public int ScheduleTypeId { get { return m_iScheduleTypeId; } set { m_iScheduleTypeId = value; } }
        public int IntervalTypeId { get { return m_iIntervalTypeId; } set { m_iIntervalTypeId = value; } }
        public int Interval { get { return m_iInterval; } set { m_iInterval = value; } }
        public string TrigDirectory { get { return m_sTrigDirectory; } set { m_sTrigDirectory = value; } }
        public string TimeToRun { get { return m_sTimeToRun; } set { m_sTimeToRun = value; } }
        public int DayOfMonth { get { return m_iDayOfMonth; } set { m_iDayOfMonth = value; } }
        public string NextRunDTTM { get { return m_sNextRunDTTM; } set { m_sNextRunDTTM = value; } }
        public string FinalRunDTTM { get { return m_sFinalRunDTTM; } set { m_sFinalRunDTTM = value; } }
        public string Config { get { return m_sConfig; } set { m_sConfig = value; } }
        public int Mon { get { return m_bMon; } set { m_bMon = value; } }
        public int Tue { get { return m_bTue; } set { m_bTue = value; } }
        public int Wed { get { return m_bWed; } set { m_bWed = value; } }
        public int Thu { get { return m_bThu; } set { m_bThu = value; } }
        public int Fri { get { return m_bFri; } set { m_bFri = value; } }
        public int Sat { get { return m_bSat; } set { m_bSat = value; } }
        public int Sun { get { return m_bSun; } set { m_bSun = value; } }
        public int Jan { get { return m_bJan; } set { m_bJan = value; } }
        public int Feb { get { return m_bFeb; } set { m_bFeb = value; } }
        public int Mar { get { return m_bMar; } set { m_bMar = value; } }
        public int Apr { get { return m_bApr; } set { m_bApr = value; } }
        public int May { get { return m_bMay; } set { m_bMay = value; } }
        public int Jun { get { return m_bJun; } set { m_bJun = value; } }
        public int Jul { get { return m_bJul; } set { m_bJul = value; } }
        public int Aug { get { return m_bAug; } set { m_bAug = value; } }
        public int Sep { get { return m_bSep; } set { m_bSep = value; } }
        public int Oct { get { return m_bOct; } set { m_bOct = value; } }
        public int Nov { get { return m_bNov; } set { m_bNov = value; } }
        public int Dec { get { return m_bDec; } set { m_bDec = value; } }
        public string TaskName { get { return m_sTaskName; } set { m_sTaskName = value; } }
        public int OptionsetId { get { return m_iOptionsetId; } set { m_iOptionsetId = value; } }
        public bool EmailSend { get { return m_bEmailSend; } set { m_bEmailSend = value; } }
        public string EmailToUser { get { return m_sEmailToUser; } set { m_sEmailToUser = value; } }
        public int EmailTaskStatus { get { return m_EmailTaskStatus; } set { m_EmailTaskStatus = value; } } 
        public string SystemModuleName { get { return m_systemmodulename; } set { m_systemmodulename = value; } }
        public bool JobFilesSend { get { return m_bJobFilesSend; } set { m_bJobFilesSend = value; } }
    }

    public struct JobDetails
    {
        private int m_iJobId;
        private int m_iTaskTypeId;
        private int m_iJobStateId;
        private string m_sStartDTTM;
        private string m_sEndDTTM;
        public int JobId { get { return m_iJobId; } set { m_iJobId = value; } }
        public int TaskTypeId { get { return m_iTaskTypeId; } set { m_iTaskTypeId = value; } }
        public int JobStateId { get { return m_iJobStateId; } set { m_iJobStateId = value; } }
        public string StartDTTM { get { return m_sStartDTTM; } set { m_sStartDTTM = value; } }
        public string EndDTTM { get { return m_sEndDTTM; } set { m_sEndDTTM = value; } }
    }
}