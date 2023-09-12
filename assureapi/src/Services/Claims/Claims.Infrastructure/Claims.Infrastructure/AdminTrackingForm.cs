namespace Claims.Infrastructure
{
    using System;
    using System.Xml;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;

    public class AdminTrackingForm : DataEntryFormBase
    {
        private string m_TableName = "";
        const string CLASS_NAME = "ADMTable";
        bool newflag = false;

        public AdminTrackingForm(FormDataAdaptor fda)
            : base(fda)
        {
            m_fda = fda;
            ClassName = CLASS_NAME;
        }

        public override void InitNew()
        {
            m_objData = this.m_fda.Factory.GetDataModelObject("ADMTable", false) as AdmTable;
            ((DataRoot)m_objData).FiringScriptFlag = 2;

            AdmTable.TableName = m_TableName;
            if (base.RequestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Delete) && this.RequestData.SysFormId > 0)
            {
                AdmTable.KeyValue = this.RequestData.SysFormId;
            }

            base.m_SecurityId = this.RequestData.SysSid;
        }
        public override void Init()
        {
            string sFormName = this.RequestData.SysFormName;
            if (sFormName.Contains('|'))
                sFormName = sFormName.Split('|')[1];
            this.m_TableName = sFormName;
            InitNew();
        }
        internal AdmTable AdmTable { get { return m_objData as AdmTable; } }

        public override bool AddNew()
        {
            bool bCancel = false;
            try
            {
                CurrentAction = EnumFormActionType.AddNew;


                BeforeAddNew(ref bCancel);
                if (!bCancel)
                    BeforeAction(CurrentAction, ref bCancel);

                if (bCancel)
                {
                    this.Cancelled = true;
                    CurrentAction = EnumFormActionType.None;
                    return false;
                }

                ((DataRoot)m_objData).InitializeScriptData();

                AfterAddNew();
                AfterAction(CurrentAction);
                newflag = true;
                UpdateForm();
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.AddNew.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
                return false;
            }

            CurrentAction = EnumFormActionType.None;
            return true;
        }

        override public void UpdateObject()
        {
            try
            {
                OnUpdateObject();
                m_DataChanged |= m_DataChanged || AdmTable.AnyDataChanged;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.UpdateObject.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
        }

        override public void UpdateForm()
        {
            try
            {
                KillNodes.Add("lookup");
                base.ResetSysExData("AdmTableName", AdmTable.TableName);
                
                if (newflag)
                {
                    foreach (SupplementalField objSupp in AdmTable)
                    {
                        UpdateGridTypeSupp(objSupp);
                    }
                }

                OnUpdateForm();

                if (AdmTable.RecordCount == 0 && AdmTable.KeyValue != 0)
                {
                    AddErrorOrWarning();
                }

                base.ResetSysExData("ADMRecordCount", AdmTable.RecordCount);
                foreach (System.Collections.DictionaryEntry objError in this.AdmTable.Context.ScriptWarningErrors)
                    Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);

                base.ResetSysExData("NavToRecordId", AdmTable.KeyValue.ToString());

                m_DataChanged = false;
                
                if (AdmTable.Context.InternalSettings.SysSettings.UseMediaViewInterface || AdmTable.Context.InternalSettings.SysSettings.UseXybionDocumentInterface)
                {
                    base.AddKillNode("attachdocuments");
                    base.AddKillNode("attach");
                }

                if (!AdmTable.Context.RMUser.IsAllowedEx(FormBase.RMO_LOOKUP, FormBase.RMO_ADMIN_TRACKING_LOOKUP))
                    base.AddKillNode("lookupux");

                this.RequestData.SysExData.TryGetMember("isTempAccess", out object result);
                if (!string.IsNullOrEmpty(Convert.ToString(result)) && Convert.ToBoolean(result))
                {
                    base.AddKillNode("new");
                }
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.UpdateForm.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
        }

        private void AddErrorOrWarning()
        {
            this.RequestData.SysExData.TryGetMember("isTempAccess", out object result1);
            if (!string.IsNullOrEmpty(Convert.ToString(result1)) && Convert.ToBoolean(result1))
            {
                Errors.Add(Globalization.GetString("RecordNotFound", base.ClientId, base.LanguageCode), Globalization.GetString("RecordNotFound.Message", base.ClientId, base.LanguageCode),
            BusinessAdaptorErrorType.RecordNotFound);
            }
            else
            {
                Errors.Add("WarningScriptError", Globalization.GetString("AdminTrackingForm.RecordNotFound.Exception", base.ClientId), BusinessAdaptorErrorType.Warning);
            }
        }

        private void UpdateGridTypeSupp(SupplementalField objSupp)
        {
            if ((objSupp.FieldType == (SupplementalFieldTypes)17) || (objSupp.FieldType == (SupplementalFieldTypes)26))
            {
                string query = "SELECT * FROM GRID_SYS_PARMS";
                using (DbReader objRdr = DbFactory.GetDbReader(AdmTable.Context.DbConn.ConnectionString, query))
                {
                    while (objRdr.Read())
                    {
                        objSupp.MinRows = objRdr["MIN_ROWS"].ToString();
                        objSupp.MaxRows = objRdr["MAX_ROWS"].ToString();
                    }
                }

                query = $"SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '{objSupp.FieldId}' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC";
                using (DbReader objRdr = DbFactory.GetDbReader(AdmTable.Context.DbConn.ConnectionString, query))
                {
                    while (objRdr.Read())
                    {
                        XmlElement objXMLElem = objSupp.GridXML.CreateElement("field");
                        XmlElement objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                        objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                        objXMLElem.SetAttribute("width", Convert.ToString(objRdr["COL_HEADER"].ToString().Length * 8) + "px");
                        objXMLElem.AppendChild(objXMLTitleElement);
                        XmlNode objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                        objXMLFieldsNode.AppendChild(objXMLElem);
                    }
                }
            }
        }

        override public bool Validate()
        {
            bool bCancel = false;
            bool bRet = true;
            try
            {
                if (m_DataChanged)
                {

                    OnValidate(ref bCancel);
                    bRet = !bCancel;
                    if (Persistence != null)
                    {
                        bRet &= Persistence.Validate();
                        foreach (System.Collections.DictionaryEntry objError in this.AdmTable.Context.ScriptValidationErrors)
                            Errors.Add("ValidationScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Error);
                    }
                }

            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Validate.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
            return bRet;
        }
    }
}