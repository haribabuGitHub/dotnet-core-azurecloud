using System;
using Claims.Common;
using Claims.ExceptionTypes;
using System.Xml;
using System.Xml.Linq;
using Claims.Db; //psetia2 JIRA-19729 -admintracking 
using Claims.Cache;
using Microsoft.AspNetCore.Hosting;
//Created: 05.10.2004
//Author: BSB
namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for SupplementalField.
    /// </summary>
#pragma warning disable S1210 // "Equals" and the comparison operators should be overridden when implementing "IComparable"
    public class SupplementalField : DataRoot, IDataModel, IComparable
#pragma warning restore S1210 // "Equals" and the comparison operators should be overridden when implementing "IComparable"
    {
        internal SupplementalField(bool isLocked, Context context) : base(isLocked, context) { Initialize(); }
        private void Initialize()
        {
            //Nothing to do here.
        }

        public static string SuppTableName
        {
            get;
            set;
        }

        private int m_FieldId;//FIELD_ID
        private string m_Caption;//USER_PROMPT
        private string m_FieldName;// SYS_FIELD_NAME
        private SupplementalFieldTypes m_FieldType;//FIELD_TYPE
        private int m_FieldSize;//FIELD_SIZE
        private bool m_Required;//REQUIRED_FLAG
        private bool m_IsSearchable;//REQUIRED_FLAG
        private bool m_Lookup;//LOOKUP_FLAG
        private string m_Format;//PATTERN
        private int m_CodeFileId;// CODE_FILE_ID
        private int m_SelectedCurrency;// CURRENCY_CODE
        private string m_AssocField = "";//ASSOC_FIELD
        private bool m_GrpAssocFlag;//GRP_ASSOC_FLAG
        private object m_Value;  // Field value from Supplemental table
        private int m_SeqNum;  // Sequence Number from Supp Dictionary
        private DataSimpleList m_Values;   // JP 4/30/2002   Support for true-multicode,state,entity
        private string m_AssocCodes = "";
        private bool m_NetVisibleFlag;//RISKMASTER.Net visibility flag
        private const string ACDELIMITER = "|";
        private int m_multiselect;
        private int m_usergroups;
        private int m_iAdminTableId;
        private string m_sAdminTrackTableName;
        private string m_sAdminTrackDisplayFld;
        private int m_WebLinkId;
        private IWebHostEnvironment webHostEnvironment;

        internal SupplementalField CopyTo(SupplementalField objSupp)
        {
            objSupp.DesignMode = true;
            objSupp.AssocField = this.AssocField;
            objSupp.AssocCodes = this.AssocCodes;
            objSupp.HTMLContents = this.HTMLContents;
            objSupp.Caption = this.Caption;
            objSupp.CodeFileId = this.CodeFileId;
            objSupp.SelectedCurrencyType = m_SelectedCurrency;
            objSupp.SetFieldId(this.FieldId);
            objSupp.FieldName = this.FieldName;
            objSupp.FieldSize = this.FieldSize;
            objSupp.FieldType = this.FieldType;
            objSupp.Format = this.Format;
            objSupp.Lookup = this.Lookup;
            objSupp.Required = this.Required;
            objSupp.IsSearchable = this.IsSearchable;
            objSupp.SetGrpAssocFlag(this.GrpAssocFlag);
            objSupp.NetVisibleFlag = (this.NetVisibleFlag);
            objSupp.SeqNum = (this.SeqNum);
            //psetia2 JIRA 19729-admin tracking start
            objSupp.AdminTableId = this.AdminTableId;
            objSupp.AdminTrackDisplayFld = this.AdminTrackDisplayFld;
            objSupp.AdminTrackTableName = this.AdminTrackTableName;
            objSupp.WebLinkId = this.WebLinkId;//WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
            objSupp.DesignMode = false;
            objSupp.DataChanged = false;
            objSupp.m_AssocCodes = this.m_AssocCodes;
            objSupp.m_ViewXML = this.m_ViewXML;
            objSupp.m_usergroups = this.UserGroups;
            objSupp.m_multiselect = this.Multiselect;
            objSupp.IsHtmlConfigurable = this.IsHtmlConfigurable;
            objSupp.webHostEnvironment = this.webHostEnvironment;
            if (!objSupp.IsKeyValue)
                objSupp.Visible = true;
            return objSupp;

        }

        private XmlDocument m_ViewXML = null;
        public XmlDocument ViewXML
        {
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
            get
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
            {
                if (m_ViewXML != null)
                    return m_ViewXML;
                XmlDocument objXML = new XmlDocument();
                XmlElement objXMLElem = objXML.CreateElement("control");
                string sGroupAssoc = "";
                if (m_AssocField != "" && m_AssocCodes != "")
                {
                    sGroupAssoc = string.Concat(m_AssocField, ":", m_AssocCodes);
                }

                if (SuppType == "suppgroup")
                {
                    objXMLElem.SetAttribute("name", "supp_" + FieldName.ToLower());
                    objXMLElem.SetAttribute("fieldtype", "supplementalfield");
                }
                else
                    objXMLElem.SetAttribute("name", FieldName.ToLower());

                objXMLElem.SetAttribute("title", Caption);

                if (sGroupAssoc != "")
                    objXMLElem.SetAttribute("GroupAssoc", sGroupAssoc);

                m_SeqNum %= 32767;

                objXMLElem.SetAttribute("tabindex", SeqNum.ToString());
                if (SuppTableName != "FUNDS_TRANS_SPLIT_SUPP")
                {
                    objXMLElem.SetAttribute("class", "half");
                }
                else
                {
                    objXMLElem.SetAttribute("class", "popuprow");
                }

                objXMLElem.SetAttribute("ref", string.Concat("/Instance/*/Supplementals/", XmlConvert.EncodeName(this.FieldName.ToUpper())));
                if (Required)
                    objXMLElem.SetAttribute("required", "yes");

                int iGlossarytype;
                switch (FieldType)
                {
                    case SupplementalFieldTypes.SuppTypePrimaryKey:
                    case SupplementalFieldTypes.SuppTypeSecondaryKey:
                        objXMLElem.SetAttribute("type", "id");
                        break;
                    case SupplementalFieldTypes.SuppTypeCode:
                        objXMLElem.SetAttribute("type", "code");
                        objXMLElem.SetAttribute("codetable", Context.LocalCache.GetTableName(CodeFileId).Replace("'", "\\'"));
                        break;
                    case SupplementalFieldTypes.SuppTypeCurrency:
                        objXMLElem.SetAttribute("type", "currency");
                        if (Conversion.ConvertStrToBool(Context.InternalSettings.SysSettings.UseMultiCurrency.ToString()))
                        {
                            objXMLElem.SetAttribute("currencyCode", Context.LocalCache.GetShortCode(this.SelectedCurrencyType));

                        }
                        else
                        {
                            objXMLElem.SetAttribute("currencyCode", Context.LocalCache.GetShortCode(Context.InternalSettings.SysSettings.BaseCurrencyType));
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeDate:
                        objXMLElem.SetAttribute("type", "date");
                        break;
                    case SupplementalFieldTypes.SuppTypeEntity:
                        string sTableName;
                        using (LocalCache objLocalCache = new LocalCache(Context.DbConn.ConnectionString, Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings))
                            if (Conversion.EntityTableIdToOrgTableName(this.CodeFileId) != "")
                            {
                                sTableName = objLocalCache.GetTableName(this.CodeFileId);
                                objXMLElem.SetAttribute("SupTitle", sTableName);
                                objXMLElem.SetAttribute("type", "orgh");
                                objXMLElem.SetAttribute("orglevel", sTableName);
                            }
                            else if (objLocalCache.GetGlossaryType(this.CodeFileId) == 11)
                            {
                                sTableName = objLocalCache.GetTableName(this.CodeFileId);
                                objXMLElem.SetAttribute("SupTitle", sTableName);
                                objXMLElem.SetAttribute("type", "customhierarchy");
                                objXMLElem.SetAttribute("orglevel", sTableName);
                            }
                            else
                            {
                                objXMLElem.SetAttribute("type", "eidlookup");
                            }

                        objXMLElem.SetAttribute("tableid", Context.LocalCache.GetTableName(CodeFileId).Replace("'", "\\'"));
                        const string EMPLOYEE = "EMPLOYEE";
                        const string EMPLOYEES = "EMPLOYEES";
                        if (objXMLElem.Attributes["type"].Value.CompareTo("eidlookup") == 0 && objXMLElem.Attributes["tableid"].Value.CompareTo(EMPLOYEES) == 0)
                        {
                            objXMLElem.Attributes["tableid"].Value = EMPLOYEE;
                            objXMLElem.SetAttribute("viewid", "-1");
                        }

                        objXMLElem.SetAttribute("entityNev", "1");
                        iGlossarytype = Context.LocalCache.GetGlossaryType(CodeFileId);
                        if (iGlossarytype == 4)
                        {
                            objXMLElem.SetAttribute("entitytype", "entitymaint");
                        }
                        else if (iGlossarytype == 7)
                        {
                            objXMLElem.SetAttribute("entitytype", objXMLElem.Attributes["tableid"] != null && objXMLElem.Attributes["tableid"].Value.CompareTo(EMPLOYEE) == 0 ? "employee" : "people");
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeFreeText:
                        objXMLElem.SetAttribute("type", "textml");
                        break;
                    case SupplementalFieldTypes.SuppTypeEmail:
                        objXMLElem.SetAttribute("type", "email");
                        break;
                    case SupplementalFieldTypes.SuppTypeMemo:
                        if (CodeFileId != 0)
                        {
                            objXMLElem.SetAttribute("type", "freecode");
                            objXMLElem.SetAttribute("codetable", Context.LocalCache.GetTableName(CodeFileId).Replace("'", "\\'"));
                        }
                        else
                        {
                            objXMLElem.SetAttribute("type", "textml");
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeNumber:
                        objXMLElem.SetAttribute("type", "numeric");
                        break;
                    case SupplementalFieldTypes.SuppTypeState:
                        objXMLElem.SetAttribute("type", "code");
                        objXMLElem.SetAttribute("codetable", "states");
                        break;
                    case SupplementalFieldTypes.SuppTypeText:
                        if (Format.Trim() == "###-##-####")
                            objXMLElem.SetAttribute("type", "ssn");
                        else if (Format.Trim() == "(###) ###-####   Ext. #####" ||
                            Format.Trim() == "(###) ###-####")
                            objXMLElem.SetAttribute("type", "phone");
                        else if (Format.Trim() == "#####-####")
                            objXMLElem.SetAttribute("type", "zip");
                        else
                        {
                            objXMLElem.SetAttribute("type", "text");
                            objXMLElem.SetAttribute("maxlength", FieldSize.ToString());
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeTime:
                        objXMLElem.SetAttribute("type", "time");
                        break;
                    case SupplementalFieldTypes.SuppTypeClaimLookup:
                        objXMLElem.SetAttribute("type", "claimnumberlookup");
                        break;
                    case SupplementalFieldTypes.SuppTypeEventLookup:
                        objXMLElem.SetAttribute("type", "eventnumberlookup");
                        break;
                    case SupplementalFieldTypes.SuppTypeVehicleLookup:
                        objXMLElem.SetAttribute("type", "SuppTypeVehicleLookup");
                        break;
                    case SupplementalFieldTypes.SuppTypePolicyTrackingLookup:
                        objXMLElem.SetAttribute("type", "SuppTypePolicyTrackingLookup");
                        break;
                    case SupplementalFieldTypes.SuppTypePolicyManagementLookup:
                        objXMLElem.SetAttribute("type", "SuppTypePolicyManagementLookup");
                        break;
                    case SupplementalFieldTypes.SuppTypeMultiCode:
                        objXMLElem.SetAttribute("type", "codelist");
                        objXMLElem.SetAttribute("codetable", Context.LocalCache.GetTableName(CodeFileId).Replace("'", "\\'"));
                        if (IsSearchable)
                        {
                            objXMLElem.SetAttribute("searchable", "yes");
                        }

                        break;
                    case SupplementalFieldTypes.SuppTypeMultiState:
                        objXMLElem.SetAttribute("type", "codelist");
                        objXMLElem.SetAttribute("codetable", Context.LocalCache.GetTableName(Context.LocalCache.GetTableId("STATES")).Replace("'", "\\'"));
                        break;
                    case SupplementalFieldTypes.SuppTypeMultiEntity:
                        objXMLElem.SetAttribute("type", "entitylist");
                        objXMLElem.SetAttribute("tableid", CodeFileId.ToString());
                        if (!string.IsNullOrEmpty(Conversion.EntityTableIdToOrgTableName(this.CodeFileId)))
                        {
                            objXMLElem.SetAttribute("orglevel", Context.LocalCache.GetTableName(this.CodeFileId));
                        }
                        const string EMPLOYEE_CODE = "1060";
                        if (objXMLElem.Attributes["tableid"].Value.CompareTo(EMPLOYEE_CODE) == 0)
                        {
                            objXMLElem.Attributes["tableid"].Value = EMPLOYEE;
                            objXMLElem.SetAttribute("viewid", "-1");
                        }

                        objXMLElem.SetAttribute("entityNev", "1");
                        iGlossarytype = Context.LocalCache.GetGlossaryType(CodeFileId);
                        if (iGlossarytype == 4)
                        {
                            objXMLElem.SetAttribute("entitytype", "entitymaint");
                        }
                        else if (iGlossarytype == 7)
                        {
                            objXMLElem.SetAttribute("entitytype", objXMLElem.Attributes["tableid"] != null && objXMLElem.Attributes["tableid"].Value.CompareTo(EMPLOYEE) == 0 ? "employee" : "people");
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeGrid:
                        string xmlID = string.Concat("supp_", FieldName.ToLower().Trim(), "_value");
                        objXMLElem.SetAttribute("type", "ZapatecGrid");
                        if (GridXML != null)
                            objXMLElem.SetAttribute("gridXML", GridXML.InnerXml);
                        objXMLElem.SetAttribute("valueXML", xmlID);
                        objXMLElem.SetAttribute("minRows", MinRows);
                        objXMLElem.SetAttribute("maxRows", MaxRows);
                        break;
                    case SupplementalFieldTypes.SuppHistoryGrid:
                        string xmlIDSHG = "supp_" + FieldName.ToLower().Trim() + "_value";
                        objXMLElem.SetAttribute("type", "ZapatecHistoryGrid");
                        if (GridXML != null)
                            objXMLElem.SetAttribute("gridXML", GridXML.InnerXml);
                        objXMLElem.SetAttribute("valueXML", xmlIDSHG);
                        objXMLElem.SetAttribute("minRows", MinRows);
                        objXMLElem.SetAttribute("maxRows", MaxRows);
                        break;
                    case SupplementalFieldTypes.SuppTypeCheckBox:
                        objXMLElem.SetAttribute("type", "checkbox");
                        break;
                    case SupplementalFieldTypes.SuppTypeUserLookup:
                        objXMLElem.SetAttribute("type", "UserLookup");
                        objXMLElem.SetAttribute("multiselect", Multiselect.ToString());
                        objXMLElem.SetAttribute("usergroups", UserGroups.ToString());
                        break;
                    case SupplementalFieldTypes.SuppTypeHTML:
                        objXMLElem.SetAttribute("type", "htmltext");
                        if (this.IsHtmlConfigurable)
                        {
                            objXMLElem.SetAttribute("fieldtype", "configurablesupphtmlfield");
                        }
                        else
                        {
                            objXMLElem.SetAttribute("fieldtype", "supphtmlfield");
                        }

                        break;
                    case SupplementalFieldTypes.SuppTypeHyperlink:
                        objXMLElem.SetAttribute("type", "SuppTypeHyperlink");
                        if (WebLinkId != 0)
                        {
                            string[] arrData = Context.LocalCache.GetHyperlinkByWebLinkId(WebLinkId);
                            objXMLElem.SetAttribute("Text", arrData[0]);//For the HyperLink text which is retrieved from SYS_SETTING table

                            string[] arrURLData = Context.LocalCache.GetWebLinkDataBySuppFieldId(FieldId);
                            if (arrURLData[1] != null && arrURLData.Length != 0)
                            {
                                if (arrURLData[1].Contains("<DATE>"))
                                {
                                    arrURLData[1] = arrURLData[1].Replace("<DATE>", System.DateTime.Now.ToString("yyyyMMddHHmmss"));
                                }
                                if (arrURLData[1].ToString().Contains("@FORMAT("))
                                {
                                    int iEndIndex = 0;
                                    string sParam = null;
                                    int iTemp = 0;
                                    string[] sArg = null;
                                    sParam = arrURLData[1].ToString()[arrURLData[1].ToString().IndexOf("@FORMAT(")..];
                                    iTemp = sParam.IndexOf("(");
                                    iEndIndex = sParam.IndexOf(")@");
                                    sArg = (sParam.Substring(iTemp + 1, iEndIndex - iTemp - 1)).Split(',');
                                    string sTemp = null;


                                    if (sArg[1].Contains("hh:mm:ss"))
                                    {
                                        if (!string.IsNullOrEmpty(sArg[0]))
                                            sTemp = Conversion.GetDBTimeFormat(sArg[0], "hh:mm:ss");
                                        else
                                            sTemp = System.DateTime.Now.ToShortTimeString();
                                    }
                                    else if (sArg[1].Contains("mm/dd/yyyy"))
                                    {
                                        if (!string.IsNullOrEmpty(sArg[0]))
                                            sTemp = Conversion.GetDBDateFormat(sArg[0], "MM/dd/yyyy");
                                        else
                                            sTemp = System.DateTime.Now.ToShortDateString();
                                    }
                                    else if (sArg[1].Contains("####0.00"))
                                    {

                                        sTemp = Conversion.GetCurrencyFormat(Conversion.ConvertStrToDouble(sArg[0]))[1..];

                                    }

                                    arrURLData[1] = arrURLData[1].Replace(sParam.Substring(0, iEndIndex + 2), sTemp);
                                }
                            }

                            objXMLElem.SetAttribute("NavigateURL", arrURLData[1]); //WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
                        }
                        break;
                    case SupplementalFieldTypes.SuppTypeAttachmentIC:
                        objXMLElem.SetAttribute("type", "SuppTypeAttachmentIC");
                        objXMLElem.SetAttribute("tableid", CodeFileId.ToString());
                        iGlossarytype = Context.LocalCache.GetGlossaryType(CodeFileId);
                        if (iGlossarytype == 4)
                            objXMLElem.SetAttribute("entitytype", "entitymaint");
                        else if (iGlossarytype == 7)
                        {
                            objXMLElem.SetAttribute("entitytype", objXMLElem.Attributes["tableid"] != null && objXMLElem.Attributes["tableid"].Value.CompareTo(EMPLOYEE) == 0 ? "employee" : "people");
                        }

                        objXMLElem.SetAttribute("entityNev", "1");
                        break;
                    case SupplementalFieldTypes.SuppTypeProgressNoteIC:
                        this.IsHtmlConfigurable = true;
                        objXMLElem.SetAttribute("type", "SuppTypeProgressNoteIC");
                        objXMLElem.SetAttribute("fieldtype", "configurablesupphtmlfield");

                        break;
                    case SupplementalFieldTypes.SuppTypeMultiEntityIC:
                        objXMLElem.SetAttribute("type", "SuppTypeMultiEntityIC");
                        objXMLElem.SetAttribute("tableid", CodeFileId.ToString());
                        string tableName = Context.LocalCache.GetTableName(CodeFileId);
                        //Start by Shivendu for MITS 14619
                        const string EMPLOYEE_CODE1 = "EMPLOYEES";
                        string EMPLOYEE1 = "EMPLOYEE";
                        const string DRIVER_CODE = "DRIVERS";
                        string DRIVER = "DRIVER";
                        const string CLAIMANT_CODE = "CLAIMANTS";
                        string CLAIMANT = "CLAIMANT";
                        const string MEDSTAFF_CODE1 = "MEDICAL_STAFF";
                        string MedStaff = "MEDSTAFF";
                        const string PATIENT_CODE1 = "PATIENTS";
                        string Patient = "PATIENT";
                        const string PHYSICIAN_CODE1 = "PHYSICIANS";
                        string physician = "PHYSICIAN";
                        const string WITNESS_CODE1 = "WITNESS";
                        string witness = "WITNESS";
                        const string OTHER_PEOPLE_CODE = "OTHER_PEOPLE";
                        string OTHERPEOPLE = "OTHERPEOPLE";

                        objXMLElem.SetAttribute("entityNev", "1");

                        if (string.Equals(tableName, EMPLOYEE_CODE1))
                        {
                            objXMLElem.Attributes["tableid"].Value = EMPLOYEE1;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", EMPLOYEE1);

                        }
                        else if (string.Equals(tableName, DRIVER_CODE))
                        {
                            objXMLElem.Attributes["tableid"].Value = DRIVER;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", DRIVER);
                        }
                        else if (string.Equals(tableName, OTHER_PEOPLE_CODE))
                        {
                            objXMLElem.Attributes["tableid"].Value = OTHERPEOPLE;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", OTHERPEOPLE);
                        }
                        else if (string.Equals(tableName, CLAIMANT_CODE))
                        {
                            objXMLElem.Attributes["tableid"].Value = CLAIMANT;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", CLAIMANT);
                        }
                        else if (string.Equals(tableName, MEDSTAFF_CODE1))
                        {
                            objXMLElem.Attributes["tableid"].Value = MedStaff;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", MedStaff);
                        }
                        else if (string.Equals(tableName, PHYSICIAN_CODE1))
                        {
                            objXMLElem.Attributes["tableid"].Value = physician;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", physician);
                        }
                        else if (string.Equals(tableName, PATIENT_CODE1))
                        {
                            objXMLElem.Attributes["tableid"].Value = Patient;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", Patient);
                        }
                        else if (string.Equals(tableName, WITNESS_CODE1))
                        {
                            objXMLElem.Attributes["tableid"].Value = witness;
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", witness);
                        }
                        else
                        {
                            objXMLElem.Attributes["tableid"].Value = "entitymaint";
                            objXMLElem.SetAttribute("viewid", "-1");
                            objXMLElem.SetAttribute("entitytype", "entitymaint");
                        }

                        objXMLElem.SetAttribute("entityNev", "1");
                        break;
                    //WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
                    //psetia2 JIRA 19729-admin tracking start
                    case SupplementalFieldTypes.SuppTypeAdminTrackingLookup:
                        objXMLElem.SetAttribute("type", "SuppTypeAdminTrackingLookup");
                        objXMLElem.SetAttribute("admintable", AdminTableId.ToString());
                        objXMLElem.SetAttribute("admintrackdisplayfield", AdminTrackDisplayFld);
                        objXMLElem.SetAttribute("admintracktablename", AdminTrackTableName);
                        objXMLElem.SetAttribute("dataid", string.Empty);
                        break;
                    //psetia2 JIRA 19729-admin tracking end
                    default:
                        objXMLElem.SetAttribute("type", "text");
                        // vaibhav : has added the maxlength attribute to take care the fieldsize.
                        objXMLElem.SetAttribute("maxlength", FieldSize.ToString());
                        break;
                }
                objXML.AppendChild(objXMLElem);
                m_ViewXML = objXML;
                return objXML;
            }
        }
        public bool IsHtmlConfigurable { get; set; }
        private string _HTMLContents = string.Empty;
        // Property made public so that projects outside datamodel can also use this property
        public string HTMLContents
        {
            get { return _HTMLContents; }
            set
            {
                if (value != _HTMLContents)
                {
                    _HTMLContents = value;
                    base.DataChanged = true;
                }
            }
        }

        //asharma326 JIRA# 6422 Ends
        internal string SerializeObject()
        {
            var IsHTMLContent = false;
            XmlDocument dom = new XmlDocument();
            ExtendedTypeAttribute ext = null;
            string sEncodedXmlFieldName = XmlConvert.EncodeName(this.FieldName.ToUpper());
            LocalCache objLocalCache = new LocalCache(Context.DbConn.ConnectionString, Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings);

            XmlElement xmlElem;
            switch (this.FieldType)
            {
                case SupplementalFieldTypes.SuppTypeCode:
                case SupplementalFieldTypes.SuppTypeState:
                    ext = new ExtendedTypeAttribute(RMExtType.Code, Context.LocalCache.GetTableName(this.CodeFileId));
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    break;
                case (SupplementalFieldTypes.SuppTypeEntity):
                    if (Conversion.EntityTableIdToOrgTableName(this.CodeFileId) != "")
                        ext = new ExtendedTypeAttribute(RMExtType.OrgH, Context.LocalCache.GetTableName(this.CodeFileId));
                    else if (objLocalCache.GetGlossaryType(this.CodeFileId) == 11)
                        ext = new ExtendedTypeAttribute(RMExtType.CustomHierarcy, Context.LocalCache.GetTableName(this.CodeFileId));
                    else
                        ext = new ExtendedTypeAttribute(RMExtType.Entity, Context.LocalCache.GetTableName(this.CodeFileId));

                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    break;
                case SupplementalFieldTypes.SuppTypeMultiCode:
                case SupplementalFieldTypes.SuppTypeMultiState:
                    ext = new ExtendedTypeAttribute(RMExtType.CodeList, Context.LocalCache.GetTableName(this.CodeFileId));
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Values));
                    xmlElem = dom.DocumentElement;
                    break;
                case (SupplementalFieldTypes.SuppTypeMultiEntity):
                case (SupplementalFieldTypes.SuppTypeMultiEntityIC):
                    ext = new ExtendedTypeAttribute(RMExtType.EntityList, Context.LocalCache.GetTableName(this.CodeFileId));
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Values));
                    xmlElem = dom.DocumentElement;
                    break;
                case SupplementalFieldTypes.SuppTypeUserLookup:
                    ext = new ExtendedTypeAttribute(RMExtType.SysUser, this.UserGroups == 0 ? "RM_SYS_USERS" : "RM_SYS_GROUPS", this.Multiselect == -1);
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Values));
                    xmlElem = dom.DocumentElement;
                    break;
                case (SupplementalFieldTypes.SuppTypeHTML):
                case (SupplementalFieldTypes.SuppTypeProgressNoteIC):

                    IsHTMLContent = true;
                    dom.LoadXml(base.SerializeScalar(null, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    break;
                case (SupplementalFieldTypes.SuppTypeHyperlink):
                    string[] arrData = Context.LocalCache.GetHyperlinkByWebLinkId(this.WebLinkId);
                    if (this.Value == null)
                        this.Value = arrData[1];
                    ext = new ExtendedTypeAttribute(RMExtType.Hyperlink, "");//need to add weblinkid property and get its value from DB
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    break;
                case (SupplementalFieldTypes.SuppTypeAdminTrackingLookup):
                    string val = GetAdminTableDetails(this.AdminTrackTableName, this.AdminTrackDisplayFld);
                    string sID = this.Value != null ? Convert.ToString(this.Value) : string.Empty;
                    this.Value = val;
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    xmlElem.SetAttribute("dataid", sID);
                    xmlElem.SetAttribute("text", val);
                    break;
                default:
                    ext = null;
                    dom.LoadXml(base.SerializeScalar(ext, sEncodedXmlFieldName, this.Value));
                    xmlElem = dom.DocumentElement;
                    break;
            }
            xmlElem.SetAttribute("caption", this.Caption);
            xmlElem.SetAttribute("visible", this.Visible.ToString());
            xmlElem.SetAttribute("format", this.Format);
            xmlElem.SetAttribute("fieldtype", this.FieldType.ToString());
            xmlElem.SetAttribute("codefileid", this.CodeFileId.ToString());
            xmlElem.SetAttribute("currencyCode", this.SelectedCurrencyType.ToString());
            xmlElem.SetAttribute("assocfield", this.AssocField);
            xmlElem.SetAttribute("assoccodes", this.AssocCodes);
            xmlElem.SetAttribute("grpassocflag", this.GrpAssocFlag.ToString());
            xmlElem.SetAttribute("fieldid", this.FieldId.ToString());
            xmlElem.SetAttribute("fieldsize", this.FieldSize.ToString());
            if (this.IsMultiValue || this.IsUserLookup)
                xmlElem.SetAttribute("codeid", this.Values.ToString());
            xmlElem.SetAttribute("weblinkid", this.WebLinkId.ToString()); //WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
            if (IsHTMLContent)
            {
                XElement Xele = XElement.Parse(xmlElem.OuterXml);
                Xele.Value = this.HTMLContents;
                Xele.Name += "_HTMLComments";
                return xmlElem.OuterXml + Convert.ToString(Xele);
            }
            else
            {
                return xmlElem.OuterXml;
            }
        }
        //psetia2 JIRA 19729-admin tracking start
        private string GetAdminTableDetails(string sAdminTrackTableName, string sAdminTrackDisplayField)
        {
            string sValue = string.Empty;
            string sCode = string.Empty;
            string sDesc = string.Empty;
            if (this.Value != null && string.Compare(Convert.ToString(this.Value), "0") != 0 && !string.IsNullOrEmpty(Convert.ToString(this.Value)))
            {
                string SQL = String.Format("SELECT {0} FROM {1} WHERE {1}_ID='{2}'", sAdminTrackDisplayField, sAdminTrackTableName, this.Value);
                sValue = DbFactory.ExecuteAsType<string>(Context.DbConnLookup.ConnectionString, SQL);

                SQL = String.Format("SELECT FIELD_TYPE FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = '{0}' AND SYS_FIELD_NAME='{1}'", sAdminTrackTableName, sAdminTrackDisplayField);
                int iFldType = DbFactory.ExecuteAsType<int>(Context.DbConnLookup.ConnectionString, SQL);
                LocalCache objCache = new LocalCache(Context.DbConnLookup.ConnectionString, Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings);
                switch ((SupplementalFieldTypes)iFldType)
                {
                    case SupplementalFieldTypes.SuppTypeText:
                        break;
                    case SupplementalFieldTypes.SuppTypeNumber:
                        break;
                    case SupplementalFieldTypes.SuppTypeCurrency:
                        double dValue;
                        Double.TryParse(sValue, out dValue);
                        sValue = String.Format("{0:c}", dValue);
                        break;
                    case SupplementalFieldTypes.SuppTypeDate:
                        sValue = Conversion.ToDate(sValue, objCache.LanguageCode, Context.ClientId, Context.Configuration, Context.ConnectionStrings, Context.RMUser.AuthToken);
                        break;
                    case SupplementalFieldTypes.SuppTypeTime:
                        sValue = Conversion.GetTime(sValue);
                        break;
                    case SupplementalFieldTypes.SuppTypeCode:
                        objCache.GetCodeInfo(Conversion.ConvertStrToInteger(sValue), ref sCode, ref sDesc);
                        sValue = string.Format("{0}: {1}", sCode, sDesc);
                        break;
                    case SupplementalFieldTypes.SuppTypeState:
                        objCache.GetStateInfo(Conversion.ConvertStrToInteger(sValue), ref sCode, ref sDesc);
                        sValue = string.Format("{0}: {1}", sCode, sDesc);
                        break;
                    case SupplementalFieldTypes.SuppTypeEntity:
                        sValue = objCache.GetEntityLastFirstName(Conversion.ConvertStrToInteger(sValue));
                        break;
                    default:
                        break;
                }

                objCache?.Dispose();
            }

            return sValue;
        }
        //psetia2 JIRA 19729-admin tracking end
        public void AddAssocCode(int l) { m_AssocCodes += ACDELIMITER + l + ACDELIMITER; }
        public void ClearAssocCodes() { m_AssocCodes = ""; }
        public bool IsAssocCode(int l)
        {
            string s = ACDELIMITER + l + ACDELIMITER;
            return (m_AssocCodes.IndexOf(s) >= 0);
        }
        public void RemoveAssocCode(int l)
        {
            string s = ACDELIMITER + l + ACDELIMITER;
#pragma warning disable S2201 // Return values from functions without side effects should not be ignored
            m_AssocCodes.Replace(s, "");
#pragma warning restore S2201 // Return values from functions without side effects should not be ignored
        }
        public int FieldId { get { return m_FieldId; } }
        internal void SetFieldId(int Value)
        {
            if (DesignMode)
            {
                m_FieldId = Value;
                base.DataChanged = true;
            }
            else
                throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
        }
        public string Caption
        {
            get { return m_Caption; }
            set
            {
                if (DesignMode)
                {
                    if (value != m_Caption)
                    {
                        m_Caption = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public string FieldName
        {
            get { return m_FieldName; }
            set
            {
                if (DesignMode)
                {
                    if (value != m_FieldName)
                    {
                        m_FieldName = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        public SupplementalFieldTypes FieldType
        {
            get
            {
                return m_FieldType;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_FieldType)
                    {
                        m_FieldType = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        public int FieldSize
        {
            get
            {
                return m_FieldSize;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_FieldSize)
                    {
                        m_FieldSize = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public int SeqNum
        {
            get
            {
                return m_SeqNum;
            }
            set
            {
                if (DesignMode)
                {
                    m_SeqNum = value;
                    base.DataChanged = true;
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        //sharishkumar Jira 6415 starts
        public int Multiselect
        {
            get
            {
                return m_multiselect;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_multiselect)
                    {
                        m_multiselect = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public int UserGroups
        {
            get
            {
                return m_usergroups;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_usergroups)
                    {
                        m_usergroups = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        //sharishkumar Jira 6415 ends

        public bool GrpAssocFlag { get { return m_GrpAssocFlag; } }
        internal void SetGrpAssocFlag(bool Value) { m_GrpAssocFlag = Value; }
        public bool Required
        {
            get
            {
                return m_Required;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_Required)
                    {
                        m_Required = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        public bool Lookup
        {
            get
            {
                return m_Lookup;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_Lookup)
                    {
                        m_Lookup = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public string Format
        {
            get
            {
                return m_Format;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_Format)
                    {
                        m_Format = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        public object Value
        {
            get
            {
                if (this.IsKeyValue ||
                    FieldType == SupplementalFieldTypes.SuppTypeCode ||
                    FieldType == SupplementalFieldTypes.SuppTypeEntity ||
                    FieldType == SupplementalFieldTypes.SuppTypeState)
                    try { return Conversion.ConvertObjToInt(m_Value, this.Context.ClientId); }
                    catch { return 0; }
                else if (FieldType == SupplementalFieldTypes.SuppTypeNumber ||
                         FieldType == SupplementalFieldTypes.SuppTypeCurrency)
                    try { return Conversion.ConvertObjToDouble(m_Value, this.Context.ClientId); }
                    catch { return 0.0; }
                return m_Value;
            }
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
            set
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
            {
                object oTmp = null;


                //BSB Implement Text Trimming.
                if (this.FieldType == SupplementalFieldTypes.SuppTypeText && value != null && value.ToString().Length > this.FieldSize)
                    value = value.ToString().Substring(0, this.FieldSize);

                // Conversion to the right type
                if (this.FieldType == SupplementalFieldTypes.SuppTypeDate)
                    oTmp = Conversion.GetDate(value == null ? "" : value.ToString());
                else if (this.FieldType == SupplementalFieldTypes.SuppTypeTime)
                    oTmp = Conversion.GetTime(value == null ? "" : value.ToString());
                else if (FieldType == SupplementalFieldTypes.SuppTypeCode ||
                    FieldType == SupplementalFieldTypes.SuppTypeEntity ||
                    FieldType == SupplementalFieldTypes.SuppTypeState)
                    try { oTmp = Int32.Parse(value == null || string.IsNullOrEmpty(value.ToString()) ? "0" : value.ToString()); }
                    catch
                    {
                        // Don't Throw.
                    }
                else if (this.FieldType == SupplementalFieldTypes.SuppTypeCurrency ||
                        this.FieldType == SupplementalFieldTypes.SuppTypeNumber)
                    try { oTmp = Conversion.ConvertStrToDouble(value == null ? "0" : value.ToString()); }
                    catch
                    {
                        // Don't Throw.
                    }
                else if (this.FieldType == SupplementalFieldTypes.SuppTypeCheckBox)
                    try { oTmp = Int32.Parse(value == null || string.IsNullOrEmpty(value.ToString()) || string.Equals(value.ToString(), "0") || string.Equals(value.ToString(), "False", StringComparison.InvariantCultureIgnoreCase) ? "0" : "-1"); }
                    catch
                    {
                        // Don't Throw.
                    }
                else
                    oTmp = value;

                if ((oTmp == null ? "" : oTmp.ToString()) != (m_Value == null ? "" : m_Value.ToString()))
                {
                    m_Value = oTmp;
                    base.DataChanged = true;
                }
            }
        }


        // JP 4/30/2002   BEGIN    Support for true-multi valued supp fields (code,state,entity)
        public DataSimpleList Values
        {
            get
            {
                if (m_Values == null)
                    m_Values = Context.Factory.GetDataModelObject("DataSimpleList", true) as DataSimpleList;
                return m_Values;
            }
        }

        override public bool DataChanged
        {
            get
            {
                if (m_Values == null)
                    return base.DataChanged;
                else
                    return base.DataChanged || m_Values.DataChanged;
            }
            set
            {
                base.DataChanged = value;
                if (m_Values != null)
                    m_Values.DataChanged = value;
            }
        }
        internal override void LockDataChangedFlag()
        {
            base.LockDataChangedFlag();
            if (m_Values != null)
                m_Values.LockDataChangedFlag();
        }
        internal override void UnlockDataChangedFlag()
        {
            base.UnlockDataChangedFlag();
            if (m_Values != null)
                m_Values.LockDataChangedFlag();
        }

        public bool DesignMode { get; set; }
        public int CodeFileId
        {
            get
            {
                return m_CodeFileId;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_CodeFileId)
                    {
                        m_CodeFileId = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public int SelectedCurrencyType
        {
            get
            {
                return m_SelectedCurrency;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_SelectedCurrency)
                    {
                        m_SelectedCurrency = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        public bool IsSearchable
        {
            get
            {
                return m_IsSearchable;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_IsSearchable)
                    {
                        m_IsSearchable = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        //psetia2-RMA-19729-admin tracking start
        public int AdminTableId
        {
            get
            {
                return m_iAdminTableId;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_iAdminTableId)
                    {
                        m_iAdminTableId = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }
        public string AdminTrackTableName
        {
            get
            {
                return m_sAdminTrackTableName;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_sAdminTrackTableName)
                    {
                        m_sAdminTrackTableName = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }
        public string AdminTrackDisplayFld
        {
            get
            {
                return m_sAdminTrackDisplayFld;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_sAdminTrackDisplayFld)
                    {
                        m_sAdminTrackDisplayFld = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }
        //psetia2-RMA-19729-admin tracking end

        public string AssocField
        {
            get
            {
                return m_AssocField;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_AssocField)
                    {
                        m_AssocField = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }

        //-- ABhateja, 08.08.2006, MITS 7627 -START-
        public string AssocCodes
        {
            get
            {
                return m_AssocCodes;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_AssocCodes)
                    {
                        m_AssocCodes = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }
        }
        //-- ABhateja, 08.08.2006, MITS 7627 -END-
        public bool Visible { get; set; }
        public bool IsMultiValue
        {
            get
            {
                return (this.FieldType == SupplementalFieldTypes.SuppTypeMultiCode ||
                    this.FieldType == SupplementalFieldTypes.SuppTypeMultiEntity ||
                    this.FieldType == SupplementalFieldTypes.SuppTypeMultiState);

            }
        }

        // npadhy Jirs 6415 - Need to support User/group Lookup
        public bool IsUserLookup
        {
            get
            {
                return (this.FieldType == SupplementalFieldTypes.SuppTypeUserLookup);
            }
        }
        //asharma326 JIRA# 6422 Starts 
        internal bool IsHTMLValue
        {
            get
            {
                return (this.FieldType == SupplementalFieldTypes.SuppTypeHTML);
            }
        }
        //asharma326 JIRA# 6422 Ends
        //WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
        public int WebLinkId
        {
            get
            {
                return m_WebLinkId;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_WebLinkId)
                    {
                        m_WebLinkId = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }
        //WWIG GAP20A - agupta298 - MITS 36804 - JIRA - 4691
        public bool IsKeyValue
        {
            get
            {
                return (this.FieldType == SupplementalFieldTypes.SuppTypePrimaryKey ||
                    this.FieldType == SupplementalFieldTypes.SuppTypeSecondaryKey);
            }
        }

        internal bool IsAssociatedCode(DataObject parent)
        {
            return IsAssociatedCode(parent, "");
        }

        internal bool IsAssociatedCode(DataObject parent, string LOB)
        {
            string sClaimLOB = "";
            //Raman 08/26/2009 : MITS 17702
            //Adding null check
            if (this.AssocField.Split('.').Length < 2)
                return false;
            string sFieldName = this.AssocField.Split('.')[1];
            if (sFieldName.IndexOf("DEPT_EID(") >= 0)
                sFieldName = "ENTITY_ID";

            if (parent == null)
                return false;

            if (LOB != "" && LOB != null && !(parent is Claim)) //LOB filtering desired but no Claim available.
                return false;

            if (LOB != null && LOB != "")//Get Current Claim LOB for filtering.
                sClaimLOB = Context.LocalCache.GetShortCode(((parent as Claim).LineOfBusCode));

            if (LOB?.IndexOf(sClaimLOB) < 0) //LOB Filtering says the current claim is not of a proper LOB.
                return false;

            //Perform the Association Check (LOB Filter Passed or N/A)
            return this.IsAssocCode(parent.GetFieldInt(sFieldName));
        }

        private string m_sSysAdminTrackTableName;
        private string m_sSysAdminTrackDisplayFld;
        private int m_iSysAdminTableId;

        public string SysAdminTrackTableName
        {
            get
            {
                return m_sSysAdminTrackTableName;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_sSysAdminTrackTableName)
                    {
                        m_sSysAdminTrackTableName = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }

        public int SysAdminTableId
        {
            get
            {
                return m_iSysAdminTableId;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_iSysAdminTableId)
                    {
                        m_iSysAdminTableId = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }

        public string SysAdminTrackDisplayFld
        {
            get
            {
                return m_sSysAdminTrackDisplayFld;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_sSysAdminTrackDisplayFld)
                    {
                        m_sSysAdminTrackDisplayFld = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly")); //This property is currently read-only (Error 40076)
            }
        }

        public bool NetVisibleFlag
        {
            get
            {
                return m_NetVisibleFlag;
            }
            set
            {
                if (DesignMode)
                {
                    if (value != m_NetVisibleFlag)
                    {
                        m_NetVisibleFlag = value;
                        base.DataChanged = true;
                    }
                }
                else
                    throw new ReadOnlyException(Globalization.GetString("SupplementalFieldExceptionReadOnly", this.Context.ClientId)); //This property is currently read-only (Error 40076)
            }

        }

        //-- ABhateja, 08.08.2006, MITS 7627 -START-
        public string SuppType { get; set; }

        public XmlDocument SuppHTMLText { get; set; }
        public XmlDocument GridXML { get; set; }
        public string MinRows { get; set; }
        public string MaxRows { get; set; }

        //-- ABhateja, 08.08.2006, MITS 7627 -END-

        #region IComparable Members

        public int CompareTo(object obj)
        {
            SupplementalField objSupp = obj as SupplementalField;
            if (objSupp == null)
                return 0;

            if (this.SeqNum < objSupp.SeqNum)
                return -1;
            else if (this.SeqNum > objSupp.SeqNum)
                return 1;
            return 0;
        }

        #endregion
        //BSB Disconnect from Context.
        // This is used when this field instance is used in a type cache only.
        // Fixes a memory leak associated with the DM Context linkage from inside the 
        // SuppTableDefinition cache.
        internal void DeActivateForCache()
        {
            this.Context = null;//This is the only time you can set Context equal to anything and expect it to work.
            this.m_Parent = null;
            base.m_Parent = null;
        }
    }
}
