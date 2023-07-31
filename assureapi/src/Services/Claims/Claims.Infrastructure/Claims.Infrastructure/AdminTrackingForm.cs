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
#pragma warning disable S4487 // Unread "private" fields should be removed
        private string m_SysFormName = "";
#pragma warning restore S4487 // Unread "private" fields should be removed
        const string CLASS_NAME = "ADMTable";
        bool newflag = false;

        public AdminTrackingForm(FormDataAdaptor fda)
            : base(fda)
        {
            m_fda = fda;
            m_ClassName = CLASS_NAME;
        }

        public override void InitNew()
        {
            m_objData = this.m_fda.Factory.GetDataModelObject("ADMTable", false) as AdmTable;
            ((DataRoot)m_objData).FiringScriptFlag = 2;

            objAdm.TableName = m_TableName;
            if (base.RequestData.SysCmd == Convert.ToInt32(EnumSystemCmd.Delete) && this.RequestData.SysFormId > 0)
            {
                objAdm.KeyValue = this.RequestData.SysFormId;
            }

            base.m_SecurityId = this.RequestData.SysSid;
        }
        public override void Init()
        {
            string sFormName = this.RequestData.SysFormName;
            string sysFormName = this.RequestData.SysFormName;
#pragma warning disable CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
            if (sFormName.IndexOf('|') >= 0)
                sFormName = sFormName.Split('|')[1];
#pragma warning restore CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
            this.m_TableName = sFormName;

#pragma warning disable CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
            if (sysFormName.IndexOf('|') >= 0)
                sysFormName = sysFormName.Split('|')[0];
#pragma warning restore CA2249 // Consider using 'string.Contains' instead of 'string.IndexOf'
            this.m_SysFormName = sysFormName;
            InitNew();
        }
        internal AdmTable objAdm { get { return m_objData as AdmTable; } }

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
                m_DataChanged |= m_DataChanged || objAdm.AnyDataChanged;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.UpdateObject.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        override public void UpdateForm()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            try
            {
                KillNodes.Add("lookup");
                base.ResetSysExData("AdmTableName", objAdm.TableName);
                
                if (newflag)
                {
                    string SQL = "";
                    foreach (SupplementalField objSupp in objAdm)
                    {
                        if ((objSupp.FieldType == (SupplementalFieldTypes)17) || (objSupp.FieldType == (SupplementalFieldTypes)26))
                        {
                            SQL = "SELECT * FROM GRID_SYS_PARMS";
                            using (DbReader objRdr = DbFactory.GetDbReader(objAdm.Context.DbConn.ConnectionString, SQL))
                            {
                                while (objRdr.Read())
                                {
                                    objSupp.MinRows = objRdr["MIN_ROWS"].ToString();
                                    objSupp.MaxRows = objRdr["MAX_ROWS"].ToString();

                                }
                            }

#pragma warning disable S1481 // Unused local variables should be removed
                            string path = new RMConfigurator(this.Configuration).AppFilesPath + "/Supp/columns.xml";
#pragma warning restore S1481 // Unused local variables should be removed
                            XmlElement objXMLElem = null;
                            XmlNode objXMLFieldsNode = null;
                            XmlElement objXMLTitleElement = null;
                            SQL = string.Concat("SELECT * FROM SUPP_GRID_DICT WHERE FIELD_ID = '"
                                , objSupp.FieldId
                                , "' AND DELETED_FLAG <> -1 ORDER BY GRID_DICT_ROW_ID ASC");
                            using (DbReader objRdr = DbFactory.GetDbReader(objAdm.Context.DbConn.ConnectionString, SQL))
                            {
                                while (objRdr.Read())
                                {
                                    objXMLElem = objSupp.GridXML.CreateElement("field");
                                    objXMLTitleElement = objSupp.GridXML.CreateElement("title");
                                    objXMLTitleElement.InnerText = objRdr["COL_HEADER"].ToString();
                                    objXMLElem.SetAttribute("width", Convert.ToString(objRdr["COL_HEADER"].ToString().Length * 8) + "px");
                                    objXMLElem.AppendChild(objXMLTitleElement);
                                    objXMLFieldsNode = objSupp.GridXML.SelectSingleNode("/grid/table/fields");
                                    objXMLFieldsNode.AppendChild(objXMLElem);
                                }
                            }
                        }
                    }
                }

                OnUpdateForm();

#pragma warning disable S125 // Sections of code should not be commented out
                            //(this.RequestData.ViewModel as AdminTable).FormName = m_TableName;
                            //(this.RequestData.ViewModel as AdminTable).tableid = objAdm.TableId;
                            //(this.RequestData.ViewModel as AdminTable).RecordId = objAdm.KeyValue;
                            //(this.RequestData.ViewModel as AdminTable).SysFormName = m_SysFormName;
                if (objAdm.RecordCount == 0 && objAdm.KeyValue != 0)
                {

                    object result1 = null;
                    this.RequestData.SysExData.TryGetMember("isTempAccess", out result1);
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
#pragma warning restore S125 // Sections of code should not be commented out

                base.ResetSysExData("ADMRecordCount", objAdm.RecordCount);
                foreach (System.Collections.DictionaryEntry objError in this.objAdm.Context.ScriptWarningErrors)
                    Errors.Add("WarningScriptError", objError.Value.ToString(), BusinessAdaptorErrorType.Warning);

                base.ResetSysExData("NavToRecordId", objAdm.KeyValue.ToString());

                m_DataChanged = false;
                
                if (objAdm.Context.InternalSettings.SysSettings.UseMediaViewInterface || objAdm.Context.InternalSettings.SysSettings.UseXybionDocumentInterface)
                {
                    base.AddKillNode("attachdocuments");
                    base.AddKillNode("attach");
                }

                if (!objAdm.Context.RMUser.IsAllowedEx(FormBase.RMO_LOOKUP, FormBase.RMO_ADMIN_TRACKING_LOOKUP))
                    base.AddKillNode("lookupux");

                object result = null;
                this.RequestData.SysExData.TryGetMember("isTempAccess", out result);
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
                    if (pIPer != null)
                    {
                        bRet &= pIPer.Validate();
                        foreach (System.Collections.DictionaryEntry objError in this.objAdm.Context.ScriptValidationErrors)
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