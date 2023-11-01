using System;
using System.Collections;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Db;
using Claims.Scripting;
using System.Xml;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Claims.Cache;
using System.IO;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Supplementals.
    /// </summary>
    public class AdmTable : DataRoot, IDataModel, IPersistence, INavigation, IEnumerable
    {
        private string m_ViewXml = "";
        private bool m_isNew = true;
        private string m_TableName = "";
        private string m_TableUserName = "";
        private int m_TableId = 0;
        private readonly int m_LangId = 1033;
        private bool m_DefinitionLoaded = false;
        private string m_sFilterClause = "";
        private DataChildList m_SuppFields = new DataChildList();

        //End by Shivendu
        //MITS 11296 -Abhishek Added for checking number of records returned
        private int m_RecordCount = -1;
        public string SysUXFormIdName { get; set; } = string.Empty;
        /// <summary>
        /// Raise an event to call custom script Init function
        /// MITS 12028
        /// </summary>
        override public void InitializeScriptData()
        {
            this.InitData(this, new InitDataEventArgs());
        }

        private void InitObjDefaultHandler(object sender, InitObjEventArgs e)
        {
            // DEFAULT EVENT HANDLERS  (customize above to spawn scripts if desired....)
        }

        private void InitDataDefaultHandler(object sender, InitDataEventArgs e)
        {
            //MITS 12028 Call the script only if the action is from AdminTracking screen
            if (this.FiringScriptFlag != 0)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_INITIALIZE, sender);
            }
        }
        private bool CalculateDataDefaultHandler(object sender, CalculateDataEventArgs e)
        {
            //MITS 12028 Call the script only if the action is from AdminTracking screen
            if (this.FiringScriptFlag == 2)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_CALCULATE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool ValidateDefaultHandler(object sender, ValidateEventArgs e)
        {
            //MITS 12028 Call the script only if the action is from AdminTracking screen
            if (this.FiringScriptFlag == 3)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_VALIDATE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool BeforeSaveDefaultHandler(object sender, BeforeSaveEventArgs e)
        {
            //MITS 12028 Call the script only if the action is from AdminTracking screen
            if (this.FiringScriptFlag == 4)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_BEFORESAVE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private void AfterSaveDefaultHandler(object sender, AfterSaveEventArgs e)
        {
            //MITS 12028 Call the script only if the action is from AdminTracking screen
            if (this.FiringScriptFlag == 5)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_AFTERSAVE, sender);
            }
        }

        // akaushik5 Added for RMA-9966 Starts
        /// <summary>
        /// Befores the delete default handler.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="BeforeDeleteEventArgs"/> instance containing the event data.</param>
        /// <returns></returns>
        private bool BeforeDeleteDefaultHandler(object sender, BeforeDeleteEventArgs e)
        {
            if (this.FiringScriptFlag == 6)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_BEFOREDELETE, sender);
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        // akaushik5 Added for RMA-9966 Ends

        internal AdmTable(bool isLocked, Context context) : base(isLocked, context) { Initialize(); }
        private void Initialize()
        {
            //Add the default Event Handlers
            InitObj += new InitObjEventHandler(InitObjDefaultHandler);
            InitData += new InitDataEventHandler(InitDataDefaultHandler);
            CalculateData += new CalculateDataEventHandler(CalculateDataDefaultHandler);
            ValidateData += new ValidateEventHandler(ValidateDefaultHandler);
            BeforeSave += new BeforeSaveEventHandler(BeforeSaveDefaultHandler);
            AfterSave += new AfterSaveEventHandler(AfterSaveDefaultHandler);
            // akaushik5 Added for RMA-9966 Starts
            BeforeDelete += new BeforeDeleteEventHandler(BeforeDeleteDefaultHandler);
            // akaushik5 Added for RMA-9966 Ends
        }

        public void Clear()
        {
            this.Clear(true);
        }
        internal void Clear(bool clearKey)
        {
            foreach (SupplementalField objSupp in this)
                if (clearKey || !objSupp.IsKeyValue)
                {
                    objSupp.Value = null;
                    // npadhy Jira - RMA - 6415 - Need to support User/Group lookup
                    // Clear the values if the Supplemental is of type user lookup as well
                    if (objSupp.IsMultiValue || objSupp.IsUserLookup)
                        objSupp.Values.ClearAll();
                }
        }

        //MITS 11296 -Abhishek Added for checking number of records returned
        /// <summary>
        /// Number of records returned for searched record id
        /// </summary>
        public int RecordCount
        {
            get { return m_RecordCount; }
        }

        public int KeyValue
        {
            get
            {
                return GetKeyValue();
            }
            set
            {
                try
                {
                    foreach (string key in m_SuppFields)
                        if ((m_SuppFields[key] as SupplementalField).FieldType == SupplementalFieldTypes.SuppTypePrimaryKey && string.Compare(key, "DELETED_FLAG", false) != 0)
                            (m_SuppFields[key] as SupplementalField).Value = value;
                }
                catch (Exception e) { throw new DataModelException(Globalization.GetString("ADMTable.KeyValue.Set.Exception", this.Context.ClientId), e); }
            }
        }

        private int GetKeyValue()
        {
            try
            {
                foreach (SupplementalField objSupp in this)
                    if (objSupp.FieldType == SupplementalFieldTypes.SuppTypePrimaryKey && string.Compare(objSupp.FieldName, "DELETED_FLAG", false) != 0)
                        //end: added by nitin goel, for admin tracking soft delete rmA-36966
                        return Conversion.ConvertObjToInt(objSupp.Value, this.Context.ClientId);

            }
            catch (Exception e) { throw new DataModelException(Globalization.GetString("ADMTable.KeyValue.Get.Exception", this.Context.ClientId), e); }
            throw new DataModelException(Globalization.GetString("ADMTable.KeyValue.Get.Exception.NoPrimaryKeyFieldFound", this.Context.ClientId));
        }

        public string KeyName
        {
            get
            {
                return GetKeyName();
            }
        }

        private string GetKeyName()
        {
            foreach (SupplementalField objSupp in this)
                if (objSupp.IsKeyValue)
                    return objSupp.FieldName;
            throw new DataModelException(Globalization.GetString("ADMTable.KeyName.get.Exception.NoKeyFieldFound", this.Context.ClientId));
        }

        public string TableName
        {
            get { return m_TableName; }
            set
            {
                if (value.ToUpper() != m_TableName)
                {
                    m_TableName = value.ToUpper();
                    LoadTableDefinition();
                }
                if (!DefinitionLoaded)
                    LoadTableDefinition();
            }
        }
        //Start by Shivendu to avoid scripting processing when LoadTableDefinition is called from PowerviewUpgrade tool

        public bool PowerViewUpgrade { get; set; } = false;
        //End by Shivendu
        public int TableId
        {
            get { return m_TableId; }
            set
            {
                if (value != m_TableId)
                {
                    m_TableId = value;
                    //					LoadTableDefinition(); // Only reload based on Table Name.
                }
            }
        }

        public string TableUserName { get { return m_TableUserName; } }
        internal void SetTableUserName(string Value)
        {
            if (Value.ToUpper() != m_TableUserName.ToUpper())
            {
                m_TableUserName = Value;
                this.DataChanged = true;
            }
        }

        public bool DefinitionLoaded { get { return m_DefinitionLoaded; } }
        private void LoadTableDefinition()
        {
            DataRow[] dRowCollection = null;
            string groupAssocQuery = string.Empty;
            DataSet dSet = null;
            m_isNew = true;
            SupplementalField objSupp = null;
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
            try
            {
                sqlParameters.Add("TableName", this.TableName);
                m_SuppFields = new DataChildList();
                string SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME=~TableName~ AND DELETE_FLAG=0 ORDER BY SEQ_NUM";
                DbReader objReader;
                using (objReader = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, SQL, sqlParameters))
                {
                    while (objReader.Read())
                    {
                        objSupp = Context.Factory.GetDataModelObject("SupplementalField", true) as SupplementalField;
                        objSupp.DesignMode = true;
                        objSupp.AssocField = objReader.GetString("ASSOC_FIELD").ToUpper();
                        objSupp.Caption = objReader.GetString("USER_PROMPT");
                        objSupp.CodeFileId = objReader.GetInt("CODE_FILE_ID");
                        objSupp.SelectedCurrencyType = objReader.GetInt("CURRENCY_CODE");
                        objSupp.SetFieldId(objReader.GetInt("FIELD_ID"));
                        objSupp.FieldName = objReader.GetString("SYS_FIELD_NAME").ToUpper();
                        objSupp.FieldSize = objReader.GetInt("FIELD_SIZE");
                        objSupp.FieldType = (SupplementalFieldTypes)objReader.GetInt("FIELD_TYPE");
                        objSupp.Format = objReader.GetString("PATTERN");
                        objSupp.Lookup = ((int)objReader.GetInt16("LOOKUP_FLAG") != 0);
                        objSupp.Required = ((int)objReader.GetInt16("REQUIRED_FLAG") != 0);
                        objSupp.SetGrpAssocFlag(((int)objReader.GetInt16("GRP_ASSOC_FLAG") != 0));
                        objSupp.NetVisibleFlag = ((int)objReader.GetInt16("NETVISIBLE_FLAG") != 0);
                        objSupp.SeqNum = objReader.GetInt("SEQ_NUM");
                        objSupp.WebLinkId = objReader.GetInt("WEB_LINK_ID"); //WWIG GAP20A - agupta298 - MITS 36804 - JIRA-4691
                        objSupp.Multiselect = objReader.GetInt16("MULTISELECT");

                        if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeUserLookup)
                        {
                            SQL = string.Format("SELECT USER_GROUP_IND FROM SUPP_USERGROUP_DICT WHERE FIELD_ID = {0}", objSupp.FieldId);
                            objSupp.UserGroups = Conversion.ConvertObjToInt(Context.DbConn.ExecuteScalar(SQL), this.Context.ClientId);
                        }

                        objSupp.AdminTableId = objReader.GetInt32("ADMIN_TRACK_TABLE_NAME");
                        if (objSupp.AdminTableId > 0)
                        {
                            objSupp.AdminTrackTableName = DbFactory.ExecuteAsType<string>(this.Context.DbConnLookup.ConnectionString, string.Format("SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", objSupp.AdminTableId));
                        }
                        objSupp.AdminTrackDisplayFld = objReader.GetString("ADMIN_TRACK_DISPLAY_FLD");
                        objSupp.DesignMode = false;
                        objSupp.DataChanged = false;
                        objSupp.Visible = !objSupp.IsKeyValue;

                        if (objSupp.GrpAssocFlag && objSupp.AssocField != "")
                        {
                            groupAssocQuery = string.Concat("SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='"
                      , this.TableName
                      , "' AND DELETE_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))");

                            dSet = DbFactory.GetDataSet(this.Context.DbConn.ConnectionString, groupAssocQuery, Context.ClientId);

                            dRowCollection = dSet.Tables[0].Select("FIELD_ID = '" + objSupp.FieldId + "'");
                            foreach (DataRow dRow in dRowCollection)
                            {
                                objSupp.AddAssocCode(Conversion.ConvertObjToInt(dRow["ASSOC_CODE_ID"], this.Context.ClientId));
                            }
                        }

                        LoadSuppGridDictionary(objSupp);
                        this.Add(objSupp);
                    }
                }

                sqlParameters.Add("m_LangId", this.m_LangId);
                SQL = "SELECT GLOSSARY.TABLE_ID, GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY, GLOSSARY_TEXT WHERE GLOSSARY.SYSTEM_TABLE_NAME=~TableName~ AND GLOSSARY.TABLE_ID=GLOSSARY_TEXT.TABLE_ID AND GLOSSARY_TEXT.LANGUAGE_CODE = ~m_LangId~";
                using (objReader = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, SQL, sqlParameters))
                {
                    sqlParameters.Clear();
                    if (objReader.Read())
                    {
                        m_TableUserName = objReader.GetString("TABLE_NAME");
                        m_TableId = objReader.GetInt("TABLE_ID");
                    }
                }

                m_ViewXml = "";
                m_DefinitionLoaded = true;
                if (!this.PowerViewUpgrade)
                {
                    InitObj(this, new InitObjEventArgs());
                }
            }
            catch (Exception e) { throw new DataModelException(Globalization.GetString("ADM.LoadTableDefinition.Exception", this.Context.ClientId), e); }
        }

        private void LoadSuppGridDictionary(SupplementalField objSupp)
        {
            if (objSupp.FieldType == (SupplementalFieldTypes)26 || objSupp.FieldType == (SupplementalFieldTypes)17)
            {
                string path = Path.Combine(this.Context.WebHostEnvironment.ContentRootPath, "App_Data", "Supp" ,"columns.xml");
                objSupp.GridXML = new XmlDocument();
                objSupp.GridXML.Load(path);
                string SQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + objSupp.FieldId + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                using DbReader rdrGrid = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                while (rdrGrid.Read())
                {
                    XmlElement objXMLElem = objSupp.GridXML.CreateElement("field");
                    if (objSupp.FieldType == (SupplementalFieldTypes)22)
                    {
                        objXMLElem.SetAttribute("noedit", "true");
                    }
                    XmlElement objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                    objXMLTitleElement.InnerText = rdrGrid["COL_HEADER"].ToString();
                    objXMLElem.AppendChild(objXMLTitleElement);
                    XmlNode objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                    objXMLFieldsNode.AppendChild(objXMLElem);
                }
            }
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public void Load()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string sSelect = "";
            string sWhere = "";
            this.m_isNew = true;
            DbReader objReader = null;

            try
            {
                //Clear All
                this.Clear(false);

                //Create Data Query
                foreach (SupplementalField objSupp in this)
                {
                    if (objSupp.IsKeyValue)
                    {
                        if (!string.IsNullOrEmpty(sWhere))
                            sWhere = $"{sWhere} AND ";
                        if (string.Compare(objSupp.FieldName, "DELETED_FLAG", false) != 0) //added by Nitin goel, RMA-36966
                            sWhere = $"{sWhere} {objSupp.FieldName} = {objSupp.Value}";
                        else//added by Nitin goel, RMA-36966
                            sWhere = $"{sWhere} (DELETED_FLAG =0 OR DELETED_FLAG IS NULL)";//added by Nitin goel, RMA-36966
                    }
                    else
                    {
                        if (sSelect != "")
                            sSelect = $"{sSelect},";
                        sSelect = $"{sSelect}{objSupp.FieldName}";
                    }
                }

                //Check for any Supp fields defined.
                if (sSelect == "")
                    return;

                string SQL = String.Format("SELECT * FROM {0} WHERE {1}", this.TableName, sWhere);
                objReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                m_RecordCount = 0;
                while (objReader.Read())
                {
                    this.m_isNew = false;
                    m_RecordCount++;
                    foreach (SupplementalField objSupp in this)
                        if (!(objSupp.IsKeyValue || objSupp.IsMultiValue || objSupp.IsUserLookup)
                            && (objSupp.FieldType != (SupplementalFieldTypes)26) && (objSupp.FieldType != (SupplementalFieldTypes)17))
                        {
                            try
                            {
                                objSupp.Value = objReader.GetValue(objSupp.FieldName);
                                objSupp.Visible = true;
                            }
                            catch
                            {
                                // Don't throw exception in case of failure.
                            }
                        }
                }
                objReader.Close();

                //Handle Multi-Fields
                int recordId = this.KeyValue;
                foreach (SupplementalField objSupp in this)
                {
                    if ((objSupp.IsMultiValue || objSupp.IsUserLookup) && recordId != 0)
                        objSupp.Values.LoadSimpleList(String.Format("SELECT CODE_ID FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}", objSupp.FieldId, recordId));
                }

                //-----------------------
                //Start by Shivendu for supplemental grid
                recordId = this.KeyValue;
                foreach (SupplementalField objSupp in this)
                {
                    //RMA-29109
                    if (objSupp.FieldType == (SupplementalFieldTypes)26 || objSupp.FieldType == (SupplementalFieldTypes)17)
                    {

                        SQL = "SELECT * FROM GRID_SYS_PARMS";
                        //zmohammad MITS 33695 Start : Fix for special characters
                        using (DbReader objRdr = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL))
                        {
                            while (objRdr.Read())
                            {
                                objSupp.MinRows = objRdr["MIN_ROWS"].ToString();
                                objSupp.MaxRows = objRdr["MAX_ROWS"].ToString();

                            }
                        }
                        if (recordId != 0)
                        {

                            int colCount = 0;
                            string path = Path.Combine(this.Context.WebHostEnvironment.ContentRootPath, "App_Data", "Supp", "columns.xml");
                            XmlElement objXMLElem = null;
                            XmlElement objXMLTitleElement = null;
                            XmlElement objXMLCellElement = null;
                            XmlElement objXMLRowElement = null;
                            XmlNode objXMLFieldsNode = null;
                            XmlNode objXMLRowsNode = null;
                            XmlNode objXMLRowNode = null;
                            bool bRow = false;
                            bool flag = true;
                            objSupp.GridXML = new XmlDocument();
                            objSupp.GridXML.Load(path);
                            SQL = string.Concat("SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '"
                                , objSupp.FieldId
                                , "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC");
                            using (DbReader objRdr = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL))
                            {
                                while (objRdr.Read())
                                {
                                    colCount++;
                                    objXMLElem = objSupp.GridXML.CreateElement("field");
                                    //RMA-29109 Start
                                    if (objSupp.FieldType == (SupplementalFieldTypes)26)
                                    {
                                        objXMLElem.SetAttribute("noedit", "true");
                                    }
                                    //RMA-29109 End
                                    objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                    objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();

                                    objXMLElem.SetAttribute("width", Convert.ToString(objRdr["COL_HEADER"].ToString().Length * 8) + "px");

                                    objXMLElem.AppendChild(objXMLTitleElement);
                                    objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                    objXMLFieldsNode.AppendChild(objXMLElem);
                                }
                            }
                            //RMA-29109 Start
                            long lRowNoPrev = 0;
                            long lRow = 0;
                            long lColNo = 0;
                            if (objSupp.FieldType == (SupplementalFieldTypes)26)
                            {
                                SQL = "SELECT A.GRID_VALUE_ROW_ID, A.FIELD_ID, "
                                + " A.RECORD_ID, A.ROW_NUM, A.COL_NUM, "
                                + " A.CELL_VALUE FROM SUPP_GRID_VALUE A, "
                                + " SUPP_GRID_DICT B WHERE A.FIELD_ID = '"
                                + objSupp.FieldId + "' AND B.FIELD_ID = '"
                                + objSupp.FieldId + "' AND A.RECORD_ID = '"
                                + recordId + "' AND A.COL_NUM = B.COL_NO "
                                + " AND B.DELETED_FLAG<>-1 "
                                + " ORDER BY A.ROW_NUM DESC, A.COL_NUM";
                            }
                            else
                            {
                                SQL = "SELECT * FROM SUPP_GRID_VALUE  WHERE FIELD_ID = '"
                                    + objSupp.FieldId
                                    + "' AND RECORD_ID = '"
                                    + recordId
                                    + "' ORDER BY ROW_NUM,COL_NUM";
                            }//RMA-29109 End

                            using (DbReader objRdr = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL))
                            {
                                objXMLRowNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows/row");
                                objSupp.GridXML.SelectSingleNode("/grid/table/rows").RemoveChild(objXMLRowNode);
                                objSupp.Value = "";
                                lRowNoPrev = 0;
                                lColNo = 0;
                                objXMLRowElement = objSupp.GridXML.CreateElement("row");
                                while (flag)
                                {
                                    if (objRdr.Read())
                                    {
                                        lRow = Convert.ToInt64(objRdr["ROW_NUM"].ToString());
                                        if (lRowNoPrev != lRow)
                                        {
                                            for (int i = Convert.ToInt32(lColNo); i < colCount; i++)
                                            {
                                                objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                                objXMLCellElement.InnerText = "";
                                                objSupp.Value = string.Concat(objSupp.Value, "KNALB", "~");
                                                objXMLRowElement.AppendChild(objXMLCellElement);
                                                objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                                objXMLRowsNode.AppendChild(objXMLRowElement);
                                            }
                                            lColNo = 0;
                                            objXMLRowElement = objSupp.GridXML.CreateElement("row");
                                        }
                                        objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                        objXMLCellElement.InnerText = objRdr["CELL_VALUE"].ToString();
                                        if (objRdr["CELL_VALUE"].ToString() == "")
                                            objSupp.Value = objSupp.Value + "KNALB" + "~";
                                        else
                                            objSupp.Value = objSupp.Value + objRdr["CELL_VALUE"].ToString() + "~";

                                        objXMLRowElement.AppendChild(objXMLCellElement);
                                        objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                        objXMLRowsNode.AppendChild(objXMLRowElement);
                                        bRow = true;
                                    }
                                    else
                                    {
                                        for (int i = Convert.ToInt32(lColNo); i < colCount; i++)
                                        {

                                            objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                            objXMLCellElement.InnerText = "";
                                            objSupp.Value = string.Concat(objSupp.Value, "KNALB", "~");
                                            objXMLRowElement.AppendChild(objXMLCellElement);
                                            objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                            objXMLRowsNode.AppendChild(objXMLRowElement);
                                            bRow = true;

                                        }
                                        break;
                                    }
                                    lColNo++;
                                    lRowNoPrev = lRow;
                                }
                            }

                            if (!bRow)
                            {
                                objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                objXMLRowsNode.AppendChild(objXMLRowElement);

                            }
                            if (objSupp.Value != null && objSupp.Value.ToString() != "")
                                objSupp.Value = objSupp.Value.ToString()[0..^1];

                        }
                        else
                        {
                            string path = Path.Combine(this.Context.WebHostEnvironment.ContentRootPath, "App_Data", "Supp", "columns.xml");
                            XmlElement objXMLElem = null;
                            XmlNode objXMLFieldsNode = null;
                            XmlElement objXMLTitleElement = null;
                            objSupp.GridXML = new XmlDocument();
                            objSupp.GridXML.Load(path);
                            SQL = string.Concat("SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '"
                                , objSupp.FieldId
                                , "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC");
                            using DbReader objRdr = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                            while (objRdr.Read())
                            {
                                objXMLElem = objSupp.GridXML.CreateElement("field");
                                //RMA-29109 Start
                                if (objSupp.FieldType == (SupplementalFieldTypes)26)
                                {
                                    objXMLElem.SetAttribute("noedit", "true");
                                }
                                //RMA-29109 End
                                objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                                objXMLElem.SetAttribute("width", Convert.ToString(objRdr["COL_HEADER"].ToString().Length * 8) + "px");
                                objXMLElem.AppendChild(objXMLTitleElement);
                                objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                objXMLFieldsNode.AppendChild(objXMLElem);
                            }
                        }

                    }
                    else if (objSupp.FieldType == (SupplementalFieldTypes)25)
                    {
                        SQL = string.Concat("SELECT HTML_TEXT FROM SUPP_TEXT_VALUES WHERE FIELD_ID = '"
                               , objSupp.FieldId
                               , "' AND RECORD_ID = '" + recordId + "'");
                        using DbReader objRdr = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                        if (objRdr.Read())
                        {
                            objSupp.HTMLContents = Convert.ToString(objRdr["HTML_TEXT"]);
                        }
                    }
                }
                foreach (SupplementalField objSupp in this)
                {
                    if (objSupp.IsMultiValue && recordId != 0)
                    {
                        objSupp.Values.LoadSimpleList(String.Format("SELECT CODE_ID FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}", objSupp.FieldId, recordId));
                    }
                }

                this.DataChanged = false;
                (this as IDataModel).IsStale = false;

            }
            catch (Exception e)
            { throw new DataModelException(Globalization.GetString("ADMTable.Load.Exception", this.Context.ClientId), e); }
            finally
            {
                if (objReader != null)
                    objReader.Close();
            }
        }
        public void Delete()
        {
            string sWhere = "";

            if (!this.DefinitionLoaded)
                return;

            if ((this as IDataModel).IsStale)
                return;

            foreach (string key in m_SuppFields)
            {
                SupplementalField objSupp = (m_SuppFields[key] as SupplementalField);
                if (objSupp.IsKeyValue)
                {
                    if (sWhere != "")
                        sWhere = $"{sWhere} AND ";
                    sWhere = $"{sWhere} {objSupp.FieldName} = {objSupp.Value}";
                }
            }

            //Check for any Supp Fields defined
            if (sWhere == "")
                return;

            PerformDelete(sWhere);
        }

        private void PerformDelete(string sWhere)
        {
            bool isOurDbTrans = false;
            try
            {
                if (!this.BeforeDelete(this, new BeforeDeleteEventArgs()))
                {
                    throw new RMAppException("DataObject.Delete.Exception");
                }

                if (this.Context.DbTrans == null)
                {
                    this.Context.DbTrans = Context.DbConn.BeginTransaction();
                    isOurDbTrans = true;
                }

                int iSQLDeleteFLag = Convert.ToInt32(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, "SELECT COUNT(1) FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='" + this.TableName.ToUpper() + "' AND SYS_FIELD_NAME='DELETED_FLAG' AND FIELD_TYPE = 7 "));
                string SQL = "";
                if (iSQLDeleteFLag > 0)
                {
                    SQL = String.Format("UPDATE {0} SET DELETED_FLAG = -1 WHERE {1}", this.TableName, sWhere);
                }
                else
                {
                    SQL = String.Format("DELETE FROM {0} WHERE {1}", this.TableName, sWhere);
                }

                DbCommand cmd = this.Context.DbConn.CreateCommand();
                cmd.Transaction = Context.DbTrans;
                cmd.CommandText = SQL;
                cmd.ExecuteNonQuery();
                if (iSQLDeleteFLag <= 0) //added by Nitin goel, for admin tracking soft delete
                {
                    object[] arr = this.m_SuppFields.GetKeyArray();
                    int oldKey = this.KeyValue;
                    for (int i = 0; i < arr.Length; i++)
                    {
                        SupplementalField objSupp = (m_SuppFields[(string)arr[i]] as SupplementalField);
                        objSupp.Value = null;
                        if (objSupp.IsMultiValue || objSupp.IsUserLookup)
                        {
                            objSupp.Values.ClearAll();
                            SQL = String.Format("DELETE FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID = {1}", objSupp.FieldId, oldKey);
                            cmd.CommandText = SQL;
                            cmd.ExecuteNonQuery();//Shares cmd and Transaction as necessary.
                        }
                    }
                }

                if (isOurDbTrans)
                    Context.DbTrans.Commit();
            }
            catch (Exception e)
            {
                this.Context.DbTrans.Rollback();
                throw new DataModelException(Globalization.GetString("ADMTable.Delete.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (isOurDbTrans)
                {
                    this.Context.DbTrans = null;
                }
            }
        }

        public int Count() { return m_SuppFields.Count(); }
        public SupplementalField this[string sFieldName] { get { return (m_SuppFields[sFieldName] as SupplementalField); } }

        // Implemented for classes like Claimant where we have 
        // Claim_ROW_ID field which is not listed in supplemental table definition.
        internal void Add(SupplementalField objSupp) { m_SuppFields[objSupp.FieldName] = objSupp; }
        public bool IsAnyRequired
        {
            get
            {
                foreach (SupplementalField objSupp in this)
                    if (objSupp.Required && objSupp.Visible)
                        return true;
                return false;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() { return new SupplementalEnumerator(this, this.Context.ClientId); }

        #region IPersistence Members
        public event InitObjEventHandler InitObj;

        public event InitDataEventHandler InitData;
        public event Claims.DataModel.CalculateDataEventHandler CalculateData;

        public event Claims.DataModel.ValidateEventHandler ValidateData;

        public event Claims.DataModel.BeforeSaveEventHandler BeforeSave;

        public event Claims.DataModel.AfterSaveEventHandler AfterSave;

        // akaushik5 Added for RMA-9966 Starts
        public event BeforeDeleteEventHandler BeforeDelete;
        // akaushik5 Added for RMA-9966 Ends

        public bool IsNew
        {
            get { return (m_isNew || this.KeyValue == 0); }
        }

        override public bool DataChanged
        {
            get
            {
                foreach (string key in m_SuppFields)
                    if ((m_SuppFields[key] as SupplementalField).DataChanged)
                        return true;
                return false;
            }
            set
            {
                if (this.IsDataChangedFlagLocked())
                    return;
                foreach (string key in m_SuppFields)
                    (m_SuppFields[key] as SupplementalField).DataChanged = value;
            }
        }

        override public bool AnyDataChanged
        {
            get
            {
                return this.DataChanged;
            }
        }


#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public void Save()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string SQL = "";
            string sWhere = "";
            SupplementalField objSupp = null;
            bool isOurDbTrans = false;
            DbWriter objWriter = null;
            int recordId = 0;
            //added by Abhishek for Supplemental grid
            DbReader objReader = null;
            Dictionary<string, object> dictParams = null;
            DbCommand objCommand = null;
            try
            {

                // Check for Stale Data  
                // Means data is out of sync with parent object and the new data was never touched to be loaded.
                if ((this as IDataModel).IsStale)
                    return;

                //Check for data changed.
                if (!this.DataChanged)
                    return;

                if (this.Context.DbTrans == null)
                {
                    this.Context.ScriptWarningErrors.Clear();
                    this.Context.ScriptValidationErrors.Clear();
                }

                this.CalculateData(this, new CalculateDataEventArgs());
                if (!this.ValidateData(this, new ValidateEventArgs())) throw new RMAppException("DataObject.Save.ValidationFailure");
                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    if ((objSupp.IsKeyValue || objSupp.DataChanged) && objSupp.IsKeyValue && (objSupp.FieldName != "DELETED_FLAG"))
                    {
                        if (sWhere != "")
                            sWhere = $"{sWhere} AND ";
                        if ((int)objSupp.Value == 0)
                            objSupp.Value = Context.GetNextUID(this.TableName);
                        else
                            sWhere = $"{sWhere} {objSupp.FieldName}={objSupp.Value}";
                    }
                }

                this.BeforeSave(this, new BeforeSaveEventArgs());

                if (Context.DbTrans == null)
                {
                    Context.DbTrans = Context.DbConn.BeginTransaction();
                    isOurDbTrans = true;
                }

                objWriter = DbFactory.GetDbWriter(Context.DbConn);
                objWriter.Tables.Add(this.TableName);
                objWriter.Where.Add(sWhere);

                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    if (!objSupp.IsMultiValue && !objSupp.IsUserLookup && (objSupp.FieldType != SupplementalFieldTypes.SuppTypeGrid) && (objSupp.FieldType != SupplementalFieldTypes.SuppHistoryGrid))
                    {
                        objWriter.Fields.Add(objSupp.FieldName, objSupp.Value);
                    }
                }
                objWriter.Execute(Context.DbTrans);
                recordId = this.KeyValue;

                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    if ((objSupp.IsMultiValue || objSupp.IsUserLookup) && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = string.Format("DELETE FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}", objSupp.FieldId, recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                        SQL = string.Format(@"INSERT INTO SUPP_MULTI_VALUE (FIELD_ID,RECORD_ID,CODE_ID) 
							VALUES({0},{1},{2})", objSupp.FieldId, recordId, "{SIMPLELISTVALUE}");
                        objSupp.Values.SaveSimpleList(SQL);
                    }
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeGrid && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = string.Format("DELETE FROM SUPP_GRID_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}", objSupp.FieldId, recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                        if (objSupp.Value.ToString() != "")
                        {
                            int rowID = 0;
                            int colCount = 0;
                            long nextRowId = 0;
                            int counter = -1;
                            bool nextRow = true;
                            string[] gridValue = null;
                            ArrayList colNumber = new ArrayList();
                            gridValue = objSupp.Value.ToString().Split('~');
                            SQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + objSupp.FieldId + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                            objReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                            while (objReader.Read())
                            {
                                colNumber.Add(objReader["COL_NO"].ToString());
                                colCount++;
                            }


                            while (nextRow)
                            {
                                //zmohammad MITs 33695 start : Fix for special characters.
                                foreach (object item in colNumber)
                                {
                                    counter++;
                                    if (counter == gridValue.Length)
                                    {
                                        nextRow = false;
                                        break;
                                    }
                                    if (gridValue[counter] == "KNALB")
                                        gridValue[counter] = "";
                                    objWriter = DbFactory.GetDbWriter(Context.DbConn);
                                    objWriter.Tables.Add("SUPP_GRID_VALUE");

                                    nextRowId = Utilities.GetNextUID(Context.DbConn.ConnectionString, "SUPP_GRID_VALUE", this.Context.ClientId);
                                    objWriter.Fields.Add("GRID_VALUE_ROW_ID", nextRowId);
                                    objWriter.Fields.Add("FIELD_ID", objSupp.FieldId);
                                    objWriter.Fields.Add("RECORD_ID", recordId);
                                    objWriter.Fields.Add("ROW_NUM", rowID);
                                    objWriter.Fields.Add("COL_NUM", item.ToString());
                                    objWriter.Fields.Add("CELL_VALUE", gridValue[counter]);

                                    objWriter.Execute(Context.DbTrans);

                                }
                                rowID++;
                                //zmohammad MITs 33695 end
                            }


                        }

                    }
                    //End by Abhishek to save Supplemental grid values
                    //asharma326 JIRA# 6422 Starts  
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeHTML && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = String.Format("DELETE FROM SUPP_TEXT_VALUES WHERE FIELD_ID={0} AND RECORD_ID={1}"
                               , objSupp.FieldId
                               , recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                        if ((!String.IsNullOrEmpty(objSupp.HTMLContents)))
                        {
                            dictParams = new Dictionary<string, object>();
                            objCommand = Context.DbConn.CreateCommand();
                            SQL = String.Format(@"INSERT INTO SUPP_TEXT_VALUES (FIELD_ID,RECORD_ID,HTML_TEXT) VALUES({0},{1},{2})", "~FieldId~", "~recordId~", "~HTMLContents~");
                            dictParams.Add("FieldId", objSupp.FieldId);
                            dictParams.Add("recordId", recordId);
                            dictParams.Add("HTMLContents", objSupp.HTMLContents);
                            objCommand.CommandText = SQL;
                            objCommand.Transaction = Context.DbTrans;
                            DbFactory.ExecuteNonQuery(objCommand, dictParams);
                        }
                    }
                    //asharma326 JIRA# 6422 Ends
                    #region Saving Supplemental History Grid
                    //RMA-29109 Start
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid
                        && recordId != 0)
                    {
                        bool bUpdateHistory = false;
                        bool isNewRecord = true;
                        Hashtable record = new Hashtable();
                        int rowId = 0;
                        string col_Header = string.Empty;
                        string cell_value = string.Empty;
                        string col_num = string.Empty;
                        string suppValue = string.Empty;
                        DbCommand objCmd = null;
                        bool bIsSuccess = false;
                        objCmd = Context.DbConn.CreateCommand();

                        //insert the changed records for each row in hastable
                        record.Add("0", Context.RMUser.LoginName);
                        record.Add("1", DateTime.Now.ToString());

                        SQL = "SELECT A.COL_HEADER, A.COL_NO,B.CELL_VALUE ,  "
                          + " B.ROW_NUM FROM SUPP_GRID_DICT A LEFT JOIN  "
                          + " SUPP_GRID_VALUE B ON A.FIELD_ID = B.FIELD_ID "
                          + " AND A.COL_NO = B.COL_NUM AND B.RECORD_ID = '" + recordId
                          + "' WHERE A.FIELD_ID= '" + objSupp.FieldId
                          + "' AND A.DELETED_FLAG <> -1"
                          + " AND (B.ROW_NUM IS NULL OR B.ROW_NUM = (SELECT MAX(ROW_NUM) "
                          + " FROM  SUPP_GRID_VALUE WHERE RECORD_ID = '"
                          + recordId + "' AND FIELD_ID = '" + objSupp.FieldId + "'))";

                        objCmd.CommandText = SQL;
                        objCmd.Transaction = Context.DbTrans;
                        objReader = objCmd.ExecuteReader();

                        while (objReader.Read())//gives ALL columns of the top row
                        {
                            if (!objReader.IsDBNull("ROW_NUM"))
                            {
                                rowId = Conversion.CastToType<int>(objReader.GetValue("ROW_NUM").ToString(), out bIsSuccess);
                                isNewRecord = false;
                            }
                            if (!objReader.IsDBNull("COL_HEADER"))
                            {
                                col_Header = objReader.GetValue("COL_HEADER").ToString();
                            }
                            if (!objReader.IsDBNull("CELL_VALUE"))
                            {
                                cell_value = objReader.GetValue("CELL_VALUE").ToString();
                            }
                            if (!objReader.IsDBNull("COL_NO"))
                            {
                                col_num = objReader.GetValue("COL_NO").ToString();
                            }
                            if (col_num != "0" && col_num != "1")//these are default columns
                            {
                                suppValue = ContainsSupplementalField(col_Header).Trim();
                                if ((string.Compare(cell_value.Trim(),
                                    suppValue, false) != 0))
                                {
                                    //value has chanaged
                                    bUpdateHistory = true;
                                }
                                record.Add(col_num, suppValue);
                            }
                        }
                        objReader.Close();
                        rowId++;
                        if (isNewRecord)
                        {
                            rowId = 0;
                        }

                        if (bUpdateHistory)
                        {
                            long nextRowId = 0;
                            foreach (string colNum in record.Keys)
                            {
                                nextRowId = Utilities.GetNextUID(Context.DbConn.ConnectionString, "SUPP_GRID_VALUE", this.Context.ClientId);
                                string value = record[colNum].ToString().Replace("'", "''");
                                if (value.Length > 147)
                                {
                                    value = value.Substring(0, 147) + "...";
                                }
                                SQL = "INSERT INTO SUPP_GRID_VALUE (GRID_VALUE_ROW_ID,FIELD_ID,"
                                + " RECORD_ID,ROW_NUM,COL_NUM,CELL_VALUE) VALUES(" +
                                nextRowId + ",'" + objSupp.FieldId + "','" + recordId + "','"
                                + rowId + "','" + Convert.ToInt32(colNum) + "','"
                                + value + "')";

                                Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                            }
                            RefreshGrid();
                        }
                    }
                    //RMA-29109 Safeway:02/02/2008:paggarwal2: Added for Supplemental History Grid -- retrofit MITS 33133  - end
                    #endregion
                }

                if (isOurDbTrans)
                    Context.DbTrans.Commit();

                this.m_DataChanged = false;

                this.AfterSave(this, new AfterSaveEventArgs());

            }
            catch (Exception e)
            {
                if (this.Context.DbTrans != null)//null check added by Shivendu for MITS 19002
                {
                    this.Context.DbTrans.Rollback();
                }
                throw new DataModelException(Globalization.GetString("ADMTable.Save.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (isOurDbTrans)
                    this.Context.DbTrans = null;
                if (objReader != null)
                {
                    objReader.Close();
                }
            }
        }
        public bool Validate() { return this.ValidateData(this, new ValidateEventArgs()); }

        public void Refresh()
        {
            Load();
        }
        //RMA-29019 start
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void RefreshGrid()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            try
            {
                int recordId = this.KeyValue;

                foreach (string key in this.m_SuppFields)
                {
                    using SupplementalField objSupp = m_SuppFields[key] as SupplementalField;
                    if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                    {
                        string SQL = "SELECT * FROM GRID_SYS_PARMS";
                        DbCommand objCmd = Context.DbConn.CreateCommand();
                        objCmd.CommandText = SQL;
                        objCmd.Transaction = Context.DbTrans;
                        using (DbReader objRdr = objCmd.ExecuteReader())
                        {
                            while (objRdr.Read())
                            {
                                objSupp.MinRows = objRdr["MIN_ROWS"].ToString();
                                objSupp.MaxRows = objRdr["MAX_ROWS"].ToString();
                            }
                        }
                        if (recordId != 0)
                        {
                            int colCount = 0;
                            string path = Path.Combine(this.Context.WebHostEnvironment.ContentRootPath, "App_Data", "Supp", "columns.xml");
                            XmlElement objXMLElem = null;
                            XmlElement objXMLTitleElement = null;
                            XmlElement objXMLCellElement = null;
                            XmlElement objXMLRowElement = null;
                            XmlNode objXMLFieldsNode = null;
                            XmlNode objXMLRowsNode = null;
                            XmlNode objXMLRowNode = null;
                            bool bRow = false;
                            bool flag = true;
                            objSupp.GridXML = new XmlDocument();
                            objSupp.GridXML.Load(path);
                            SQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + objSupp.FieldId + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                            objCmd = Context.DbConn.CreateCommand();
                            objCmd.CommandText = SQL;
                            objCmd.Transaction = Context.DbTrans;
                            using (DbReader objRdr = objCmd.ExecuteReader())
                            {
                                while (objRdr.Read())
                                {
                                    colCount++;
                                    objXMLElem = objSupp.GridXML.CreateElement("field");
                                    if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)//Make SHG readonly
                                    {
                                        objXMLElem.SetAttribute("noedit", "true");
                                    }
                                    objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                    objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                                    objXMLElem.AppendChild(objXMLTitleElement);
                                    objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                    objXMLFieldsNode.AppendChild(objXMLElem);
                                }
                            }

                            long lRowNoPrev = 0;
                            long lRow = 0;
                            long lColNo = 0;
                            if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                            {
                                SQL = "SELECT MAX(ROW_NUM) ROW_NUM FROM "
                                + " SUPP_GRID_VALUE WHERE RECORD_ID = '" +
                                recordId + "' AND FIELD_ID = '" +
                                objSupp.FieldId + "'";
                                objCmd = Context.DbConn.CreateCommand();
                                objCmd.CommandText = SQL;
                                objCmd.Transaction = Context.DbTrans;
                                using (DbReader objRdr = objCmd.ExecuteReader())
                                {
                                    if (objRdr.Read() && !objRdr.IsDBNull("ROW_NUM"))
                                    {
                                        lRowNoPrev = Convert.ToInt32(
                                            objRdr.GetValue("ROW_NUM"));
                                    }
                                }
                                //This query will not show any records from SUPP_GRID_VALUE
                                //whose correspoding column in SUPP_GRID_DICT
                                // is marked as deleted
                                //This is requried since for SHG 
                                //on deleting a column we will not delete corresponding data from 
                                // SUPP_GRID_VALUE
                                SQL = "SELECT A.GRID_VALUE_ROW_ID, A.FIELD_ID, "
                                + " A.RECORD_ID, A.ROW_NUM, A.COL_NUM, "
                                + " A.CELL_VALUE FROM SUPP_GRID_VALUE A, "
                                + " SUPP_GRID_DICT B WHERE A.FIELD_ID = '"
                                + objSupp.FieldId + "' AND B.FIELD_ID = '"
                                + objSupp.FieldId + "' AND A.RECORD_ID = '"
                                + recordId + "' AND A.COL_NUM = B.COL_NO "
                                + " AND B.DELETED_FLAG<>-1 "
                                + " ORDER BY A.ROW_NUM DESC, A.COL_NUM";
                            }
                            else
                            {
                                SQL = "SELECT * FROM SUPP_GRID_VALUE  WHERE FIELD_ID = '"
                                    + objSupp.FieldId
                                    + "' AND RECORD_ID = '" + recordId + "'";
                            }

                            objCmd = Context.DbConn.CreateCommand();
                            objCmd.CommandText = SQL;
                            objCmd.Transaction = Context.DbTrans;
                            using (DbReader objRdr = objCmd.ExecuteReader())
                            {
                                objXMLRowNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows/row");
                                objSupp.GridXML.SelectSingleNode("/grid/table/rows").RemoveChild(objXMLRowNode);
                                objSupp.Value = "";
                                objXMLRowElement = objSupp.GridXML.CreateElement("row");
                                while (flag)
                                {
                                    if (objRdr.Read())
                                    {
                                        lRow = Convert.ToInt64(objRdr["ROW_NUM"].ToString());
                                        if (lRowNoPrev != lRow)
                                        {
                                            for (int i = Convert.ToInt32(lColNo); i < colCount; i++)
                                            {

                                                objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                                objXMLCellElement.InnerText = "";
                                                objSupp.Value = objSupp.Value + "KNALB" + "~";
                                                objXMLRowElement.AppendChild(objXMLCellElement);
                                                objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                                objXMLRowsNode.AppendChild(objXMLRowElement);
                                            }
                                            lColNo = 0;
                                            objXMLRowElement = objSupp.GridXML.CreateElement("row");
                                        }
                                        objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                        objXMLCellElement.InnerText = objRdr["CELL_VALUE"].ToString().Replace("'", "");
                                        objSupp.Value = objRdr["CELL_VALUE"].ToString() == "" ? objSupp.Value + "KNALB" + "~" : objSupp.Value + objRdr["CELL_VALUE"].ToString() + "~";
                                        objXMLRowElement.AppendChild(objXMLCellElement);
                                        objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                        objXMLRowsNode.AppendChild(objXMLRowElement);
                                        bRow = true;
                                    }
                                    else
                                    {
                                        for (int i = Convert.ToInt32(lColNo); i < colCount; i++)
                                        {

                                            objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                            objXMLCellElement.InnerText = "";
                                            objSupp.Value = objSupp.Value + "KNALB" + "~";
                                            objXMLRowElement.AppendChild(objXMLCellElement);
                                            objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                            objXMLRowsNode.AppendChild(objXMLRowElement);
                                            bRow = true;

                                        }
                                        break;
                                    }
                                    lColNo++;
                                    lRowNoPrev = lRow;
                                }
                            }
                            if (!bRow)
                            {
                                objXMLRowsNode = objSupp.GridXML.SelectSingleNode("/grid/table/rows");
                                objXMLRowsNode.AppendChild(objXMLRowElement);

                            }
                            if (objSupp.Value != null)
                            {
                                string strSupp = Conversion.ConvertObjToStr(objSupp.Value);
                                if (!string.IsNullOrEmpty(strSupp))
                                {
                                    objSupp.Value = strSupp[0..^1];
                                }
                            }
                        }
                        else
                        {
                            string path = Path.Combine(this.Context.WebHostEnvironment.ContentRootPath, "App_Data", "Supp", "columns.xml");
                            XmlElement objXMLElem = null;
                            XmlNode objXMLFieldsNode = null;
                            XmlElement objXMLTitleElement = null;
                            objSupp.GridXML = new XmlDocument();
                            objSupp.GridXML.Load(path);
                            SQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '" + objSupp.FieldId + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";

                            objCmd = Context.DbConn.CreateCommand();
                            objCmd.CommandText = SQL;
                            objCmd.Transaction = Context.DbTrans;
                            using DbReader objRdr = objCmd.ExecuteReader();
                            while (objRdr.Read())
                            {
                                objXMLElem = objSupp.GridXML.CreateElement("field");
                                if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                                {
                                    objXMLElem.SetAttribute("noedit", "true");
                                }
                                objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                                objXMLElem.AppendChild(objXMLTitleElement);
                                objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                objXMLFieldsNode.AppendChild(objXMLElem);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                this.Context.DbTrans.Rollback();
                throw new DataModelException(Globalization.GetString("Supplementals.Save.Exception"), e);
            }
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private string ContainsSupplementalField(string supplementalField)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string returnValue = string.Empty;
            LocalCache objCache = new LocalCache(Context.DbConn.ConnectionString, this.Context.ClientId, Context.Configuration, Context.ConnectionStrings);
            try
            {
                foreach (string key in m_SuppFields)
                {
                    if (string.Compare(((SupplementalField)m_SuppFields[key]).Caption,
                        supplementalField, false) == 0)
                    {
                        SupplementalField objSupp = m_SuppFields[key] as SupplementalField;
                        if (objSupp.IsMultiValue)
                        {
                            if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeMultiState)
                            {
                                string name = string.Empty;
                                string abbreviation = string.Empty;
                                foreach (object val in objSupp.Values)
                                {
                                    objCache.GetStateInfo(
                                        Convert.ToInt32(((DictionaryEntry)val).Value),
                                        ref abbreviation,
                                        ref name
                                        );
                                    returnValue = $"{returnValue}{name}";
                                    if (!string.IsNullOrEmpty(returnValue.Trim()))
                                    {
                                        returnValue = $"{returnValue};";
                                    }
                                }
                            }
                            else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeMultiCode)
                            {
                                foreach (object val in objSupp.Values)
                                {
                                    returnValue = $"{returnValue}{objCache.GetCodeDesc(Convert.ToInt32(((DictionaryEntry)val).Value))}";
                                    if (!string.IsNullOrEmpty(returnValue))
                                    {
                                        returnValue = $"{returnValue}{";"}";
                                    }
                                }
                            }
                            else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeMultiEntity)
                            {
                                string firstName = string.Empty;
                                string lastName = string.Empty;
                                foreach (object val in objSupp.Values)
                                {
                                    objCache.GetEntityInfo(
                                        Convert.ToInt64(((DictionaryEntry)val).Value),
                                        ref firstName,
                                        ref lastName);
                                    returnValue = $"{returnValue}{lastName} {firstName}";
                                    if (!string.IsNullOrEmpty(returnValue))
                                    {
                                        returnValue = $"{returnValue};";
                                    }
                                }
                            }
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeMemo)
                        {
                            string[] split = null;
                            if (objSupp != null && objSupp.Value != null)
                            {
                                split = Conversion.ConvertObjToStr(objSupp.Value).Split('\n');
                                for (int strLength = 0; strLength < split.Length - 1; strLength++)
                                {
                                    returnValue = $"{returnValue}{split[strLength]}";
                                    if (!string.IsNullOrEmpty(returnValue.Trim()))
                                    {
                                        returnValue = $"{returnValue};";
                                    }
                                }
                            }
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeCode)
                        {
                            returnValue = objCache.GetCodeDesc(
                                Convert.ToInt32(objSupp.Value)).ToString();
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeEntity)
                        {
                            string firstName = string.Empty;
                            string lastName = string.Empty;
                            objCache.GetEntityInfo(
                                    Convert.ToInt64(objSupp.Value),
                                    ref firstName,
                                    ref lastName);
                            returnValue = lastName + " " + firstName;
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeState)
                        {
                            string name = string.Empty;
                            string abbreviation = string.Empty;
                            objCache.GetStateInfo(
                                Convert.ToInt32(objSupp.Value),
                                ref abbreviation,
                                ref name);
                            returnValue = name;
                        }
                        //Safeway: paggarwal2:07/16/2008: Fix for MITS 12887 - start
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeDate)
                        {
                            if (objSupp.Value != null)
                            {
                                string year = string.Empty;
                                string month = string.Empty;
                                string date = string.Empty;
                                if (objSupp.Value.ToString().Length >= 8)
                                {
                                    year = objSupp.Value.ToString().Substring(0, 4);
                                    month = objSupp.Value.ToString().Substring(4, 2);
                                    date = objSupp.Value.ToString().Substring(6, 2);
                                    returnValue = month + "/" + date + "/" + year;
                                }
                            }
                        }
                        //Safeway: paggarwal2:07/16/2008: Fix for MITS 12887 - end
                        else
                        {
                            if (objSupp.Value != null)
                            {
                                returnValue = objSupp.Value.ToString();
                            }
                        }
                        returnValue = returnValue?.Replace(',', ' ');
                    }
                }
            }
            catch (Exception e)
            {
                this.Context.DbTrans.Rollback();
                throw new DataModelException(Globalization.GetString("Supplementals.Save.Exception"), e);
            }
            finally
            {
                if (objCache != null)
                    objCache.Dispose();
            }
            return returnValue;
        }
        // End RMA-29109
        #endregion
        #region INavigation Members
        public virtual void MoveFirst() { MoveAndLoad(MOVE_FIRST); }
        public virtual void MoveLast() { MoveAndLoad(MOVE_LAST); }
        public virtual void MoveNext() { MoveAndLoad(MOVE_NEXT); }
        public virtual void MovePrevious() { MoveAndLoad(MOVE_PREVIOUS); }
        public virtual void MoveTo(params int[] keyValue)
        {
            Clear();
            this.KeyValue = keyValue[0];
            Load();
        }
        protected void MoveAndLoad(int moveDirection)
        {
            DbReader rdr = null;
            string sSQL = "";
            int lNewID = 0;
            int keyValue = this.KeyValue;
            string keyName = this.KeyName;

            try
            {
                switch (moveDirection)
                {
                    case MOVE_FIRST:
                        sSQL = string.Format("SELECT MIN({0}) FROM {1} WHERE {2}>0", keyName, this.m_TableName, keyName);
                        break;
                    case MOVE_LAST:
                        sSQL = string.Format("SELECT MAX({0}) FROM {1}", KeyName, this.m_TableName);
                        break;
                    case MOVE_NEXT:
                        sSQL = string.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", keyName, this.m_TableName, keyName, keyValue);
                        break;
                    case MOVE_PREVIOUS:
                        if (keyValue == 0)
                            sSQL = string.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", keyName, this.m_TableName, keyName, keyValue);
                        else
                            sSQL = string.Format("SELECT MAX({0}) FROM {1} WHERE {2}<{3}", keyName, this.m_TableName, keyName, keyValue);
                        break;
                }

                //Apply Filter Clause
                if (m_sFilterClause != "")
                    if (sSQL.IndexOf(" WHERE ") > -1)
                        sSQL += " AND (" + m_sFilterClause + ")";
                    else
                        sSQL += " WHERE " + m_sFilterClause;

                ///Fetch the RowId
                rdr = Context.DbConnLookup.ExecuteReader(sSQL);
                if (rdr.Read())
                    lNewID = rdr.GetInt(0);
                rdr.Close();
                rdr = null;

                //Only if New Unique ID is not 0 and New Unique ID different than old one
                if (lNewID != 0 && lNewID != keyValue)
                {
                    this.Clear();
                    this.KeyValue = lNewID;
                    Load();
                }
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("ADMTable.MoveAndLoad.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (rdr != null)
                    rdr.Close();
            }
        }
        string INavigation.Filter
        {
            get { return this.m_sFilterClause; }
            set
            {
                if (!base.Locked)
                    m_sFilterClause = value;
            }
        }
        #endregion
        public string Dump()
        {
            string s = string.Empty;
            string sIndent = this.GetNestedDump();

            foreach (SupplementalField objSupp in this)
            {
                if (objSupp.IsMultiValue || objSupp.IsUserLookup)
                {
                    s = $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})=\n";
                    foreach (DictionaryEntry o in objSupp.Values)
                    {
                        s = o.Value is null ? $"{s}null\n" : $"{s}{o.Value}\n";
                    }
                }
                else
                {
                    s = objSupp.Value is null ? $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})=null\n" : $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})={objSupp.Value}\n";
                }
            }

            return s;
        }

        private string GetNestedDump()
        {
            StringBuilder sIndent = new StringBuilder();
            for (int i = 1; i < DataObject.NestedDumpLevel; i++)
            {
                sIndent.Append("\t");
            }

            return sIndent.ToString();
        }

        public XmlDocument ViewXml
        {
            get
            {
                try
                {

                    XmlDocument objXML = new XmlDocument();
                    XmlElement objXMLRoot;
                    XmlElement objXMLElem;
                    StringBuilder s = null;

                    //We can cache this information...
                    if (m_ViewXml != "")
                    {
                        objXML.LoadXml(m_ViewXml);
                        return objXML;
                    }

                    // Start by creating XML definition
                    //	<group name="generalinfo" title="General Information">

                    objXMLRoot = objXML.CreateElement("group");
                    objXMLElem = objXMLRoot;
                    objXMLElem.SetAttribute("name", "admgroup");
                    objXMLElem.SetAttribute("title", this.TableUserName);
                    //TR#1671-Pankaj:Default first tab as selected.
                    objXMLElem.SetAttribute("selected", "1");
                    objXML.AppendChild(objXMLRoot);

                    // Loop through all fields and create XML definition
                    int i = 0;
                    int max = 1000;
                    s = new StringBuilder();
                    foreach (SupplementalField objField in this)
                    {
                        if (i == max)
                            break;
                        i++;
                        s.Append("<displaycolumn>");
                        s.Append(objField.ViewXML.OuterXml.Replace("*/Supplementals", "ADMTable"));
                        s.Append("</displaycolumn>");
                    }

                    objXMLRoot.InnerXml = s.ToString();

                    m_ViewXml = objXML.OuterXml;
                    return objXML;
                }
                catch
                {
                    // Don't throw exception in case of failure.
                }
                return new XmlDocument();
            }
        }
        public bool PopulateObject(XmlDocument propertyStore)
        {
            return PopulateObject(propertyStore, this.GetType().Name, false);
        }
        public bool PopulateObject(XmlDocument propertyStore, bool bKeepCurrentData)
        {
            return PopulateObject(propertyStore, this.GetType().Name, bKeepCurrentData);
        }
        internal bool PopulateObject(XmlDocument propertyStore, string rootTagName)
        {
            return PopulateObject(propertyStore, rootTagName, false);

        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        internal bool PopulateObject(XmlDocument propertyStore, string rootTagName, bool bKeepCurrentData)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bNodeRemoved = false;
            XmlReader xmlValidator = null;

            XmlElement elt;
            //1.) Determine if propertyStore is valid for the current object type.
            //a.)Root Tag matches class name?
            if (propertyStore.DocumentElement.Name == rootTagName)
                elt = propertyStore.DocumentElement;
            else
                elt = propertyStore.SelectSingleNode(String.Format("/Instance/{0}", rootTagName)) as XmlElement;

            if (elt == null)
                throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.RootElementMismatch", this.Context.ClientId), propertyStore.DocumentElement.Name, rootTagName));
            if (elt.HasAttribute("tablename") && elt.GetAttribute("tablename") != "" && elt.GetAttribute("tablename") != this.TableName)
                throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.SuppTableMismatch", this.Context.ClientId), elt.GetAttribute("tablename"), this.TableName));

            //b.) Document Validates?
            try
            {
                if (propertyStore.DocumentElement.Name == "Instance") //Then this is the first time we're seeing this document, (Worth doing the validation) 
                {
                    XmlUtilityFunctions.ExtractInstanceInfo(ref propertyStore, rootTagName);
                }
            }
            catch (Exception e)
            {
                throw new XmlOperationException(String.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.SchemaValidationException", this.Context.ClientId), rootTagName), e);
            }
            finally
            {
                if (xmlValidator != null)
                    xmlValidator.Close();
                if (SerializationContext.RWLock.IsReaderLockHeld)
                    SerializationContext.RWLock.ReleaseReaderLock();
            }

            //2.) If propertyStore represents an existing object then Navigate this object to the existing record.
            // NinetyNine percent of the time we will already be on the proper record but this won't hurt...
            try { elt = propertyStore.DocumentElement.SelectSingleNode(this.KeyName) as XmlElement; }
            catch (Exception e)
            {
                throw new XmlOperationException(String.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.KeyFieldNameMissing", this.Context.ClientId), rootTagName + "." + this.KeyName), e);
            }

            bool bAddingNew = elt.InnerText == "0" && KeyValue == 0;

            if (!bAddingNew && !bKeepCurrentData)//Optional 1:1 record added on the fly...
                try { this.MoveTo(Int32.Parse(elt.InnerText)); }//Test if record is in DB - if not, treat as new.
                catch (RecordNotFoundException) { 
                    (this as IDataModel).IsStale = false; this.DataChanged = false; }

            foreach (XmlElement item in propertyStore.SelectNodes(String.Format("/{0}/*", rootTagName)))
            {
                string sCodeId = "";
                string sProp = XmlConvert.DecodeName(item.LocalName);
                SupplementalField oProp = this.m_SuppFields[sProp] as SupplementalField;
                if (oProp == null && bNodeRemoved)
                {
                    bNodeRemoved = false;
                    continue;
                }
                System.Diagnostics.Trace.WriteLine("Populating Supplemental Scalar: " + sProp);

                if (oProp is object)
                {
                    if (oProp.IsMultiValue || oProp.IsUserLookup)
                    {
                        DataSimpleList lst = oProp.Values;
                        sCodeId = item.Attributes["codeid"].Value.ToString();
                        if (lst != null && sCodeId != "" && sCodeId != "0" && lst.ToString() != sCodeId) //It's a DataSimpleList
                        {
                            lst.ClearAll();
                            foreach (string sSingleCodeId in sCodeId.Split(' '))
                            {
                                lst.Add(Conversion.IsNumeric(sSingleCodeId) ? Int32.Parse(sSingleCodeId) : 0);
                            }
                        }
                        //bgupta22 MITS 36263 start
                        else if (String.IsNullOrEmpty(sCodeId) && String.Compare(sCodeId, "0") != 0)
                        {
                            lst?.ClearAll();
                        }
                        //bgupta22 MITS 36263 end
                    }
                    else if (item.HasAttribute("codeid"))
                        oProp.Value = Conversion.ConvertStrToInteger(item.Attributes["codeid"].Value);
                    //asharma326 JIRA# 6422 Starts 
                    else if (oProp.IsHTMLValue)
                    {
                        oProp.Value = item.InnerText;
                        oProp.HTMLContents = propertyStore.SelectSingleNode(rootTagName + "//" + item.LocalName + "_HTMLComments").InnerText;
                        bNodeRemoved = true;
                    }
                    else
                    {
                        oProp.Value = item.InnerText;
                    }
                }
            }

            return true;
        }

        public SupplementalField ReturnSuppField(string sFieldName)
        {
            if (this.m_SuppFields[sFieldName] != null)
            {
                return this.m_SuppFields[sFieldName] as SupplementalField;
            }
            else
            {
                return null;
            }

        }
        public string SerializeObject()
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = new XmlDocument()
            };
            objContext.RequestDom.LoadXml(String.Format("<{0} />", this.GetType().Name));
            //Start by Shivendu for R5
            objContext.ElementTag = this.GetType().Name;
            objContext.RequestXPath = String.Format("/{0}", objContext.ElementTag);
            //End by Shivendu for R5
            return SerializeObject(objContext);
        }
        public string SerializeObject(XmlDocument dom)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = dom,
                ElementTag = this.GetType().Name
            };
            objContext.RequestXPath = string.Format("/{0}", objContext.ElementTag);
            //End by Shivendu for R5
            return SerializeObject(objContext);
        }
        public string SerializeObject(string sTag, XmlDocument dom)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = dom,
                ElementTag = sTag
            };
            return SerializeObject(objContext);
        }
        internal string SerializeObject(SerializationContext objContext)
        {
            string s = "";
            bool bEntryCall = false;

            if (objContext.ElementTag == null || objContext.ElementTag == "")
            {
                objContext.ElementTag = this.GetType().Name;
                if (objContext.RequestXPath == null || objContext.RequestXPath == "") //Initialize XPath iff this is the entry point
                {
                    objContext.RequestXPath = objContext.ElementTag;
                    bEntryCall = true;
                }
            }

            foreach (SupplementalField o in this)
            {
                s = $"{s}{o.SerializeObject()}";
            }
            s = String.Format("<{0} RECORD_ID=\"{2}\">{1}</{0}>", objContext.ElementTag, s, this.KeyValue);

            if (bEntryCall)     //"Pre Processing" occurs only if this is the entry point for a Serialization Request
            {
                return String.Format(@"
					<Instance  
						xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" 
						xsi:noNamespaceSchemaLocation=""schema-1.xsd" + @""">
						{0}</Instance>", s);
            }
            else
                return s;

        }

        class SupplementalEnumerator : IEnumerator
        {
            int m_iPos = -1;
            readonly AdmTable m_parent = null;
            readonly object[] keys = null;

            //BSB Hacked to ensure that enumerating supp fields 
            // are returned in Ascending order by SeqNum.
            internal SupplementalEnumerator(AdmTable parent, int iClientId = 0)
            {
                try
                {
                    int i = 0;
                    m_parent = parent;

                    SupplementalField[] suppFields = new SupplementalField[m_parent.m_SuppFields.Count()];
                    keys = new object[m_parent.m_SuppFields.Count()];

                    foreach (string sKey in m_parent.m_SuppFields)
                        suppFields[i++] = m_parent.m_SuppFields[sKey] as SupplementalField;
                    Array.Sort(suppFields);

                    for (int j = 0; j < i; j++)
                        keys[j] = suppFields[j].FieldName;

                }
                catch (Exception e)
                { throw new DataModelException(Globalization.GetString("SupplementalIterator.Exception", iClientId), e); }
            }
            #region IEnumerator Members

            public void Reset()
            {
                m_iPos = -1;
            }

            public object Current
            {
                get
                {
                    if (m_iPos < 0 || m_iPos >= m_parent.m_SuppFields.Count())
                        return null;
                    return m_parent.m_SuppFields[(string)keys[m_iPos]];
                }
            }

            public bool MoveNext()
            {
                m_iPos++;

                if (m_iPos < 0 || m_iPos >= m_parent.m_SuppFields.Count())
                    return false;
                else
                    return true;
            }

            #endregion

        }
    }
}



