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
        private readonly string[,] arrayFields = {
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

        private readonly string userName = string.Empty;
        private readonly int clientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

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
            XmlNodeList objNodeList;
            string sysTableName;
            int sequenceNo = 0;
            LocalCache objCache;
            try
            {
                XMLDoc = objXmlDocument;
                sysTableName = GetTableName(objXmlDocument, out string tableType);

                objNodeList = objXmlDocument.SelectNodes("//listrow//DisplaySeq");

                foreach (XmlNode objNodes in objNodeList)
                {
                    sequenceNo++;
                    objNodes.InnerText = sequenceNo.ToString();
                }

                using (objCache = new LocalCache(this.ConnectString, this.clientId, this.configKeys, this.connectionStrings))
                {
                    objXmlDocument = GetUpdatedXML(objXmlDocument, objCache);

                    objXmlDocument = CheckTableTypeDocuments(objXmlDocument, tableType, objCache, sysTableName);
                }

                return objXmlDocument;
            }
            catch (Exception objException)
            {
                throw new RMAppException(Globalization.GetString("FieldList.Get.Err", this.clientId), objException);
            }
        }

        private XmlDocument CheckTableTypeDocuments(XmlDocument objXmlDocument,string tableType ,LocalCache objCache, string sysTableName)
        {
            string assocField ;
            string sourceField ;
            string sqlCommand ;
            string tempValue ;
            int codeId ;
            DbReader objReader;

            if (tableType == "6" || tableType == "9" || tableType == "8")
            {
                XmlNodeList objNodeList = objXmlDocument.SelectNodes("//listrow//GrpAssoFlag");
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
                                tempValue = TempValue(tableType, objCache, sysTableName, sourceField, codeId);

                                assocField = GetAssoCiatedField(tableType, assocField, tempValue);
                            }
                        }

                        objReader.Close();
                        assocField = NewMethod(tableType, sysTableName, assocField, sourceField);

                        objNodes.NextSibling.NextSibling.InnerText = assocField;
                    }
                }
            }
            return objXmlDocument;
        }

        private string TempValue(string tableType, LocalCache objCache, string sysTableName, string sourceField, int codeId)
        {
            string tempValue;
            if (tableType == "9")
            {
                tempValue = objCache.GetStateCode(codeId);
            }
            else
            {
                tempValue = GetTempValue(objCache, sysTableName, sourceField, codeId);
            }

            return tempValue;
        }

        private  string NewMethod(string tableType, string sysTableName, string assocField, string sourceField)
        {
            if (tableType == "6")
            {
                assocField = sourceField + "=" + assocField;
            }
            else if (tableType.Equals("8"))
            {
                assocField = string.Format("{0}.{1}={2}", sysTableName, sourceField, assocField);
            }

            return assocField;
        }

        private  string GetAssoCiatedField(string tableType, string assocField, string tempValue)
        {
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

            return assocField;
        }

        private string GetTempValue(LocalCache objCache, string sysTableName, string sourceField, int codeId)
        {
            string tempValue;
            string firstName = string.Empty;
            string lastName = string.Empty;
            int stateName, stateId, stateRowId;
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
                GetFirstLastname(objCache, sysTableName, sourceField, codeId, ref firstName, ref lastName);

                tempValue = firstName + " " + lastName;
            }

            return tempValue;
        }

        private  void GetFirstLastname(LocalCache objCache, string sysTableName, string sourceField, int codeId, ref string firstName, ref string lastName)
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
        }

        private XmlDocument GetUpdatedXML(XmlDocument objXmlDocument, LocalCache objCache)
        {
            XmlNodeList objNodeList;
            objXmlDocument = GetFieldTypeList(objXmlDocument, objCache);
            objXmlDocument = GetListRow(objXmlDocument);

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

            return objXmlDocument;
        }

        private XmlDocument GetListRow(XmlDocument objXmlDocument)
        {
            XmlNodeList objNodeList = objXmlDocument.SelectNodes("//listrow//Size");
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

            return objXmlDocument;
        }

        private XmlDocument GetFieldTypeList(XmlDocument objXmlDocument, LocalCache objCache)
        {
            XmlNodeList objNodeList = objXmlDocument.SelectNodes("//listrow//FieldType");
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

            return objXmlDocument;
        }

        private string GetTableName(XmlDocument objXmlDocument , out string tableType )
        {
            string sysTableName=string.Empty;
            string TableType = string.Empty;
            XmlNode objNode = objXmlDocument.SelectSingleNode("//TableType");
            if (objNode != null)
            {
                TableType = objNode.InnerText;
            }

            objNode = objXmlDocument.SelectSingleNode("//SysTableName");
            if (objNode != null)
            {
                sysTableName = objNode.InnerText;
            }

            base.WhereClause += string.Format(" AND SUPP_TABLE_NAME = {0}", "~sysTableName~");
            base.dictParams.Add("sysTableName", sysTableName);
            base.Get();
            base.dictParams.Clear();
            tableType = TableType;
            return sysTableName;
        }

        public XmlDocument SwapField(XmlDocument objXmlDoc)
        {
            XmlNode objNode;
            int fieldId1 = 0;
            int seqNo1 = 0;
            int fieldId2 = 0;
            int seqNo2 = 0;
            DbCommand objCmd=null;
            DbConnection objCon ;
            DbTransaction objTrans;
            try
            {
                    objCon = DbFactory.GetDbConnection(this.ConnectString);
                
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
                

                return objXmlDoc;
            }
            catch (Exception objException)
            {   if (objCmd != null)
                {
                    objCmd.Transaction.Rollback();
                }
                throw new RMAppException(Globalization.GetString("FieldList.SwapField.Err", this.clientId), objException);
            }
        }

        internal static string TypeToName(string fieldType)
        {
            return fieldType switch
            {
                "0" => "String",
                "1" => "Number",
                "2" => "Currency",
                "3" => "Date",
                "4" => "Time",
                "5" => "Multi Text/Codes",
                "6" => "Code",
                "7" => "Primary Record Index",
                "8" => "Entity",
                "9" => "State",
                "10" => "Claim Number Lookup",
                "11" => "Free Text",
                "12" => "Event Number Lookup",
                "13" => "Vehicle Lookup",
                "14" => "Multi-Code",
                "15" => "Multi-State",
                "16" => "Multi-Entity",
                "17" => "Grid",
                "18" => "Policy Tracking Lookup",
                "19" => "Policy Management Lookup",
                "25" => "HTML Text",
                "31" => "checkbox",
                "22" => "User Lookup",
                "23" => "Hyperlink",
                "26" => "Supplemental History Grid",
                "35" => "Attachment Data Collection",
                "36" => "Person Involved Data Collection",
                "40" => "Notes Data Collection",
                "41" => "Admin Tracking Lookup",
                "42" => "Email",
                _ => "<unknown>",
            };
        }
    }
}
