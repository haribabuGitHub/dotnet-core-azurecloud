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
        private int m_iLangCode = 0;
        private readonly int m_iClientId = 0;


        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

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
            if (m_objAdminDbConnection != null)
                m_objAdminDbConnection.Dispose();
        }

        #region private class constant variables
        private const string VIEW_TABLES = "CLAIM|CLAIMANT|EMPLOYEE|ENTITY|EVENT|FUNDS|PERSON_INVOLVED|RESERVE_CURRENT|RESERVE_HISTORY|";
        private const string BES_SYSTEMFILEPATH = "BES_SystemFilePath";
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
        private string m_sOraBESRole = "";
        private readonly string m_sCheckDefer = "";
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
        private ArrayList arDeptList = null;
        private ArrayList arParentList = null;
        private string m_sOveridingPassWord = string.Empty;
        private string m_sOverideFlag = "0";
        private string m_sRestrictDiariesFlag = "0";
        private Hashtable m_MessageSettings = null;
        readonly NameValueCollection m_BESSettings = new NameValueCollection();
        private string sBESSynSetting = "FALSE";
        private int m_iGroupID = 0;
        private string m_sTemp = "";
        private string m_sBrokers = "";
        private string m_sInsurers = "";
        private string m_sAdjTypes = "";
        private string m_sNoteTypes = "";
        private string m_sClaimType = "";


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


                m_iUserId = m_objUserLogin.UserId;
                m_sDSNId = m_objUserLogin.DatabaseId.ToString();
                m_sSecurityDSN = connectionStrings.RMXSecurity;
                m_sUserLogin = m_objUserLogin.LoginName;
                m_sDBOUserId = m_objUserLogin.objRiskmasterDatabase.RMUserId;
                m_sDBOPwd = m_objUserLogin.objRiskmasterDatabase.RMPassword;
                sBESSynSetting = RMConfigurationManager.GetAppSetting(configKeys, "BESSetupSynchronously", m_sConnString, m_iClientId);
                m_MessageSettings = RMConfigurationSettings.GetRMMessages(m_sConnString, m_iClientId, configKeys);

                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    SetInnerSupport();

                }

                if(m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                {
                    sSQL = "SELECT USE_BROKER_BES FROM SYS_PARMS";
                    using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                    {
                        if (objDbReader != null && objDbReader.Read())
                        {
                            string sValue = "";
                            sValue = objDbReader[0].ToString();
                            g_bBoeingBrokerSupport = sValue == "-1" ? true : false;
                        }
                    }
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
                if (m_objUserLogin != null)
                    m_objUserLogin = null;

            }
        }
        /// <summary>
        /// SetInnerSupport
        /// </summary>
        private void SetInnerSupport()
        {
            string sSQL = string.Empty;
            sSQL = "SELECT * FROM ORG_SECURITY WHERE 0=1";
            using (DataSet objDataSet = DbFactory.GetDataSet(m_sConnString, sSQL, m_iClientId))
            {
                if (objDataSet.Tables[0] != null)
                {
                    XmlDocument objXml = new XmlDocument();
                    string strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                    if (!string.IsNullOrEmpty(strContent))
                    {
                        objXml.LoadXml(strContent);
                        XmlNode objXmlNode = objXml.SelectSingleNode("//SpecialSettings/ViewOnlyBES");
                        if (objXmlNode != null && objXmlNode.InnerText == "-1")
                        {
                            if (UTILITY.IsFieldExists(objDataSet, "GROUP_BROKERS", m_iClientId))
                                m_bIsBrokerSupport = true;
                            if (UTILITY.IsFieldExists(objDataSet, "GROUP_INSURERS", m_iClientId))
                                m_bIsInsurerSupport = true;
                        }
                    }
                }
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
        /// <returns>True for success & False for failure</returns>
        private void SaveDefaultGroupDef()
        {
            #region local variables
            int iGroupId = 0;
            bool bIsGroupNameExist = false;
            List<int> lstGroupIds = new List<int>();
            #endregion

            try
            {
                string sGroupName = m_BESSettings["BES_DefaultGroupName"].ToString();

                string sSQL = "SELECT * FROM ORG_SECURITY WHERE GROUP_NAME='" + sGroupName + "'";
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    if (objDbReader != null && objDbReader.Read())
                    {
                        bIsGroupNameExist = true;
                        if (bIsGroupNameExist)
                            iGroupId = objDbReader.GetInt32("GROUP_ID");
                    }
                }

                if (!bIsGroupNameExist && (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE || m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR))
                {
                    sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                    using (DbReader objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                    {
                        if (objDbReader != null && objDbReader.Read())
                        {
                            iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;
                        }

                        else iGroupId = 1;
                    }

                }


                ExecuteSql(iGroupId, sGroupName, bIsGroupNameExist);





                lstGroupIds.Add(iGroupId);

                m_bIsAllOrgEntities = true;
                switch (m_stDataBaseType)
                {
                    case eDatabaseType.DBMS_IS_SQLSRVR:
                        BuildEntityMap_SQLSybase(iGroupId, lstGroupIds, false, true, "NEW");
                        break;
                    case eDatabaseType.DBMS_IS_SYBASE:
                        BuildEntityMap_SQLSybase(iGroupId, lstGroupIds, false, true, "NEW");
                        break;
                    case eDatabaseType.DBMS_IS_ORACLE:
                        BuildEntityMap_Oracle(iGroupId, lstGroupIds, false, true, "NEW");
                        break;
                    case eDatabaseType.DBMS_IS_DB2:
                        BuildEntityMap_DB2(iGroupId, true, "NEW");
                        break;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// ExecuteSql
        /// </summary>
        /// <param name="iGroupId"></param>
        /// <param name="sGroupName"></param>
        private void ExecuteSql(int iGroupId, string sGroupName, bool bIsGroupNameExist)
        {
            string sSQL = "";
            if (!bIsGroupNameExist)
            {
                sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,DELETED_FLAG) VALUES(" + iGroupId + "," +
                           Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + "<ALL>" + "',0)";
                RunSql(sSQL, m_objDbConnection);
                sSQL = "INSERT INTO GROUP_MAP (SUPER_GROUP_ID,GROUP_ID,DELETED_FLAG) VALUES(" + iGroupId + "," + iGroupId + ",0)";
                RunSql(sSQL, m_objDbConnection);
            }
            sSQL = "INSERT INTO ORG_SECURITY_USER (GROUP_ID,USER_ID) VALUES (" + iGroupId + "," + m_iUserId + ")";
            RunSql(sSQL, m_objDbConnection);

            string sEncript1 = m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE ? RMCryptography.EncryptString("DBO") : RMCryptography.EncryptString(m_sDBOPwd);
            string sEncript2 = m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE ? RMCryptography.EncryptString("DBO") : RMCryptography.EncryptString(m_sDBOUserId);


            sSQL = "INSERT INTO USER_ORGSEC (DSN_ID, USER_ID, DB_UID, DB_PWD, GROUP_ID, UPDATED_BY_USER, DTTM_RCD_LAST_UPD) VALUES (" + m_sDSNId + "," + m_iUserId +
                ",'" + sEncript2 + "'," + Claims.Common.Utilities.FormatSqlFieldValue(sEncript1) + "," + iGroupId + ",'" + m_sUserLogin + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
            RunSql(sSQL, m_objDbConnection);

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
            int iGroupId = 0;
            XmlNodeList objXmlNodeList = null;



            string sTempTitle = "";
            XmlDocument objXml = null;
            XmlNode objViewEnhanceBES = null;
            string sValue = String.Empty, strContent = string.Empty;
            StringBuilder sGroupIds = new StringBuilder(); 
            int iConfRec = 0;
            #endregion

            try
            {

                iConfRec = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText);

                objXmlNodeList = p_objXMLDocument.SelectSingleNode("BESGroup").ChildNodes;

                #region Boeing

                ((XmlElement)p_objXMLDocument.SelectSingleNode("//UseBrokerBes")).InnerText = g_bBoeingBrokerSupport ? "1" : "0";

                #endregion
                iGroupId = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//RowId")).InnerText);

                if (iGroupId == 0)
                {
                    p_objXMLDocument = LoadGroupDefiGroupId0(p_objXMLDocument);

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

                sSQL = "SELECT * FROM ORG_SECURITY WHERE GROUP_ID = " + iGroupId;
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    LoadGroupDefXmlElement(objDbReader, objXmlNodeList, p_objXMLDocument);

                }

                sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + iGroupId;
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {

                    while (objDbReader.Read())
                    {
                        sGroupIds = sGroupIds.Length > 0 ? sGroupIds.Append(", " + objDbReader[0].ToString()) : sGroupIds.Append(objDbReader[0].ToString());
                    }

                }


                LoadGroupDef2(sGroupIds, p_objXMLDocument, iConfRec);

                objXml = new XmlDocument();
                strContent = RMSessionManager.GetCustomContent(m_iClientId, configKeys, connectionStrings);
                if (!string.IsNullOrEmpty(strContent))
                {
                    objXml.LoadXml(strContent);

                    objViewEnhanceBES = objXml.SelectSingleNode("//SpecialSettings/EnhanceBES");
                    if (objViewEnhanceBES != null && objViewEnhanceBES.InnerText == "-1")
                    {
                        ((XmlElement)p_objXMLDocument.SelectSingleNode("//ViewEnhanceBES")).InnerText = "yes";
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

                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();

            }
        }
        /// <summary>
        /// LoadGroupDef2
        /// </summary>
        /// <param name="sGroupIds"></param>
        /// <param name="p_objXMLDocument"></param>
        /// <param name="iConfRec"></param>
        /// <returns></returns>
        public XmlDocument LoadGroupDef2(StringBuilder sGroupIds, XmlDocument p_objXMLDocument, int iConfRec)
        {
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlNodeList objNodLst = null;
            XmlElement objChildElm = null;
            string sListItemsValues = "";
            try
            {
                string sSQL = "SELECT * FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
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
                        if (sListItemsValues != "" && sListItemsValues.IndexOf("|") != -1)
                        {
                            sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                        }
                        ((XmlElement)p_objXMLDocument.SelectSingleNode("//UserListItems")).InnerText = sListItemsValues;
                    }
                }

                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE && iConfRec == 0)
                {


                    sSQL = "SELECT * FROM USER_ORGSEC WHERE DSN_ID = " + m_sDSNId + " AND GROUP_ID IN (" + sGroupIds + ")";
                    using (DbReader objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                    {
                        if (objDbReader != null && objDbReader.Read())
                        {

                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//PassWord")).InnerText = RMCryptography.DecryptString(objDbReader["DB_PWD"].ToString());
                            ((XmlElement)p_objXMLDocument.SelectSingleNode("//UserId")).InnerText = RMCryptography.DecryptString(objDbReader["DB_UID"].ToString());

                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return p_objXMLDocument;
        }
        public XmlDocument LoadGroupDefXmlElement(DbReader objDbReader, XmlNodeList objXmlNodeList, XmlDocument p_objXMLDocument)
        {
            Hashtable objHashtable = null;
            objHashtable = new Hashtable();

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
                                objXmlElement.InnerText = sRestrictDiariesFlag.Equals("1") ? "1" : "0";
                                break;
                            #endregion

                            #region "Case groupname"
                            case "groupname":
                                objXmlElement.InnerText = objDbReader["GROUP_NAME"].ToString();
                                break;
                            #endregion

                            #region "Case optorgentities"
                            case "optorgentitiesvalue": //optorgentities"

                              
                                    p_objXMLDocument = CaseOptorgentitiesvalue(p_objXMLDocument, objDbReader);
                                break;
                            #endregion

                            #region "Case optbrokers"
                            case "optbrokersvalue": //optbrokers
                               
                                p_objXMLDocument= Caseoptbrokersvalue(p_objXMLDocument, objDbReader);
                                break;
                            #endregion

                            #region "Case optadjtexttypes"
                            case "optadjtexttypesvalue":   //optadjtexttypes
                                p_objXMLDocument = CaseOptadjtexttypesvalue(p_objXMLDocument, objDbReader);
                                break;

                            #endregion

                            #region "Case optEnhNoteTypesValue"
                            case "optenhnotetypesvalue":   //optEnhNoteTypesValue
                               
                                p_objXMLDocument= CaseOptenhnotetypesvalue(p_objXMLDocument,objDbReader);
                                break;

                            #endregion

                            #region "Case optClaimTypesValue"
                            case "optclaimtypesvalue":   //optEnhNoteTypesValue
                                p_objXMLDocument = CaseOptclaimtypesvalue(p_objXMLDocument, objDbReader);
                                break;

                                #endregion
                        }
                    }
                }
            }
            return p_objXMLDocument;
        }
        private XmlDocument Caseoptbrokersvalue(XmlDocument p_objXMLDocument, DbReader objDbReader)
        {

            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlNodeList objNodLst = null;
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                if (m_bIsBrokerSupport)
                {
                    m_sTemp = objDbReader["GROUP_BROKERS"].ToString();
                    if (m_sTemp != "")
                    {
                        p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "2";

                        objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Brokers");
                        objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                        objLstRow = p_objXMLDocument.CreateElement("listrow");


                        objLstRow = SetListRowCaseoptbrokersvalue(p_objXMLDocument,objNodLst, objLstRow);
                        objSelectElement.AppendChild((XmlNode)objLstRow);
                    }
                    else
                        p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "1";
                }

                if (m_bIsInsurerSupport)
                {
                    m_sTemp = objDbReader["GROUP_INSURERS"].ToString();
                    if (m_sTemp != "")
                    {
                        p_objXMLDocument.SelectSingleNode("//optInsurersValue").InnerText = "2";

                        objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Insurers");
                        objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                        objLstRow = p_objXMLDocument.CreateElement("listrow");
                        objLstRow = SetListRowCaseoptbrokersvalue(p_objXMLDocument, objNodLst, objLstRow);

                        objSelectElement.AppendChild((XmlNode)objLstRow);
                    }
                    else
                        p_objXMLDocument.SelectSingleNode("//optInsurersValue").InnerText = "1";
                }
            }
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR && g_bBoeingBrokerSupport)// Boeing Broker Support
            {

                m_sTemp = objDbReader["GROUP_BROKERS"].ToString();
                p_objXMLDocument = SetXmlDocument(p_objXMLDocument);



            }
            return p_objXMLDocument;
        }
        private XmlDocument SetXmlDocument(XmlDocument p_objXMLDocument)
        {
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlNodeList objNodLst = null;
            if (m_sTemp != "")
            {
                p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "2";

                                                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//Brokers");
                                                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                                                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                objLstRow = SetListRowCaseoptbrokersvalue(p_objXMLDocument, objNodLst, objLstRow);
                objSelectElement.AppendChild((XmlNode)objLstRow);
            }
            else
                p_objXMLDocument.SelectSingleNode("//optBrokersValue").InnerText = "1";
            return p_objXMLDocument;
        }
        private XmlElement SetListRowCaseoptbrokersvalue(XmlDocument p_objXMLDocument, XmlNodeList objNodLst, XmlElement objLstRow)
        {
            XmlElement objRowTxt = null;
            XmlElement objChildElm = null;
            int iPos = 0;
            int iEId = 0;
            string sFname = "";
            string sLname = "";
            LocalCache objLocalCache = null;
            objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

            while (m_sTemp != "")
            {
                iPos = m_sTemp.IndexOf(",");
                iEId = iPos == -1 ? Conversion.ConvertStrToInteger(m_sTemp) : Conversion.ConvertStrToInteger(m_sTemp.Substring(0, iPos));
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

                m_sTemp = iPos == -1 ? string.Empty : m_sTemp.Substring(iPos + 1);
            }
            return objLstRow;
        }
        private XmlDocument CaseOptenhnotetypesvalue(XmlDocument p_objXMLDocument, DbReader objDbReader)
        {
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlNodeList objNodLst = null;
            LocalCache objLocalCache = null;
            string sListItemsValues = "";
            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

                m_sTemp = objDbReader["GROUP_ENH_NOTES_TYPES"].ToString();
                if (m_sTemp != string.Empty)
                {
                    if (m_sTemp.Substring(0, 1) == "-")
                    {
                        p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "3";
                        m_sTemp = m_sTemp.Substring(1);
                    }
                    else
                        p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue").InnerText = "2";

                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//EnhNoteTypes");
                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                    sListItemsValues = string.Empty;
                    objLstRow = SetListRowCaseOptenhnotetypesvalue(objNodLst, p_objXMLDocument, objLstRow, ref sListItemsValues);

                    objSelectElement.AppendChild((XmlNode)objLstRow);
                    if (sListItemsValues != string.Empty && sListItemsValues.IndexOf("|") != -1)
                    {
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
            return p_objXMLDocument;
        }

        private XmlDocument CaseOptclaimtypesvalue(XmlDocument p_objXMLDocument, DbReader objDbReader)
        {

            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            XmlNodeList objNodLst = null;
            XmlElement objChildElm = null;
            LocalCache objLocalCache = null;
            string tempValues = string.Empty;
            string tempClaimType = string.Empty;

            try
            {
              
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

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
                    if (tempValues != string.Empty && tempValues.IndexOf("|") != -1)
                    {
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

            return p_objXMLDocument;
        }
        private XmlElement SetListrowCaseOptorgentitiesvalue(XmlNodeList objNodLst, XmlDocument p_objXMLDocument, XmlElement objLstRow, ref string sListItemsValues)
        {
            XmlElement objChildElm = null;
            LocalCache objLocalCache = null;
            XmlElement objRowTxt = null;

            int iPos = 0;
            int iEId = 0;
            string sGroupEntity = "";
            string sAbbr = "";
            string sName = "";

             objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

            while (m_sTemp != "")
            {
                iPos = m_sTemp.IndexOf(",");
                iEId = iPos == -1 ? Conversion.ConvertStrToInteger(m_sTemp) : Conversion.ConvertStrToInteger(m_sTemp.Substring(0, iPos));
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

                m_sTemp = iPos == -1 ? string.Empty : m_sTemp.Substring(iPos + 1);
            }
            return objLstRow;
        }

        private XmlElement SetListRowCaseOptenhnotetypesvalue(XmlNodeList objNodLst, XmlDocument p_objXMLDocument, XmlElement objLstRow, ref string sListItemsValues)
        {
            XmlElement objChildElm = null;
            LocalCache objLocalCache = null;
            XmlElement objRowTxt = null;

            int iPos = 0;
            int iEId = 0;
            objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

            while (m_sTemp != string.Empty)
            {
                iPos = m_sTemp.IndexOf(",");
                iEId = iPos == -1 ? Conversion.ConvertStrToInteger(m_sTemp) : Conversion.ConvertStrToInteger(m_sTemp.Substring(0, iPos));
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
                m_sTemp = iPos == -1 ? string.Empty : m_sTemp.Substring(iPos + 1);
            }
            return objLstRow;
        }

        private XmlElement SetListRow(XmlNodeList objNodLst, XmlDocument p_objXMLDocument, XmlElement objLstRow,ref string sListItemsValues)
        {
            XmlElement objChildElm = null;
            LocalCache objLocalCache = null;
            XmlElement objRowTxt = null;

            int iPos = 0;
            int iEId = 0;
            objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

            while (m_sTemp != "")
            {
                iPos = m_sTemp.IndexOf(",");
                iEId = iPos == -1 ? Conversion.ConvertStrToInteger(m_sTemp) : Conversion.ConvertStrToInteger(m_sTemp.Substring(0, iPos));
                if (iEId != 0)
                {
                    for (int j = 0; j < objNodLst.Count; j++)
                    {
                        objChildElm = (XmlElement)objNodLst[j];

                        objRowTxt = p_objXMLDocument.CreateElement("rowtext");
                        objRowTxt.SetAttribute("type", "label");
                        objRowTxt.SetAttribute("name", objChildElm.GetAttribute("colname"));
                        objRowTxt.SetAttribute("value", iEId.ToString());
                        objRowTxt.SetAttribute("title", objLocalCache.GetShortCode(iEId) + " - " + objLocalCache.GetCodeDesc(iEId, this.LanguageCode));

                            sListItemsValues = sListItemsValues + objRowTxt.GetAttribute("title") + "|" + objRowTxt.GetAttribute("value") + "|";

                        objLstRow.AppendChild(objRowTxt);
                    }
                }
                m_sTemp = iPos == -1 ? string.Empty : m_sTemp.Substring(iPos + 1);
            }
            return objLstRow;
        }
        private XmlDocument CaseOptadjtexttypesvalue(XmlDocument p_objXMLDocument, DbReader objDbReader)
        {
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlNodeList objNodLst = null;
                    
            string sListItemsValues = "";
            try
            {

                m_sTemp = objDbReader["GROUP_ADJ_TEXT_TYPES"].ToString();
                if (m_sTemp != "")
                {
                    if (m_sTemp.Substring(0, 1) == "-")
                    {
                        p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "3";
                        m_sTemp = m_sTemp.Substring(1);
                    }
                    else
                        p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue").InnerText = "2";

                    objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//AdjTextTypes");
                    objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                    objLstRow = p_objXMLDocument.CreateElement("listrow");

                    sListItemsValues = "";
                    objLstRow = SetListRow(objNodLst, p_objXMLDocument, objLstRow, ref sListItemsValues);
                 
                    objSelectElement.AppendChild((XmlNode)objLstRow);
                    if (sListItemsValues != "" && sListItemsValues.IndexOf("|") != -1)
                    {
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
            return p_objXMLDocument;
        }

        private XmlDocument CaseOptorgentitiesvalue(XmlDocument p_objXMLDocument, DbReader objDbReader)
        {
            XmlElement objSelectElement = null;
            XmlElement objLstRow = null;
            XmlNodeList objNodLst = null;
            string sListItemsValues = "";



            if (objDbReader["GROUP_ENTITIES"].ToString().Trim() == "<ALL>")
                p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue").InnerText = "1";
            else
            {
                p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue").InnerText = "0";

                m_sTemp = objDbReader["GROUP_ENTITIES"].ToString();

                objSelectElement = (XmlElement)p_objXMLDocument.SelectSingleNode("//SelEntities");
                objNodLst = objSelectElement.GetElementsByTagName("rowhead");
                objLstRow = p_objXMLDocument.CreateElement("listrow");
                      
                objLstRow = SetListrowCaseOptorgentitiesvalue(objNodLst, p_objXMLDocument, objLstRow, ref sListItemsValues);

                objSelectElement.AppendChild((XmlNode)objLstRow);
                if (sListItemsValues != "" && sListItemsValues.IndexOf("|") != -1)
                {

                    sListItemsValues = sListItemsValues.Substring(0, sListItemsValues.Length - 1);
                }
                ((XmlElement)p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems")).InnerText = sListItemsValues;
            }
            return p_objXMLDocument;
        }

        /// <summary>
        /// Load GroupDef if iGroupId 0
        /// </summary>
        /// <param name="p_objXMLDocument"></param>
        /// <param name="sTempTitle"></param>
        /// <returns></returns>
        public XmlDocument LoadGroupDefiGroupId0(XmlDocument p_objXMLDocument)
        {
            string sSQL = "";
            int iGroupId = 0;
            int iConfRec = 0;
            string strContent = "";
            XmlNode objViewEnhanceBES = null;
            XmlDocument objXml = null;
            string sTempTitle = "";

            if (iConfRec == 0)
            {
                sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                {

                    iGroupId = objDbReader != null && objDbReader.Read() ? Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1 : 1;

                }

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
                if (objViewEnhanceBES != null && objViewEnhanceBES.InnerText == "-1")
                {

                    ((XmlElement)p_objXMLDocument.SelectSingleNode("//ViewEnhanceBES")).InnerText = "yes";

                }
            }

            return p_objXMLDocument;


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
            
            string sListText = "";
            LocalCache objLocalCache = null;
            int iConfRec = 0;
            int iSuperGroupId = 0;
            List<int> lstGroupIds = new List<int>();
            string[] arrFields;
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
                    using (DbReader objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                    {
                        m_iGroupID = objDbReader != null && objDbReader.Read() ? Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1 : 1;

                    }
                }
                iSuperGroupId = m_iGroupID;
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                    SetBrokerInsurerList(p_objXMLDocument);
                    
                }



                SaveGroupDef2(p_objXMLDocument);
                if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                {
                   
                    sSQL = InsertORGSECURITYSaveGroupDef(p_objXMLDocument);


                }
                else
                {//Boeing Broker Support
                    sSQL= InsertORGSECURITYSave2GroupDef(p_objXMLDocument);
                }
                RunSql(sSQL, m_objDbConnection);

                //build user list
                sListText = p_objXMLDocument.SelectSingleNode("//UserListItems").InnerText;


                bool bInserted = false;
                if (sListText.Trim() != "")
                {
                    arrFields = sListText.Split('|');

                    if (arrFields.Length > 0)
                    {
                        lstGroupIds = ListGroupIds(iConfRec, bInserted, iSuperGroupId, arrFields);
                    }
                }

                BuildEntityMap_All(iSuperGroupId, lstGroupIds, true,true, "NEW");



                return p_objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.SaveGroupDef.Error", m_iClientId), p_objExp);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache.Dispose();
                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();
            }
        }
        private void SaveGroupDef2(XmlDocument p_objXMLDocument)
        {
            string sListText = "";
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR && g_bBoeingBrokerSupport == true && (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2"))
            {
                sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    SetBrokers(sListText);

                }

            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
            {
                SetAdjTypesList(p_objXMLDocument);

            }

            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
            {
                SetNoteTypesList(p_objXMLDocument);
            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
            {
                SetClaimTypeList(p_objXMLDocument);


            }

            CheckDuplicateUser(p_objXMLDocument, m_iGroupID);


            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
            {
                CheckAllEntitiesGroup(m_iGroupID);

            }

            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
            {
                m_sTemp = "<ALL>";
                m_bIsAllOrgEntities = true;
            }
            else
            {
                sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
                if (sListText.Trim() != "")
                {

                    SetTemp(sListText);
                }
            }
        }
        private void BuildEntityMap_All(int iSuperGroupId, List<int> lstGroupIds, bool bSetUpdatedFlag,  bool bEntitiessChanged, string sStatus)
        {
            bool bChkDefer = false;
            if (bEntitiessChanged)
                bSetUpdatedFlag = true;
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR || m_stDataBaseType == eDatabaseType.DBMS_IS_SYBASE)
                BuildEntityMap_SQLSybase(iSuperGroupId, lstGroupIds, bSetUpdatedFlag, bEntitiessChanged, sStatus);
            else if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
                BuildEntityMap_Oracle(iSuperGroupId, lstGroupIds, bSetUpdatedFlag, bEntitiessChanged, sStatus);
            else if (m_stDataBaseType == eDatabaseType.DBMS_IS_DB2)
                BuildEntityMap_DB2(iSuperGroupId, bEntitiessChanged, sStatus);

            if (m_sCheckDefer == "1")
                bChkDefer = true;
            if (bChkDefer)
            {

                if (m_objAdminDbCommand != m_objDbCommand)
                {
                    m_objDbTrans.Commit();
                    m_objAdminDbTrans.Commit();
                }
                else
                    m_objDbTrans.Commit();
            }


        }
        private void  SetBrokerInsurerList(XmlDocument p_objXMLDocument)
        {
            string sListText = "";
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2")
            {
                sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    SetBrokers(sListText);

                }
            }

            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optInsurersValue")).InnerText == "2")
            {
                sListText = p_objXMLDocument.SelectSingleNode("//InsurersListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    SetInsurers(sListText);

                }
            }
        }
        private List<int> ListGroupIds(int iConfRec,bool bInserted,int iSuperGroupId, string[] arrFields)
        {

            string sSQL = "";
            List<int> lstGroupIds = new List<int>();
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        InsertGroupMapSaveGroupDef(arrFields, i, m_iGroupID);
                        if (iConfRec != 0 || (iConfRec == 0 && !bInserted))
                        {
                            sSQL = "INSERT INTO GROUP_MAP (SUPER_GROUP_ID,GROUP_ID,DELETED_FLAG) VALUES(" + iSuperGroupId + "," + m_iGroupID + ",0)";
                            RunSql(sSQL, m_objDbConnection);
                            bInserted = true;
                            lstGroupIds.Add(m_iGroupID);
                        }
                        if (iConfRec != 0)
                            m_iGroupID++;

                    }
                }
            
            return lstGroupIds;
        }

        private void SetInsurers(string sListText)
        {
            string[] arrFields;
            int iNum = 0;
            arrFields = sListText.Split('|');
            if (arrFields.Length > 0)
            {
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                        if (m_sInsurers != "")
                            m_sInsurers += ",";
                        m_sInsurers += iNum.ToString();
                    }
                }
            }
        }
        private void SetBrokers(string sListText)
        {
            string[] arrFields;
            int iNum = 0;
            arrFields = sListText.Split('|');
            if (arrFields.Length > 0)
            {
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                        if (m_sBrokers != "")
                            m_sBrokers += ",";
                        m_sBrokers += iNum.ToString();
                    }
                }
            }
        }

        private void SetNoteTypes(string sListText)
        {
            string[] arrFields;
            int iNum = 0;
            arrFields = sListText.Split('|');
            if (arrFields.Length > 0)
            {
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                        if (m_sNoteTypes != "")
                            m_sNoteTypes += ",";
                        m_sNoteTypes += iNum.ToString();
                    }
                }
            }
        }
        private void SetNoteTypesList(XmlDocument p_objXMLDocument)
        {
            string sListText = "";

            sListText = p_objXMLDocument.SelectSingleNode("//NotesListItems").InnerText;
            if (sListText.Trim() != "")
            {
                SetNoteTypes(sListText);


            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
                m_sNoteTypes = "-" + m_sNoteTypes;
        }
        private void SetClaimTypeList(XmlDocument p_objXMLDocument)
        {
            string sListText = "";

            sListText = p_objXMLDocument.SelectSingleNode("//ClaimTypeListItems").InnerText;
            if (sListText.Trim() != "")
            {
                SetClaimType(sListText);
            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
                m_sClaimType = "-" + m_sClaimType;
        }

        private void SetAdjTypesList( XmlDocument p_objXMLDocument)
        {
            string sListText = "";
            sListText = p_objXMLDocument.SelectSingleNode("//AdjusterListItems").InnerText;
            if (sListText.Trim() != "")
            {
                SetAdjTypes(sListText);

            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                m_sAdjTypes = "-" + m_sAdjTypes;
        }
        private void SetAdjTypes(string sListText)
        {
            string[] arrFields;
            int iNum = 0;
            arrFields = sListText.Split('|');
            if (arrFields.Length > 0)
            {
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                        if (m_sAdjTypes != "")
                            m_sAdjTypes += ",";
                        m_sAdjTypes += iNum.ToString();
                    }
                }
            }
        }

        private void SetTemp(string sListText)
        {
            string[] arrFields;
            int iNum = 0;

           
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
                            if (m_sTemp != "")
                                m_sTemp += ",";
                            m_sTemp += iNum.ToString();
                        }
                    }
                }
            
            m_bIsAllOrgEntities = false;
        }
        private void SetClaimType(string sListText)
        {
            string[] arrFields;
            int iNum = 0;
            arrFields = sListText.Split('|');
            if (arrFields.Length > 0)
            {
                for (int i = 0; i < arrFields.Length; i++)
                {
                    if ((i % 2) > 0)
                    {
                        iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
                        if (m_sClaimType != "")
                            m_sClaimType += ",";
                        m_sClaimType += iNum.ToString();
                    }
                }
            }
        }

        private string InsertORGSECURITYSaveGroupDef(XmlDocument p_objXMLDocument)
        {
            string sSQL = "";
            string sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;
            if (m_bIsInsurerSupport && m_bIsBrokerSupport)
            {
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS,GROUP_INSURERS," +
                        "GROUP_ADJ_TEXT_TYPES,GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," +
                        Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sBrokers + "','" +
                        m_sInsurers + "'," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",'" + m_sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
                else
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS,GROUP_INSURERS," +
                        "GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," +
                        Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sBrokers + "','" +
                        m_sInsurers + "','" + m_sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
            }
            else
            {
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                        "GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) +
                        ",0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",'" + m_sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
                else
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES("
                        + m_iGroupID + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sTemp + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
            }

            return sSQL;
        }

        private string InsertORGSECURITYSave2GroupDef(XmlDocument p_objXMLDocument)
        {
            string sSQL = "";
            string sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;

            if (g_bBoeingBrokerSupport)
            {
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS," +
                        "GROUP_ADJ_TEXT_TYPES,GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," +
                        Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sBrokers + "'" +
                         "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",'" + m_sTemp + "','" + m_sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + m_sRestrictDiariesFlag + ")";
                }
                else
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_BROKERS," +
                        "GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," +
                        Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sBrokers + "',"
                         + "'" + m_sTemp + "','" + m_sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
            }
            else
            {
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                        "GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES(" + m_iGroupID + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) +
                        ",0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",'" + m_sTemp + "','" + m_sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
                else
                {

                    sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_DEPT,GROUP_ENTITIES,GROUP_INSURERS,DELETED_FLAG,GROUP_ENH_NOTES_TYPES,GROUP_CLAIM_TYPES,RESTRICTDIARIES_FLAG) VALUES("
                        + m_iGroupID + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",0,'" + m_sTemp + "','" + m_sInsurers + "',0" + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + m_sRestrictDiariesFlag + ")";
                }
            }
            return sSQL;
        }
        private void InsertGroupMapSaveGroupDef(string[] arrFields,int i, int iGroupId)

        {
            string sSQL = "";
            int iNum = 0;
            string sEncript1 = "";
            string sEncript2 = "";
            string sEncriptUser = "";
            iNum = Conversion.ConvertStrToInteger(arrFields[i].ToString());
            sSQL = "INSERT INTO ORG_SECURITY_USER (GROUP_ID,USER_ID) VALUES(" + m_iGroupID + "," + iNum + ")";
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

            RunSql(sSQL, m_objDbConnection);
        }
		private StringBuilder GetGroupIDs(int iGroupId)
        {
            string sSQL = "";
            StringBuilder sGroupIds = new StringBuilder();
            sSQL = "SELECT GROUP_ID FROM GROUP_MAP WHERE SUPER_GROUP_ID = " + iGroupId;
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
            {
                while (objDbReader.Read())
                {

                    sGroupIds = sGroupIds.Length > 0 ? sGroupIds.Append(", " + objDbReader[0].ToString()) : sGroupIds.Append(objDbReader[0].ToString());
                }
            }
            return sGroupIds;
        }
        public void CheckDuplicateUser(XmlDocument xmlDoc, int iGroupId)
        {
            #region local variables
            string sCurrentUserId = "";
            string sUserId = "";
            string sExistingUserId = "";
            string sSqlUserId = "";
            string[] arrCurrentUser;
            int iNumNew = 0;          
            string sSQL = string.Empty;
            StringBuilder sGroupIds = new StringBuilder();
            
            #endregion

            try
            {
                string sListTextNew = xmlDoc.SelectSingleNode("//UserListItems").InnerText;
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


                sGroupIds= GetGroupIDs(iGroupId);

                sSqlUserId = sGroupIds.Length > 0 ? "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID NOT IN (" + sGroupIds + ") AND USER_ID IN (" + sCurrentUserId + ")" : "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID<>" + iGroupId + "AND USER_ID IN (" + sCurrentUserId + ")";
                using (DbReader objReaderExistingUser = DbFactory.GetDbReader(m_sConnString, sSqlUserId))
                {
                    while (objReaderExistingUser.Read())
                    {
                        sUserId = objReaderExistingUser.GetInt32("USER_ID").ToString();
                        sExistingUserId = sExistingUserId + sUserId + ",";
                    }
                }                
                sExistingUserId = sExistingUserId.TrimEnd(',');
                if (sExistingUserId != "")
                {
                    SetsExistingGroupName();
                    if (m_bMultipleUser == true)
                    
                        throw new RMAppException("Users  '" + sExistingUserName + "'  Already Exist  in Groups(s)  '" + sExistingGroupName + "'");
                    
                    else
                        throw new RMAppException("User  '" + sExistingUserName + "'  Already Exists  in Group(s)  '" + sExistingGroupName + "'");

                }
            }
            catch(Exception)
            {
                throw;
            }
            

        }
        private void SetsExistingGroupName()
        {
            #region local variables
            string sExistingUserId = "";
            string sSqlUsername = "";
            string sExistingUser = "";
            string sExistingGroup = "";
            string sSqlGroup = "";
            int iExistingUserCount = 0;

            #endregion
            try
            {
                sSqlUsername = "SELECT FIRST_NAME,LAST_NAME FROM USER_TABLE WHERE USER_ID IN (" + sExistingUserId + ")";
                using (DbReader objReaderExistingUserName = DbFactory.GetDbReader(m_sSecurityDSN, sSqlUsername))
                {
                    while (objReaderExistingUserName.Read())
                    {
                        sExistingUser = objReaderExistingUserName.GetString("FIRST_NAME") + " " + objReaderExistingUserName.GetString("LAST_NAME");
                        sExistingUserName = sExistingUserName + sExistingUser + ",";
                        iExistingUserCount = iExistingUserCount + 1;
                    }
                    sExistingUserName = sExistingUserName.TrimEnd(',');
                }
                if (iExistingUserCount > 1)
                {
                    m_bMultipleUser = true;
                }
                sSqlGroup = "SELECT GROUP_NAME FROM ORG_SECURITY WHERE GROUP_ID IN (SELECT GROUP_ID FROM ORG_SECURITY_USER WHERE USER_ID IN (" + sExistingUserId + "))";
                using (DbReader objReaderExistingGroup = DbFactory.GetDbReader(m_sConnString, sSqlGroup))
                {
                    while (objReaderExistingGroup.Read())
                    {
                        sExistingGroup = objReaderExistingGroup.GetString("GROUP_NAME");
                        sExistingGroupName = sExistingGroupName + sExistingGroup + ",";
                    }
                    sExistingGroupName = sExistingGroupName.TrimEnd(',');
                }
            }
            catch(Exception)
            { 
                throw;
            }
        }

        private void CheckAllEntitiesGroup(int p_iGroupId)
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
            if (m_bMultipleGroups)
            {
                throw new RMAppException("There are already Groups '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
            }
            else
            {
                throw new RMAppException("There is already a Group '" + sExistingGroupName + "' with All Organizational Entities selected. Use Selected Organizational Entities and Save the Group.");
            }
        }
        public string FormatBESUserName(int iDSNId, String sMainDSN ,int iGroupID )
        {
            string sMainDbName = "";
            string sSql = "";
           
            string sUserName = "";
            int iDbId = 0;
            int iPos1 = 0;
            int iPos2 = 0;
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

                using (DbReader objReader = DbFactory.GetDbReader(m_sConnString, sSql))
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
            catch (Exception)
            {
                throw;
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
            int iGroupId = 0;            

            StringBuilder sGroupIds = new StringBuilder(); 
           
            int iSuperGroupId = 0; 
            int iConfRec = 0; 
            List<int> lstGroupIds = new List<int>(); 
            bool bUsersChanged = false;
         
            bool bEntitiessChanged = false;
            #endregion

            try
            {

                iGroupId = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//RowId")).InnerText);
                iConfRec = Conversion.ConvertStrToInteger(((XmlElement)p_objXMLDocument.SelectSingleNode("//ConfRec")).InnerText);
                m_sOveridingPassWord = ((XmlElement)p_objXMLDocument.SelectSingleNode("//PassWord")).InnerText;
                m_sOverideFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//OveridePassFlag")).InnerText;
                m_sRestrictDiariesFlag = ((XmlElement)p_objXMLDocument.SelectSingleNode("//RestrictDiariesFlag")).InnerText;

                sGroupIds = CheckUserEntites(p_objXMLDocument, iGroupId);
                if (iConfRec != 0)
                {
                    bUsersChanged = SetUsersChanged(sGroupIds, p_objXMLDocument);

                }
                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
                {
                    m_sTemp = "<ALL>";
                    m_bIsAllOrgEntities = true;
                }
                else
                {
                    bEntitiessChanged = SetEntitiessChanged(sGroupIds, p_objXMLDocument);

                 
                }
                if (iConfRec != 0 && bUsersChanged) //Do this only if users are also updated
                {
                    lstGroupIds.Clear(); //lstGroupIds will be filled with new GroupIds in the later section of code
                                         //Write entity selection info
                }
                iGroupId=   GetGroupID(iConfRec, bUsersChanged, sGroupIds);
                

                //Write out adjuster text types
                SetValusUpdateGroupDef(p_objXMLDocument,iConfRec,bUsersChanged,iGroupId, bEntitiessChanged);
                iSuperGroupId = iGroupId;


                SetListGroupIds(p_objXMLDocument,iConfRec, bUsersChanged, iSuperGroupId);
               
                bool bSetUpdatedFlag = false;
                if (iConfRec != 0 && bUsersChanged)
                    bSetUpdatedFlag = true;
              
                BuildEntityMap_All(iSuperGroupId, lstGroupIds, bSetUpdatedFlag, bEntitiessChanged, "UPDATE");
                

                arDeptList = null;

               
 
                return p_objXMLDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                m_objDbTrans.Rollback();
                m_objDbConnection.Close();
              
                m_objAdminDbTrans.Rollback();
                m_objAdminDbConnection.Close();
                throw new RMAppException(Globalization.GetString("ORGSEC.UpdateGroupDef.Error",m_iClientId), p_objExp);
            }
            finally
            {
                
                if (m_objDbConnection != null)
                    m_objDbConnection.Dispose();

               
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
                
            }
        }
        private List<int> SetListGroupIds(XmlDocument p_objXMLDocument, int iConfRec, bool bUsersChanged, int iSuperGroupId)
        {
            List<int> lstGroupIds = new List<int>() ;
            string sListText = "";
            string[] arrFields;
            sListText = p_objXMLDocument.SelectSingleNode("//UserListItems").InnerText;
            if (sListText.Trim() != "")
            {
                arrFields = sListText.Split('|');
                if (arrFields.Length > 0)
                {
                    lstGroupIds = ListGroupIds(iConfRec, bUsersChanged, iSuperGroupId, arrFields);

                }
            }
            return lstGroupIds;

        }
        private void SetValusUpdateGroupDef(XmlDocument p_objXMLDocument, int iConfRec, bool bUsersChanged, int iGroupId, bool bEntitiessChanged)
        {
            string sListText = "";
            if (bEntitiessChanged)
            {
                SetbAllOrgEntities(p_objXMLDocument);

            }
            //Write out policy brokers & insurers IFF selected and dbms is oracle
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_ORACLE)
            {
                SetBrokerInsurerList(p_objXMLDocument);
            }
            //Boeing broker Support
            if (m_stDataBaseType == eDatabaseType.DBMS_IS_SQLSRVR && g_bBoeingBrokerSupport == true && (((XmlElement)p_objXMLDocument.SelectSingleNode("//optBrokersValue")).InnerText == "2"))
            {
                sListText = p_objXMLDocument.SelectSingleNode("//BrokersListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    SetBrokers(sListText);
                }

            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optAdjTextTypesValue")).InnerText == "3")
            {
                SetAdjTypesList(p_objXMLDocument);

            }
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optEnhNoteTypesValue")).InnerText == "3")
            {
                SetNoteTypesList(p_objXMLDocument);

            }


            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "2" || ((XmlElement)p_objXMLDocument.SelectSingleNode("//optClaimTypesValue")).InnerText == "3")
            {
                SetClaimTypeList(p_objXMLDocument);
            }

            if (g_bBoeingBrokerSupport)
            {
                BoeingBrokerSupportTrue(p_objXMLDocument, iConfRec, bUsersChanged, iGroupId);

            }
            else
            {
                BoeingBrokerSupportFalse(p_objXMLDocument, iConfRec, bUsersChanged, iGroupId);


            }
        }
        private StringBuilder CheckUserEntites(XmlDocument p_objXMLDocument, int iGroupId)
        {
            StringBuilder sGroupIds;


            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
            {
                CheckAllEntitiesGroup(iGroupId);

            }
            XmlNode objIgnoreDuplicateUser = p_objXMLDocument.SelectSingleNode("//IgnoreDuplicateUser");
            if (objIgnoreDuplicateUser == null)
            {
                CheckDuplicateUser(p_objXMLDocument, iGroupId);

            }


            sGroupIds = GetGroupIDs(iGroupId);


            return sGroupIds;
        }
        private int GetGroupID(int iConfRec, bool bUsersChanged, StringBuilder sGroupIds)
        {
            int iGroupId = 0;
            string sSQL = "";
            if (iConfRec != 0 && bUsersChanged) //Do this only if users are also updated
            {
                sSQL = "UPDATE GROUP_MAP SET DELETED_FLAG = -1 WHERE SUPER_GROUP_ID = " + iGroupId;
                RunSql(sSQL, m_objDbConnection);

            }

            //GROUP_ID in ORG_SECURITY is  Super Group Id i.e. actual BES Group ID 
            if (iConfRec != 0 && bUsersChanged) //Do this only if users are also updated
            {
                sSQL = "DELETE FROM ORG_SECURITY WHERE GROUP_ID = " + iGroupId;
                RunSql(sSQL, m_objDbConnection);

            }
            sSQL = "DELETE FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
            RunSql(sSQL, m_objDbConnection);

            if (iConfRec != 0 && bUsersChanged)  // Regenerate Group_Id only if users are changed and Conf_Flag is ON
            {
                sSQL = "SELECT MAX(GROUP_ID) FROM USER_ORGSEC";
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sSecurityDSN, sSQL))
                {
                    if (objDbReader != null && objDbReader.Read())
                    {

                        iGroupId = Conversion.ConvertStrToInteger(objDbReader[0].ToString()) + 1;

                    }
                }
            }



            //GROUP_ID in USER_ORGSEC is  User Level Group Id
            sSQL = "DELETE FROM USER_ORGSEC WHERE GROUP_ID IN (" + sGroupIds + ") AND DSN_ID = " + m_sDSNId;
            RunSql(sSQL, m_objDbConnection);
            return iGroupId;

        }
        private void BoeingBrokerSupportTrue(XmlDocument p_objXMLDocument, int iConfRec, bool bUsersChanged, int iGroupId)
        {
            string sGroupName = "";
            string sSQL = "";
            sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;
            if (iConfRec != 0 && bUsersChanged)  // Group_Id was changed if users are changed and Conf_Flag is ON
            {

                sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_ENTITIES,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                        " DELETED_FLAG,GROUP_ENH_NOTES_TYPES ,GROUP_CLAIM_TYPES, RESTRICTDIARIES_FLAG ";
                if (m_sBrokers != "")
                    sSQL += ",GROUP_BROKERS";
                if (m_sInsurers != "")
                    sSQL += ",GROUP_INSURERS";
                sSQL += ") VALUES (" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",'" + m_sTemp + "'," +
                        " 0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                if (m_sBrokers != "")
                    sSQL += ",'" + m_sBrokers + "' )";
                if (m_sInsurers != "")
                    sSQL += ",'" + m_sInsurers + "' )";
            }
            else
            {

                sSQL = "UPDATE ORG_SECURITY SET GROUP_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ", GROUP_DEPT = 0, GROUP_ENTITIES = '" + m_sTemp + "'";
                if (m_sBrokers != "")
                    sSQL += ", GROUP_BROKERS = '" + m_sBrokers + "'";
                if (m_sInsurers != "")
                    sSQL += ", GROUP_INSURERS = '" + m_sInsurers + "'";
                sSQL += ", GROUP_ADJ_TEXT_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes);
                sSQL += ", GROUP_ENH_NOTES_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes);
                sSQL += ", GROUP_CLAIM_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType);
                sSQL += ", RESTRICTDIARIES_FLAG = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                sSQL += " WHERE GROUP_ID = " + iGroupId;
            }
            RunSql(sSQL, m_objDbConnection);
        }
        private void BoeingBrokerSupportFalse(XmlDocument p_objXMLDocument, int iConfRec, bool bUsersChanged, int iGroupId)
        {
            string sGroupName = "";
            string sSQL = "";
            sGroupName = ((XmlElement)p_objXMLDocument.SelectSingleNode("//GroupName")).InnerText;
            if (iConfRec != 0 && bUsersChanged)  // Group_Id was changed if users are changed and Conf_Flag is ON
            {
                sSQL = "INSERT INTO ORG_SECURITY (GROUP_ID,GROUP_NAME,GROUP_ENTITIES,GROUP_DEPT,GROUP_ADJ_TEXT_TYPES," +
                        " DELETED_FLAG,GROUP_ENH_NOTES_TYPES ,GROUP_CLAIM_TYPES, RESTRICTDIARIES_FLAG";
                if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                    sSQL += ",GROUP_BROKERS,GROUP_INSURERS";
                sSQL += ") VALUES (" + iGroupId + "," + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ",'" + m_sTemp + "'," +
                        " 0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes) + ",0," + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType) + "," + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                    sSQL += ",'" + m_sBrokers + "','" + m_sInsurers + "'";
                sSQL += ")";
            }
            else
            {

                sSQL = "UPDATE ORG_SECURITY SET GROUP_NAME = " + Claims.Common.Utilities.FormatSqlFieldValue(sGroupName) + ", GROUP_DEPT = 0, GROUP_ENTITIES = '" + m_sTemp + "'";

                if (m_bIsInsurerSupport && m_bIsBrokerSupport)
                {
                    sSQL += ", GROUP_BROKERS = '" + m_sBrokers + "'";

                    sSQL += ", GROUP_INSURERS = '" + m_sInsurers + "'";
                }

                sSQL += ", GROUP_ADJ_TEXT_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sAdjTypes);
                sSQL += ", GROUP_ENH_NOTES_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sNoteTypes);
                sSQL += ", GROUP_CLAIM_TYPES = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sClaimType);
                sSQL += ", RESTRICTDIARIES_FLAG = " + Claims.Common.Utilities.FormatSqlFieldValue(m_sRestrictDiariesFlag);
                sSQL += " WHERE GROUP_ID = " + iGroupId;
            }

            RunSql(sSQL, m_objDbConnection);
        }

        public bool SetEntitiessChanged(StringBuilder sGroupIds, XmlDocument p_objXMLDocument)
        {
            string sSQL = "";
            bool bEntitiessChanged = false;
            string sListText = "";
            List<int> lstExistingEntities = new List<int>();
            List<int> lstUpdatedEntities = new List<int>();
            StringBuilder sExistingEnt = new StringBuilder();
            m_sTemp = "";

            sSQL = "SELECT GROUP_ENTITIES FROM ORG_SECURITY WHERE GROUP_ID IN (" + sGroupIds + ")";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
            {
                while (objDbReader.Read())
                {
                    sExistingEnt = sExistingEnt.Length > 0 ? sExistingEnt.Append(", " + objDbReader[0].ToString()) : sExistingEnt.Append(objDbReader[0].ToString());

                }
            }
            foreach (string sEid in sExistingEnt.ToString().Split(','))
            {
                lstExistingEntities.Add(int.Parse(sEid));
            }
            if (lstExistingEntities.Count > 0)
                lstExistingEntities.Sort();
            sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
            if (sListText.Trim() != "")
            {
                SetTemp(sListText);
                if (lstUpdatedEntities.Count > 0)
                    lstUpdatedEntities.Sort();
            }
            if (lstExistingEntities.Count != lstUpdatedEntities.Count)
            {
                bEntitiessChanged = true;
            }
            else
            {
                bEntitiessChanged = SetUsersChanged2(bEntitiessChanged, lstExistingEntities, lstUpdatedEntities);
                             
            }
            return bEntitiessChanged;
        }

        private bool SetUsersChanged(StringBuilder sGroupIds,XmlDocument p_objXMLDocument)
        {
            bool bUsersChanged = false;
            string sSQL = "";
            string sListText = "";
            string[] arrFields;
            List<int> lstExistingUsers = new List<int>();
            List<int> lstUpdatedUsers = new List<int>();

            sSQL = "SELECT USER_ID FROM ORG_SECURITY_USER WHERE GROUP_ID IN (" + sGroupIds + ")";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
            {

                while (objDbReader.Read())
                {
                    lstExistingUsers.Add(objDbReader.GetInt(0)); //Add existing users in list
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
                bUsersChanged= SetUsersChanged2(bUsersChanged,lstExistingUsers,lstUpdatedUsers);

            }
            return bUsersChanged;
        }
        private bool SetUsersChanged2(bool bUsersChanged, List<int> lstExistingUsers, List<int> lstUpdatedUsers)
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
            return bUsersChanged;





        }
        private void SetbAllOrgEntities(XmlDocument p_objXMLDocument)
        {
            string sListText = "";
            string[] arrFields;
            if (((XmlElement)p_objXMLDocument.SelectSingleNode("//optOrgEntitiesValue")).InnerText == "1")
            {
                m_sTemp = "<ALL>";
                m_bIsAllOrgEntities = true;
            }
            else
            {
                m_sTemp = "";
                sListText = p_objXMLDocument.SelectSingleNode("//SelEntitiesListItems").InnerText;
                if (sListText.Trim() != "")
                {
                    arrFields = sListText.Split('|');
                    if (arrFields.Length > 0)
                    {
                        SetTemp(sListText);
                    }
                }
                m_bIsAllOrgEntities = false;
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
					
				
				
                sSQL = "UPDATE DATA_SOURCE_TABLE SET ORGSEC_FLAG = 0 ,CONF_FLAG = 0, DEF_BES_FLAG = 0 WHERE DSNID = " + m_sDSNId;
				RunSql(sSQL,m_objDbConnection);

                if (((XmlElement)p_objXMLDocument.SelectSingleNode("//Document/DisableBESFlag")).InnerText == "1")
                {
                    sSQL = "DELETE FROM USER_ORGSEC WHERE DSN_ID=" + m_sDSNId;
                    RunSql(sSQL, m_objDbConnection);
                }

				
			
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
			MemoryStream objMemoryStream = null;
			string sTitle = "";
			int iPos = 0;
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
            #endregion

            try
			{
                RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                sPath = objRMConfig.TempPath;
                sPath = sPath + Path.GetFileName(Path.GetRandomFileName()).Replace(".tmp", ".pdf");

                using (FileStream objFileStream = new FileStream(sPath, FileMode.Create))
                {
                    objPrintWrapper = new PrintWrapper(m_iClientId, objRMConfig.UserDataPath);
                    objPrintWrapper.StartDoc(false);
                    objPrintWrapper.SetFontGlyphFactor(1.2f);
                
                    sDate = DateTime.Now.ToShortDateString();
                    sCompanyName = UTILITY.GetClientInfo(m_sConnString, m_iClientId, configKeys, connectionStrings);
                    iPos = sCompanyName.IndexOf("\\r");
                    
                    sCompanyName = iPos != -1 ? sCompanyName.Substring(0, iPos) : string.Empty;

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

                    PrintOrgSec1(objPrintWrapper, objFileStream);
                   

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

        private void PrintOrgSec1(PrintWrapper objPrintWrapper, FileStream objFileStream)
        {
            #region local variables
            string sSQL = "";
            string sGroupName = "";           
            string sCompanyName = "";
            float dMarginWidth = 0;
            float dPageWidth = 0;
            float dPageHeight = 0;
            float dClientWidth = 0;
            string sDate = "";
            string sFooterText = "";
            float dBodyHeight = 0;
            string m_sGroupUser = "";
            #endregion

            sSQL = "SELECT * FROM ORG_SECURITY";
            using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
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

                    objPrintWrapper = PrintOrgSec3(objPrintWrapper, sGroupName, dPageWidth);

                   
                    objPrintWrapper= PrintOrgSec2(objPrintWrapper, m_sGroupUser,dMarginWidth,dPageWidth, objDbReader["GROUP_ID"].ToString());
                }
            }

            objPrintWrapper.EndDoc();
            objPrintWrapper.Save(objFileStream);
        }
        private PrintWrapper PrintOrgSec3(PrintWrapper objPrintWrapper, string sGroupName, double dPageWidth)
        {
            LocalCache objLocalCache = null;
            bool bFirst = true;
            int iPos = 0;
            string sTemp = "";
            string sAbbr = "";
            string sLname = "";
            objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);

            while (sGroupName != "")
            {
                iPos = sGroupName.IndexOf(",");

                sTemp = iPos == -1 ? sGroupName : sGroupName.Substring(0, iPos);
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

                sGroupName = iPos == -1 ? string.Empty : sGroupName.Substring(iPos + 1);
            }
            return objPrintWrapper;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objPrintWrapper"></param>
        /// <param name="m_sGroupUser"></param>
        /// <param name="dMarginWidth"></param>
        /// <param name="dPageWidth"></param>
        /// <param name="sGroupID"></param>
        /// <returns></returns>
       private PrintWrapper PrintOrgSec2(PrintWrapper objPrintWrapper, string m_sGroupUser, double dMarginWidth, double dPageWidth, string sGroupID)
        {
            string sSQL = "";
            bool bFirst = false;

                            objPrintWrapper.CurrentY += objPrintWrapper.GetTextHeight();
                            objPrintWrapper.CurrentX = 15;
                            objPrintWrapper.SetFontBold(true);
                            objPrintWrapper.PrintText("Group Users : ", true);
                            objPrintWrapper.SetFontBold(false);

            sSQL = "SELECT ORG_SECURITY_USER.* FROM ORG_SECURITY_USER INNER JOIN GROUP_MAP ON " +
                        " ORG_SECURITY_USER.GROUP_ID = GROUP_MAP.GROUP_ID WHERE GROUP_MAP.SUPER_GROUP_ID = " + sGroupID;
            using (DbReader objTempDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
            {
                bFirst = true;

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

            }
            return objPrintWrapper;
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
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("ORGSEC.IsConfRecActivate.Error", m_iClientId), p_objExp);
            }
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
        private void BuildEntityMap_SQLSybase(int p_iGroupId, List<int> p_lstGroupIds, bool p_bSetUpdatedFlag, bool p_bEntitiessChanged,string p_sStatus)
        {
            #region local variables			
            string sWhereEnhPol = string.Empty;
            StringBuilder sGroupIds = new StringBuilder(); 
            #endregion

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

                InsertBuildEntityMap_SQLSybase2( p_iGroupId);
             
                InsertBuildEntityMap_SQLSybase(p_iGroupId, p_lstGroupIds,p_sStatus,p_bSetUpdatedFlag);
          
            }
            
            if (!m_bIsAllOrgEntities)
            {
                UpdateBuildEntityMap_SQLSybase(p_iGroupId, p_sStatus, sBESSynSetting, p_bSetUpdatedFlag);
               
            }
            
		}
        /// <summary>
        /// InsertBuildEntityMap_SQLSybase
        /// </summary>
        /// <param name="p_iGroupId"></param>
        /// <param name="p_lstGroupIds"></param>
        /// <param name="p_sStatus"></param>
        /// <param name="p_bSetUpdatedFlag"></param>
        private void InsertBuildEntityMap_SQLSybase(int p_iGroupId, List<int> p_lstGroupIds, string p_sStatus, bool p_bSetUpdatedFlag)
        {
            string sSQL = "";
  

            foreach (int iUserGroupId in p_lstGroupIds)
            {
                if (m_bIsAllOrgEntities)
                {
                    sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + m_sDBOUserId + "', " + iUserGroupId + ",0)";
                }
                else
                {
                    string sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iUserGroupId);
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
        /// <summary>
        /// InsertBuildEntityMap_SQLSybase2
        /// </summary>
        /// <param name="arDeptList"></param>
        /// <param name="p_iGroupId"></param>
        private void InsertBuildEntityMap_SQLSybase2(int p_iGroupId)
        {
            string sEntry = "";
            string sPrevEntry = "";
            string sSQL = "";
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
        }

        /// <summary>
        /// UpdateBuildEntityMap_SQLSybase
        /// </summary>
        /// <param name="p_iGroupId"></param>
        /// <param name="p_sStatus"></param>
        /// <param name="sBESSynSetting"></param>
        /// <param name="p_bSetUpdatedFlag"></param>
        private void UpdateBuildEntityMap_SQLSybase(int p_iGroupId, string p_sStatus, string sBESSynSetting, bool p_bSetUpdatedFlag)
        {
          string  sSQL = string.Empty;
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
        /// <summary>
        /// BuildEntityMap for DB2
        /// </summary>
        /// <param name="p_iGroupId">Group Id</param>
        /// <param name="p_sAdjTextTypes"></param>
        private void BuildEntityMap_DB2(int p_iGroupId, bool p_bEntitiessChanged, string p_sStatus)
		{
			string sSQL = "";
			
			string sGroupId = "";
            string sSchema = "";
            string sBrokerWhere = "";
            string sTables = VIEW_TABLES + "POLICY|POLICY_ENH";

            try
            {
				

                if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                { 
                    DropBESGroup_DB2(p_iGroupId);
                
                    InsertBuildEntityMap_DB2(p_iGroupId);


                }
				if(!m_bIsAllOrgEntities)
				{
                    if (m_sAdjTypes != "")
                        sTables = sTables + "ADJUST_DATED_TEXT|";

                    sSQL = "SELECT TABSCHEMA FROM SYSCAT.TABLES WHERE TABNAME = 'SYS_PARMS' AND TYPE = 'T'";
                    using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                    {
                        if (objDbReader.Read())
                        {

                            sSchema = objDbReader["TABSCHEMA"].ToString().ToUpper();

                        }
                    }
                    BuildEntityMapCreateView2_DB2(sSchema, sGroupId, sTables);
          
                    if (m_bIsBrokerSupport && m_sBrokers != "")
                        sBrokerWhere = " AND SEC_BROKER_EID IN (" + m_sBrokers + ",0)";
                    BuildEntityMapCreateView_DB2(m_bIsBrokerSupport, m_sBrokers, sGroupId, p_iGroupId, m_sInsurers, sSchema, sBrokerWhere);
                    if (m_sAdjTypes != "")
                    {
                        BuildEntityMapCreateView3_DB2(sGroupId, sSchema);
                    }
                }
			}
		    catch(Exception)
            {
                throw;
            }
		}	
        private void BuildEntityMapCreateView3_DB2(string sGroupId, string sSchema)
        {
            string sSQL = "";
            try
            {
                sSQL = "CREATE VIEW sg" + sGroupId + ".ADJUST_DATED_TEXT AS SELECT ADJUST_DATED_TEXT.* FROM "
                                + sSchema + ".ADJUST_DATED_TEXT WHERE ";
                if (m_sAdjTypes.Substring(0, 1) == "-")
                    sSQL = sSQL + " TEXT_TYPE_CODE NOT IN (" + m_sAdjTypes.Substring(1) + ")";
                else
                    sSQL = sSQL + " TEXT_TYPE_CODE IN (" + m_sAdjTypes + ")";
                CreateView(sSQL, m_objDbConnection);
                CreateView("GRANT ALL ON sg" + sGroupId + ".ADJUST_DATED_TEXT TO USER sg" + sGroupId, m_objDbConnection);
            }
            catch(Exception)
            {
                throw;
            }

        }
        private void BuildEntityMapCreateView2_DB2(string sSchema, string sGroupId, string sTables)
        {
            string sSQL = "";
            string sTableName = "";
            try
            {
                sSQL = "SELECT TABNAME FROM SYSCAT.TABLES WHERE TABSCHEMA = '" + sSchema + "' AND TYPE = 'T' ORDER BY TABNAME";
                using (DbReader objDbReader = DbFactory.GetDbReader(m_sConnString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        sTableName = objDbReader["TABNAME"].ToString().ToUpper();
                        sSQL = "GRANT ALL ON " + sSchema + "." + sTableName + " TO USER sg" + sGroupId;
                        RunSql(sSQL, m_objDbConnection);

                        if (sTables.IndexOf(sTableName + "|") == -1 && sTableName.Substring(0, 2).ToLower() == "s_" && sTableName.Substring(0, 2).ToLower() == "m_")
                        {
                            sSQL = "SELECT TABNAME FROM SYSCAT.TABLES WHERE TABSCHEMA = 'SG" + sGroupId + "' AND TYPE = 'A' AND TABNAME = '" + sTableName + "'";
                            using (DbReader objTempDbReader = DbFactory.GetDbReader(sSQL, m_sConnString))
                            {
                                if (objTempDbReader.Read())
                                {

                                    sSQL = "CREATE ALIAS sg" + sGroupId + "." + sTableName + " FOR " + sSchema + "." + sTableName;
                                    RunSql(sSQL, m_objDbConnection);
                                    sSQL = "GRANT ALL ON sg" + sGroupId + "." + sTableName + " TO USER sg" + sGroupId;
                                    CreateView(sSQL, m_objDbConnection);
                                }
                            }
                        }
                    }

                }
            }
            catch(Exception)
            {
                throw;
            }
        }
        private void InsertBuildEntityMap_DB2(int p_iGroupId)
        {
            string sSQL = "";
            string sEntry = "";
            string sPrevEntry = "";
            string sGroupId = "";
            try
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

                sSQL = m_bIsAllOrgEntities ? "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('DBO', " + p_iGroupId + ",0)" : "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('sg" + sGroupId + "', " + p_iGroupId + ",0)";
                RunSql(sSQL, m_objDbConnection);
            }
            catch(Exception)
            {
                throw;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="m_bIsBrokerSupport"></param>
        /// <param name="p_sBrokers"></param>
        /// <param name="sGroupId"></param>
        /// <param name="p_iGroupId"></param>
        /// <param name="p_sInsurers"></param>
        /// <param name="sBrokerWhere"></param>
        /// <param name="sInsurerWhere"></param>
        public void BuildEntityMapCreateView_DB2(bool m_bIsBrokerSupport,string p_sBrokers, string sGroupId, int p_iGroupId,string p_sInsurers, string sSchema,string sBrokerWhere)
        {
          
            string sSQL = "";
            LocalCache objLocalCache = null;
            string sInsurerWhere = "";

            try
            {
               
               
                
                if (m_bIsInsurerSupport && p_sInsurers != "")
                    sInsurerWhere = " AND SEC_INSURER_EID IN (" + p_sInsurers + ",0)";
                string sOrgWhere = "SEC_DEPT_EID IN (SELECT EM.ENTITY_ID FROM ENTITY_MAP EM WHERE EM.GROUP_ID = " + p_iGroupId + ")";
                
                CreateView("CREATE VIEW sg" + sGroupId + ".CLAIM AS SELECT CLAIM.* FROM " +
                    sSchema + ".CLAIM WHERE " + sOrgWhere + sBrokerWhere + sInsurerWhere, m_objDbConnection);
                CreateView("GRANT ALL ON sg" + sGroupId + ".CLAIM TO USER sg" + sGroupId, m_objDbConnection);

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
                    "WHERE " + sOrgWhere;
                if (m_bIsBrokerSupport && p_sBrokers != "")
                    sSQL += " AND (ENTITY.ENTITY_TABLE_ID <> " + objLocalCache.GetTableId("BROKER") + " OR ENTITY.ENTITY_ID IN (" + p_sBrokers + "))";
                if (m_bIsInsurerSupport && p_sInsurers != "")
                    sSQL += " AND (ENTITY.ENTITY_TABLE_ID <> " + objLocalCache.GetTableId("INSURERS") + " OR ENTITY.ENTITY_ID IN (" + p_sInsurers + "))";
                CreateView(sSQL, m_objDbConnection);
                CreateView("GRANT ALL ON sg" + sGroupId + ".ENTITY TO USER sg" + sGroupId, m_objDbConnection);
            }
            finally
            {
                if (objLocalCache != null)
                    objLocalCache = null;
            }
           
        }
		/// <summary>
		/// BuildEntityMap for Oracle
		/// </summary>
		/// <param name="p_iGroupId">Group Id</param>
		/// <param name="p_sAdjTextTypes"></param>
        private void BuildEntityMap_Oracle(int p_iGroupId, List<int> p_lstGroupIds, bool p_bSetUpdatedFlag, bool p_bEntitiessChanged, string p_sStatus)
		{
			string sSQL = "";
           
            StringBuilder sGroupIds = new StringBuilder();

            try
            {

                foreach (int iGroupId in p_lstGroupIds)
                {
                    if (sGroupIds.Length > 0)
                        sGroupIds.Append(",");
                    sGroupIds.Append(iGroupId.ToString());
                }
                BuildEntityMap_OracleQuery(p_iGroupId, p_lstGroupIds, p_bSetUpdatedFlag, p_bEntitiessChanged, p_sStatus, sGroupIds);
               

                
            }

            catch(Exception)
            {

                throw;
               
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
        /// BuildEntityMap_OracleQuery
        /// </summary>
        private void BuildEntityMap_OracleQuery(int p_iGroupId, List<int> p_lstGroupIds, bool p_bSetUpdatedFlag, bool p_bEntitiessChanged, string p_sStatus, StringBuilder sGroupIds)
        {
           
           
            if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged)
                DropBESGroup_Oracle(p_iGroupId, sGroupIds);
            if ((sBESSynSetting.ToUpper() != "FALSE" || p_sStatus == "NEW") && p_bEntitiessChanged && m_sCheckDefer != "1")
            {
                m_objDbCommand.CommandText = "INSERT INTO ENTITY_MAP(ENTITY_ID,GROUP_ID) VALUES (0," + p_iGroupId + ")";
                RunSql(m_objDbCommand.CommandText, m_objDbConnection);


                if (!m_bIsAllOrgEntities)
                {
                    InsertENTITY_MAP(p_iGroupId);
                }
            }
            InsertENTITYMAPUSER(p_lstGroupIds, p_bSetUpdatedFlag,p_sStatus,p_iGroupId);
            

        }
        public void InsertENTITY_MAP(int p_iGroupId)
        {
            string sSQL = "";
            string sEntry = "";
            string sPrevEntry = "";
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
        /// <summary>
        /// InsertENTITYMAPUSER
        /// </summary>
        /// <param name="p_lstGroupIds"></param>
        /// <param name=""></param>
        private void InsertENTITYMAPUSER(List<int> p_lstGroupIds,bool p_bSetUpdatedFlag,string p_sStatus, int p_iGroupId)
        {
            string sSQL = "";
            foreach (int iUserGroupId in p_lstGroupIds)
            {
                if (m_bIsAllOrgEntities)
                    sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + m_sDBOUserId + "', " + iUserGroupId + ",0)";
                else
                {
                    string sEncriptUser = FormatBESUserName(Conversion.ConvertStrToInteger(m_sDSNId), m_sConnString, iUserGroupId);
                    sSQL = "INSERT INTO ENTITY_MAP_USER (USER_NAME,GROUP_ID,DEPT_EID) VALUES ('" + sEncriptUser + "', " + iUserGroupId + ",0)";
                }

                RunSql(sSQL, m_objDbConnection);



                if (!m_bIsAllOrgEntities && ((p_bSetUpdatedFlag || m_sOverideFlag.Trim() == "1") && (sBESSynSetting.ToUpper() == "FALSE" || p_sStatus == "NEW")))
                {
                    sSQL = "UPDATE GROUP_MAP SET UPDATED_FLAG=-1,STATUS_FLAG=0 WHERE DELETED_FLAG=0 AND SUPER_GROUP_ID=" + p_iGroupId + " AND GROUP_ID=" + iUserGroupId;
                    RunSql(sSQL, m_objDbConnection);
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
            catch (Exception)
            {
                throw;
            }
        }

		private void CreateView(string p_sSql, DbConnection p_objConnection)
		{
			try
			{
				p_objConnection.ExecuteNonQuery(p_sSql); 
			}
			catch(Exception) 
            {
                throw;
            }
		}
 
        private void RunSql(string p_sSql, DbConnection p_objConnection)
        {
            try
            {
                p_objConnection.ExecuteNonQuery(p_sSql);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("PK_ORG_SECURITY_USER"))
                {
                    return;
                }
                else
                {
                    throw;
                }
            }
        }

        private void EnumDepts(int p_iEntityId, DbConnection p_objDbConnection)
        {
            int iTableId = 0;
            string sOrgTableName = "";
            int iDeptId = 0;
            int iEntityId = 0;
            int iParentId = 0;
            string sAbbr = "";
            string sName = "";
            LocalCache objLocalCache = null;
            string sConnString = "";
            DbConnection objDbConnection = null;

            try
            {
                objLocalCache = new LocalCache(m_sConnString, m_iClientId, configKeys, connectionStrings);
                iTableId = objLocalCache.GetOrgTableId(p_iEntityId);
                
                sConnString = p_objDbConnection.ConnectionString;
                objDbConnection = DbFactory.GetDbConnection(sConnString);
                objDbConnection.Open();
                if (arDeptList.IndexOf(p_iEntityId) < 0)
                    arDeptList.Add(p_iEntityId);
                sOrgTableName = Conversion.EntityTableIdToOrgTableName(iTableId);
                int iClientID = Conversion.ConvertObjToInt(objDbConnection.ExecuteScalar(String.Format("SELECT CLIENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", sOrgTableName, p_iEntityId)), m_iClientId);
                using (DbReader objDBReader = objDbConnection.ExecuteReader(String.Format("SELECT DEPARTMENT_EID FROM ORG_HIERARCHY WHERE {0}_EID={1}", sOrgTableName, p_iEntityId)))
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

                            }
                        }
                    
                }
                
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {                
                if (objDbConnection != null)
                    objDbConnection.Dispose();

                if (objLocalCache != null)
                    objLocalCache.Dispose();
            }
        }
	}
}
