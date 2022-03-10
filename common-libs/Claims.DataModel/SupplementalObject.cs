using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Scripting;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Xml;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Supplementals.IDataModel,
    /// </summary>
    public class SupplementalObject : DataRoot, IPersistence, IEnumerable
    {
        private string m_ViewXml = "";
        private bool m_isNew = true;
        private string m_TableName = "";
        private bool m_DefinitionLoaded = false;
        private bool m_UsesAssociation = false;
        private DataChildList m_SuppFields = new DataChildList();
        private SupplementalField m_KeyField = null;

        //Added by Nitin for Supplemental performance issue.
        private int m_CurrentLOB = 0;
        //R7 Perf Imp
        private bool bScriptEnabled = false;
        /// <summary>
        /// Raise an event to call custom script Init function
        /// MITS 12028
        /// </summary>
        override public void InitializeScriptData()
        {
            this.InitData(this, new InitDataEventArgs());
        }

        //DEFAULT EVENT HANDLERS  (customize above to spawn scripts if desired....)
        private void InitObjDefaultHandler(object sender, InitObjEventArgs e)
        {
            Context.RunDataModelScript(ScriptTypes.SCRIPTID_INITIALIZE, sender);
        }
        private void InitDataDefaultHandler(object sender, InitDataEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag != 0)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_INITIALIZE, sender);
            }
        }
        private bool CalculateDataDefaultHandler(object sender, CalculateDataEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 2)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_CALCULATE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool ValidateDefaultHandler(object sender, ValidateEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 3)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_VALIDATE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool BeforeSaveDefaultHandler(object sender, BeforeSaveEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 4)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_BEFORESAVE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private void AfterSaveDefaultHandler(object sender, AfterSaveEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 5)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_AFTERSAVE, sender);
            }
        }

        internal SupplementalObject(bool isLocked, Context context) : base(isLocked, context) { Initialize(); }
        private void Initialize()
        {
            bScriptEnabled = Context.LocalCache.IsScriptEditorEnabled();
            if (bScriptEnabled)
            {
                this.InitObj += new InitObjEventHandler(InitObjDefaultHandler);
                this.InitData += new InitDataEventHandler(InitDataDefaultHandler);
                this.CalculateData += new CalculateDataEventHandler(CalculateDataDefaultHandler);
                this.ValidateData += new ValidateEventHandler(ValidateDefaultHandler);
                this.BeforeSave += new BeforeSaveEventHandler(BeforeSaveDefaultHandler);
                this.AfterSave += new AfterSaveEventHandler(AfterSaveDefaultHandler);
            }
        }

        internal SupplementalField KeyField
        {
            get
            {
                return GetKeyField();
            }
        }

        private SupplementalField GetKeyField()
        {
            try
            {
                if (m_KeyField == null)
                    foreach (string key in m_SuppFields)
                        if ((m_SuppFields[key] as SupplementalField).FieldType == SupplementalFieldTypes.SuppTypePrimaryKey)
                        {
                            m_KeyField = (m_SuppFields[key] as SupplementalField);
                            //the user interface allows for multiple primary keys, mits 10085 filed.
                            //for now the possibility is ignored and the 1st primary key is returned
                            break;
                        }

                if (m_KeyField != null)
                    return m_KeyField;
            }
            catch (Exception e) { throw new DataModelException(Globalization.GetString("Supplementals.KeyField.Get.Exception", this.Context.ClientId), e); }
            throw new DataModelException(Globalization.GetString("Supplementals.KeyField.Get.Exception.NoPrimaryKeyFieldFound", this.Context.ClientId));
        }

        internal int KeyValue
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
                        if ((m_SuppFields[key] as SupplementalField).FieldType == SupplementalFieldTypes.SuppTypePrimaryKey)
                            (m_SuppFields[key] as SupplementalField).Value = value;
                }
                catch (Exception e) { throw new DataModelException(Globalization.GetString("Supplementals.KeyValue.Set.Exception", this.Context.ClientId), e); }

            }

        }

        private int GetKeyValue()
        {
            try
            {
                return (int)KeyField.Value;
            }
            catch (Exception e) { throw new DataModelException(Globalization.GetString("Supplementals.KeyValue.Get.Exception", this.Context.ClientId), e); }
            throw new DataModelException(Globalization.GetString("Supplementals.KeyValue.Get.Exception.NoPrimaryKeyFieldFound", this.Context.ClientId));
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

        public IEnumerator GetEnumerator() { return m_SuppFields.Keys.GetEnumerator(); }

        public bool PowerViewUpgrade { get; set; } = false;

        public string LOBForPowerView
        {
            get
            {
                return m_CurrentLOB.ToString();
            }
            set
            {
                if (value.ToLower() == "claimgc")
                {
                    m_CurrentLOB = 241;
                }
                else if (value.ToLower() == "claimwc")
                {
                    m_CurrentLOB = 243;
                }
                else if (value.ToLower() == "claimva")
                {
                    m_CurrentLOB = 242;
                }
                else if (value.ToLower() == "claimdi")
                {
                    m_CurrentLOB = 844;
                }
                //Sumit - MITS#18230- 10/28/2009 :Start
                //Added for Property Claim (PC)
                else if (value.ToLower() == "claimpc")
                {
                    m_CurrentLOB = 845;
                }
                //Sumit - MITS#18230- 10/28/2009 :End
                else if (value.ToLower() == "claimhc")
                {
                    m_CurrentLOB = 847;
                }
                else
                {
                    m_CurrentLOB = 0;
                }
            }
        }

        //BSB Performance Hack - Fix the horrible repeating queries for table\field\association info.
        //Note: The context block is unloaded between Page Requests leaving the static collection's
        // suppfield objects "impotent" w/o access to a valid Context.  Must duplicate the object's 
        // values within a new instance with the current Context...(See LoadTableDefinition for details.)
        static private Hashtable m_TableDefinitions = new Hashtable(10);
        private static readonly ReaderWriterLock m_TableDefinitionsLock = new ReaderWriterLock();

        //BSB 11.28.2006 Address customer complaint that new supp fields are not picked up until
        // system is reset.  Add this method here and allow callers to clear out the 
        // static cache - this will cause new supp fields to be added\removed from the table 
        // definition w/o process reset.
        static public void ClearTableDefinitionCache()
        {
            m_TableDefinitionsLock.AcquireWriterLock(-1);
            try { m_TableDefinitions = new Hashtable(10); }
            finally { m_TableDefinitionsLock.ReleaseWriterLock(); }
        }
        private sealed class TableDefinition
        {
            public DataChildList SuppFields { get; set; } = new DataChildList();
            public bool UsesAssociation = false;
        }

        public bool DefinitionLoaded { get { return m_DefinitionLoaded; } }
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void LoadTableDefinition()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            m_isNew = true;
            string SQL = "";
            string groupAssocQuery = string.Empty;
            string userLookupQuery = string.Empty;
            SupplementalField objSupp = null;
            TableDefinition objTable = null;
            DbReader objReader = null;
            DataSet dSet = null;
            DataSet dSetUserLookup = null;
            DataRow[] dRowCollection = null;
            Claim objClaim = null;
            m_KeyField = null;

            try
            {
                string sKey = string.Concat(this.Context.DbConnLookup.ConnectionString
                    , this.TableName);
                //smishra25:perf Imp,caching table definitions of claim supp
                if (string.Compare(this.TableName, "CLAIM_SUPP") == 0)
                {
                    if (this.m_Parent != null)
                    {
                        objClaim = this.m_Parent as Claim;
                        if (objClaim != null)
                        {
                            this.m_CurrentLOB = objClaim.LineOfBusCode;
                        }
                    }
                    sKey = string.Concat(sKey, this.m_CurrentLOB.ToString());
                }

                m_TableDefinitionsLock.AcquireReaderLock(-1);
                try
                {
                    if (m_TableDefinitions.Contains(sKey))
                        objTable = m_TableDefinitions[sKey] as TableDefinition;
                }
                finally { m_TableDefinitionsLock.ReleaseReaderLock(); }

                if (objTable != null)
                {
                    m_SuppFields = new DataChildList();
                    foreach (string sSuppFieldName in objTable.SuppFields)
                    {
                        objSupp = Context.Factory.GetDataModelObject("SupplementalField", true) as SupplementalField;
                        m_SuppFields[sSuppFieldName] = (objTable.SuppFields[sSuppFieldName] as SupplementalField).CopyTo(objSupp);
                    }
                    m_UsesAssociation = objTable.UsesAssociation;
                    m_DefinitionLoaded = true;
                    m_ViewXml = "";
                    //rsolanki2: avoid script procesiing when LoadTableDefinition is called from PowerviewUpgrade tool
                    //R7 Perf Imp
                    //if (!this.m_PowerViewUpgrade)
                    if (!this.PowerViewUpgrade && bScriptEnabled)
                    {
                        InitObj(this, new InitObjEventArgs());
                    }
                    return;
                }

                m_SuppFields = new DataChildList();
                m_UsesAssociation = false;

                if (this.TableName == "CLAIM_SUPP")
                {
                    switch (this.m_CurrentLOB)
                    {
                        case 241:  //for GC
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_GC_FLAG=0  ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_GC_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        case 243:  //for WC
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_WC_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_WC_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        case 242:  //for VA
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_VA_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_VA_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        case 844:  //for NOC
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_NO_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_NO_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        //Start:Neha Suresh Jain, 04/21/2010, for PC Claims                        
                        case 845: //for PC 
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_PC_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_PC_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        //End:Neha Suresh Jain
                        case 847: // for HC
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_HC_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND HIDE_LOB_HC_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                        default:
                            SQL = "SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 ORDER BY SEQ_NUM";
                            groupAssocQuery = "SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='CLAIM_SUPP' AND DELETE_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))";
                            break;
                    }
                }
                else
                {
                    SQL = String.Format("SELECT * FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='{0}' AND DELETE_FLAG=0 ORDER BY SEQ_NUM"
                        , this.TableName);
                    groupAssocQuery = string.Concat("SELECT ASSOC_CODE_ID,FIELD_ID FROM SUPP_ASSOC WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='"
                        , this.TableName
                        , "' AND DELETE_FLAG=0 AND (GRP_ASSOC_FLAG=1 OR GRP_ASSOC_FLAG=-1))");
                }
                userLookupQuery = String.Concat("SELECT USER_GROUP_IND,FIELD_ID FROM SUPP_USERGROUP_DICT WHERE FIELD_ID IN (SELECT FIELD_ID FROM  SUPP_DICTIONARY WHERE SUPP_TABLE_NAME='"
                        , this.TableName
                        , "' AND DELETE_FLAG=0)");

                dSet = DbFactory.GetDataSet(this.Context.DbConn.ConnectionString, groupAssocQuery, Context.ClientId);
                dSetUserLookup = DbFactory.GetDataSet(this.Context.DbConn.ConnectionString, userLookupQuery, Context.ClientId);
                objReader = Context.DbConnLookup.ExecuteReader(SQL);
                while (objReader.Read())
                {
                    objSupp = Context.Factory.GetDataModelObject("SupplementalField", true) as SupplementalField;

                    //Load Field Description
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
                    objSupp.IsHtmlConfigurable = ((int)objReader.GetInt16("HTMLTXTCNFG") != 0); //prop fill for HTML flag asharma326 JIRA 6422
                    objSupp.WebLinkId = objReader.GetInt("WEB_LINK_ID");//WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
                    objSupp.IsSearchable = ((int)objReader.GetInt16("IS_SEARCHABLE") != 0);
                    //sharishkumar Jira 6415
                    objSupp.Multiselect = objReader.GetInt16("MULTISELECT");

                    if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeUserLookup && dSetUserLookup.Tables[0].Select("FIELD_ID = '" + objSupp.FieldId + "'") != null && dSetUserLookup.Tables[0].Select("FIELD_ID = '" + objSupp.FieldId + "'").Length > 0)
                    {
                        objSupp.UserGroups = Conversion.ConvertObjToInt(dSetUserLookup.Tables[0].Select("FIELD_ID = '" + objSupp.FieldId + "'")[0]["USER_GROUP_IND"], Context.ClientId);
                    }

                    //sharishkumar Jira 6415 ends
                    //psetia2 JIRA 19729-admin tracking start
                    objSupp.AdminTableId = objReader.GetInt32("ADMIN_TRACK_TABLE_NAME");
                    if (objSupp.AdminTableId > 0)
                    {
                        objSupp.AdminTrackTableName = DbFactory.ExecuteAsType<string>(this.Context.DbConnLookup.ConnectionString, string.Format("SELECT SYSTEM_TABLE_NAME FROM GLOSSARY WHERE TABLE_ID = {0}", objSupp.AdminTableId));
                    }
                    objSupp.AdminTrackDisplayFld = objReader.GetString("ADMIN_TRACK_DISPLAY_FLD");
                    //psetia2 JIRA 19729-admin tracking end
                    //by Nitin, checking if GroupAssociation is LOB , then making GrpAssoc flag to false
                    if (objReader.GetValue("ASSOC_FIELD") != null)
                    {
                        if (objReader.GetValue("ASSOC_FIELD").ToString() == "CLAIM.LINE_OF_BUS_CODE" && this.TableName == "CLAIM_SUPP")
                        {
                            objSupp.SetGrpAssocFlag(false);
                            objSupp.AssocField = string.Empty;
                        }
                        else
                        {
                            objSupp.SetGrpAssocFlag(((int)objReader.GetInt16("GRP_ASSOC_FLAG") != 0));
                        }
                    }
                    else
                    {
                        objSupp.SetGrpAssocFlag(((int)objReader.GetInt16("GRP_ASSOC_FLAG") != 0));
                    }
                    objSupp.NetVisibleFlag = ((int)objReader.GetInt16("NETVISIBLE_FLAG") != 0);
                    objSupp.SeqNum = objReader.GetInt("SEQ_NUM");
                    objSupp.DesignMode = false;
                    objSupp.DataChanged = false;
                    if (!objSupp.IsKeyValue)
                        objSupp.Visible = true;
                    if (objSupp.GrpAssocFlag)
                    {
                        this.m_UsesAssociation = true;
                        //Added by Nitin for Supplemental performance issue
                        if (objSupp.AssocField != "" && objSupp.GrpAssocFlag)
                        {
                            dRowCollection = dSet.Tables[0].Select("FIELD_ID = '" + objSupp.FieldId + "'");
                            foreach (DataRow dRow in dRowCollection)
                            {
                                objSupp.AddAssocCode(Convert.ToInt32(dRow["ASSOC_CODE_ID"]));
                            }
                        }

                    }
                    this.Add(objSupp);
                }
                objReader.Close();
                m_DefinitionLoaded = true;
                m_ViewXml = "";
                if (!this.PowerViewUpgrade && bScriptEnabled)
                {
                    InitObj(this, new InitObjEventArgs());
                }

                m_TableDefinitionsLock.AcquireWriterLock(-1);
                try
                {
                    if (!m_TableDefinitions.Contains(sKey))
                    {
                        objTable = new TableDefinition();
                        DataChildList objSuppFields = new DataChildList();
                        foreach (string sSuppFieldName in this.m_SuppFields)
                        {
                            objSupp = Context.Factory.GetDataModelObject("SupplementalField", true) as SupplementalField;
                            objSuppFields[sSuppFieldName] = (this.m_SuppFields[sSuppFieldName] as SupplementalField).CopyTo(objSupp);
                            (objSuppFields[sSuppFieldName] as SupplementalField).DeActivateForCache();
                        }

                        objTable.SuppFields = objSuppFields;
                        objTable.UsesAssociation = m_UsesAssociation;
                        m_TableDefinitions.Add(sKey, objTable);
                    }
                }
                finally { m_TableDefinitionsLock.ReleaseWriterLock(); }
            }
            catch (Exception e) { throw new DataModelException(Globalization.GetString("Supplementals.LoadTableDefinition.Exception", this.Context.ClientId), e); }
            finally
            {
                if (objReader != null)
                    objReader.Close();
            }

        }
        protected virtual string OnBuildSuppSectionName() { return "suppgroup"; }
        protected virtual string OnBuildSuppSectionTitle() { return "Supplementals"; }
        public XmlDocument ViewXml
        {
            get
            {
                try
                {

                    XmlDocument objXML = new XmlDocument();
                    XmlElement objXMLRoot;
                    XmlElement objXMLElem;
                    StringBuilder suppFildString = null;
                    string sType = this.GetType().Name;

                    //We can cache this information...
                    if (m_ViewXml != "" && !this.UsesAssociation)
                    {
                        objXML.LoadXml(m_ViewXml);
                        return objXML;
                    }

                    // Start by creating XML definition
                    //	<group name="generalinfo" title="General Information">

                    objXMLRoot = objXML.CreateElement("group");
                    objXMLElem = objXMLRoot;
                    objXMLElem.SetAttribute("name", OnBuildSuppSectionName());
                    objXMLElem.SetAttribute("title", OnBuildSuppSectionTitle());
                    objXML.AppendChild(objXMLRoot);

                    // Loop through all fields and create XML definition
                    int i = 0;
                    int max = 1000;
                    //Added by Nitin to replace string with stringBuilder for Safeway performance issue
                    suppFildString = new StringBuilder();
                    if (sType.ToLower() == "supplementals")
                    {
                        //Mona:MITS 22993: Supp fields do not line-up correctly in PowerView for Fund_trans_split 
                        SupplementalField.SuppTableName = TableName;
                        foreach (SupplementalField objField in this as IEnumerable)
                        {
                            objField.SuppType = OnBuildSuppSectionName();

                            if (i == max)
                                break;
                            i++;
                            suppFildString.Append("<displaycolumn>");
                            suppFildString.Append(objField.ViewXML.OuterXml);
                            suppFildString.Append("</displaycolumn>");
                        }
                    }
                    else
                    {
                        foreach (SupplementalField objField in this as IEnumerable)
                        {
                            objField.SuppType = OnBuildSuppSectionName();
                            if (i == max)
                                break;
                            i++;
                            suppFildString.Append("<displaycolumn>");
                            suppFildString.Append(objField.ViewXML.OuterXml.Replace("Supplementals", sType));
                            suppFildString.Append("</displaycolumn>");
                        }
                    }

                    objXMLRoot.InnerXml = suppFildString.ToString();
                    //Ended by Nitin to replace string with stringBuilder for Safeway performance issue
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

        /// <summary>
        ///Clear all supp field values that are not the primary key.
        ///Add supp field values that are primary key to SQL statement that loads
        ///the supp field values from the database.
        ///If primary key value == 0, do not run the query that loads the supp object from
        ///the database (thus leave all values null except primary key).
        /// </summary>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        internal void Load()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string sWhere = "";
            this.m_isNew = true;
            bool isPrimaryKeyValueZero = false;
            try
            {
                if (m_SuppFields.Count() == 0)
                {
                    this.DataChanged = false;
                    return;
                }

                foreach (string key in this.m_SuppFields.Keys)
                {
                    using SupplementalField supp = m_SuppFields[key] as SupplementalField;
                    if (supp.FieldType != SupplementalFieldTypes.SuppTypePrimaryKey)
                    {
                        supp.Value = null;
                        if (supp.IsMultiValue || supp.IsUserLookup)
                        {
                            supp.Values.ClearAll();
                            if (this.KeyValue != 0)
                            {
                                supp.Values.LoadSimpleList(String.Format("SELECT CODE_ID FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}"
                                    , supp.FieldId
                                    , this.KeyValue));
                            }
                        }
                    }
                    else if (supp.FieldType == SupplementalFieldTypes.SuppTypePrimaryKey)
                    {
                        if (Conversion.ConvertObjToInt(supp.Value, this.Context.ClientId) == 0)
                        {
                            isPrimaryKeyValueZero = true;
                        }
                        else
                        {
                            if (sWhere != "")
                                sWhere = $"{sWhere} AND ";
                            sWhere = string.Format("{0} {1} = {2}", sWhere, supp.FieldName, supp.Value);
                        }
                    }
                }

                string SQL;
                if (!isPrimaryKeyValueZero)
                {
                    SQL = string.Format("SELECT * FROM {0} WHERE {1}"
                        , this.TableName
                        , sWhere);
                    using DbReader objReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                    while (objReader.Read())
                    {
                        this.m_isNew = false;
                        foreach (string key in this.m_SuppFields)
                        {
                            using SupplementalField objSupp = m_SuppFields[key] as SupplementalField;
                            if (!(objSupp.FieldType == SupplementalFieldTypes.SuppTypePrimaryKey
                                || objSupp.IsMultiValue
                                || objSupp.IsUserLookup
                                || objSupp.FieldType == (SupplementalFieldTypes)17
                                || objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid))
                            {
                                objSupp.Value = objReader.GetValue(objSupp.FieldName);
                                objSupp.Visible = true;
                            }
                        }
                    }
                }

                int recordId = this.KeyValue;
                foreach (string key in this.m_SuppFields)
                {
                    using SupplementalField objSupp = m_SuppFields[key] as SupplementalField;
                    if (objSupp.FieldType == (SupplementalFieldTypes)17
                        || objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                    {

                        SQL = "SELECT * FROM GRID_SYS_PARMS";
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
                            string path = new RMConfigurator(Context.Configuration).AppFilesPath + @"\Supp\columns.xml";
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
                                    if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                                    {
                                        objXMLElem.SetAttribute("noedit", "true");
                                    }
                                    objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                    objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                                    //Start by Shivendu for MITS 17162
                                    objXMLElem.SetAttribute("width", Convert.ToString(objRdr["COL_HEADER"].ToString().Length * 8) + "px");
                                    //End by Shivendu for MITS 17162
                                    objXMLElem.AppendChild(objXMLTitleElement);
                                    objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                    objXMLFieldsNode.AppendChild(objXMLElem);
                                }
                            }
                            //RMA-29109 Start
                            long lRowNoPrev = 0;
                            long lRow = 0;
                            long lColNo = 0;
                            if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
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
                            }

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
                                        if (lRow == 0 && lRowNoPrev != lRow)//dnehe RMA-31132 Blank row appearing in grid
                                        {
                                            for (int i = Convert.ToInt32(lColNo); i < colCount; i++)
                                            {
                                                objXMLCellElement = objSupp.GridXML.CreateElement("cell");
                                                objXMLCellElement.InnerText = "";
                                                objSupp.Value = string.Concat(objSupp.Value, "KNALB", "~"); //ybhaskar: MITS 23349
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
                                            objSupp.Value = objSupp.Value + "KNALB" + "~"; //ybhaskar: MITS 23349
                                        else
                                            objSupp.Value = objSupp.Value + objRdr["CELL_VALUE"].ToString() + "~"; //ybhaskar: MITS 23349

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
                                            objSupp.Value = string.Concat(objSupp.Value, "KNALB", "~"); //ybhaskar: MITS 23349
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
                            string path = new RMConfigurator(Context.Configuration).AppFilesPath + "/Supp/columns.xml";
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
                                if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid)
                                {
                                    objXMLElem.SetAttribute("noedit", "true");
                                }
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

                if (this.m_UsesAssociation)
                {
                    CheckAssociations();
                }

                this.DataChanged = false;

                (this as IDataModel).IsStale = false;

            }
            catch (Exception e)
            { throw new DataModelException(Globalization.GetString("Supplementals.Load.Exception", this.Context.ClientId), e); }
        }
        public bool UsesAssociation { get { return m_UsesAssociation; } }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void CheckAssociations()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string assocTableName = "";
            string assocFieldName = "";
            string tmpOrgShort = "";
            string tmpOrgDesc = "";
            int orgParentEid = 0;
            Entity objOrgEntity = this.Context.Factory.GetDataModelObject("Entity", false) as Entity;

            if (!m_UsesAssociation || this.Parent == null)
                return;

            foreach (SupplementalField objSupp in this as IEnumerable)
            {
                if (!objSupp.GrpAssocFlag)
                {
                    objSupp.Visible = true;
                    continue;
                }

                string s = objSupp.AssocField;
                if ((s != "") && (s != "<NONE>"))
                {
                    assocTableName = s.Split('.')[0];
                    assocFieldName = s.Split('.')[1];
                }
                objSupp.Visible = false;
                string sLobFilter;
                DataObject objTarget;
                if (this.Parent is Event)
                {
                    Event objEvent = (this.Parent as Event);
                    switch (assocTableName)
                    {
                        case "EVENT":
                            objSupp.Visible = objSupp.IsAssociatedCode(objEvent);
                            break;
                        case "EVENT_QM":
                            objSupp.Visible = objSupp.IsAssociatedCode(objEvent.EventQM);
                            break;
                        case "ENTITY":
                            objSupp.Visible = objSupp.IsAssociatedCode(objEvent.ReporterEntity);
                            break;
                    }
                }
                else if (this.Parent is Claim)
                {
                    Claim objClaim = (this.Parent as Claim);
                    objTarget = objClaim as DataObject;

                    switch (assocTableName)
                    {
                        case "CLAIM":
                            objTarget = objClaim as DataObject;
                            break;
                        case "EVENT":
                            objTarget = objClaim.Parent as DataObject;
                            switch (assocFieldName)
                            {
                                case "DEPT_EID(FACILITY)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("FACILITY"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(LOCATION)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("LOCATION"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(DIVISION)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("DIVISION"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(REGION)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("REGION"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(OPERATION)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("OPERATION"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(COMPANY)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("COMPANY"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                                case "DEPT_EID(CLIENT)":
                                    Context.LocalCache.GetParentOrgInfo((objClaim.Parent as Event).DeptEid, Common.Conversion.GetOrgHierarchyLevel("CLIENT"), ref tmpOrgShort, ref tmpOrgDesc, ref orgParentEid);
                                    objOrgEntity.MoveTo(orgParentEid);
                                    objTarget = objOrgEntity as DataObject;
                                    break;
                            }
                            break;
                        case "ENTITY":
                            if (objClaim.PrimaryPiEmployee != null)
                            {
                                objTarget = (objClaim.PrimaryPiEmployee.PiEntity as DataObject);
                            }
                            break;
                        default:
                            objTarget = null;
                            break;
                    }

                    sLobFilter = "";
                    switch (assocFieldName)
                    {
                        case "ACCIDENT_DESC_CODE":
                        case "ACCIDENT_TYPE_CODE":
                        case "COUNTRY_CODE":
                        case "STATE_ID":
                            sLobFilter += "|VA|";
                            break;
                    }
                    switch (assocFieldName)
                    {
                        case "CAUSE_CODE":
                        case "COST_CENTER_CODE":
                        case "COUNTRY_CODE":
                        case "EMAIL_TYPE_CODE":
                        case "SEX_CODE":
                        case "STATE_ID":
                        case "FILING_STATE_ID":
                            sLobFilter += "|WC|";
                            break;
                    }

                    objSupp.Visible = objSupp.IsAssociatedCode(objTarget, sLobFilter);

                }
                else if (this.Parent is ClaimXLitigation)
                {
                    ClaimXLitigation objClaimXLitigation = (this.Parent as ClaimXLitigation);
                    switch (assocTableName)
                    {
                        case "CLAIM_X_LITIGATION":
                            objSupp.Visible = objSupp.IsAssociatedCode(objClaimXLitigation);
                            break;
                        case "ATTORNEY":
                            objSupp.Visible = objSupp.IsAssociatedCode(objClaimXLitigation.CoAttorneyEntity);
                            break;
                        case "JUDGE":
                            objSupp.Visible = objSupp.IsAssociatedCode(objClaimXLitigation.JudgeEntity);
                            break;
                        case "CLAIMANT":
                            objSupp.Visible = objSupp.IsAssociatedCode(objClaimXLitigation.ClaimantEntity);
                            break;
                        case "CLAIM":
                            objTarget = (this.Parent.Parent as Claim);
                            sLobFilter = "";
                            objSupp.Visible = objSupp.IsAssociatedCode(objTarget, sLobFilter);
                            break;
                    }
                }
                else if (this.Parent is PiEmployee)
                {
                    switch (assocTableName)
                    {
                        case "PERSON_INVOLVED":
                            PiEmployee objPiEmployee = (this.Parent as PiEmployee);
                            objSupp.Visible = objSupp.IsAssociatedCode(objPiEmployee);
                            break;
                        case "ENTITY":
                            Entity objEntity = (this.Parent as Entity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;
                    }

                }
                else if (this.Parent is PiOther)
                {
                    switch (assocTableName)
                    {
                        case "ENTITY":
                            objSupp.Visible = objSupp.IsAssociatedCode((this.Parent as PiOther).PiEntity);
                            break;
                        case "PERSON_INVOLVED":
                            objSupp.Visible = objSupp.IsAssociatedCode(this.Parent as PiOther);
                            break;

                    }
                }
                else if (this.Parent is PiWitness)
                {
                    switch (assocTableName)
                    {
                        case "ENTITY":
                            Entity objEntity = ((this.Parent as PiWitness).PiEntity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;
                        case "PERSON_INVOLVED":
                            PiWitness objPiWitness = (this.Parent as PiWitness);
                            objSupp.Visible = objSupp.IsAssociatedCode(objPiWitness);
                            break;
                    }
                }
                else if (this.Parent is Policy)
                {
                    switch (assocTableName)
                    {
                        case "POLICY":
                            Policy objPolicy = (this.Parent as Policy);
                            objSupp.Visible = objSupp.IsAssociatedCode(objPolicy);
                            break;
                        case "ENTITY":
                            Entity objEntity = ((this.Parent as Policy).InsurerEntity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;
                    }
                }
                else if (this.Parent is PolicyEnh)
                {
                    switch (assocTableName)
                    {
                        case "POLICY_ENH":
                            PolicyEnh objPolicyEnh = (this.Parent as PolicyEnh);
                            objSupp.Visible = objSupp.IsAssociatedCode(objPolicyEnh);
                            break;
                        case "ENTITY":
                            Entity objEntity = ((this.Parent as PolicyEnh).InsurerEntity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;

                    }
                }
                else if (this.Parent is Employee)
                {
                    switch (assocTableName)
                    {
                        case "EMPLOYEE":
                            Employee objEmployee = (this.Parent as Employee);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEmployee);
                            break;
                        case "ENTITY":
                            Entity objEntity = ((this.Parent as Employee).EmployeeEntity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;
                    }
                }
                else if (this.Parent is Vehicle)
                {
                    switch (assocTableName)
                    {
                        case "VEHICLE":
                            Vehicle objVehicle = (this.Parent as Vehicle);
                            objSupp.Visible = objSupp.IsAssociatedCode(objVehicle);
                            break;
                    }
                }
                else if (this.Parent is Entity)
                {
                    switch (assocTableName)
                    {
                        case "ENTITY":
                            Entity objEntity = (this.Parent as Entity);
                            objSupp.Visible = objSupp.IsAssociatedCode(objEntity);
                            break;
                    }
                }
                else
                {
                    DataObject objData = (this.Parent as DataObject);
                    if (assocTableName == objData.Table)
                        objSupp.Visible = objSupp.IsAssociatedCode(objData);
                }

                //hSkip: // Commented out by RMH on 7/8/04
                //; //Null statement for the label to use when skipping to next SuppField.
            } //foreach
        }
        public void Delete()
        {
            StringBuilder sWhere = new StringBuilder();
            if (!this.DefinitionLoaded)
                return;

            SupplementalField objSupp;
            foreach (string key in m_SuppFields)
            {
                objSupp = (m_SuppFields[key] as SupplementalField);
                if (objSupp.IsKeyValue)
                {
                    if (sWhere.Length != 0)
                        sWhere.Append(" AND ");
                    sWhere.AppendFormat("{0} = {1}", objSupp.FieldName, objSupp.Value);
                }
            }

            //Check for any Supp Fields defined
            if (sWhere.Length == 0)
                return;
            this.PerformDelete(sWhere.ToString());
        }

        private void PerformDelete(string sWhere)
        {
            bool isOurDbTrans = false;
            try
            {
                if (this.Context.DbTrans == null)
                {
                    this.Context.DbTrans = Context.DbConn.BeginTransaction();
                    isOurDbTrans = true;
                }

                string SQL = string.Format("DELETE FROM {0} WHERE {1}", this.TableName, sWhere);
                DbCommand cmd = this.Context.DbConn.CreateCommand();
                cmd.Transaction = Context.DbTrans;
                cmd.CommandText = SQL;
                cmd.ExecuteNonQuery();

                object[] arr = this.m_SuppFields.GetKeyArray();
                int oldKey = this.KeyValue;
                for (int i = 0; i < arr.Length; i++)
                {
                    SupplementalField objSupp = (m_SuppFields[(string)arr[i]] as SupplementalField);
                    objSupp.Value = null;
                    if (objSupp.IsMultiValue || objSupp.IsUserLookup)
                    {
                        objSupp.Values.ClearAll();
                        SQL = String.Format("DELETE FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID = {1}"
                            , objSupp.FieldId
                            , oldKey);
                        cmd.CommandText = SQL;
                        cmd.ExecuteNonQuery();
                    }
                }

                //Book-Keeping
                if (isOurDbTrans)
                {
                    Context.DbTrans.Commit();
                }
            }
            catch (Exception e)
            {
                this.Context.DbTrans.Rollback();
                throw new DataModelException(Globalization.GetString("Supplementals.Delete.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (isOurDbTrans)
                    this.Context.DbTrans = null;
            }
        }

        public int Count() { return m_SuppFields.Count(); }
        // akaushik5 Changed for FROI Migration Starts - Added for Froi Migration- Mits 33585,33586,33587

        public SupplementalField this[string sFieldName]
        {
            get
            {
                SupplementalField objSuppField = (m_SuppFields[sFieldName] as SupplementalField);

                if (objSuppField == null)
                {
                    int index = Conversion.CastToType<int>(sFieldName, out bool success);
                    string key = string.Empty;
                    if (success)
                    {
                        int count = 1;
                        foreach (string itemKey in m_SuppFields.Keys)
                        {
                            if (count == index)
                            {
                                key = itemKey;
                                break;
                            }
                            count++;
                        }
                        if (!string.IsNullOrEmpty(key))
                        {
                            objSuppField = m_SuppFields[key] as SupplementalField;
                        }
                    }
                }

                return objSuppField;
            }
        }
        // akaushik5 Changed for FROI Migration Ends

        // Implemented for classes like Claimant where we have 
        // Claim_ROW_ID field which is not listed in supplemental table definition.
        internal void Add(SupplementalField objSupp) { m_SuppFields[objSupp.FieldName] = objSupp; }
        public bool IsAnyRequired
        {
            get
            {
                foreach (string key in m_SuppFields)
                {
                    SupplementalField objSupp = (m_SuppFields[key] as SupplementalField);
                    if (objSupp.Required && objSupp.Visible)
                        return true;
                }
                return false;
            }
        }
        #region Serialization Implementation
        const string SCHEMA_FILE = "schema-1.xsd";
        public bool PopulateObject(XmlDocument propertyStore)
        {
            return PopulateObject(propertyStore, this.GetType().Name);
        }
        public bool PopulateObject(XmlDocument propertyStore, bool bKeepCurrentData)
        {
            return PopulateObject(propertyStore, this.GetType().Name);
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        internal bool PopulateObject(XmlDocument propertyStore, string rootTagName)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool bNodeRemoved = false;//asharma326 JIRA 6422
            XmlReader xmlValidator = null;

            XmlElement elt = propertyStore.DocumentElement.Name == rootTagName
                ? propertyStore.DocumentElement
                : propertyStore.SelectSingleNode(String.Format("/Instance/{0}", rootTagName)) as XmlElement;

            if (elt == null)
                throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.RootElementMismatch", this.Context.ClientId)
                    , propertyStore.DocumentElement.Name
                    , rootTagName));
            if (elt.HasAttribute("tablename") && elt.GetAttribute("tablename") != "" && elt.GetAttribute("tablename") != this.TableName)
                throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.SuppTableMismatch", this.Context.ClientId)
                    , elt.GetAttribute("tablename")
                    , this.TableName));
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
            try { elt = propertyStore.DocumentElement.SelectSingleNode(this.KeyField.FieldName) as XmlElement; }
            catch (Exception e)
            {
                throw new XmlOperationException(String.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.KeyFieldNameMissing", this.Context.ClientId), rootTagName
                    + "."
                    + this.KeyField.FieldName), e);
            }

            foreach (XmlElement item in propertyStore.SelectNodes(String.Format("/{0}/*", rootTagName)))
            {
                string sCodeId = "";
                string sProp = XmlConvert.DecodeName(item.LocalName);
                SupplementalField oProp = this.m_SuppFields[sProp] as SupplementalField;

                if (oProp == null)
                {
                    if (bNodeRemoved)
                    {
                        bNodeRemoved = false;
                        continue;
                    }
                    else
                        throw new DataModelException(String.Format(Globalization.GetString("Supplementals.PopulateObject.Exception.InvalidSupplementalField", this.Context.ClientId), sProp));
                }

                if (oProp.IsKeyValue && this.KeyValue <= 0)
                {
                    if (item.HasAttribute("codeid"))
                    {
                        if (0 >= Conversion.ConvertStrToInteger(item.Attributes["codeid"].Value))
                            continue;
                    }
                    else if (0 >= Conversion.ConvertStrToInteger(item.InnerText))
                        continue;
                }

                System.Diagnostics.Trace.WriteLine("Populating Supplemental Scalar: " + sProp);

                if (oProp.IsMultiValue || oProp.IsUserLookup)
                {
                    DataSimpleList lst = oProp.Values;
                    if (item.HasAttribute("codeid"))
                    {
                        sCodeId = item.Attributes["codeid"].Value.ToString();
                    }

                    if (lst != null && lst.ToString() != sCodeId)
                    {
                        lst.ClearAll();
                        foreach (string sSingleCodeId in sCodeId.Split(' '))
                            if (sSingleCodeId != "0" && sSingleCodeId != "")
                            {
                                lst.Add(Conversion.IsNumeric(sSingleCodeId) ? Int32.Parse(sSingleCodeId) : 0);
                            }
                    }
                }
                else if (item.HasAttribute("codeid"))
                {
                    oProp.Value = Conversion.ConvertStrToInteger(item.Attributes["codeid"].Value);
                }
                else if (oProp.IsHTMLValue)
                {
                    oProp.Value = item.InnerText;
                    oProp.HTMLContents = propertyStore.SelectSingleNode(rootTagName + "//" + item.LocalName + "_HTMLComments").InnerText;
                    bNodeRemoved = true;
                }
                else if (item.HasAttribute("dataid"))
                {
                    oProp.Value = Conversion.ConvertStrToInteger(item.Attributes["dataid"].Value);
                }
                else
                    oProp.Value = item.InnerText;

            }
            return true;
        }

        public string SerializeObject()
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = new XmlDocument(),
            };
            objContext.RequestDom.LoadXml(String.Format("<{0} />", this.GetType().Name));
            return SerializeObject(objContext);
        }
        public string SerializeObject(string sTag, XmlDocument dom)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = dom,
                ElementTag = sTag,
            };
            return SerializeObject(objContext);
        }

        internal string SerializeObject(SerializationContext objContext)
        {
            StringBuilder sb = new StringBuilder();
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

            sb.Append("<");
            sb.Append(objContext.ElementTag);
            sb.Append(" tablename='");
            sb.Append(this.TableName);
            sb.Append("'>");

            foreach (SupplementalField o in this as IEnumerable)
            {
                sb.Append(o.SerializeObject());
            }

            sb.Append("</");
            sb.Append(objContext.ElementTag);
            sb.Append(">");

            if (bEntryCall)
            {
                return
                    String.Concat(@"<Instance xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:schemaLocation=""http://www.riskmaster.com/wizard "
                        , SCHEMA_FILE.Replace("\\", "//")
                        , @""">"
                        , sb.ToString()
                        , @"</Instance>");
            }
            else
            {
                return sb.ToString();
            }

        }
        #endregion
        IEnumerator IEnumerable.GetEnumerator() { return new SupplementalEnumerator(this, this.Context.ClientId); }

        #region IPersistence Members
        public event InitObjEventHandler InitObj;

        public event InitDataEventHandler InitData;

        public event CalculateDataEventHandler CalculateData;

        public event ValidateEventHandler ValidateData;

        public event BeforeSaveEventHandler BeforeSave;

        public event AfterSaveEventHandler AfterSave;

#pragma warning disable S3264 // Events should be invoked
        public event BeforeDeleteEventHandler BeforeDelete;
#pragma warning restore S3264 // Events should be invoked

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
        internal override void LockDataChangedFlag()
        {
            base.LockDataChangedFlag();
            foreach (string key in m_SuppFields)
                (m_SuppFields[key] as SupplementalField).LockDataChangedFlag();

        }
        internal override void UnlockDataChangedFlag()
        {
            base.UnlockDataChangedFlag();
            foreach (string key in m_SuppFields)
                (m_SuppFields[key] as SupplementalField).UnlockDataChangedFlag();
        }


        override public bool AnyDataChanged
        {
            get
            {
                return this.DataChanged;
            }
        }


#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public virtual void Save()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            string SQL = "";
            SupplementalField objSupp = null;
            bool isOurDbTrans = false;
            DbWriter writer = null;
            //added by shivendu for Supplemental grid
            DbReader objReader = null;
            int recordId = 0;
            bool tmpFlag = false;
            Dictionary<string, object> dictParams = null;
            DbCommand objCommand = null;
            try
            {
                this.DataModelState = DataObjectState.IsSaving;

                // Check for Stale Data  
                // Means data is out of sync with parent object and the new data was never touched to be loaded.
                if ((this as IDataModel).IsStale)
                    return;

                //Check for data changed.
                if (!this.DataChanged)
                    return;


                //Trigger Calculate, Validate and BeforeSave script events.
                if (bScriptEnabled)//Added by shivendu for MITS 24420
                {
                    this.CalculateData(this, new CalculateDataEventArgs());
                }
                if (bScriptEnabled && !this.ValidateData(this, new ValidateEventArgs()))//Added by shivendu for MITS 24420
                {
                    throw new RMAppException("DataObject.Save.ValidationFailure");
                }

                StringBuilder sWhere = new StringBuilder();
                // Where Clause Creation
                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    if ((objSupp.IsKeyValue || objSupp.DataChanged) && objSupp.FieldType == SupplementalFieldTypes.SuppTypePrimaryKey)
                    {
                        if (sWhere.Length != 0)
                            sWhere.Append(" AND ");
                        if ((int)objSupp.Value == 0)
                            objSupp.Value = Context.GetNextUID(this.TableName);
                        else
                            sWhere.AppendFormat("{0}={1}", objSupp.FieldName, objSupp.Value);
                    }
                }


                if (bScriptEnabled)//Added by shivendu for MITS 24420
                {
                    this.BeforeSave(this, new BeforeSaveEventArgs());
                }

                //Ensure we're in a  transaction.
                if (Context.DbTrans == null)
                {
                    Context.DbTrans = Context.DbConn.BeginTransaction();
                    isOurDbTrans = true;
                }


                //Begin Preparing Writer
                writer = DbFactory.GetDbWriter(Context.DbConn);

                writer.Tables.Add(this.TableName);

                //Fix for new records not added due to where clause...
                if (!this.IsNew)
                    writer.Where.Add(sWhere);

                //Save single value fields.
                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    if (!objSupp.IsMultiValue && !objSupp.IsUserLookup && !(objSupp.FieldType == SupplementalFieldTypes.SuppTypeGrid
                         || objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid))
                    {
                        writer.Fields.Add(objSupp.FieldName, objSupp.Value);
                    }
                }
                writer.Execute(Context.DbTrans);

                //Save Multi-value fields.
                recordId = this.KeyValue;
                foreach (string key in m_SuppFields)
                {
                    objSupp = (m_SuppFields[key] as SupplementalField);
                    // npadhy Jira - RMA - 6415 - Need to support User/Group lookup
                    // Handle the save of UserLookup
                    if ((objSupp.IsMultiValue || objSupp.IsUserLookup) && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = String.Format("DELETE FROM SUPP_MULTI_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}"
                            , objSupp.FieldId
                            , recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);

                        SQL = String.Format(@"INSERT INTO SUPP_MULTI_VALUE (FIELD_ID,RECORD_ID,CODE_ID) VALUES({0},{1},{2})"
                            , objSupp.FieldId
                            , recordId
                            , "{SIMPLELISTVALUE}");
                        objSupp.Values.SaveSimpleList(SQL);
                    }
                    //Start by Shivendu to save Supplemental grid values
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeGrid && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = String.Format("DELETE FROM SUPP_GRID_VALUE WHERE FIELD_ID={0} AND RECORD_ID={1}"
                            , objSupp.FieldId
                            , recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                        if (Convert.ToString(objSupp.Value) != "")
                        {
                            int rowID = 0;
                            int colCount = 0;
                            long nextRowId = 0;
                            int counter = -1;
                            bool nextRow = true;
                            string[] gridValue = null;
                            ArrayList colNumber = new ArrayList();
                            gridValue = objSupp.Value.ToString().Split('~'); //MITS 23349: ybhaskar
                            SQL = "SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '"
                                + objSupp.FieldId
                                + "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                            objReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, SQL);
                            while (objReader.Read())
                            {

                                colNumber.Add(objReader["COL_NO"].ToString());
                                colCount++;


                            }


                            while (nextRow)
                            {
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
                                    writer = DbFactory.GetDbWriter(Context.DbConn);
                                    writer.Tables.Add("SUPP_GRID_VALUE");

                                    nextRowId = Utilities.GetNextUID(Context.DbConn.ConnectionString, "SUPP_GRID_VALUE", this.Context.ClientId);
                                    writer.Fields.Add("GRID_VALUE_ROW_ID", nextRowId);
                                    writer.Fields.Add("FIELD_ID", objSupp.FieldId);
                                    writer.Fields.Add("RECORD_ID", recordId);
                                    writer.Fields.Add("ROW_NUM", rowID);
                                    writer.Fields.Add("COL_NUM", item.ToString());
                                    writer.Fields.Add("CELL_VALUE", gridValue[counter]);
                                    writer.Execute(Context.DbTrans);
                                }
                                rowID++;
                            }


                        }

                    }
                    //End by Shivendu to save Supplemental grid values
                    //asharma326 JIRA# 6422 Starts  
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeHTML && objSupp.DataChanged && recordId != 0)
                    {
                        SQL = String.Format("DELETE FROM SUPP_TEXT_VALUES WHERE FIELD_ID={0} AND RECORD_ID={1}"
                               , objSupp.FieldId
                               , recordId);
                        Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                        if (!String.IsNullOrEmpty(objSupp.HTMLContents))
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
                    #region Saving Supplemental History Grid
                    else if (objSupp.FieldType == SupplementalFieldTypes.SuppHistoryGrid
                        && recordId != 0)
                    {
                        bool bUpdateHistory = false;
                        bool isNewRecord = true;
                        Hashtable record = new Hashtable();
                        int rowId = 0;
                        string col_Header = "";
                        string cell_value = "";
                        string col_num = "";
                        string suppValue = string.Empty;
                        DbCommand objCmd = null;
                        objCmd = Context.DbConn.CreateCommand();
                        DbCommand objSCmd = null;
                        bool bIsSuccess = false;
                        string sSQL = string.Empty;
                        int maxRowNum = 0;
                        sSQL = "SELECT MAX(ROW_NUM) ROW_NUM "
                            + " FROM  SUPP_GRID_VALUE WHERE RECORD_ID = "
                            + recordId + " AND FIELD_ID = " + objSupp.FieldId + "";
                        objSCmd = Context.DbConn.CreateCommand();
                        objSCmd.CommandText = sSQL;
                        objSCmd.Transaction = Context.DbTrans;
                        using (DbReader objRdr = objSCmd.ExecuteReader())
                        {
                            if (objRdr.Read() && !objRdr.IsDBNull("ROW_NUM"))
                            {
                                maxRowNum = Convert.ToInt32(objRdr.GetValue("ROW_NUM"));
                            }
                        }
                        //rsriharsha for RMA-29109 Oracle issue : END
                        //insert the changed records for each row in hastable
                        record.Add("0", Context.RMUser.LoginName);
                        record.Add("1", DateTime.Now.ToString());
                        SQL = "SELECT A.COL_HEADER, A.COL_NO,B.CELL_VALUE ,  "
                            + " B.ROW_NUM FROM SUPP_GRID_DICT A LEFT JOIN  "
                            + " SUPP_GRID_VALUE B ON A.FIELD_ID = B.FIELD_ID "
                            + " AND A.COL_NO = B.COL_NUM AND B.RECORD_ID = "
                            + recordId + " AND B.ROW_NUM = " + maxRowNum
                            + " WHERE A.FIELD_ID= " + objSupp.FieldId
                            + " AND A.DELETED_FLAG <> -1";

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
                                suppValue = ContainsSupplementalField(col_Header).ToString().Trim();
                                if ((string.Compare(cell_value.Trim(),
                                    suppValue, false) != 0))
                                {
                                    //value has chanaged
                                    bUpdateHistory = true;
                                }
                                if (!record.ContainsKey(col_num))
                                {
                                    record.Add(col_num, suppValue);
                                }
                            }
                        }
                        objReader.Close();
                        rowId++;
                        if (isNewRecord)
                        {
                            rowId = 0;
                        }
                        objReader = null;
                        if (bUpdateHistory)
                        {
                            long nextRowId = 0;
                            foreach (string colNum in record.Keys)
                            {
                                nextRowId = Utilities.GetNextUID(Context.DbConn.ConnectionString, "SUPP_GRID_VALUE", this.Context.ClientId);  //rsriharsha changed for RMA-29109
                                string value = record[colNum].ToString().Replace("'", "''");
                                if (value.Length > 147)
                                {
                                    value = value.Substring(0, 147) + "...";
                                }
                                SQL = "INSERT INTO SUPP_GRID_VALUE (GRID_VALUE_ROW_ID,FIELD_ID,"
                                + " RECORD_ID,ROW_NUM,COL_NUM,CELL_VALUE) VALUES(" +
                                nextRowId + "," + objSupp.FieldId + "," + recordId + ","
                                + rowId + "," + Convert.ToInt32(colNum) + ",'"
                                + value + "')";

                                Context.DbConn.ExecuteNonQuery(SQL, Context.DbTrans);
                            }
                            RefreshGrid();
                        }
                    }
                    #endregion
                }
                if (isOurDbTrans)
                    Context.DbTrans.Commit();

                tmpFlag = this.IsDataChangedFlagLocked();
                if (tmpFlag)
                    this.UnlockDataChangedFlag();

                this.DataChanged = false;

                if (tmpFlag)
                    this.LockDataChangedFlag();

                if (bScriptEnabled)
                {
                    this.AfterSave(this, new AfterSaveEventArgs());
                }

            }
            catch (Exception e)
            {
                this.Context.DbTrans.Rollback();
                throw new DataModelException(Globalization.GetString("Supplementals.Save.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (isOurDbTrans)
                    this.Context.DbTrans = null;
                if (dictParams != null)
                    dictParams = null;
                this.DataModelState = DataObjectState.IsReady;
                if (objReader != null)
                    objReader.Dispose();

            }
        }
        // RMA-29109 start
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
                            string path = new RMConfigurator(Context.Configuration).AppFilesPath + "/Supp/columns.xml";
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
                            if (objSupp.Value != null && objSupp.Value.ToString() != "")
                            {
                                objSupp.Value = objSupp.Value.ToString()[0..^1];
                            }
                        }
                        else
                        {
                            string path = new RMConfigurator(Context.Configuration).AppFilesPath + "/Supp/columns.xml";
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
            int baseCurrencyCode = this.Context.InternalSettings.SysSettings.BaseCurrencyType;
            double CurrValue;
            double suppVal;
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
                                        returnValue = $"{returnValue}; ";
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
                                        returnValue = $"{returnValue}; ";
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
                                        returnValue = $"{returnValue}; ";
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
                                        returnValue = $"{returnValue}; ";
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
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeCheckBox)
                        {
                            if (objSupp.Value != null)
                            {
                                returnValue = objSupp.Value.ToString().Replace("-1", "True").Replace("0", "False");
                            }
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeUserLookup)
                        {
                            if (objSupp.Values != null && objSupp.Values.Count >= 1)
                            {
                                DbReader objReader = null;
                                string selUserId = objSupp.Values[1].ToString();
                                string sSQL = string.Empty;
                                sSQL = "SELECT LOGIN_NAME FROM USER_DETAILS_TABLE where USER_ID = " + selUserId;
                                objReader = DbFactory.GetDbReader(this.Context.ConnectionStrings.RMXSecurity, sSQL);
                                if (objReader.Read())
                                {
                                    returnValue = objReader.GetString("LOGIN_NAME");
                                }
                            }
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeCurrency)
                        {
                            if (objSupp.Value != null)
                            {
                                CurrValue = Conversion.CastToType<double>(objSupp.Value.ToString(), out bool bSucess);
                                suppVal = CommonFunctions.ConvertAmountSrc2Dest(CurrValue, objSupp.SelectedCurrencyType, this.Context.InternalSettings.SysSettings.BaseCurrencyType, objSupp.Context.DbConn.ConnectionString, this.Context.ClientId);
                                returnValue = CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, suppVal, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration);
                            }
                        }
                        else if (objSupp.FieldType == SupplementalFieldTypes.SuppTypeTime)
                        {
                            if (objSupp.Value != null)
                            {
                                string suppTime = string.Empty;
                                suppTime = objSupp.Value.ToString();
                                returnValue = Conversion.GetTimeAMPM(suppTime);
                            }
                        }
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
        public void Refresh()
        {
            Load();
        }
        public bool Validate() { return this.ValidateData(this, new ValidateEventArgs()); }

        internal string Dump()
        {
            string s = "";
            string sIndent = GetDumpedLevel();

            foreach (SupplementalField objSupp in this)
            {
                if (objSupp.IsMultiValue || objSupp.IsUserLookup)
                {
                    s = $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})=\n";
                    foreach (DictionaryEntry o in objSupp.Values)
                    {
                        s = o.Value == null ? $"{s}null\n" : $"{s}{o.Value}\n";
                    }
                }
                else
                {
                    s = objSupp.Value == null
                    ? $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})=null\n"
                    : $"{s}{sIndent}{objSupp.Caption}({objSupp.FieldName})={objSupp.Value}\n";
                }
            }
            return s;
        }

        private static string GetDumpedLevel()
        {
            string sIndent = string.Empty;
            for (int i = 1; i < DataObject.NestedDumpLevel; i++)
            {
                sIndent = $"{sIndent}\t";
            }

            return sIndent;
        }
        #endregion

        public class SupplementalEnumerator : IEnumerator
        {
            int m_iPos = -1;
            readonly SupplementalObject m_parent = null;
            readonly object[] keys = null;

            internal SupplementalEnumerator(SupplementalObject parent, int iClientId = 0)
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
                return m_iPos >= 0 && m_iPos < m_parent.m_SuppFields.Count();
            }

            #endregion
        }
    }
}