namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Purpose :   Field List
    /// </summary>
    public class FieldList : UtilitiesUIListBase
    {
        /// <summary>
        /// Private database field mapping string array
        /// </summary>
        private string[,] arrayFields = {
            {"RowId","FIELD_ID"},
            {"SeqNo","SEQ_NUM"},
            { "SysFieldName","SYS_FIELD_NAME"},
            {"UserPrompt","USER_PROMPT"},
            {"FieldType","FIELD_TYPE"},
            {"Size","FIELD_SIZE"},
            {"Required","REQUIRED_FLAG"},
            {"FASReportable","FAS_REPORTABLE"},
            { "LookUp","LOOKUP_FLAG"},
            { "Delete","DELETE_FLAG"},
            { "IsPattern","IS_PATTERNED"},
            { "Pattern","PATTERN"},
            {"CodeFileId","CODE_FILE_ID"},
            {"GrpAssoFlag","GRP_ASSOC_FLAG"},
            {"AssoField","ASSOC_FIELD"},
            {"AdminTrackTableName","ADMIN_TRACK_TABLE_NAME"},
            {"AdminTrackDisplayFld","ADMIN_TRACK_DISPLAY_FLD"},
            { "chkBoxSearchable", "IS_SEARCHABLE"}
                                      };

        private string userName = string.Empty;
        private int clientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Default Constructor with Connection String
        /// </summary>
        /// <param name="connectionString">Input Connection String parameter</param>
        public FieldList(string connectionString, int clientId, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(connectionString, clientId, userLogin, configJson, ConnectionStringKeys)
        {
            this.ConnectString = connectionString;
            this.Initialize();
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
        }

        public FieldList(string connectionString, string userName, int clientId, UserLogin userLogin, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(connectionString, clientId, userLogin, configJson, ConnectionStringKeys)
        {
            this.ConnectString = connectionString;
            this.userName = userName;
            this.Initialize();
            this.clientId = clientId;
            this.configKeys = configJson;
            this.connectionStrings = ConnectionStringKeys;
        }

        /// <summary>
        /// Initialize the variables and properties
        /// </summary>
        new private void Initialize()
        {
            base.TableName = "SUPP_DICTIONARY";
            base.KeyField = "FIELD_ID";
            base.RadioName = "FieldList";
            base.WhereClause = " FIELD_TYPE <> 7 AND FIELD_TYPE <> 20 ";
            base.OrderByClause = " SEQ_NUM, FIELD_ID";
            base.InitFields(arrayFields);
            base.Initialize();
        }

        /// <summary>
        /// Get the data for the holidays list
        /// </summary>
        /// <param name="objXmlDocument">Input xml document with data and structure</param>
        /// <returns>xml structure and data</returns>
        public XmlDocument Get(XmlDocument objXmlDocument)
        {
            XmlNode objNode = null;
            XmlNodeList objNodeList = null;
            string sysTableName = string.Empty;
            string tableType = string.Empty;
            string assocField = string.Empty;
            string sourceField = string.Empty;
            string sqlCommand = string.Empty;
            string tempValue = string.Empty;
            int sequenceNo = 0;
            int codeId = 0;
            LocalCache objCache = null;
            DbReader objReader = null;
            try
            {
                XMLDoc = objXmlDocument;
                objNode = objXmlDocument.SelectSingleNode("//TableType");
                if (objNode != null)
                {
                    tableType = objNode.InnerText;
                }

                objNode = objXmlDocument.SelectSingleNode("//SysTableName");
                if (objNode != null)
                {
                    sysTableName = objNode.InnerText;
                }

                base.WhereClause = base.WhereClause + string.Format(" AND SUPP_TABLE_NAME = {0}", "~sysTableName~");
                base.dictParams.Add("sysTableName", sysTableName);
                base.Get();
                base.dictParams.Clear();
                objNodeList = objXmlDocument.SelectNodes("//listrow//DisplaySeq");

                foreach (XmlNode objNodes in objNodeList)
                {
                    sequenceNo++;
                    objNodes.InnerText = sequenceNo.ToString();
                }

                using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                {
                    objNodeList = objXmlDocument.SelectNodes("//listrow//FieldType");
                    foreach (XmlNode objNodes in objNodeList)
                    {
                        ((XmlElement)objNodes).SetAttribute("value", objNodes.InnerText);
                        ((XmlElement)objNodes).SetAttribute("label", objNodes.InnerText);
                        if (objNodes.InnerText == "6" || objNodes.InnerText == "8")
                        {
                            objNodes.InnerText = TypeToName(objNodes.InnerText) + " =>> (" + objCache.GetTableName(Conversion.ConvertStrToInteger(objNodes.NextSibling.InnerText)) + ")";
                        }
                        else
                        {
                            objNodes.InnerText = TypeToName(objNodes.InnerText);
                        }
                    }

                    objNodeList = objXmlDocument.SelectNodes("//listrow//Size");
                    foreach (XmlNode objNodes in objNodeList)
                    {
                        if (((XmlElement)objNodes.PreviousSibling.PreviousSibling).GetAttribute("value") != "0")
                        {
                            objNodes.InnerText = "N/A";
                        }
                    }

                    objNodeList = objXmlDocument.SelectNodes("//listrow//Required");
                    foreach (XmlNode objNodes in objNodeList)
                    {
                        if (objNodes != null)
                        {
                            objNodes.InnerText = objNodes.InnerText == "Yes" ? "True" : "False";
                        }
                    }

                    objNodeList = objXmlDocument.SelectNodes("//listrow//FASReportable");
                    foreach (XmlNode objNodes in objNodeList)
                    {
                        if (objNodes != null)
                        {
                            objNodes.InnerText = objNodes.InnerText == "Yes" ? "True" : "False";
                        }
                    }

                    objNodeList = objXmlDocument.SelectNodes("//listrow//Delete");
                    foreach (XmlNode objNodes in objNodeList)
                    {
                        if (objNodes != null)
                        {
                            objNodes.InnerText = objNodes.InnerText == "Yes" ? "True" : "False";
                        }
                    }

                    if (tableType == "6" || tableType == "9" || tableType == "8")
                    {
                        objNodeList = objXmlDocument.SelectNodes("//listrow//GrpAssoFlag");
                        foreach (XmlNode objNodes in objNodeList)
                        {
                            if (objNodes.InnerText == "-1")
                            {
                                assocField = string.Empty;
                                sourceField = objNodes.NextSibling.InnerText;
                                sqlCommand = "SELECT * FROM SUPP_ASSOC WHERE FIELD_ID = " + objNodes.ParentNode.SelectSingleNode("RowId").InnerText;
                                using (objReader = DbFactory.GetDbReader(this.ConnectString, sqlCommand))
                                {
                                    while (objReader.Read())
                                    {
                                        codeId = objReader.GetInt32("ASSOC_CODE_ID");
                                        if (tableType == "9")
                                        {
                                            tempValue = objCache.GetStateCode(codeId);
                                        }
                                        else
                                        {
                                            string firstName = string.Empty;
                                            string lastName = string.Empty;
                                            int eId, stateName, stateId, stateRowId;
                                            eId = sourceField.Length > 4 ? 4 : sourceField.Length;
                                            stateName = sourceField.Length > 6 ? 6 : sourceField.Length;
                                            stateId = sourceField.Length > 8 ? 8 : sourceField.Length;
                                            stateRowId = sourceField.Length > 12 ? 12 : sourceField.Length;
                                            if (sourceField.IndexOf("_EID") != -1)
                                            {
                                                objCache.GetEntityInfo(codeId, ref firstName, ref lastName);
                                                tempValue = lastName + " " + firstName;
                                            }
                                            else if ((sourceField.Substring(sourceField.Length - stateName, stateName) == "_STATE") ||
                                                (sourceField.Substring(sourceField.Length - stateId, stateId) == "STATE_ID") ||
                                                (sourceField.Substring(sourceField.Length - stateRowId, stateRowId) == "STATE_ROW_ID"))
                                            {
                                                tempValue = UTILITY.GetState(codeId.ToString(), this.ConnectString, this.clientId, this.configKeys, this.connectionStrings);
                                            }
                                            else
                                            {
                                                if (sysTableName == "ENTITY_SUPP")
                                                {
                                                    if (sourceField.Contains("ENTITY.ENTITY_TABLE_ID"))
                                                    {
                                                        objCache.GetCodeInfoForEntity(codeId, ref firstName, ref lastName);
                                                    }
                                                    else
                                                    {
                                                        objCache.GetCodeInfo(codeId, ref firstName, ref lastName);
                                                    }
                                                }
                                                else if (string.Compare(sysTableName, "PI_SUPP", true) == 0)
                                                {
                                                    if (sourceField.Contains("ENTITY.ENTITY_TABLE_ID"))
                                                    {
                                                        objCache.GetCodeInfoForEntity(codeId, ref firstName, ref lastName);
                                                    }
                                                    else
                                                    {
                                                        objCache.GetCodeInfo(codeId, ref firstName, ref lastName);
                                                    }
                                                }
                                                else
                                                {
                                                    objCache.GetCodeInfo(codeId, ref firstName, ref lastName);
                                                }

                                                tempValue = firstName + " " + lastName;
                                            }
                                        }

                                        if (assocField == string.Empty)
                                        {
                                            assocField = tempValue;
                                        }
                                        else
                                        {
                                            if (tableType == "6")
                                            {
                                                assocField = assocField + "," + tempValue;
                                            }
                                            else
                                            {
                                                assocField = assocField + "-" + tempValue;
                                            }
                                        }
                                    }
                                }

                                objReader.Close();
                                if (tableType == "6")
                                {
                                    assocField = sourceField + "=" + assocField;
                                }
                                else if (tableType.Equals("8"))
                                {
                                    assocField = string.Format("{0}.{1}={2}", sysTableName, sourceField, assocField);
                                }

                                objNodes.NextSibling.NextSibling.InnerText = assocField;
                            }
                        }
                    }
                }

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("FieldList.Get.Err", this.clientId), objException);
            }
        }

        public XmlDocument SwapField(XmlDocument objXmlDoc)
        {
            XmlNode objNode = null;
            int fieldId1 = 0;
            int seqNo1 = 0;
            int fieldId2 = 0;
            int seqNo2 = 0;
            DbCommand objCmd = null;
            DbConnection objCon = null;
            DbTransaction objTrans = null;
            try
            {
                using (objCon = DbFactory.GetDbConnection(this.ConnectString))
                {
                    objCon.Open();
                    objCmd = objCon.CreateCommand();
                    objTrans = objCon.BeginTransaction();
                    objCmd.Transaction = objTrans;

                    objNode = objXmlDoc.SelectSingleNode("//control[@name='Field1']");
                    if (objNode != null)
                    {
                        fieldId1 = Conversion.ConvertStrToInteger(objNode.InnerText);
                    }

                    objNode = objXmlDoc.SelectSingleNode("//control[@name='SeqNo1']");
                    if (objNode != null)
                    {
                        seqNo1 = Conversion.ConvertStrToInteger(objNode.InnerText);
                    }

                    objNode = objXmlDoc.SelectSingleNode("//control[@name='Field2']");
                    if (objNode != null)
                    {
                        fieldId2 = Conversion.ConvertStrToInteger(objNode.InnerText);
                    }

                    objNode = objXmlDoc.SelectSingleNode("//control[@name='SeqNo2']");
                    if (objNode != null)
                    {
                        seqNo2 = Conversion.ConvertStrToInteger(objNode.InnerText);
                    }

                    objCmd.CommandText = "UPDATE SUPP_DICTIONARY SET SEQ_NUM = " + seqNo2 +
                        ", UPDATED_BY_USER = '" + this.userName +
                        "', DTTM_RCD_LAST_UPD = " + Conversion.ToDbDateTime(DateTime.Now) +
                        " WHERE FIELD_ID = " + fieldId1;
                    objCmd.ExecuteNonQuery();

                    objCmd.CommandText = "UPDATE SUPP_DICTIONARY SET SEQ_NUM = " + seqNo1 +
                        ", UPDATED_BY_USER = '" + this.userName +
                        "', DTTM_RCD_LAST_UPD = " + Conversion.ToDbDateTime(DateTime.Now) +
                        " WHERE FIELD_ID = " + fieldId2;
                    objCmd.ExecuteNonQuery();

                    objCmd.Transaction.Commit();
                }

                return objXmlDoc;
            }
            catch (Exception objException)
            {
                if (objCmd.Transaction != null)
                {
                    objCmd.Transaction.Rollback();
                }

                throw new RMAppException(Globalization.GetString("FieldList.SwapField.Err", this.clientId), objException);
            }
        }

        internal static string TypeToName(string fieldType)
        {
            switch (fieldType)
            {
                case "0":
                    return "String";
                case "1":
                    return "Number";
                case "2":
                    return "Currency";
                case "3":
                    return "Date";
                case "4":
                    return "Time";
                case "5":
                    return "Multi Text/Codes";
                case "6":
                    return "Code";
                case "7":
                    return "Primary Record Index";
                case "8":
                    return "Entity";
                case "9":
                    return "State";
                case "10":
                    return "Claim Number Lookup";
                case "11":
                    return "Free Text";
                case "12":
                    return "Event Number Lookup";
                case "13":
                    return "Vehicle Lookup";
                case "14":
                    return "Multi-Code";
                case "15":
                    return "Multi-State";
                case "16":
                    return "Multi-Entity";
                case "17":
                    return "Grid";
                case "18":
                    return "Policy Tracking Lookup";
                case "19":
                    return "Policy Management Lookup";
                case "25":
                    return "HTML Text";
                case "31":
                    return "checkbox";
                case "22":
                    return "User Lookup";
                case "23":
                    return "Hyperlink";
                case "26":
                    return "Supplemental History Grid";
                case "35":
                    return "Attachment Data Collection";
                case "36":
                    return "Person Involved Data Collection";
                case "40":
                    return "Notes Data Collection";
                case "41":
                    return "Admin Tracking Lookup";
                case "42":
                    return "Email";
                default:
                    return "<unknown>";
            }
        }
    }
}
