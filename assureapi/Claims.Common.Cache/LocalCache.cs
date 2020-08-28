using Claims.Cache;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Linq;

namespace Claims.Common
{
    /// <summary>
    /// This component of Common was broken out of Claims.Common to avoid a circular dependency with the Database layer code which this class consumes.
    /// This class provides a simple local in memory cache of previously requested database info (codes, etc.)
    /// </summary>
    public class LocalCache : IDisposable
    {
        /// <summary>
        /// The populate dictionary.
        /// </summary>
        private Action<string, string, Dictionary<string, string>> populateDictionary = (key, value, dictionary) => { dictionary.Add(key, value); };

        /// <summary>
        /// The format resource key.
        /// </summary>
        private Func<int, int, string, string> formatResourceKey = (pageId, reseorceType, resourceKey) => { return string.Format("{0}|^|{1}|^|{2}", pageId, reseorceType, resourceKey); };

        /// <summary>
        /// The s data separator/
        /// </summary>
        private string[] sDataSeparator = { "|^|" };

        /// <summary>
        /// The append error code.
        /// </summary>
        private Func<int, string> appendErrorCode = keyId => keyId.Equals(default(int)) ? string.Empty : string.Format("rmA-{0}", keyId);
        private bool isDisposed = false;
        protected CacheTable m_Cache = null;
        protected DynCacheTable m_DynCache = null;        
        private int m_iClientId = 0;

        /// <summary>
        /// IconfigJson Service
        /// </summary>
        public static IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        #region Properties
        /// <summary>
        /// Gets and sets Language Code
        /// </summary>
        public string LanguageCode
        {
            get;
            set;
        }

        /// <summary>
        /// Gets and sets the database connection string
        /// </summary>
        public string DbConnectionString
        {
            get;
            set;
        }
        #endregion properties

        #region Constructor Destructor
        /// <summary>
        /// Constructor to invoke datamembers
        /// </summary>
        /// <param name="connectionString">string containing the database connection string</param>
        /// <param name="p_iClientId">int containing client Identifier</param>
        public LocalCache(string connectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            this.DbConnectionString = connectionString;
            m_iClientId = p_iClientId;
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
            m_Cache = new CacheTable(connectionString, p_iClientId, configJson);
            m_DynCache = new DynCacheTable(connectionString, p_iClientId, configJson);
        }

        /// <summary>
        /// Dispose method to destroy all open
        /// managed and unmanaged resources in the class
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected method following IDisposable pattern
        /// for destroying managed and unmanaged resources
        /// </summary>
        /// <param name="disposing">boolean indicating whether or not the Dispose method was explicitly called on the class/object</param>
        protected virtual void Dispose(bool disposing)
        {

            if (!isDisposed)
            {
                if (disposing)
                {

                    if (m_Cache != null)
                    {
                        m_Cache = null;
                    }
                    if (m_DynCache != null)
                    {
                        m_DynCache = null;
                    }
                }

            }
            isDisposed = true;
        }


        /// <summary>
        /// Class destructor in the event that the Dispose method
        /// is not called on the class
        /// </summary>
        ~LocalCache()
        {
            Dispose(false);
        }
        #endregion Constructor Destructor

        #region CacheTable and DynCacheTable Property
        /// <summary>
        /// Provides Caching for codes
        /// </summary>
        /// <remarks>
        /// Cache "new" codes for performance to prevent unnecessary DataModel requests.
        /// Therefore, cache them statically (across page requests) and include the connection string in the key to ensure that you only get the ones back from the correct database even though many different databases could be in use  simultaneously on a single server.
        /// </remarks>
        protected class CacheTable
        {
            private string m_sConnectionString = string.Empty;
            private int m_iClientId = 0;
            CacheCommonFunctions objCommonFunction;

            internal CacheTable(string sConnectionString, int p_iClientId, IConfiguration configJson)
            {
                if (DbFactory.GetDatabaseType(sConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                    m_sConnectionString = GetBaseConnectionString(sConnectionString);
                else
                    m_sConnectionString = sConnectionString;
               
                m_iClientId = p_iClientId;
                objCommonFunction = new CacheCommonFunctions(configJson);
            }

            public T RetriveValue<T>(string sKey)
            {
                return objCommonFunction.RetreiveValueFromCache<T>(String.Format("{0}_m_LStaticCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }

            public bool UpdateValue<T>(string sKey, T value)
            {
                return objCommonFunction.UpdateValue2Cache<T>(String.Format("{0}_m_LStaticCache_{1}", sKey, m_sConnectionString), m_iClientId, value);
            }

            public bool ContainsKey(string sKey)
            {
                return objCommonFunction.CheckIfKeyExists(String.Format("{0}_m_LStaticCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }
            public void Add<T>(string sKey, T objValue)
            {
                objCommonFunction.AddValue2Cache(String.Format("{0}_m_LStaticCache_{1}", sKey, m_sConnectionString), m_iClientId, objValue);
            }

            public void Remove(string sKey)
            {
                objCommonFunction.RemoveValueFromCache(String.Format("{0}_m_LStaticCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }
        }

        /// <summary>
        /// DynamicCacheTable to contain ENTITY data and tables that change frequently
        /// </summary>
        protected class DynCacheTable
        {
            private string m_sConnectionString = string.Empty;
            private int m_iClientId = 0;
            CacheCommonFunctions objCommonFunction;

            internal DynCacheTable(string sConnectionString, int p_iClientId, IConfiguration configJson)
            {               
                if (DbFactory.GetDatabaseType(sConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                    m_sConnectionString = GetBaseConnectionString(sConnectionString);
                else
                    m_sConnectionString = sConnectionString;

                m_iClientId = p_iClientId;
                objCommonFunction = new CacheCommonFunctions(configJson);
            }

            public T RetriveValue<T>(string sKey)
            {
                return objCommonFunction.RetreiveValueFromCache<T>(String.Format("{0}_m_LDynamicCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }

            public bool UpdateValue<T>(string sKey, T value)
            {
                return objCommonFunction.UpdateValue2Cache<T>(String.Format("{0}_m_LDynamicCache_{1}", sKey, m_sConnectionString), m_iClientId, value);
            }

            public bool ContainsKey(object sKey)
            {
                return objCommonFunction.CheckIfKeyExists(String.Format("{0}_m_LDynamicCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }
            public void Add<T>(object sKey, T objValue)
            {
                objCommonFunction.AddValue2Cache<T>(String.Format("{0}_m_LDynamicCache_{1}", sKey, m_sConnectionString), m_iClientId, objValue);
            }

            public void Remove(object sKey)
            {
                objCommonFunction.RemoveValueFromCache(String.Format("{0}_m_LDynamicCache_{1}", sKey, m_sConnectionString), m_iClientId);
            }
        }
        #endregion CacheTable and DynCacheTable Property
        
        #region Public Functions

        /// <summary>
        /// Gets the resources for page based on PageId.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="pageName">The Page Name.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">AppSetting Keys.</param>
        /// <param name="connectionStringKeys">Connnection StringKeys.</param>
        /// <returns>dictionary value.</returns>
        public Dictionary<string, object> GetLocalResourcesByPage(string sKey, int pageId, string pageName, string userLanguageCode)
        {
            Dictionary<string, object> localResource = new Dictionary<string, object>();

            Dictionary<string, string> resourcesValuesFromDB;
            if (m_Cache.ContainsKey(sKey))
            {
                resourcesValuesFromDB = m_Cache.RetriveValue<Dictionary<string, string>>(sKey);
                SetResourceData(pageId, localResource, resourcesValuesFromDB);
            }
            else
            {
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
                string sBaseLangCode = localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
                string sSQL;
                if (pageId > 0)
                {
                    sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_ID = ~PAGEID~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                    sqlParameters.Add("PAGEID", pageId);
                    sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                    sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
                }
                else
                {
                    sSQL = "SELECT PAGE_ID, LOCAL_RESOURCE_ID, RESOURCE_KEY, RESOURCE_VALUE, RESOURCE_TYPE, LANGUAGE_ID FROM LOCAL_RESOURCE WHERE PAGE_NAME = ~PAGENAME~ AND (LANGUAGE_ID = ~USERLANGUAGECODE~ OR LANGUAGE_ID = ~BASELANGUAGECODE~)";
                    sqlParameters.Add("PAGENAME", pageName);
                    sqlParameters.Add("USERLANGUAGECODE", userLanguageCode);
                    sqlParameters.Add("BASELANGUAGECODE", sBaseLangCode);
                }

                resourcesValuesFromDB = PopulateUserLanguageDictionary(pageId, userLanguageCode, sSQL, sqlParameters, m_iClientId, localConfig, connectionStrings);
                m_Cache.Add(sKey, resourcesValuesFromDB);
                SetResourceData(pageId, localResource, resourcesValuesFromDB);
            }

            return localResource;
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="languageCode">The language code.</param>
        /// <returns></returns>
        public Dictionary<string, object> GetGlobalResources(string key, int languageCode)
        {
            Dictionary<string, object> globalResource = new Dictionary<string, object>();

            if (m_Cache.ContainsKey(key))
            {
                globalResource = m_Cache.RetriveValue<Dictionary<string, object>>(key);
            }
            else
            {
                globalResource = GetGlobalResourcesByLanguage(languageCode);
                m_Cache.Add(key, globalResource);
            }

            return globalResource;
        }

        public void Clear(int p_iClientId, IConfiguration configJson)
        {
            m_Cache = new CacheTable(this.DbConnectionString, p_iClientId, configJson);
        }

        /// <summary>
        /// Gets Code IDs
        /// </summary>
        /// <param name="shortCode">string containing the short code</param>
        /// <param name="tableName">string containing the Table Name</param>
        /// <returns>integer containing the Code ID</returns>
        /// <remarks>returns 0 for records which have NULL for Code IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public int GetCodeId(string shortCode, string tableName)
        {
            shortCode = shortCode.ToUpper();
            tableName = tableName.ToUpper();            
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("tableName", tableName.ToUpper());
            dictParams.Add("shortCode", shortCode.ToUpper());            
            string sKey = String.Format("CID_{0}_{1}", shortCode, tableName);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    return m_Cache.RetriveValue<int>(sKey);
                }
                else
                {
                    int codeId = 0;
                    string SQL = "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME=~tableName~ AND GLOSSARY.TABLE_ID=CODES.TABLE_ID AND UPPER(CODES.SHORT_CODE)=~shortCode~";
                    codeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL, dictParams), m_iClientId);
                    m_Cache.Add(sKey, codeId);
                    return codeId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets a Code ID based on a CheckStatus
        /// </summary>
        /// <param name="CheckStatus">string containing the CheckStatus</param>
        /// <returns>Code ID</returns>
        public int GetCheckStatus(string CheckStatus)
        {

            string sKey = String.Format("SID_{0}", CheckStatus);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int CodeId = 0;
                    string SQL = String.Format(@"SELECT CODE_ID  FROM CODES_TEXT WHERE upper(CODE_DESC) = '{0}'", CheckStatus);
                    CodeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, CodeId);
                    return CodeId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetTableId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets a Code ID based on a StopPayStatus
        /// </summary>
        /// <param name="StopPayStatus">string containing the CheckStatus</param>
        /// <returns>Code ID</returns>
        public int GetStopPayStatus(string StopPayStatus)
        {
            string sKey = String.Format("SPID_{0}", StopPayStatus);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int CodeId = 0;
                    string SQL = String.Format(@"SELECT CT.CODE_ID  FROM CODES_TEXT CT INNER JOIN CODES C ON CT.SHORT_CODE = C.SHORT_CODE WHERE C.Table_ID = " + this.GetTableId("STOP_PAY_STATUS") + "AND upper(CODE_DESC) = '{0}'", StopPayStatus);
                    CodeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, CodeId);
                    return CodeId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetTableId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets a Table ID based on a Table Name
        /// </summary>
        /// <param name="tableName">string containing the Table Name</param>
        /// <returns></returns>
        /// <remarks>returns a 0 for records which have NULL for Code IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public int GetTableId(string tableName)
        {
            tableName = tableName.ToUpper();
            string sKey = String.Format("TID_{0}", tableName);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int tableId = 0;                    
                    string SQL = String.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE Upper(SYSTEM_TABLE_NAME) ='{0}'", tableName);                    
                    tableId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);                    
                    if (tableId == 0)
                    {
                        if (tableName.Contains(" "))
                            tableName = tableName.Replace(" ", "_");
                        SQL = String.Format(@"SELECT TABLE_ID FROM GLOSSARY WHERE Upper(SYSTEM_TABLE_NAME) ='{0}'", tableName);
                        tableId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    }
                    m_Cache.Add(sKey, tableId);
                    return tableId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetTableId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Checks whether scriptEditor is enabled or not
        /// </summary>
        /// <returns>true is enabled, flase if disabled</returns>
        public bool IsScriptEditorEnabled()
        {
            string sKey = string.Format("SCRIPTEDITOR");
            bool bRetVal = false;
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<bool>(sKey);
                else
                {
                    string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SCRPT_EDI_FLAG'";
                    using (DbReader objReader = DbFactory.ExecuteReader(DbConnectionString, sQuery))
                    {
                        if (objReader.Read())
                        {
                            string sValue = objReader.GetString(0);
                            bRetVal = Conversion.ConvertStrToBool(sValue);
                        }
                    }
                    m_Cache.Add(sKey, bRetVal);
                    return bRetVal;
                }

            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.UpdateCacheforSystemSettings", m_iClientId), p_objException);
            }
        }

        /// <summary>
        /// Checks whether Case Management is enabled or not
        /// </summary>
        /// <returns>true is enabled, flase if disabled</returns>
        public bool IsCaseManagementEnabled()
        {
            string sKey = String.Format("CASEMGMT");
            bool bRetVal = false;
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<bool>(sKey);
                else
                {
                    string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CASE_MGT_FLAG'";
                    using (DbReader objReader = DbFactory.ExecuteReader(DbConnectionString, sQuery))
                    {
                        if (objReader.Read())
                        {
                            string sValue = Conversion.ConvertObjToStr(objReader[0]);
                            bRetVal = Conversion.ConvertStrToBool(sValue);
                        }
                    }
                    m_Cache.Add(sKey, bRetVal);
                    return bRetVal;
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.UpdateCacheforSystemSettings", m_iClientId), p_objException);
            }
        }

        /// <summary>
        /// Gets the Short Code based on the specified Code ID
        /// </summary>
        /// <param name="codeId">integer containing the Code ID from the database</param>
        /// <returns>the short code from the database</returns>
        public string GetShortCode(int codeId)
        {
            string sKey = String.Format("CID_{0}", codeId);
            const string EMPTY_DOUBLE_QUOTES = "\" \"";

            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<string>(sKey);
            else
            {
                string shortCode = string.Empty;
                string SQL = String.Format(@"SELECT SHORT_CODE FROM CODES WHERE CODE_ID={0}", codeId);
                string strShortCode = DbFactory.ExecuteScalar(this.DbConnectionString, SQL) as string;
                strShortCode = strShortCode == "\"\"" ? "\" \"" : strShortCode;

                if (!string.IsNullOrEmpty(strShortCode))
                {
                    if (!strShortCode.Equals(EMPTY_DOUBLE_QUOTES))
                        shortCode = strShortCode.Trim();
                }
                m_Cache.Add(sKey, shortCode);
                return shortCode;
            }
        }

        /// <summary>
        /// Returns width for the control
        /// </summary>
        /// <param name="sControl">Control for which width is needed</param>
        /// <returns></returns>
        public int GetWidth(string sControl)
        {
            sControl = sControl.ToUpper();
            string sKey = String.Format("WIDTH_{0}", sControl);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int iTextMLCols = 0;
                    int iTextMLRows = 0;
                    int iFreeCodeCols = 0;
                    int iFreeCodeRows = 0;
                    int iReadOnlyMemoCols = 0;
                    int iReadOnlyMemoRows = 0;
                    int iMemoCols = 0;
                    int iHtmlCols = 0;
                    int iMemoRows = 0;
                    int iHtmlRows = 0;
                    XmlDocument objDocument = null;
                    string sSQL = String.Empty;
                    string sXmlFile = string.Empty;
                    sXmlFile = RMSessionManager.GetCustomSettings(m_iClientId, localConfig, connectionStrings);
                    objDocument = new XmlDocument();
                    objDocument.LoadXml(sXmlFile);

                    SetRowCol(objDocument, ref iTextMLCols, ref iTextMLRows, "//TextML/");
                    SetRowCol(objDocument, ref iFreeCodeCols, ref iFreeCodeRows, "//FreeCode/");
                    SetRowCol(objDocument, ref iReadOnlyMemoCols, ref iReadOnlyMemoRows, "//ReadOnlyMemo/");
                    SetRowCol(objDocument, ref iMemoCols, ref iMemoRows, "//Memo/");
                    SetRowCol(objDocument, ref iHtmlCols, ref iHtmlRows, "//HtmlText/");

                    m_Cache.Add("WIDTH_TEXTML", iTextMLCols);
                    m_Cache.Add("WIDTH_FREECODE", iFreeCodeCols);
                    m_Cache.Add("WIDTH_READONLYMEMO", iReadOnlyMemoCols);
                    m_Cache.Add("WIDTH_MEMO", iMemoCols);
                    m_Cache.Add("WIDTH_HTMLTEXT", iHtmlCols);
                    m_Cache.Add("HEIGHT_TEXTML", iTextMLRows);
                    m_Cache.Add("HEIGHT_FREECODE", iFreeCodeRows);
                    m_Cache.Add("HEIGHT_READONLYMEMO", iReadOnlyMemoRows);
                    m_Cache.Add("HEIGHT_MEMO", iMemoRows);
                    m_Cache.Add("HEIGHT_HTMLTEXT", iHtmlRows);

                    return m_Cache.RetriveValue<int>(sKey);
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetWidth.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Returns height for the control
        /// </summary>
        /// <param name="sControl">Control for which height is needed</param>
        /// <returns></returns>
        public int GetHeight(string sControl)
        {
            sControl = sControl.ToUpper();
            string sKey = String.Format("HEIGHT_{0}", sControl);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int iTextMLCols = 0;
                    int iTextMLRows = 0;
                    int iFreeCodeCols = 0;
                    int iFreeCodeRows = 0;
                    int iReadOnlyMemoCols = 0;
                    int iReadOnlyMemoRows = 0;
                    int iMemoCols = 0;
                    int iMemoRows = 0;
                    int iHtmlCols = 0;
                    int iHtmlRows = 0;
                    XmlDocument objDocument = null;
                    string sSQL = String.Empty;
                    string sXmlFile = string.Empty;
                    sXmlFile = RMSessionManager.GetCustomSettings(m_iClientId, localConfig, connectionStrings);
                    objDocument = new XmlDocument();
                    objDocument.LoadXml(sXmlFile);

                    SetRowCol(objDocument, ref iTextMLCols, ref iTextMLRows, "//TextML/");
                    SetRowCol(objDocument, ref iFreeCodeCols, ref iFreeCodeRows, "//FreeCode/");
                    SetRowCol(objDocument, ref iReadOnlyMemoCols, ref iReadOnlyMemoRows, "//ReadOnlyMemo/");
                    SetRowCol(objDocument, ref iMemoCols, ref iMemoRows, "//Memo/");
                    SetRowCol(objDocument, ref iMemoCols, ref iMemoRows, "//HtmlText/");

                    m_Cache.Add("WIDTH_TEXTML", iTextMLCols);
                    m_Cache.Add("WIDTH_FREECODE", iFreeCodeCols);
                    m_Cache.Add("WIDTH_READONLYMEMO", iReadOnlyMemoCols);
                    m_Cache.Add("WIDTH_MEMO", iMemoCols);
                    m_Cache.Add("WIDTH_HTMLTEXT", iHtmlCols);
                    m_Cache.Add("HEIGHT_TEXTML", iTextMLRows);
                    m_Cache.Add("HEIGHT_FREECODE", iFreeCodeRows);
                    m_Cache.Add("HEIGHT_READONLYMEMO", iReadOnlyMemoRows);
                    m_Cache.Add("HEIGHT_MEMO", iMemoRows);
                    m_Cache.Add("HEIGHT_HTMLTEXT", iHtmlRows);

                    return m_Cache.RetriveValue<int>(sKey);
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetHeight.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// An XML is maintained in appfiles which contain field names which are 
        /// required for reports and should be selected automatically for maintaining history
        /// This function will store that xml in cache
        /// </summary>
        /// <returns></returns>
        public XmlDocument GetXmlForHistTrack()
        {
            try
            {
                if (m_Cache.ContainsKey("HistoryTrackXml"))
                {
                    XmlDocument document = new XmlDocument();
                    string xmlString = m_Cache.RetriveValue<string>("HistoryTrackXml");
                    document.LoadXml(xmlString);
                    return document;
                }
                else
                {
                    XmlDocument objDocument = null;
                    string sSQL = String.Empty;
                    string sXmlFile = string.Empty;
                    RMConfigurator objRMConfigurator = new RMConfigurator(localConfig);
                    sXmlFile = RMConfigurator.CombineFilePath(objRMConfigurator.AppFilesPath, @"HistoryTracking\MandatoryFieldsForReport.xml");

                    objDocument = new XmlDocument();
                    if (File.Exists(sXmlFile))
                    {
                        objDocument.Load(sXmlFile);
                        m_Cache.Add("HistoryTrackXml", objDocument.OuterXml);
                    }
                    return objDocument;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetXmlForHistTrack.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Updates width and height of controls in Local Cache
        /// </summary>
        /// <param name="iTextMLCols"></param>
        /// <param name="iTextMLRows"></param>
        /// <param name="iFreeCodeCols"></param>
        /// <param name="iFreeCodeRows"></param>
        /// <param name="iReadOnlyMemoCols"></param>
        /// <param name="iReadOnlyMemoRows"></param>
        /// <param name="iMemoCols"></param>
        /// <param name="iMemoRows"></param>
        public void UpdateWidthHeight(int iTextMLCols, int iTextMLRows, int iFreeCodeCols, int iFreeCodeRows, int iReadOnlyMemoCols, int iReadOnlyMemoRows, int iMemoCols, int iMemoRows)
        {
            try
            {
                if (m_Cache.ContainsKey("WIDTH_TEXTML"))
                    m_Cache.UpdateValue("WIDTH_TEXTML", iTextMLCols);
                else
                    m_Cache.Add("WIDTH_TEXTML", iTextMLCols);

                if (m_Cache.ContainsKey("WIDTH_FREECODE"))
                    m_Cache.UpdateValue("WIDTH_FREECODE", iFreeCodeCols);
                else
                    m_Cache.Add("WIDTH_FREECODE", iFreeCodeCols);

                if (m_Cache.ContainsKey("WIDTH_READONLYMEMO"))
                    m_Cache.UpdateValue("WIDTH_READONLYMEMO", iReadOnlyMemoCols);
                else
                    m_Cache.Add("WIDTH_READONLYMEMO", iReadOnlyMemoCols);

                if (m_Cache.ContainsKey("WIDTH_MEMO"))
                    m_Cache.UpdateValue("WIDTH_MEMO", iMemoCols);
                else
                    m_Cache.Add("WIDTH_MEMO", iMemoCols);

                if (m_Cache.ContainsKey("HEIGHT_TEXTML"))
                    m_Cache.UpdateValue("HEIGHT_TEXTML", iTextMLRows);
                else
                    m_Cache.Add("HEIGHT_TEXTML", iTextMLRows);

                if (m_Cache.ContainsKey("HEIGHT_FREECODE"))
                    m_Cache.UpdateValue("HEIGHT_FREECODE", iFreeCodeRows);
                else
                    m_Cache.Add("HEIGHT_FREECODE", iFreeCodeRows);

                if (m_Cache.ContainsKey("HEIGHT_READONLYMEMO"))
                    m_Cache.UpdateValue("HEIGHT_READONLYMEMO", iReadOnlyMemoRows);
                else
                    m_Cache.Add("HEIGHT_READONLYMEMO", iReadOnlyMemoRows);

                if (m_Cache.ContainsKey("HEIGHT_MEMO"))
                    m_Cache.UpdateValue("HEIGHT_MEMO", iMemoRows);
                else
                    m_Cache.Add("HEIGHT_MEMO", iMemoRows);
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.UpdateWidthHeight.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Sets control variables for columns and Rows
        /// </summary>
        /// <param name="p_objXmlDoc">xml containing data</param>
        /// <param name="iCol">variable that will contain column</param>
        /// <param name="iRow"></param>
        /// <param name="strToken"></param>
        public void SetRowCol(XmlDocument p_objXmlDoc, ref int iCol, ref int iRow, string strToken)
        {
            try
            {
                if (p_objXmlDoc.SelectSingleNode(strToken + "Width").InnerText != "" ||
                    p_objXmlDoc.SelectSingleNode(strToken + "Width") != null)
                {
                    iCol = int.Parse(p_objXmlDoc.SelectSingleNode(strToken + "Width").InnerText);
                }
                else
                {
                    iCol = int.Parse(p_objXmlDoc.SelectSingleNode(strToken + "Width").Attributes["default"].Value);
                }

                if (p_objXmlDoc.SelectSingleNode(strToken + "Height").InnerText != "" ||
                    p_objXmlDoc.SelectSingleNode(strToken + "Height") != null)
                {
                    iRow = int.Parse(p_objXmlDoc.SelectSingleNode(strToken + "Height").InnerText);
                }
                else
                {
                    iRow = int.Parse(p_objXmlDoc.SelectSingleNode(strToken + "Height").Attributes["default"].Value);
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.SetRowCol.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// The function updates the cache when any setting is updated in the cache
        /// </summary>
        /// <param name="p_sParam_key">The key corresponding to which the value needs to be updated</param>
        /// <param name="p_bParam_Value">The Changed Value</param>
        public void UpdateCacheforSystemSettings(string p_sParam_key, string p_sParam_Value)
        {
            string sKey = String.Format("SYSINF_{0}", p_sParam_key);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                    m_Cache.UpdateValue(sKey, p_sParam_Value);
                else
                {
                    m_Cache.Add(sKey, p_sParam_Value);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(Globalization.GetString("LocalCache.UpdateCacheforSystemSettings", m_iClientId), ex);
            }
        }

        /// <summary>
        /// Gets ShortCode for State
        /// </summary>
        /// <param name="stateId">state Id</param>
        /// <returns>ShortCode for State</returns>
        public string GetStateCode(int stateId)
        {
            string sKey = string.Format("SID_{0}", stateId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    string shortCode = "";
                    string SQL = String.Format(@"SELECT STATE_ID FROM STATES WHERE STATE_ROW_ID={0}", stateId);
                    object objShortCode = DbFactory.ExecuteScalar(this.DbConnectionString, SQL);
                    if (objShortCode != null && objShortCode != System.DBNull.Value)
                        shortCode = objShortCode.ToString();
                    m_Cache.Add(sKey, shortCode);
                    return shortCode;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetStateCode.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets the Related Code ID
        /// </summary>
        /// <param name="codeId">code ID for any related codes</param>
        /// <returns>the related Code ID (if any) exists</returns>
        /// <remarks>returns a 0 for records which have NULL for related Code IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public int GetRelatedCodeId(int codeId)
        {
            string sKey = String.Format("RID_{0}", codeId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int relCode = 0;
                    string SQL = String.Format(@"SELECT RELATED_CODE_ID FROM CODES WHERE CODE_ID={0}", codeId);
                    relCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, relCode);
                    return relCode;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetRelatedCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets Line of business short code for Related LOB Code Id
        /// </summary>
        /// <param name="codeId">Related LOB Code Id</param>
        /// <returns>Line of business short code for Related LOB Code Id</returns>
        public int GetRelatedLOBCodeId(int codeId)
        {
            string sKey = String.Format("RLOBID_{0}", codeId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int relLOBCode = 0;
                    string SQL = String.Format(@"SELECT LINE_OF_BUS_CODE FROM CODES WHERE CODE_ID={0}", codeId);
                    relLOBCode = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, relLOBCode);
                    return relLOBCode;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetRelatedCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Removes Line of business short code for Related LOB Code Id from cache
        /// </summary>
        /// <param name="codeId">Related LOB Code Id</param>
        public void RemoveRelatedCodeId(int codeId)
        {
            string sKey = String.Format("RID_{0}", codeId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    m_Cache.Remove(sKey);
            }
            catch (Exception e)
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.RemoveRelatedCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets short code for Code Id
        /// </summary>
        /// <param name="codeId">Code Id</param>
        /// <returns>short code for Code Id</returns>
        public string GetRelatedShortCode(int codeId)
        {
            return this.GetShortCode(this.GetRelatedCodeId(codeId));
        }

        #region Fetch TableId or TableName
        /// <summary>
        ///GetTableName returns the GetCodeTableId(codeId)
        ///for a particular codeId in the CODES table.
        /// <param name="codeId">CODE_ID for which the CODE_TABLE_ID is required</param>
        /// <returns>the System Table ID (if any) exists</returns>
        /// <remarks>returns a 0 for records which have NULL for related Code IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public int GetCodeTableId(int codeId)
        {
            int tableId = default;

            try
            {
                if (codeId == 0)
                    return 0;

                string sKey = String.Format("GCTID_{0}", codeId);

                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);

                tableId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, "SELECT TABLE_ID FROM CODES WHERE CODE_ID = " + codeId), m_iClientId);
                m_Cache.Add(sKey, tableId);
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeTableId.DataError", m_iClientId), p_objException);
            }
            return tableId;
        }

        /// <summary>
        ///GetTableName returns the SYSTEM_TABLE_NAME
        ///for a particular TABLE_ID in the GLOSSARY table.
        /// </summary>
        /// <param name="p_iTableID">TABLE_ID for which the SYSTEM_TABLE_NAME is required</param>
        /// <returns>System table name</returns>
        public string GetTableName(int p_iTableID)
        {
            string sTableName = string.Empty;

            try
            {
                if (p_iTableID == 0)
                    return "";

                string sKey = String.Format("GTN_{0}", p_iTableID);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                sTableName = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, "SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = " + p_iTableID));
                m_Cache.Add(sKey, sTableName);
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetTableName.DataError", m_iClientId), p_objException);
            }
            return sTableName;
        }

        /// <summary>
        /// This function fetches the table name for the give table id.
        /// </summary>
        /// <param name="p_lTableID">Table id</param>
        /// <returns>Table name corresponding to the table id.</returns>
        public string GetUserTableName(long p_lTableID)
        {
            string sRetTable = string.Empty;

            try
            {
                if (p_lTableID == 0)
                    return sRetTable;

                string sKey = String.Format("UTN_{0}", p_lTableID);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                sRetTable = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, "SELECT TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID = " + p_lTableID + " AND LANGUAGE_CODE = 1033"));
                m_Cache.Add(sKey, sRetTable);
            }

            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("LocalCache.GetUserTable.UserTable", m_iClientId), p_objException);
            }
            return sRetTable;
        }
        #endregion Fetch TableId or TableName

        /// <summary>
        /// Gets All Parent Codes For Closed Claims
        /// </summary>
        /// <param name="p_iLOB">LOB Id</param>
        /// <param name="p_idsnId">DSN Id</param>
        /// <returns>Parent Codes For Closed Claims</returns>
        public string GetAllParentCodesForClosedClaims(int p_iLOB, int p_idsnId)
        {
            string sKey = String.Format("CODLOB_{0}{1}", p_iLOB, p_idsnId);
            string sToMatch = string.Empty;
            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<string>(sKey);
            string sSQL = "SELECT CODES.CODE_ID FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'CLAIM_STATUS' " +
                " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID  " +
                " AND CODES.CODE_ID = CODES_TEXT.CODE_ID  " +
                " AND CODES_TEXT.LANGUAGE_CODE = 1033 " +
                " AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) " +                
                " AND (CODES.LINE_OF_BUS_CODE = " + p_iLOB + " OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0)" +
                " AND C2.SHORT_CODE='C'";
            using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    sToMatch = String.Format("{0}{1},", sToMatch, Conversion.ConvertObjToStr(objReader.GetValue(0)));
                }
            }

            m_Cache.Add(sKey, sToMatch);
            return sToMatch;
        }

        /// <summary>
        /// Returns parent codes for closed events
        /// </summary>
        /// <param name="p_iLOB"></param>
        /// <param name="p_idsnId">R7 Perf Imp:Added this parameter to be able to cache this</param>
        /// <returns>comma separated code ids</returns>
        public string GetAllParentCodesForClosedEvents(int p_iLOB, int p_idsnId)
        {
            string sKey = String.Format("CODPARCLOSEDEVE_{0}{1}", p_iLOB, p_idsnId);
            string sToMatch = string.Empty;
            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<string>(sKey);

            string sSQL = "SELECT CODES.CODE_ID, C2.SHORT_CODE FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'EVENT_STATUS' " +
                " AND GLOSSARY.TABLE_ID = CODES.TABLE_ID  " +
                " AND CODES.CODE_ID = CODES_TEXT.CODE_ID  " +
                " AND CODES_TEXT.LANGUAGE_CODE = 1033 " +
                " AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) " +
                " AND (CODES.LINE_OF_BUS_CODE = " + p_iLOB + " OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) AND (CODES.ORG_GROUP_EID IS NULL OR CODES.ORG_GROUP_EID=0)" +
                " AND C2.SHORT_CODE='C'";

            using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
            {
                while (objReader.Read())
                {
                    sToMatch = String.Format("{0}{1},", sToMatch, Conversion.ConvertObjToStr(objReader.GetValue(0)));
                }
            }

            m_Cache.Add(sKey, sToMatch);
            return sToMatch;
        }

        #region Get Glossary Type Code
        /// <summary>
        /// Gets Glossary type code from Glossary table
        /// </summary>
        /// <param name="p_iTableID">Table ID</param>
        /// <returns>Glossary Type code</returns>
        public int GetGlossaryType(int p_iTableID)
        {
            string sKey = String.Format("GLSTYP_{0}", p_iTableID);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int iGlossarytype = 0;
                    string sSQL = String.Format(@"SELECT GLOSSARY_TYPE_CODE FROM GLOSSARY WHERE TABLE_ID ={0}", p_iTableID);
                    iGlossarytype = Convert.ToInt16(DbFactory.ExecuteScalar(this.DbConnectionString, sSQL));
                    m_Cache.Add(sKey, iGlossarytype);
                    return iGlossarytype;
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeDesc.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get Code Description
        /// <summary>
        /// Gets Code Description from Code Text table
        /// </summary>
        /// <param name="p_iCodeID">Code ID</param>
        /// <returns>Code Description</returns>
        public string GetCodeDesc(int p_iCodeID)
        {
            string sKey = String.Format("COD_{0}", p_iCodeID);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    string sCodeDesc = "";
                    string sSQL = String.Format(@"SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID={0}", p_iCodeID);
                    sCodeDesc = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, sSQL));
                    m_Cache.Add(sKey, sCodeDesc);
                    return sCodeDesc;
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeDesc.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get Code Description based on Language
        /// Name		: GetCodeDesc
        /// Author		: Amandeep Kaur
        /// Date Created: 11/08/2012		
        ///************************************************************
        /// Amendment History
        ///************************************************************
        /// Date Amended   *   Amendment   *    Author
        /// <summary>
        /// Gets Code Description from Code Text table using the language code and code id         
        /// </summary>
        /// <param name="p_iCodeID">Code ID</param>
        /// <returns>Code Description</returns>
        public string GetCodeDesc(int p_iCodeID, int p_iLangCode)
        {
            string sKey = string.Empty;
            if (p_iLangCode != 0)
                sKey = String.Format("COD_{0}_{1}", p_iCodeID, p_iLangCode);
            else
                sKey = string.Format("COD_{0}_{1}", p_iCodeID, localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
            try
            {
                int iLangCode = Conversion.ConvertStrToInteger(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    if (p_iLangCode == 0)
                        p_iLangCode = Conversion.ConvertStrToInteger(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                    string sSQL = String.Format(@"SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID={0} AND LANGUAGE_CODE = {1}", p_iCodeID, p_iLangCode);
                    string sCodeDesc = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, sSQL));
                    if (string.IsNullOrEmpty(sCodeDesc))
                    {
                        sSQL = String.Format(@"SELECT CODE_DESC FROM CODES_TEXT WHERE CODE_ID={0} AND LANGUAGE_CODE = {1}", p_iCodeID, iLangCode);
                        sCodeDesc = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, sSQL));
                        sKey = string.Format("COD_{0}_{1}", p_iCodeID, iLangCode);
                    }
                    m_Cache.Add(sKey, sCodeDesc);
                    return sCodeDesc;
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeDesc.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get Code information
        /// <summary>
        ///GetCodeInfo returns the SHORT_CODE, CODE_DESC
        ///for a particular CODE_ID in the CODES,CODES_TEXT table.
        /// </summary>
        /// <param name="p_iCode">CODE_ID for which the SHORT_CODE, CODE_DESC is required</param>
        /// <param name="p_ShortCode">SHORT_CODE, reference parameter to store the value</param>
        /// <param name="p_sDesc">CODE_DESC, reference parameter to store the value</param>
        /// <remarks>Short code and the description must not contain 'Comma' as it is delimiter</remarks> 
        public void GetCodeInfo(int p_iCode, ref string p_ShortCode, ref string p_sDesc)
        {
            if (!string.IsNullOrEmpty(LanguageCode))
            {
                if (LanguageCode.Length != 4) { LanguageCode = localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]; }
                GetCodeInfo(p_iCode, ref p_ShortCode, ref p_sDesc, Conversion.ConvertStrToInteger(LanguageCode));
            }
            else
            {
                p_ShortCode = string.Empty;
                p_sDesc = string.Empty;
                string sKey = String.Format("CODINF_{0}", p_iCode);

                if (p_iCode == 0)
                    return;

                try
                {
                    if (m_Cache.ContainsKey(sKey))
                    {
                        String[] sSplit = Regex.Split(m_Cache.RetriveValue<string>(sKey), ",");
                        p_ShortCode = sSplit[0];
                        
                        for (int i = 1; i < sSplit.Length; i++)
                        {
                            if (p_sDesc.Trim().Equals(""))
                                p_sDesc = sSplit[i];
                            else
                                p_sDesc += "," + sSplit[i];
                        }
                    }
                    else
                    {
                        string sSQL = String.Format(@"SELECT CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT WHERE CODES.CODE_ID = {0}" +
                                    " AND CODES.CODE_ID = CODES_TEXT.CODE_ID", p_iCode);

                        using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                        {
                            while (objReader.Read())
                            {
                                p_ShortCode = objReader.GetString("SHORT_CODE");
                                p_sDesc = objReader.GetString("CODE_DESC");
                                m_Cache.Add(sKey, p_ShortCode + "," + p_sDesc);
                            }
                        }
                    }
                }
                catch (Exception p_objEx)
                {
                    throw new DataModelException(Globalization.GetString("LocalCache.GetCodeInfo.Exception", m_iClientId), p_objEx);
                }
            }
        }

        public List<Tuple<int, string, string>> GetCodesForTable(string tableName, int languageCode)
        {
            string key = string.Empty;
            key = languageCode.Equals(default) ? string.Format("CODTBL_{0}_{1}", tableName, localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]) : string.Format("CODTBL_{0}_{1}", tableName, languageCode);
            
            if (this.m_Cache.ContainsKey(key))
                return m_Cache.RetriveValue<List<Tuple<int, string, string>>>(key);

            int codeId = default;
            string codeDescription = string.Empty;
            string shortCode = string.Empty;
            string query = "SELECT DISTINCT CODE_ID FROM GLOSSARY JOIN CODES ON GLOSSARY.TABLE_ID = CODES.TABLE_ID WHERE SYSTEM_TABLE_NAME= ~TABLENAME~";
            Dictionary<string, string> queryParameters = new Dictionary<string, string>();
            queryParameters.Add("TABLENAME", tableName);

            List<Tuple<int, string, string>> codeList = new List<Tuple<int, string, string>>();
            Tuple<int, string, string> tuple = null;
            using (DbReader reader = DbFactory.ExecuteReader(this.DbConnectionString, query, queryParameters))
            {
                while (reader.Read())
                {
                    codeId = reader.GetInt("CODE_ID");
                    this.GetCodeInfo(codeId, ref shortCode, ref codeDescription, languageCode);
                    tuple = Tuple.Create(codeId, shortCode, codeDescription);
                    codeList.Add(tuple);
                }
            }
            m_Cache.Add(key, codeList);
            return codeList;
        }


        /// <summary>
        /// GetCodeInfo returns the SHORT_CODE, CODE_DESC
        /// for a particular CODE_ID in the CODES,CODES_TEXT table depending upon the language code.
        /// </summary>
        /// <param name="p_iCode">CODE_ID for which the SHORT_CODE, CODE_DESC is required</param>
        /// <param name="p_ShortCode">SHORT_CODE, reference parameter to store the value</param>
        /// <param name="p_sDesc">CODE_DESC, reference parameter to store the value</param>
        /// <param name="p_iLangCode">LANGUAGE_CODE, language code to get the corresponding codes description</param>
        /// <remarks>Short code and the description must not contain 'Comma' as it is delimiter</remarks> 
        public void GetCodeInfo(int p_iCode, ref string p_ShortCode, ref string p_sDesc, int p_iLangCode)
        {
            p_ShortCode = string.Empty;
            p_sDesc = string.Empty;

            if (p_iCode == 0)
                return;

            string sKey = string.Empty;
            if (p_iLangCode != 0)
                sKey = String.Format("CODINF_{0}_{1}", p_iCode, p_iLangCode);
            else
                sKey = string.Format("CODINF_{0}_{1}", p_iCode, localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);

            try
            {
                int iLangCode = Conversion.ConvertStrToInteger(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                if (m_Cache.ContainsKey(sKey))
                {
                    String[] sSplit = Regex.Split(m_Cache.RetriveValue<string>(sKey), ",");

                    p_ShortCode = sSplit[0];

                    for (int i = 1; i < sSplit.Length; i++)
                    {
                        if (p_sDesc.Trim().Equals(""))
                        {
                            p_sDesc = sSplit[i];
                        }
                        else
                        {
                            p_sDesc += "," + sSplit[i];
                        }
                    }
                }
                else
                {
                    if (p_iLangCode == 0)
                    {
                        p_iLangCode = Conversion.ConvertStrToInteger(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
                    }
                    string sSQL = String.Format(@"SELECT CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT WHERE CODES.CODE_ID = {0}" +
                                " AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = {1}", p_iCode, p_iLangCode);

                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            p_ShortCode = objReader.GetString("SHORT_CODE");
                            p_sDesc = objReader.GetString("CODE_DESC");
                        }
                    }
                    if (string.IsNullOrEmpty(p_sDesc) || string.IsNullOrEmpty(p_ShortCode))
                    {
                        sSQL = String.Format(@"SELECT CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT WHERE CODES.CODE_ID = {0}" +
                                " AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = {1}", p_iCode, iLangCode);
                        using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                        {
                            while (objReader.Read())
                            {
                                p_ShortCode = objReader.GetString("SHORT_CODE");
                                p_sDesc = objReader.GetString("CODE_DESC");
                                sKey = string.Format("CODINF_{0}_{1}", p_iCode, iLangCode);
                            }
                        }
                    }
                    m_Cache.Add(sKey, p_ShortCode + "," + p_sDesc);
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeInfo.Exception", m_iClientId), p_objEx);
            }
        }
        
        //Code information for entity should be retrieved from glossary table
        /// <summary>
        ///GetCodeInfoForEntity returns the SHORT_CODE, CODE_DESC
        ///for a particular CODE_ID in the GLOSSARY table.
        /// </summary>
        /// <param name="p_iCode">CODE_ID for which the SHORT_CODE, CODE_DESC is required</param>
        /// <param name="p_ShortCode">SHORT_CODE, reference parameter to store the value</param>
        /// <param name="p_sDesc">CODE_DESC, reference parameter to store the value</param>
        /// <remarks>Short code and the description must not contain 'Comma' as it is delimiter</remarks>
        public void GetCodeInfoForEntity(int p_iCode, ref string p_ShortCode, ref string p_sDesc)
        {
            p_ShortCode = string.Empty;
            p_sDesc = string.Empty;

            if (p_iCode == 0)
                return;

            string sKey = String.Format("CODINF_{0}", p_iCode);

            try
            {
                string sSQL = String.Format(@"SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", p_iCode);
                p_sDesc = Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, sSQL));
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeInfo.Exception", m_iClientId), p_objEx);
            }

        }        
        #endregion

        #region Get system parameter information
        /// <summary>
        /// This function checks for the given system parameter in the Sys_Parms table
        /// </summary>
        /// <param name="p_sFieldName">System parameter</param>
        /// <param name="p_lCaseSen">Ref parameter containing the value corresponding to the given system parameter</param>
        public void GetSysInfo(string p_sFieldName, ref string p_sFieldValue)
        {
            string sKey = String.Format("SYSINF_{0}", p_sFieldName);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                    p_sFieldValue = m_Cache.RetriveValue<string>(sKey);
                else
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, @"SELECT * FROM SYS_PARMS"))
                    {
                        int iCntRecord = 0;

                        while (objReader.Read() && objReader.FieldCount > iCntRecord)
                        {
                            if (objReader.GetName(iCntRecord).ToUpper() == p_sFieldName.ToUpper())
                            {
                                p_sFieldValue = objReader.GetValue(iCntRecord).ToString();
                                m_Cache.Add(sKey, p_sFieldValue);
                                return;
                            }
                            iCntRecord++;
                        }
                    } 
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetSysInfo.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get system parameter information from SYS_SETTINGS
        /// <summary>
        /// This function checks for the given system parameter in the Sys_Settings table
        /// </summary>
        /// <param name="p_sFieldName">System parameter</param>
        /// <param name="p_sFieldValue">Ref parameter containing the value corresponding to the given system parameter</param>
        public void GetSystemInfo(string p_sFieldName, ref string p_sFieldValue)
        {
            string sKey = String.Format("SYSINF_{0}", p_sFieldName);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                    p_sFieldValue = m_Cache.RetriveValue<string>(sKey);
                else
                {
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, @"SELECT PARM_NAME, STR_PARM_VALUE FROM PARMS_NAME_VALUE"))
                    {
                        while (objReader.Read())
                        {
                            if (objReader.GetValue("PARM_NAME").ToString() == p_sFieldName.ToUpper())
                            {
                                p_sFieldValue = objReader.GetValue("STR_PARM_VALUE").ToString();
                                m_Cache.Add(sKey, p_sFieldValue);
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetSystemInfo.Exception", m_iClientId), p_objEx);
            }
        }

        #endregion

        #region Remove system parameter information
        /// <summary>
        /// This function remove the given key from the cache
        /// </summary>
        /// <param name="p_sFieldName">Key With full name should be passed to this function</param>
        public void RemoveAnyKeyFromCache(string p_sFieldName)
        {
            string sKey = p_sFieldName;
            try
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    m_Cache.Remove(sKey);
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.RemoveSysInfo.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get State Information
        /// <summary>
        ///GetStateInfo returns the STATE_ID,STATE_NAME
        ///for a particular STATE_ROW_ID in the STATES table.
        /// </summary>
        /// <param name="p_iState">STATE_ROW_ID for which the SHORT_CODE, CODE_DESC is required</param>
        /// <param name="p_sAbbreviation">STATE_ID, reference parameter to store the value</param>
        /// <param name="p_sName">STATE_NAME, reference parameter to store the value</param>
        public void GetStateInfo(int p_iState, ref string p_sAbbreviation, ref string p_sName)
        {
            p_sAbbreviation = string.Empty;
            p_sName = string.Empty;

            if (p_iState == 0)
                return;

            string sKey = String.Format("STATINF_{0}", p_iState);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    String[] sSplit = Regex.Split(m_Cache.RetriveValue<string>(sKey), ",");
                    p_sAbbreviation = sSplit[0];
                    p_sName = sSplit[1];
                }
                else
                {
                    string sSQL = String.Format(@"SELECT STATE_ID,STATE_NAME FROM STATES WHERE STATE_ROW_ID = {0}", p_iState);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            p_sAbbreviation = objReader.GetString("STATE_ID");
                            p_sName = objReader.GetString("STATE_NAME");
                            m_Cache.Add(sKey, p_sAbbreviation + "," + p_sName);
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetStateInfo.DataError", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Get Coverage Group Information
        /// <summary>
        /// Added by Nitin Goel, MITS 30910 for National Interstate,08/22/2013
        ///GetCoverageGroupInfo returns the Coverage Group Code,Coverage Group Description
        /// </summary>
        /// <param name="p_iCovGroupId"></param>
        /// <param name="p_sCovGroupCode"></param>
        /// <param name="p_CovGroupDesc"></param>
        public void GetCoverageGroupInfo(int p_iCovGroupId, ref string p_sCovGroupCode, ref string p_CovGroupDesc)
        {
            p_sCovGroupCode = string.Empty;
            p_CovGroupDesc = string.Empty;            
            int iLangCode = Conversion.ConvertStrToInteger(localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|')[0]);
            if (p_iCovGroupId == 0)
                return;

            string sKey = String.Format("COVGRPINF_{0}", p_iCovGroupId);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                {
                    String[] sSplit = Regex.Split(m_Cache.RetriveValue<string>(sKey), ",");
                    p_sCovGroupCode = sSplit[0];
                    p_CovGroupDesc = sSplit[1];
                }
                else
                {
                    string sSQL = String.Format(@"SELECT CG.COV_GROUP,CGT.GROUP_DESCRIPTION FROM COVERAGE_GROUP CG INNER JOIN COVERAGE_GROUP_TEXT CGT ON CG.COVERAGE_GROUP_ID = CGT.COVERAGE_GROUP_ID WHERE CG.COVERAGE_GROUP_ID = {0} AND CGT.LANGUAGE_CODE = {1}", p_iCovGroupId, iLangCode);
                    
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {

                        while (objReader.Read())
                        {
                            p_sCovGroupCode = objReader.GetString("COV_GROUP");                            
                            p_CovGroupDesc = objReader.GetString("GROUP_DESCRIPTION"); 
                            m_Cache.Add(sKey, p_sCovGroupCode + "," + p_CovGroupDesc);
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCoverageGroupInfo.DataError", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Entity information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetEntityInfo(long p_lEntityID, ref string p_sFirstName, ref string p_sLastName)
        {
            p_sFirstName = string.Empty;
            p_sLastName = string.Empty;

            if (p_lEntityID == 0)
                return;

            string sKey = String.Format("ENTINF_{0}", p_lEntityID);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                {
                    String[] sSplit = Regex.Split(m_Cache.RetriveValue<string>(sKey), ",");
                    p_sFirstName = sSplit[0];
                    p_sLastName = sSplit[1];
                }
                else
                {
                    string sSQL = String.Format(@"SELECT FIRST_NAME,LAST_NAME FROM ENTITY WHERE ENTITY_ID = {0}", p_lEntityID);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            p_sFirstName = objReader.GetValue(0).ToString();
                            p_sLastName = objReader.GetValue(1).ToString();
                            m_DynCache.Add(sKey, p_sFirstName + "," + p_sLastName);
                        }
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Claimant information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetClaimantInfo(long p_lEntityID, ref string p_sFirstName, ref string p_sLastName)
        {
            p_sFirstName = string.Empty;
            p_sLastName = string.Empty;

            if (p_lEntityID == 0)
                return;

            try
            {
                string sSQL = String.Format(@"SELECT FIRST_NAME,LAST_NAME FROM ENTITY WHERE ENTITY_ID = (SELECT CLAIMANT_EID FROM CLAIMANT WHERE CLAIMANT_ROW_ID = {0})", p_lEntityID);

                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_sFirstName = objReader.GetValue(0).ToString();
                        p_sLastName = objReader.GetValue(1).ToString();
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Adjuster information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetAdjusterInfo(long p_lEntityID, ref string p_sFirstName, ref string p_sLastName)
        {
            p_sFirstName = string.Empty;
            p_sLastName = string.Empty;

            if (p_lEntityID == 0)
                return;

            try
            {
                string sSQL = String.Format(@"SELECT FIRST_NAME,LAST_NAME FROM ENTITY WHERE ENTITY_ID = (SELECT ADJUSTER_EID FROM CLAIM_ADJUSTER WHERE ADJ_ROW_ID = {0})", p_lEntityID);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_sFirstName = objReader.GetValue(0).ToString();
                        p_sLastName = objReader.GetValue(1).ToString();
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Defendant information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetDefendantInfo(long p_lEntityID, ref string p_sFirstName, ref string p_sLastName)
        {
            p_sFirstName = string.Empty;
            p_sLastName = string.Empty;

            if (p_lEntityID == 0)
                return;
            try
            {
                string sSQL = String.Format(@"SELECT FIRST_NAME,LAST_NAME FROM ENTITY WHERE ENTITY_ID = (SELECT DEFENDANT_EID FROM DEFENDANT WHERE DEFENDANT_ROW_ID = {0})", p_lEntityID);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_sFirstName = objReader.GetValue(0).ToString();
                        p_sLastName = objReader.GetValue(1).ToString();
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Unit information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetUnitInfo(long p_lEntityID, ref string p_vMake)
        {
            p_vMake = string.Empty;

            if (p_lEntityID == 0)
                return;

            try
            {
                string sSQL = String.Format(@"SELECT VEHICLE_MAKE from UNIT_X_CLAIM WHERE UNIT_ROW_ID = " + p_lEntityID);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_vMake = objReader.GetValue(0).ToString();

                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch Subrogation information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetSubroInfo(long p_lEntityID, ref string p_sTypecode)
        {
            p_sTypecode = string.Empty;

            if (p_lEntityID == 0)
                return;

            try
            {
                string sSQL = String.Format(@"SELECT SUB_TYPE_CODE from CLAIM_X_SUBRO");
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_sTypecode = GetCodeDesc(objReader.GetInt("SUB_TYPE_CODE"));

                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Fetch PERSON INVOLVED information
        /// <summary>
        /// This function fetches the first name & last name and assigns it to the variables being passed as reference.
        /// </summary>
        /// <param name="p_lEntityID">Entity id</param>
        /// <param name="p_sFirstName">First name of the entity corresponding to the entity id</param>
        /// <param name="p_sLastName">Last name of the entity corresponding to the entity id</param>
        public void GetPersonInvolvedInfo(long p_lEntityID, ref string p_sFirstName, ref string p_sLastName)
        {
            p_sFirstName = string.Empty;
            p_sLastName = string.Empty;

            if (p_lEntityID == 0)
                return;

            try
            {
                string sSQL = String.Format(@"SELECT FIRST_NAME,LAST_NAME FROM ENTITY WHERE ENTITY_ID = (SELECT PI_EID FROM PERSON_INVOLVED WHERE PI_ROW_ID = {0})", p_lEntityID);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                {
                    while (objReader.Read())
                    {
                        p_sFirstName = objReader.GetValue(0).ToString();
                        p_sLastName = objReader.GetValue(1).ToString();
                    }
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityInfo.GetName", m_iClientId), p_objException);
            }
        }
        #endregion

        #region Get Organization information
        /// <summary>
        ///GetOrgInfo returns the ABBREVIATION, LAST_NAME
        ///for a particular ENTITY_ID in the ENTITY table.
        /// </summary>
        /// <param name="p_iEntityID">ENTITY_ID for which the ABBREVIATION, LAST_NAME is required</param>
        /// <param name="p_sAbbreviation">ABBREVIATION, reference parameter to store the value</param>
        /// <param name="p_sName">LAST_NAME, reference parameter to store the value</param>
        public void GetOrgInfo(int p_iEntityID, ref string p_sAbbreviation, ref string p_sName)
        {
            p_sAbbreviation = string.Empty;
            p_sName = string.Empty;

            if (p_iEntityID == 0)
                return;

            string sKey = String.Format("ORGINF_{0}", p_iEntityID);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                {
                    String[] sSplit = Regex.Split(m_DynCache.RetriveValue<string>(sKey), ",");
                    p_sAbbreviation = sSplit[0];
                    p_sName = sSplit[1];
                }
                else
                {
                    string sSQL = String.Format(@"SELECT ABBREVIATION,LAST_NAME FROM ENTITY WHERE ENTITY_ID = {0}", p_iEntityID);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            p_sAbbreviation = objReader.GetString("ABBREVIATION");
                            p_sName = objReader.GetString("LAST_NAME");
                            m_DynCache.Add(sKey, p_sAbbreviation + "," + p_sName);
                        }
                    }

                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetOrgInfo.DataError", m_iClientId), p_objException);
            }
        }

        /// <summary>
        ///GetParentOrgInfo returns the ABBREVIATION, LAST_NAME
        ///for a particular parent level ENTITY of the supplied Orgh EntityId.
        /// </summary>
        /// <param name="p_iEntityID">ENTITY_ID for which the ABBREVIATION, LAST_NAME is required</param>
        /// <param name="p_iParentLevel">ABBREVIATION, reference parameter to store the value</param>
        /// <param name="p_sAbbreviation">LAST_NAME, reference parameter to store the value</param>
        /// <remarks>returns a 0 for records which have NULL for Parent IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public void GetParentOrgInfo(int p_iEntityId, int p_iParentLevel, ref string p_sAbbreviation, ref string p_sName, ref int p_iParentId)
        {
            try
            {
                p_iParentId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, String.Format("SELECT {0}_EID FROM ORG_HIERARCHY WHERE DEPARTMENT_EID={1}", Conversion.EntityTableIdToOrgTableName(p_iParentLevel), p_iEntityId)), m_iClientId);
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetOrgInfo.DataError", m_iClientId), p_objException);
            }

            GetOrgInfo(p_iParentId, ref p_sAbbreviation, ref p_sName);
            return;
        }

        /// <summary>
        ///GetOrgTableId returns the Entity Table Id.
        /// </summary>
        /// <param name="p_iEntityID">ENTITY_ID for which the Table Id is required</param>
        public int GetOrgTableId(int p_iEntityID)
        {
            int iTableId = default;
            string sKey = String.Format("ORGTABLEID_{0}", p_iEntityID);

            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<int>(sKey);
                else
                {
                    string sSQL = String.Format(@"SELECT ENTITY_TABLE_ID FROM ENTITY WHERE ENTITY_ID = {0}", p_iEntityID);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL))
                    {
                        while (objReader.Read())
                        {
                            iTableId = Conversion.ConvertStrToInteger(objReader["ENTITY_TABLE_ID"].ToString());
                            m_DynCache.Add(sKey, iTableId);
                        }
                    }
                    return iTableId;
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetOrgTableId.DataError", m_iClientId), p_objException);
            }
        }

        #endregion

        #region Make a list of Codes
        /// <summary>Returns Code list for a query.
        /// e.g. return what goes in parenthesis in sql statement like "...WHERE CODE_ID IN(15,78,84,87)..."</summary>
        /// <param name="p_sSQL">Query string</param>
        /// <returns>String List</returns>
        public string GetCodeList(string p_sSQL)
        {
            string sKey = String.Format("CDLST_{0}", p_sSQL);

            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    StringBuilder sList = new StringBuilder();
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, p_sSQL))
                    {
                        while (objReader.Read())
                        {
                            if (sList.ToString() == "")
                                sList.Append(objReader.GetString(0));
                            else
                            {
                                sList.Append(",");
                                sList.Append(objReader.GetString(0));
                            }
                        }
                    }

                    m_Cache.Add(sKey, sList.ToString());
                    return sList.ToString();
                }
            }
            catch (Exception p_objExp)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeList.DataError", m_iClientId), p_objExp);
            }
        }
        #endregion

        #region Get State Row ID
        /// <summary>
        /// Gets State Row ID from States
        /// </summary>
        /// <param name="stateId">State ID</param>
        /// <returns>State Row ID</returns>
        /// <remarks>returns a 0 for records which have NULL for State Row IDs
        /// Ideally, all records, should have 0 for these additional records
        /// </remarks>
        public int GetStateRowID(string p_sStateId)
        {
            p_sStateId = p_sStateId.ToUpper();
            string sKey = String.Format("SRID_{0}", p_sStateId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int iStateRowId = 0;
                    string SQL = String.Format(@"SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID='{0}'", p_sStateId);
                    iStateRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, iStateRowId);
                    return iStateRowId;
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetStateRowID.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region Get Coverage Group ID
        /// <summary>
        /// Added by nitin goel, MITS 30910 for National Interstate deductible tracking enhancement, 08/22/2013
        /// </summary>
        /// <param name="p_sCovGroupCode"></param>
        /// <returns></returns>
        public int GetCoverageGroupID(string p_sCovGroupCode)
        {
            p_sCovGroupCode = p_sCovGroupCode.ToUpper();
            int iCovGroupId = default;
            string sKey = String.Format("COVGROUPID_{0}", p_sCovGroupCode);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    string SQL = String.Format(@"SELECT COVERAGE_GROUP_ID FROM COVERAGE_GROUP WHERE COV_GROUP='{0}'", p_sCovGroupCode);
                    iCovGroupId = DbFactory.ExecuteAsType<int>(this.DbConnectionString, SQL);
                    m_Cache.Add(sKey, iCovGroupId);
                    return iCovGroupId;
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetCoverageGroupID.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion

        #region R8 enhancment of Salvage to get AddressInFo
        public void GetAddressInFo(int p_iAddrId, ref string p_sAddr1, ref string p_sAddr2, ref string p_sAddr3, ref string p_sAddr4, ref string p_sCITY, ref string p_sCounty, ref string p_sState, ref string p_sCountry, ref string p_sZipCode)
        {
            string p_sStateAbr = string.Empty;
            string p_sStateName = string.Empty;

            try
            {
                string SQL = "SELECT ADDR1,ADDR2,ADDR3,ADDR4,CITY,COUNTY,STATE_ID,COUNTRY_CODE,ZIP_CODE FROM ADDRESS WHERE  ADDRESS_ID=" + p_iAddrId;
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                {
                    if (objReader.Read())
                    {
                        p_sAddr1 = objReader.GetString("ADDR1");
                        p_sAddr2 = objReader.GetString("ADDR2");
                        p_sAddr3 = objReader.GetString("ADDR3");
                        p_sAddr4 = objReader.GetString("ADDR4");
                        p_sCITY = objReader.GetString("CITY");
                        p_sCounty = objReader.GetString("COUNTY");
                        GetStateInfo(objReader.GetInt("STATE_ID"), ref p_sStateAbr, ref p_sStateName);
                        p_sCountry = GetCodeDesc(objReader.GetInt("COUNTRY_CODE"), m_iClientId);
                        p_sZipCode = objReader.GetString("ZIP_CODE");
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetAddrInfo.Exception", m_iClientId), p_objEx);
            }
        }
        #endregion R8 enhancment of Salvage to get AddressInFo

        #region Get Entity Details
        /// <summary>
        /// Get Entity Last Name based on Entity Id
        /// </summary>
        /// <param name="entityId">Entity Id</param>
        /// <returns>Entity Last Name</returns>
        public string GetEntityLastName(int entityId)
        {
            string sKey = String.Format("ELN_{0}", entityId);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string>(sKey);
                else
                {
                    string entityLastName = "";
                    string SQL = String.Format(@"SELECT LAST_NAME FROM ENTITY WHERE ENTITY_ID={0}", entityId);
                    entityLastName = (string)Convert.ToString(DbFactory.ExecuteScalar(this.DbConnectionString, SQL));
                    m_DynCache.Add(sKey, entityLastName);
                    return entityLastName;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityLastName.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Get Entity Last Name and First name based on Entity Id
        /// </summary>
        /// <param name="entityId">Entity Id</param>
        /// <returns>Last Name and First name</returns>
        public string GetEntityLastFirstName(int entityId)
        {
            try
            {
                string entityLastName = string.Empty;
                if (entityId > 0)
                {
                    string SQL = String.Format(@"SELECT FIRST_NAME, LAST_NAME FROM ENTITY WHERE ENTITY_ID={0}", entityId);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                    {
                        while (objReader.Read())
                        {
                            entityLastName = objReader.GetString("LAST_NAME");
                            if (objReader.GetString("FIRST_NAME") != "")
                                entityLastName = String.Format("{0}, {1}", entityLastName, objReader.GetString("FIRST_NAME"));
                        }
                    }
                    return entityLastName;
                }
                else
                    return entityLastName;
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityLastFirstName.Exception", m_iClientId), e); 
            }
        }
        
        /// <summary>
        /// The Function will give the Vehicle VIN.
        /// </summary>
        /// <param name="iUnitID">The Unique ID of the Vehicle Table</param>
        /// <returns></returns>
        public string GetUARDetailVIN(int iUnitID)
        {
            string sKey = String.Format("UAR_{0}", iUnitID);
            string sVehDesc = string.Empty, sVIN = string.Empty;
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string>(sKey);
                else
                {
                    string sUARName = string.Empty;
                    string SQL = String.Format(@"SELECT VIN, VEH_DESC FROM VEHICLE WHERE UNIT_ID={0}", iUnitID);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                    {
                        if (objReader.Read())
                        {
                            sVehDesc = objReader.GetString("VEH_DESC");
                            sVIN = objReader.GetString("VIN");
                            sUARName = sVehDesc == string.Empty ? sVIN : sVehDesc;
                            m_DynCache.Add(sKey, sUARName);
                        }
                    }

                    return sUARName;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetUARDetailVIN.Exception", m_iClientId), e); 
            }
        }
        
        /// <summary>
        /// The Function will give the Property PIN.
        /// </summary>
        /// <param name="iPropertyID">The Unique ID of the Property Table</param>
        /// <returns></returns>
        public string GetUARDetailPIN(int iPropertyID)
        {
            string sKey = String.Format("PID_{0}", iPropertyID);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string>(sKey);
                else
                {
                    string sPropertyName = string.Empty;
                    string SQL = String.Format(@"SELECT PIN FROM PROPERTY_UNIT WHERE PROPERTY_ID={0}", iPropertyID);

                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                    {
                        if (objReader.Read())
                        {
                            sPropertyName = objReader.GetString("PIN");
                            m_DynCache.Add(sKey, sPropertyName);
                        }
                    }

                    return sPropertyName;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetUARDetailPIN.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Get Abbreviation of the Entity
        /// </summary>
        /// <param name="entityId">Entity Id</param>
        /// <returns>Entity Abbreviation</returns>
        public string GetEntityAbbreviation(int entityId)
        {
            string sKey = String.Format("ELA_{0}", entityId);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string>(sKey);
                else
                {
                    string entityAbbreviation = "";
                    string SQL = String.Format(@"SELECT ABBREVIATION FROM ENTITY WHERE ENTITY_ID={0}", entityId);
                    entityAbbreviation = DbFactory.ExecuteScalar(this.DbConnectionString, SQL).ToString();
                    m_DynCache.Add(sKey, entityAbbreviation);
                    return entityAbbreviation;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetEntityLastFirstName.Exception", m_iClientId), e); 
            }
        }
        #endregion

        #region Web Link
        /// <summary>
        /// Gets Hyperlink based on LinkId
        /// </summary>
        /// <param name="iWebLinkId">WebLink Id</param>
        /// <returns>Hyperlink</returns>
        public string[] GetHyperlinkByWebLinkId(int iWebLinkId)
        {
            string sKey = String.Format("GHBW{0}", iWebLinkId);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string[]>(sKey);
                else
                {
                    string[] arrWebLinkData = new string[2];
                    string sPropertyName = string.Empty;
                    string SQL = String.Format(@"SELECT ITEM,VALUE FROM SYS_SETTINGS WHERE ROW_ID={0}", iWebLinkId);

                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                    {
                        if (objReader.Read())
                        {
                            arrWebLinkData[0] = objReader.GetString("ITEM");
                            arrWebLinkData[1] = objReader.GetString("VALUE");
                            m_DynCache.Add(sKey, arrWebLinkData);
                        }
                    }

                    return arrWebLinkData;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetHyperlinkByWebLinkId.Exception"), e); 
            }

        }

        /// <summary>
        /// Gets Hyperlink based on SuppFieldId
        /// </summary>
        /// <param name="iSuppFieldId">SuppField Id</param>
        /// <returns>Hyperlink</returns>
        public string[] GetWebLinkDataBySuppFieldId(int iSuppFieldId)
        {
            string sKey = String.Format("GWSF{0}", iSuppFieldId);
            try
            {
                if (m_DynCache.ContainsKey(sKey))
                    return m_DynCache.RetriveValue<string[]>(sKey);
                else
                {
                    string[] arrWebLinkData = new string[2];
                    string sPropertyName = string.Empty;
                    string SQL = String.Format(@" SELECT ss.ITEM , ss.VALUE FROM SUPP_DICTIONARY sd INNER JOIN SYS_SETTINGS ss ON sd.WEB_LINK_ID = ss.ROW_ID WHERE sd.FIELD_ID={0}", iSuppFieldId);

                    using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, SQL))
                    {
                        if (objReader.Read())
                        {
                            arrWebLinkData[0] = objReader.GetString("ITEM");
                            arrWebLinkData[1] = objReader.GetString("VALUE");
                            m_DynCache.Add(sKey, arrWebLinkData);
                        }
                    }

                    return arrWebLinkData;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetWebLinkDataBySuppFieldId.Exception"), e); 
            }

        }
        #endregion WebLink

        #region Get System User Full Name
        /// <summary>
        ///Get System User Full Name.
        /// </summary>
        /// <param name="userId">User Id.</param>
        /// <param name="secConnStr">Connection String for Security DB.</param>
        /// <param name="dsnId">Optional DSN Id</param>
        /// <returns>User Full Name</returns>
        public string GetSystemUserFullName(int userId, string secConnStr, int dsnId = default(int))
        {
            string userName = string.Empty;
            string query = string.Empty;
            StringBuilder sbUserName;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            try
            {
                sbUserName = new StringBuilder();
                sbUserName.Append("GSUFN_");
                sbUserName.Append(userId);
                string sKey = sbUserName.ToString();
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                dictParams.Add("userId", userId);
                query = "select last_name, first_name from user_table where user_id = ~userId~";
                if (dsnId > default(int))
                {
                    query = "select user_table.last_name, user_table.first_name from user_details_table, user_table where user_details_table.user_id = ~userId~ and dsnid = ~dsnId~ and user_details_table.user_id = user_table.user_id";
                    dictParams.Add("dsnId", dsnId);
                }

                using (DbReader objReader = DbFactory.ExecuteReader(secConnStr, query, dictParams))
                {
                    if (objReader.Read())
                    {
                        sbUserName = new StringBuilder();
                        sbUserName.Append(objReader.GetString("last_name"));
                        sbUserName.Append(string.IsNullOrEmpty(objReader.GetString("last_name")) || string.IsNullOrEmpty(objReader.GetString("first_name")) ? "": ", ");
                        sbUserName.Append(objReader.GetString("first_name"));
                        userName = sbUserName.ToString();
                    }
                }

                m_Cache.Add(sKey, userName);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetSystemLoginName.DataError", m_iClientId), p_objException);
            }
            return userName;
        }
        #endregion

        #region Get System User Login Name
        /// <summary>
        ///Get System User Login Name.
        /// </summary>
        /// <param name="userId">User Id.</param>
        /// <param name="dsnId">DSN id for the current DB.</param>
        /// <param name="secConnStr">Connection String for Security DB.</param>
        /// <param name="p_iClientId">Client Id.</param>
        /// <returns>User Login Name.</returns>
        public string GetSystemLoginName(int userId, int dsnId, string secConnStr, int p_iClientId=0)
        {
            string sTableName = string.Empty;
            object objTableName = null;
            try
            {
                string sKey = String.Format("GSLN_{0}{1}", userId, dsnId);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                objTableName = DbFactory.ExecuteScalar(secConnStr, String.Format("SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE USER_ID={0} AND DSNID={1}", userId, dsnId));
                if (objTableName != null && objTableName != System.DBNull.Value)
                    sTableName = objTableName.ToString();
                
                m_Cache.Add(sKey, sTableName);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetSystemLoginName.DataError", m_iClientId), p_objException);
            }
            return sTableName;
        }
        #endregion

        #region Get System User Login Name for list of User Ids

        /// <summary>
        /// Return the Login Names for Comma separated User Ids
        /// </summary>
        /// <param name="p_sUserIdList">Comma separated User Ids </param>
        /// <param name="p_iDsnId">DSN id for the current DB</param>
        /// <param name="p_sSecConnStr">Connection String for Security DB</param>
        /// <param name="p_iClientId">Client Id</param>
        /// <returns></returns>
        public string GetSystemLoginNames(string p_sUserIdList, int p_iDsnId, string p_sSecConnStr, int p_iClientId)
        {
            string sLoginNames = string.Empty;
            DbReader objReader = null;
            try
            {
                string sKey = String.Format("GSLN_{0}{1}", p_sUserIdList, p_iDsnId);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                using (objReader = DbFactory.ExecuteReader(p_sSecConnStr, String.Format("SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE USER_ID IN ({0}) AND DSNID={1}", p_sUserIdList, p_iDsnId)))
                {
                    while (objReader.Read())
                    {
                        sLoginNames = sLoginNames + objReader.GetValue("LOGIN_NAME") + ", ";
                    }
                }

                if (sLoginNames != string.Empty)
                    sLoginNames = sLoginNames.Substring(0, sLoginNames.Length - 2);
                m_Cache.Add(sKey, sLoginNames);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetSystemLoginNames.DataError", m_iClientId), p_objException);
            }
            return sLoginNames;
        }
        #endregion

        #region Clear Cache of Parent code for closed claims
        /// <summary>
        /// Clears the cache
        /// </summary>
        /// <param name="p_iLOB">line of business</param>
        /// <param name="p_idsnId">DSN ID </param>
        public void ClearCacheForParentCodeForClosedClaims(int p_iLOB, int p_idsnId)
        {
            string sKey = String.Format("CODLOB_{0}{1}", p_iLOB, p_idsnId);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    m_Cache.Remove(sKey);
            }
            catch (Exception e)
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.RemoveRelatedCodeId.Exception", m_iClientId), e); 
            }
        }
        #endregion

        #region Get Module Security Group Name
        /// <summary>
        /// Returns the Group Name corresponding to the entererd Group Id
        /// </summary>
        /// <param name="groupId"> The Group Id</param>
        /// <param name="dsnId"> DSN ID is passed to make the key unique across multiple DSNs</param>
        /// <returns>Module Security Group Name</returns>
        public string GetGroupName(int groupId, int dsnId)
        {
            string sTableName = string.Empty;
            object objTableName = null;
            try
            {
                string sKey = String.Format("GSGN_{0}{1}", groupId, dsnId);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                objTableName = DbFactory.ExecuteScalar(this.DbConnectionString, String.Format("SELECT GROUP_NAME from USER_GROUPS where GROUP_ID = {0}", groupId));
                if (objTableName != null && objTableName != System.DBNull.Value)
                    sTableName = objTableName.ToString();
               
                m_Cache.Add(sKey, sTableName);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetGroupName.DataError", m_iClientId), p_objException);
            }
            return sTableName;
        }
        #endregion

        #region Get Module Security Group Name
        /// <summary>
        /// Returns the Comma Separated Group Name corresponding to the entererd Comma separated Group Ids
        /// </summary>
        /// <param name="p_sGroupIdList"> The Group Id</param>
        /// <param name="p_iDsnId"> DSN ID is passed to make the key unique across multiple DSNs</param>
        /// <returns>Comma separated Module Security Group Names</returns>
        public string GetGroupNames(string p_sGroupIdList, int p_iDsnId)
        {
            string sGroupNames = string.Empty;
            DbReader objReader = null;
            try
            {
                string sKey = String.Format("GSGN_{0}{1}", p_sGroupIdList, p_iDsnId);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);

                using (objReader = DbFactory.ExecuteReader(this.DbConnectionString, String.Format("SELECT GROUP_NAME from USER_GROUPS where GROUP_ID IN ({0})", p_sGroupIdList)))
                {
                    while (objReader.Read())
                    {
                        sGroupNames = sGroupNames + objReader.GetValue("GROUP_NAME") + ", ";
                    }
                }

                if (sGroupNames != string.Empty)
                    sGroupNames = sGroupNames.Substring(0, sGroupNames.Length - 2);
                m_Cache.Add(sKey, sGroupNames);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetGroupNames.DataError", m_iClientId), p_objException);
            }
            return sGroupNames;
        }
        #endregion

        #region Get Printing Options based on Distribution Type
        /// <summary>
        /// Gets Print Options
        /// </summary>
        /// <param name="p_iDistributionType">Distribution Type</param>
        /// <returns>Print Options</returns>
        public int GetPrintOptions(int p_iDistributionType)
        {
            int iPrintOption = -1;
            DbReader objReader = null;
            try
            {
                string sKey = String.Format("GPOD_{0}", p_iDistributionType);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);

                if (p_iDistributionType != this.GetCodeId("EFT", "DISTRIBUTION_TYPE"))
                {
                    using (objReader = DbFactory.ExecuteReader(this.DbConnectionString, String.Format("SELECT PRINT_OPTION FROM CHECK_PRINT_OPTIONS WHERE DSTRBN_TYPE_CODE = ({0})", p_iDistributionType)))
                    {
                        if (objReader.Read())
                        {
                            iPrintOption = Conversion.ConvertObjToInt(objReader.GetValue("PRINT_OPTION"), m_iClientId);
                        }
                    }
                }
                else
                    iPrintOption = -999;

                m_Cache.Add(sKey, iPrintOption);
            }
            catch (Exception p_objException)
            {
                throw new Exception(Globalization.GetString("LocalCache.GetPrintOptions.DataError", m_iClientId), p_objException);
            }
            return iPrintOption;
        }
        #endregion

        /// <summary>
        /// Get Policy Interface Config Settings
        /// </summary>
        /// <param name="p_sSectionName">Section Name</param>
        /// <param name="p_sKey">Key</param>
        /// <returns>Policy Interface Config Settings</returns>
        public string GetPolicyInterfaceConfigSettings(string p_sSectionName, string p_sKey)
        {
            string sDisplayfields = string.Empty;

            try
            {
                string sKey = String.Format("PPCID_{0}{1}", p_sSectionName, p_sKey);
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    if ((p_sSectionName.CompareTo("PolicyHolderDupCheckFields") == 0 || p_sSectionName.CompareTo("AdditionalInterestDupCheckFields") == 0 || p_sSectionName.CompareTo("DriverDupCheckFields") == 0) && p_sKey == string.Empty)
                    {
                        NameValueCollection strName = RMConfigurationManager.GetNameValueSectionSettings(p_sSectionName, this.DbConnectionString, m_iClientId, localConfig);
                        foreach (string sName in strName)
                        {
                            string sValue = RMConfigurationManager.GetNameValueSectionSettings(p_sSectionName, this.DbConnectionString, m_iClientId, localConfig)[sName];
                            if (string.Equals(sValue, "TRUE", StringComparison.InvariantCultureIgnoreCase))
                            {
                                if (sDisplayfields != string.Empty)
                                    sDisplayfields = sDisplayfields + "," + sName;
                                else
                                    sDisplayfields = sName;
                            }
                        }
                    }
                    else
                        sDisplayfields = RMConfigurationManager.GetNameValueSectionSettings(p_sSectionName, this.DbConnectionString, m_iClientId, localConfig)[p_sKey];

                    return sDisplayfields;
                }
            }
            catch (Exception p_objException)
            {
                throw new DataModelException(Globalization.GetString("LocalCache.GetPolicyInterfaceConfigSettings.DataError", m_iClientId), p_objException);
            }
        }

        /// <summary>
        ///Return True if Table_Id is from Org Hierarchy
        /// </summary>
        /// <param name="p_iTableID">TABLE_ID to check if it exist in Org Hierarchy or not</param>
        /// <returns>True if Tableid is from Org Hierarchy</returns>
        public bool FromOrgHierarchy(int p_iTableID)
        {
            bool bFromOrgHierarchy = default;

            if (p_iTableID != 0)
            {
                string sTableName = GetTableName(p_iTableID);
                bFromOrgHierarchy = FromOrgHierarchy(sTableName);
            }
            return bFromOrgHierarchy;
        }

        /// <summary>
        ///Return True if System Table Name is from Org Hierarchy
        /// </summary>
        /// <param name="p_sSystemTableName">System Table Name to check if it exist in Org Hierarchy or not</param>
        /// <returns>True if System Table Name is from Org Hierarchy</returns>
        public bool FromOrgHierarchy(string p_sSystemTableName)
        {
            bool bFromOrgHierarchy = default;

            if (!string.IsNullOrEmpty(p_sSystemTableName))
            {
                p_sSystemTableName = p_sSystemTableName.ToUpper();
                switch (p_sSystemTableName)
                {
                    case "CLIENT":          //1005
                    case "COMPANY":         //1006
                    case "OPERATION":       //1007
                    case "REGION":          //1008
                    case "DIVISION":        //1009
                    case "LOCATION":        //1010
                    case "FACILITY":        //1011
                    case "DEPARTMENT":      //1012
                        bFromOrgHierarchy = true;
                        break;
                }
            }

            return bFromOrgHierarchy;
        }

        /// <summary>
        /// function to get all child from Parent base on related code id.
        /// </summary>
        /// <param name="iTableId">iTableId is Like Context.LocalCache.GetTableId("RESERVE_STATUS")</param>
        /// <param name="iCodeId">iCodeId is Like  Context.LocalCache.GetCodeId("H", "RESERVE_STATUS_PARENT")</param>
        /// <returns></returns>
        public string GetChildCodeIds(int iTableId, int iCodeId)
        {
            string sKey = String.Format("CHLDCOD_{0}{1}", iTableId, iCodeId);
            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<string>(sKey);
            else
            {
                string sbSql = string.Empty;
                StringBuilder sList = new StringBuilder();
                sbSql = string.Format("SELECT CODE_ID FROM CODES WHERE TABLE_ID = {0} AND RELATED_CODE_ID= {1}  AND DELETED_FLAG=0", iTableId, iCodeId);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sbSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        if (sList.ToString() == "")
                            sList.Append(objReader.GetValue("CODE_ID"));
                        else
                        {
                            sList.Append(",");
                            sList.Append(objReader.GetValue("CODE_ID"));
                        }
                    }

                    m_Cache.Add(sKey, sList.ToString());
                    return sList.ToString();
                }
            }
        }

        /// <summary>
        /// //Gets Short code and Description
        /// </summary>
        /// <param name="codeId">code Id</param>
        /// <param name="sTableName">Table Name</param>
        /// <returns>Short code and Description</returns>
        public string GetCode(int codeId, string sTableName)
        {
            string sKey = String.Format("FULL_CID_{0}", codeId);
            string strCode = string.Empty;
            const string EMPTY_DOUBLE_QUOTES = "\" \"";

            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<string>(sKey);
            else
            {
                string sCode = string.Empty;
                string SQL = string.Empty;
                if (DbFactory.GetDatabaseType(this.DbConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                    SQL = String.Format(@"SELECT SHORT_CODE+' '+CODE_DESC FROM CODES WHERE CODE_ID={0} AND  UPPER(CODE_TABLE)=UPPER('{1}')", codeId, sTableName);
                else
                    SQL = String.Format(@"SELECT SHORT_CODE||' '||CODE_DESC FROM CODES WHERE CODE_ID={0} AND  UPPER(CODE_TABLE)=UPPER('{1}')", codeId, sTableName);
                strCode = DbFactory.ExecuteScalar(this.DbConnectionString, SQL) as string;

                strCode = strCode == "\"\"" ? "\" \"" : strCode;
                if (!string.IsNullOrEmpty(strCode))
                {
                    if (!strCode.Equals(EMPTY_DOUBLE_QUOTES))
                    {
                        sCode = strCode.Trim();
                    }
                }
                m_Cache.Add(sKey, sCode);
                return sCode;
            }
        }

        /// <summary>
        /// Modify a string to CamelCase format
        /// </summary>
        /// <param name="s">String which has to be converted</param>
        /// <returns>CamelCase string</returns>
        public string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            char[] a = s.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }

        /// <summary>
        /// Gets Code ID for the short code
        /// </summary>
        /// <param name="shortCode">short code</param>
        /// <param name="tableName">table Name</param>
        /// <returns>Code ID</returns>
        public int GetShortCodeId(string shortCode, string tableName)
        {
            shortCode = shortCode.ToUpper();
            tableName = tableName.ToUpper();
            string sKey = String.Format("STG_CID_{0}_{1}", shortCode, tableName);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int codeId = 0;
                    string SQL = string.Format("SELECT CODE_ID FROM CODES WHERE UPPER(CODE_TABLE)=UPPER('{0}') AND SHORT_CODE=UPPER('{1}')", tableName, shortCode);
                    codeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    if (codeId != 0)
                        m_Cache.Add(sKey, codeId);
                    return codeId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// /Gets CodeId from Glossary table
        /// </summary>
        /// <param name="sShortCode">Short Code</param>
        /// <returns>Code Id</returns>
        public int GetChildCatCodeID(string sShortCode)
        {
            string sKey = String.Format("CHLDCATCOD_{0}", sShortCode);
            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<int>(sKey);
            else
            {
                int iTopCodeID = 0;
                bool bSuccess;
                string sbSql = string.Empty;
                if (DbFactory.GetDatabaseType(this.DbConnectionString) == eDatabaseType.DBMS_IS_SQLSRVR)
                    sbSql = string.Format("SELECT TOP 1 C.CODE_ID FROM GLOSSARY G INNER JOIN CODES C ON C.TABLE_ID = G.TABLE_ID INNER JOIN CODES_TEXT CT ON CT.CODE_ID = C.RELATED_CODE_ID WHERE G.SYSTEM_TABLE_NAME = 'ER_USER_CATEGORY' AND CT.SHORT_CODE = '{0}' ORDER BY C.CODE_ID", sShortCode);
                else
                    sbSql = string.Format("SELECT C.CODE_ID FROM GLOSSARY G INNER JOIN CODES C ON C.TABLE_ID = G.TABLE_ID INNER JOIN CODES_TEXT CT ON CT.CODE_ID = C.RELATED_CODE_ID WHERE G.SYSTEM_TABLE_NAME = 'ER_USER_CATEGORY' AND CT.SHORT_CODE = '{0}' AND ROWNUM = 1 ORDER BY C.CODE_ID", sShortCode);
                using (DbReader objReader = DbFactory.ExecuteReader(this.DbConnectionString, sbSql.ToString()))
                {
                    if (objReader.Read())
                        iTopCodeID = Conversion.CastToType<int>(objReader.GetValue("CODE_ID").ToString(), out bSuccess);
                    m_Cache.Add(sKey, iTopCodeID);
                    return iTopCodeID;
                }
            }
        }

        /// <summary>
        /// Gets Country code Id
        /// </summary>
        /// <param name="iStateRowId">State RowId</param>
        /// <returns>Country code Id</returns>
        public int GetCountryCodeForState(int iStateRowId)
        {
            if (iStateRowId == 0)
                return 0;

            string sKey = String.Format("STATECOUNTRY_{0}", iStateRowId);
            if (m_Cache.ContainsKey(sKey))
                return m_Cache.RetriveValue<int>(sKey);
            else
            {
                string sbSql = string.Format("SELECT COUNTRY_ID FROM STATES WHERE STATE_ROW_ID= {0} ", iStateRowId);
                string Countryshortcode = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.DbConnectionString, sbSql));
                int iCountryId = this.GetCodeId(Countryshortcode, "COUNTRY");
                m_Cache.Add(sKey, iCountryId);
                return iCountryId;
            }
        }

        /// <summary>
        /// Gets RMX Code Id
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <param name="sCodeDesc">Code Desc</param>
        /// <returns>RMX Code Id</returns>
        public int GetRMXTPMappedID(string sTableName, string sCodeDesc)
        {
            sCodeDesc = sCodeDesc.ToUpper();
            sTableName = sTableName.ToUpper();
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("tableName", sTableName.ToUpper());
            dictParams.Add("shortCode", sCodeDesc.ToUpper());
            string sKey = String.Format("CID_{0}_{1}", sCodeDesc, sTableName);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<int>(sKey);
                else
                {
                    int codeId = 0;
                    sqlQuery.AppendFormat(" (SELECT RMX_CODE_ID FROM TPI_CODE_MAPPING  where TPI_CODE_ID IN (SELECT CODE_ID FROM CODES_TEXT WHERE CODE_ID IN ( ");
                    sqlQuery.AppendFormat(" SELECT CODE_ID FROM CODES WHERE TABLE_ID IN(SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '{0}')) and code_desc = '{1}'))", sTableName, sCodeDesc);
                    codeId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.DbConnectionString, sqlQuery.ToString(), dictParams), m_iClientId);
                    m_Cache.Add(sKey, codeId);
                    return codeId;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeId.Exception", m_iClientId), e); 
            }
        }

        /// <summary>
        /// Gets Code from TPI Code Mapping Table
        /// </summary>
        /// <param name="sTableName">Table Name</param>
        /// <param name="rmxtpcodeid">Code Desc</param>
        /// <returns></returns>
        public string GetTPMappedCodedesc(string sTableName, int rmxtpcodeid)
        {
            sTableName = sTableName.ToUpper();
            StringBuilder sqlQuery = new StringBuilder();
            string sKey = String.Format("CID_{0}_{1}", rmxtpcodeid, sTableName);
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<string>(sKey);
                else
                {
                    string codedesc = string.Empty;
                    sqlQuery.AppendFormat(" SELECT CODE_DESC FROM CODES_TEXT CT ");
                    sqlQuery.AppendFormat("LEFT OUTER JOIN TPI_CODE_MAPPING TC ON TC.TPI_CODE_ID = CT.CODE_ID ");
                    sqlQuery.AppendFormat("LEFT OUTER JOIN GLOSSARY G ON G.TABLE_ID = TC.RMX_TABLE_ID ");
                    sqlQuery.AppendFormat("WHERE G.SYSTEM_TABLE_NAME = '{0}' AND TC.RMX_CODE_ID= {1}", sTableName, rmxtpcodeid);
                    codedesc = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.DbConnectionString, sqlQuery.ToString()));
                    m_Cache.Add(sKey, codedesc);
                    return codedesc;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeId.Exception", m_iClientId), e); 
            }
        }        

        /// <summary>
        /// Checks Always Validate Adress flag 
        /// </summary>      
        /// <returns>True if validate, Flase if Donot validate</returns>        
        public bool AlwaysValidateAddress()
        {
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string sKey = String.Format("VALIDATE_ADDRESS");
            try
            {
                if (m_Cache.ContainsKey(sKey))
                    return m_Cache.RetriveValue<bool>(sKey);
                else
                {
                    string SQL = "SELECT ALWAYS_VALIDATE FROM ADDRESS_VALIDATE_CONFIG";
                    bool _alwaysvalidateaddress = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(this.DbConnectionString, SQL), m_iClientId);
                    m_Cache.Add(sKey, _alwaysvalidateaddress);
                    return _alwaysvalidateaddress;
                }
            }
            catch (Exception e) 
            { 
                throw new DataModelException(Globalization.GetString("LocalCache.GetCodeId.Exception", m_iClientId), e); 
            }
        }

        public Hashtable GetSecurityHashTable(int groupId)
        {
            Hashtable ret = new Hashtable();
            try
            {
                string sKey = $"FUNC_ID_{groupId}";
                if (m_Cache.ContainsKey(sKey))
                {
                    return m_Cache.RetriveValue<Hashtable>(sKey);
                }

                string sSQL = "SELECT FUNC_ID FROM GROUP_PERMISSIONS where GROUP_ID =~groupId~";
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>
                {
                    { "groupId", groupId }
                };

                using DbReader reader = DbFactory.ExecuteReader(this.DbConnectionString, sSQL, sqlParameters);
                do
                {
                    try { ret.Add(reader.GetInt("FUNC_ID"), true); }
                    catch (Exception) {; }
                }
                while (reader.Read());

                m_Cache.Add(sKey, ret);
            }
            catch (Exception e)
            {
                throw new SecuritySettingException(Globalization.GetString("UserLogin.PopulateSecurityHashTable.CannotGetSecSettings", m_iClientId), e);
            }

            return ret;
        }

        #endregion Public Functions

        #region Private functions

        /// <summary>
        /// Get Base Connection String through pattern matching
        /// </summary>
        /// <param name="strConnectionString">Connection String</param>
        /// <returns>Base Connection string</returns>
        private static string GetBaseConnectionString(string strConnectionString)
        {
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string GROUP_NAME = "CONN_STR_VALUE";

            Match regExMatch = Regex.Match(strConnectionString, strRegExpr, RegexOptions.IgnoreCase);
            string strMatchValue = regExMatch.Groups[GROUP_NAME].Value;
            return strMatchValue;
        }

        /// <summary>
        /// Populates the user language dictionary.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="userLanguageCode">The user language code.</param>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <param name="sqlParameters">The SQL parameters.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns></returns>
        private Dictionary<string, string> PopulateUserLanguageDictionary(int pageId, string userLanguageCode, string sqlQuery, Dictionary<string, object> sqlParameters, int clientId, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            Dictionary<string, string> languageCodes = new Dictionary<string, string>();
            Dictionary<string, string> baseLanguageCodes = new Dictionary<string, string>();
            string sBaseLangCode = configKeys.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string isShowErrorCode = configKeys.GetValue<string>("ShowErrorCode");
            string resourceKey = string.Empty;
            string resourceValue = string.Empty;
            bool success = default(bool);
            string viewConnectionString = string.Empty;
            try
            {
                viewConnectionString = connectionStringKeys.ViewDataSource;
                using (DbReader reader = DbFactory.ExecuteReader(viewConnectionString, sqlQuery, sqlParameters))
                {
                    while (reader.Read())
                    {
                        if (pageId.Equals(default(int)))
                        {
                            pageId = reader.GetInt("PAGE_ID");
                        }

                        resourceKey = formatResourceKey(pageId, reader.GetInt("RESOURCE_TYPE"), reader.GetString("RESOURCE_KEY"));
                        resourceValue = reader.GetInt("RESOURCE_TYPE").Equals(1) ?
                            string.Format("{0}:{1}", appendErrorCode(reader.GetInt("LOCAL_RESOURCE_ID")), reader.GetString("RESOURCE_VALUE")) :
                            reader.GetString("RESOURCE_VALUE");
                        if (isShowErrorCode.ToUpper() != "TRUE")
                        {
                            if (resourceValue.StartsWith("rmA-"))
                            {
                                resourceValue = resourceValue.Substring(resourceValue.IndexOf(":") + 1);
                            }
                        }

                        populateDictionary(resourceKey, resourceValue, reader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                    }
                }

                if (pageId.Equals(63))
                {
                    string sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE,LANGUAGE_ID FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY IN ('AlreadyOpenedZone','sevenTabAlreadyOpened','threeTabAlreadyOpened')", userLanguageCode);

                    using (DbReader reader = DbFactory.GetDbReader(viewConnectionString, sSQL))
                    {
                        while (reader.Read())
                        {
                            resourceKey = formatResourceKey(pageId, reader.GetInt("RESOURCE_TYPE"), reader.GetString("RESOURCE_KEY"));
                            if (isShowErrorCode.ToUpper() == "TRUE")
                            {
                                resourceValue = string.Format("{0}:{1}", appendErrorCode(reader.GetInt("GLOBAL_RESOURCE_ID")), reader.GetString("RESOURCE_VALUE"));
                            }
                            else
                            {
                                resourceValue = reader.GetString("RESOURCE_VALUE");
                            }

                            populateDictionary(resourceKey, resourceValue, reader.GetInt("LANGUAGE_ID").Equals(Conversion.CastToType<int>(userLanguageCode, out success)) ? languageCodes : baseLanguageCodes);
                        }
                    }
                }

                baseLanguageCodes.ToList().FindAll(x => !languageCodes.ContainsKey(x.Key)).ForEach(keyPair => { languageCodes.Add(keyPair.Key, keyPair.Value); });
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return languageCodes;
        }

        /// <summary>
        /// Gets the global resources by language.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configKeys">The configuration keys.</param>
        /// <param name="connectionStringKeys">The connection string keys.</param>
        /// <returns></returns>
        private Dictionary<string, object> GetGlobalResourcesByLanguage(int languageCode)
        {
            Dictionary<string, object> globalResource = new Dictionary<string, object>();
            string baseLanguageCode = localConfig.GetValue<string>("RMABaseLangCodeWithCulture").Split('|').First();
            string showErrorCode = localConfig.GetValue<string>("ShowErrorCode");
            try
            {
                string sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", languageCode);
                using (DbReader reader = DbFactory.GetDbReader(connectionStrings.ViewDataSource, sSQL))
                {
                    while (reader.Read())
                    {
                        if (reader.GetInt32("RESOURCE_TYPE") == 0)
                        {
                            globalResource.Add(
                               reader.GetString("RESOURCE_KEY"), new Resource()
                               {
                                   Description = reader.GetString("RESOURCE_VALUE"),
                                   Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                               });
                        }
                        else
                        {
                            if (showErrorCode.ToUpper() == "TRUE")
                            {
                                globalResource.Add(
                                  reader.GetString("RESOURCE_KEY"), new Resource()
                                  {
                                      Description = AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE"),
                                      Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                                  });
                            }
                            else
                            {
                                globalResource.Add(
                                  reader.GetString("RESOURCE_KEY"), new Resource()
                                  {
                                      Description = reader.GetString("RESOURCE_VALUE"),
                                      Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                                  });
                            }
                        }
                    }
                }

                if (globalResource.Count == 0)
                {
                    sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", baseLanguageCode);
                    using (DbReader reader = DbFactory.GetDbReader(connectionStrings.ViewDataSource, sSQL))
                    {
                        while (reader.Read())
                        {
                            if (reader.GetInt32("RESOURCE_TYPE") == 0)
                            {
                                globalResource.Add(
                              reader.GetString("RESOURCE_KEY"), new Resource()
                              {
                                  Description = reader.GetString("RESOURCE_VALUE"),
                                  Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                              });
                            }
                            else
                            {
                                StringComparer strInvCmp = StringComparer.InvariantCultureIgnoreCase;
                                globalResource.Add(
                              reader.GetString("RESOURCE_KEY"), new Resource()
                              {
                                  Description = strInvCmp.Equals(showErrorCode, "TRUE") ? AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE") : reader.GetString("RESOURCE_VALUE"),
                                  Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                              });
                            }
                        }
                    }

                    return globalResource;
                }

                sSQL = string.Format("SELECT COUNT(RESOURCE_KEY) FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0}", baseLanguageCode);
                int iCount = Convert.ToInt32(DbFactory.ExecuteScalar(connectionStrings.ViewDataSource, sSQL));
                if (globalResource.Count != iCount)
                {
                    sSQL = string.Format("SELECT GLOBAL_RESOURCE_ID,RESOURCE_KEY,RESOURCE_VALUE,RESOURCE_TYPE FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={0} AND RESOURCE_KEY NOT IN (SELECT RESOURCE_KEY FROM GLOBAL_RESOURCE WHERE LANGUAGE_ID={1})", baseLanguageCode, languageCode);
                    using (DbReader reader = DbFactory.GetDbReader(connectionStrings.ViewDataSource, sSQL))
                    {
                        while (reader.Read())
                        {
                            if (reader.GetInt32("RESOURCE_TYPE") == 0)
                            {
                                globalResource.Add(
                              reader.GetString("RESOURCE_KEY"), new Resource()
                              {
                                  Description = reader.GetString("RESOURCE_VALUE"),
                                  Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                              });
                            }
                            else
                            {
                                globalResource.Add(
                                 reader.GetString("RESOURCE_KEY"), new Resource()
                                 {
                                     Description = AppendErrorCode(reader.GetInt32("GLOBAL_RESOURCE_ID").ToString()) + ":" + reader.GetString("RESOURCE_VALUE"),
                                     Type = GetResourceType(Enums.ResType.LOCAL.ToString(), reader.GetInt32("RESOURCE_TYPE").ToString()),
                                 });
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return globalResource;
        }

        /// <summary>
        /// Appends the error code.
        /// </summary>
        /// <param name="sKeyID">The s key identifier.</param>
        /// <returns></returns>
        private string AppendErrorCode(string sKeyID)
        {
            if (string.IsNullOrEmpty(sKeyID))
            {
                return string.Empty;
            }
            else
            {
                sKeyID = "rmA-" + sKeyID;
                return sKeyID;
            }
        }

        /// <summary>
        /// Sets the resource data.
        /// </summary>
        /// <param name="pageId">The page identifier.</param>
        /// <param name="localResource">The local resource.</param>
        /// <param name="resourcesValuesFromDB">The resources values from database.</param>
        private void SetResourceData(int pageId, Dictionary<string, object> localResource, Dictionary<string, string> resourcesValuesFromDB)
        {
            Dictionary<string, string> resCacheByKeyPage = resourcesValuesFromDB.Where(res => res.Key.StartsWith(string.Format("{0}|^|", pageId)) && res.Value is string).ToDictionary(dict => dict.Key, dict => dict.Value);
            if (resCacheByKeyPage != null && resCacheByKeyPage.Count > 0)
            {
                resCacheByKeyPage.ToList().ForEach(keyValue =>
                {
                    localResource.Add(
                        !string.IsNullOrEmpty(keyValue.Key) && keyValue.Key.Split(this.sDataSeparator, StringSplitOptions.RemoveEmptyEntries).Length > 1
                        ? keyValue.Key.Split(this.sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[2] : keyValue.Key, new Resource()
                        {
                            Description = keyValue.Value,
                            Type = this.GetResourceType(Enums.ResType.LOCAL.ToString(), keyValue.Key.Split(this.sDataSeparator, StringSplitOptions.RemoveEmptyEntries)[1]),
                        });
                });
            }
        }

        /// <summary>
        /// Gets the type of the resource.
        /// </summary>
        /// <param name="resourceType">Type of the resource.</param>
        /// <param name="type">The type.</param>
        /// <returns>the string value.</returns>
        private string GetResourceType(string resourceType, string type)
        {
            string resourceTypeText = string.Empty;

            switch (resourceType.ToUpper())
            {
                case "LOCAL":
                    {
                        switch (type)
                        {
                            case "0":
                                {
                                    return Enums.LocalResourceType.Lables.ToString();
                                }

                            case "1":
                                {
                                    return Enums.LocalResourceType.AlertMessages.ToString();
                                }

                            case "2":
                                {
                                    return Enums.LocalResourceType.Tooltips.ToString();
                                }

                            case "4":
                                {
                                    return Enums.LocalResourceType.Buttons.ToString();
                                }

                            case "13":
                                {
                                    return Enums.LocalResourceType.Dropdown.ToString();
                                }

                            default:
                                {
                                    return type;
                                }
                        }
                    }

                    break;
                case "GLOBAL":
                    {
                        switch (type)
                        {
                            case "0":
                                {
                                    return Enums.GlobalResourceType.InlineMessages.ToString();
                                }
                            case "1":
                                {
                                    return Enums.GlobalResourceType.AlertMessages.ToString();
                                }
                            case "3":
                                {
                                    return Enums.GlobalResourceType.ErrorMessages.ToString();
                                }
                            case "4":
                                {
                                    return Enums.GlobalResourceType.ToolbarTooltip.ToString();
                                }
                            default:
                                {
                                    return type;
                                }
                        }
                    }
            }

            return resourceTypeText;
        }

        #endregion
    }
}