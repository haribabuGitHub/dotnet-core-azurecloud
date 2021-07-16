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
    using Utilities.Infrastructure.Security;

    /// <summary>
    ///Purpose :   Datafield Form
    /// </summary>
    public class TableField : UtilitiesUIBase
    {
        /// <summary>
        /// Database fields mapping string array
        /// </summary>
        private string[,] arrayFields = {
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

        private string userName = string.Empty;
        private int clientId = 0;
        private string netViewFormsConnString = string.Empty;
        private string userId = string.Empty;
        private string password = string.Empty;
        private string dsnName = string.Empty;
        private string dsnId = string.Empty;
        private string securityDsn = string.Empty;
        private string connString = string.Empty;

        /// <summary>
        /// count occurence of Cyclic Dependency
        /// </summary>
        private int counter = 1;
        private string fieldName = string.Empty;
        private bool isIteraion = false;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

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
            this.password = password;
            this.dsnId = dsnId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
            this.securityDsn = ConnectionStringKeys.RMXSecurity;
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

        /// <summary>
        /// Get the data for a particular id
        /// </summary>
        /// <param name="objXmlDocument">Input xml document</param>
        /// <returns>xml data and structure</returns>
        public XmlDocument Get(XmlDocument objXmlDocument, UserLogin userLogin)
        {
            bool isCyclicCase = default(bool);
            XmlNode objNode = null;
            XmlElement objNewElement = null;
            XmlNode objNodeCodeList = null;
            XmlNode objListType = null;
            XmlNode objTemp = null;
            DbReader objReader = null;
            LocalCache objCache = null;
            string tableType = string.Empty;
            string sqlQuery = string.Empty;
            string rowId = string.Empty;
            string sourceField = string.Empty;
            string sourceFieldTemp = string.Empty;
            XmlNodeList objNodeList = null;
            string sysFieldName = string.Empty;
            string systemTableName = string.Empty;
            SysSettings objSysSettings = null;
            XmlNode objEnhNode = null;
            ColLobSettings lobSettings = null;
            LocalCache objLocalCache = null;
            XmlNode objTempNode = null;

            bool isPolEnhALAllowed = false;
            bool isPolEnhPCAllowed = false;
            bool isPolEnhGLAllowed = false;
            bool isPolEnhWCAllowed = false;
            bool isPolTrackAllowed = false;
            XmlNode objTrackNode = null;
            int userOrGroupId = 0;
            try
            {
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

                objSysSettings = new SysSettings(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);

                objTempNode = null;

                objTempNode = objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']");
                if (objTempNode != null)
                {
                    if (Conversion.ConvertStrToBool(objSysSettings.UseMultiCurrency.ToString()))
                    {
                        objXmlDocument.SelectSingleNode("//internal[@name='UseMultiCurrency']").InnerText = "true";
                    }
                }

                objTempNode = null;
                objTempNode = objXmlDocument.SelectSingleNode("//internal[@name='UseIncidentCollection']");
                if (objTempNode != null)
                {
                    if (objSysSettings.UseIncidentCollection < 0)
                    {
                        objXmlDocument.SelectSingleNode("//internal[@name='UseIncidentCollection']").InnerText = objSysSettings.UseIncidentCollection.ToString();
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SourceField']");
                if (objNode != null)
                {
                    objListType = objXmlDocument.SelectSingleNode("//control[@name='ListType']");
                    if (objListType.InnerText != string.Empty)
                    {
                        sourceField = objXmlDocument.SelectSingleNode("//control[@name='SourceField']/@value").InnerText;
                        objNodeList = objXmlDocument.SelectNodes("//control[@name='SourceField']//option");
                        foreach (XmlNode objNod in objNodeList)
                        {
                            sourceFieldTemp = ((XmlElement)objNod).GetAttribute("value");
                            if (sourceFieldTemp == sourceField)
                            {
                                if (sourceField.IndexOf("'") >= 0)
                                {
                                    objListType.InnerText = objListType.InnerText.Replace("'", "`");
                                    ((XmlElement)objNod).SetAttribute("value", objListType.InnerText);
                                    ((XmlElement)objNod).SetAttribute("label", objListType.InnerText);
                                }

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
                        }

                        return objXmlDocument;
                    }

                    if (tableType == "6" || tableType == "8")
                    {
                        if (objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText != "FIELDTYPE")
                        {
                            this.FillListWithSourceFields(objXmlDocument);
                            if (rowId == string.Empty)
                            {
                                objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = string.Empty;
                                return objXmlDocument;
                            }
                        }
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                if (objNode != null)
                {
                    if (((XmlElement)objNode).GetAttribute("value") != string.Empty)
                    {
                        if (objNode != null)
                        {
                            if (((XmlElement)objNode).GetAttribute("value") != string.Empty)
                            {
                                objTemp = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                                objTemp.InnerText = ((XmlElement)objNode).GetAttribute("value");
                            }
                        }

                        this.LoadCodeFile(objXmlDocument, ((XmlElement)objNode).GetAttribute("value"));
                        if (objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText == "FIELDTYPE")
                        {
                            objXmlDocument.SelectSingleNode("//control[@name='ControlChanged']").InnerText = string.Empty;
                            return objXmlDocument;
                        }
                    }
                }

                XMLDoc = objXmlDocument;
                base.Get();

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

                if (((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value") != string.Empty)
                {
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                    if (objNode != null)
                    {
                        if (((XmlElement)objNode).GetAttribute("value") != string.Empty)
                        {
                            if (objNode != null)
                            {
                                if (((XmlElement)objNode).GetAttribute("value") != string.Empty)
                                {
                                    objTemp = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                                    objTemp.InnerText = ((XmlElement)objNode).GetAttribute("value");

                                    if (objTemp.InnerText == "22")
                                    {
                                        if (rowId != string.Empty)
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
                                    }

                                    if (((XmlElement)objNode).GetAttribute("value") == "23")
                                    {
                                        sqlQuery = string.Format("SELECT WEB_LINK_ID FROM SUPP_DICTIONARY WHERE FIELD_ID = {0}", rowId);
                                        using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                                        {
                                            while (objReader.Read())
                                            {
                                                ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']")).SetAttribute("value", objReader.GetInt32(0).ToString());
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    this.LoadCodeFile(objXmlDocument, ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='FieldType']")).GetAttribute("value"));
                }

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
                if (objTrackNode != null)
                {
                    if (isPolTrackAllowed == true)
                    {
                        if (!(lobSettings[objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            lobSettings[objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            lobSettings[objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 &&
                            lobSettings[objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1))
                        {
                            objXmlDocument.SelectSingleNode("//internal[@name='TrackPolFlag']").InnerText = "1";
                        }
                    }
                }

                isPolEnhALAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTAL_ENH);
                isPolEnhPCAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTPC_ENH);
                isPolEnhGLAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTGL_ENH);
                isPolEnhWCAllowed = userLogin.IsAllowed(UserPermissions.RMB_POLMGTWC_ENH);

                objEnhNode = objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']");
                if (objEnhNode != null)
                {
                    if (isPolEnhALAllowed || isPolEnhPCAllowed || isPolEnhGLAllowed || isPolEnhWCAllowed)
                    {
                        if (lobSettings[objLocalCache.GetCodeId("PC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            lobSettings[objLocalCache.GetCodeId("GC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            lobSettings[objLocalCache.GetCodeId("WC", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1 ||
                            lobSettings[objLocalCache.GetCodeId("VA", "LINE_OF_BUSINESS")].UseEnhPolFlag == -1)
                        {
                            objXmlDocument.SelectSingleNode("//internal[@name='EnhPolFlag']").InnerText = "1";
                        }
                    }
                }
                objLocalCache = null;
                if ((tableType == "6" || tableType.Equals("8")) && rowId != string.Empty)
                {
                    if (objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option") != null)
                    {
                        ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']")).SetAttribute("value", ((XmlElement)objXmlDocument.SelectSingleNode("//control[@name='SourceField']/option[@fieldname='" + objXmlDocument.SelectSingleNode("//control[@name='AssoField']").InnerText + "']")).GetAttribute("value"));
                    }

                    this.SourceFieldChanged(objXmlDocument);
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='GAList']");
                    if (objNode != null)
                    {
                        sqlQuery = "SELECT ASSOC_CODE_ID FROM SUPP_ASSOC WHERE FIELD_ID = " + rowId;
                        using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                        {
                            while (objReader.Read())
                            {
                                objNewElement = objXmlDocument.CreateElement("Item");
                                objNewElement.SetAttribute("value", objReader.GetInt32(0).ToString());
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
                                        if (objCache == null)
                                        {
                                            objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                                        }

                                        objCache.GetEntityInfo(objReader.GetInt32(0), ref firstEid, ref lastEid);
                                        objCache = null;
                                        objNewElement.InnerText = lastEid;
                                        if (firstEid != string.Empty && lastEid != string.Empty)
                                        {
                                            objNewElement.InnerText += ", " + firstEid;
                                        }
                                        else if (lastEid == string.Empty && firstEid != string.Empty)
                                        {
                                            objNewElement.InnerText = firstEid;
                                        }
                                        else
                                        {
                                            objNewElement.InnerText = lastEid;
                                        }

                                ((XmlElement)objNode).SetAttribute("codeid", Conversion.ConvertObjToStr(objReader.GetInt32(0)));
                                        break;
                                    case "entitylookup":
                                        string firstName = string.Empty;
                                        string lastName = string.Empty;
                                        objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                                        objCache.GetEntityInfo(objReader.GetInt32(0), ref firstName, ref lastName);
                                        objCache = null;
                                        objNewElement.InnerText = lastName;
                                        if (firstName != string.Empty)
                                        {
                                            objNewElement.InnerText += ", " + firstName;
                                        }

                                        break;
                                }

                                objNode.AppendChild(objNewElement);
                            }
                        }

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

                        objTmp2 = null;
                        this.SourceFieldChanged(objXmlDocument);
                    }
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

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableField.Get.Err", this.clientId), objException);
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

        private int row = 0;
        private string[] copy_Sys_Field_List;

        private bool CheckCyclicDependency(string sysTableName, string sysFieldName, string assoField, out string message)
        {
            string sql = string.Empty;
            string[] sys_Field_List;
            string sys_Field_Name = string.Empty;
            message = string.Empty;
            try
            {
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

                if (!string.IsNullOrEmpty(sys_Field_Name) || this.isIteraion)
                {
                    sys_Field_List = sys_Field_Name.Split(',');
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
            }
            catch
            {
                throw;
            }

            return default(bool);
        }

        private string GetUserPromptName(string sysTableName, string sysFieldName)
        {
            string sql = string.Empty;
            string userPrompt = string.Empty;
            try
            {
                sql = string.Format("SELECT USER_PROMPT FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND DELETE_FLAG = 0 AND FIELD_TYPE = 6 AND SYS_FIELD_NAME = '{1}'", sysTableName, sysFieldName);
                using (DbReader reader = DbFactory.GetDbReader(this.ConnectString, sql))
                {
                    if (reader.Read())
                    {
                        userPrompt = reader.GetString("USER_PROMPT");
                    }
                }
            }
            catch
            {
                throw;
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
        }

        /// <summary>
        /// SourceFieldChanged
        /// </summary>
        /// <param name="objXmlDoc">input xml document</param>
        private void SourceFieldChanged(XmlDocument objXmlDoc)
        {
            string tableName = string.Empty;
            XmlNode objNode = null;
            LocalCache objCache = null;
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
                            if (tableName == "LOOKUP" || tableName == "ORGH")
                            {
                                typeCode = 0;
                            }
                            else
                            {
                                typeCode = objReader.GetInt32("GLOSSARY_TYPE_CODE");
                            }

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
                    }
                }
            }
            catch (DataException objException)
            {
                throw objException;
            }
        }

        /// <summary>
        /// LoadCodeFile
        /// </summary>
        /// <param name="objXmlDoc"></param>
        /// <param name="fieldType"></param>
        private void LoadCodeFile(XmlDocument objXmlDoc, string fieldType)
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
                if (fieldType == "6" || fieldType == "5" || fieldType == "14")
                {
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                    sqlCommand = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                        "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND (GLOSSARY.DELETED_FLAG <> 1 OR GLOSSARY.DELETED_FLAG IS NULL) AND  GLOSSARY.GLOSSARY_TYPE_CODE IN (" +
                        "SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME='GLOSSARY_TYPES' AND " +
                        "GLOSSARY.TABLE_ID=CODES.TABLE_ID AND CODES.SHORT_CODE IN ('2','3','10')) AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " + // Changed 1064 to 10: MITS 19126:smishra25
                        "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Code File");
                }
                else if (fieldType == "8" || fieldType == "16" || fieldType == "35" || fieldType == "36")
                {
                    sqlCommand = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE " +
                        "GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND  GLOSSARY.GLOSSARY_TYPE_CODE IN ('4','5','7','11') AND GLOSSARY_TEXT.LANGUAGE_CODE = 1033 " +
                        "ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "Entity File");
                }
                else if (fieldType == "23")
                {
                    sqlCommand = "SELECT SYS_SETTINGS.ROW_ID,SYS_SETTINGS.ITEM FROM SYS_SETTINGS WHERE SYS_SETTINGS.USE_AS_SUPPLEMENTAL_LINK = -1";
                    ((XmlElement)objCodeFileNode).SetAttribute("title", "HyperLink");
                }
                else if (fieldType == "2")
                {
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
                }
                else if (fieldType == "41")
                {
                    if (DbFactory.IsOracleDatabase(this.ConnectString))
                    {
                        seperatorName = "||";
                    }
                    else
                    {
                        seperatorName = "+";
                    }

                    using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                    {
                        sqlCommand = string.Format(
        "SELECT GT.TABLE_ID, G.SYSTEM_TABLE_NAME {0} '~' {0} GT.TABLE_NAME FROM GLOSSARY G INNER JOIN GLOSSARY_TEXT GT ON G.TABLE_ID = GT.TABLE_ID WHERE DELETED_FLAG=0 AND GLOSSARY_TYPE_CODE={1} ORDER BY GT.TABLE_NAME",
        seperatorName, objCache.GetCodeId("8", "GLOSSARY_TYPES"));
                    }
                }
                else
                {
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
            catch (Exception objException)
            {
                throw objException;
            }
        }

        /// <summary>
        /// Saves the current record
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data to save it</param>
        /// <returns>Saved data alogn with its xml structure</returns>
        public XmlDocument Save(XmlDocument objXmlDocument)
        {
            bool isCyclicCase = default(bool);
            string tableType = string.Empty;
            XmlNode objNode = null;
            int rowId = 0;
            int fieldTypeId = 0;
            int textFieldSize = 0;
            int patternId = 0;
            int requiredId = 0;
            int fasReportableId = 0;
            int multiSelectId = 0;
            int userGroupId = 0;
            int htmlTextId = 0;
            int searchId = 0;
            int lookupId = 0;
            int codeFileId = 0;
            int currencyTypeId = 0;
            int groupAssocId = 0;
            int netVisibleId = 0;
            int deleteId = 0;
            int helpId = 0;
            bool isAdmin = false;
            int columnNum = 0;
            string dttmLastUpd = string.Empty;
            string systemTableName = string.Empty;
            string sysFieldName = string.Empty;
            string userFieldName = string.Empty;
            string groupAssociation = string.Empty;
            string groupAssoField = string.Empty;
            string patternText = string.Empty;
            string[] arraySourceListHidden = null;
            int hideLobGC = -1;
            int hideLobWC = -1;
            int hideLobVA = -1;
            int hideLobNOC = -1;
            int hideLobHC = -1;
            string lobName = string.Empty;
            int hideLobPC = -1;
            string columns = string.Empty;
            LocalCache objCache = null;
            SysSettings objSettings = null;
            string adminTrackTableName = string.Empty;
            string adminTrackDisplayFld = string.Empty;
            try
            {
                XMLDoc = objXmlDocument;
                objXmlDocument.InnerXml = objXmlDocument.InnerXml.Replace("'", "''");

                objNode = objXmlDocument.SelectSingleNode("//control[@name='TableType']");
                if (objNode != null)
                {
                    tableType = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='RowId']");
                if (objNode != null)
                {
                    rowId = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldType']");
                if (objNode != null)
                {
                    fieldTypeId = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
                }

                if (fieldTypeId == 0)
                {
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='hdnFieldType']");
                    if (objNode != null)
                    {
                        fieldTypeId = Conversion.ConvertStrToInteger(((XmlElement)objNode).InnerText);
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='ColCount']");
                if (objNode != null)
                {
                    if (objNode.InnerText != null || objNode.InnerText != string.Empty)
                    {
                        columnNum = Conversion.ConvertStrToInteger(objNode.InnerText);
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='Columns']");
                if (objNode != null)
                {
                    columns = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysTableName']");
                if (objNode != null)
                {
                    systemTableName = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='SysFieldName']");
                if (objNode != null)
                {
                    sysFieldName = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='UserPrompt']");
                if (objNode != null)
                {
                    userFieldName = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='FieldSize']");
                if (objNode != null)
                {
                    textFieldSize = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='RequiredFlag']");
                if (objNode != null)
                {
                    requiredId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='FASReportableflag']");
                if (objNode != null)
                {
                    fasReportableId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='MultiSelect']");
                if (objNode != null)
                {
                    multiSelectId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='ddUsersGroups']");
                if (objNode != null)
                {
                    userGroupId = Convert.ToInt32(((XmlElement)objNode).GetAttribute("value"));
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='chkhtmltextconfig']");
                if (objNode != null)
                {
                    htmlTextId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='NetVisibleFlag']");
                if (objNode != null)
                {
                    netVisibleId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='chkBoxSearchable']");
                if (objNode != null)
                {
                    searchId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='DeleteFlag']");
                if (objNode != null)
                {
                    deleteId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='IsPattern']");
                if (objNode != null)
                {
                    patternId = Conversion.ConvertStrToInteger(objNode.InnerText);
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='Pattern']");
                if (objNode != null)
                {
                    patternText = ((XmlElement)objNode).GetAttribute("value");
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='LookupFlag']");
                if (objNode != null)
                {
                    lookupId = objNode.InnerText.ToLower().Trim().Equals("true") ? -1 : 0;
                }

                if (fieldTypeId == 9 || fieldTypeId == 15)
                {
                    objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                    codeFileId = objCache.GetTableId("STATES");
                }
                else if (fieldTypeId == 2)
                {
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
                }
                else
                {
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='CodeFileId']");
                    if (objNode != null)
                    {
                        codeFileId = Conversion.ConvertStrToInteger(((XmlElement)objNode).GetAttribute("value"));
                    }
                }

                if (codeFileId == 0)
                {
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='hdnCodeFile']");
                    if (objNode != null)
                    {
                        codeFileId = Conversion.ConvertStrToInteger(((XmlElement)objNode).InnerText);
                    }
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='AssoField']");
                if (objNode != null)
                {
                    groupAssoField = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='GAListHidden']");
                if (objNode != null)
                {
                    groupAssociation = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//control[@name='LineOfBusinessSuppGrid']/@value");
                if (objNode != null)
                {
                    lobName = objNode.InnerText;
                }

                int lob;
                if (string.IsNullOrEmpty(lobName))
                {
                    lob = 0;
                }
                else
                {
                    bool bIsSuccess = false;
                    lob = Conversion.CastToType<int>(lobName, out bIsSuccess);
                    if (fieldTypeId == 26 && lob != 0)
                    {
                        groupAssociation = lobName;
                        groupAssocId = -1;
                        groupAssoField = "CLAIM.LINE_OF_BUS_CODE";
                    }
                }

                if (groupAssoField == "CLAIM.LINE_OF_BUS_CODE")
                {
                    arraySourceListHidden = groupAssociation.Split(' ');
                    for (int ctrlList = 0; ctrlList < arraySourceListHidden.Length; ctrlList++)
                    {
                        switch (arraySourceListHidden[ctrlList])
                        {
                            case "241": // for GC
                                hideLobGC = 0;
                                break;
                            case "243": // for WC
                                hideLobWC = 0;
                                break;
                            case "242": // for VA
                                hideLobVA = 0;
                                break;
                            case "844": // for NOC
                                hideLobNOC = 0;
                                break;

                            case "845": // for PC
                                hideLobPC = 0;
                                break;
                            case "847": // for HC
                                hideLobHC = 0;
                                break;
                        }
                    }
                }
                else
                {
                    hideLobGC = 0;
                    hideLobWC = 0;
                    hideLobVA = 0;
                    hideLobNOC = 0;
                    hideLobPC = 0;
                    hideLobHC = 0;
                }

                if (tableType == "9")
                {
                    objNode = objXmlDocument.SelectSingleNode("//control[@name='JuridictionHidden']");
                    if (objNode != null)
                    {
                        groupAssociation = objNode.InnerText;
                    }
                }

                isAdmin = tableType == "8" ? true : false;
                groupAssocId = groupAssociation == string.Empty ? 0 : -1;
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
                objflag = this.CreateField(rowId, systemTableName, sysFieldName, userFieldName, fieldTypeId, textFieldSize, requiredId,
                  patternId, lookupId, codeFileId, groupAssocId, groupAssociation, netVisibleId, deleteId, groupAssoField, patternText, helpId, columns, columnNum,
                 lob, hideLobWC, hideLobGC, hideLobVA, hideLobNOC, hideLobPC, isAdmin, fasReportableId, multiSelectId, userGroupId, htmlTextId, hideLobHC, dttmLastUpd, searchId, currencyTypeId, adminTrackTableName, adminTrackDisplayFld);
                objNode = objXmlDocument.SelectSingleNode("//internal[@name='Duplicate_Flag']");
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

        /// <summary>
        /// GetGAForStateTable
        /// </summary>
        /// <param name="stateTableName">tablename</param>
        /// <returns>ga state</returns>
        private string GetSourceForStateTable(string stateTableName)
        {
            switch (stateTableName)
            {
                case "WC_":
                case "_SUPP":
                    return "CLAIM.FILING_STATE_ID";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Function upgrades aspx of specified form in NET_VIEW_FORMS table
        /// </summary>
        /// <param name="xmlToUpgrade">Form Name to be upgraded</param>
        /// <returns></returns>
        public bool UpgradeXmlToAspx(string xmlName, bool isPowerviewable, string authToken, int admintrackingTableType = 0)
        {
            XmlDocument xmlDocument = new XmlDocument();
            XmlDocument xmlUxDocument = new XmlDocument();
            XmlDocument xmlAdminDocument = new XmlDocument();
            StringBuilder convertedAspx;
            int updateId = 0;
            int adminTableRows = 0;
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbParameter objParamXml = null;

            DbParameter objParamUxXml = null;

            DbParameter objParamCaption = null;
            DbConnection objConnection = null;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);
            StringBuilder selectSql = new StringBuilder(string.Empty);
            StringBuilder adminTablesCount = new StringBuilder(string.Empty);
            string sqlAdminTablesList = string.Empty;
            DataSet dataSet = null;
            ArrayList arrayAdminTables = new ArrayList();
            bool isSuccess = false;
            string pageName = string.Empty;
            string formName = string.Empty;
            PowerViewMode currentMode = PowerViewMode.SUPP;
            UpgradeSection currentSection = UpgradeSection.ONLYSUPP;
            bool isTopDown = default(bool);
            bool isReadOnly = default(bool);
            XmlElement objElm = null;
            bool isSucceed = false;
            bool isPowerview = false;
            string pvViewXml = string.Empty;
            string pvUXXml = string.Empty;
            Dictionary<string, object> inputParam;

            try
            {
                selectSql.Append("SELECT FORM_NAME,VIEW_XML,VIEW_ID,UX_VIEW_XML FROM NET_VIEW_FORMS WHERE FORM_NAME NOT LIKE '%LIST.XML' AND FORM_NAME NOT LIKE '%.XSL' AND FORM_NAME NOT LIKE '%.SCC' AND DATA_SOURCE_ID ='" + dsnId + "'");
                if (xmlName != string.Empty)
                {
                    selectSql.Append("AND FORM_NAME = '");
                    selectSql.Append(xmlName);
                    selectSql.Append("'");
                }

                using (dataSet = DbFactory.GetDataSet(this.netViewFormsConnString, selectSql.ToString(), this.clientId))
                {
                    using (objConnection = DbFactory.GetDbConnection(this.netViewFormsConnString))
                    {
                        PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(this.clientId, this.configKeys, this.connectionStrings);
                        XmlDocument objJurisData = new XmlDocument();
                        int i = 0;

                        if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
                        {
                            objConnection.Open();
                            foreach (DataRow row in dataSet.Tables[0].Rows)
                            {
                                if (i < dataSet.Tables[0].Rows.Count)
                                {
                                    string rowval = Conversion.ConvertObjToStr(dataSet.Tables[0].Rows[i]["VIEW_XML"]);
                                    if (rowval != null && rowval != string.Empty)
                                    {
                                        isPowerview = false;
                                        formName = row["FORM_NAME"].ToString();
                                        sqlCmd.Remove(0, sqlCmd.Length);
                                        xmlDocument.LoadXml(row["VIEW_XML"].ToString());
                                        objElm = (XmlElement)xmlDocument.GetElementsByTagName("form")[0];
                                        if (objElm != null && objElm.Attributes["readonly"] != null)
                                        {
                                            isReadOnly = Conversion.CastToType<bool>(objElm.Attributes["readonly"].Value, out isSucceed);
                                        }

                                        if (row["VIEW_ID"].ToString() == "0" || !isPowerviewable)
                                        {
                                            inputParam = new Dictionary<string, object>();
                                            inputParam.Add("p_sUserId", this.userId);
                                            inputParam.Add("dsnName", this.dsnName);                                           
                                            inputParam.Add("p_iClientId", this.clientId);
                                            inputParam.Add("configJson", this.configKeys);
                                            inputParam.Add("ConnectionStringKeys", this.connectionStrings);
                                            inputParam.Add("authToken", authToken);
                                          

                                            if (row["FORM_NAME"].ToString().IndexOf("admintracking") < 0)
                                            {
                                                inputParam.Add("p_objXMLDocument", xmlDocument);
                                                inputParam.Add("bAdminTableList", false);

                                                UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref arrayAdminTables, null, currentMode, string.Empty, currentSection, admintrackingTableType);
                                            }
                                            else if (formName.IndexOf("admintracking.xml") > -1)
                                            {
                                                inputParam.Add("p_objXMLDocument", xmlDocument);
                                                inputParam.Add("bAdminTableList", true);

                                                UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref arrayAdminTables, null, currentMode, string.Empty, currentSection, admintrackingTableType);
                                                XslCompiledTransform xslModify = new XslCompiledTransform();
                                                RMConfigurator objRMConfig = new RMConfigurator(this.configKeys);
                                                XsltSettings sets = new XsltSettings(true, true);
                                                var resolver = new XmlUrlResolver();
                                                string pathName = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"PowerViewUpgrade\xmlTransform.xslt");
                                                xslModify.Load(pathName, sets, resolver);
                                                foreach (string[] arrayItem in arrayAdminTables)
                                                {
                                                    inputParam.Clear();
                                                    inputParam = new Dictionary<string, object>();
                                                    inputParam.Add("p_sUserId", this.userId);
                                                    inputParam.Add("dsnName", this.dsnName);
                                                    inputParam.Add("p_iClientId", this.clientId);
                                                    inputParam.Add("configJson", this.configKeys);
                                                    inputParam.Add("ConnectionStringKeys", this.connectionStrings);
                                                    inputParam.Add("authToken", authToken);
                                                    inputParam.Add("p_objXMLDocument", xmlAdminDocument);
                                                    inputParam.Add("bAdminTableList", false);

                                                    xmlUxDocument = new XmlDocument();
                                                    xmlAdminDocument.LoadXml(xmlDocument.OuterXml);
                                                    xmlUxDocument.LoadXml(row["UX_VIEW_XML"].ToString());
                                                    sqlCmd.Remove(0, sqlCmd.Length);
                                                    adminTablesCount.Remove(0, adminTablesCount.Length);
                                                    ((XmlElement)xmlAdminDocument.GetElementsByTagName("form")[0]).SetAttribute("supp", arrayItem[0].ToString());
                                                    ((XmlNode)xmlAdminDocument.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = "admintracking|" + arrayItem[0].ToString();
                                                    UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref arrayAdminTables, null, currentMode, string.Empty, currentSection, admintrackingTableType);
                                                    this.SetTopDownAndReadOnly(xmlDocument, out isTopDown, out isReadOnly);
                                                    this.SetTopDownAndReadOnly(xmlUxDocument, out isTopDown, out isReadOnly);
                                                    ((XmlElement)xmlUxDocument.GetElementsByTagName("form")[0]).SetAttribute("supp", arrayItem[0].ToString());
                                                    ((XmlNode)xmlUxDocument.SelectSingleNode("//internal[@name='SysFormName']")).Attributes["value"].Value = String.Format("admintracking|{0}", arrayItem[0].ToString());

                                                    inputParam.Remove("p_objXMLDocument");                                                  

                                                    inputParam.Add("p_objXMLDocument", xmlUxDocument);
                                                    UTILITY.AddSuppDefinitionPowerViewUpgrade(inputParam, ref arrayAdminTables, null, currentMode, string.Empty, currentSection, admintrackingTableType);
                                                    XsltArgumentList xslArg = new XsltArgumentList();
                                                    StringWriter sw = new StringWriter();

                                                    MemoryStream objXmlStream = new MemoryStream();
                                                    XmlWriter objXmlWriter = new XmlTextWriter(objXmlStream, System.Text.Encoding.UTF8);
                                                    xslModify.Transform(xmlUxDocument, xslArg, sw);
                                                    XmlDocument objUpdXml = new XmlDocument();
                                                    objUpdXml.LoadXml(sw.ToString());
                                                    pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, xmlAdminDocument, formName.Insert(formName.IndexOf('.'), arrayItem[0].ToString()), out convertedAspx, ConnectString);
                                                    cmd = objConnection.CreateCommand();
                                                    adminTablesCount.AppendFormat("SELECT COUNT(*) FROM NET_VIEW_FORMS WHERE VIEW_ID = 0 AND FORM_NAME = '{0}' AND DATA_SOURCE_ID = '{1}'", string.Format("admintracking|{0}.xml", arrayItem[0]), dsnId);
                                                    cmd.CommandText = adminTablesCount.ToString();
                                                    adminTableRows = Convert.ToInt32(cmd.ExecuteScalar());
                                                    if (adminTableRows <= 0)
                                                    {
                                                        cmd = objConnection.CreateCommand();

                                                        objParamXml = cmd.CreateParameter();
                                                        objParamXml.Direction = ParameterDirection.Input;
                                                        objParamXml.Value = xmlAdminDocument.OuterXml;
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
                                                        cmd = objConnection.CreateCommand();
                                                        objParamXml = cmd.CreateParameter();
                                                        objParamXml.Direction = ParameterDirection.Input;
                                                        objParamXml.Value = xmlAdminDocument.OuterXml;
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

                                                        pageName = formName.Replace("xml", "aspx");
                                                        sqlCmd.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + "admintracking" + arrayItem[0] + ".aspx" + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + "admintracking|" + arrayItem[0] + ".xml" + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
                                                        cmd.CommandText = sqlCmd.ToString();
                                                        updateId = cmd.ExecuteNonQuery();
                                                    }
                                                }
                                                continue;
                                            }
                                            else
                                            {
                                                continue;
                                            }
                                        }
                                        else if (!row["VIEW_ID"].ToString().Equals("0") && isPowerviewable)
                                        {
                                            xmlUxDocument = new XmlDocument();
                                            xmlUxDocument.LoadXml(row["UX_VIEW_XML"].ToString());
                                            UTILITY.UpdateSuppDefinition(xmlDocument, xmlUxDocument, currentMode, this.clientId, this.configKeys, authToken);
                                            pvViewXml = xmlDocument.OuterXml;
                                            pvUXXml = xmlUxDocument.OuterXml;
                                            isPowerview = true;
                                        }

                                        this.SetTopDownAndReadOnly(xmlDocument, out isTopDown, out isReadOnly);

                                        pvUpgrade.UpgradeXmlToAspx(isReadOnly, isTopDown, xmlDocument, row["FORM_NAME"].ToString(), out convertedAspx, ConnectString);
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
                                            sqlCmd.Append("UPDATE NET_VIEW_FORMS SET VIEW_XML=~XML~,PAGE_CONTENT =~ASPX~,LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "',PAGE_NAME = '" + pageName.Replace("|", string.Empty) + "' ,UX_VIEW_XML=~UXVIEWXML~ WHERE FORM_NAME = '" + row["FORM_NAME"].ToString() + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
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

                                            pageName = row["FORM_NAME"].ToString().Replace("xml", "aspx");
                                            sqlCmd.Append("UPDATE NET_VIEW_FORMS SET PAGE_CONTENT = ~ASPX~,PAGE_NAME = '" + pageName.Replace("|", string.Empty) + "',LAST_UPDATED = '" + System.DateTime.Now.ToString("yyyyMMddHHmmss") + "' WHERE FORM_NAME = '" + row["FORM_NAME"].ToString() + "' AND VIEW_ID = " + row["VIEW_ID"].ToString() + " AND DATA_SOURCE_ID ='" + dsnId + "'");
                                            cmd.CommandText = sqlCmd.ToString();
                                            updateId = cmd.ExecuteNonQuery();
                                        }
                                    }
                                }

                                i++;
                            }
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
            XmlDocument xmlAdminDocument = new XmlDocument();
            StringBuilder convertedAspx;
            int updateId = 0;
            DbCommand cmd = null;
            DbParameter objParam = null;
            DbConnection objConnection = null;
            StringBuilder sqlCmd = new StringBuilder(string.Empty);
            StringBuilder selectSql = new StringBuilder(string.Empty);
            StringBuilder adminTablesCount = new StringBuilder(string.Empty);
            string sqlAdminTablesList = string.Empty;
            DataSet dataSet = null;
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
            Dictionary<string, object> inputParam;

            try
            {
                using (objConnection = DbFactory.GetDbConnection(this.netViewFormsConnString))
                {
                    PowerViewUpgrade pvUpgrade = new PowerViewUpgrade(this.clientId, this.configKeys, this.connectionStrings);
                    objConnection.Open();
                    objJuris = new XmlDocument();
                    inputParam = new Dictionary<string, object>();
                    inputParam.Add("p_sUserId", this.userId);
                    inputParam.Add("dsnName", this.dsnName);
                    inputParam.Add("p_iClientId", this.clientId);
                    inputParam.Add("configJson", this.configKeys);
                    inputParam.Add("ConnectionStringKeys", this.connectionStrings);
                    inputParam.Add("authToken", authToken);
                    inputParam.Add("p_objXMLDocument", xmlDocument);
                    inputParam.Add("bAdminTableList", false);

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

        /// <summary>
        /// Creates a Field in the Database Table
        /// </summary>
        /// <param name="fieldId">Field Id</param>
        /// <param name="systemTableName">System Table Name</param>
        /// <param name="systemFieldName">System Field Name</param>
        /// <param name="userFieldName">User Field Name</param>
        /// <param name="fieldType">Field Type</param>
        /// <param name="fieldSize">Field Size</param>
        /// <param name="requiredId">Required Flag</param>
        /// <param name="patternId">Patterned</param>
        /// <param name="lookupId">Lookup Flag</param>
        /// <param name="codeFileId">Code Field Id</param>
        /// <param name="p_iIsReq">Required</param>
        /// <param name="groupAssociationId">Asso Flag</param>
        /// <param name="lobHC">Hide in HC Flag</param>
        /// <param name="groupAssocArray">Asso Data</param>
        private bool CreateField(int fieldId, string systemTableName, string systemFieldName, string userFieldName,
           int fieldType, int fieldSize, int requiredId, int patternId, int lookupId,
           int codeFileId, int groupAssociationId, string groupAssocArray, int netVisibleId, int deleteId,
           string groupAssocField, string patternString, int helpTextId, string columns, int columnNum, int lob, int lobWC, int lobGC, int lobVA, int lobNOC, int lobPC, bool isAdmin, int fasReportableId, int multiSelectId, int userGroupsId, int htmltextConfigId, int lobHC, string dttmLastUpdated, int searchId, int currencyId,
           string adminTrackingTableName, string adminTrackDisplayld)
        {
            string[] arrayId;
            string fieldName = string.Empty;
            string sqlQuery = string.Empty;
            string sqlSearch = string.Empty;
            string sqlDisplay = string.Empty;
            int textFieldSize = 0;
            int helpId = 0;
            int fieldIdentifier = 0;
            bool prevDeletedStatus = false;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            LocalCache objCache = null;
            DbReader objreader = null;
            int webLinkRowId = 0;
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
                        if (fieldId == 0)
                        {
                            fieldName = this.ExtendFieldName(systemFieldName, fieldType);
                            string sQuery = "SELECT SYS_FIELD_NAME FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '" + systemTableName + "'";
                            sQuery = sQuery + " AND SYS_FIELD_NAME = '" + fieldName + "'";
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
                            string sQuery = "SELECT DTTM_RCD_LAST_UPD FROM SUPP_DICTIONARY WHERE FIELD_ID = " + fieldId;
                            using (objreader = DbFactory.GetDbReader(this.ConnectString, sQuery))
                            {
                                while (objreader.Read())
                                {
                                    if (string.Compare(dttmLastUpdated, objreader.GetValue("DTTM_RCD_LAST_UPD").ToString()) != 0)
                                    {
                                        throw new RMAppException(string.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.RecordAlreadyChanged", clientId), userFieldName));
                                    }
                                }
                            }
                        }

                        if (fieldId == 0)
                        {
                            fieldName = this.ExtendFieldName(systemFieldName, fieldType);
                            switch (fieldType)
                            {
                                case 0:
                                    textFieldSize = fieldSize;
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
                                    codeFileId = objCache.GetTableId("STATES");
                                    break;
                                case 23:
                                    webLinkRowId = codeFileId;
                                    codeFileId = 0;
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

                            if ((fieldType < 14 || fieldType > 17) && fieldType != 22)
                            {
                                if (fieldType != 26)
                                {
                                    if (fieldType == 6 || fieldType == 31)
                                    {
                                        switch (objCon.DatabaseType)
                                        {
                                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                                sqlQuery = "ALTER TABLE " + systemTableName.ToUpper().Trim() + " ADD " +
                                                    fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, fieldType, textFieldSize) + " DEFAULT 0 WITH VALUES NULL";
                                                break;
                                            case eDatabaseType.DBMS_IS_ORACLE:
                                                sqlQuery = "ALTER TABLE " + systemTableName.ToUpper().Trim() + " ADD (" +
                                                    fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, fieldType, textFieldSize) + " DEFAULT 0 NULL)";
                                                break;
                                        }
                                    }
                                    else
                                    {

                                        switch (objCon.DatabaseType)
                                        {
                                            case eDatabaseType.DBMS_IS_SQLSRVR:
                                                sqlQuery = "ALTER TABLE " + systemTableName.ToUpper().Trim() + " ADD " +
                                                    fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, fieldType, textFieldSize) + " NULL";
                                                break;
                                            case eDatabaseType.DBMS_IS_ORACLE:
                                                sqlQuery = "ALTER TABLE " + systemTableName.ToUpper().Trim() + " ADD (" +
                                                    fieldName.ToUpper().Trim() + " " + TableManager.TypeMap(objCon, fieldType, textFieldSize) + " NULL)";
                                                break;
                                        }
                                    }

                                    objCmd.CommandText = sqlQuery;
                                    objCmd.ExecuteNonQuery();
                                }
                            }

                            fieldIdentifier = Utilities.GetNextUID(this.ConnectString, "SUPP_DICTIONARY", clientId);
                            helpId = Utilities.GetNextUID(this.ConnectString, "HELP_DEF", clientId);

                            sqlQuery = "INSERT INTO SUPP_DICTIONARY(FIELD_ID,SEQ_NUM,SUPP_TABLE_NAME,USER_PROMPT,SYS_FIELD_NAME," +
                           "DELETE_FLAG,FIELD_TYPE,FIELD_SIZE,REQUIRED_FLAG,IS_PATTERNED,LOOKUP_FLAG," +
                           "CODE_FILE_ID,HELP_CONTEXT_ID,GRP_ASSOC_FLAG,NETVISIBLE_FLAG,ASSOC_FIELD,PATTERN,UPDATED_BY_USER,DTTM_RCD_LAST_UPD,LINE_OF_BUSINESS," +
                           "HIDE_LOB_GC_FLAG,HIDE_LOB_WC_FLAG,HIDE_LOB_VA_FLAG,HIDE_LOB_NO_FLAG,HIDE_LOB_PC_FLAG,FAS_REPORTABLE,MULTISELECT,HTMLTXTCNFG,HIDE_LOB_HC_FLAG,WEB_LINK_ID,IS_SEARCHABLE,CURRENCY_CODE,ADMIN_TRACK_TABLE_NAME,ADMIN_TRACK_DISPLAY_FLD)" +
                           "VALUES ( " + fieldIdentifier + "," + fieldIdentifier + ",'" + systemTableName.ToUpper().Trim() + "','" +
                           userFieldName + "','" + fieldName + "',0," + fieldType + "," +
                           textFieldSize + "," + requiredId + "," + patternId + "," +
                           lookupId + "," + codeFileId + "," + helpId + "," + groupAssociationId + "," + netVisibleId + ",'" +
                           groupAssocField + "','" + patternString + "','" + this.userName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ",'" + lob.ToString() + "'," + lobGC + "," + lobWC + "," +
                           lobVA + "," + lobNOC + "," + lobPC + "," + fasReportableId + "," + multiSelectId + "," + htmltextConfigId + "," + lobHC + "," + webLinkRowId + "," + searchId + "," + currencyId +
                           ",'" + adminTrackingTableName + "', '" + adminTrackDisplayld + "')";

                            objCmd.CommandText = sqlQuery;
                            objCmd.ExecuteNonQuery();

                            if (fieldType == 22)
                            {
                                sqlSearch = "INSERT INTO SUPP_USERGROUP_DICT(FIELD_ID,USER_GROUP_IND)"
                                   + "VALUES ( " + fieldIdentifier + ", " + userGroupsId + ")";

                                objCmd.CommandText = sqlSearch;
                                objCmd.ExecuteNonQuery();
                            }

                            sqlDisplay = "SELECT DISPLAY_CAT FROM SEARCH_DICTIONARY WHERE DISPLAY_CAT='OSHA Supplemental' ";

                            objCmd.CommandText = sqlDisplay;
                            using (objreader = DbFactory.GetDbReader(this.connString, sqlDisplay))
                            {
                                if (!objreader.Read())
                                {
                                    if (fieldType == 6 && systemTableName == "EVENT_X_OSHA_SUPP")
                                    {
                                        sqlSearch = "INSERT INTO SEARCH_DICTIONARY(FIELD_ID,CAT_ID,FIELD_NAME,FIELD_DESC,FIELD_TABLE,DISPLAY_CAT,CODE_TABLE,FIELD_TYPE)"
                                        + "VALUES ( '" + fieldIdentifier + "',1,'" + fieldName + "','" + userFieldName + "','"
                                        + systemTableName.ToUpper().Trim() + "','OSHA Supplemental', 'YES_NO',3)";

                                        objCmd.CommandText = sqlSearch;
                                        objCmd.ExecuteNonQuery();
                                    }

                                }
                            }


                        }
                        else
                        {
                            if (deleteId == 0)
                            {
                                sqlQuery = "SELECT DELETE_FLAG FROM SUPP_DICTIONARY WHERE FIELD_ID=" + fieldId;
                                objCmd.CommandText = sqlQuery;
                                prevDeletedStatus = Convert.ToBoolean(objCmd.ExecuteScalar());
                            }

                            if (fieldType == 23)
                            {
                                webLinkRowId = codeFileId;
                                codeFileId = 0;
                            }

                            fieldIdentifier = fieldId;
                            helpId = helpTextId;
                            sqlQuery = "UPDATE SUPP_DICTIONARY SET USER_PROMPT='" + userFieldName + "',DELETE_FLAG=" + deleteId +
                              ",REQUIRED_FLAG=" + requiredId + ",FAS_REPORTABLE=" + fasReportableId + ",IS_PATTERNED=" + patternId + ", LOOKUP_FLAG=" + lookupId +
                              ",CODE_FILE_ID=" + codeFileId + ",HELP_CONTEXT_ID=" + helpId + ",GRP_ASSOC_FLAG=" + groupAssociationId + ", HTMLTXTCNFG=" + htmltextConfigId +
                              ",NETVISIBLE_FLAG=" + netVisibleId + ",ASSOC_FIELD='" + groupAssocField +
                              "',PATTERN='" + patternString + "',UPDATED_BY_USER='" + this.userName + "',DTTM_RCD_LAST_UPD=" +
                              Conversion.ToDbDateTime(DateTime.Now) + " ,LINE_OF_BUSINESS = '" + lob.ToString() + "' ,CURRENCY_CODE =" + currencyId + ",HIDE_LOB_GC_FLAG=" + lobGC + ",HIDE_LOB_WC_FLAG=" + lobWC + ",HIDE_LOB_VA_FLAG=" + lobVA + ",HIDE_LOB_NO_FLAG=" + lobNOC + ",HIDE_LOB_PC_FLAG=" + lobPC + ",HIDE_LOB_HC_FLAG=" + lobHC + ",WEB_LINK_ID=" + webLinkRowId + ",IS_SEARCHABLE=" + searchId
                              + ", ADMIN_TRACK_DISPLAY_FLD='" + adminTrackDisplayld + "'" +
                              " WHERE FIELD_ID=" + fieldId;
                            objCmd.CommandText = sqlQuery;
                            objCmd.ExecuteNonQuery();

                            sqlSearch = "UPDATE SEARCH_DICTIONARY SET FIELD_DESC='" + userFieldName + "' WHERE FIELD_ID=" + fieldId;

                            objCmd.CommandText = sqlSearch;
                            objCmd.ExecuteNonQuery();
                        }

                        sqlQuery = "DELETE FROM SUPP_ASSOC WHERE FIELD_ID=" + fieldIdentifier;
                        objCmd.CommandText = sqlQuery;
                        objCmd.ExecuteNonQuery();

                        arrayId = groupAssocArray.Split(' ');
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

                        if (!isAdmin)
                        {
                            this.UpdateHistoryTrackingMetaData(fieldId, systemTableName.ToUpper().Trim(), userFieldName, fieldId == 0 ? fieldName : systemFieldName, fieldType, fieldId == 0 ? textFieldSize : fieldSize, deleteId, prevDeletedStatus, codeFileId);
                        }

                        if (columnNum != 0 && columns != string.Empty)
                        {
                            isColumnUpdated = this.UpdateGrid(columnNum, columns, systemTableName, fieldName, fieldId, fieldType);
                        }
                    }
                }
            }
            catch (DataException objException)
            {
                throw objException;
            }
            catch (RMAppException objException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw objException;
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
                        if (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            dbType = "VARCHAR2";
                        }
                        else
                        {
                            dbType = "VARCHAR";
                        }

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
                        if (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            dbType = "NUMBER";
                        }
                        else
                        {
                            dbType = "INT";
                        }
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
        private void UpdateHistoryTrackingMetaData(int fieldId, string systemTableName, string userFieldName, string fieldName, int fieldType, int fieldSize, int deleteId, bool prevDeleted, int relatedTableId)
        {
            DbConnection objConnection = null;
            string sqlCommand = string.Empty;
            SysSettings objSysSettings = null;

            int tableId = 0;
            int columnId = 0;
            string dbDataType = string.Empty;
            string relatedTableName = string.Empty;
            int columnSize = 0;
            int numericPrecision = 0;
            int numericScale = 0;

            try
            {
                objSysSettings = new SysSettings(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                using (objConnection = DbFactory.GetDbConnection(this.connString))
                {
                    // Memo and FreeText types will not be supported by History Tracking Feature
                    if (fieldType == 5 || fieldType == 11 || fieldType == 17)
                    {
                        return;
                    }

                    objConnection.Open();

                    // Getting Table Id FROM HIST_TRACK_TABLES
                    sqlCommand = string.Format("SELECT TABLE_ID FROM HIST_TRACK_TABLES WHERE TABLE_NAME = {0}", Utilities.FormatSqlFieldValue(systemTableName));
                    tableId = Convert.ToInt32(objConnection.ExecuteScalar(sqlCommand));

                    // Getting related Table name in case of code/entity/state fields
                    switch (fieldType)
                    {
                        case 6:
                        case 8:
                        case 9:
                        case 14:
                        case 15:
                        case 16:
                            sqlCommand = string.Format("SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", relatedTableId);
                            relatedTableName = Convert.ToString(objConnection.ExecuteScalar(sqlCommand));
                            break;
                        default:
                            break;
                    }

                    fieldName = fieldName.ToUpper();

                    if (fieldId == 0) // New Supplemental Field
                    {
                        // Getting Database DataType on basis of RMX Field Type
                        this.GetDbDataTypeAndSize(fieldType, fieldSize, ref dbDataType, ref columnSize, ref numericPrecision, ref numericScale);

                        // Inserting the record in HIST_TRACK_DICTIONARY
                        if (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            sqlCommand = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                              COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                              (HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})",
                                                   Utilities.FormatSqlFieldValue(fieldName), Utilities.FormatSqlFieldValue(userFieldName),
                                                   tableId, Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                                   numericScale, fieldType, Utilities.FormatSqlFieldValue(relatedTableName));
                        }
                        else
                        {
                            sqlCommand = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,COLUMN_SIZE,
                                               NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                               ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Utilities.FormatSqlFieldValue(fieldName),
                                                    Utilities.FormatSqlFieldValue(userFieldName), tableId,
                                                    Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                                    numericScale, fieldType, Utilities.FormatSqlFieldValue(relatedTableName));
                        }

                        objConnection.ExecuteNonQuery(sqlCommand);

                        if (objSysSettings.HistTrackEnable)
                        {
                            this.ModifyAuditTable(tableId, systemTableName, fieldName, fieldType, fieldSize);
                        }
                    }
                    else
                    {
                        // In case of updating an existing Supplemental Field,there are three cases
                        // 1.When User is simply updating the user friendly name/Code Table Name
                        // 2.When user id unchecking the deleted flag
                        // 3.When user is deleting the field

                        if (deleteId == 0)
                        {
                            // User has only changed the user prompt name
                            if (!prevDeleted)
                            {
                                // In case User is simply updating the user friendly name/Code Table Name
                                sqlCommand = string.Format(@"UPDATE HIST_TRACK_DICTIONARY SET USER_PROMPT = {0},SYSTEM_TABLE_NAME={1}
                                                WHERE COLUMN_NAME ={2} AND TABLE_ID = {3}", Utilities.FormatSqlFieldValue(userFieldName),
                                                     Utilities.FormatSqlFieldValue(relatedTableName),
                                                     Utilities.FormatSqlFieldValue(fieldName), tableId);
                                objConnection.ExecuteNonQuery(sqlCommand);
                            }
                            else
                            {
                                // User has unchecked the Deleted Flag.In this case,we have to insert entry in hist_track_dictionary
                                this.GetDbDataTypeAndSize(fieldType, fieldSize, ref dbDataType, ref columnSize, ref numericPrecision, ref numericScale);
                                // Inserting the record in HIST_TRACK_DICTIONARY
                                if (objConnection.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                                {
                                    sqlCommand = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_ID,COLUMN_NAME,USER_PROMPT,TABLE_ID,
                                                    DATATYPE,COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME)
                                                    VALUES(HIST_TRACK_DICTIONARY_SEQ.NEXTVAL,{0},{1},{2},{3},{4},{5},{6},{7},{8})",
                                                         Utilities.FormatSqlFieldValue(fieldName), Utilities.FormatSqlFieldValue(userFieldName),
                                                         tableId, Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                                         numericScale, fieldType, Utilities.FormatSqlFieldValue(relatedTableName));
                                }
                                else
                                {
                                    sqlCommand = string.Format(@"INSERT INTO HIST_TRACK_DICTIONARY(COLUMN_NAME,USER_PROMPT,TABLE_ID,DATATYPE,
                                                    COLUMN_SIZE,NUMERIC_PRECISION,NUMERIC_SCALE,RMDATA_TYPE,SYSTEM_TABLE_NAME) VALUES
                                                    ({0},{1},{2},{3},{4},{5},{6},{7},{8})", Utilities.FormatSqlFieldValue(fieldName),
                                                         Utilities.FormatSqlFieldValue(userFieldName), tableId,
                                                         Utilities.FormatSqlFieldValue(dbDataType), columnSize, numericPrecision,
                                                         numericScale, fieldType, Utilities.FormatSqlFieldValue(relatedTableName));
                                }

                                objConnection.ExecuteNonQuery(sqlCommand);

                                // Altering Audit table in case this field is not the part of corresponding AUDIT TABLE
                                if (objSysSettings.HistTrackEnable)
                                {
                                    this.ModifyAuditTable(tableId, systemTableName, fieldName, fieldType, fieldSize);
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

                    objConnection.Close();
                }

            }
            catch (RMAppException objException)
            {
                throw objException;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.UpdateHistoryTrackingMetaData.Error", clientId), objException);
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
                        if (objRMConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                        {
                            sqlCommand = string.Format("SELECT DATABASE_ID FROM SYS.DATABASES WHERE NAME='{0}'", objRMConn.Database);
                        }
                        else
                        {
                            sqlCommand = string.Format("SELECT USER_ID FROM USER_USERS");
                        }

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
            catch (RMAppException objException)
            {
                throw objException;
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
            string tableName = string.Empty;
            string tableType = string.Empty;
            string fieldName = string.Empty;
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
                    {
                        rowId = objNode.InnerText;
                    }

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

                    IEnumerable<XElement> formSourceFields = null;
                    if (string.Equals(systemTableName, "ENTITY_SUPP", StringComparison.InvariantCultureIgnoreCase))
                    {
                        formSourceFields = from el in pageSource.Elements("field")
                                           select el;
                    }
                    else
                    {
                        formSourceFields = from el in pageSource.Elements("field")
                                           orderby (string)el.Attribute("description")
                                           select el;
                    }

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
                            if (objReader.Read())
                            {
                                if (!objReader.IsDBNull(0))
                                {
                                    tableName = objReader.GetValue(0).ToString();
                                }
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
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("TableManager.FillListWithGAField.Error", this.clientId), ex);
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
                    objCache = null;
                    return lastName + firstName;
                default:
                    return UTILITY.GetCode(id, this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
            }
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
            long columnNumber = 0;
            long columnId = 0;
            int dupColCount = 0;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbReader objReader = null;
            bool columnToDelete = false;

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
                    objCmd = objCon.CreateCommand();

                    for (int i = 0; i < columnNum; i++)
                    {
                        dupColCount = 0;
                        if (fieldIdentifier == 0)
                        {
                            sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldId + "' AND COL_HEADER = '" + columnCaption[i] + "' AND DELETED_FLAG <> -1";
                        }
                        else
                        {
                            sqlQuery = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + fieldIdentifier + "' AND COL_HEADER = '" + columnCaption[i] + "' AND DELETED_FLAG <> -1";
                        }

                        using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
                        {
                            while (objReader.Read())
                            {
                                dupColCount++;
                            }
                        }

                        if (dupColCount != 0)
                        {
                            continue;
                        }

                        if (fieldIdentifier == 0)
                        {
                            columnNumber = this.GetNextColNum(fieldId);
                        }
                        else
                        {
                            columnNumber = this.GetNextColNum(fieldIdentifier);
                        }

                        columnId = Utilities.GetNextUID(this.ConnectString, "SUPP_GRID_DICT", this.clientId);
                        if (fieldIdentifier == 0)
                        {
                            sqlQuery = "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + columnId + "," + fieldId + ",'" + columnCaption[i] + "'," + columnNumber + ",0)";
                        }
                        else
                        {
                            sqlQuery = "INSERT INTO SUPP_GRID_DICT (GRID_DICT_ROW_ID,FIELD_ID,COL_HEADER,COL_NO,DELETED_FLAG) VALUES (" + columnId + "," + fieldIdentifier + ",'" + columnCaption[i] + "'," + columnNumber + ",0)";
                        }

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
                                columnToDelete = true;
                                for (int i = 0; i < columnNum; i++)
                                {
                                    if (columnCaption[i].Equals(objReader["COL_HEADER"].ToString()))
                                    {
                                        columnToDelete = false;
                                        break;
                                    }
                                }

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
                        }

                        int noOfColumns = 0;
                        int noOfrows = 0;
                        int j = 0, n = -1;
                        string stringofRows = string.Empty;
                        List<int> lstcols = new List<int>();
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
                            if (k == noOfrows - 1)
                            {
                                stringofRows = stringofRows + string.Empty + ++n + string.Empty;
                            }
                            else
                            {
                                stringofRows = stringofRows + string.Empty + ++n + string.Empty + ",";
                            }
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
                                    sqlQuery = "UPDATE SUPP_GRID_VALUE SET COL_NUM = '" + noOfColumns + "' WHERE FIELD_ID=" + fieldIdentifier + " AND ROW_NUM IN ( " + stringofRows + ")" + "AND COL_NUM =" + lstcols[j] + string.Empty; ;
                                    objCmd.CommandText = sqlQuery;
                                    objCmd.ExecuteNonQuery();
                                }

                                noOfColumns++;
                                j++;
                            }
                        }
                    }

                    objCon.Close();
                }

                return true;
            }
            catch (DataException objException)
            {
                throw objException;
            }
            catch (RMAppException objException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw objException;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableField.CreateField.DataErr", this.clientId), objException);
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
            catch (DataException objException)
            {
                throw objException;
            }
            catch (RMAppException objException)
            {
                throw objException;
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
            DbConnection objDbConnection = null;
            StringBuilder sqlCmd = null;
            DbReader objReader = null;
            XmlNode objNode = null;
            string sqlQuery = null;
            string fieldName = null;
            string systemTableName = null;
            string existingColumns = string.Empty;
            string lobName = string.Empty;
            int rowId = 0;
            int fieldId = 0;
            int fieldTypeId = 0;
            LocalCache objCache = null;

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
  + " SUPP_TABLE_NAME = '" + systemTableName + "'  AND FIELD_TYPE <> 26 "
  + " AND FIELD_TYPE <> 17 AND A.DELETE_FLAG=0 ";

                        if (string.IsNullOrEmpty(lobName))
                        {
                            sqlQuery += "AND (B.ASSOC_CODE_ID not in "
                            + " (SELECT CODES.CODE_ID FROM CODES,CODES_TEXT WHERE "
                            + " CODES.TABLE_ID = " + objCache.GetTableId("LINE_OF_BUSINESS")
                            + " AND CODES.CODE_ID = CODES_TEXT.CODE_ID "
                            + " AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0)"
                            + " OR B.ASSOC_CODE_ID = 0 OR B.ASSOC_CODE_ID IS NULL)";
                        }
                        else
                        {
                            sqlQuery += " AND (B.ASSOC_CODE_ID =  " + lobName + " OR B.ASSOC_CODE_ID = 0 "
                                + " OR B.ASSOC_CODE_ID IS NULL) ";
                        }

                        sqlQuery += " ORDER BY A.SEQ_NUM, A.FIELD_ID";

                        using (objSuppReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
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
                    fieldName = objNode.InnerText;
                }

                fieldName = this.ExtendFieldName(fieldName, fieldTypeId);

                objNode = objXmlDocument.SelectSingleNode("/XMLCol/SysTableName");
                if (objNode != null)
                {
                    systemTableName = objNode.InnerText;
                }

                if (rowId == 0)
                {
                    sqlQuery = "SELECT * FROM SUPP_DICTIONARY WHERE SYS_FIELD_NAME = '" + fieldName.Trim() + "' AND SUPP_TABLE_NAME = '" + systemTableName.Trim() + "'";
                    using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlQuery))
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
                        objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
                        objXmlDocument.SelectSingleNode("/XMLCol/MinCols").InnerText = "1";
                        sqlCmd.Remove(0, sqlCmd.Length);
                        sqlCmd.Append("INSERT INTO GRID_SYS_PARMS VALUES ('1','1','1','1')");
                        using (objDbConnection = DbFactory.GetDbConnection(this.ConnectString))
                        {
                            if (objDbConnection != null)
                            {
                                objDbConnection.Open();
                                objDbConnection.ExecuteNonQuery(sqlCmd.ToString());
                                objDbConnection.Close();
                            }
                        }
                    }
                }

                return objXmlDocument;
            }
            catch (RMAppException objException)
            {
                throw objException;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("TableManager.GetGridInformation.Error", this.clientId), objException);
            }
        }

        public void UpdateAllFASFields(string supplementalTableName, string checkUncheckFields)
        {
            try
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
            catch
            { //no need to handle
            }
        }
    }
}
