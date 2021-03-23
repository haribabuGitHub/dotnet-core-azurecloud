namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Data;
    using System.IO;
    using System.Linq;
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
    using Conversion = Claims.Common.Conversion;
    using RMConfigurationManager = Claims.Common.RMConfigurationManager;
    using RMConfigurationSettings = Claims.Common.RMConfigurationSettings;
    using RMConfigurator = Claims.Common.RMConfigurator;
    using RMSessionManager = Claims.Common.RMSessionManager;
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    ///Purpose :   This class is responsible for Business Entity Security Setup module
    /// </summary>
    public class ORGSEC : IDisposable
    {  
        private int m_iLangCode=0;
        private int m_iClientId = 0;


        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        public ORGSEC(UserLogin p_objUserLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			m_objUserLogin = p_objUserLogin;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize(); 
		}
        public ORGSEC(UserLogin p_objUserLogin, string p_sCheckDefer, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_objUserLogin = p_objUserLogin;
            m_sCheckDefer = p_sCheckDefer;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            Initialize();
        }
        public int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }
        

        public void Dispose()
        {
            if (m_objDbConnection != null)
                m_objDbConnection.Dispose();
            if(m_objAdminDbConnection!=null)
                m_objAdminDbConnection.Dispose();
        }

        #region private class constant variables
        private const string VIEW_TABLES = "CLAIM|CLAIMANT|EMPLOYEE|ENTITY|EVENT|FUNDS|PERSON_INVOLVED|RESERVE_CURRENT|RESERVE_HISTORY|";
		private const string BES_SYSTEMFILEPATH = "BES_SystemFilePath";
		private const string BES_DEFFILENAME = "BES_DefFileName";
		private const string BES_CREATETRIGGER_ORACLE = "BES_CreateTrigger_Oracle";
		private const string BES_CREATETRIGGER_SQLSERVER = "BES_CreateTrigger_SQLSERVER";
		private const string BES_CREATETRIGGER_DB2 = "BES_CreateTrigger_DB2";
		private const string BES_DROPTRIGGER_SQLSERVER = "BES_DROPTrigger_SQLSERVER";
		private const string BES_COMPLEX_PASSWORD = "R1$km@5ter";
        #endregion

        #region private class variables

        private string m_sConnString = "";
		private string m_sAdminConnString = "";
        private string sExistingUserName = string.Empty;
        private string sExistingGroupName = string.Empty;
        private bool m_bMultipleUser = false;
        private bool m_bMultipleGroups = false;
		private int m_iUserId = 0;
		private string m_sDSNId = "";
		private string m_sDBOUserId = "";
		private string m_sDBOPwd = "";
		private string m_sSecurityDSN = "";
		private string m_sDataBaseName = "";
        private string m_sOraBESRole = "";
        private string m_sCheckDefer = "";
        private string m_sUserLogin = ""; 
        private bool m_bShowOnlyRole = false;
		private bool m_bIsAdmin = false;
		private bool m_bIsBrokerSupport = false;
		private bool m_bIsInsurerSupport = false;
		private bool m_bIsAllOrgEntities = false;
        private bool g_bBoeingBrokerSupport = false;
		private eDatabaseType m_stDataBaseType;
		private DbConnection m_objDbConnection = null;
		private DbConnection m_objAdminDbConnection = null;
        private DbCommand m_objDbCommand = null;
        private DbTransaction m_objAdminDbTrans = null;
        private DbCommand m_objAdminDbCommand = null;
        private DbTransaction m_objDbTrans = null;
		private UserLogin m_objUserLogin = null;
		private bool bIsOrgSecEnabled = false;
		private bool bIsOrgSecAdmin = false;
		private ArrayList arDeptList = null;
		private ArrayList arParentList = null;
        private string m_sOveridingPassWord = string.Empty;
        private string m_sOverideFlag = "0";
        private string m_sRestrictDiariesFlag = "0";
        private Hashtable m_MessageSettings = null;
        NameValueCollection m_BESSettings = new NameValueCollection();
        private string sBESSynSetting = "FALSE";


        #endregion

        #region "Properties"
        /// <summary>
		/// Read/Write property for IsAdmin
		/// </summary>
		public bool IsAdmin
		{
			get
			{
				return m_bIsAdmin;
			}
			set
			{
				m_bIsAdmin = value;
			}
		}

		/// <summary>
		/// Read/Write property for AdminConnString
		/// </summary>
		public string AdminConnString
		{
			get
			{
				return m_sAdminConnString;
			}
			set
			{
				m_sAdminConnString = value;
			}
		}

		public DbConnection objAdminDbConnection
		{
			get
			{
				if (m_objAdminDbConnection != null)
					return m_objAdminDbConnection;
				else
				{
					if (m_sAdminConnString != "")
					{
						m_objAdminDbConnection = DbFactory.GetDbConnection(m_sAdminConnString);
						m_objAdminDbConnection.Open();
						return m_objAdminDbConnection;
					}
					else
						return m_objDbConnection;
				}
			}
		}

        public string GetBESOraRole
        {
            get
            {
                return m_sOraBESRole;
            }
            set
            {
                m_sOraBESRole = value;
            }
        }

        public bool GetShowOnlyRole
        {
            get
            {
                return m_bShowOnlyRole;
            }
            set
            {
                m_bShowOnlyRole = value;
            }
        }


		/// <summary>
		/// Read/Write property for BrokerSupport
		/// </summary>
		internal bool BrokerSupportFlag
		{
			get
			{
				return m_bIsBrokerSupport;
			}
			set
			{
				m_bIsBrokerSupport = value;
			}
		}

		/// <summary>
		/// Read/Write property for InsurerSupport
		/// </summary>
		internal bool InsurerSupportFlag
		{
			get
			{
				return m_bIsInsurerSupport;
			}
		}

		/// <summary>
		/// Read/Write property for DataBaseType
		/// </summary>
		internal eDatabaseType DataBaseType
		{
			get
			{
				return m_stDataBaseType;
			}
		}

		
		/// <summary>
		/// Read/Write property for All Organisation Entities
		/// </summary>
		internal bool AllOrgEntities
		{
			get
			{
				return m_bIsAllOrgEntities;
			}
			set
			{
				m_bIsAllOrgEntities = value;
			}
		}
		#endregion

		private void Initialize()
		{
			DbReader objDbReader = null;
            DataSet objDataSet = null;
            string sSQL = string.Empty;

			try
			{
                NameValueCollection nvCollSettings = UTILITY.GetConfigUtilitySettings(m_objUserLogin.objRiskmasterDatabase.ConnectionString, m_iClientId, configKeys);
                m_BESSettings.Add(nvCollSettings);
                m_BESSettings[BES_SYSTEMFILEPATH] = UTILITY.GetAppFilesDirectory("BES", configKeys);

				m_sConnString = m_objUserLogin.objRiskmasterDatabase.ConnectionString;
				m_objDbConnection = DbFactory.GetDbConnection(m_sConnString);
				m_objDbConnection.Open();
                m_objDbCommand = m_objDbConnection.CreateCommand();
                if (m_sCheckDefer=="1")
                {
                    m_objDbTrans = m_objDbConnection.BeginTransaction();
                    m_objDbCommand.Transaction = m_objDbTrans;
                }
                

				m_stDataBaseType = m_objDbConnection.DatabaseType;
				m_sDataBaseName = m_objDbConnection.Database; 			 

				bIsOrgSecEnabled = m_objUserLogin.objRiskmasterDatabase.OrgSecFlag;
				bIsOrgSecAdmin = m_objUserLogin.IsOrgSecAdmin;
				m_iUserId = m_objUserLogin.UserId; 
				m_sDSNId = m_objUserLogin.DatabaseId.ToString();
				m_sSecurityDSN = connectionStrings.RMXSecurity;   
                m_sUserLogin = m_objUserLogin.LoginName; 
				m_sDBOUserId = m_objUserLogin.objRiskmasterDatabase.RMUserId;
				m_sDBOPwd = m_objUserLogin.objRiskmasterDatabase.RMPassword;
                sBESSynSetting = RMConfigurationManager.GetAppSetting(configKeys, "BESSetupSynchronously", m_sConnString, m_iClientId);
                m_MessageSettings = RMConfigurationSettings.GetRMMessages(m_sConnString, m_iClientId, configKeys);

				if(m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
				{
					sSQL = "SELECT * FROM ORG_SECURITY WHERE 0=1";
                    objDataSet = null;
                    objDataSet = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId);
                    if (objDataSet.Tables[0]!= null)
					{
                      XmlDocument  objXml = new XmlDocument();
                      string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                      if (! string.IsNullOrEmpty(strContent))
                        {
                            objXml.LoadXml(strContent);
                          XmlNode  objXmlNode = objXml.SelectSingleNode("//SpecialSettings/ViewOnlyBES");
                            if (objXmlNode != null)
                            {
                                if (objXmlNode.InnerText == "-1")
                                {
                                    if (UTILITY.IsFieldExists(objDataSet, "GROUP_BROKERS", m_iClientId))
                                        m_bIsBrokerSupport = true;
                                    if (UTILITY.IsFieldExists(objDataSet, "GROUP_INSURERS", m_iClientId))
                                        m_bIsInsurerSupport = true;
                                }
                                else
                                {
                                    m_bIsBrokerSupport = false;
                                    m_bIsInsurerSupport = false;
                                }
                            }
                        }
					}
				}

                if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sSQL = "SELECT USE_BROKER_BES FROM SYS_PARMS";
                    objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                        {
                            string sValue = "";
                            sValue = objDbReader[0].ToString();
                            if (sValue =="-1") 
                                g_bBoeingBrokerSupport = true;
                            else
                                g_bBoeingBrokerSupport = false;
                        }
                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }
                
				arDeptList = new ArrayList();
				arParentList = new ArrayList();
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ORGSEC.Initialize.Error", m_iClientId), p_objExp);
			}
			finally
			{   
				if(m_objUserLogin != null)
					m_objUserLogin = null;
                if (objDataSet != null)
                    objDataSet.Dispose();
			}
		}

		/// <summary>
		/// Creates Default Views.
		/// </summary>
		public bool LoadOrgSet(XmlDocument p_objXMLDocument)
        {
            #region local variables
			DbReader objDbReader = null;
			ArrayList arrDeferredIndexes = null;
			DbConnection objDbConnection = null;
            string sConfRec = string.Empty; 
            #endregion
            try
			{
                if (p_objXMLDocument.SelectSingleNode("//ConfRec") != null)
                {
                    sConfRec = ((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText;
                    if (sConfRec == "") sConfRec = "0";

                }
                if (IsOrgSetFirstTime())
                {
                    arrDeferredIndexes = new ArrayList();

                    SaveDefaultGroupDef();

                    objDbConnection = DbFactory.GetDbConnection(m_sSecurityDSN);
                    objDbConnection.Open();

                    RunSql("UPDATE DATA_SOURCE_TABLE SET UPDATED_BY_USER='" + m_sUserLogin + "', DEF_BES_FLAG = -1, CONF_FLAG =  " + sConfRec + " WHERE DSNID = " + m_sDSNId, objDbConnection);
                }
                else
                {
                    objDbConnection = DbFactory.GetDbConnection(m_sSecurityDSN);
                    objDbConnection.Open();

                    RunSql("UPDATE DATA_SOURCE_TABLE SET UPDATED_BY_USER='" + m_sUserLogin + "', DEF_BES_FLAG = -1, CONF_FLAG =  " + sConfRec + " WHERE DSNID = " + m_sDSNId, objDbConnection);
                }
                
				return true;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ORGSEC.LoadOrgSet.Error", m_iClientId), p_objExp);  
			}
			finally
			{
                if (objDbConnection != null)
                {
                    objDbConnection.Close();
                    objDbConnection.Dispose();
                }
                if (objDbReader != null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
			}
		}

		/// <summary>
		/// Loads the Current Org Bussiness Entity Securiy Groups list
		/// </summary>
		/// <returns>XML document containing the list</returns>
		public XmlDocument LoadGroupList(XmlDocument p_objXMLDocument)
		{
			StringBuilder sbSQL = null;
			DbReader objDbReader = null;
			XmlElement objControlXMLElement = null;
			XmlElement objLstRow = null;
			XmlElement objRowTxt = null;
            XmlElement objRowStatus = null;

			try
			{
				objControlXMLElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//OrgEntitySecurityList");
                sbSQL = new StringBuilder();
                sbSQL.Append("SELECT * FROM ");
                sbSQL.Append("(SELECT SUPER_GROUP_ID, MIN(GM.UPDATED_FLAG) UPDATED_FLAG,MIN(GM.STATUS_FLAG) STATUS_FLAG,MAX(GM.DELETED_FLAG) DELETED_FLAG,OS.GROUP_NAME ");
                sbSQL.Append("FROM GROUP_MAP GM ");
                sbSQL.Append("INNER JOIN ORG_SECURITY OS ");
                sbSQL.Append(" ON GM.SUPER_GROUP_ID = OS.GROUP_ID ");
                sbSQL.Append(" GROUP BY SUPER_GROUP_ID,OS.GROUP_NAME ) ORG_TABLE ");
                sbSQL.Append(" WHERE DELETED_FLAG =0 ORDER BY GROUP_NAME ");
                objDbReader = DbFactory.GetDbReader(m_sConnString, sbSQL.ToString());
				
				if(objDbReader != null)
				{
					while(objDbReader.Read())
					{
						objLstRow = p_objXMLDocument.CreateElement("Option");
						objRowTxt = p_objXMLDocument.CreateElement("RowId");
						objRowTxt.InnerText = string.Format("{0:00000}", objDbReader["SUPER_GROUP_ID"]);
						objLstRow.AppendChild(objRowTxt);
						objRowTxt = p_objXMLDocument.CreateElement("GroupName");
						objRowTxt.InnerText = objDbReader["GROUP_NAME"].ToString();
						objLstRow.AppendChild(objRowTxt);
                        objRowStatus = p_objXMLDocument.CreateElement("GroupStatus");
                        if (objDbReader.GetInt32("UPDATED_FLAG") == -1 && objDbReader.GetInt32("STATUS_FLAG") == 0)
                        {
                            objRowStatus.InnerText = "In Process";
                        }
                        else if (objDbReader.GetInt32("UPDATED_FLAG") == -1 && objDbReader.GetInt32("STATUS_FLAG") == -1)
                        {
                            objRowStatus.InnerText = "Failed";
                        }
                        else
                        {
                            objRowStatus.InnerText = "Completed";
                        }
                        objLstRow.AppendChild(objRowStatus);
						objControlXMLElement.AppendChild((XmlNode)objLstRow); 
					}
				}

				return p_objXMLDocument;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ORGSEC.LoadGroupList.Error", m_iClientId), p_objExp);
			}
			finally
			{
                if (objDbReader != null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
			}
		}

		/// <summary>
		/// Saves the Default Group defination for the GroupId
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group to be Saved</param>
		/// <returns>True for success & False for failure</returns>
		private void SaveDefaultGroupDef()
        {
            #region local variables
            string sSQL = "";
			int iGroupId = 0;
			string sGroupName = "";
			string sEncript1 = "";
			string sEncript2 = "";
			DbConnection objDbConn = null;
			LocalCache objLocalCache = null;
			DbReader objDbReader = null;
			bool bIsGroupNameExist = false;
            List<int> lstGroupIds = new List<int>();
            #endregion

            try
			{
                sGroupName = m_BESSettings["BES_DefaultGroupName"].ToString();

				sSQL = "SELECT * FROM ORG_SECURITY WHERE GROUP_NAME='" + sGroupName + "'";
				objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
				if(objDbReader != null)
				{
					if(objDbReader.Read())
						bIsGroupNameExist = true;
                    if (bIsGroupNameExist)
                        iGroupId = objDbReader.GetInt32("GROUP_ID");
				}
				if(objDbReader != null)
					objDbReader.Close();

                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                if (!bIsGroupNameExist)
                {
                    if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE || m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                    {
                        sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                        objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL);
                        if (objDbReader != null)
                        {
                            if (objDbReader.Read())
                                iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;
                            else
                                iGroupId = 1;
                            if (objDbReader != null)
                                objDbReader.Close();
                        }
                    }
                }
				if(!bIsGroupNameExist)  
				{
					sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,DELETED_FLAG) VALUES(" + iGroupId + "," + 
						Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + "<ALL>" + "',0)";
					RunSql(sSQL, m_objDbConnection);
                    sSQL = "INSERT INTO GROUP_MAP (SUPER_GROUP_ID,GROUP_ID,DELETED_FLAG) VALUES(" + iGroupId + "," + iGroupId + ",0)";
                    RunSql(sSQL, m_objDbConnection);
				}

                try
                {
                    sSQL = "INSERT INTO ORG_SECURITY_USER (GROUP_ID,USER_ID) VALUES (" + iGroupId + "," + m_iUserId + ")";
                    RunSql(sSQL, m_objDbConnection);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("PK_ORG_SECURITY_USER"))
                    {
                        return;
                    }
                    else
                    {
                        throw ex;
                    }
                }

				if(m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
				{
					sEncript1 = RMCryptography.EncryptString("DBO");
					sEncript2 = RMCryptography.EncryptString("DBO");
				}
				else
				{
					sEncript1 = RMCryptography.EncryptString(m_sDBOPwd);
					sEncript2 = RMCryptography.EncryptString(m_sDBOUserId);
				}

				objDbConn = DbFactory.GetDbConnection(m_sSecurityDSN);
				objDbConn.Open();
                sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES (" + m_sDSNId + "," + m_iUserId + 
                    ",'" + sEncript2 + "'," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
				RunSql(sSQL,objDbConn);
                lstGroupIds.Add(iGroupId); 
				if(objDbConn != null)
					objDbConn.Close();

				m_bIsAllOrgEntities = true;
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
                {
                    BuildEntityMap_SQLSybase(iGroupId, "", "", lstGroupIds, false,true,"NEW");
                }
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    BuildEntityMap_Oracle(iGroupId, "", "", "", lstGroupIds, false, true, "NEW");
                }
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_DB2)
                {
                    BuildEntityMap_DB2(iGroupId, "", "", "", lstGroupIds, true, "NEW");
                }
			}
			finally
			{
				if(objLocalCache != null)
					objLocalCache.Dispose();

				if(objDbReader != null)
					objDbReader.Dispose();

				if(objDbConn != null)
					objDbConn.Dispose();
			}
		}

        /// <summary>
        /// In order to meet the r5 needs
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <returns></returns>
        public XmlDocument LoadGroupDef(XmlDocument p_objXMLDocument)
        {
            #region local variables
            string sSQL = "";
            DbReader objDbReader = null;
            int iGroupId = 0;
            XmlNodeList objXmlNodeList = null;
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlNodeList objNodLst = null;
            XmlElement objChildElm = null;
            string sTemp = "";
            string sGroupEntity = "";
            int iPos = 0;
            int iEId = 0;
            LocalCache objLocalCache = null;
            string sAbbr = "";
            string sName = "";
            Hashtable objHashtable = null;
            string sFname = "";
            string sLname = "";
            string sListItemsValues = "";
            string sTempTitle = "";
            XmlDocument objXml = null;               
            XmlNode objViewEnhanceBES = null; 
            DbReader objRdr = null;                   
            string sValue = String.Empty, strContent = string.Empty;
            StringBuilder sGroupIds = new StringBuilder(); 
            int iConfRec = 0;
            #endregion

            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

                iConfRec = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText); 
                if (p_objXMLDocument != null)
                {
                    objXmlNodeList = p_objXMLDocument.SelectSingleNode("BESGroup").ChildNodes;
                }
                #region Boeing
                
                if (g_bBoeingBrokerSupport == true)
                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//UseBrokerBes")).InnerText = "1";
                else
                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//UseBrokerBes")).InnerText = "0";
                #endregion
                iGroupId = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//RowId")).InnerText);

                if (iGroupId == 0)
                {
                    if (iConfRec == 0)
                    {
                        sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                        objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL);
                        if (objDbReader != null)
                        {
                            if (objDbReader.Read())
                                iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;
                            else
                                iGroupId = 1;

                        }
                        if (objDbReader != null)
                            objDbReader.Close();

                        ((XmlElement)p_objXMLDocument.SelectSingleNode("//RowId")).InnerText = iGroupId.ToString();
                        ((XmlElement)p_objXMLDocument.SelectSingleNode("//labGroupName")).InnerText = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iGroupId);

                    }
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectOrgEntitiesGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectOrgEntitiesGroupTitle").InnerText = "New Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectAdjusterGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectAdjusterGroupTitle").InnerText = "New Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectBrokerInsurerDefGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectBrokerInsurerDefGroupTitle").InnerText = "New Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectUserAssigGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectUserAssigGroupTitle").InnerText = "New Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//DB2LoginAccountInfoGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//DB2LoginAccountInfoGroupTitle").InnerText = "New Security Group" + sTempTitle;

                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//BrokerSupport")).InnerText = Conversion.ConvertBoolToInt(m_bIsBrokerSupport, m_iClientId).ToString();
                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//InsurerSupport")).InnerText = Conversion.ConvertBoolToInt(m_bIsInsurerSupport, m_iClientId).ToString();
                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//DBType")).InnerText = Conversion.ConvertObjToInt(m_stDataBaseType, m_iClientId).ToString();

                    objXml = new XmlDocument();
                    strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                    if (!string.IsNullOrEmpty(strContent))
                    {
                        objXml.LoadXml(strContent);
                        objViewEnhanceBES = objXml.SelectSingleNode("//SpecialSettings/EnhanceBES");
                        if (objViewEnhanceBES != null)
                        {
                            if (objViewEnhanceBES.InnerText == "-1")
                            {
                                ((XmlElement)p_objXMLDocument.SelectSingleNode("//ViewEnhanceBES")).InnerText = "yes";
                            }
                        }
                    }
                    return p_objXMLDocument;
                }
                else
                {
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectOrgEntitiesGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectOrgEntitiesGroupTitle").InnerText = "Edit Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectAdjusterGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectAdjusterGroupTitle").InnerText = "Edit Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectBrokerInsurerDefGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectBrokerInsurerDefGroupTitle").InnerText = "Edit Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//SelectUserAssigGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//SelectUserAssigGroupTitle").InnerText =  "Edit Security Group" + sTempTitle;
                    sTempTitle = p_objXMLDocument.SelectSingleNode("//DB2LoginAccountInfoGroupTitle").InnerText;
                    p_objXMLDocument.SelectSingleNode("//DB2LoginAccountInfoGroupTitle").InnerText = "Edit Security Group" + sTempTitle;
                }

                ((XmlElement)p_objXMLDocument.SelectSingleNode("//BrokerSupport")).InnerText = Conversion.ConvertBoolToInt(m_bIsBrokerSupport, m_iClientId).ToString();
                ((XmlElement)p_objXMLDocument.SelectSingleNode("//InsurerSupport")).InnerText = Conversion.ConvertBoolToInt(m_bIsInsurerSupport, m_iClientId).ToString();
                ((XmlElement)p_objXMLDocument.SelectSingleNode("//DBType")).InnerText = Conversion.ConvertObjToInt(m_stDataBaseType, m_iClientId).ToString();

                XmlElement oOracleRole = (XmlElement)p_objXMLDocument.SelectSingleNode("//OracleRole");
                if (oOracleRole != null)
                {
                    GetBESOraRole = oOracleRole.InnerText;
                }
                objHashtable = new Hashtable();

                sSQL = "SELECT * FROM ORG_SECURITY WHERE GROUP_ID = " + iGroupId;
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                if (objDbReader != null)
                {
                    if (objDbReader.Read())
                    {
                        foreach (XmlElement objXmlElement in objXmlNodeList)
                        {
                            if (!objHashtable.ContainsKey(objXmlElement.Name))
                            {
                                objHashtable.Add(objXmlElement.Name, objXmlElement.Name);

                                switch (objXmlElement.Name.ToLower())
                                {
                                    
                                    #region "Case restrictdiaries_flag"
                                    case "restrictdiariesflag":
                                        string sRestrictDiariesFlag = objDbReader["RESTRICTDIARIES_FLAG"].ToString().Trim();
                                        if (sRestrictDiariesFlag.Equals("1"))
                                            objXmlElement.InnerText = "1";
                                        else
                                            objXmlElement.InnerText = "0";
                                        break;
                                    #endregion
                                    
                                    #region "Case groupname"
                                    case "groupname":
                                        objXmlElement.InnerText = objDbReader["GROUP_NAME"].ToString();
                                        break;
                                    #endregion

                                    #region "Case optorgentities"
                                    case "optorgentitiesvalue": //optorgentities"
                                        if (objDbReader["GROUP_ENTITIES"].ToString().Trim() == "<ALL>")
                                            p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue").InnerText = "1";
                                        else
                                        {
                                            p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue").InnerText = "0";

                                            sTemp = objDbReader["GROUP_ENTITIES"].ToString();

                                            objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//SelEntities");
                                            objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                            objLstRow = p_objXMLDocument.CreateElement("listrow");

                                            sListItemsValues = "";
                                            while (sTemp != "")
                                            {
                                                iPos = sTemp.IndexOf(",");
                                                if (iPos == -1)
                                                    iEId = Conversion.ConvertStrToInteger(sTemp);
                                                else
                                                    iEId = Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));
                                                sGroupEntity = "[" + Utilities.GetOrgTableName(objLocalCache.GetOrgTableId(iEId)) + "]";

                                                for (int j = 0; j < objNodLst.Count; j++)
                                                {
                                                    objChildElm = (XmlElement)objNodLst[j];

                                                    objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                    objRowTxt.SetAttribute("type", "label");
                                                    objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                    objRowTxt.SetAttribute("value", iEId.ToString());
                                                    objLocalCache.GetOrgInfo(iEId, ref sAbbr, ref sName);
                                                    objRowTxt.SetAttribute("title", sGroupEntity + " " + sName);

                                                    sListItemsValues = sListItemsValues + objRowTxt.GetAttribute("title") + "|" + objRowTxt.GetAttribute("value") + "|";
                                                    objLstRow.AppendChild(objRowTxt);
                                                }
                                                if (iPos == -1)
                                                    sTemp = "";
                                                else
                                                    sTemp = sTemp.Substring(iPos + 1);
                                            }
                                            objSelectElement.AppendChild((XmlNode)objLstRow);
                                            if (sListItemsValues != "")
                                            {
                                                if (sListItemsValues.IndexOf("|") != -1)
                                                    sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                                            }
                                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems")).InnerText = sListItemsValues;
                                        }
                                        break;
                                    #endregion

                                    #region "Case optbrokers"
                                    case "optbrokersvalue": //optbrokers
                                        if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                                        {
                                            if (m_bIsBrokerSupport)
                                            {
                                                sTemp = objDbReader["GROUP_BROKERS"].ToString();
                                                if (sTemp != "")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "2";

                                                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Brokers");
                                                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                    while (sTemp != "")
                                                    {
                                                        iPos = sTemp.IndexOf(",");
                                                        if (iPos == -1)
                                                            iEId = Conversion.ConvertStrToInteger(sTemp);
                                                        else
                                                            iEId = Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));

                                                        if (iEId != 0)
                                                        {
                                                            for (int j = 0; j < objNodLst.Count; j++)
                                                            {
                                                                objChildElm = (XmlElement)objNodLst[j];

                                                                objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                                objRowTxt.SetAttribute("type", "label");
                                                                objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                                objRowTxt.SetAttribute("value", iEId.ToString());
                                                                objLocalCache.GetEntityInfo(iEId, ref sFname, ref sLname);
                                                                objRowTxt.SetAttribute("title", sFname + ", " + sLname);
                                                                objLstRow.AppendChild(objRowTxt);
                                                            }
                                                        }
                                                        if (iPos == -1)
                                                            sTemp = "";
                                                        else
                                                            sTemp = sTemp.Substring(iPos + 1);
                                                    }
                                                    objSelectElement.AppendChild((XmlNode)objLstRow);
                                                }
                                                else
                                                    p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText =  "1";
                                            }

                                            if (m_bIsInsurerSupport)
                                            {
                                                sTemp = objDbReader["GROUP_INSURERS"].ToString();
                                                if (sTemp != "")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optInsurersValue").InnerText = "2";

                                                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Insurers");
                                                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                    while (sTemp != "")
                                                    {
                                                        iPos = sTemp.IndexOf(",");
                                                        if (iPos == -1)
                                                            iEId = Conversion.ConvertStrToInteger(sTemp);
                                                        else
                                                            iEId = Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));

                                                        if (iEId != 0)
                                                        {
                                                            for (int j = 0; j < objNodLst.Count; j++)
                                                            {
                                                                objChildElm = (XmlElement)objNodLst[j];

                                                                objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                                objRowTxt.SetAttribute("type", "label");
                                                                objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                                objRowTxt.SetAttribute("value", iEId.ToString());
                                                                objLocalCache.GetEntityInfo(iEId, ref sFname, ref sLname);
                                                                objRowTxt.SetAttribute("title", sFname + ", " + sLname);
                                                                objLstRow.AppendChild(objRowTxt);
                                                            }
                                                        }
                                                        if (iPos == -1)
                                                            sTemp = "";
                                                        else
                                                            sTemp = sTemp.Substring(iPos + 1);
                                                    }
                                                    objSelectElement.AppendChild((XmlNode)objLstRow);
                                                }
                                                else
                                                    p_objXMLDocument.SelectSingleNode("//optInsurersValue").InnerText = "1";
                                            }
                                        }
                                        if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)// Boeing Broker Support
                                        {
                                            if (g_bBoeingBrokerSupport)
                                            {
                                                sTemp = objDbReader["GROUP_BROKERS"].ToString();
                                                if (sTemp != "")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "2";

                                                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Brokers");
                                                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                    while (sTemp != "")
                                                    {
                                                        iPos = sTemp.IndexOf(",");
                                                        if (iPos == -1)
                                                            iEId = Conversion.ConvertStrToInteger(sTemp);
                                                        else
                                                            iEId = Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));

                                                        if (iEId != 0)
                                                        {
                                                            for (int j = 0; j < objNodLst.Count; j++)
                                                            {
                                                                objChildElm = (XmlElement)objNodLst[j];

                                                                objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                                objRowTxt.SetAttribute("type", "label");
                                                                objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                                objRowTxt.SetAttribute("value", iEId.ToString());
                                                                objLocalCache.GetEntityInfo(iEId, ref sFname, ref sLname);
                                                                objRowTxt.SetAttribute("title", sFname + ", " + sLname);
                                                                objLstRow.AppendChild(objRowTxt);
                                                            }
                                                        }
                                                        if (iPos == -1)
                                                            sTemp = "";
                                                        else
                                                            sTemp = sTemp.Substring(iPos + 1);
                                                    }
                                                    objSelectElement.AppendChild((XmlNode)objLstRow);
                                                }
                                                else
                                                    p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "1";
                                            }
                                        }
                                        break;
                                    #endregion

                                    #region "Case optadjtexttypes"
                                    case "optadjtexttypesvalue":   //optadjtexttypes
                                        try
                                        {
                                            sTemp = objDbReader["GROUP_ADJ_TEXT_TYPES"].ToString();
                                            if (sTemp != "")
                                            {
                                                if (sTemp.Substring(0, 1) == "-")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "3";
                                                    sTemp = sTemp.Substring(1);
                                                }
                                                else
                                                    p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "2";

                                                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdjTextTypes");
                                                objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                sListItemsValues = "";
                                                while (sTemp != "")
                                                {
                                                    iPos = sTemp.IndexOf(",");
                                                    if (iPos == -1)
                                                        iEId = Conversion.ConvertStrToInteger(sTemp);
                                                    else
                                                        iEId = Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));

                                                    if (iEId != 0)
                                                    {
                                                        for (int j = 0; j < objNodLst.Count; j++)
                                                        {
                                                            objChildElm = (XmlElement)objNodLst[j];

                                                            objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                            objRowTxt.SetAttribute("type", "label");
                                                            objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                            objRowTxt.SetAttribute("value", iEId.ToString());
                                                            objRowTxt.SetAttribute("title", objLocalCache.GetShortCode(iEId) + " - " + objLocalCache.GetCodeDesc(iEId,this.LanguageCode)); 

                                                            sListItemsValues = sListItemsValues + objRowTxt.GetAttribute("title") + "|" + objRowTxt.GetAttribute("value") + "|";

                                                            objLstRow.AppendChild(objRowTxt);
                                                        }
                                                    }
                                                    if (iPos == -1)
                                                        sTemp = "";
                                                    else
                                                        sTemp = sTemp.Substring(iPos + 1);
                                                }
                                                objSelectElement.AppendChild((XmlNode)objLstRow);
                                                if (sListItemsValues != "")
                                                {
                                                    if (sListItemsValues.IndexOf("|") != -1)
                                                        sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                                                }
                                                ((XmlElement)p_objXMLDocument.SelectSingleNode("//AdjusterListItems")).InnerText = sListItemsValues;
                                            }
                                            else
                                                p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "1";
                                        }
                                        catch (Exception)
                                        {
                                            p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "1";
                                        }

                                        break;

                                    #endregion
                                    #region "Case optEnhNoteTypesValue"
                                    case "optenhnotetypesvalue":   //optEnhNoteTypesValue
                                        try
                                        {
                                            sTemp = objDbReader["GROUP_ENH_NOTES_TYPES"].ToString();
                                            if (sTemp !=string.Empty)
                                            {
                                                if (sTemp.Substring(0, 1) == "-")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "3";
                                                    sTemp = sTemp.Substring(1);
                                                }
                                                else
                                                    p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "2";

                                                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//EnhNoteTypes");
                                                objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                sListItemsValues = string.Empty;
                                                while (sTemp != string.Empty)
                                                {
                                                    iPos = sTemp.IndexOf(",");
                                                    iEId = iPos == -1 ? Conversion.ConvertStrToInteger(sTemp) : Conversion.ConvertStrToInteger(sTemp.Substring(0, iPos));                                                  
                                                    if (iEId != 0)
                                                    {
                                                        for (int j = 0; j < objNodLst.Count; j++)
                                                        {
                                                            objChildElm = (XmlElement)objNodLst[j];
                                                            objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                            objRowTxt.SetAttribute("type", "label");
                                                            objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                            objRowTxt.SetAttribute("value", iEId.ToString());
                                                            objRowTxt.SetAttribute("title", string.Format("{0}-{1}", objLocalCache.GetShortCode(iEId), objLocalCache.GetCodeDesc(iEId, this.LanguageCode)));//tmalhotra3 ML Changes
                                                            sListItemsValues = string.Format("{0}{1}|{2}|", sListItemsValues, objRowTxt.GetAttribute("title"), objRowTxt.GetAttribute("value"));
                                                            objLstRow.AppendChild(objRowTxt);
                                                        }
                                                    }
                                                    sTemp = iPos == -1?string.Empty: sTemp.Substring(iPos + 1);                                                    
                                                }
                                                objSelectElement.AppendChild((XmlNode)objLstRow);
                                                if (sListItemsValues != string.Empty)
                                                {
                                                    if (sListItemsValues.IndexOf("|") != -1)
                                                        sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                                                }
                                                ((XmlElement)p_objXMLDocument.SelectSingleNode("//NotesListItems")).InnerText = sListItemsValues;
                                            }
                                            else
                                                p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "1";
                                        }
                                        catch (Exception)
                                        {
                                            p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "1";
                                        }

                                        break;

                                    #endregion
                                    #region "Case optClaimTypesValue"
                                    case "optclaimtypesvalue":   //optEnhNoteTypesValue
                                        try
                                        {
                                            string tempValues = string.Empty;
                                            string tempClaimType = string.Empty;
                                            tempClaimType = objDbReader["GROUP_CLAIM_TYPES"].ToString();
                                            if (!string.IsNullOrEmpty(tempClaimType))
                                            {
                                                if (tempClaimType.Substring(0, 1) == "-")
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optClaimTypesValue").InnerText = "3";
                                                    tempClaimType = tempClaimType.Substring(1);
                                                }
                                                else
                                                {
                                                    p_objXMLDocument.SelectSingleNode("//optClaimTypesValue").InnerText = "2";
                                                }

                                                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//ClaimTypes");
                                                objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                objLstRow = p_objXMLDocument.CreateElement("listrow");

                                                tempValues = string.Empty;
                                                var claimTypeIds = new List<int>(tempClaimType.Split(',').Select(s => int.Parse(s)));
                                                    foreach (int i in claimTypeIds)
                                                        {
                                                        for (int j = 0; j < objNodLst.Count; j++)
                                                        {
                                                            objChildElm = (XmlElement)objNodLst[j];

                                                            objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                                                            objRowTxt.SetAttribute("type", "label");
                                                            objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                                                            objRowTxt.SetAttribute("value", i.ToString());
                                                            objRowTxt.SetAttribute("title", string.Format("{0} - {1}", objLocalCache.GetShortCode(i), objLocalCache.GetCodeDesc(i, this.LanguageCode)));
                                                            tempValues = string.Format("{0}{1}|{2}|", tempValues, objRowTxt.GetAttribute("title"), objRowTxt.GetAttribute("value"));
                                                            objLstRow.AppendChild(objRowTxt);
                                                        }
                                                     


                                                        
                                                }                                                
                                                objSelectElement.AppendChild((XmlNode)objLstRow);
                                                if (tempValues != string.Empty)
                                                {
                                                    if (tempValues.IndexOf("|") != -1)
                                                        tempValues = tempValues.Substring(0, tempValues.Length - 1);
                                                }
                                                ((XmlElement)p_objXMLDocument.SelectSingleNode("//ClaimTypeListItems")).InnerText = tempValues;
                                            }
                                            else
                                            {
                                                p_objXMLDocument.SelectSingleNode("//optClaimTypesValue").InnerText = "1";
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            p_objXMLDocument.SelectSingleNode("//optClaimTypesValue").InnerText = "1";
                                        }

                                        break;

                                    #endregion
                                }
                            }
                        }
                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }

                sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + iGroupId;
                using (objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            if (sGroupIds.Length > 0)
                                sGroupIds.Append(", " + objDbReader[0].ToString());
                            else
                                sGroupIds.Append(objDbReader[0].ToString());
                        }
                    }
                }
                sSQL = "SELECT * FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
                objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                if (objDbReader != null)
                {
                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Users");
                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                    sListItemsValues = "";
                    while (objDbReader.Read())
                    {
                        for (int j = 0; j < objNodLst.Count; j++)
                        {
                            objChildElm = (XmlElement)objNodLst[j];

                            objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                            objRowTxt.SetAttribute("type", "label");
                            objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                            objRowTxt.SetAttribute("value", objDbReader["USER_ID"].ToString());
                            objRowTxt.SetAttribute("title", UTILITY.GetUser(Conversion.ConvertStrToInteger(objDbReader["USER_ID"].ToString()), m_sDSNId, m_sSecurityDSN, m_iClientId));

                            sListItemsValues = sListItemsValues + objRowTxt.GetAttribute("title") + "|" + objRowTxt.GetAttribute("value") + "|";

                            objLstRow.AppendChild(objRowTxt);
                        }
                    }
                    objSelectElement.AppendChild((XmlNode)objLstRow);
                    if (sListItemsValues != "")
                    {
                        if (sListItemsValues.IndexOf("|") != -1)
                            sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                    }
                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//UserListItems")).InnerText = sListItemsValues;

                }
                if (objDbReader != null)
                    objDbReader.Close();


                
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE && iConfRec == 0)
                {
                    

                    sSQL = "SELECT * FROM USER_ORGSEC WHERE DSN_ID = " + m_sDSNId + " AND GROUP_ID IN (" + sGroupIds + ")";
                    objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL);
                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                        {
                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//PassWord")).InnerText = RMCryptography.DecryptString(objDbReader["DB_PWD"].ToString());
                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//UserId")).InnerText = RMCryptography.DecryptString(objDbReader["DB_UID"].ToString());
                        }
                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }
                
                objXml = new XmlDocument();
                strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                if (! string.IsNullOrEmpty(strContent))
                {
                    objXml.LoadXml(strContent);
                    
                    objViewEnhanceBES = objXml.SelectSingleNode("//SpecialSettings/EnhanceBES");
                    if (objViewEnhanceBES != null)
                    {
                        if (objViewEnhanceBES.InnerText == "-1")
                        {
                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//ViewEnhanceBES")).InnerText = "yes";
                        }
                    }
                }
                
                return p_objXMLDocument;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.LoadGroupDef.Error", m_iClientId), p_objExp);
            }
            finally
            {
                if (objLocalCache != null)
                {
                    objLocalCache.Dispose();
                }
                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();
                if (objDbReader != null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
                if (objRdr != null)
                {
                    objRdr.Close();
                    objRdr.Dispose();
                }
            }
        }

		
        /// <summary>
        /// Created in order to meet the R5 needs
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <returns></returns>
        public XmlDocument SaveGroupDef(XmlDocument p_objXMLDocument)
        {
            #region local variable
            string sSQL = "";
            int iGroupId = 0;
            string sTemp = "";
            int iNum = 0;
            string sBrokers = "";
            string sInsurers = "";
            string sAdjTypes = "";
            string sNoteTypes = string.Empty;
            string sClaimType = string.Empty;
            string sGroupName = "";
            string sEncript1 = "";
            string sEncript2 = "";
            string[] arrFields;
            string sListText = "";
            string sEncriptUser = "";
            DbConnection objDbConn = null;
            LocalCache objLocalCache = null;
            DbReader objDbReader = null;
            int iConfRec = 0; 
            int iSuperGroupId = 0; 
            List<int> lstGroupIds = new List<int>();  
            #endregion

            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                iConfRec = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText); 
                m_sOveridingPassWord = ((XmlElement)p_objXMLDocument.SelectSingleNode("//PassWord")).InnerText;
                m_sOverideFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//OveridePassFlag")).InnerText;
                m_sRestrictDiariesFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//RestrictDiariesFlag")).InnerText;
                m_bIsAllOrgEntities = false;
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE || m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                    objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL);
                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                            iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;
                        else
                            iGroupId = 1;

                    }
                    if (objDbReader != null)
                        objDbReader.Close();
                }
                iSuperGroupId = iGroupId;
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sBrokers != "")
                                            sBrokers += ",";
                                        sBrokers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }

                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optInsurersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//InsurersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sInsurers != "")
                                            sInsurers += ",";
                                        sInsurers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR && g_bBoeingBrokerSupport==true )
                {
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sBrokers != "")
                                            sBrokers += ",";
                                        sBrokers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//AdjusterListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sAdjTypes != "")
                                        sAdjTypes += ",";
                                    sAdjTypes += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        sAdjTypes = "-" + sAdjTypes;
                }

                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//NotesListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sNoteTypes != "")
                                        sNoteTypes += ",";
                                    sNoteTypes += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
                        sNoteTypes = "-" + sNoteTypes;
                }
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//ClaimTypeListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sClaimType != "")
                                        sClaimType += ",";
                                    sClaimType += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
                        sClaimType = "-" + sClaimType;
                }

                bool bError = CheckDuplicateUser(p_objXMLDocument, iGroupId);
                if (!bError)
                {
                    if (m_bMultipleUser == true)
                    {
                        throw new RMAppException("Users  '" + sExistingUserName + "'  Already Exist  in Groups(s)  '" + sExistingGroupName + "'");
                    }
                    else
                        throw new RMAppException("User  '" + sExistingUserName + "'  Already Exists  in Group(s)  '" + sExistingGroupName + "'");
                }

               
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                {
                    bError = CheckAllEntitiesGroup(iGroupId);
                    if (!bError)
                    {
                        if (m_bMultipleGroups)
                        {
                            throw new RMAppException("There are already Groups '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
                        }
                        else
                        {
                            throw new RMAppException("There is already a Group '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
                        }
                    }
                }

                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                {
                    sTemp = "<ALL>";
                    m_bIsAllOrgEntities = true;
                }
                else
                {
                    sTemp = "";
                    sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sBESSynSetting.ToUpper() != "FALSE") //Deb : MITS 29215
                                     EnumDepts(iNum, m_objDbConnection);
                                    if (sTemp != "")
                                        sTemp += ",";
                                    sTemp += iNum.ToString();
                                }
                            }
                        }
                    }
                    m_bIsAllOrgEntities = false;
                }

                sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;

                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                    {
                        if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        {
                           
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS,GROUP_INSURERS," +
                                "GROUP_ADJ_TEXT_TYPES,GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," +
                                Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sBrokers + "','" +
                                sInsurers + "'," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",'" + sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                        else
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS,GROUP_INSURERS," +
                                "GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," +
                                Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sBrokers + "','" +
                                sInsurers + "','" + sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                    }
                    else
                    {
                        if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                                "GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) +
                                ",0," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",'" + sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                        else
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES("
                                + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                    }

                }
                else
                {//Boeing Broker Support
                    if (g_bBoeingBrokerSupport)
                    {
                        if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS," +
                                "GROUP_ADJ_TEXT_TYPES,GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," +
                                Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sBrokers + "'" +
                                 "," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",'" + sTemp + "','" + sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + m_sRestrictDiariesFlag + ")";
                        }
                        else
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS," +
                                "GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," +
                                Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sBrokers + "',"
                                 + "'" + sTemp + "','" + sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                    }
                    else
                    {
                        if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                                "GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) +
                                ",0," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",'" + sTemp + "','" + sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                        else
                        {
                            
                            sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES("
                                + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + sTemp + "','" + sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                        }
                    }
                    
                }
                RunSql(sSQL, m_objDbConnection);

                //build user list
                sListText = p_objXMLDocument.SelectSingleNode("//UserListItems").InnerText;

                objDbConn = DbFactory.GetDbConnection(m_sSecurityDSN);
                objDbConn.Open();
                bool bInserted = false; 
                if (sListText.Trim() != "")
                {
                    arrFields = sListText.Split('|');
                    if (arrFields.Length > 0)
                    {
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            if ((i % 2) > 0)
                            {
                                iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                sSQL = "INSERT INTO ORG_SECURITY_USER (GROUP_ID,USER_ID) VALUES(" + iGroupId + "," + iNum + ")";
                                RunSql(sSQL, m_objDbConnection);

                                if (m_bIsAllOrgEntities)
                                {
                                    if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                                    {
                                        sEncript1 = RMCryptography.EncryptString("DBO");
                                        sEncript2 = RMCryptography.EncryptString("DBO");
                                    }
                                    else
                                    {
                                        sEncript1 = RMCryptography.EncryptString(m_sDBOPwd);
                                        sEncript2 = RMCryptography.EncryptString(m_sDBOUserId);
                                    }
                                }
                                else
                                {

                                    sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iGroupId);

                                  sEncript2 = RMCryptography.EncryptString(sEncriptUser);
                                    if ((m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                                        sEncript1 = RMCryptography.EncryptString(BES_COMPLEX_PASSWORD + string.Format("{0:00000}", iGroupId));
                                    else
                                        sEncript1 = sEncript2;
                                }
                                if (m_sOverideFlag == "0" || m_sOverideFlag == "")
                                {
                                    sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD,PWD_CHANGED_FLAG) VALUES (" + m_sDSNId + "," + iNum + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript2) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",0)";
                                }
                                else
                                {
                                    sEncript1 = RMCryptography.EncryptString(m_sOveridingPassWord);
                                    
                                    sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD,PWD_CHANGED_FLAG) VALUES (" + m_sDSNId + "," + iNum + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript2) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",-1)";
                                }
                                
                                RunSql(sSQL, objDbConn);
                                if (iConfRec != 0 || (iConfRec == 0 && !bInserted))
                                {
                                    sSQL = "INSERT INTO GROUP_MAP (SUPER_GROUP_ID,GROUP_ID,DELETED_FLAG) VALUES(" + iSuperGroupId + "," + iGroupId + ",0)";
                                    RunSql(sSQL, m_objDbConnection);
                                    bInserted = true;
                                    lstGroupIds.Add(iGroupId);
                                }
                                if (iConfRec != 0)
                                    iGroupId++;
                                
                            }
                        }
                    }
                }
                if (objDbConn != null)
                    objDbConn.Close();

                if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
                    BuildEntityMap_SQLSybase(iSuperGroupId, sAdjTypes, sBrokers, lstGroupIds, true, true, "NEW");
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                    BuildEntityMap_Oracle(iSuperGroupId, sBrokers, sInsurers, sAdjTypes, lstGroupIds, true, true, "NEW");
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_DB2)
                    BuildEntityMap_DB2(iSuperGroupId, sBrokers, sInsurers, sAdjTypes, lstGroupIds, true, "NEW");

                return p_objXMLDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.SaveGroupDef.Error",m_iClientId), p_objExp);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();
                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();

                if (objDbConn != null)
                    objDbConn.Dispose();
                if (objDbReader != null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }
            }
        }

		
        public bool CheckDuplicateUser(XmlDocument xmlDoc, int iGroupId)
        {
            #region local variables
            string sListTextNew = "";
            string sCurrentUserId = "";
            string sUserId = "";
            string sExistingUserId = "";
            string sSqlUserId = "";
            string sSqlUsername = "";
            string sExistingUser = "";
            string sExistingGroup = "";
            string sSqlGroup = "";
            string[] arrCurrentUser;
            int iExistingUserCount = 0;
            int iNumNew = 0;

            DbReader objReaderExistingUser = null;
            DbReader objReaderExistingUserName = null;
            DbReader objReaderExistingGroup = null;
            
            string sSQL = string.Empty;
            DbReader objDbReader = null;
            StringBuilder sGroupIds = new StringBuilder();
            
            #endregion

            try
            {
                sListTextNew = xmlDoc.SelectSingleNode("//UserListItems").InnerText;
                if (sListTextNew.Trim() != "")
                {
                    arrCurrentUser = sListTextNew.Split('|');
                    if (arrCurrentUser.Length > 0)
                    {
                        for (int iUserCount = 1; iUserCount < arrCurrentUser.Length; iUserCount += 2)
                        {
                            iNumNew = Conversion.ConvertStrToInteger(arrCurrentUser[iUserCount].ToString());
                            sCurrentUserId = sCurrentUserId + (string)(iNumNew + ",");
                        }
                    }
                }
                sCurrentUserId = sCurrentUserId.TrimEnd(',');

                
                sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + iGroupId;
                using (objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            if (sGroupIds.Length > 0)
                                sGroupIds.Append(", " + objDbReader[0].ToString());
                            else
                                sGroupIds.Append(objDbReader[0].ToString());
                        }
                    }
                }
                if(sGroupIds.Length > 0)
                 sSqlUserId = "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID NOT IN (" + sGroupIds + ") AND USER_ID IN (" + sCurrentUserId + ")";
                else
                 sSqlUserId = "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID<>" + iGroupId + "AND USER_ID IN (" + sCurrentUserId + ")";
                
                
                objReaderExistingUser = DbFactory.GetDbReader(m_sConnString, sSqlUserId);
                if (objReaderExistingUser != null)
                {
                    while (objReaderExistingUser.Read())
                    {
                        sUserId = objReaderExistingUser.GetInt32("USER_ID").ToString();
                        sExistingUserId = sExistingUserId + sUserId + ",";
                    }
                    objReaderExistingUser.Close();
                }
                sExistingUserId = sExistingUserId.TrimEnd(',');
                if (sExistingUserId != "")
                {
                    sSqlUsername = "SELECT FIRST_NAME,LAST_NAME FROM USER_TABLE WHERE USER_ID IN (" + sExistingUserId + ")";
                    objReaderExistingUserName = DbFactory.GetDbReader(m_sSecurityDSN, sSqlUsername);
                    if (objReaderExistingUserName != null)
                    {
                        while (objReaderExistingUserName.Read())
                        {
                            sExistingUser = objReaderExistingUserName.GetString("FIRST_NAME") + " " + objReaderExistingUserName.GetString("LAST_NAME");
                            sExistingUserName = sExistingUserName + sExistingUser + ",";
                            iExistingUserCount = iExistingUserCount + 1;
                        }
                        sExistingUserName = sExistingUserName.TrimEnd(',');
                        objReaderExistingUserName.Close();
                    }
                    if (iExistingUserCount > 1)
                        m_bMultipleUser = true;
                    sSqlGroup = "SELECT GROUP_NAME FROM ORG_SECURITY WHERE GROUP_ID IN (SELECT GROUP_ID FROM ORG_SECURITY_USER WHERE USER_ID IN (" + sExistingUserId + "))";
                    objReaderExistingGroup = DbFactory.GetDbReader(m_sConnString, sSqlGroup);
                    if (objReaderExistingGroup != null)
                    {
                        while (objReaderExistingGroup.Read())
                        {
                            sExistingGroup = objReaderExistingGroup.GetString("GROUP_NAME");
                            sExistingGroupName = sExistingGroupName + sExistingGroup + ",";
                        }
                        sExistingGroupName = sExistingGroupName.TrimEnd(',');
                        objReaderExistingGroup.Close();
                    }
                    return false;
                }
            }
            catch{}
            finally
            {
                if (objReaderExistingUserName != null)
                    objReaderExistingUserName.Dispose();

                if (objReaderExistingUser != null)
                    objReaderExistingUser.Dispose();
                if (objReaderExistingGroup != null)
                    objReaderExistingGroup.Dispose();
                if (objDbReader != null)
                    objDbReader.Dispose();
            }

            return true;
        }

        private bool CheckAllEntitiesGroup(int p_iGroupId)
        {
            string sSql = string.Empty;
            int iExistingGroupCount = 0;
            sExistingGroupName = string.Empty;
            sSql = "SELECT GROUP_NAME FROM ORG_SECURITY WHERE GROUP_ENTITIES LIKE '<ALL>' AND GROUP_ID != " + p_iGroupId;
            using (DbReader objReader = DbFactory.GetDbReader(m_sConnString,sSql))
            {
                if (objReader != null)
                {
                    while(objReader.Read())
                    {
                        sExistingGroupName = sExistingGroupName + objReader.GetString(0) + ",";
                        iExistingGroupCount = iExistingGroupCount + 1;
                    }
                    sExistingGroupName = sExistingGroupName.TrimEnd(',');
                    if (iExistingGroupCount > 1)
                    {
                        m_bMultipleGroups = true;
                    }
                }
             }
             if (!String.IsNullOrEmpty(sExistingGroupName))
             {
                 return false;
             }
            return true;
        }
        public string FormatBESUserName(int iDSNId, String sMainDSN ,int iGroupID )
        {
            string sMainDbName = "";
            string sSql = "";
           
            string sUserName = "";
            int iDbId = 0;
            int iPos1 = 0;
            int iPos2 = 0;
            DbReader objReader = null;
            try
            {
                if ((m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                {
                    iPos1 = sMainDSN.IndexOf("Database=");
                    iPos2 = sMainDSN.IndexOf("UID=");
                    sMainDbName = sMainDSN.Substring(iPos1 + 9, iPos2 - iPos1 - 10);
                    sSql = "SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='" + sMainDbName+"'";
                }
                else
                {
                    iPos1 = sMainDSN.IndexOf("UID=");
                    iPos2 = sMainDSN.IndexOf("PWD=");
                    sMainDbName = sMainDSN.Substring(iPos1 + 4, iPos2 - iPos1 - 5);
                    sSql = "SELECT USER_ID FROM USER_USERS";
                }

                objReader = DbFactory.GetDbReader(m_sConnString, sSql);
                if (objReader != null)
                {
                    while (objReader.Read())
                    {
                        if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                        {
                            iDbId = objReader.GetInt32("DATABASE_ID");
                        }
                        else
                        {
                            iDbId = objReader.GetInt32("USER_ID");
                        }
                    }
                    objReader.Close();
                }
                sUserName = "BES" + string.Format("{0:0000}", iDbId) + string.Format("{0:0000}", iDSNId) + string.Format("{0:00000}", iGroupID);

            }
            catch { }

            finally
            {
                if (objReader != null)
                    objReader.Dispose();

            }

            return sUserName;
        }



       
        /// <summary>
        /// Pcreated in order to meet R5 needs
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <returns></returns>
        public XmlDocument UpdateGroupDef(XmlDocument p_objXMLDocument)
        {
            #region local variables
            string sSQL = "";
            int iGroupId = 0;
            string sTemp = "";
            int iNum = 0;
            string sBrokers = "";
            string sInsurers = "";
            string sAdjTypes = "";
            string sNoteTypes = string.Empty;
            string sClaimType = string.Empty;
            string sGroupName = "";
            string sEncript1 = "";
            string sEncript2 = "";
            string sEncriptUser = "";
            DbConnection objDbConn = null;
            DbTransaction objTrans = null;         
            DbCommand objCommand = null;           

            LocalCache objLocalCache = null;
            bool bIsTransaction = false;
            string sListText = "";
            string[] arrFields;
            bool bChkDefer = false;      
            StringBuilder sGroupIds = new StringBuilder(); 
            DbReader objDbReader = null; 
            int iSuperGroupId = 0; 
            int iConfRec = 0; 
            List<int> lstGroupIds = new List<int>(); 
            bool bUsersChanged = false;
            List<int> lstExistingUsers = new List<int>();
            List<int> lstUpdatedUsers = new List<int>();
            bool bEntitiessChanged = false;
            #endregion

            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

                iGroupId = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//RowId")).InnerText);
                iConfRec = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText);
                m_sOveridingPassWord = ((XmlElement)p_objXMLDocument.SelectSingleNode("//PassWord")).InnerText;
                m_sOverideFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//OveridePassFlag")).InnerText;
                m_sRestrictDiariesFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//RestrictDiariesFlag")).InnerText;
                if (m_sCheckDefer == "1")
                    bChkDefer = true;
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                {
                    bool bError = CheckAllEntitiesGroup(iGroupId);
                    if (!bError)
                    {
                        if (m_bMultipleGroups)
                        {
                            throw new RMAppException("There are already Groups '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
                        }
                        else
                        {
                            throw new RMAppException("There is already a Group '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
                        }
                    }
                }
                XmlNode objIgnoreDuplicateUser = p_objXMLDocument.SelectSingleNode("//IgnoreDuplicateUser");
                if (objIgnoreDuplicateUser == null)
                {
                    bool bError = CheckDuplicateUser(p_objXMLDocument, iGroupId);
                    if (!bError)
                    {
                        if (m_bMultipleUser == true)
                        {
                            throw new RMAppException("Users  '" + sExistingUserName + "'  Already Exist  in Groups(s)  '" + sExistingGroupName + "'");
                        }
                        else
                            throw new RMAppException("User  '" + sExistingUserName + "'  Already Exists  in Group(s)  '" + sExistingGroupName + "'");
                    }
                }

                sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + iGroupId; 
                using (objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            lstGroupIds.Add(objDbReader.GetInt(0));
                            if (sGroupIds.Length > 0)
                                sGroupIds.Append(", " + objDbReader[0].ToString());
                            else
                                sGroupIds.Append(objDbReader[0].ToString());
                        }
                    }
                }

                if (iConfRec != 0)
                {
                    sSQL = "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
                    using (objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                    {
                        if (objDbReader != null)
                        {
                            while (objDbReader.Read())
                            {
                                lstExistingUsers.Add(objDbReader.GetInt(0)); //Add existing users in list
                            }
                        }
                        if (lstExistingUsers.Count > 0)
                            lstExistingUsers.Sort();
                    }
                    sListText = p_objXMLDocument.SelectSingleNode("//UserListItems").InnerText; //Fetch User Ids which are entered during update
                    if (sListText.Trim() != "")  //Compare existing users with new ones
                    {
                        arrFields = sListText.Split('|');
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            if (i % 2 > 0) //arrFields contains UserName and UserId alternatively. Fetch only UserIds.
                            {
                                lstUpdatedUsers.Add(Conversion.ConvertStrToInteger(arrFields[i]));
                            }
                        }
                        if (lstUpdatedUsers.Count > 0)
                            lstUpdatedUsers.Sort();
                    }

                    if (lstExistingUsers.Count != lstUpdatedUsers.Count)
                    {
                        bUsersChanged = true;
                    }
                    else
                    {
                        if (lstExistingUsers.Count != 0 && lstUpdatedUsers.Count != 0)
                        {
                            for (int i = 0; i < lstExistingUsers.Count; i++)
                            {
                                if (lstExistingUsers[i] != lstUpdatedUsers[i])
                                {
                                    bUsersChanged = true;
                                    break;
                                }
                            }
                        }
                        else
                            bUsersChanged = false;
                    }
                }
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                {
                    sTemp = "<ALL>";
                    m_bIsAllOrgEntities = true;
                }
                else
                {
                    List<int> lstExistingEntities = new List<int>();
                    List<int> lstUpdatedEntities = new List<int>();
                    StringBuilder sExistingEnt = new StringBuilder();
                    sSQL = "SELECT GROUP_ENTITIES FROM ORG_SECURITY WHERE GROUP_ID IN (" + sGroupIds + ")";
                    using (objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                    {
                        if (objDbReader != null)
                        {
                            while (objDbReader.Read())
                            {
                                if (sExistingEnt.Length > 0)
                                    sExistingEnt.Append(", " + objDbReader[0].ToString());
                                else
                                    sExistingEnt.Append(objDbReader[0].ToString());
                            }
                        }
                        
                    }
                    foreach (string sEid in sExistingEnt.ToString().Split(','))
                    {
                        lstExistingEntities.Add(int.Parse(sEid));
                    }
                    if (lstExistingEntities.Count > 0)
                        lstExistingEntities.Sort();
                    sTemp = "";
                    sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    lstUpdatedEntities.Add(iNum);
                                    if (sTemp != "")
                                        sTemp += ",";
                                    sTemp += iNum.ToString();
                                }
                            }
                        }
                        if (lstUpdatedEntities.Count > 0)
                            lstUpdatedEntities.Sort();
                    }
                    if (lstExistingEntities.Count != lstUpdatedEntities.Count)
                    {
                        bEntitiessChanged = true;
                    }
                    else
                    {
                        if (lstExistingEntities.Count != 0 && lstUpdatedEntities.Count != 0)
                        {
                            for (int i = 0; i < lstExistingEntities.Count; i++)
                            {
                                if (lstExistingEntities[i] != lstUpdatedEntities[i])
                                {
                                    bEntitiessChanged = true;
                                    break;
                                }
                            }
                        }
                        else
                            bEntitiessChanged = false;
                    }
                }
                if (iConfRec != 0 && bUsersChanged) //Do this only if users are also updated
                {
                    lstGroupIds.Clear(); //lstGroupIds will be filled with new GroupIds in the later section of code
                    sSQL = "UPDATE GROUP_MAP SET DELETED_FLAG = -1 WHERE SUPER_GROUP_ID = " + iGroupId;
                    m_objDbCommand.CommandText = sSQL;
                    m_objDbCommand.ExecuteNonQuery();
                }

                //GROUP_ID in ORG_SECURITY is  Super Group Id i.e. actual BES Group ID 
                if (iConfRec != 0 && bUsersChanged) //Do this only if users are also updated
                {
                    sSQL = "DELETE FROM ORG_SECURITY WHERE GROUP_ID = " + iGroupId;
                    m_objDbCommand.CommandText = sSQL;
                    m_objDbCommand.ExecuteNonQuery();
                }
                sSQL = "DELETE FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
                m_objDbCommand.CommandText = sSQL;
                m_objDbCommand.ExecuteNonQuery();
                if (iConfRec != 0 && bUsersChanged)  // Regenerate Group_Id only if users are changed and Conf_Flag is ON
                {
                    sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                    using (objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                    {
                        if (objDbReader != null)
                        {
                            if (objDbReader.Read())
                                iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;

                        }
                    }
                }

                objDbConn = DbFactory.GetDbConnection(m_sSecurityDSN);
                objDbConn.Open();
                objCommand = objDbConn.CreateCommand();
                if (bChkDefer)
                {
                    objTrans = objDbConn.BeginTransaction();
                    objCommand.Transaction = objTrans;
                    bIsTransaction = true;
                }
                //GROUP_ID in USER_ORGSEC is  User Level Group Id
                sSQL = "DELETE FROM USER_ORGSEC WHERE GROUP_ID IN (" + sGroupIds + ") AND DSN_ID = " + m_sDSNId;
                objCommand.CommandText = sSQL;
                objCommand.ExecuteNonQuery(); 
               
                //Write entity selection info
                if (bEntitiessChanged) 
                {
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                    {
                        sTemp = "<ALL>";
                        m_bIsAllOrgEntities = true;
                    }
                    else
                    {
                        sTemp = "";
                        sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sBESSynSetting.ToUpper() != "FALSE") //Deb : MITS 29215
                                         EnumDepts(iNum, m_objDbConnection);
                                        if (sTemp != "")
                                            sTemp += ",";
                                        sTemp += iNum.ToString();
                                       
                                    }
                                }
                            }
                        }
                        m_bIsAllOrgEntities = false;
                    }
                }
                //Write out policy brokers & insurers IFF selected and dbms is oracle
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sBrokers != "")
                                            sBrokers += ",";
                                        sBrokers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }

                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optInsurersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//InsurersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sInsurers != "")
                                            sInsurers += ",";
                                        sInsurers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                //Boeing broker Support
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR && g_bBoeingBrokerSupport == true)
                {
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2")
                    {
                        sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                        if (sListText.Trim() != "")
                        {
                            arrFields = sListText.Split('|');
                            if (arrFields.Length > 0)
                            {
                                for (int i = 0; i < arrFields.Length; i++)
                                {
                                    if ((i % 2) > 0)
                                    {
                                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                        if (sBrokers != "")
                                            sBrokers += ",";
                                        sBrokers += iNum.ToString();
                                    }
                                }
                            }
                        }
                    }
                }

                //Write out adjuster text types
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//AdjusterListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sAdjTypes != "")
                                        sAdjTypes += ",";
                                    sAdjTypes += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                        sAdjTypes = "-" + sAdjTypes;
                }
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//NotesListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sNoteTypes != "")
                                        sNoteTypes += ",";
                                    sNoteTypes += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
                        sNoteTypes = "-" + sNoteTypes;
                }

               
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
                {
                    sListText = p_objXMLDocument.SelectSingleNode("//ClaimTypeListItems").InnerText;
                    if (sListText.Trim() != "")
                    {
                        arrFields = sListText.Split('|');
                        if (arrFields.Length > 0)
                        {
                            for (int i = 0; i < arrFields.Length; i++)
                            {
                                if ((i % 2) > 0)
                                {
                                    iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                    if (sClaimType != "")
                                        sClaimType += ",";
                                    sClaimType += iNum.ToString();
                                }
                            }
                        }
                    }
                    if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
                        sClaimType = "-" + sClaimType;
                }

                if (g_bBoeingBrokerSupport)
                {
                    sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;
                    if (iConfRec != 0 && bUsersChanged)  // Group_Id was changed if users are changed and Conf_Flag is ON
                    {
                        
                        sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_ENTITIES,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                                " DELETED_FLAG,GROUP_ENH_NOTES_TYPES ,GROUP_CLAIM_TYPES, RESTRICTDIARIES_FLAG ";
                        if (sBrokers != "")
                            sSQL += ",GROUP_BROKERS";
                        if (sInsurers != "")
                            sSQL += ",GROUP_INSURERS";
                        sSQL += ") VALUES (" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",'" + sTemp + "'," +
                                " 0," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",0," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                        if (sBrokers != "")
                            sSQL += ",'" + sBrokers + "'";
                        if (sInsurers != "")
                            sSQL += ",'" + sInsurers + "'";
                        sSQL += ")";
                    }
                    else
                    {
                    
                        sSQL = "UPDATE ORG_SECURITY SET GROUP_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ", GROUP_DEPT = 0, GROUP_ENTITIES = '" + sTemp + "'";
                        if (sBrokers != "")
                            sSQL += ", GROUP_BROKERS = '" + sBrokers + "'";
                        if (sInsurers != "")
                            sSQL += ", GROUP_INSURERS = '" + sInsurers + "'";
                        sSQL += ", GROUP_ADJ_TEXT_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes);
                        sSQL += ", GROUP_ENH_NOTES_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes);
                        sSQL += ", GROUP_CLAIM_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType);
                        sSQL += ", RESTRICTDIARIES_FLAG = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                        sSQL += " WHERE GROUP_ID = " + iGroupId;
                    }
                }
                else
                {
                    
                    sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;
                    if (iConfRec != 0 && bUsersChanged)  // Group_Id was changed if users are changed and Conf_Flag is ON
                    {
                        sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_ENTITIES,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                                " DELETED_FLAG,GROUP_ENH_NOTES_TYPES ,GROUP_CLAIM_TYPES, RESTRICTDIARIES_FLAG";
                        if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                            sSQL += ",GROUP_BROKERS,GROUP_INSURERS";
                        sSQL += ") VALUES (" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",'" + sTemp + "'," +
                                " 0," + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes) + ",0," + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                        if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                            sSQL += ",'" + sBrokers + "','" + sInsurers + "'";
                        sSQL += ")";
                    }
                    else
                    {
                        
                        sSQL = "UPDATE ORG_SECURITY SET GROUP_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ", GROUP_DEPT = 0, GROUP_ENTITIES = '" + sTemp + "'";
                        
                        if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                        {
                            sSQL += ", GROUP_BROKERS = '" + sBrokers + "'";

                            sSQL += ", GROUP_INSURERS = '" + sInsurers + "'";
                        }
                        
                        sSQL += ", GROUP_ADJ_TEXT_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sAdjTypes);
                        sSQL += ", GROUP_ENH_NOTES_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sNoteTypes);
                        sSQL += ", GROUP_CLAIM_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(sClaimType);
                        sSQL += ", RESTRICTDIARIES_FLAG = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                        sSQL += " WHERE GROUP_ID = " + iGroupId;
                    }
                }
                iSuperGroupId = iGroupId;
                m_objDbCommand.CommandText = sSQL;
                m_objDbCommand.ExecuteNonQuery();

                sListText = p_objXMLDocument.SelectSingleNode("//UserListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    arrFields = sListText.Split('|');
                    if (arrFields.Length > 0)
                    {
                        for (int i = 0; i < arrFields.Length; i++)
                        {
                            if ((i % 2) > 0)
                            {
                                iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                                sSQL = "INSERT INTO ORG_SECURITY_USER (GROUP_ID,USER_ID) VALUES(" + iGroupId + "," + iNum + ")";
                                m_objDbCommand.CommandText = sSQL;
                                m_objDbCommand.ExecuteNonQuery();

                                if (m_bIsAllOrgEntities)
                                {
                                    if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                                    {
                                        sEncript1 = RMCryptography.EncryptString("DBO");
                                        sEncript2 = RMCryptography.EncryptString("DBO");
                                    }
                                    else
                                    {
                                        sEncript1 = RMCryptography.EncryptString(m_sDBOPwd);
                                        sEncript2 = RMCryptography.EncryptString(m_sDBOUserId);
                                    }
                                }
                                else
                                {

                                    sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iGroupId);
                                    sEncript2 = RMCryptography.EncryptString(sEncriptUser);
                                    if ((m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                                       sEncript1 = RMCryptography.EncryptString(BES_COMPLEX_PASSWORD + string.Format("{0:00000}", iGroupId));
                                    else
                                        sEncript1 = sEncript2;
                                }

                                if (m_sOverideFlag == "0" || m_sOverideFlag == "")
                                {
                                    
                                    sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD,PWD_CHANGED_FLAG) VALUES (" + m_sDSNId + "," + iNum + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript2) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",0)";
                                }
                                else
                                {
                                    sEncript1 = RMCryptography.EncryptString(m_sOveridingPassWord);
                                    
                                    sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD,PWD_CHANGED_FLAG) VALUES (" + m_sDSNId + "," + iNum + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript2) + "," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",-1)";
                                }
                                objCommand.CommandText = sSQL;
                                objCommand.ExecuteNonQuery();
                                if(iConfRec != 0 && bUsersChanged)
                                {
                                    sSQL = "INSERT INTO GROUP_MAP (SUPER_GROUP_ID,GROUP_ID,DELETED_FLAG) VALUES(" + iSuperGroupId + "," + iGroupId + ",0)";
                                    m_objDbCommand.CommandText = sSQL;
                                    m_objDbCommand.ExecuteNonQuery();
                                    lstGroupIds.Add(iGroupId);
                                }
                                if(iConfRec != 0)
                                    iGroupId++;
                        }
                    }
                }
                }
                bool bSetUpdatedFlag = false;
                if (iConfRec != 0 && bUsersChanged)
                    bSetUpdatedFlag = true;
                if (bEntitiessChanged) 
                    bSetUpdatedFlag = true;
                if ((m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)) 
                    BuildEntityMap_SQLSybase(iSuperGroupId, sAdjTypes, sBrokers, lstGroupIds, bSetUpdatedFlag, bEntitiessChanged,"UPDATE");
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE) 
                    BuildEntityMap_Oracle(iSuperGroupId, sBrokers, sInsurers, sAdjTypes, lstGroupIds, bSetUpdatedFlag, bEntitiessChanged,"UPDATE");
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_DB2) 
                    BuildEntityMap_DB2(iSuperGroupId, sBrokers, sInsurers, sAdjTypes, lstGroupIds, bEntitiessChanged,"UPDATE");

                arDeptList = null;

                if (bChkDefer)
                {
                    objTrans.Commit();

                    if (m_objAdminDbCommand != m_objDbCommand)
                    {
                        m_objDbTrans.Commit();
                        m_objAdminDbTrans.Commit();
                    }
                    else
                        m_objDbTrans.Commit();
                }

                if (objDbConn != null)
                    objDbConn.Close();

                return p_objXMLDocument;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                m_objDbTrans.Rollback();
                m_objDbConnection.Close();
                if (bIsTransaction)
                objTrans.Rollback();
                objDbConn.Close();
                m_objAdminDbTrans.Rollback();
                m_objAdminDbConnection.Close();
                throw new RMAppException(Globalization.GetString("ORGSEC.UpdateGroupDef.Error",m_iClientId), p_objExp);
            }
            finally
            {
                objCommand = null;
                if (objLocalCache != null)
                    objLocalCache.Dispose();
                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();

                if (objDbConn != null)
                    objDbConn.Dispose();
                if (objAdminDbConnection != null)
                    objAdminDbConnection.Dispose();
                if (m_objAdminDbCommand != null)
                    m_objAdminDbCommand = null;
                if (m_objDbCommand != null)
                    m_objDbCommand = null;
                if (m_objDbTrans != null)
                    m_objDbTrans.Dispose();
                if (m_objAdminDbTrans != null)
                    m_objAdminDbTrans.Dispose();
                if (objDbReader != null)  
                    objDbReader.Dispose();
            }
        }
		
		/// <summary>
		/// Deletes the Group defination
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group to be deleted</param>
		/// <returns>True for success & False for failure</returns>
		public bool DeleteGroupDef(int p_iGroupId)
		{
			DbConnection objDbConn = null;
            DbReader objReader = null;  
            StringBuilder sGroupIds = new StringBuilder();  
			try
			{
                RunSql("UPDATE GROUP_MAP SET DELETED_FLAG=-1 WHERE SUPER_GROUP_ID = " + p_iGroupId, m_objDbConnection);
                using (objReader = DbFactory.GetDbReader(m_sConnString, "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + p_iGroupId))
                {
                    if (objReader != null)
                    {
                        while (objReader.Read())
                        {
                            if (sGroupIds.Length > 0)
                                sGroupIds.Append(",");
                            sGroupIds.Append(objReader[0].ToString());
                        }
                    }
                }
                RunSql("DELETE FROM ORG_SECURITY WHERE GROUP_ID = " + p_iGroupId, m_objDbConnection);
                RunSql("DELETE FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")", m_objDbConnection);

				objDbConn = DbFactory.GetDbConnection(m_sSecurityDSN);
				objDbConn.Open();
                RunSql("DELETE FROM USER_ORGSEC WHERE GROUP_ID IN (" + sGroupIds + ") AND DSN_ID = " + m_sDSNId, objDbConn);
				if(objDbConn != null)
					objDbConn.Close();

				if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
                    DropBESGroup_SQLServer(p_iGroupId,sGroupIds); 
				else if(m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                    DropBESGroup_Oracle(p_iGroupId,sGroupIds); 
				else if(m_stDataBaseType == eDatabaseType.DBMS_IS_DB2)
					DropBESGroup_DB2(p_iGroupId);
				
				return true;
			}
			catch(Exception p_objExp)
			{
				throw new RMAppException(Globalization.GetString("ORGSEC.DeleteGroupDef.Error",m_iClientId),p_objExp);   
			}
			finally
			{
				if(m_objDbConnection != null)
					m_objDbConnection.Dispose();

				if(objDbConn != null)
					objDbConn.Dispose();
                if (objReader != null)
                    objReader.Dispose();
 			}
		}

		/// <summary>
		/// Disable the Entity Security setup
		/// </summary>
		/// <returns>True for success & False for failure</returns>
		public bool DisableOrgSec(XmlDocument p_objXMLDocument)
		{
			string sSQL = "";
			DbReader objDbReader = null;
			DbConnection objDbConn = null;
			try
			{
				if(((XmlElement)p_objXMLDocument.SelectSingleNode("//Document/DisableBESFlag")).InnerText == "1")
				{
					RunSql("DELETE FROM ENTITY_MAP_USER",m_objDbConnection);
					RunSql("DELETE FROM ENTITY_MAP",m_objDbConnection);
					RunSql("DELETE FROM ORG_SECURITY_USER",m_objDbConnection);
                    RunSql("DELETE FROM ORG_SECURITY", m_objDbConnection);
                    RunSql("UPDATE GROUP_MAP SET DELETED_FLAG = -1",m_objDbConnection);
                    sSQL = "SELECT COUNT(*) FROM CONF_EVENT_PERM";
                    if (m_objDbConnection.ExecuteScalar(sSQL).ToString() != "0")
                    {
                        RunSql("DELETE FROM CONF_EVENT_PERM", m_objDbConnection);
                        RunSql("UPDATE EVENT SET CONF_FLAG = 0 , CONF_EVENT_ID = 0 WHERE CONF_FLAG = -1",m_objDbConnection);
                        RunSql("UPDATE CLAIM SET CONF_FLAG = 0 WHERE CONF_FLAG = -1", m_objDbConnection);
                        RunSql("UPDATE PERSON_INVOLVED SET CONF_FLAG = 0 WHERE CONF_FLAG = -1", m_objDbConnection);
                    }
                    
				}
					
				objDbConn = DbFactory.GetDbConnection(m_sSecurityDSN);
				objDbConn.Open();
				
                sSQL = "UPDATE DATA_SOURCE_TABLE SET ORGSEC_FLAG = 0 ,CONF_FLAG = 0, DEF_BES_FLAG = 0 WHERE DSNID = " + m_sDSNId;
				RunSql(sSQL,objDbConn);

                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//Document/DisableBESFlag")).InnerText == "1")
                {
                    sSQL = "DELETE FROM USER_ORGSEC WHERE DSN_ID=" + m_sDSNId;
                    RunSql(sSQL, objDbConn);
                }

				if(objDbConn != null) 
					objDbConn.Close();
			
				return true;
			}
			catch(Exception p_objExp)
			{			
				throw new RMAppException(Globalization.GetString("ORGSEC.DisableOrgSec.Error",m_iClientId),p_objExp);   
			}
			finally
			{
				if(m_objDbConnection != null)
					m_objDbConnection.Dispose();
                if(objDbReader!=null)
                {
                    objDbReader.Close();
                    objDbReader.Dispose();
                }

				if(objDbConn != null)
					objDbConn.Dispose(); 
			}
		}

		/// <summary>
		/// Prints the Entity Security setup
		/// </summary>
		/// <returns>True for success & False for failure</returns>
		public MemoryStream PrintOrgSec()
        {
            #region local variables
            PrintWrapper objPrintWrapper = null;
			LocalCache objLocalCache = null;
			MemoryStream objMemoryStream = null;
			string sTitle = "";
			string sSQL = "";
			DbReader objDbReader = null;
			DbReader objTempDbReader = null;
			bool bFirst = false;
			string sGroupName = "";
			int iPos = 0;
			string sTemp = "";
			string sAbbr="";
			string sLname="";
			string sCompanyName = "";
			string sPath="";
			float dBorderWidth = 0;
			float dMarginWidth = 0;
			float dPageWidth = 0;
			float dPageHeight = 0;
			float dClientWidth = 0;
			float dClientHeight = 0;
			string sDate = "";
			string sFooterText = "";
			float dBodyHeight = 0;
            string m_sGroupUser = "";
            #endregion

            try
			{
                RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                sPath = objRMConfig.TempPath;
                sPath = sPath + Path.GetFileName(Path.GetTempFileName()).Replace(".tmp", ".pdf");

                using (FileStream objFileStream = new FileStream(sPath, FileMode.Create))
                {
                    objPrintWrapper = new PrintWrapper(m_iClientId, objRMConfig.UserDataPath);
                    objPrintWrapper.StartDoc(false);
                    objPrintWrapper.SetFontGlyphFactor(1.2f);
                
                    objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                    sDate = DateTime.Now.ToShortDateString();
                    sCompanyName = UTILITY.GetClientInfo(m_sConnString, m_iClientId, configKeys, connectionStrings);
                    iPos = sCompanyName.IndexOf("\\r");
                    if (iPos != -1)
                        sCompanyName = sCompanyName.Substring(0, iPos);
                    else
                        sCompanyName = "";

                    //PrintBorder
                    dBorderWidth = 0;
                    dMarginWidth = 4;
                    dPageWidth = objPrintWrapper.PageWidth - 2 * (dBorderWidth + dMarginWidth);
                    dPageHeight = objPrintWrapper.PageHeight - 2 * (dBorderWidth + dMarginWidth);
                    dClientWidth = objPrintWrapper.PageWidth - 2 * dMarginWidth;
                    dClientHeight = objPrintWrapper.PageHeight - 2 * (dMarginWidth + 50);

                    objPrintWrapper.SetFont("Arial", 10);
                    objPrintWrapper.SetFontBold(true);
                    objPrintWrapper.DrawRectangle(dMarginWidth, dMarginWidth, dPageWidth, dPageHeight);

                    //print header
                    objPrintWrapper.PrintLine(dMarginWidth, dMarginWidth + 25, dPageWidth + dMarginWidth, dMarginWidth + 25);
                    objPrintWrapper.FillRect(dMarginWidth + 0.5, dMarginWidth + 0.5, dPageWidth - 1, 25 - 1);

                    objPrintWrapper.CurrentX = dMarginWidth + objPrintWrapper.GetTextWidth(" ");
                    objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                    objPrintWrapper.PrintText(sCompanyName, true);

                    objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sDate + "W");
                    objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                    objPrintWrapper.PrintText(sDate, true);

                    //print footer
                    objPrintWrapper.PrintLine(dMarginWidth, dPageHeight - dMarginWidth - 25, dPageWidth + dMarginWidth, dPageHeight - dMarginWidth - 25);
                    objPrintWrapper.FillRect(dMarginWidth + 0.5, dPageHeight - dMarginWidth - 25 + 0.5, dPageWidth - 1, 25 + (dMarginWidth * 2) - 2);
                    sFooterText = string.Format("{0} - {1}  ", Globalization.GetString("ORGSEC.PrintOrgSec.ConfidentialData", m_iClientId), m_MessageSettings["DEF_RMCAPTION"]);
                    objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sFooterText) - 1;
                    objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                    objPrintWrapper.SetFontItalic(true);
                    objPrintWrapper.PrintText(sFooterText, true);
                    objPrintWrapper.SetFontItalic(false);
                    sFooterText = Globalization.GetString("ORGSEC.PrintOrgSec.PageX", m_iClientId) + " " + objPrintWrapper.PageNumber;
                    objPrintWrapper.CurrentX = (dPageWidth - objPrintWrapper.GetTextWidth(sFooterText)) / 2;
                    objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                    objPrintWrapper.SetFontBold(true);
                    objPrintWrapper.PrintText(sFooterText, true);
                    objPrintWrapper.SetFontBold(false);

                    dBodyHeight = dClientHeight - 2 * 25;
                    objPrintWrapper.PageLimit = dBodyHeight;

                    //Print Body
                    sTitle = "Entity Security Setup";

                    objPrintWrapper.SetFont("Arial", 7);
                    objPrintWrapper.CurrentY = dMarginWidth + 25 + objPrintWrapper.GetTextHeight();
                    objPrintWrapper.CurrentX = (objPrintWrapper.PageWidth - objPrintWrapper.GetTextWidth(sTitle)) / 2;


                    objPrintWrapper.SetFontBold(true);
                    objPrintWrapper.PrintText(sTitle, false);
                    objPrintWrapper.SetFontBold(false);

                    objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();

                    sSQL = "SELECT * FROM ORG_SECURITY";
                    objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                    if (objDbReader != null)
                    {
                        while (objDbReader.Read())
                        {
                            if (objPrintWrapper.CurrentY > dBodyHeight)
                            {
                                objPrintWrapper.NewPage();
                                objPrintWrapper.SetFont("Arial", 10);
                                objPrintWrapper.SetFontBold(true);
                                objPrintWrapper.DrawRectangle(dMarginWidth, dMarginWidth, dPageWidth, dPageHeight);

                                //print header
                                objPrintWrapper.PrintLine(dMarginWidth, dMarginWidth + 25, dPageWidth + dMarginWidth, dMarginWidth + 25);
                                objPrintWrapper.FillRect(dMarginWidth + 0.5, dMarginWidth + 0.5, dPageWidth - 1, 25 - 1);

                                objPrintWrapper.CurrentX = dMarginWidth + objPrintWrapper.GetTextWidth(" ");
                                objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                                objPrintWrapper.PrintText(sCompanyName, true);

                                objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sDate + "W");
                                objPrintWrapper.CurrentY = (25 - objPrintWrapper.GetTextHeight()) / 2 + dMarginWidth;
                                objPrintWrapper.PrintText(sDate, true);

                                //print footer
                                objPrintWrapper.PrintLine(dMarginWidth, dPageHeight - dMarginWidth - 25, dPageWidth + dMarginWidth, dPageHeight - dMarginWidth - 25);
                                objPrintWrapper.FillRect(dMarginWidth + 0.5, dPageHeight - dMarginWidth - 25 + 0.5, dPageWidth - 1, 25 + (dMarginWidth * 2) - 2);
                                sFooterText = string.Format("{0} - {1}  ", Globalization.GetString("ORGSEC.PrintOrgSec.ConfidentialData", m_iClientId), m_MessageSettings["DEF_RMCAPTION"]);
                                objPrintWrapper.CurrentX = dClientWidth - objPrintWrapper.GetTextWidth(sFooterText) - 1;
                                objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                                objPrintWrapper.SetFontItalic(true);
                                objPrintWrapper.PrintText(sFooterText, true);
                                objPrintWrapper.SetFontItalic(false);
                                sFooterText = Globalization.GetString("ORGSEC.PrintOrgSec.PageX", m_iClientId) + " " + objPrintWrapper.PageNumber;
                                objPrintWrapper.CurrentX = (dPageWidth - objPrintWrapper.GetTextWidth(sFooterText)) / 2;
                                objPrintWrapper.CurrentY = (dPageHeight - 25) + objPrintWrapper.GetTextWidth("W");
                                objPrintWrapper.SetFontBold(true);
                                objPrintWrapper.PrintText(sFooterText, true);
                                objPrintWrapper.SetFontBold(false);
                                objPrintWrapper.SetFont("Arial", 7);

                                objPrintWrapper.CurrentY = dMarginWidth + 25;
                            }
                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                            objPrintWrapper.CurrentX = 15;

                            objPrintWrapper.SetFontBold(true);
                            objPrintWrapper.PrintText("Group Name : ", true);
                            objPrintWrapper.SetFontBold(false);
                            objPrintWrapper.PrintText(objDbReader["GROUP_NAME"].ToString(), false);

                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                            objPrintWrapper.CurrentX = 15;
                            objPrintWrapper.SetFontBold(true);
                            objPrintWrapper.PrintText("Group Entities : ", true);
                            objPrintWrapper.SetFontBold(false);

                            sGroupName = objDbReader["GROUP_ENTITIES"].ToString();
                            bFirst = true;
                            while (sGroupName != "")
                            {
                                iPos = sGroupName.IndexOf(",");
                                if (iPos == -1)
                                    sTemp = sGroupName;
                                else
                                    sTemp = sGroupName.Substring(0, iPos);
                                objLocalCache.GetOrgInfo(Conversion.ConvertStrToInteger(sTemp), ref sAbbr, ref sLname);
                                sTemp = sLname;
                                if (sTemp != "")
                                {
                                    if (objPrintWrapper.GetTextWidth(sTemp) > (dPageWidth - objPrintWrapper.CurrentX))
                                    {
                                        objPrintWrapper.PrintText(",", true);
                                        objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                                        objPrintWrapper.CurrentX = 15;
                                        bFirst = true;
                                    }
                                    if (!bFirst)
                                    {
                                        objPrintWrapper.PrintText(",", true);
                                    }
                                    objPrintWrapper.PrintText(sTemp, true);
                                    bFirst = false;
                                }
                                if (iPos == -1)
                                    sGroupName = "";
                                else
                                    sGroupName = sGroupName.Substring(iPos + 1);
                            }

                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                            objPrintWrapper.CurrentX = 15;
                            objPrintWrapper.SetFontBold(true);
                            objPrintWrapper.PrintText("Group Users : ", true);
                            objPrintWrapper.SetFontBold(false);

                            sSQL = "SELECT ORG_SECURITY_USER.* FROM ORG_SECURITY_USER INNER JOIN GROUP_MAP ON " +
                                    " ORG_SECURITY_USER.GROUP_ID = GROUP_MAP.GROUP_ID WHERE GROUP_MAP.SUPER_GROUP_ID = " + objDbReader["GROUP_ID"].ToString();
                            objTempDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                            bFirst = true;
                            if (objTempDbReader != null)
                            {
                                while (objTempDbReader.Read())
                                {
                                    UTILITY.GetUser(Conversion.ConvertStrToInteger(objTempDbReader["USER_ID"].ToString()), m_sDSNId, m_sSecurityDSN, m_iClientId, ref m_sGroupUser);
                                    if (m_sGroupUser != "")
                                    {
                                        if (objPrintWrapper.CurrentX + objPrintWrapper.GetTextWidth(m_sGroupUser) >= objPrintWrapper.PageWidth - 10)
                                        {
                                            objPrintWrapper.PrintText(",", true);
                                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                                            objPrintWrapper.CurrentX = 15;
                                            bFirst = true;
                                        }
                                        if (!bFirst)
                                            objPrintWrapper.PrintText(", ", true);
                                        objPrintWrapper.PrintText(m_sGroupUser, true);
                                        bFirst = false;
                                    }
                                }
                                objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight() + 10;
                                objPrintWrapper.PrintLine(dMarginWidth, objPrintWrapper.CurrentY, dPageWidth + dMarginWidth, objPrintWrapper.CurrentY);

                                if (objTempDbReader != null)
                                    objTempDbReader.Close();
                            }
                        }
                        if (objDbReader != null)
                            objDbReader.Close();
                    }

                    objPrintWrapper.EndDoc();
                    objPrintWrapper.Save(objFileStream);

                    objMemoryStream = new MemoryStream();
                    objMemoryStream.SetLength(objFileStream.Length);
                    objFileStream.Read(objMemoryStream.GetBuffer(), 0, (int)objFileStream.Length);
                }
                File.Delete(sPath);
                return objMemoryStream;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ORGSEC.PrintOrgSec.Error", m_iClientId), p_objExp);
			}
		}

        /// <summary>
        /// Checks whether setup is running for first time or not
        /// </summary>
        /// <returns>True if setup is for first time else False</returns>
        public bool IsOrgSetFirstTime()
		{
			DbReader objDbReader = null;
			string sSQL = "";
			bool bIsFirst = false;

			try
			{
                sSQL = "SELECT * FROM DATA_SOURCE_TABLE WHERE DSNID = " + m_sDSNId + " AND  DEF_BES_FLAG <> 0 AND  DEF_BES_FLAG IS NOT NULL";
               
				objDbReader = DbFactory.GetDbReader(m_sSecurityDSN,sSQL);
				if(objDbReader != null)
				{
					if(objDbReader.Read())
						bIsFirst = false;
					else
						bIsFirst = true;

                    if (objDbReader != null)
                        objDbReader.Close();
				}
	
				return bIsFirst;
			}
			catch(Exception p_objExp)
			{
                throw new RMAppException(Globalization.GetString("ORGSEC.IsOrgSetFirstTime.Error", m_iClientId), p_objExp);   
			}
		}
        public int IsConfRecActivate()
        {
            DbReader objDbReader = null;
            string sSQL = "";
            int iConfRec = 0;
            try
            {
                sSQL = "SELECT CONF_FLAG FROM DATA_SOURCE_TABLE WHERE DSNID = " + m_sDSNId + " AND CONF_FLAG <> 0 AND CONF_FLAG IS NOT NULL";
                objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL);
                if (objDbReader != null)
                {
                    if (objDbReader.Read())
                        iConfRec = objDbReader.GetInt32("CONF_FLAG");

                    objDbReader.Close();
                }

                return iConfRec;
            }
            catch (RMAppException p_objRMExp)
            {
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.IsConfRecActivate.Error", m_iClientId), p_objExp);
            }
        }

		/// <summary>
		/// Checks the User for database access permissions. For SQL Server it 
		/// checks for dbo rola and for Oracle it checks for DBA role 
		/// </summary>
		/// <returns>True if User is dbo/DBA else otherwise</returns>
		private bool LoginAdmin(XmlDocument p_objXMLDocument)
		{
			DbReader objDbReader = null;
            string sSQL = string.Empty;
            string sOraBESRole = string.Empty;
            XmlDocument objXml = null;               
            XmlNode objViewEnhanceBES = null; 
            DbReader objRdr = null;                   
            string strDbConnString = string.Empty;
            const string DB_OWNER_ROLE = "db_owner";

            try
            {
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
                {
                    if (string.IsNullOrEmpty(m_sAdminConnString))
                    {
                        m_sConnString = m_sConnString + "pooling=False;";
                        strDbConnString = m_sConnString;
                    }
                    else
                    {
                        m_sAdminConnString = m_sAdminConnString + "pooling=False;";
                        strDbConnString = m_sAdminConnString;
                    }
                    if (UTILITY.IsSQLRoleMember(strDbConnString, DB_OWNER_ROLE))
                    {
                        m_bIsAdmin = true;
                        if (!string.IsNullOrEmpty(m_sAdminConnString))
                        {
                            UTILITY.GetUIdPwdFromConString(m_sAdminConnString, ref m_sDBOUserId, ref m_sDBOPwd);
                            m_sConnString = m_sAdminConnString;
                            if (m_objDbConnection.State == ConnectionState.Open)
                            {
                                m_objDbConnection.Close();
                                m_objDbConnection.ConnectionString = m_sAdminConnString;
                                m_objDbConnection.Open();
                            }
                        }
                    }
                    else
                    {
                        m_bIsAdmin = false;
                    }
                }
                else if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    if (bIsOrgSecEnabled && !bIsOrgSecAdmin)
                        throw new RMAppException(Globalization.GetString("ORGSEC.LoginAdmin.AccessError", m_iClientId));

                    sSQL = "SELECT USERNAME,GRANTED_ROLE FROM USER_ROLE_PRIVS WHERE GRANTED_ROLE = 'DBA'";
                    if (m_sAdminConnString != "")
                        objDbReader = DbFactory.GetDbReader(m_sAdminConnString, sSQL);
                    else
                        objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                    if (objDbReader != null)
                    {
                        if (objDbReader.Read())
                        {
                            if (objDbReader["USERNAME"].ToString().Trim().Length > 0)
                            {
                                UTILITY.GetUIdPwdFromConString(m_sConnString, ref m_sDBOUserId, ref m_sDBOPwd);
                                if (m_sAdminConnString == "")
                                {
                                    m_sAdminConnString = m_sConnString;
                                }
                                m_bIsAdmin = true;
                                m_objAdminDbConnection = DbFactory.GetDbConnection(m_sAdminConnString);
                                m_objAdminDbConnection.Open();
                            }
                        }
                        else
                            m_bIsAdmin = false;
                        if(objDbReader!= null)
                            objDbReader.Close(); 
                    }

                    objXml = new XmlDocument();
                    string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                    if (!string.IsNullOrEmpty(strContent))
                    {
                        objXml.LoadXml(strContent);
                        objViewEnhanceBES = objXml.SelectSingleNode("//SpecialSettings/EnhanceBES");
                        if (objViewEnhanceBES != null)
                        {
                            if (objViewEnhanceBES.InnerText == "-1")
                            {
                                if (p_objXMLDocument.SelectSingleNode("//OracleRole") != null)
                                {
                                    sOraBESRole = ((XmlElement)p_objXMLDocument.SelectSingleNode("//OracleRole")).InnerText.Trim(); ;
                                    if (sOraBESRole != "")
                                    {
                                        sSQL = "SELECT distinct(GRANTED_ROLE) FROM DBA_ROLE_PRIVS WHERE GRANTED_ROLE = '" + sOraBESRole.ToUpper() + "'";
                                        if (m_sAdminConnString != "")
                                            objDbReader = DbFactory.GetDbReader(m_sAdminConnString, sSQL);
                                        else
                                            objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL);
                                        if (objDbReader != null)
                                        {
                                            if (!objDbReader.Read())
                                            {
                                                m_bIsAdmin = false;
                                                throw new RMAppException(Globalization.GetString("ORGSEC.LoginAdmin.NoOracleRole", m_iClientId));
                                            }
                                        }
                                    }
                                    else if (sOraBESRole == "" && m_bIsAdmin == true)
                                    {
                                        m_bIsAdmin = false;
                                        m_bShowOnlyRole = true;
                                    }
                                }
                            }
                        }
                    }
                }

                if (objDbReader != null)
                    objDbReader.Close();

                return m_bIsAdmin;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.LoginAdmin.Error", m_iClientId) + " " + p_objExp.Message, p_objExp);
            }
            finally
            {
                if(objDbReader!=null)
                    objDbReader.Dispose();
                if (objRdr != null)
                    objRdr.Dispose();
            }
		}

		/// <summary>
		/// Update Security fields of base tables with dept. codes
		/// </summary>
		private bool BulkUpdateSecDepts()
		{
			string sSQL = "";
			DbReader objDbReader = null;

			int iMinId = 0;
			int iMaxId = 0;
			int iLoopCount = 0;

			sSQL = "SELECT MIN(EVENT_ID),MAX(EVENT_ID) FROM EVENT";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				sSQL = "UPDATE EVENT SET SEC_DEPT_EID = DEPT_EID WHERE EVENT_ID BETWEEN " + iLoopCount  + " AND " + (iLoopCount + 4999);
				RunSql(sSQL, m_objDbConnection);  
			}

			sSQL = "SELECT MIN(PI_ROW_ID),MAX(PI_ROW_ID) FROM PERSON_INVOLVED";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
					sSQL = "UPDATE PERSON_INVOLVED SET PERSON_INVOLVED.SEC_DEPT_EID = EVENT.DEPT_EID FROM " + 
						"PERSON_INVOLVED,EVENT WHERE PI_ROW_ID BETWEEN " + iLoopCount + " AND " + 
						(iLoopCount + 4999) + " AND EVENT.EVENT_ID = PERSON_INVOLVED.EVENT_ID";
				else
					sSQL = "UPDATE PERSON_INVOLVED SET SEC_DEPT_EID = (SELECT DEPT_EID FROM EVENT WHERE EVENT.EVENT_ID " + 
						"= PERSON_INVOLVED.EVENT_ID) WHERE PI_ROW_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
					
				RunSql(sSQL, m_objDbConnection);  
			}
				
			sSQL = "SELECT MIN(ENTITY_ID),MAX(ENTITY_ID) FROM ENTITY";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				sSQL = "UPDATE ENTITY SET SEC_DEPT_EID = 0 WHERE ENTITY_ID BETWEEN " + iLoopCount  + " AND " + (iLoopCount + 4999);
				RunSql(sSQL, m_objDbConnection);  
			}

			for(iLoopCount = 1005; iLoopCount <= 1012; iLoopCount++)
			{
				sSQL = "UPDATE ENTITY SET SEC_DEPT_EID = ENTITY_ID WHERE ENTITY_TABLE_ID = " + iLoopCount;
				RunSql(sSQL, m_objDbConnection);  
			}

			sSQL = "SELECT MIN(EMPLOYEE_EID),MAX(EMPLOYEE_EID) FROM EMPLOYEE";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				sSQL = "UPDATE EMPLOYEE SET SEC_DEPT_EID = DEPT_ASSIGNED_EID WHERE EMPLOYEE_EID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
				RunSql(sSQL, m_objDbConnection);  
			}
			
			sSQL = "SELECT MIN(CLAIM_ID),MAX(CLAIM_ID) FROM CLAIM";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
					sSQL = "UPDATE CLAIM SET CLAIM.SEC_DEPT_EID = EVENT.DEPT_EID FROM CLAIM,EVENT WHERE " + 
						"CLAIM_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999) + " AND EVENT.EVENT_ID = CLAIM.EVENT_ID";
				else
					sSQL = "UPDATE CLAIM SET SEC_DEPT_EID = (SELECT DEPT_EID FROM EVENT WHERE EVENT.EVENT_ID =" + 
						" CLAIM.EVENT_ID) WHERE CLAIM_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
					
				RunSql(sSQL, m_objDbConnection);  
			}
				
			sSQL = "SELECT MIN(CLAIMANT_ROW_ID),MAX(CLAIMANT_ROW_ID) FROM CLAIMANT";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
					sSQL = "UPDATE CLAIMANT SET CLAIMANT.SEC_DEPT_EID = CLAIM.SEC_DEPT_EID FROM CLAIMANT,CLAIM WHERE " + 
						"CLAIMANT_ROW_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999) + " AND CLAIMANT.CLAIM_ID = CLAIM.CLAIM_ID";
				else
					sSQL = "UPDATE CLAIMANT SET SEC_DEPT_EID = (SELECT SEC_DEPT_EID FROM CLAIM WHERE CLAIM.CLAIM_ID = " + 
						"CLAIMANT.CLAIM_ID) WHERE CLAIMANT_ROW_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
					
				RunSql(sSQL, m_objDbConnection);  
			}

			sSQL = "SELECT MIN(TRANS_ID),MAX(TRANS_ID) FROM FUNDS";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
					sSQL = "UPDATE FUNDS SET FUNDS.SEC_DEPT_EID = CLAIM.SEC_DEPT_EID FROM FUNDS,CLAIM WHERE FUNDS.CLAIM_ID " + 
						"= CLAIM.CLAIM_ID AND FUNDS.TRANS_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
				else
					sSQL = "UPDATE FUNDS SET SEC_DEPT_EID = (SELECT SEC_DEPT_EID FROM CLAIM WHERE CLAIM.CLAIM_ID = " + 
						"FUNDS.CLAIM_ID) WHERE TRANS_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
					
				RunSql(sSQL, m_objDbConnection);  
			}

			sSQL = "SELECT MIN(RC_ROW_ID),MAX(RC_ROW_ID) FROM RESERVE_CURRENT";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				sSQL = "UPDATE RESERVE_CURRENT SET SEC_DEPT_EID = (SELECT SEC_DEPT_EID FROM CLAIM WHERE CLAIM.CLAIM_ID = RESERVE_CURRENT.CLAIM_ID) WHERE RC_ROW_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
				RunSql(sSQL, m_objDbConnection);  
			}

			sSQL = "SELECT MIN(RSV_ROW_ID),MAX(RSV_ROW_ID) FROM RESERVE_HISTORY";
			objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
			if(objDbReader != null)
			{
				if(objDbReader.Read())
				{
					if(objDbReader[0] != null)
						iMinId = Conversion.ConvertStrToInteger(objDbReader[0].ToString());

					if(objDbReader[1] != null)
						iMaxId = Conversion.ConvertStrToInteger(objDbReader[1].ToString());
				}
				if(objDbReader != null)
					objDbReader.Close();
			}
			for(iLoopCount = iMinId; iLoopCount <= iMaxId; iLoopCount = iLoopCount + 5000)
			{
				sSQL = "UPDATE RESERVE_HISTORY SET SEC_DEPT_EID = (SELECT SEC_DEPT_EID FROM CLAIM WHERE CLAIM.CLAIM_ID = " + 
					"RESERVE_HISTORY.CLAIM_ID) WHERE RSV_ROW_ID BETWEEN " + iLoopCount + " AND " + (iLoopCount + 4999);
				RunSql(sSQL, m_objDbConnection);  
			}

			return true;
		}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_sScriptFilePath"></param>
        /// <param name="p_bIgnoreErrors"></param>
        /// <returns></returns>
		private bool ExcecuteScript(string p_sScriptFilePath, bool p_bIgnoreErrors)
		{
			string sContent;
			bool bIsProceed = false;
			string sSQL = "";

			System.IO.StreamReader objReader = System.IO.File.OpenText(p_sScriptFilePath);
			while(true)
			{
				if( (sContent = objReader.ReadLine()) != null)
				{
					if(sContent.Trim() != "")
					{
						bIsProceed = true;

						if(sContent.ToUpper().Trim() != "GO" && sContent.ToUpper().Trim() != "/")
						{
							bIsProceed = false;
								
							sSQL += " " + sContent; 
						}

						if(bIsProceed)
						{
							if(!p_bIgnoreErrors)
								RunSql(sSQL, m_objDbConnection);
							else
							{
								try
								{
									RunSql(sSQL, m_objDbConnection);

								}
								catch(Exception)
								{
								}
							}
							sSQL = "";
						}
					}
				}
				else
					break;
			}
				
			objReader.Close();
			return true;
		}

		/// <summary>
		/// Deletes the Group defination information for SQL SERVER & SYBASE
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group whose info to be deleted</param>
		//private void DropBESGroup_SQLServer(int p_iGroupId)
        private void DropBESGroup_SQLServer(int p_iGroupId, StringBuilder p_sGroupIds)
		{
			string sGroupId = "";
			sGroupId = string.Format("{0:00000}",p_iGroupId);
			RunSql("DELETE FROM ENTITY_MAP WHERE GROUP_ID = " + sGroupId,m_objDbConnection);
            RunSql("DELETE FROM ENTITY_MAP_USER WHERE GROUP_ID IN (" + p_sGroupIds + ")", m_objDbConnection);


		}

		/// <summary>
		/// Deletes the Group defination information for ORACLE
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group whose info to be deleted</param>
        // private void DropBESGroup_Oracle(int p_iGroupId)
        private void DropBESGroup_Oracle(int p_iGroupId, StringBuilder p_sGroupIds)
        {
            string sGroupId = "";

            sGroupId = string.Format("{0:00000}", p_iGroupId);
            if (objAdminDbConnection.ConnectionString != m_objDbConnection.ConnectionString)
            {
                m_objAdminDbCommand = objAdminDbConnection.CreateCommand();
                if (m_sCheckDefer == "1")
                {
                    m_objAdminDbTrans = objAdminDbConnection.BeginTransaction();
                    m_objAdminDbCommand.Transaction = m_objAdminDbTrans;
                }
            }
            else
                m_objAdminDbCommand = m_objDbCommand;

            if (m_sCheckDefer != "1")
            {
                m_objDbCommand.CommandText = "DELETE FROM ENTITY_MAP WHERE GROUP_ID = " + sGroupId;
                m_objDbCommand.ExecuteNonQuery();
            }
            m_objDbCommand.CommandText = "DELETE FROM ENTITY_MAP_USER WHERE GROUP_ID IN (" + p_sGroupIds + ")";
              m_objDbCommand.ExecuteNonQuery();

        }

		/// <summary>
		/// Deletes the Group defination information for DB2
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group whose info to be deleted</param>
		private void DropBESGroup_DB2(int p_iGroupId)
		{
			string sGroupId = "";

			sGroupId = string.Format("{0:00000}",p_iGroupId);

			RunSql("DELETE FROM ENTITY_MAP WHERE GROUP_ID = " + sGroupId,m_objDbConnection);
			RunSql("DELETE FROM ENTITY_MAP_USER WHERE GROUP_ID = " + sGroupId,m_objDbConnection);

			DropView("DROP VIEW sg" + sGroupId + ".CLAIM",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".CLAIMANT",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".EMPLOYEE",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".ENTITY",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".EVENT",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".FUNDS",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".PERSON_INVOLVED",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".RESERVE_CURRENT",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".RESERVE_HISTORY",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".FINANCIAL_HIST",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".POLICY",m_objDbConnection);
			DropView("DROP ALIAS sg" + sGroupId + ".POLICY",m_objDbConnection);
			DropView("DROP ALIAS sg" + sGroupId + ".ADJUST_DATED_TEXT",m_objDbConnection);
			DropView("DROP VIEW sg" + sGroupId + ".ADJUST_DATED_TEXT",m_objDbConnection);
		}

		/// <summary>
		/// BuildEntityMap for SQL Server or Sybase
		/// </summary>
		/// <param name="p_iGroupId">The group Id of the group whose info to be deleted</param>
		/// <param name="p_sAdjTextTypes"></param>
        private void BuildEntityMap_SQLSybase(int p_iGroupId, string p_sAdjTextTypes, string sBrokers, List<int> p_lstGroupIds, bool p_bSetUpdatedFlag, bool p_bEntitiessChanged,string p_sStatus)
        {
            #region local variables
            string sTables = "";
			string sSQL = "";
			string sEntry = "";
			string sPrevEntry = "";
            string sEncriptUser = "";
            string sWhereEnhPol = string.Empty;
            StringBuilder sGroupIds = new StringBuilder(); 
            #endregion

            DbCommand objCommand = m_objDbConnection.CreateCommand();
			objCommand.CommandType = CommandType.Text;    

            sTables = VIEW_TABLES + "POLICY|"; 
            sTables = VIEW_TABLES + "POLICY_ENH|";
 
			if(p_sAdjTextTypes != "")
				sTables = sTables + "ADJUST_DATED_TEXT|";

            foreach (int iGroupId in p_lstGroupIds)
            {
                if (sGroupIds.Length > 0)
                    sGroupIds.Append(",");
                sGroupIds.Append(iGroupId.ToString());
            }
            if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                DropBESGroup_SQLServer(p_iGroupId, sGroupIds);
            if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
            {
                RunSql("INSERT INTO ENTITY_MAP(ENTITY_ID,GROUP_ID) VALUES (0," + p_iGroupId + ")", m_objDbConnection);

                if (!m_bIsAllOrgEntities)
                {
                    for (int i = 0; i < arDeptList.Count; i++)
                    {
                        if (Conversion.ConvertStrToInteger(arDeptList[i].ToString()) != 0)
                        {
                            sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" + arDeptList[i] + "," + p_iGroupId + ")";
                            RunSql(sSQL, m_objDbConnection);
                        }
                    }
                    for (int i = 0; i < arParentList.Count; i++)
                    {
                        sEntry = Conversion.ConvertObjToStr(arParentList[i]);
                        if (sEntry != "0,0" && sEntry != sPrevEntry)
                        {
                            sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" +
                                sEntry.Substring(0, sEntry.IndexOf(",")) + "," + p_iGroupId + ")";
                            RunSql(sSQL, m_objDbConnection);
                        }
                        sPrevEntry = sEntry;
                    }
                }

                foreach (int iUserGroupId in p_lstGroupIds)
                {
                    if (m_bIsAllOrgEntities)
                    {
                        sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + m_sDBOUserId + "', " + iUserGroupId + ",0)";
                    }
                    else
                    {
                        sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iUserGroupId);
                        sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + sEncriptUser + "', " + iUserGroupId + ",0)";
                    }

                    try
                    {
                        RunSql(sSQL, m_objDbConnection);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                    if (!m_bIsAllOrgEntities)
                    {
                        if ((p_bSetUpdatedFlag || m_sOverideFlag.Trim() == "1") && (sBESSynSetting.ToUpper() == "FALSE" || p_sStatus == "NEW"))
                        {
                            sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG=-1,STATUS_FLAG=0 WHERE DELETED_FLAG=0 AND SUPER_GROUP_ID=" + p_iGroupId + " AND GROUP_ID=" + iUserGroupId;
                            RunSql(sSQL, m_objDbConnection);
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }
            
            if (!m_bIsAllOrgEntities)
            {
                sSQL = string.Empty;
                if ((p_bSetUpdatedFlag || m_sOverideFlag.Trim() == "1") && (sBESSynSetting.ToUpper() == "FALSE" || p_sStatus == "NEW")) 
                {
                    sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG=-1,STATUS_FLAG=0 WHERE DELETED_FLAG=0 AND SUPER_GROUP_ID=" + p_iGroupId;
                }

                try
                {
                    if (!string.IsNullOrEmpty(sSQL))
                    {
                        RunSql(sSQL, m_objDbConnection);
                    }
                }
                catch (Exception)
                {
                    throw; 
                }
            }
            
		}	

		/// <summary>
		/// BuildEntityMap for DB2
		/// </summary>
		/// <param name="p_iGroupId">Group Id</param>
		/// <param name="p_sAdjTextTypes"></param>
        private void BuildEntityMap_DB2(int p_iGroupId, string p_sBrokers, string p_sInsurers, string p_sAdjTextTypes, List<int> lstGroupIds, bool p_bEntitiessChanged, string p_sStatus)
		{
			string sTables = "";
			string sSQL = "";
			string sEntry = "";
			string sPrevEntry = "";
			string sGroupId = "";
			string sTableName = "";
			string sSchema = "";
			DbReader objDbReader = null;
			DbReader objTempDbReader = null;
			LocalCache objLocalCache = null;

			string sOrgWhere = "";
			string sBrokerWhere = "";
			string sInsurerWhere = "";

            sTables = VIEW_TABLES + "POLICY|POLICY_ENH";
 
			try
			{
				if(p_sAdjTextTypes != "")
					sTables = sTables + "ADJUST_DATED_TEXT|";

                if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                    DropBESGroup_DB2(p_iGroupId);
                if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                {
                    RunSql("INSERT INTO ENTITY_MAP(ENTITY_ID,GROUP_ID) VALUES (0," + p_iGroupId + ")", m_objDbConnection);

                    if (!m_bIsAllOrgEntities)
                    {
                        for (int i = 0; i < arDeptList.Count; i++)
                        {
                            if (Conversion.ConvertStrToInteger(arDeptList[i].ToString()) != 0)
                            {
                                sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" + arDeptList[i] + "," + p_iGroupId + ")";
                                RunSql(sSQL, m_objDbConnection);
                            }
                        }
                        for (int i = 0; i < arParentList.Count; i++)
                        {
                            sEntry = Conversion.ConvertObjToStr(arParentList[i]);
                            if (sEntry != "0,0" && sEntry != sPrevEntry)
                            {
                                sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" +
                                    sEntry.Substring(0, sEntry.IndexOf(",")) + "," + p_iGroupId + ")";
                                RunSql(sSQL, m_objDbConnection);
                            }
                            sPrevEntry = sEntry;
                        }
                    }

                    sGroupId = string.Format("{0:00000}", p_iGroupId);

                    if (m_bIsAllOrgEntities)
                        sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('DBO', " + p_iGroupId + ",0)";
                    else
                        sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('sg" + sGroupId + "', " + p_iGroupId + ",0)";
                    try
                    {
                        RunSql(sSQL, m_objDbConnection);
                    }
                    catch (Exception) { }
                }
				if(!m_bIsAllOrgEntities)
				{
					sSQL = "SELECT TABSCHEMA FROM SYSCAT.TABLES WHERE TABNAME = 'SYS_PARMS' AND TYPE = 'T'";
					objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
					if(objDbReader != null)
					{
						if(objDbReader.Read())
						{
							sSchema = objDbReader["TABSCHEMA"].ToString().ToUpper();
						}
						if(objDbReader != null)
							objDbReader.Close();
					}

					sSQL = "SELECT TABNAME FROM SYSCAT.TABLES WHERE TABSCHEMA = '" + sSchema + "' AND TYPE = 'T' ORDER BY TABNAME";
					objDbReader = DbFactory.GetDbReader(m_sConnString,sSQL);
					if(objDbReader != null)
					{
						while(objDbReader.Read())
						{
							sTableName = objDbReader["TABNAME"].ToString().ToUpper();
							sSQL = "GRANT ALL ON " + sSchema + "." + sTableName + " TO USER sg" + sGroupId;
							RunSql(sSQL, m_objDbConnection);  

							if(sTables.IndexOf(sTableName + "|") == -1 && sTableName.Substring(0,2).ToLower() == "s_" && sTableName.Substring(0,2).ToLower() == "m_")
							{
								sSQL = "SELECT TABNAME FROM SYSCAT.TABLES WHERE TABSCHEMA = 'SG" + sGroupId + "' AND TYPE = 'A' AND TABNAME = '" + sTableName + "'";
								objTempDbReader = DbFactory.GetDbReader(sSQL,m_sConnString);
								if(objTempDbReader != null)
								{
									if(objTempDbReader.Read())
									{
										sSQL = "CREATE ALIAS sg" + sGroupId + "." + sTableName + " FOR " + sSchema + "." + sTableName;
										RunSql(sSQL, m_objDbConnection);
										sSQL = "GRANT ALL ON sg" + sGroupId + "." + sTableName + " TO USER sg" + sGroupId;
										CreateView(sSQL, m_objDbConnection);  
									}
									if(objTempDbReader != null)
										objTempDbReader.Close();
								}	
							}
						}
						if(objDbReader != null)
							objDbReader.Close();
					}

					sOrgWhere = "SEC_DEPT_EID IN (SELECT EM.ENTITY_ID FROM ENTITY_MAP EM WHERE EM.GROUP_ID = " + p_iGroupId + ")";
					if(m_bIsBrokerSupport && p_sBrokers != "")
						sBrokerWhere = " AND SEC_BROKER_EID IN (" + p_sBrokers + ",0)";
					if(m_bIsInsurerSupport && p_sInsurers != "")
						sInsurerWhere = " AND SEC_INSURER_EID IN (" + p_sInsurers + ",0)";

					CreateView("CREATE VIEW sg" + sGroupId + ".CLAIM AS SELECT CLAIM.* FROM " + 
						sSchema + ".CLAIM WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".CLAIM TO USER sg" + sGroupId,m_objDbConnection);

					CreateView("CREATE VIEW sg" + sGroupId + ".CLAIMANT AS SELECT CLAIMANT.* FROM " + 
						sSchema + ".CLAIMANT WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".CLAIMANT TO USER sg" + sGroupId,m_objDbConnection);

					CreateView("CREATE VIEW sg" + sGroupId + ".EMPLOYEE AS SELECT EMPLOYEE.* FROM " + 
						sSchema + ".EMPLOYEE WHERE " + sOrgWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".EMPLOYEE TO USER sg" + sGroupId,m_objDbConnection);

					CreateView("CREATE VIEW sg" + sGroupId + ".EVENT AS SELECT EVENT.* FROM " + 
						sSchema + ".EVENT WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".EVENT TO USER sg" + sGroupId,m_objDbConnection);
					
					CreateView("CREATE VIEW sg" + sGroupId + ".FUNDS AS SELECT FUNDS.* FROM " + 
						sSchema + ".FUNDS WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".FUNDS TO USER sg" + sGroupId,m_objDbConnection);
						
					CreateView("CREATE VIEW sg" + sGroupId + ".PERSON_INVOLVED AS SELECT PERSON_INVOLVED.* FROM " + 
						sSchema + ".PERSON_INVOLVED WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".PERSON_INVOLVED TO USER sg" + sGroupId,m_objDbConnection);

					CreateView("CREATE VIEW sg" + sGroupId + ".RESERVE_CURRENT AS SELECT RESERVE_CURRENT.* FROM " + 
						sSchema + ".RESERVE_CURRENT WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".RESERVE_CURRENT TO USER sg" + sGroupId,m_objDbConnection);

					CreateView("CREATE VIEW sg" + sGroupId + ".RESERVE_HISTORY AS SELECT RESERVE_HISTORY.* FROM " + 
						sSchema + ".RESERVE_HISTORY WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere,m_objDbConnection);
					CreateView("GRANT ALL ON sg" + sGroupId + ".RESERVE_HISTORY TO USER sg" + sGroupId,m_objDbConnection);

					sSQL = "CREATE VIEW sg" + sGroupId + ".POLICY AS SELECT POLICY.* FROM " + sSchema + ".POLICY " + 
						"WHERE POLICY_ID IN (SELECT PXI.POLICY_ID FROM " + sSchema + ".POLICY_X_INSURED PXI," + 
						sSchema + ".ENTITY_MAP EM WHERE PXI.INSURED_EID = EM.ENTITY_ID AND EM.GROUP_ID = " + p_iGroupId + ")";
					if(m_bIsBrokerSupport && p_sBrokers != "")
						sSQL += " AND BROKER_EID IN (" + p_sBrokers + ",0)";
					if(m_bIsInsurerSupport && p_sInsurers != "")
						sSQL += " AND INSURER_EID IN (" + p_sBrokers + ",0)";
					CreateView(sSQL, m_objDbConnection); 
					CreateView("GRANT ALL ON sg" + sGroupId + ".POLICY TO USER sg" + sGroupId,m_objDbConnection);

                    objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                    sSQL = "CREATE VIEW sg" + sGroupId + ".POLICY_ENH AS SELECT POLICY_ENH.* FROM " + sSchema + ".POLICY_ENH " +
                        "WHERE POLICY_ID IN (SELECT PXII.POLICY_ID FROM " + sSchema + ".POLICY_X_INSURED PXII," +
                        sSchema + ".ENTITY_MAP EMI WHERE PXII.INSURED_EID = EMI.ENTITY_ID AND EMI.GROUP_ID = " + p_iGroupId + ")";
                    if (m_bIsBrokerSupport && p_sBrokers != "")
                        sSQL += " AND BROKER_EID IN (" + p_sBrokers + ",0)";
                    if (m_bIsInsurerSupport && p_sInsurers != "")
                        sSQL += " AND INSURER_EID IN (" + p_sBrokers + ",0)";
                    CreateView(sSQL, m_objDbConnection);
                    CreateView("GRANT ALL ON sg" + sGroupId + ".POLICY_ENH TO USER sg" + sGroupId, m_objDbConnection);

                    objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
					sSQL = "CREATE VIEW sg" + sGroupId + ".ENTITY AS SELECT ENTITY.* FROM " + sSchema + ".ENTITY " + 
						"WHERE " +sOrgWhere;
					if(m_bIsBrokerSupport && p_sBrokers != "")
						sSQL += " AND (ENTITY.ENTITY_TABLE_ID <> " + objLocalCache.GetTableId("BROKER") + " OR ENTITY.ENTITY_ID IN (" + p_sBrokers + "))";
					if(m_bIsInsurerSupport && p_sInsurers != "")
						sSQL += " AND (ENTITY.ENTITY_TABLE_ID <> " + objLocalCache.GetTableId("INSURERS") + " OR ENTITY.ENTITY_ID IN (" + p_sInsurers + "))";
					CreateView(sSQL, m_objDbConnection); 
					CreateView("GRANT ALL ON sg" + sGroupId + ".ENTITY TO USER sg" + sGroupId,m_objDbConnection);

					if(p_sAdjTextTypes != "")
					{
						sSQL = "CREATE VIEW sg" + sGroupId + ".ADJUST_DATED_TEXT AS SELECT ADJUST_DATED_TEXT.* FROM " 
							+ sSchema + ".ADJUST_DATED_TEXT WHERE ";
						if(p_sAdjTextTypes.Substring(0,1) == "-")
							sSQL = sSQL + " TEXT_TYPE_CODE NOT IN (" + p_sAdjTextTypes.Substring(1)  + ")";
						else
							sSQL = sSQL + " TEXT_TYPE_CODE IN (" + p_sAdjTextTypes + ")";
						CreateView(sSQL, m_objDbConnection);
						CreateView("GRANT ALL ON sg" + sGroupId + ".ADJUST_DATED_TEXT TO USER sg" + sGroupId,m_objDbConnection);

					}
				}
			}
			finally
			{ 
				if(objDbReader != null)
					objDbReader.Dispose();

				if(objTempDbReader != null)
					objTempDbReader.Dispose();

				if(objLocalCache != null)
					objLocalCache.Dispose();
			}
		}	

		/// <summary>
		/// BuildEntityMap for Oracle
		/// </summary>
		/// <param name="p_iGroupId">Group Id</param>
		/// <param name="p_sAdjTextTypes"></param>
        private void BuildEntityMap_Oracle(int p_iGroupId, string p_sBrokers, string p_sInsurers, string p_sAdjTextTypes, List<int> p_lstGroupIds, bool p_bSetUpdatedFlag, bool p_bEntitiessChanged, string p_sStatus)
		{
			string sTables = "";
			string sSQL = "";
			string sEntry = "";
			string sPrevEntry = "";
            string sEncriptUser = "";
			DbReader objDbReader = null;
			DbReader objTempDbReader = null;
            DbReader objRdr = null;                   
			LocalCache objLocalCache = null;
            XmlDocument objXml = null;               
            XmlNode objXmlNode = null; 
			string sDBO = "";
            bool bViewOnlyBesForOracle = false; 
            bool bEnhanceBesForOracle = false; 
            StringBuilder sGroupIds = new StringBuilder();

            try
            {
                objXml = new XmlDocument();
                string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                if (!string.IsNullOrEmpty(strContent))
                {
                    objXml.LoadXml(strContent);
                    objXmlNode = objXml.SelectSingleNode("//SpecialSettings/ViewOnlyBES");
                    if (objXmlNode != null)
                    {
                        if (objXmlNode.InnerText == "-1")
                        {
                            bViewOnlyBesForOracle = true;
                        }
                    }
                    objXmlNode = objXml.SelectSingleNode("//SpecialSettings/EnhanceBES");
                    if (objXmlNode != null)
                    {
                        if (objXmlNode.InnerText == "-1")
                        {
                            bEnhanceBesForOracle = true;
                        }
                    }
                }
                sDBO = m_sDBOUserId;
                if (bViewOnlyBesForOracle)
                    sTables = VIEW_TABLES + "FINANCIAL_HIST|POLICY|POLICY_ENH|";
                else
                    sTables = VIEW_TABLES + "POLICY|POLICY_ENH|";

                if (!bEnhanceBesForOracle)
                {
                    if (p_sAdjTextTypes != "")
                        sTables = sTables + "ADJUST_DATED_TEXT|";
                }
                else
                    sTables = sTables + "ADJUST_DATED_TEXT|";

                foreach (int iGroupId in p_lstGroupIds)
                {
                    if (sGroupIds.Length > 0)
                        sGroupIds.Append(",");
                    sGroupIds.Append(iGroupId.ToString());
                }
                if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                    DropBESGroup_Oracle(p_iGroupId, sGroupIds);
                if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                {
                    if (m_sCheckDefer != "1")                        
                    {

                        m_objDbCommand.CommandText = "INSERT INTO ENTITY_MAP(ENTITY_ID,GROUP_ID) VALUES (0," + p_iGroupId + ")";
                        m_objDbCommand.ExecuteNonQuery();

                        if (!m_bIsAllOrgEntities)
                        {
                            for (int i = 0; i < arDeptList.Count; i++)
                            {
                                if (Conversion.ConvertStrToInteger(arDeptList[i].ToString()) != 0)
                                {
                                    sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" + arDeptList[i] + "," + p_iGroupId + ")";
                                    m_objDbCommand.CommandText = sSQL;
                                    m_objDbCommand.ExecuteNonQuery();
                                }
                            }
                            for (int i = 0; i < arParentList.Count; i++)
                            {
                                sEntry = Conversion.ConvertObjToStr(arParentList[i]);
                                if (sEntry != "0,0" && sEntry != sPrevEntry)
                                {
                                    sSQL = "INSERT INTO ENTITY_MAP (ENTITY_ID,GROUP_ID) VALUES (" +
                                        sEntry.Substring(0, sEntry.IndexOf(",")) + "," + p_iGroupId + ")";
                                    m_objDbCommand.CommandText = sSQL;
                                    m_objDbCommand.ExecuteNonQuery();
                                }
                                sPrevEntry = sEntry;
                            }
                        }
                    }

                    foreach (int iUserGroupId in p_lstGroupIds)
                    {
                        if (m_bIsAllOrgEntities)
                            sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + sDBO + "', " + iUserGroupId + ",0)";
                        else
                        {
                            sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iUserGroupId);
                            sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + sEncriptUser + "', " + iUserGroupId + ",0)";
                        }
                        try
                        {
                            m_objDbCommand.CommandText = sSQL;
                            m_objDbCommand.ExecuteNonQuery();

                        }
                        catch (Exception) { }
                        if (!m_bIsAllOrgEntities)
                        {
                            if ((p_bSetUpdatedFlag || m_sOverideFlag.Trim() == "1") && (sBESSynSetting.ToUpper() == "FALSE" || p_sStatus == "NEW")) 
                            {
                                sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG=-1,STATUS_FLAG=0 WHERE DELETED_FLAG=0 AND SUPER_GROUP_ID=" + p_iGroupId + " AND GROUP_ID=" + iUserGroupId;
                                RunSql(sSQL, m_objDbConnection);
                            }
                        }
                    }
                }
            }

            finally
            {
                if (objDbReader != null)
                    objDbReader.Close();

                if (objTempDbReader != null)
                    objTempDbReader.Dispose();

                if (objLocalCache != null)
                    objLocalCache.Dispose();
                if (objRdr != null)
                    objRdr.Dispose();
                objXml = null;
                objXml = null;
                objXmlNode = null;
                bViewOnlyBesForOracle = false;
                bEnhanceBesForOracle = false;
            }
            if (!m_bIsAllOrgEntities)
            {
                sSQL = string.Empty;
                if ((p_bSetUpdatedFlag || m_sOverideFlag.Trim() == "1") && (sBESSynSetting.ToUpper() == "FALSE" || p_sStatus == "NEW")) 
                {
                    
                    sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG=-1,STATUS_FLAG=0 WHERE DELETED_FLAG=0 AND SUPER_GROUP_ID=" + p_iGroupId;
                }
                
                try
                {
                    if (!string.IsNullOrEmpty(sSQL))
                    {
                        m_objDbCommand.CommandText = sSQL;
                        m_objDbCommand.ExecuteNonQuery();
                    }
                }
                catch (Exception)
                {
                    throw; 
                }
            }
		}

		/// <summary>
		/// Returns the new connection string with DBA role.
		/// </summary>
		/// <param name="p_objXMLDocument">XML Doc</param>
		/// <returns>connection String</returns>
		public string GetNewConnString(XmlDocument p_objXMLDocument)
		{
			int iPos = 0;
			string sUserId = "";
			string sPWD = "";
			string sConStr = "";

			try
			{
				if(p_objXMLDocument.SelectSingleNode("//AdminUserID") != null)
				{
					sUserId =((XmlElement)p_objXMLDocument.SelectSingleNode("//AdminUserID")).InnerText;
					sPWD =((XmlElement)p_objXMLDocument.SelectSingleNode("//AdminPwd")).InnerText;

					if(sUserId.Trim() != "" && sPWD.Trim() != "")
					{
						sConStr = m_sConnString;
						iPos = sConStr.IndexOf("UID=");
						return sConStr.Substring(0,iPos + 4) + sUserId + ";" + "PWD=" + sPWD + ";"; 
					}
					else
						return "";
				}
				else
					return "";
			}
			catch(Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("ORGSEC.GetNewConnString.Err", m_iClientId),p_objEx); 
			}
		}

		private void DropView(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch{}
		}

        private void DropOraView(string p_sSql, DbCommand p_objCommand)
        {
            try
            {
                p_objCommand.CommandText = p_sSql;
                p_objCommand.ExecuteNonQuery();
            }
            catch { }
        }

		private void DropIndex(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch{}
		}

		private void CreateIndex(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch{}
		}

		private void CreateView(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch{}
		}

        private void CreateOraView(string p_sSql, DbCommand p_objCommand)
        {
            try
            {
                p_objCommand.CommandText = p_sSql;
                p_objCommand.ExecuteNonQuery();
            }
            catch(Exception) {}
        }

		private void DropTrigger(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch{}
		}

		private void DropUserAccount(string p_sSPName, string p_sParams, DbConnection p_objDbConnection)
		{
			DbCommand objCommand = null;
			DbParameter objParms = null;

			try
			{
				objCommand = p_objDbConnection.CreateCommand(); 
				objCommand.CommandType = System.Data.CommandType.StoredProcedure;
				objCommand.CommandText = p_sSPName;

				objParms =  objCommand.CreateParameter();
				objParms.Value = p_sParams;
				objParms.ParameterName = "@name_in_db";
				objParms.Direction = System.Data.ParameterDirection.Input;
				    
				objCommand.Parameters.Add(objParms);  
				objCommand.CommandTimeout=5;
				objCommand.ExecuteNonQuery();
			}
			finally
			{
				if(objParms != null)
					objParms = null;

				if(objCommand != null)
					objCommand = null;
			}
		}

		private void DropUserAccount(string p_sSql, string p_sConnectionString)
		{
			try
			{
                DbFactory.GetDataSet(p_sConnectionString, p_sSql, m_iClientId);
			}
			catch{}
		}

		private void AddUserAccount(string p_sSql, string p_sConnectionString)
		{
			try
			{
                DbFactory.GetDataSet(p_sConnectionString, p_sSql, m_iClientId);
			}
			catch(Exception p_objExp)
			{
				string sExp = p_objExp.Message; 
			}
		}

		private void DropUserAccount(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql);
			}
			catch{}
		}

		private void AddUserAccount(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql);
			}
			catch(Exception p_objExp)
			{
				string sExp = p_objExp.Message; 
			}
		}

		private void RunSql(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql);  
			}
			catch(Exception p_objExp)
			{
				throw p_objExp;
			}
		}

        private void EnumDepts(int p_iEntityId, DbConnection p_objDbConnection)
        {
            int iTableId = 0;
            string sOrgTableName = "";
            int iDeptId = 0;
            int iEntityId = 0;
            int iParentId = 0;
            DbReader objDBReader = null;
            string sAbbr = "";
            string sName = "";
            LocalCache objLocalCache = null;
            string sConnString = "";
            DbConnection objDbConnection = null;

            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                iTableId = objLocalCache.GetOrgTableId(p_iEntityId);
                objLocalCache.Dispose();
                sConnString = p_objDbConnection.ConnectionString;
                objDbConnection = DbFactory.GetDbConnection(sConnString);
                objDbConnection.Open();
                if (arDeptList.IndexOf(p_iEntityId) < 0)
                    arDeptList.Add(p_iEntityId);
                sOrgTableName = Conversion.EntityTableIdToOrgTableName(iTableId);
                int iClientID = Conversion.ConvertObjToInt(objDbConnection.ExecuteScalar(String.Format("SELECT CLIENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", sOrgTableName, p_iEntityId)), m_iClientId);
                objDBReader = objDbConnection.ExecuteReader(String.Format("SELECT DEPARTMENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", sOrgTableName, p_iEntityId));
                if (objDBReader != null)
                {
                    while (objDBReader.Read())
                    {
                        iDeptId = Conversion.ConvertObjToInt(objDBReader["DEPARTMENT_EID"].ToString(), m_iClientId);
                        if (arDeptList.IndexOf(iDeptId) < 0)
                            arDeptList.Add(iDeptId);
                        iEntityId = iDeptId;
                        while (iEntityId != iClientID && iEntityId != 0)
                        {
                            objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                            iTableId = objLocalCache.GetOrgTableId(iEntityId);
                            objLocalCache.GetParentOrgInfo(iDeptId, iTableId - 1, ref sAbbr, ref sName, ref iParentId);
                            if (arDeptList.IndexOf(iParentId) < 0)
                                arDeptList.Add(iParentId);
                            iEntityId = iParentId;
                            objLocalCache.Dispose();
                        }
                    }
                }
                
            }
            catch (Exception e)
            {
                throw (e);
            }
            finally
            {
                if (objDBReader != null)
                {
                    objDBReader.Dispose();
                    objDBReader = null;
                }
                if (objDbConnection != null)
                    objDbConnection.Dispose();

                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
        }
	}
}
