namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.XPath;
    using System.Xml.Xsl;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    ///Purpose :   Datafield Form
    /// </summary>
    public class TableField : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private readonly string[,] arrayFields = {
            {"RowId", "FIELD_ID"},
            {"SeqNo", "SEQ_NUM"},
            {"SuppTblName", "SUPP_TABLE_NAME"},
            {"SysFieldName", "SYS_FIELD_NAME"},
            {"FieldType", "FIELD_TYPE"},
            {"FieldSize", "FIELD_SIZE"},
            {"RequiredFlag", "REQUIRED_FLAG"},
            {"FASReportableflag","FAS_REPORTABLE"},
            {"DeleteFlag", "DELETE_FLAG"},
            {"LookupFlag", "LOOKUP_FLAG"},
            {"IsPattern", "IS_PATTERNED"},
            {"Pattern", "PATTERN"},
            {"CodeFileId", "CODE_FILE_ID"},
            {"GrpAssoFlag", "GRP_ASSOC_FLAG"},
            {"AssoField", "ASSOC_FIELD"},
            {"HelpContext", "HELP_CONTEXT_ID"},
            {"NetVisibleFlag", "NETVISIBLE_FLAG"},
            {"UserPrompt", "USER_PROMPT"},
            {"MultiSelect", "MULTISELECT"},
            {"chkhtmltextconfig", "HTMLTXTCNFG"},
             {"chkBoxSearchable","IS_SEARCHABLE"},
             { "LineOfBusinessSuppGrid","LINE_OF_BUSINESS"},
            {"AdminTrackTableName","ADMIN_TRACK_TABLE_NAME"},
            {"AdminTrackDisplayFld","ADMIN_TRACK_DISPLAY_FLD"}
                                      };

        private readonly string userName = string.Empty;
        private readonly int clientId = 0;
        private readonly string netViewFormsConnString = string.Empty;
        private readonly string userId = string.Empty;
        private readonly string dsnName = string.Empty;
        private readonly string dsnId = string.Empty;
        private readonly string connString = string.Empty;

        /// <summary>
        /// count occurence of Cyclic Dependency
        /// </summary>
        private int counter = 1;
        private string fieldName = string.Empty;
        private bool isIteraion = false;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
        private readonly IConfiguration configKeys;

        struct ParamDetailsStruct
        {
            public string authToken;
            public XmlDocument xmlAdminDocument;
            public XmlDocument xmlDocument;
            public DbConnection objConnection;
            public ArrayList arrayAdminTables;
            public PowerViewMode currentMode;
            public UpgradeSection currentSection;
            public StringBuilder adminTablesCount;
            public int admintrackingTableType;
            public string formName;
            public bool isPowerview;
            public StringBuilder convertedAspx;
            public int updateId;



        }
        /// <summary>
        /// MultiParamStruct
        /// </summary>
        struct MultiParamStruct
        {
            public int fieldId;
            public string systemTableName;
            public string systemFieldName;
            public string userFieldName;
            public int fieldType;
            public int fieldSize;
            public int requiredId;
            public int patternId;
            public int lookupId;
            public int codeFileId;
            public int groupAssociationId;
            public string groupAssocArray;
            public int netVisibleId;
            public int deleteId;
            public string groupAssocField;
            public string patternString;
            public int helpTextId;
            public string columns;
            public int columnNum;
            public int lob;
            public int lobWC;
            public int lobGC;
            public int lobVA;
            public int lobNOC;
            public int lobPC;
            public bool isAdmin;
            public int fasReportableId;
            public int multiSelectId;
            public int userGroupsId;
            public int htmltextConfigId;
            public int lobHC;
            public string dttmLastUpdated;
            public int searchId;
            public int currencyId;
            public string adminTrackingTableName;
            public string adminTrackDisplayld;

        }

        /// <summary>
        /// Get Field Name.
        /// </summary>
        private readonly Func<eDatabaseType, string, string> GetFieldName = (databaseType, fieldName) => databaseType == eDatabaseType.DBMS_IS_ORACLE ? " UPPER(SYS_FIELD_NAME) = '" + fieldName.ToUpper() + "'" : " SYS_FIELD_NAME = '" + fieldName + "'";
        
		/// <summary>
        /// MetaDataStruct
        /// </summary>
        struct MetaDataStruct
        {
            public int fieldId;
            public string systemTableName;
            public string userFieldName;
            public string fieldName;
            public int fieldType;
            public int fieldSize;
            public int deleteId;
            public bool prevDeleted;
            public int relatedTableId;
        }
        struct SetNodeStruct
        {
            public int fieldTypeId;
            public string tableType;
            public string userFieldName;
            public string sysFieldName;
            public int rowId;
            public string systemTableName;
            public int columnNum;
            public string columns;

        }
        struct SecondNodeStruct
        {
            public int patternId;
            public string patternText;
            public int lookupId;
            public int codeFileId;
            public string groupAssoField;
            public string groupAssociation;
            public int groupAssocId;
            public string lobName;
            public int currencyTypeId;
        }
        struct ThirdNodeStruct
        {
            public int userGroupId;
            public int htmlTextId;
            public int netVisibleId;
            public int searchId;
            public int deleteId;
        }
        struct FourthNodeStruct
        {
            public int textFieldSize;
            public int requiredId;
            public int fasReportableId;
            public int multiSelectId;
        }
        struct HideLobStruct
        {

            public int hideLobGC;
            public int hideLobWC;
            public int hideLobVA;
            public int hideLobNOC;
            public int hideLobHC;
            public int hideLobPC;
            public int lob;

        }

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Default constructor with connection string
        /// </summary>
        /// <param name="connectionString">Connection String</param>
        public TableField(string connectionString, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(connectionString, clientId, configJson, ConnectionStringKeys)
        {
            this.ConnectString = connectionString;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        public TableField(string connectionString, string userName, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(connectionString, clientId, configJson, ConnectionStringKeys)
        {
            this.ConnectString = connectionString;
            this.userName = userName;
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        /// <summary>
        /// Constructor, initializes the variables to the default value
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="password">password</param>
        /// <param name="dsnName">DSN Name</param>
        /// <param name="dsnId">DSN Id</param>
        /// <param name="connectionString">Connection String</param>
        public TableField(string userId, string password, string dsnName, string dsnId, string connectionString, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(connectionString, clientId, configJson, ConnectionStringKeys)
        {
            this.clientId = clientId;
            this.ConnectString = connectionString;
            this.connString = connectionString;
            this.userName = userId;
            this.dsnName = dsnName;
            this.userId = userId;
            this.dsnId = dsnId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
            this.netViewFormsConnString = ConnectionStringKeys.ViewDataSource;

            this.Initialize();
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            TableName = "SUPP_DICTIONARY";
            KeyField = "FIELD_ID";
            base.InitFields(arrayFields);
            base.Initialize();
        }
        private void GetFieldData(ref XmlNode objNode, ref XmlDocument objXmlDocument, string sysFieldName, string systemTableName)
        {
            bool isCyclicCase = default(bool);
            string message = string.Empty;
            XmlNode objTmp = objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
            string sAssoField = objTmp.InnerText;
            if (!string.IsNullOrEmpty(sAssoField))
            {
                if (sAssoField.IndexOf("'") >= 0)
                {
                    sAssoField = sAssoField.Replace("'", "`");
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
                if (objNode != null)
                {
                    sysFieldName = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                if (objNode != null)
                {
                    systemTableName = objNode.InnerText;
                }

                isCyclicCase = this.CheckCyclicDependency(systemTableName, sysFieldName, sAssoField, out message);
                if (isCyclicCase)
                {
                    throw new System.InvalidOperationException(message);
                }
            }
        }
        private void ProcessXmlDocument(ref XmlDocument objXmlDocument, XmlNode objListType, ref XmlNode objNode, string sysFieldName, string systemTableName, string tableType)
        {
            XmlNodeList objNodeList = null;
            XmlNode objNodeCodeList = null;
            XmlNode objTemp = null;
            string sourceField = string.Empty;
            string sourceFieldTemp = string.Empty;
            sourceField = objXmlDocument.SelectSingleNode("//control[@name='SourceField']/@value").InnerText;
            objNodeList = objXmlDocument.SelectNodes("//control[@name='SourceField']//option");
            foreach (XmlNode objNod in objNodeList)
            {
                sourceFieldTemp = ((XmlElement)objNod).GetAttribute("value");
                if (sourceFieldTemp == sourceField && sourceField.IndexOf("'") >= 0)
                {

                    objListType.InnerText = objListType.InnerText.Replace("'", "`");
                    ((XmlElement)objNod).SetAttribute("value", objListType.InnerText);
                    ((XmlElement)objNod).SetAttribute("label", objListType.InnerText);


                    break;
                }
            }

            objXmlDocument.SelectSingleNode("//control[@name='AssoField']").InnerText = ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@value='" + objListType.InnerText + "']")).GetAttribute("fieldname");

            if (objListType.InnerText.IndexOf("`") >= 0)
            {
                XmlNode objNodeOption = objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@value='" + objListType.InnerText + "']");
                objListType.InnerText = objListType.InnerText.Replace("`", "'");
                ((XmlElement)objNodeOption).SetAttribute("value", objListType.InnerText);
                ((XmlElement)objNode).SetAttribute("value", objListType.InnerText);
            }

            objNodeCodeList = objXmlDocument.SelectSingleNode("//control[@name='GAList']");
            this.SourceFieldChanged(objXmlDocument);
            objNodeCodeList.InnerText = string.Empty;
            objListType.InnerText = string.Empty;
            objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
            if (objNode != null)
            {
                if (((XmlElement)objNode).GetAttribute("value") == string.Empty)
                {
                    ((XmlElement)objNode).SetAttribute("value", objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']").InnerText);
                    objTemp = objXmlDocument.SelectSingleNode("//form");
                    ((XmlElement)objTemp).Attributes["title"].Value = "Modify Field";
                    objTemp = objXmlDocument.SelectSingleNode("//group");
                    ((XmlElement)objTemp).Attributes["title"].Value = "Add/Edit Field";
                }

                if (((XmlElement)objNode).GetAttribute("value") == "6" && tableType.Equals("8"))
                {

                    GetFieldData(ref objNode, ref objXmlDocument, sysFieldName, systemTableName);
                }
            }
        }
        private bool FetchXmlDoc(XmlNode objNode, ref XmlDocument objXmlDocument)
        {
            XmlNode objTemp = null;
            if (objNode != null && ((XmlElement)objNode).GetAttribute("value") != string.Empty)
            {
                if ((((XmlElement)objNode).GetAttribute("value") != string.Empty))
                {

                    objTemp = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                    objTemp.InnerText = ((XmlElement)objNode).GetAttribute("value");

                }

                this.LoadCodeFile(ref objXmlDocument, ((XmlElement)objNode).GetAttribute("value"));
                if (objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText == "FIELDTYPE")
                {
                    objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = string.Empty;
                    return true;
                }
            }
            return false;
        }
        private bool GetXMLDocument(ref XmlNode objNode, ref XmlDocument objXmlDocument, SysSettings objSysSettings, string rowId, string tableType, string sysFieldName, string systemTableName)
        {
            XmlNode objTempNode = null;
            XmlNode objListType = null;

            objTempNode = objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']");
            if (objTempNode != null && Conversion.ConvertStrToBool(objSysSettings.UseMultiCurrency.ToString()))
            {
                objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']").InnerText = "true";
            }

            objTempNode = objXmlDocument.SelectSingleNode("//internal[@name='UseIncidentCollection']");
            if (objTempNode != null && objSysSettings.UseIncidentCollection < 0)
            {

                objXmlDocument.SelectSingleNode("//internal[@name='UseIncidentCollection']").InnerText = objSysSettings.UseIncidentCollection.ToString();

            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='SourceField']");
            if (objNode != null)
            {
                objListType = objXmlDocument.SelectSingleNode("//control[@name='ListType']");
                if (objListType.InnerText != string.Empty)
                {
                    ProcessXmlDocument(ref objXmlDocument, objListType, ref objNode, sysFieldName, systemTableName, tableType);

                    return true;
                }

                if (tableType == "6" || tableType == "8" && (objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText != "FIELDTYPE"))
                {

                    this.FillListWithSourceFields(objXmlDocument);
                    if (rowId == string.Empty)
                    {
                        objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = string.Empty;
                        return true;
                    }

                }
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
            return FetchXmlDoc(objNode, ref objXmlDocument);
        }
        private void SetUserOrGroupId(ref XmlDocument objXmlDocument, string rowId, XmlNode objTemp, ref XmlNode objNode)
        {
            string sqlQuery = string.Empty;
            int userOrGroupId = 0;
            if (objTemp.InnerText == "22" && rowId != string.Empty)
            {

                sqlQuery = string.Format("Select USER_GROUP_IND from SUPP_USERGROUP_DICT WHERE FIELD_ID = {0}", rowId);
                object objReturnVal = DbFactory.ExecuteScalar(this.ConnectString, sqlQuery);

                if (objReturnVal != null)
                {
                    userOrGroupId = Conversion.ConvertObjToInt(objReturnVal, this.clientId);
                }

                objTemp = objXmlDocument.SelectSingleNode("//control[@name='ddUsersGroups']");
                ((XmlElement)objTemp).SetAttribute("value", userOrGroupId.ToString());

            }

            if (((XmlElement)objNode).GetAttribute("value") == "23")
            {
                sqlQuery = string.Format("SELECT WEB_LINK_ID FROM SUPP_DICTIONARY WHERE FIELD_ID = {0}", rowId);
                using (DbReader objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                {
                    while (objReader.Read())
                    {
                        ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']")).SetAttribute("value", objReader.GetInt32(0).ToString());
                    }
                }
            }
        }
        private void FetchXmlDetails(ref XmlDocument objXmlDocument, ref XmlNode objNode, string rowId)
        {

            XmlNode objTemp = null;
            if (((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value") != string.Empty)
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");

                if (((XmlElement)objNode).GetAttribute("value") != string.Empty && (objNode != null))
                {
                    objTemp = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                    objTemp.InnerText = ((XmlElement)objNode).GetAttribute("value");
                    SetUserOrGroupId(ref objXmlDocument, rowId, objTemp, ref objNode);
                }


                this.LoadCodeFile(ref objXmlDocument, ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value"));
            }
        }
        private void GetXmlInfo(SysSettings objSysSettings, ref XmlDocument objXmlDocument, string sysFieldName, string systemTableName)
        {
            XmlNode objNode = null;
            string sqlQuery = string.Empty;
            if (objSysSettings.HistTrackEnable)
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
                if (objNode != null)
                {
                    sysFieldName = objNode.InnerText;
                }
                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                if (objNode != null)
                {
                    systemTableName = objNode.InnerText;
                }

                if (sysFieldName != string.Empty && systemTableName != string.Empty)
                {
                    sqlQuery = string.Format(@"SELECT COUNT(HC.COLUMN_ID) FROM HIST_TRACK_TABLES HT 
                                            INNER JOIN HIST_TRACK_DICTIONARY HD ON HT.TABLE_ID=HD.TABLE_ID 
                                            INNER JOIN HIST_TRACK_COLUMNS HC ON HC.COLUMN_ID=HD.COLUMN_ID 
                                            WHERE HT.TABLE_NAME = '{0}' AND HD.COLUMN_NAME = '{1}'", systemTableName, sysFieldName);
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='hdnHistoryTracking']");
                    if (objNode != null)
                    {
                        objNode.InnerText = Convert.ToBoolean(DbFactory.ExecuteScalar(this.ConnectString, sqlQuery)).ToString();
                    }
                }
            }
        }
        private void FetchPolicyPermission(ref XmlDocument objXmlDocument, UserLogin userLogin)
        {
            XmlNode objNode = null;
            XmlNode objEnhNode = null;
            ColLobSettings lobSettings = null;
            LocalCache objLocalCache = null;
            XmlElement objNewElement = null;
            bool isPolEnhALAllowed = false;
            bool isPolEnhPCAllowed = false;
            bool isPolEnhGLAllowed = false;
            bool isPolEnhWCAllowed = false;
            bool isPolTrackAllowed = false;
            XmlNode objTrackNode = null;
            objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
            if (objNode != null)
            {
                objNode.InnerText = string.Empty;

                for (int ctrlList = 0; ctrlList <= 19; ctrlList++)
                {
                    objNewElement = objXmlDocument.CreateElement("option");
                    objNewElement.SetAttribute("value", ctrlList.ToString());
                    objNewElement.InnerText = FieldList.TypeToName(ctrlList.ToString());
                    objNewElement.SetAttribute("label", objNewElement.InnerText);
                    objNode.AppendChild(objNewElement);
                }

                objNewElement = objXmlDocument.CreateElement("option");
                objNewElement.SetAttribute("value", "26");
                objNewElement.InnerText = FieldList.TypeToName("26");
                objNewElement.SetAttribute("label", objNewElement.InnerText);
                objNode.AppendChild(objNewElement);
            }

            isPolTrackAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGT);
            objTrackNode = objXmlDocument.SelectSingleNode("//internal[@name='TrackPolFlag']");
            objLocalCache = new LocalCache(base.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
            lobSettings = new ColLobSettings(base.ConnectString, this.clientId);
            if (objTrackNode != null && isPolTrackAllowed && (!(lobSettings[objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                        lobSettings[objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                        lobSettings[objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                        lobSettings[objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1)))
            {
                objXmlDocument.SelectSingleNode("//internal[@name='TrackPolFlag']").InnerText = "1";
            }



            isPolEnhALAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTAL_ENH);
            isPolEnhPCAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTPC_ENH);
            isPolEnhGLAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTGL_ENH);
            isPolEnhWCAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTWC_ENH);

            objEnhNode = objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']");
            if (objEnhNode != null && (isPolEnhALAllowed || isPolEnhPCAllowed || isPolEnhGLAllowed || isPolEnhWCAllowed) && (lobSettings[objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                        lobSettings[objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                        lobSettings[objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                        lobSettings[objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1))
            {

                objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']").InnerText = "1";

            }
        }
        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument objXmlDocument, UserLogin userLogin)
        {

            XmlNode objNode = null;
            DbReader objReader = null;
            string tableType = string.Empty;
            string sqlQuery = string.Empty;
            string rowId = string.Empty;
            string sysFieldName = string.Empty;
            string systemTableName = string.Empty;
            SysSettings objSysSettings = null;


            try
            {
                objSysSettings = new SysSettings(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                objNode = objXmlDocument.SelectSingleNode("//control[@name='TableType']");
                if (objNode != null)
                {
                    tableType = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNode != null)
                {
                    rowId = objNode.InnerText;
                }

                string existingColumns = string.Empty;
                string sqlcolumnQuery = string.Empty;
                if (!string.IsNullOrEmpty(rowId) && rowId.Trim() != "0")
                {
                    sqlcolumnQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + rowId + "' AND DELETED_FLAG <> -1 ORDER BY COL_NO";
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlcolumnQuery))
                    {
                        while (objReader.Read())
                        {
                            existingColumns = existingColumns + objReader["COL_HEADER"].ToString() + ",";
                        }
                    }

                    if (existingColumns != string.Empty)
                    {
                        existingColumns = existingColumns.Remove(existingColumns.Length - 1);
                    }

                    objXmlDocument.SelectSingleNode("//control[@name='Columns']").InnerText = existingColumns;
                }

                if (!string.IsNullOrEmpty(rowId) && rowId.Trim() != "0")
                {
                    sqlQuery = "SELECT DTTM_RCD_LAST_UPD FROM SUPP_DICTIONARY WHERE FIELD_ID =" + rowId;
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                    {
                        while (objReader.Read())
                        {
                            objXmlDocument.SelectSingleNode("//internal[@name='DttmLastUpdtd']").InnerText = objReader.GetValue(0).ToString();
                        }
                    }
                }

                if (GetXMLDocument(ref objNode, ref objXmlDocument, objSysSettings, rowId, tableType, sysFieldName, systemTableName))
                {
                    return objXmlDocument;
                }

                XMLDoc = objXmlDocument;

                base.Get();
                GetXmlInfo(objSysSettings, ref objXmlDocument, sysFieldName, systemTableName);


                FetchXmlDetails(ref objXmlDocument, ref objNode, rowId);
                FetchPolicyPermission(ref objXmlDocument, userLogin);

                GetTableTypeXmlDoc(tableType, rowId, ref objXmlDocument, ref objNode);
                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableField.Get.Err", this.clientId), objException);
            }
        }
        private XmlElement FetchElement(DbReader objReader, ref XmlDocument objXmlDocument, ref XmlNode objNode)
        {
            XmlElement objNewElement = null;
            LocalCache objCache = null;
            objNewElement = objXmlDocument.CreateElement("Item");
            objNewElement.SetAttribute("value", objReader.GetInt32(0).ToString());
            //SwitchCase
            switch (((XmlElement)objNode).GetAttribute("type"))
            {
                case "codelist":
                    objNewElement.InnerText = this.PopulateValueForCode(
                        ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).GetAttribute("value")
                        , objReader.GetInt32(0).ToString());
                    break;
                case "orglist":
                    objNewElement.InnerText = UTILITY.GetOrg(objReader.GetInt32(0).ToString(), this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    break;
                case "eidlookup":
                    string firstEid = string.Empty;
                    string lastEid = string.Empty;
                    objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    objCache.GetEntityInfo(objReader.GetInt32(0), ref firstEid, ref lastEid);
                    objNewElement.InnerText = lastEid;
                    if (firstEid != string.Empty && lastEid != string.Empty)
                    {
                        objNewElement.InnerText += ", " + firstEid;
                    }
                    else
                        objNewElement.InnerText = (lastEid == string.Empty && firstEid != string.Empty) ? firstEid : lastEid;



                    ((XmlElement)objNode).SetAttribute("codeid", Conversion.ConvertObjToStr(objReader.GetInt32(0)));
                    break;
                case "entitylookup":
                    string firstName = string.Empty;
                    string lastName = string.Empty;
                    objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    objCache.GetEntityInfo(objReader.GetInt32(0), ref firstName, ref lastName);
                    objNewElement.InnerText = lastName;
                    if (firstName != string.Empty)
                    {
                        objNewElement.InnerText += ", " + firstName;
                    }

                    break;
            }
            return objNewElement;
        }
        private void AppendElement(ref XmlDocument objXmlDocument, ref XmlNode objNode, string rowId)
        {

            string sqlQuery = string.Empty;
            XmlElement objNewElement = null;
            sqlQuery = "SELECT ASSOC_CODE_ID FROM SUPP_ASSOC WHERE FIELD_ID = " + rowId;

            using (DbReader objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
            {
                while (objReader.Read())
                {

                    objNewElement = FetchElement(objReader, ref objXmlDocument, ref objNode);

                    objNode.AppendChild(objNewElement);
                }
            }
        }
        private void GetAssociatedField(ref XmlDocument objXmlDocument, ref XmlNode objNode, string rowId)
        {

            if (objNode != null)
            {
                AppendElement(ref objXmlDocument, ref objNode, rowId);
                XmlNode objTmp = objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
                string assocField = objTmp.InnerText;
                if (assocField.IndexOf("'") >= 0)
                {
                    assocField = assocField.Replace("'", "`");
                }

                XmlNode objTmp2 = objXmlDocument.SelectSingleNode("//control[@name='SourceField']//option[@fieldname='" + assocField + "']");
                if (objTmp2 != null)
                {
                    assocField = ((XmlElement)objTmp2).GetAttribute("value");
                    ((XmlElement)objNode).SetAttribute("codetable", assocField);
                    ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", assocField);
                }
                else
                {
                    ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", assocField);
                    ((XmlElement)objNode).SetAttribute("codetable", assocField);
                }

                if (assocField.IndexOf("`") >= 0)
                {
                    assocField = assocField.Replace("`", "'");
                    ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", assocField);
                }


                this.SourceFieldChanged(objXmlDocument);
            }
        }
        private void GetTableTypeXmlDoc(string tableType, string rowId, ref XmlDocument objXmlDocument, ref XmlNode objNode)
        {

            string sqlQuery = string.Empty;
            DbReader objReader = null;
            XmlElement objNewElement = null;
            if ((tableType == "6" || tableType.Equals("8")) && rowId != string.Empty)
            {
                if (objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option") != null)
                {
                    ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option[@fieldname='" + objXmlDocument.SelectSingleNode("//control[@name='AssoField']").InnerText + "']")).GetAttribute("value"));
                }

                this.SourceFieldChanged(objXmlDocument);
                objNode = objXmlDocument.SelectSingleNode("//control[@name='GAList']");
                GetAssociatedField(ref objXmlDocument, ref objNode, rowId);
            }

            if (tableType == "9")
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='lblGroup']");
                if (objNode != null)
                {
                    ((XmlElement)objNode).SetAttribute("sectiontitle", "Jurisdiction Association");
                }
            }

            if (tableType == "9" && rowId != string.Empty && objXmlDocument.SelectSingleNode("//control[@name='GrpAssoFlag']").InnerText == "-1")
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='Juridiction']");
                if (objNode != null)
                {
                    sqlQuery = "SELECT ASSOC_CODE_ID FROM SUPP_ASSOC WHERE FIELD_ID = " + rowId;
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                    {
                        while (objReader.Read())
                        {
                            objNewElement = objXmlDocument.CreateElement("Item");
                            objNewElement.SetAttribute("value", objReader.GetInt32(0).ToString());
                            objNewElement.InnerText = UTILITY.GetState(objReader.GetInt32(0).ToString(), this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                            objNode.AppendChild(objNewElement);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Method will be used to check cyclic case.
        /// </summary>
        /// <param name="sysTableName"></param>
        /// <param name="sysFieldName"></param>
        /// <param name="assoField"></param>
        /// <param name="message"></param>
        /// <returns></returns>


        private bool CheckCyclicDependency(string sysTableName, string sysFieldName, string assoField, out string message)
        {
            string sql = string.Empty;

            string sys_Field_Name = string.Empty;
            message = string.Empty;

            if (this.counter.Equals(1))
            {
                this.fieldName = sysFieldName;
            }

            sql = string.Format("SELECT SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND DELETE_FLAG = 0 AND FIELD_TYPE = 6 AND ASSOC_FIELD = '{1}'", sysTableName, sysFieldName);
            using (DbReader reader = DbFactory.GetDbReader(this.ConnectString, sql))
            {
                while (reader.Read())
                {
                    sys_Field_Name = sys_Field_Name + reader.GetString("SYS_FIELD_NAME") + ',';
                }
            }


            if (!string.IsNullOrEmpty(sys_Field_Name) && this.isIteraion)
            {


                return ReturnDependancy(sys_Field_Name, sysTableName, assoField, ref message);
            }




            return default(bool);
        }
        private int row = 0;
        private string[] copy_Sys_Field_List;

        private bool ReturnDependancy(string sys_Field_Name, string sysTableName, string assoField, ref string message)
        {
            string[] sys_Field_List = sys_Field_Name.Split(',');
            if (sys_Field_List.Count() <= 2 && !this.isIteraion)
            {
                sys_Field_Name = sys_Field_List[0];
                message = string.Format(Globalization.GetString("TableField.CyclicCase.Err", this.clientId), this.GetUserPromptName(sysTableName, assoField), this.GetUserPromptName(sysTableName, this.fieldName));
                this.counter++;
                return sys_Field_Name.Equals(assoField, StringComparison.InvariantCultureIgnoreCase) ? true : this.CheckCyclicDependency(sysTableName, sys_Field_Name, assoField, out message);
            }
            else
            {
                if (!string.IsNullOrEmpty(sys_Field_Name) && sys_Field_Name.Contains(assoField))
                {
                    message = string.Format(Globalization.GetString("TableField.CyclicCase.Err", this.clientId), this.GetUserPromptName(sysTableName, assoField), this.GetUserPromptName(sysTableName, this.fieldName));
                    return true;
                }
                else
                {
                    if (!this.isIteraion)
                    {
                        this.copy_Sys_Field_List = sys_Field_Name.Split(',');
                    }

                    this.isIteraion = true;
                    sys_Field_Name = this.copy_Sys_Field_List[this.row];
                    this.row++;
                    return sys_Field_Name.Equals(assoField, StringComparison.InvariantCultureIgnoreCase) ? true : this.CheckCyclicDependency(sysTableName, sys_Field_Name, assoField, out message);
                }
            }
        }
        private string GetUserPromptName(string sysTableName, string sysFieldName)
        {
            string sql = string.Empty;
            string userPrompt = string.Empty;

            sql = string.Format("SELECT USER_PROMPT FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND DELETE_FLAG = 0 AND FIELD_TYPE = 6 AND SYS_FIELD_NAME = '{1}'", sysTableName, sysFieldName);
            using (DbReader reader = DbFactory.GetDbReader(this.ConnectString, sql))
            {
                if (reader.Read())
                {
                    userPrompt = reader.GetString("USER_PROMPT");
                }
            }

            return userPrompt;
        }

        private string CallTableName(string passed, char delimiter)
        {
            if (delimiter != ' ')
            {
                if (passed.IndexOf(delimiter.ToString()) > -1)
                {
                    return passed.Split(delimiter)[0];
                }
                else
                {
                    return passed;
                }
            }
            else
            {
                return TableWithNoDelimeter(passed);
            }
        }
        private string TableWithNoDelimeter(string passed)
        {
            if (passed.IndexOf("$") > -1)
            {
                return passed.Split('$')[0];
            }
            else if (passed.IndexOf('*') > -1)
            {
                if (passed.IndexOf("JUDGES") > -1 || passed.IndexOf("ATTORNEYS") > -1 || passed.IndexOf("EMPLOYEES") > -1 || passed.IndexOf("LEASE_COMPANY") > -1 || passed.IndexOf("ATTORNEY_FIRMS") > -1)
                {
                    return "LOOKUP";
                }
                else
                {
                    return passed.Split('*')[0];
                }
            }
            else if (passed.IndexOf("STATE_ID") > -1 || passed.IndexOf("STATE_ROW_ID") > -1 || passed.IndexOf("DRIVLIC_STATE") > -1)
            {
                passed = "STATES";
                return passed;
            }
            else if (passed.IndexOf("SUPERVISOR_EID") > -1 || passed.IndexOf("CO_ATTORNEY_EID") > -1 || passed.IndexOf("JUDGE_EID") > -1 || passed.IndexOf("LEASING_CO_EID") > -1 || passed.IndexOf("ATTORNEY.PARENT_EID") > -1)
            {
                return "LOOKUP";
            }
            else
            {
                return passed;
            }
        }
        /// <summary>
        /// SourceFieldChanged
        /// </summary>
        /// <param name="objXmlDoc">input xml document</param>
        private void SourceFieldChanged(XmlDocument objXmlDoc)
        {
            string tableName = string.Empty;
            XmlNode objNode = null;
            DbReader objReader = null;
            int typeCode = 0;
            try
            {
                objNode = objXmlDoc.SelectSingleNode("//control[@name='GAList']");
                if (objNode != null)
                {
                    tableName = ((XmlElement)objXmlDoc.SelectSingleNode("//control[@name='SourceField']")).GetAttribute("value");
                    tableName = this.CallTableName(tableName, ' ');
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, "SELECT GLOSSARY_TYPE_CODE FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='" + tableName + "'"))
                    {
                        if (objReader.Read() || tableName == "LOOKUP" || tableName == "ORGH")
                        {
                            typeCode = (tableName == "LOOKUP" || tableName == "ORGH") ? 0 : objReader.GetInt32("GLOSSARY_TYPE_CODE");

                            SetXMLNode(typeCode, tableName, ref objNode);
                        }
                    }
                }
            }
            catch (DataException)
            {
                throw;
            }
        }
        private void SetXMLNode(int typeCode, string tableName, ref XmlNode objNode)
        {

            switch (typeCode)
            {
                case 4:
                case 7:
                    ((XmlElement)objNode).SetAttribute("type", "entitylookup");

                    break;
                case 5:
                    ((XmlElement)objNode).SetAttribute("type", "orglist");
                    break;
                default:
                    switch (tableName)
                    {
                        case "STATES":
                        case "ORGH":
                        case "ENTITY":
                            ((XmlElement)objNode).SetAttribute("codetable", tableName);
                            ((XmlElement)objNode).SetAttribute("type", "codelist");
                            break;

                        case "LOOKUP":
                            ((XmlElement)objNode).SetAttribute("codetable", tableName);
                            ((XmlElement)objNode).SetAttribute("type", "eidlookup");
                            break;

                        default:
                            if (typeCode == 2 || typeCode == 3)
                            {
                                ((XmlElement)objNode).SetAttribute("codetable", tableName);
                                ((XmlElement)objNode).SetAttribute("type", "codelist");
                            }

                            break;
                    }

                    break;
            }

        }

        /// <summary>
        /// LoadCodeFile
        /// </summary>
        /// <param name="objXmlDoc"></param>
        /// <param name="fieldType"></param>
        private void LoadCodeFile(ref XmlDocument objXmlDoc, string fieldType)
        {
            string sqlCommand = string.Empty;
            DbReader objReader = null;
            XmlNode objCodeFileNode = null;
            XmlElement objNewElement = null;
            SysSettings objSettings = null;
            string seperatorName = string.Empty;
            LocalCache objCache = null;
            try
            {
                objCodeFileNode = objXmlDoc.SelectSingleNode("//control[@name='CodeFileId']");
                objCodeFileNode.InnerText = string.Empty;
                switch (fieldType)
                {
                    case "2":
                        objSettings = new SysSettings(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                        if (Conversion.ConvertStrToBool(objSettings.UseMultiCurrency.ToString()))
                        {
                            sqlCommand = "SELECT CODE_ID,SHORT_CODE FROM CODES INNER JOIN GLOSSARY ON CODES.TABLE_ID=GLOSSARY.TABLE_ID WHERE GLOSSARY.SYSTEM_TABLE_NAME='CURRENCY_TYPE' AND CODES.DELETED_FLAG=0  ";
                            ((XmlElement)objCodeFileNode).SetAttribute("title", "currencycodes");
                        }
                        else
                        {
                            return;
                        }
                        break;
                    case "5":
                    case "6":
                    case "14":
                        ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                        sqlCommand = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                            "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND (GLOSSARY.DELETED_FLAG <> 1 OR GLOSSARY.DELETED_FLAG IS NULL) AND  GLOSSARY.GLOSSARY_TYPE_CODE IN (" +
                            "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME='GLOSSARY_TYPES' AND " +
                            "GLOSSARY.TABLE_ID=CODES.TABLE_ID AND CODES.SHORT_CODE IN ('2','3','10')) AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " + // Changed 1064 to 10: MITS 19126:smishra25
                            "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                        ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                        break;
                    case "8":
                    case "16":
                    case "35":
                    case "36":
                        sqlCommand = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                       "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE IN ('4','5','7','11') AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " +
                       "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                        ((XmlElement)objCodeFileNode).SetAttribute("title", "Entity File");
                        break;
                    case "23":
                        sqlCommand = "SELECT SYS_SETTINGS.ROW_ID,SYS_SETTINGS.ITEM FROM SYS_SETTINGS WHERE SYS_SETTINGS.USE_AS_SUPPLEMENTAL_LINK = -1";
                        ((XmlElement)objCodeFileNode).SetAttribute("title", "HyperLink");
                        break;
                    case "41":
                        seperatorName = (DbFactory.IsOracleDatabase(this.ConnectString)) ? "||" : "+";


                        using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                        {
                            sqlCommand = string.Format(
                             "SELECT GT.TABLE_ID, G.SYSTEM_TABLE_NAME {0} '~' {0} GT.TABLE_NAME FROM GLOSSARY G INNER JOIN GLOSSARY_TEXT GT ON G.TABLE_ID = GT.TABLE_ID WHERE DELETED_FLAG=0 AND GLOSSARY_TYPE_CODE={1} ORDER BY GT.TABLE_NAME",
                             seperatorName, objCache.GetCodeId("8", "GLOSSARY_TYPES"));
                        }
                        break;
                    default:
                        return;

                }

                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlCommand))
                {
                    while (objReader.Read())
                    {
                        objNewElement = objXmlDoc.CreateElement("option");
                        objNewElement.SetAttribute("value", objReader.GetInt32(0).ToString());
                        objNewElement.InnerText = objReader.GetString(1);
                        objCodeFileNode.AppendChild(objNewElement);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetNode4(ref XmlDocument objXmlDocument, ref FourthNodeStruct fourthNode)
        {
            XmlNode objNode = null;
            objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldSize']");
            if (objNode != null)
            {
                fourthNode.textFieldSize = Conversion.ConvertStrToInteger(objNode.InnerText);
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='RequiredFlag']");
            if (objNode != null)
            {
                fourthNode.requiredId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='FASReportableflag']");
            if (objNode != null)
            {
                fourthNode.fasReportableId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='MultiSelect']");
            if (objNode != null)
            {
                fourthNode.multiSelectId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

        }
        private void SetNode3(ref XmlDocument objXmlDocument, ref ThirdNodeStruct thirdNode, ref FourthNodeStruct fourthNode)
        {
            XmlNode objNode = null;

            SetNode4(ref objXmlDocument, ref fourthNode);
            objNode = objXmlDocument.SelectSingleNode("//control[@name='ddUsersGroups']");
            if (objNode != null)
            {
                thirdNode.userGroupId = Convert.ToInt32(((XmlElement)objNode).GetAttribute("value"));
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='chkhtmltextconfig']");
            if (objNode != null)
            {
                thirdNode.htmlTextId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='NetVisibleFlag']");
            if (objNode != null)
            {
                thirdNode.netVisibleId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='chkBoxSearchable']");
            if (objNode != null)
            {
                thirdNode.searchId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='DeleteFlag']");
            if (objNode != null)
            {
                thirdNode.deleteId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }

        }
        private void SaveNode(ref XmlDocument objXmlDocument, ref SetNodeStruct nodeStruct, ref SecondNodeStruct secondNode, ref HideLobStruct lobStruct)
        {
            XmlNode objNode = null;
            string[] arraySourceListHidden = null;


            lobStruct.hideLobGC = -1;
            lobStruct.hideLobWC = -1;
            lobStruct.hideLobVA = -1;
            lobStruct.hideLobNOC = -1;
            lobStruct.hideLobHC = -1;
            lobStruct.hideLobPC = -1;

            if (string.IsNullOrEmpty(secondNode.lobName))
            {
                lobStruct.lob = 0;
            }
            else
            {
                bool bIsSuccess = false;
                lobStruct.lob = Conversion.CastToType<int>(secondNode.lobName, out bIsSuccess);
                if (nodeStruct.fieldTypeId == 26 && lobStruct.lob != 0)
                {
                    secondNode.groupAssociation = secondNode.lobName;
                    secondNode.groupAssocId = -1;
                    secondNode.groupAssoField = "CLAIM.LINE_OF_BUS_CODE";
                }
            }

            if (secondNode.groupAssoField == "CLAIM.LINE_OF_BUS_CODE")
            {
                arraySourceListHidden = secondNode.groupAssociation.Split(' ');
                for (int ctrlList = 0; ctrlList < arraySourceListHidden.Length; ctrlList++)
                {
                    switch (arraySourceListHidden[ctrlList])
                    {
                        case "241": // for GC
                            lobStruct.hideLobGC = 0;
                            break;
                        case "243": // for WC
                            lobStruct.hideLobWC = 0;
                            break;
                        case "242": // for VA
                            lobStruct.hideLobVA = 0;
                            break;
                        case "844": // for NOC
                            lobStruct.hideLobNOC = 0;
                            break;

                        case "845": // for PC
                            lobStruct.hideLobPC = 0;
                            break;
                        case "847": // for HC
                            lobStruct.hideLobHC = 0;
                            break;
                    }
                }
            }
            else
            {
                lobStruct.hideLobGC = 0;
                lobStruct.hideLobWC = 0;
                lobStruct.hideLobVA = 0;
                lobStruct.hideLobNOC = 0;
                lobStruct.hideLobPC = 0;
                lobStruct.hideLobHC = 0;
            }

            if (nodeStruct.tableType == "9")
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='JuridictionHidden']");
                if (objNode != null)
                {
                    secondNode.groupAssociation = objNode.InnerText;
                }
            }
        }
        private void SetNode2(ref XmlDocument objXmlDocument, ref SecondNodeStruct secondNode, int fieldTypeId, ref FourthNodeStruct fourthNode, ref ThirdNodeStruct thirdNode)
        {
            XmlNode objNode = null;
            secondNode.codeFileId = 0;
            SetNode3(ref objXmlDocument, ref thirdNode, ref fourthNode);
            objNode = objXmlDocument.SelectSingleNode("//control[@name='IsPattern']");
            if (objNode != null)
            {
                secondNode.patternId = Conversion.ConvertStrToInteger(objNode.InnerText);
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='Pattern']");
            if (objNode != null)
            {
                secondNode.patternText = ((XmlElement)objNode).GetAttribute("value");
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='LookupFlag']");
            if (objNode != null)
            {
                secondNode.lookupId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
            }
            secondNode.codeFileId = FetchCodeDetails(fieldTypeId, ref secondNode.currencyTypeId, ref objNode, ref objXmlDocument);
            if (secondNode.codeFileId == 0)
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='hdnCodeFile']");
                if (objNode != null)
                {
                    secondNode.codeFileId = Conversion.ConvertStrToInteger(((XmlElement)objNode).InnerText);
                }
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
            if (objNode != null)
            {
                secondNode.groupAssoField = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='GAListHidden']");
            if (objNode != null)
            {
                secondNode.groupAssociation = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='LineOfBusinessSuppGrid']/@value");
            if (objNode != null)
            {
                secondNode.lobName = objNode.InnerText;
            }
        }
        private void SetNode(ref XmlDocument objXmlDocument, ref SetNodeStruct nodeStruct, ref SecondNodeStruct secondNode, ref ThirdNodeStruct thirdNode, ref FourthNodeStruct fourthNode)
        {
            XmlNode objNode = null;
            nodeStruct.fieldTypeId = default(int);
            thirdNode.searchId = 0;
            objNode = objXmlDocument.SelectSingleNode("//control[@name='TableType']");
            if (objNode != null)
            {
                nodeStruct.tableType = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='RowId']");
            if (objNode != null)
            {
                nodeStruct.rowId = Conversion.ConvertStrToInteger(objNode.InnerText);
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
            if (objNode != null)
            {
                nodeStruct.fieldTypeId = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
            }

            if (nodeStruct.fieldTypeId == 0)
            {
                objNode = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                if (objNode != null)
                {
                    nodeStruct.fieldTypeId = Conversion.ConvertStrToInteger(((XmlElement)objNode).InnerText);
                }
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='ColCount']");
            if (objNode != null && (objNode.InnerText != null || objNode.InnerText != string.Empty))
            {

                nodeStruct.columnNum = Conversion.ConvertStrToInteger(objNode.InnerText);

            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='Columns']");
            if (objNode != null)
            {
                nodeStruct.columns = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
            if (objNode != null)
            {
                nodeStruct.systemTableName = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
            if (objNode != null)
            {
                nodeStruct.sysFieldName = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//control[@name='UserPrompt']");
            if (objNode != null)
            {
                nodeStruct.userFieldName = objNode.InnerText;
            }

            //setNode2

            SetNode2(ref objXmlDocument, ref secondNode, nodeStruct.fieldTypeId, ref fourthNode, ref thirdNode);

        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data to save it</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument objXmlDocument)
        {
            XmlNode objNode = null;
            int helpId = 0;
            bool isAdmin = false;
            string dttmLastUpd = string.Empty;
            string adminTrackTableName = string.Empty;
            string adminTrackDisplayFld = string.Empty;
            try
            {
                XMLDoc = objXmlDocument;
                objXmlDocument.InnerXml = objXmlDocument.InnerXml.Replace("'", "''");

                //Node Creation
                SetNodeStruct nodeStruct = new SetNodeStruct();
                SecondNodeStruct secondNode = new SecondNodeStruct();
                ThirdNodeStruct thirdNode = new ThirdNodeStruct();
                FourthNodeStruct fourthNode = new FourthNodeStruct();
                HideLobStruct lobStruct = new HideLobStruct();
                SetNode(ref objXmlDocument, ref nodeStruct, ref secondNode, ref thirdNode, ref fourthNode);
                SaveNode(ref objXmlDocument, ref nodeStruct, ref secondNode, ref lobStruct);
                isAdmin = nodeStruct.tableType == "8";
                secondNode.groupAssocId = secondNode.groupAssociation == string.Empty ? 0 : -1;
                objNode = objXmlDocument.SelectSingleNode("//control[@name='HelpContext']");
                if (objNode != null)
                {
                    helpId = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("//internal[@name='DttmLastUpdtd']");
                if (objNode != null)
                {
                    dttmLastUpd = objNode.InnerText;
                }

                bool objflag;

                objNode = objXmlDocument.SelectSingleNode("//control[@name='AdminTrackTableName']");
                if (objNode != null)
                {
                    adminTrackTableName = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='AdminTrackDisplayFld']");
                if (objNode != null)
                {
                    adminTrackDisplayFld = objNode.InnerText;
                }


                GroupAssoField(nodeStruct.fieldTypeId, isAdmin, secondNode.groupAssoField, nodeStruct.systemTableName, nodeStruct.sysFieldName);
                MultiParamStruct multiparam = new MultiParamStruct();
                multiparam.fieldId = nodeStruct.rowId;
                multiparam.systemTableName = nodeStruct.systemTableName;
                multiparam.systemFieldName = nodeStruct.sysFieldName;
                multiparam.userFieldName = nodeStruct.userFieldName;
                multiparam.fieldType = nodeStruct.fieldTypeId;
                multiparam.fieldSize = fourthNode.textFieldSize;
                multiparam.requiredId = fourthNode.requiredId;
                multiparam.patternId = secondNode.patternId;
                multiparam.lookupId = secondNode.lookupId;
                multiparam.codeFileId = secondNode.codeFileId;
                multiparam.groupAssociationId = secondNode.groupAssocId;
                multiparam.groupAssocArray = secondNode.groupAssociation;
                multiparam.netVisibleId = thirdNode.netVisibleId;
                multiparam.deleteId = thirdNode.deleteId;
                multiparam.groupAssocField = secondNode.groupAssoField;
                multiparam.patternString = secondNode.patternText;
                multiparam.helpTextId = helpId;
                multiparam.columns = nodeStruct.columns;
                multiparam.columnNum = nodeStruct.columnNum;
                multiparam.lob = lobStruct.lob;
                multiparam.lobWC = lobStruct.hideLobWC;
                multiparam.lobGC = lobStruct.hideLobGC;
                multiparam.lobVA = lobStruct.hideLobVA;
                multiparam.lobNOC = lobStruct.hideLobNOC;
                multiparam.lobPC = lobStruct.hideLobPC;
                multiparam.isAdmin = isAdmin;
                multiparam.fasReportableId = fourthNode.fasReportableId;
                multiparam.multiSelectId = fourthNode.multiSelectId;
                multiparam.userGroupsId = thirdNode.userGroupId;
                multiparam.htmltextConfigId = thirdNode.htmlTextId;
                multiparam.lobHC = lobStruct.hideLobHC;
                multiparam.dttmLastUpdated = dttmLastUpd;
                multiparam.searchId = thirdNode.searchId;
                multiparam.currencyId = secondNode.currencyTypeId;
                multiparam.adminTrackingTableName = adminTrackTableName;
                multiparam.adminTrackDisplayld = adminTrackDisplayFld;
                objNode = objXmlDocument.SelectSingleNode("//internal[@name='Duplicate_Flag']");



                objflag = this.CreateField(multiparam);
                if (objNode != null)
                {
                    objNode.InnerText = !objflag ? "Yes" : "No";
                }

                return XMLDoc;
            }

            catch (InvalidOperationException objEx)
            {
                throw new RMAppException(objEx.Message, objEx);
            }
            catch (RMAppException objException)
            {
                throw new RMAppException(objException.Message, objException);
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableField.Save.Err", this.clientId), objException);
            }
        }
        private void GroupAssoField(int fieldTypeId, bool isAdmin, string groupAssoField, string systemTableName, string sysFieldName)
        {
            bool isCyclicCase = default(bool);
            if (fieldTypeId.Equals(6) && isAdmin && !string.IsNullOrEmpty(groupAssoField))
            {
                string message = string.Empty;
                if (groupAssoField.IndexOf("'") >= 0)
                {
                    groupAssoField = groupAssoField.Replace("'", "`");
                }

                isCyclicCase = this.CheckCyclicDependency(systemTableName, sysFieldName, groupAssoField, out message);
                if (isCyclicCase)
                {
                    throw new System.InvalidOperationException(message);
                }
            }
        }
        private int FetchCodeDetails(int fieldTypeId, ref int currencyTypeId, ref XmlNode objNode, ref XmlDocument objXmlDocument)
        {
            LocalCache objCache = null;
            SysSettings objSettings = null;
            int codeFileId = 0;
            switch (fieldTypeId)
            {
                case 9:
                case 15:
                    objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    codeFileId = objCache.GetTableId("STATES");
                    break;
                case 2:
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']");
                    if (objNode != null)
                    {
                        currencyTypeId = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
                    }

                    if (currencyTypeId == 0)
                    {
                        objSettings = new SysSettings(this.connString, this.clientId, this.configKeys, this.connectionStrings);
                        currencyTypeId = objSettings.BaseCurrencyType;
                    }

                    codeFileId = currencyTypeId;
                    break;
                default:
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']");
                    if (objNode != null)
                    {
                        codeFileId = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
                    }
                    break;
            }
            return codeFileId;
        }
        private int GetParamField(DbConnection objConnection, bool isPowerview, ref StringBuilder convertedAspx, string pvViewXml, string pvUXXml, string formName, DataRow dataRow)
        {
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbParameter objParamXml = null;
            DbParameter objParamUxXml = null;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);
            int updateId;
            string pageName = string.Empty;
            if (isPowerview)
            {
                cmd = objConnection.CreateCommand();
                objParamXml = cmd.CreateParameter();
                objParamXml.Direction = ParameterDirection.Input;
                objParamXml.Value = pvViewXml;
                objParamXml.ParameterName = "XML";
                objParamXml.SourceColumn = "VIEW_XML";

                objParam = cmd.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.Value = convertedAspx.ToString();
                objParam.ParameterName = "ASPX";
                objParam.SourceColumn = "PAGE_CONTENT";

                objParamUxXml = cmd.CreateParameter();
                objParamUxXml.Direction = ParameterDirection.Input;
                objParamUxXml.Value = pvUXXml;
                objParamUxXml.ParameterName = "UXVIEWXML";
                objParamUxXml.SourceColumn = "UX_VIEW_XML";

                cmd.Parameters.Add(objParamXml);
                cmd.Parameters.Add(objParam);
                cmd.Parameters.Add(objParamUxXml);

                pageName = formName.Replace("xml", "aspx");
                sqlCmd.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + pageName.Replace("|", string.Empty) + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + dataRow["FORM_NAME"].ToString() + "' AND VIEW_ID = " + dataRow["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
                cmd.CommandText = sqlCmd.ToString();
                updateId = cmd.ExecuteNonQuery();
            }
            else
            {
                cmd = objConnection.CreateCommand();
                objParam = cmd.CreateParameter();
                objParam.Direction = ParameterDirection.Input;
                objParam.Value = convertedAspx.ToString();
                objParam.ParameterName = "ASPX";
                objParam.SourceColumn = "PAGE_CONTENT";
                cmd.Parameters.Add(objParam);

                pageName = dataRow["FORM_NAME"].ToString().Replace("xml", "aspx");
                sqlCmd.Append("UPDATE NET_VIEW_FORMS SET PAGE_CONTENT = ~ASPX~,PAGE_NAME = '" + pageName.Replace("|", string.Empty) + "',LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "' WHERE FORM_NAME = '" + dataRow["FORM_NAME"].ToString() + "' AND VIEW_ID = " + dataRow["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
                cmd.CommandText = sqlCmd.ToString();
                updateId = cmd.ExecuteNonQuery();
            }
            return updateId;
        }
        private bool FetchReadonly(XmlElement objElm)
        {
            bool isSucceed = false;
            bool isReadOnly = default(bool);
            if (objElm != null && objElm.Attributes["readonly"] != null)
            {
                isReadOnly = Conversion.CastToType<bool>(objElm.Attributes["readonly"].Value, out isSucceed);
            }
            return isReadOnly;
        }
        private bool FetchPowerViewDefinition(DataRow dataRow, bool isReadOnly, bool isPowerviewable, ref ParamDetailsStruct paramDetails, PowerViewUpgrade pvUpgrade, ref string pvViewXml, ref string pvUXXml)
        {


            string pageName = string.Empty;
            XmlDocument xmlUxDocument;
            Dictionary<string, object> inputParam;
            if ((dataRow["VIEW_ID"].ToString() == "0" || !isPowerviewable) && dataRow["FORM_NAME"].ToString().IndexOf("admintracking") < 0)
            {

                inputParam = new Dictionary<string, object>
                    { { "p_objXMLDocument", paramDetails.xmlDocument },
                        { "p_iClientId",  this.clientId },
                        { "authToken", paramDetails.authToken },
                        { "configJson", this.configKeys },
                        { "p_sUserId", this.userId },
                        {"dsnName",this.dsnName },
                   {"ConnectionStringKeys",this.connectionStrings },
                   {"bAdminTableList",false }
                    };
                UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref paramDetails.arrayAdminTables, paramDetails.xmlDocument, paramDetails.currentMode, string.Empty, paramDetails.currentSection, paramDetails.admintrackingTableType);


            }
            else if ((dataRow["VIEW_ID"].ToString() == "0" || !isPowerviewable) && paramDetails.formName.IndexOf("admintracking.xml") > -1)
            {


                GetAspxDetails(pvUpgrade, dataRow, paramDetails, ref isReadOnly, ref paramDetails.convertedAspx, ref paramDetails.updateId, ref pageName);
                return true;
            }

            else if (!dataRow["VIEW_ID"].ToString().Equals("0") && isPowerviewable)
            {
                xmlUxDocument = new XmlDocument();
                xmlUxDocument.LoadXml(dataRow["UX_VIEW_XML"].ToString());
                UTILITY.UpdateSuppDefinition(paramDetails.xmlDocument, xmlUxDocument, paramDetails.currentMode, this.clientId, this.configKeys, paramDetails.authToken);
                pvViewXml = paramDetails.xmlDocument.OuterXml;
                pvUXXml = xmlUxDocument.OuterXml;
                paramDetails.isPowerview = true;
            }
            else
            {
                return true;
            }

            return false;

        }
        private void AddPowerViewDefinition(DbConnection objConnection, DataSet dataSet, PowerViewUpgrade pvUpgrade, bool isPowerviewable, string authToken, int admintrackingTableType)
        {
            XmlDocument xmlDocument = new XmlDocument();

            XmlDocument xmlAdminDocument = new XmlDocument();
            PowerViewMode currentMode = PowerViewMode.SUPP;
            UpgradeSection currentSection = UpgradeSection.ONLYSUPP;
            string pvViewXml = string.Empty;
            string pvUXXml = string.Empty;
            bool isTopDown = default(bool);
            int updateId = 0;

            StringBuilder convertedAspx = null;
            bool isReadOnly = default(bool);
            XmlElement objElm;
            StringBuilder adminTablesCount = new StringBuilder(string.Empty);
            ArrayList arrayAdminTables = new ArrayList();
            string formName = string.Empty;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);
            int i = 0;
            bool isContinue = false;
            objConnection.Open();
            foreach (DataRow dataRow in dataSet.Tables[0].Rows)
            {
                if (i < dataSet.Tables[0].Rows.Count)
                {
                    string rowval = Conversion.ConvertObjToStr(dataSet.Tables[0].Rows[i]["VIEW_XML"]);
                    if (string.IsNullOrEmpty(rowval))
                    {
                        continue;
                    }
                    formName = dataRow["FORM_NAME"].ToString();
                    ParamDetailsStruct paramDetails = new ParamDetailsStruct();
                    paramDetails.arrayAdminTables = arrayAdminTables;
                    paramDetails.currentMode = currentMode;
                    paramDetails.currentSection = currentSection;
                    paramDetails.adminTablesCount = adminTablesCount;
                    paramDetails.objConnection = objConnection;
                    paramDetails.authToken = authToken;
                    paramDetails.admintrackingTableType = admintrackingTableType;
                    paramDetails.formName = formName;
                    paramDetails.xmlAdminDocument = xmlAdminDocument;
                    paramDetails.xmlDocument = xmlDocument;
                    paramDetails.updateId = updateId;
                    paramDetails.convertedAspx = convertedAspx;
                    sqlCmd.Remove(0, sqlCmd.Length);
                    xmlDocument.LoadXml(dataRow["VIEW_XML"].ToString());
                    objElm = (XmlElement)xmlDocument.GetElementsByTagName("form")[0];

                    isReadOnly = FetchReadonly(objElm);
                    isContinue = FetchPowerViewDefinition(dataRow, isReadOnly, isPowerviewable, ref paramDetails, pvUpgrade, ref pvViewXml, ref pvUXXml);
                    if (isContinue)
                    {
                        continue;
                    }

                    this.SetTopDownAndReadOnly(paramDetails.xmlDocument, out isTopDown, out isReadOnly);

                    pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, paramDetails.xmlDocument, dataRow["FORM_NAME"].ToString(), out convertedAspx, ConnectString);
                    updateId = GetParamField(paramDetails.objConnection, paramDetails.isPowerview, ref convertedAspx, pvViewXml, pvUXXml, paramDetails.formName, dataRow);
                }

                i++;
            }
        }
        /// <summary>
        /// Function upgrades aspx of specified form in NET_VIEW_FORMS table
        /// </summary>
        /// <param name="xmlToUpgrade">Form Name to be upgraded</param>
        /// <returns></returns>
        public bool UpgradeXmlToAspx(string xmlName, bool isPowerviewable, string authToken, int admintrackingTableType = 0)
        {



            DbConnection objConnection = null;

            StringBuilder selectSql = new StringBuilder(string.Empty);

            bool isSuccess = false;


            try
            {
                selectSql.Append("SELECT FORM_NAME,VIEW_XML,VIEW_ID,UX_VIEW_XML FROM NET_VIEW_FORMS WHERE FORM_NAME NOT LIKE '%LIST.XML' AND FORM_NAME NOT LIKE '%.XSL' AND FORM_NAME NOT LIKE '%.SCC' AND DATA_SOURCE_ID ='" + dsnId + "'");
                if (xmlName != string.Empty)
                {
                    selectSql.Append("AND FORM_NAME = '");
                    selectSql.Append(xmlName);
                    selectSql.Append("'");
                }

                using (DataSet dataSet = DbFactory.GetDataSet(this.netViewFormsConnString, selectSql.ToString(), this.clientId))
                {
                    using (objConnection = DbFactory.GetDbConnection(this.netViewFormsConnString))
                    {
                        PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(this.clientId, this.configKeys, this.connectionStrings);



                        if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
                        {
                            AddPowerViewDefinition(objConnection, dataSet, pvUpgrade, isPowerviewable, authToken, admintrackingTableType);
                        }
                        else
                        {
                            isSuccess = false;
                            return isSuccess;
                        }
                    }

                    isSuccess = true;
                }

                return isSuccess;
            }
            catch (RMAppException)
            {
                throw;
            }

            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpgradeXmlToAspx.Error", this.clientId), ex);
            }
        }
        private void GetAspxDetails(PowerViewUpgrade pvUpgrade, DataRow dataRow, ParamDetailsStruct paramDetails, ref bool isReadOnly, ref StringBuilder convertedAspx, ref int updateId, ref string pageName)
        {
            DbParameter objParam = null;
            DbParameter objParamXml = null;

            DbParameter objParamUxXml = null;
            bool isTopDown = default(bool);
            XmlDocument xmlUxDocument;
            int adminTableRows = 0;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);
            DbParameter objParamCaption = null;
            DbCommand cmd = null;
            string sqlAdminTablesList = string.Empty;
            Dictionary<string, object> inputParam;
            inputParam = new Dictionary<string, object>
                    { { "p_objXMLDocument", paramDetails.xmlDocument },
                        { "p_iClientId",  this.clientId },
                        { "authToken", paramDetails.authToken },
                        { "configJson", this.configKeys },
                        { "p_sUserId", this.userId },
                        {"dsnName",this.dsnName },
                   {"ConnectionStringKeys",this.connectionStrings },
                   {"bAdminTableList",true }
                    };
            UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref paramDetails.arrayAdminTables, paramDetails.xmlAdminDocument, paramDetails.currentMode, string.Empty, paramDetails.currentSection, paramDetails.admintrackingTableType);
            XslCompiledTransform xslModify = new XslCompiledTransform();
            RMConfigurator objRMConfig = new RMConfigurator(this.configKeys);
            XsltSettings sets = new XsltSettings(true, true);
            var resolver = new XmlUrlResolver();
            //string pathName = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\xmlTransform.xslt");
            string pathName = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, Path.Combine("PowerViewUpgrade", "xmlTransform.xslt"));
            xslModify.Load(pathName, sets, resolver);
            foreach (string[] arrayItem in paramDetails.arrayAdminTables)
            {
                xmlUxDocument = new XmlDocument();
                paramDetails.xmlAdminDocument.LoadXml(paramDetails.xmlDocument.OuterXml);
                xmlUxDocument.LoadXml(dataRow["UX_VIEW_XML"].ToString());
                sqlCmd.Remove(0, sqlCmd.Length);
                paramDetails.adminTablesCount.Remove(0, paramDetails.adminTablesCount.Length);
                ((XmlElement)paramDetails.xmlAdminDocument.GetElementsByTagName("form")[0]).SetAttribute("supp", arrayItem[0].ToString());
                (paramDetails.xmlAdminDocument.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = "admintracking|" + arrayItem[0].ToString();
                inputParam.Clear();
                inputParam = new Dictionary<string, object>();
                inputParam.Add("p_sUserId", this.userId);
                inputParam.Add("dsnName", this.dsnName);
                inputParam.Add("p_iClientId", this.clientId);
                inputParam.Add("configJson", this.configKeys);
                inputParam.Add("ConnectionStringKeys", this.connectionStrings);
                inputParam.Add("authToken", paramDetails.authToken);
                inputParam.Add("p_objXMLDocument", paramDetails.xmlAdminDocument);
                inputParam.Add("bAdminTableList", false);
                UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref paramDetails.arrayAdminTables, paramDetails.xmlAdminDocument, paramDetails.currentMode, string.Empty, paramDetails.currentSection, paramDetails.admintrackingTableType);

                this.SetTopDownAndReadOnly(paramDetails.xmlDocument, out isTopDown, out isReadOnly);
                this.SetTopDownAndReadOnly(xmlUxDocument, out isTopDown, out isReadOnly);
                ((XmlElement)xmlUxDocument.GetElementsByTagName("form")[0]).SetAttribute("supp", arrayItem[0].ToString());
                (xmlUxDocument.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = String.Format("admintracking|{0}", arrayItem[0].ToString());
                inputParam.Remove("p_objXMLDocument");
                inputParam.Add("p_objXMLDocument", xmlUxDocument);
                UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref paramDetails.arrayAdminTables, xmlUxDocument, paramDetails.currentMode, string.Empty, paramDetails.currentSection, paramDetails.admintrackingTableType);
                XsltArgumentList xslArg = new XsltArgumentList();
                StringWriter sw = new StringWriter();



                xslModify.Transform(xmlUxDocument, xslArg, sw);
                XmlDocument objUpdXml = new XmlDocument();
                objUpdXml.LoadXml(sw.ToString());
                pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, paramDetails.xmlAdminDocument, paramDetails.formName.Insert(paramDetails.formName.IndexOf('.'), arrayItem[0].ToString()), out convertedAspx, ConnectString);
                cmd = paramDetails.objConnection.CreateCommand();
                paramDetails.adminTablesCount.AppendFormat("SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME = '{0}' AND DATA_SOURCE_ID = '{1}'", string.Format("admintracking|{0}.xml", arrayItem[0]), dsnId);
                cmd.CommandText = paramDetails.adminTablesCount.ToString();
                adminTableRows = Convert.ToInt32(cmd.ExecuteScalar());
                if (adminTableRows <= 0)
                {
                    cmd = paramDetails.objConnection.CreateCommand();

                    objParamXml = cmd.CreateParameter();
                    objParamXml.Direction = ParameterDirection.Input;
                    objParamXml.Value = paramDetails.xmlAdminDocument.OuterXml;
                    objParamXml.ParameterName = "XML";
                    objParamXml.SourceColumn = "VIEW_XML";

                    objParam = cmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = convertedAspx.ToString();
                    objParam.ParameterName = "ASPX";
                    objParam.SourceColumn = "PAGE_CONTENT";

                    objParamCaption = cmd.CreateParameter();
                    objParamCaption.Direction = ParameterDirection.Input;
                    objParamCaption.Value = Convert.ToString(arrayItem[1]);
                    objParamCaption.ParameterName = "PRMCAPTION";
                    objParamCaption.SourceColumn = "CAPTION";

                    objParamUxXml = cmd.CreateParameter();
                    objParamUxXml.Direction = ParameterDirection.Input;
                    objParamUxXml.Value = objUpdXml.OuterXml;
                    objParamUxXml.ParameterName = "UXVIEWXML";
                    objParamUxXml.SourceColumn = "UX_VIEW_XML";

                    cmd.Parameters.Add(objParamCaption);
                    cmd.Parameters.Add(objParamXml);
                    cmd.Parameters.Add(objParam);
                    cmd.Parameters.Add(objParamUxXml);

                    sqlAdminTablesList = "INSERT INTO NET_VIEW_FORMS(VIEW_ID,FORM_NAME,TOPLEVEL,CAPTION,VIEW_XML,PAGE_CONTENT,PAGE_NAME,LAST_UPDATED,DATA_SOURCE_ID,UX_VIEW_XML) VALUES (" +
                                          "0" + ",'" + "admintracking|" + arrayItem[0] + ".xml" +
                                          "'," + "1" + ",~PRMCAPTION~," +
                                          "~XML~,~ASPX~,'" + "admintracking" + arrayItem[0] + ".aspx" + "','" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + dsnId + "',~UXVIEWXML~)";
                    cmd.CommandText = sqlAdminTablesList;
                    updateId = cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd = paramDetails.objConnection.CreateCommand();
                    objParamXml = cmd.CreateParameter();
                    objParamXml.Direction = ParameterDirection.Input;
                    objParamXml.Value = paramDetails.xmlAdminDocument.OuterXml;
                    objParamXml.ParameterName = "XML";
                    objParamXml.SourceColumn = "VIEW_XML";
                    objParam = cmd.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = convertedAspx.ToString();
                    objParam.ParameterName = "ASPX";
                    objParam.SourceColumn = "PAGE_CONTENT";

                    objParamUxXml = cmd.CreateParameter();
                    objParamUxXml.Direction = ParameterDirection.Input;
                    objParamUxXml.Value = objUpdXml.OuterXml;
                    objParamUxXml.ParameterName = "UXVIEWXML";
                    objParamUxXml.SourceColumn = "UX_VIEW_XML";


                    cmd.Parameters.Add(objParamXml);
                    cmd.Parameters.Add(objParam);
                    cmd.Parameters.Add(objParamUxXml);

                    pageName = paramDetails.formName.Replace("xml", "aspx");
                    sqlCmd.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + "admintracking" + arrayItem[0] + ".aspx" + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + "admintracking|" + arrayItem[0] + ".xml" + "' AND VIEW_ID = " + dataRow["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
                    cmd.CommandText = sqlCmd.ToString();
                    updateId = cmd.ExecuteNonQuery();
                }
            }
        }
        /// <summary>
        /// Check form is readonly and is Top Down.
        /// </summary>
        /// <param name="xmlDocument">Xml Form Document.</param>
        /// <param name="isTopDown">Is Top Down.</param>
        /// <param name="isReadOnly">Is Read Only.</param>
        private void SetTopDownAndReadOnly(XmlDocument xmlDocument, out bool isTopDown, out bool isReadOnly)
        {
            isTopDown = default(bool);
            isReadOnly = default(bool);
            XmlElement objForm = default(XmlElement);

            if (xmlDocument.GetElementsByTagName("form").Count > 0)
            {
                objForm = (XmlElement)xmlDocument.GetElementsByTagName("form").Item(0);
                if (!object.ReferenceEquals(objForm, null))
                {
                    if (objForm.HasAttribute("LayOut"))
                    {
                        isTopDown = !objForm.GetAttribute("LayOut").Equals("0");
                    }

                    if (objForm.HasAttribute("readonly") && !object.ReferenceEquals(objForm.Attributes["readonly"], null) && Conversion.ConvertStrToBool(objForm.Attributes["readonly"].Value))
                    {
                        isReadOnly = !objForm.GetAttribute("readonly").Equals("0");
                    }
                }
            }
        }

        /// <summary>
        /// Function upgrades/inserts aspx of specified form in JURIS_VIEWS table
        /// </summary>
        /// <param name="stateSuppName">The state name for which the upgrade needs to be run</param>
        /// <returns>It returns whether the conversion was successful</returns>
        public bool UpgradeXmlToAspxJuris(string stateSuppName, string authToken)
        {
            XmlDocument xmlDocument = new XmlDocument();

            StringBuilder convertedAspx;
            int updateId = 0;
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbConnection objConnection = null;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);

            ArrayList arrayAdminTables = new ArrayList();
            bool isSuccess = false;
            string formName = string.Empty;
            XmlDocument objJuris = null;
            XmlNodeList objJurisData = null;
            XmlDocument objIndividualStateData = null;
            int stateId = 0;
            object objDataSourceDB = null;
            StringBuilder response = new StringBuilder();
            PowerViewMode currentMode = PowerViewMode.JURIS;
            UpgradeSection currentSection = UpgradeSection.ONLYJURIS;

            try
            {
                using (objConnection = DbFactory.GetDbConnection(this.netViewFormsConnString))
                {
                    PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(this.clientId, this.configKeys, this.connectionStrings);
                    objConnection.Open();
                    objJuris = new XmlDocument();
                    Dictionary<string, object> inputParam;

                    inputParam = new Dictionary<string, object>
                    { { "p_objXMLDocument", xmlDocument },
                        { "p_iClientId",  this.clientId },
                        { "authToken", authToken },
                        { "configJson", this.configKeys },
                        { "p_sUserId", this.userId },
                        {"dsnName",this.dsnName },
                   {"ConnectionStringKeys",this.connectionStrings },
                   {"bAdminTableList",false }
                    };
                    UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref arrayAdminTables, objJuris, currentMode, stateSuppName, currentSection);

                    objJurisData = objJuris.SelectNodes("/JurisData/*");

                    foreach (XmlNode objJurisNode in objJurisData)
                    {
                        sqlCmd.Remove(0, sqlCmd.Length);

                        stateId = int.Parse(objJurisNode.Attributes["StateId"].Value);
                        objIndividualStateData = new XmlDocument();
                        objIndividualStateData.LoadXml(objJurisNode.OuterXml);

                        pvUpgrade.UpgradeXmlTagToAspxFormJuris(false, false, objIndividualStateData, formName, out convertedAspx);

                        response.Append("<%@ Import Namespace=\"System.Data\" %> <%@ Import Namespace=\"System.Xml\" %> <%@ Register Assembly=\"AjaxControlToolkit\" Namespace=\"AjaxControlToolkit\" TagPrefix=\"cc1\" %>");
                        response.Append("<%@ Register Src=\"~/UI/Shared/Controls/CodeLookUp.ascx\" TagName=\"CodeLookUp\" TagPrefix=\"uc\" %>");
                        response.Append("<%@ Register Src=\"~/UI/Shared/Controls/UserControlDataGrid.ascx\" TagName=\"UserControlDataGrid\" TagPrefix=\"dg\" %>");
                        response.Append("<%@ Register Src=\"~/UI/Shared/Controls/MultiCodeLookup.ascx\" TagName=\"MultiCode\" TagPrefix=\"uc\" %>");
                        response.Append("<%@ Register Src=\"~/UI/Shared/Controls/PleaseWaitDialog.ascx\" TagName=\"PleaseWaitDialog\"   TagPrefix=\"uc\" %>");
                        response.Append("<%@ Register Assembly=\"MultiCurrencyCustomControl\" Namespace=\"MultiCurrencyCustomControl\" TagPrefix=\"mc\" %>");
                        response.Append(convertedAspx.ToString());

                        sqlCmd.Append("SELECT DATA_SOURCE_ID FROM JURIS_VIEWS WHERE DATA_SOURCE_ID = " + dsnId + " AND STATE_ID = " + stateId.ToString());
                        cmd = objConnection.CreateCommand();
                        cmd.CommandText = sqlCmd.ToString();
                        objDataSourceDB = cmd.ExecuteScalar();
                        cmd = objConnection.CreateCommand();
                        objParam = cmd.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = response.ToString();
                        objParam.ParameterName = "ASPX";
                        objParam.SourceColumn = "PAGE_CONTENT";
                        cmd.Parameters.Add(objParam);
                        sqlCmd.Remove(0, sqlCmd.Length);
                        if (objDataSourceDB == null)
                        {
                            sqlCmd.Append("INSERT INTO JURIS_VIEWS(DATA_SOURCE_ID, STATE_ID, LAST_UPDATED, PAGE_CONTENT) VALUES(" + dsnId + "," + stateId.ToString() + ",'" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "', ~ASPX~ )");
                        }
                        else
                        {
                            sqlCmd.Append("UPDATE JURIS_VIEWS SET LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "', PAGE_CONTENT=~ASPX~ WHERE DATA_SOURCE_ID = " + dsnId + "AND STATE_ID = " + stateId.ToString());
                        }

                        convertedAspx.Remove(0, convertedAspx.Length);
                        response.Remove(0, convertedAspx.Length);
                        cmd.CommandText = sqlCmd.ToString();
                        updateId = cmd.ExecuteNonQuery();
                    }

                    isSuccess = true;
                }

                return isSuccess;
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpgradeXmlToAspx.Error", clientId), ex);
            }
        }

        private void SwitchForFieldCreation(LocalCache objCache, DbConnection objCon, DbCommand objCmd, MultiParamStruct multiparam, ref int textFieldSize, ref int webLinkRowId)
        {
            string sqlQuery = string.Empty;

            switch (multiparam.fieldType)
            {
                case 0:
                    textFieldSize = multiparam.fieldSize;
                    break;
                case 3:
                    textFieldSize = 8;
                    break;
                case 4:
                    textFieldSize = 6;
                    break;
                case 10:
                case 12:
                case 18:
                case 19:
                    textFieldSize = 25;
                    break;
                case 13:
                    textFieldSize = 20;
                    break;
                case 15:
                    multiparam.codeFileId = objCache.GetTableId("STATES");
                    break;
                case 23:
                    webLinkRowId = multiparam.codeFileId;
                    multiparam.codeFileId = 0;
                    break;

                case 38:
                    textFieldSize = 100;
                    break;
                case 39:
                case 42:
                    textFieldSize = 50;
                    break;
                default:
                    textFieldSize = 0;
                    break;
            }

            if ((multiparam.fieldType < 14 || multiparam.fieldType > 17) && multiparam.fieldType != 22 && multiparam.fieldType != 26)
            {

                if (multiparam.fieldType == 6 || multiparam.fieldType == 31)
                {
                    switch (objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            sqlQuery = "ALTER TABLE " + multiparam.systemTableName.ToUpper().Trim() + " ADD " +
                                fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, multiparam.fieldType, textFieldSize) + " DEFAULT 0 WITH VALUES NULL";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sqlQuery = "ALTER TABLE " + multiparam.systemTableName.ToUpper().Trim() + " ADD (" +
                                fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, multiparam.fieldType, textFieldSize) + " DEFAULT 0 NULL)";
                            break;
                    }
                }
                else
                {

                    switch (objCon.DatabaseType)
                    {
                        case eDatabaseType.DBMS_IS_SQLSRVR:
                            sqlQuery = "ALTER TABLE " + multiparam.systemTableName.ToUpper().Trim() + " ADD " +
                                fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, multiparam.fieldType, textFieldSize) + " NULL";
                            break;
                        case eDatabaseType.DBMS_IS_ORACLE:
                            sqlQuery = "ALTER TABLE " + multiparam.systemTableName.ToUpper().Trim() + " ADD (" +
                                fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, multiparam.fieldType, textFieldSize) + " NULL)";
                            break;
                    }
                }

                objCmd.CommandText = sqlQuery;
                objCmd.ExecuteNonQuery();

            }

        }
        private void GetMultiParamField(LocalCache objCache, DbConnection objCon, DbCommand objCmd, ref int textFieldSize, ref int fieldIdentifier, ref bool prevDeletedStatus, ref MultiParamStruct multiparam)
        {
            string sqlQuery = string.Empty;
            string sqlSearch = string.Empty;
            string sqlDisplay = string.Empty;
            int webLinkRowId = 0;
            int helpId = 0;
            DbReader objreader = null;
            if (multiparam.fieldId == 0)
            {
                fieldName = this.ExtendFieldName(multiparam.systemFieldName, multiparam.fieldType);
                SwitchForFieldCreation(objCache, objCon, objCmd, multiparam, ref textFieldSize, ref webLinkRowId);
                fieldIdentifier = Utilities.GetNextUID(this.ConnectString, "SUPP_DICTIONARY", clientId);
                helpId = Utilities.GetNextUID(this.ConnectString, "HELP_DEF", clientId);

                sqlQuery = "INSERT INTO SUPP_DICTIONARY(FIELD_ID,SEQ_NUM,SUPP_TABLE_NAME,USER_PROMPT,SYS_FIELD_NAME," +
               "DELETE_FLAG,FIELD_TYPE,FIELD_SIZE,REQUIRED_FLAG,IS_PATTERNED,LOOKUP_FLAG," +
               "CODE_FILE_ID,HELP_CONTEXT_ID,GRP_ASSOC_FLAG,NETVISIBLE_FLAG,ASSOC_FIELD,PATTERN,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,LINE_OF_BUSINESS," +
               "HIDE_LOB_GC_FLAG,HIDE_LOB_WC_FLAG,HIDE_LOB_VA_FLAG,HIDE_LOB_NO_FLAG,HIDE_LOB_PC_FLAG,FAS_REPORTABLE,MULTISELECT,HTMLTXTCNFG,HIDE_LOB_HC_FLAG,WEB_LINK_ID,IS_SEARCHABLE,CURRENCY_CODE,ADMIN_TRACK_TABLE_NAME,ADMIN_TRACK_DISPLAY_FLD)" +
               "VALUES ( " + fieldIdentifier + "," + fieldIdentifier + ",'" + multiparam.systemTableName.ToUpper().Trim() + "','" +
              multiparam.userFieldName + "','" + fieldName + "',0," + multiparam.fieldType + "," +
               textFieldSize + "," + multiparam.requiredId + "," + multiparam.patternId + "," +
               multiparam.lookupId + "," + multiparam.codeFileId + "," + helpId + "," + multiparam.groupAssociationId + "," + multiparam.netVisibleId + ",'" +
               multiparam.groupAssocField + "','" + multiparam.patternString + "','" + this.userName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",'" + multiparam.lob.ToString() + "'," + multiparam.lobGC + "," + multiparam.lobWC + "," +
               multiparam.lobVA + "," + multiparam.lobNOC + "," + multiparam.lobPC + "," + multiparam.fasReportableId + "," + multiparam.multiSelectId + "," + multiparam.htmltextConfigId + "," + multiparam.lobHC + "," + webLinkRowId + "," + multiparam.searchId + "," + multiparam.currencyId +
               ",'" + multiparam.adminTrackingTableName + "', '" + multiparam.adminTrackDisplayld + "')";

                objCmd.CommandText = sqlQuery;
                objCmd.ExecuteNonQuery();

                if (multiparam.fieldType == 22)
                {
                    sqlSearch = "INSERT INTO SUPP_USERGROUP_DICT(FIELD_ID,USER_GROUP_IND)"
                       + "VALUES ( " + fieldIdentifier + ", " + multiparam.userGroupsId + ")";

                    objCmd.CommandText = sqlSearch;
                    objCmd.ExecuteNonQuery();
                }
                if (multiparam.fieldType == 6 && multiparam.systemTableName == "EVENT_X_OSHA_SUPP")
                {
                    sqlDisplay = "SELECT DISPLAY_CAT FROM SEARCH_DICTIONARY WHERE DISPLAY_CAT='OSHA Supplemental' ";

                    objCmd.CommandText = sqlDisplay;
                    using (objreader = DbFactory.GetDbReader(this.connString, sqlDisplay))
                    {
                        if (!objreader.Read())
                        {
                            sqlSearch = "INSERT INTO SEARCH_DICTIONARY(FIELD_ID,CAT_ID,FIELD_NAME,FIELD_DESC,FIELD_TABLE,DISPLAY_CAT,CODE_TABLE,FIELD_TYPE)"
                            + "VALUES ( '" + fieldIdentifier + "',1,'" + fieldName + "','" + multiparam.userFieldName + "','"
                            + multiparam.systemTableName.ToUpper().Trim() + "','OSHA Supplemental', 'YES_NO',3)";

                            objCmd.CommandText = sqlSearch;
                            objCmd.ExecuteNonQuery();
                        }


                    }
                }
           
            }
            else
            {
                if (multiparam.deleteId == 0)
                {
                    sqlQuery = "SELECT DELETE_FLAG FROM SUPP_DICTIONARY WHERE FIELD_ID=" + multiparam.fieldId;
                    objCmd.CommandText = sqlQuery;
                    prevDeletedStatus = Convert.ToBoolean(objCmd.ExecuteScalar());
                }

                if (multiparam.fieldType == 23)
                {
                    webLinkRowId = multiparam.codeFileId;
                    multiparam.codeFileId = 0;
                }

                fieldIdentifier = multiparam.fieldId;
                helpId = multiparam.helpTextId;
                sqlQuery = "UPDATE SUPP_DICTIONARY SET USER_PROMPT='" + multiparam.userFieldName + "',DELETE_FLAG=" + multiparam.deleteId + ",FIELD_TYPE=" + multiparam.fieldType +
                  ",REQUIRED_FLAG=" + multiparam.requiredId + ",FAS_REPORTABLE=" + multiparam.fasReportableId + ",IS_PATTERNED=" + multiparam.patternId + ", LOOKUP_FLAG=" + multiparam.lookupId +
                  ",CODE_FILE_ID=" + multiparam.codeFileId + ",HELP_CONTEXT_ID=" + helpId + ",GRP_ASSOC_FLAG=" + multiparam.groupAssociationId + ", HTMLTXTCNFG=" + multiparam.htmltextConfigId +
                  ",NETVISIBLE_FLAG=" + multiparam.netVisibleId + ",ASSOC_FIELD='" + multiparam.groupAssocField +
                  "',PATTERN='" + multiparam.patternString + "',UPDATED_BY_USER='" + this.userName + "',DTTM_RCD_LAST_UPD=" +
                  Conversion.ToDbDateTime(DateTime.Now) + " ,LINE_OF_BUSINESS = '" + multiparam.lob.ToString() + "' ,CURRENCY_CODE =" + multiparam.currencyId + ",HIDE_LOB_GC_FLAG=" + multiparam.lobGC + ",HIDE_LOB_WC_FLAG=" + multiparam.lobWC + ",HIDE_LOB_VA_FLAG=" + multiparam.lobVA + ",HIDE_LOB_NO_FLAG=" + multiparam.lobNOC + ",HIDE_LOB_PC_FLAG=" + multiparam.lobPC + ",HIDE_LOB_HC_FLAG=" + multiparam.lobHC + ",WEB_LINK_ID=" + webLinkRowId + ",IS_SEARCHABLE=" + multiparam.searchId
                  + ", ADMIN_TRACK_DISPLAY_FLD='" + multiparam.adminTrackDisplayld + "'" +
                  " WHERE FIELD_ID=" + multiparam.fieldId;
                objCmd.CommandText = sqlQuery;
                objCmd.ExecuteNonQuery();

                sqlSearch = "UPDATE SEARCH_DICTIONARY SET FIELD_DESC='" + multiparam.userFieldName + "' WHERE FIELD_ID=" + multiparam.fieldId;

                objCmd.CommandText = sqlSearch;
                objCmd.ExecuteNonQuery();
            }
        }
        private bool ExecuteCreateFieldQuery(MultiParamStruct multiparam, DbCommand objCmd, int fieldIdentifier, int textFieldSize, bool prevDeletedStatus)
        {
            string[] arrayId;
            string sqlQuery = string.Empty;
            bool isColumnUpdated = true;
            arrayId = multiparam.groupAssocArray.Split(' ');
            for (int ctrlList = 0; ctrlList < arrayId.Length; ctrlList++)
            {
                if (arrayId[ctrlList] != string.Empty)
                {
                    sqlQuery = "INSERT INTO SUPP_ASSOC(FIELD_ID,ASSOC_CODE_ID,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES (" + fieldIdentifier + "," + arrayId[ctrlList] + ",'" + userName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                    objCmd.CommandText = sqlQuery;
                    objCmd.ExecuteNonQuery();
                }
            }

            objCmd.Transaction.Commit();

            if (!multiparam.isAdmin)
            {

                MetaDataStruct metaData = new MetaDataStruct();
                metaData.fieldId = multiparam.fieldId;
                metaData.systemTableName = multiparam.systemTableName.ToUpper().Trim();
                metaData.userFieldName = multiparam.userFieldName;
                metaData.fieldName = multiparam.fieldId == 0 ? fieldName : multiparam.systemFieldName;
                metaData.fieldType = multiparam.fieldType;
                metaData.fieldSize = multiparam.fieldId == 0 ? textFieldSize : multiparam.fieldSize;
                metaData.deleteId = multiparam.deleteId;
                metaData.prevDeleted = prevDeletedStatus;
                metaData.relatedTableId = multiparam.codeFileId;
                this.UpdateHistoryTrackingMetaData(metaData);
            }

            if (multiparam.columnNum != 0 && multiparam.columns != string.Empty)
            {
                isColumnUpdated = this.UpdateGrid(multiparam.columnNum, multiparam.columns, multiparam.systemTableName, fieldName, multiparam.fieldId, multiparam.fieldType);
            }
            return isColumnUpdated;
        }
        /// <summary>
        /// Creates a Field in the Database Table
        /// </summary>
        /// <param name="fieldId">Field Id</param>

        private bool CreateField(MultiParamStruct multiparam)
        {


            string sqlQuery = string.Empty;
            int textFieldSize = 0;
            int fieldIdentifier = 0;
            bool prevDeletedStatus = false;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            LocalCache objCache = null;
            DbReader objreader = null;
            bool isColumnUpdated = true;


            try
            {
                using (objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    objCmd = objCon.CreateCommand();
                    objTrans = objCon.BeginTransaction();
                    objCmd.Transaction = objTrans;
                    using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        if (multiparam.fieldId == 0)
                        {
                            fieldName = this.ExtendFieldName(multiparam.systemFieldName, multiparam.fieldType);
                            string sQuery = "SELECT SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + multiparam.systemTableName + "' AND ";
                            sQuery += GetFieldName(objCon.DatabaseType, fieldName);
                            objCmd.CommandText = sQuery;
                            using (objreader = DbFactory.GetDbReader(this.ConnectString, sQuery))
                            {
                                if (objreader.Read())
                                {
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            string sQuery = "SELECT DTTM_RCD_LAST_UPD FROM SUPP_DICTIONARY WHERE FIELD_ID = " + multiparam.fieldId;
                            using (objreader = DbFactory.GetDbReader(this.ConnectString, sQuery))
                            {
                                while (objreader.Read())
                                {
                                    if (string.Compare(multiparam.dttmLastUpdated, objreader.GetValue("DTTM_RCD_LAST_UPD").ToString()) != 0)
                                    {
                                        throw new RMAppException(string.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.RecordAlreadyChanged", clientId), multiparam.userFieldName));
                                    }
                                }
                            }
                        }
                        GetMultiParamField(objCache, objCon, objCmd, ref textFieldSize, ref fieldIdentifier, ref prevDeletedStatus, ref multiparam);
                        sqlQuery = "DELETE FROM SUPP_ASSOC WHERE FIELD_ID=" + fieldIdentifier;
                        objCmd.CommandText = sqlQuery;
                        objCmd.ExecuteNonQuery();

                        isColumnUpdated = ExecuteCreateFieldQuery(multiparam, objCmd, fieldIdentifier, textFieldSize, prevDeletedStatus);
                    }
                }
            }
            catch (DataException)
            {
                throw;
            }
            catch (RMAppException)
            {

                objCmd.Transaction.Rollback();

                throw;
            }
            catch (Exception objException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", this.clientId), objException);
            }

            return true;
        }

        /// <summary>
        /// Getting Database DataType on basis of RM FieldType
        /// </summary>
        /// <param name="fieldType"></param>
        /// <param name="fieldSize"></param>
        /// <param name="dbType"></param>
        /// <param name="columnSize"></param>
        /// <param name="numericPrecision"></param>
        /// <param name="numericScale"></param>
        private void GetDbDataTypeAndSize(int fieldType, int fieldSize, ref string dbType, ref int columnSize, ref int numericPrecision, ref int numericScale)
        {
            DbConnection objConnection = null;
            using (objConnection = DbFactory.GetDbConnection(this.connString))
            {
                dbType = string.Empty;
                columnSize = 0;
                numericPrecision = 0;
                numericScale = 0;

                switch (fieldType)
                {
                    case 0:
                    case 3:
                    case 4:
                    case 10:
                    case 12:
                    case 13:
                        dbType = (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE) ? "VARCHAR2" : "VARCHAR";

                        columnSize = fieldSize;
                        break;
                    case 1:
                    case 2:
                        if (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            dbType = "NUMBER";
                            numericPrecision = 0;
                        }
                        else
                        {
                            dbType = "FLOAT";
                            numericPrecision = 53;
                        }
                        numericScale = 0;
                        break;
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 14:
                    case 15:
                    case 16:
                        dbType = (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE) ? "NUMBER" : "INT";
                        numericPrecision = 10;
                        numericScale = 0;
                        break;
                    case 22:
                    case 31:
                        switch (objConnection.DatabaseType)
                        {
                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                dbType = "INT";
                                break;
                            case eDatabaseType.DBMS_IS_ORACLE:
                                dbType = "NUMBER";
                                break;
                        }
                        numericPrecision = 10;
                        numericScale = 0;
                        break;
                    case 23:
                        switch (objConnection.DatabaseType)
                        {
                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                dbType = "VARCHAR(MAX)";
                                break;
                            case eDatabaseType.DBMS_IS_ORACLE:
                                dbType = "CLOB";
                                break;
                        }
                        break;

                    case 5:
                    case 25:
                    case 11:
                    case 34:
                        switch (objConnection.DatabaseType)
                        {
                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                dbType = "TEXT";
                                break;
                            case eDatabaseType.DBMS_IS_ORACLE:
                                dbType = "CLOB";
                                break;
                        }

                        break;
                }
            }
        }

        /// <summary>
        /// In case History Tracking is ON,then on creation or updation of Supplemental Field,
        /// an entry should be created or updated in HIST_TRACK_DICTIONARY. 
        /// </summary>
        /// <param name="fieldId"></param>
        /// <param name="systemTableName"></param>
        /// <param name="userFieldName"></param>
        /// <param name="fieldName"></param>
        /// <param name="fieldType"></param>
        /// <param name="fieldSize"></param>
        /// <param name="deleteId"></param>
        /// <param name="prevDeleted"></param>
        /// <param name="relatedTableId"></param>
        private void UpdateHistoryTrackingMetaData(MetaDataStruct metaData)
        {
            DbConnection objConnection = null;
            string sqlCommand = string.Empty;

            int tableId = 0;
            string relatedTableName = string.Empty;
            try
            {

                using (objConnection = DbFactory.GetDbConnection(this.connString))
                {
                    // Memo and FreeText types will not be supported by History Tracking Feature
                    if (metaData.fieldType == 5 || metaData.fieldType == 11 || metaData.fieldType == 17)
                    {
                        return;
                    }

                    objConnection.Open();

                    // Getting Table Id FROM HIST_TRACK_TABLES
                    sqlCommand = string.Format("SELECT TABLE_ID FROM HIST_TRACK_TABLES WHERE TABLE_NAME = {0}", Utilities.FormatSqlFieldValue(metaData.systemTableName));
                    tableId = Convert.ToInt32(objConnection.ExecuteScalar(sqlCommand));

                    // Getting related Table name in case of code/entity/state fields
                    switch (metaData.fieldType)
                    {
                        case 6:
                        case 8:
                        case 9:
                        case 14:
                        case 15:
                        case 16:
                            sqlCommand = string.Format("SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", metaData.relatedTableId);
                            relatedTableName = Convert.ToString(objConnection.ExecuteScalar(sqlCommand));
                            break;
                        default:
                            break;
                    }

                    fieldName = metaData.fieldName.ToUpper();

                    GetHistoryTrackData(ref objConnection, tableId, relatedTableName, metaData);

                    objConnection.Close();
                }

            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpdateHistoryTrackingMetaData.Error", clientId), objException);
            }
        }
        private void GetColumnDetails(ref DbConnection objConnection, SysSettings objSysSettings, int tableId, string relatedTableName, MetaDataStruct metaData)
        {
            string dbDataType = string.Empty;
            int columnId = 0;
            string sqlCommand = string.Empty;
            int columnSize = 0;
            int numericPrecision = 0;
            int numericScale = 0;
            if (metaData.deleteId == 0)
            {
                // User has only changed the user prompt name
                if (!metaData.prevDeleted)
                {
                    // In case User is simply updating the user friendly name/Code Table Name
                    sqlCommand = string.Format(@"UPDATE HIST_TRACK_DICTIONARY SET USER_PROMPT = {0},SYSTEM_TABLE_NAME={1}
                                                WHERE COLUMN_NAME ={2} AND TABLE_ID = {3}", Utilities.FormatSqlFieldValue(metaData.userFieldName),
                                         Utilities.FormatSqlFieldValue(relatedTableName),
                                         Utilities.FormatSqlFieldValue(fieldName), tableId);
                    objConnection.ExecuteNonQuery(sqlCommand);
                }
                else
                {
                    // User has unchecked the Deleted Flag.In this case,we have to insert entry in hist_track_dictionary
                    this.GetDbDataTypeAndSize(metaData.fieldType, metaData.fieldSize, ref dbDataType, ref columnSize, ref numericPrecision, ref numericScale);
                    // Inserting the record in HIST_TRACK_DICTIONARY
                    sqlCommand = (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE) ? string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,
                                                    DATATYPE,COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME)
                                                    VALUES(HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})",
                                             Utilities.FormatSqlFieldValue(fieldName), Utilities.FormatSqlFieldValue(metaData.userFieldName),
                                             tableId, Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                             numericScale, metaData.fieldType, Utilities.FormatSqlFieldValue(relatedTableName)) :
                                             string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                                    COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                                    ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Utilities.FormatSqlFieldValue(fieldName),
                                             Utilities.FormatSqlFieldValue(metaData.userFieldName), tableId,
                                             Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                             numericScale, metaData.fieldType, Utilities.FormatSqlFieldValue(relatedTableName));


                    objConnection.ExecuteNonQuery(sqlCommand);

                    // Altering Audit table in case this field is not the part of corresponding AUDIT TABLE
                    if (objSysSettings.HistTrackEnable)
                    {
                        this.ModifyAuditTable(tableId, metaData.systemTableName, fieldName, metaData.fieldType, metaData.fieldSize);
                    }
                }
            }
            else
            {
                // User has deleted that field

                // Getting Column Id from HIST_TRACK_DICTIONARY
                sqlCommand = string.Format(
                    @"SELECT COLUMN_ID FROM HIST_TRACK_DICTIONARY WHERE COLUMN_NAME ={0} AND TABLE_ID = {1}",
                    Utilities.FormatSqlFieldValue(fieldName), tableId);
                columnId = Convert.ToInt32(objConnection.ExecuteScalar(sqlCommand));

                // Deleting from HIST_TRACK_DICTIONARY and HIST_TRACK_COLUMNS
                sqlCommand = string.Format("DELETE FROM HIST_TRACK_COLUMNS WHERE COLUMN_ID ={0}", columnId);
                bool isSelected = Convert.ToBoolean(objConnection.ExecuteNonQuery(sqlCommand));

                sqlCommand = string.Format("DELETE FROM HIST_TRACK_DICTIONARY WHERE COLUMN_ID ={0}", columnId);
                objConnection.ExecuteNonQuery(sqlCommand);

                // If Tracking was ON on that column,then UPDATED_FLAG of HIST_TRACK_TABLES needs to be set
                if (isSelected)
                {
                    sqlCommand = string.Format(
                        @"UPDATE HIST_TRACK_TABLES SET UPDATED_FLAG=-1,UPDATED_BY_USER='{1}',
                                                DTTM_RCD_LAST_UPD='{2}' WHERE TABLE_ID = {0} AND ENABLED_FLAG = -1",
                                         tableId, this.userName, System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                    objConnection.ExecuteNonQuery(sqlCommand);
                }
            }
        }
        private void GetHistoryTrackData(ref DbConnection objConnection, int tableId, string relatedTableName, MetaDataStruct metaData)
        {
            SysSettings objSysSettings;

            string dbDataType = string.Empty;

            int columnSize = 0;
            int numericPrecision = 0;
            int numericScale = 0;
            string sqlCommand;
            objSysSettings = new SysSettings(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
            if (metaData.fieldId == 0) // New Supplemental Field
            {
                // Getting Database DataType on basis of RMX Field Type
                this.GetDbDataTypeAndSize(metaData.fieldType, metaData.fieldSize, ref dbDataType, ref columnSize, ref numericPrecision, ref numericScale);

                // Inserting the record in HIST_TRACK_DICTIONARY
                sqlCommand = (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE) ? string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                              COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                              (HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})",
                                           Utilities.FormatSqlFieldValue(fieldName), Utilities.FormatSqlFieldValue(metaData.userFieldName),
                                           tableId, Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                           numericScale, metaData.fieldType, Utilities.FormatSqlFieldValue(relatedTableName)) : string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,COLUMN_SIZE,
                                               NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                               ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Utilities.FormatSqlFieldValue(fieldName),
                                            Utilities.FormatSqlFieldValue(metaData.userFieldName), tableId,
                                            Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                            numericScale, metaData.fieldType, Utilities.FormatSqlFieldValue(relatedTableName));

                objConnection.ExecuteNonQuery(sqlCommand);

                if (objSysSettings.HistTrackEnable)
                {
                    this.ModifyAuditTable(tableId, metaData.systemTableName, fieldName, metaData.fieldType, metaData.fieldSize);
                }
            }
            else
            {
                // In case of updating an existing Supplemental Field,there are three cases
                // 1.When User is simply updating the user friendly name/Code Table Name
                // 2.When user id unchecking the deleted flag
                // 3.When user is deleting the field
                GetColumnDetails(ref objConnection, objSysSettings, tableId, relatedTableName, metaData);

            }
        }
        /// <summary>
        /// In case History Tracking is ON and audit table for that table has already been created then
        /// an additional column needs to be added
        /// </summary>
        /// <param name="tableId"></param>
        /// <param name="tableName"></param>
        /// <param name="fieldName"></param>
        /// <param name="fieldType"></param>
        /// <param name="fieldSize"></param>
        private void ModifyAuditTable(int tableId, string tableName, string fieldName, int fieldType, int fieldSize)
        {
            string sqlCommand = string.Empty;
            bool createdAuditTable = false;
            string histTrackConnStr = string.Empty;
            int databaseId = 0;
            DataSet dataSet = null;
            StringBuilder sqlCmd = null;
            try
            {
                sqlCommand = string.Format("SELECT CREATED_TABLE_FLAG FROM HIST_TRACK_TABLES WHERE TABLE_ID = {0}", tableId);
                using (DbConnection objRMConn = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objRMConn.Open();
                    createdAuditTable = Convert.ToBoolean(objRMConn.ExecuteScalar(sqlCommand));
                    if (createdAuditTable)
                    {
                        sqlCommand = (objRMConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR) ? string.Format("SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='{0}'", objRMConn.Database) : "SELECT USER_ID FROM USER_USERS";


                        databaseId = Convert.ToInt32(objRMConn.ExecuteScalar(sqlCommand));
                    }

                    objRMConn.Close();
                }

                if (createdAuditTable)
                {
                    histTrackConnStr = this.connectionStrings.HistoryDataSource;
                    using (DbConnection objAuditConnection = DbFactory.GetDbConnection(histTrackConnStr))
                    {
                        objAuditConnection.Open();
                        sqlCommand = string.Format("SELECT * FROM {0}_HIST_{1} WHERE 0 = 1", tableName, databaseId);
                        dataSet = DbFactory.GetDataSet(histTrackConnStr, sqlCommand, this.clientId);

                        if (!dataSet.Tables[0].Columns.Contains(fieldName))
                        {
                            sqlCmd = new StringBuilder();
                            sqlCmd = sqlCmd.AppendFormat("ALTER TABLE {0}_HIST_{1} ADD {2} {3}", tableName, databaseId, fieldName, TableManager.TypeMap(objAuditConnection, fieldType, fieldSize));
                            if (fieldType == 6)
                            {
                                sqlCmd = sqlCmd.Append(" DEFAULT 0");
                            }

                            sqlCmd = sqlCmd.Append(" NULL");

                            objAuditConnection.ExecuteNonQuery(sqlCmd.ToString());
                        }

                        objAuditConnection.Close();
                    }
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.ModifyAuditTable.Error", this.clientId), objException);
            }
        }

        /// <summary>
        /// Adds Field Type to the Field Name
        /// </summary>
        /// <param name="fieldName">Field Name</param>
        /// <param name="fieldType">Field Type</param>
        /// <returns>String containing concatenated field name</returns>
        private string ExtendFieldName(string fieldName, int fieldType)
        {
            int fieldLength = fieldName.Length;
            if (fieldLength > 11)
            {
                fieldLength = 11;
            }

            switch (fieldType)
            {
                case 0:
                    return fieldName.Substring(0, fieldLength) + "_TEXT";
                case 1:
                    return fieldName.Substring(0, fieldLength) + "_NUM";
                case 2:
                    return fieldName.Substring(0, fieldLength) + "_AMT";
                case 3:
                    return fieldName.Substring(0, fieldLength) + "_DATE";
                case 4:
                    return fieldName.Substring(0, fieldLength) + "_TIME";
                case 5:
                    return fieldName.Substring(0, fieldLength) + "_TXCD";
                case 6:
                    return fieldName.Substring(0, fieldLength) + "_CODE";
                case 8:
                    return fieldName.Substring(0, fieldLength) + "_EID";
                case 9:
                    return fieldName.Substring(0, fieldLength) + "_STATE";
                case 10:
                case 12:
                case 13:
                case 18:
                case 19:
                    return fieldName.Substring(0, fieldLength) + "_TEXT";
                case 42:
                    return fieldName.Substring(0, fieldLength) + "_EMAIL";
                case 11:
                    return fieldName.Substring(0, fieldLength) + "_MEMO";
                case 17:
                    return fieldName.Substring(0, fieldLength) + "_GRID";
                case 31:
                    return fieldName.Substring(0, fieldLength) + "_FLAG";
                case 22:
                    return fieldName.Substring(0, fieldLength) + "_USRGRP";
                case 25:
                    return fieldName.Substring(0, fieldLength) + "_HTML";
                case 26:
                    return fieldName.Substring(0, fieldLength) + "_SHG";
                default:
                    return fieldName.Substring(0, fieldLength);
            }
        }

        private void FillListWithSourceFields(XmlDocument objXmlDoc)
        {
            string sourceFileName = string.Empty;
            string systemTableName = string.Empty;

            string tableType = string.Empty;

            string description = string.Empty;
            XmlNode objNode = null;
            string rowId = string.Empty;
            XmlNode objSourceNode = null;
            XmlElement objNewElement = null;
            LocalCache objCache = null;
            string sql = string.Empty;

            try
            {
                objNode = objXmlDoc.SelectSingleNode("//control[@name='SysTableName']");
                systemTableName = objNode.InnerText;

                objNode = objXmlDoc.SelectSingleNode("//control[@name='TableType']");
                tableType = objNode.InnerText;

                objSourceNode = objXmlDoc.SelectSingleNode("//control[@name='SourceField']");
                objSourceNode.InnerText = string.Empty;

                sourceFileName = string.Format("{0}\\RMSUPPGA.XML", UTILITY.GetAppFilesDirectory("TableMaintenance", this.configKeys));

                objNewElement = objXmlDoc.CreateElement("option");
                objNewElement.SetAttribute("value", string.Empty);
                objNewElement.SetAttribute("fieldname", string.Empty);
                objNewElement.InnerText = "None";
                objNewElement.SetAttribute("label", objNewElement.InnerText);
                objSourceNode.AppendChild(objNewElement);

                if (!string.IsNullOrEmpty(tableType) && tableType.Equals("8"))
                {
                    objNode = objXmlDoc.SelectSingleNode("//control[@name='RowId']");

                    rowId = objNode.InnerText;


                    sql = "SELECT CODE_FILE_ID,SUPP_TABLE_NAME,SYS_FIELD_NAME,USER_PROMPT FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME ='" + systemTableName + "' and FIELD_TYPE = 6 and DELETE_FLAG = 0";
                    if (!string.IsNullOrEmpty(rowId) && rowId.Trim() != "0")
                    {
                        sql = sql + " AND FIELD_ID <> " + rowId;
                    }

                    objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    using (DbReader objRdr = DbFactory.GetDbReader(this.ConnectString, sql))
                    {
                        while (objRdr.Read())
                        {
                            objNewElement = objXmlDoc.CreateElement("option");
                            fieldName = objRdr.GetString("SYS_FIELD_NAME");
                            description = objRdr.GetString("USER_PROMPT");
                            objNewElement.SetAttribute("value", objCache.GetTableName(objRdr.GetInt32("CODE_FILE_ID")) + "*" + description);
                            objNewElement.SetAttribute("fieldname", fieldName);
                            objNewElement.SetAttribute("label", description);
                            objNewElement.InnerText = description;
                            objSourceNode.AppendChild(objNewElement);
                        }
                    }
                }


                if (File.Exists(sourceFileName))
                {
                    XElement suppSource = XElement.Load(sourceFileName);
                    XElement pageSource = suppSource.XPathSelectElement(string.Format("//page[@supptablename='{0}']", systemTableName));
                    if (pageSource == null)
                    {
                        return;
                    }


                    GetDetails(systemTableName, pageSource, ref objSourceNode, ref objNewElement, ref objXmlDoc);
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.FillListWithGAField.Error", this.clientId), ex);
            }
        }
        private void GetDetails(string systemTableName, XElement pageSource, ref XmlNode objSourceNode, ref XmlElement objNewElement, ref XmlDocument objXmlDoc)
        {
            IEnumerable<XElement> formSourceFields = null;
            formSourceFields = (string.Equals(systemTableName, "ENTITY_SUPP", StringComparison.InvariantCultureIgnoreCase)) ? from el in pageSource.Elements("field") select el : from el in pageSource.Elements("field")
                                                                                                                                                                                  orderby (string)el.Attribute("description")
                                                                                                                                                                                  select el;
            string tableName = string.Empty;
            string description = string.Empty;
            LocalCache objCache = null;
            foreach (XElement xElementField in formSourceFields)
            {
                fieldName = xElementField.Attribute("name").Value;
                tableName = xElementField.Attribute("codetable").Value;
                description = xElementField.Attribute("description").Value;
                objNewElement = objXmlDoc.CreateElement("option");
                objNewElement.SetAttribute("value", tableName + "*" + description);
                objNewElement.SetAttribute("fieldname", fieldName);
                objNewElement.SetAttribute("label", description);
                objNewElement.InnerText = description;
                objSourceNode.AppendChild(objNewElement);
                if (string.Compare("LINE_OF_BUSINESS", tableName, true) == 0 &&
                  string.Compare("Line of Business", description, true) == 0 &&
                  string.Compare("CLAIM.LINE_OF_BUS_CODE", fieldName, true) == 0)
                {
                    using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        XmlNode noValueNode = objXmlDoc.SelectSingleNode("//control[@name='LineOfBusinessSuppGrid']");
                        if (noValueNode != null)
                        {
                            XmlElement noValue = objXmlDoc.CreateElement("option");
                            noValue.SetAttribute("value", "0");
                            noValue.InnerText = string.Empty;
                            noValueNode.AppendChild(noValue);
                            UTILITY.LoadListWithCodes(this.ConnectString, objXmlDoc, "LineOfBusinessSuppGrid", objCache.GetTableId("LINE_OF_BUSINESS"), this.clientId, this.configKeys, this.connectionStrings);
                            noValueNode = objXmlDoc.SelectSingleNode("//control[@name='DisplayLOB']");
                            ((XmlElement)noValueNode).SetAttribute("value", "1");
                        }
                    }
                }
            }

            string sqlCommand = string.Empty;
            DbReader objReader = null;
            List<int> tableidlist = new List<int>();
            List<string> sysFieldName = new List<string>();
            List<string> sysUserPrompt = new List<string>();
            sqlCommand = "SELECT CODE_FILE_ID,SYS_FIELD_NAME,USER_PROMPT FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME ='" + systemTableName + "' and FIELD_TYPE in (6,9) and DELETE_FLAG = 0";
            using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlCommand))
            {
                while (objReader.Read())
                {
                    tableidlist.Add(objReader.GetInt32("CODE_FILE_ID"));
                    sysFieldName.Add(objReader.GetString("SYS_FIELD_NAME"));
                    sysUserPrompt.Add(objReader.GetString("USER_PROMPT"));
                }
            }

            for (int i = 0; i < tableidlist.Count; i++)
            {
                sqlCommand = "SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = '" + tableidlist[i] + "'";//codetable
                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlCommand))
                {
                    if (objReader.Read() && !objReader.IsDBNull(0))
                    {
                        tableName = objReader.GetValue(0).ToString();
                    }
                }

                objNewElement = objXmlDoc.CreateElement("option");
                objNewElement.SetAttribute("value", tableName + "*" + sysUserPrompt[i]);
                objNewElement.SetAttribute("fieldname", systemTableName + "." + sysFieldName[i]);
                objNewElement.InnerText = sysUserPrompt[i];
                objNewElement.SetAttribute("label", objNewElement.InnerText);
                objSourceNode.AppendChild(objNewElement);
            }
        }
        private string PopulateValueForCode(string tableName, string id)
        {
            string codeTableName = this.CallTableName(tableName, '.');
            switch (this.CallTableName(codeTableName, ' '))
            {
                case "STATES":
                    return UTILITY.GetState(id, this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                case "ENTITY":
                    return UTILITY.GetEntityCode(id, this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                case "EVENT":
                    LocalCache objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    string firstName = string.Empty;
                    string lastName = string.Empty;
                    objCache.GetEntityInfo(long.Parse(id), ref firstName, ref lastName);

                    return lastName + firstName;
                default:
                    return UTILITY.GetCode(id, this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
            }
        }
        private int GetDuplicateCount(int fieldIdentifier, long fieldId, string columnCaption)
        {
            string colCaption = columnCaption;
            int dupColCount = 0;
            string sqlQuery = (fieldIdentifier == 0) ? "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldId + "' AND COL_HEADER = '" + colCaption + "' AND DELETED_FLAG <> -1" : "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldIdentifier + "' AND COL_HEADER = '" + colCaption + "' AND DELETED_FLAG <> -1";


            using (DbReader objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
            {
                while (objReader.Read())
                {
                    dupColCount++;
                }
            }
            return dupColCount;
        }


        private void QueryExecutor(DbCommand objCmd, long fieldId, int fieldIdentifier, int fieldType, int columnNum, string[] columnCaption)
        {
            long columnNumber = 0;
            long columnId = 0;
            int dupColCount = 0;
            string sqlQuery = string.Empty;
            DbReader objReader = null;
            bool columnToDelete = false;


            for (int i = 0; i < columnNum; i++)
            {
                string colCaption = columnCaption[i];
                dupColCount = GetDuplicateCount(fieldIdentifier, fieldId, colCaption);

                if (dupColCount != 0)
                {
                    continue;
                }

                columnNumber = (fieldIdentifier == 0) ? this.GetNextColNum(fieldId) : this.GetNextColNum(fieldIdentifier);

                columnId = Utilities.GetNextUID(this.ConnectString, "SUPP_GRID_DICT", this.clientId);
                sqlQuery = (fieldIdentifier == 0) ? "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + columnId + "," + fieldId + ",'" + columnCaption[i] + "'," + columnNumber + ",0)" : "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + columnId + "," + fieldIdentifier + ",'" + columnCaption[i] + "'," + columnNumber + ",0)";

                objCmd.CommandText = sqlQuery;
                objCmd.ExecuteNonQuery();
            }


            if (fieldIdentifier != 0)
            {
                sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldIdentifier + "' AND DELETED_FLAG <> -1";
                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                {
                    while (objReader.Read())
                    {

                        columnToDelete = GetColumnToDelete(objReader, columnNum, columnCaption);
                        ExecuteQuery(objReader, objCmd, columnToDelete, fieldIdentifier, fieldType);
                    }
                }

                GetFieldValue(fieldIdentifier, objCmd);
            }


        }
        /// <summary>
        /// Gets result for column deletion
        /// </summary>
        /// <param name="columnNum">Number of Columns</param>
        /// <param name="columnCaption">Columns</param>
        /// <param name="objReader">Database reader object</param>
        /// <returns>true/false for success/failure</returns>
        private bool GetColumnToDelete(DbReader objReader, int columnNum, string[] columnCaption)
        {
            bool columnToDelete = true;
            for (int i = 0; i < columnNum; i++)
            {
                if (columnCaption[i].Equals(objReader["COL_HEADER"].ToString()))
                {
                    columnToDelete = false;
                    break;
                }
            }
            return columnToDelete;
        }

        /// <summary>
        /// Adds Columns to the Grid
        /// </summary>
        /// <param name="columnNum">Number of Columns</param>
        /// <param name="columns">Columns</param>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="fieldName">System Field Name</param>
        /// <param name="fieldIdentifier">Field ID</param>
        /// <param name="p_objErrOut">Error object</param>
        /// <returns>true/false for success/failure</returns>
        public bool UpdateGrid(int columnNum, string columns, string systemTableName, string fieldName, int fieldIdentifier, int fieldType)
        {
            string sqlQuery = string.Empty;
            string[] columnCaption = new string[columnNum];
            long fieldId = 0;

            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbReader objReader = null;


            try
            {
                columnCaption = columns.Split(',');
                if (fieldIdentifier == 0)
                {
                    sqlQuery = "SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME = '" + fieldName.Trim() + "' AND SUPP_TABLE_NAME = '" + systemTableName.Trim() + "'";
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                    {
                        while (objReader.Read())
                        {
                            fieldId = objReader.GetInt32("FIELD_ID");
                        }
                    }

                    if (fieldId == 0)
                    {
                        return false;
                    }
                }

                using (objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    using (objCmd = objCon.CreateCommand())
                    {
                        QueryExecutor(objCmd, fieldId, fieldIdentifier, fieldType, columnNum, columnCaption);
                        objCon.Close();
                    }

                    return true;
                }
            }
            catch (DataException)
            {
                throw;
            }
            catch (RMAppException)
            {
                if (objCmd != null && objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", this.clientId), objException);
            }
        }
        private void ExecuteQuery(DbReader objReader, DbCommand objCmd, bool columnToDelete, int fieldIdentifier, int fieldType)
        {

            string sqlQuery = string.Empty;
            if (columnToDelete)
            {
                sqlQuery = "UPDATE SUPP_GRID_DICT SET DELETED_FLAG = -1 WHERE FIELD_ID=" + fieldIdentifier + " AND COL_HEADER='" + objReader["COL_HEADER"].ToString().Replace("'", "''") + "'";
                objCmd.CommandText = sqlQuery;
                objCmd.ExecuteNonQuery();
                if (fieldType != 26)
                {
                    sqlQuery = "DELETE FROM SUPP_GRID_VALUE WHERE FIELD_ID=" + fieldIdentifier + " AND COL_NUM =" + Conversion.ConvertStrToInteger(objReader["COL_NO"].ToString());
                    objCmd.CommandText = sqlQuery;
                    objCmd.ExecuteNonQuery();
                }
            }
        }
        private void GetFieldValue(int fieldIdentifier, DbCommand objCmd)
        {
            int noOfColumns = 0;
            int noOfrows = 0;
            int j = 0, n = -1;
            string stringofRows = string.Empty;
            List<int> lstcols = new List<int>();
            string sqlQuery = string.Empty;
            DbReader objReader = null;

            sqlQuery = "SELECT COUNT(DISTINCT ROW_NUM) FROM SUPP_GRID_VALUE WHERE FIELD_ID=" + fieldIdentifier + string.Empty;
            using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
            {
                while (objReader.Read())
                {
                    noOfrows = objReader.GetInt32(0);
                }

            }

            for (int k = 0; k < noOfrows; k++)
            {
                stringofRows = (k == noOfrows - 1) ? stringofRows + string.Empty + ++n + string.Empty : stringofRows + string.Empty + ++n + string.Empty + ",";

            }

            sqlQuery = "SELECT DISTINCT COL_NUM FROM SUPP_GRID_VALUE WHERE FIELD_ID= " + fieldIdentifier + string.Empty;
            using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
            {
                while (objReader.Read())
                {
                    lstcols.Add(Convert.ToInt32(objReader["COL_NUM"]));
                }

            }

            sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldIdentifier + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
            using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
            {
                while (objReader.Read())
                {
                    sqlQuery = "UPDATE SUPP_GRID_DICT SET COL_NO = '" + noOfColumns + "' WHERE FIELD_ID=" + fieldIdentifier + " AND COL_HEADER='" + objReader["COL_HEADER"].ToString() + "'";

                    objCmd.CommandText = sqlQuery;
                    objCmd.ExecuteNonQuery();
                    if (lstcols != null && lstcols.Count > j)
                    {
                        sqlQuery = "UPDATE SUPP_GRID_VALUE SET COL_NUM = '" + noOfColumns + "' WHERE FIELD_ID=" + fieldIdentifier + " AND ROW_NUM IN ( " + stringofRows + ")" + "AND COL_NUM =" + lstcols[j] + string.Empty;
                        objCmd.CommandText = sqlQuery;
                        objCmd.ExecuteNonQuery();
                    }

                    noOfColumns++;
                    j++;
                }
            }
        }
        /// <summary>
        /// To fetch the next column number from SUPP_GRID_DICT
        /// </summary>
        /// <param name="fieldId">Field ID</param>
        /// <returns>Next Column Number</returns>
        public long GetNextColNum(long fieldId)
        {
            DbReader objReader = null;
            string sqlQuery = string.Empty;
            long columnNumber = 0;
            long tempValue = 0;
            int count = 0;

            try
            {
                sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID='" + fieldId + "'";
                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                {
                    while (objReader.Read())
                    {
                        count++;
                        tempValue = objReader.GetInt32("COL_NO");
                        if (columnNumber < tempValue)
                        {
                            columnNumber = tempValue;
                        }
                    }
                }

                if (count == 0)
                {
                    return 0;
                }

                return columnNumber + 1;
            }
            catch (DataException)
            {
                throw;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {

                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", this.clientId), objException);
            }
        }

        /// <summary>
        /// To fetch grid parameters and column captions
        /// </summary>
        /// <param name="p_objErrOut">Error adaptor object</param>
        /// <param name="objXmlDocument">Output XML</param>
        /// <returns>max,min cols and column captions</returns>
        public XmlDocument GetGridInformation(XmlDocument objXmlDocument)
        {

            XmlNode objNode = null;
            string sqlQuery = null;
            string sfieldName = null;
            string systemTableName = string.Empty;

            string lobName = string.Empty;
            int rowId = 0;
            int fieldTypeId = 0;
            LocalCache objCache = null;
            Dictionary<string, string> dictParams = new();

            try
            {
                if (objXmlDocument.SelectSingleNode("/XMLCol/SupplementalFieldList") != null)
                {
                    DbReader objSuppReader = null;
                    XmlNode objSuppNode = null;
                    XmlElement objChild = null;
                    objSuppNode = objXmlDocument.SelectSingleNode("/XMLCol/SysTableName");
                    if (objSuppNode != null)
                    {
                        systemTableName = objSuppNode.InnerText;
                    }

                    objSuppNode = objXmlDocument.SelectSingleNode("/XMLCol/LOB");
                    if (objSuppNode != null)
                    {
                        lobName = objSuppNode.InnerText;
                    }

                    using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        sqlQuery = "SELECT DISTINCT A.FIELD_ID, A.USER_PROMPT,A.SEQ_NUM FROM "
  + " SUPP_DICTIONARY A LEFT JOIN SUPP_ASSOC B "
  + " ON B.FIELD_ID = A.FIELD_ID WHERE FIELD_TYPE <> 7 "
  + " AND FIELD_TYPE <> 20  AND "
  + " SUPP_TABLE_NAME = ~SYSTEM_TABLENAME~  AND FIELD_TYPE <> 26 "
  + " AND FIELD_TYPE <> 17 AND A.DELETE_FLAG=0 ";
                        sqlQuery += (string.IsNullOrEmpty(lobName)) ? "AND (B.ASSOC_CODE_ID not in "
                            + " (SELECT CODES.CODE_ID FROM CODES,CODES_TEXT WHERE "
                            + " CODES.TABLE_ID = ~LINE_OF_BUSINESS~"  
                            + " AND CODES.CODE_ID = CODES_TEXT.CODE_ID "
                            + " AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0)"
                            + " OR B.ASSOC_CODE_ID = 0 OR B.ASSOC_CODE_ID IS NULL)" : " AND (B.ASSOC_CODE_ID =  ~LOB_NAME~ OR B.ASSOC_CODE_ID = 0 "
                                + " OR B.ASSOC_CODE_ID IS NULL) ";

                        sqlQuery += " ORDER BY A.SEQ_NUM, A.FIELD_ID";
                        dictParams.Add("SYSTEM_TABLENAME", systemTableName);
                        dictParams.Add("LINE_OF_BUSINESS", objCache.GetTableId("LINE_OF_BUSINESS").ToString());
                        dictParams.Add("LOB_NAME", lobName);
                        using (objSuppReader = DbFactory.ExecuteReader(this.ConnectString, sqlQuery, dictParams))
                        {
                            objSuppNode = objXmlDocument.SelectSingleNode("/XMLCol/SupplementalFieldList");
                            while (objSuppReader.Read())
                            {
                                objChild = objXmlDocument.CreateElement("option");
                                objChild.SetAttribute("value", objSuppReader.GetInt32("FIELD_ID").ToString());
                                objChild.InnerText = objSuppReader.GetString("USER_PROMPT");
                                objSuppNode.AppendChild(objChild);
                            }
                        }
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("/XMLCol/FieldType");
                if (objNode != null)
                {
                    fieldTypeId = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("/XMLCol/RowId");
                if (objNode != null)
                {
                    rowId = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("/XMLCol/SysFieldName");
                if (objNode != null)
                {
                    sfieldName = objNode.InnerText;
                }

                sfieldName = this.ExtendFieldName(sfieldName, fieldTypeId);

                objNode = objXmlDocument.SelectSingleNode("/XMLCol/SysTableName");
                if (objNode != null)
                {
                    systemTableName = objNode.InnerText;
                }

                objXmlDocument = FetchDetails(rowId, sfieldName, systemTableName, objXmlDocument);
                return objXmlDocument;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.GetGridInformation.Error", this.clientId), objException);
            }
        }
        private XmlDocument FetchDetails(int rowId, string sfieldName, string systemTableName, XmlDocument objXmlDocument)
        {

            int fieldId = 0;
            string sqlQuery = string.Empty;
            string existingColumns = string.Empty;

            StringBuilder sqlCmd = null;
            DbReader objReader = null;
            Dictionary<string, string> dictParams = new();
            if (rowId == 0)
            {
                sqlQuery = "SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME = ~SYS_FIELD_NAME~  AND SUPP_TABLE_NAME = ~SUPP_TABLE_NAME~";
                dictParams.Add("SYS_FIELD_NAME", sfieldName.Trim());
                dictParams.Add("SUPP_TABLE_NAME", systemTableName.Trim());
                using (objReader = DbFactory.ExecuteReader(this.ConnectString, sqlQuery, dictParams))
                {
                    while (objReader.Read())
                    {
                        fieldId = objReader.GetInt32("FIELD_ID");
                    }
                }

                if (fieldId != 0)
                {
                    objXmlDocument.SelectSingleNode("/XMLCol/DuplicateField").InnerText = "Duplicate";
                    return objXmlDocument;
                }
            }
            else
            {
                sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + rowId + "' AND DELETED_FLAG <> -1 ORDER BY COL_NO";
                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                {
                    while (objReader.Read())
                    {
                        existingColumns = existingColumns + objReader["COL_HEADER"].ToString() + ",";
                    }
                }
                if (existingColumns != string.Empty)
                {
                    existingColumns = existingColumns.Remove(existingColumns.Length - 1);
                }

                objXmlDocument.SelectSingleNode("/XMLCol/ExistingColumns").InnerText = existingColumns;
            }

            sqlCmd = new StringBuilder();
            sqlCmd.Append("SELECT * FROM GRID_SYS_PARMS");
            using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlCmd.ToString()))
            {
                if (objReader != null)
                {
                    if (objReader.Read())
                    {
                        objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = objReader["MIN_COLS"].ToString();
                        objXmlDocument.SelectSingleNode("/XMLCol/MaxCols").InnerText = objReader["MAX_COLS"].ToString();
                    }
                }
                else
                {
                    GetXmlDoc(ref objXmlDocument, sqlCmd);
                }
            }
            return objXmlDocument;
        }
        private void GetXmlDoc(ref XmlDocument objXmlDocument, StringBuilder sqlCmd)
        {
            objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
            objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
            sqlCmd.Remove(0, sqlCmd.Length);
            sqlCmd.Append("INSERT INTO GRID_SYS_PARMS VALUES ('1','1','1','1')");
            using (DbConnection objDbConnection = DbFactory.GetDbConnection(this.ConnectString))
            {
                if (objDbConnection != null)
                {
                    objDbConnection.Open();
                    objDbConnection.ExecuteNonQuery(sqlCmd.ToString());
                    objDbConnection.Close();
                }
            }
        }
        public void UpdateAllFASFields(string supplementalTableName, string checkUncheckFields)
        {

            if (checkUncheckFields == "true")
            {
                string sql = "UPDATE SUPP_DICTIONARY SET FAS_REPORTABLE= -1 WHERE SUPP_TABLE_NAME='" + supplementalTableName + "'";
                DbFactory.ExecuteNonQuery(this.ConnectString, sql);
            }
            else
            {
                string sql = "UPDATE SUPP_DICTIONARY SET FAS_REPORTABLE= 0 WHERE SUPP_TABLE_NAME='" + supplementalTableName + "'";
                DbFactory.ExecuteNonQuery(this.ConnectString, sql);
            }

        }
    }
}
