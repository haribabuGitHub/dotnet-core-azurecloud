using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Security.Encryption;
using Claims.Settings;
using Claims.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace Claims.Application.RMUtilities
{
    /// <summary>
    ///Purpose :   Implements the System Parameter form
    /// </summary>
    public class SystemParameter: UtilitiesBase 
	{
        /// <summary>
        /// Private Variable for Client Id
        /// </summary>
        private int m_iClientId = 0;
		/// <summary>
		/// Two dimensional array for the fields mapping
		/// </summary>
		private string[,] arrFields = {
			//First Tab - System Settings
			//General Parameters Tab
			{"RowId","ROW_ID"},
			{"EvPrefix","EV_PREFIX"},								
			{"EvCaptionLevel","EV_CAPTION_LEVEL"},
			{"EvIncludeYearFlag","EV_INC_YEAR_FLAG"},
			{"AutoSelectPolicy","AUTO_SELECT_POLICY"},
			{"AutoNumberVeh","AUTO_NUM_VIN"},
			{"DefaultTime","DEFAULT_TIME_FLAG"},
			{"DefaultDept","DEFAULT_DEPT_FLAG"},
			{"SmtpSvr","SMTP_SERVER"},
			{"P2Url","P2_URL"},
			{"P2Login","P2_LOGIN"},
			{"P2Pass","P2_PASS"},
			{"UseTnE","USETANDE"},
			{"RateOrgLvl","RATE_LEVEL"},
			{"BankAccount","TANDEACCT_ID"},
			{"CPUrl","CLAIMANT_PROCESS_URL"},
			{"CPUserID","CLAIMANT_PROCESS_LOGIN"},
			{"CPPass","CLAIMANT_PROCESS_PASS"},
			{"BillingFlag","USE_BILLING_FLAG"},
			{"ClaimantProcFlag","USE_CLAIMANT_PROC_FLAG"},
			{"MultipleInsurer","MULTIPLE_INSURER"}, 
			{"PolicyDropDown","POLICY_DROP_DOWN"}, 
			{"DeleteAllClaimDiaries","DELETE_ALL_CLAIM_DIARIES"},
			{"OracleCaseIns","ORACLE_CASE_INS"},  
			 {"MultipleReInsurer","MULTIPLE_REINSURER"},
			 {"UsePrgrmType","USE_PRGM_TYPE"},
			 {"UseBrokerBES","USE_BROKER_BES"},
			  {"AutoLaunchDiary","AUTO_LAUNCH_DIARY"},
			{"DefAssignedTo","DEFAULT_ASSIGNED_TO"},
            {"DenDiaries","REVIEWED_DIARIES_DEN"},
			{"AccOwnrFnds","ACC_LINK_FLAG"},
			{"SubBankAcc","USE_SUB_ACCOUNT"},
			{"AssignSubAcc","ASSIGN_SUB_ACCOUNT"},
			{"AccDepositBal","NO_SUB_DEP_CHECK"},
			{"FltrOthrPpl","FILTER_OTH_PEOPLE"},
			{"ShowResOrphns","RES_SHOW_ORPHANS"},
			{"PrvntBckDtng","PREV_RES_BACKDATING"},
			{"PrvntModfyngRes","PREV_RES_MODIFYZERO"},
			{"PrvntBelowPaidRes","PREV_RES_BELOWPAID"},
			{"UseMasterBankAcc","USE_MAST_BANK_ACCT"},
			{"UseResFilter","USE_RES_FILTER"},
            {"BillReviewFee","USE_BILL_REV_FEE"},
            {"OrgBillRevFee","ORG_BILL_REV_FEE"},
             {"OrgBillLevelEntityId","ORG_BILL_REV_FEE_EID"},
			{"ClaimLetterFlag","CLM_LTR_FLAG"}, 
			{"AutoFROIACORDFlag","AUTO_FROIACORD_FLAG"}, 
			{"PhysicianSearchFlag","HOSP_PHYS_ANY_ENT"},
			{"MasterBankAcc","WC_EMP_PREFIX"},
			{"AutoNumBankEmp","AUTO_NUM_WC_EMP"},
			{"ExcludeHolidays","EXCL_HOLIDAYS"},
			{"AllowEditWCEmp","EDIT_WC_EMP_NUM"},
			{"Shift1Name","SHIFT_1_NAME"},
			{"Shift1Start","SHIFT_1_START"},
			{"Shift1End","SHIFT_1_END"},
			{"Shift2Name","SHIFT_2_NAME"},
			{"Shift2Start","SHIFT_2_START"},
			{"Shift2End","SHIFT_2_END"},
			{"Shift3Name","SHIFT_3_NAME"},
			{"Shift3Start","SHIFT_3_START"},
			{"Shift3End","SHIFT_3_END"},
			{"WorkSun","WORK_SUN"},
			{"WorkMon","WORK_MON"},
			{"WorkTue","WORK_TUE"},
			{"WorkWed","WORK_WED"},
			{"WorkThu","WORK_THU"},
			{"WorkFri","WORK_FRI"},
			{"WorkSat","WORK_SAT"},

			{"AttchDiaryVis","ATTACH_DIARY_VIS"},
			{"AllowDiaryPeek","ALLOW_GLOBAL_PEEK"},
			{"DiaryOrgLvl","DIARY_ORG_LEVEL"},							  
			{"DateStampText","DATE_STAMP_FLAG"},
			{"FreezeFreeText","FREEZE_TEXT_FLAG"},
			{"AllowEditDateStamp","FREEZE_DATE_FLAG"},
			{"FreezEventDesc","FREEZE_EVENT_DESC"},
			{"FreezLocDesc","FREEZE_LOC_DESC"},
			{"DateEventDesc","DATE_EVENT_DESC"},
			{"AllowEditDateAdjuster","DATE_ADJUSTER_FLAG"},
			{"UseFlWCMaxRate","USE_FL_WC_MAX_FLAG"},           
			{"EnhanceNotesPrintOrder1","ENH_PRINT_ORDER1"},
			{"EnhanceNotesPrintOrder2","ENH_PRINT_ORDER2"},
			{"EnhanceNotesPrintOrder3","ENH_PRINT_ORDER3"},
			{"FreezeExistingNotes","FRZ_EXISTING_NOTES"},
			{"ShowJurisdiction","SHOW_JURISDICTION"},
			{"AllowTaskDescriptionFilter","ALLOW_TD_FILTER"},
			{"EnhNoteTime","ENH_NOTE_TIME_LIMIT"},
			{"EnhNoteEditRight","ENH_NOTE_EDT_RIGHTS"},
			{"AutoCrtWrkLossRest","CREATE_WL_RES_RCDS"},
			{"UseLegacyComments","USE_LEGACY_COMMENTS"}, 
			{"RMXLSSEnable","RMX_LSS_ENABLE"},
            {"FreezeDiaryCompletionDate", "FREEZE_DIARY_COMPLETION_DT"},
             {"StratawareConsumerUrl", "CONSUMERURL"}, 
            {"StratwareServiceUrl", "SERVICEURL"} 
		};


		private Hashtable arrSystemFields;
        string umFilepath = AppDomain.CurrentDomain.BaseDirectory + "bin/umFile.txt";
        bool IsUseMaster = false;
        private string strUserName = string.Empty; 
        private int intUserId = 0; 

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;

        
        /// <summary>
        /// Constructor accepting Connection String
        /// </summary>
        /// <param name="p_sConnString">Connection String</param>
        public SystemParameter(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) :base(p_sConnString,p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize(); 
		}

        public SystemParameter(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserName,p_iClientId, configJson, ConnectionStringKeys)
		{
			ConnectString = p_sConnString;
            strUserName = p_sUserName; 
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
		}
        
        public SystemParameter(string p_sConnString, int p_sUserId, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserId,p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            intUserId = p_sUserId;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }
        
        #region System Parameter Modules Names
        private const string USE_RULE_ENGINE_KEY = "USERULENGINE";
        private const string USE_MASTER_KEY = "USEMASTER";
        private const string USE_CDTIntegration_KEY = "UseCDTIntegration";
        private const string CDTIntegrationURL_KEY = "CDTIntegrationURL";

        private const string CANVAS_DOCUMENT_TYPE = "CanvasDocumentType";
        #endregion
       
        #region Line of Business variables

        private const string USE_LC_LOB_KEY = "USELCLOB";
        private const string USE_MUL_BODY_INJ_ILL_MAP = "MulBodyInjIllMapping";
        #endregion
       
        /// <summary>
        /// Initialize the variables
        /// </summary>
        new private void Initialize()
        {
            TableName = "SYS_PARMS";
            KeyField = "ROW_ID";
            base.InitFields(arrFields);
            InitSystemFields();
            base.Initialize();
        }

        private void InitSystemFields()
        {
            arrSystemFields = new Hashtable();
            arrSystemFields.Add("UseMultipleAddresses", "USE_MUL_ADDRESSES");
            arrSystemFields.Add("UseOutlook", "USE_OUTLOOK");
            arrSystemFields.Add("FileSizeLimitForOutlook", "SIZE_LIMIT_OUTLOOK");
            arrSystemFields.Add("OrgTimeZoneLevel", "ORG_TIMEZONE_LEVEL");
            arrSystemFields.Add("TaskManagerDiary", "TASK_MGR_DIARY");
            arrSystemFields.Add("TaskManagerEmail", "TASK_MGR_EMAIL");
            arrSystemFields.Add("TaskMgrJobFiles", "TASK_MGR_JOBFILES"); 
            arrSystemFields.Add("AutoNumPin", "AUTO_NUM_PIN");
            arrSystemFields.Add("UseEntityApproval", "USE_ENTITY_APPROVAL");
            arrSystemFields.Add("ShowLSSInvoice", "SHOW_LSS_INVOICE");
            arrSystemFields.Add("UsePolicyLOBFilter", "USE_POLICY_LOB");
            arrSystemFields.Add("UseBRS", "USE_BRS");
            arrSystemFields.Add("UseGCLOB", "USE_GC_LOB");
            arrSystemFields.Add("UseDILOB", "USE_DI_LOB");
            arrSystemFields.Add("UsePCLOB", "USE_PC_LOB");
            arrSystemFields.Add("UseVALOB", "USE_VA_LOB");
            arrSystemFields.Add("UseWCLOB", "USE_WC_LOB");
            arrSystemFields.Add("UseHCLOB", "USE_HC_LOB");
            arrSystemFields.Add("UseLCLOB", "USE_LC_LOB");
            arrSystemFields.Add("UseTempAccess", "USE_TEMP_ACCESS_LINK");
            arrSystemFields.Add("MulBodyInjIllMapping", "USE_MUL_BODY_INJ_ILL");
            arrSystemFields.Add("ResultQuickLkpUp", "QCKLKPUP_USER_LIMIT");
            arrSystemFields.Add("TypeaheadLengthOthers", "TYPEAHEAD_OTHERS");
            arrSystemFields.Add("TypeaheadLengthEnitity", "TYPEAHEAD_ENTITY");
            arrSystemFields.Add("DoOfacCheck", "DO_OFAC_CHECK");
            arrSystemFields.Add("ResultPayeeCheckReview", "RECORDS_PAYEE_REVIEW");
            arrSystemFields.Add("AllowVoidClearedPmts", "ALLOW_VOID_CLRD_PMTS");
            arrSystemFields.Add("LSSChecksOnHold", "LSS_CHECKS_ON_HOLD");
            arrSystemFields.Add("AddPersonInvolvedAsPayeeType", "PI_AS_PAYEE_TYPE");
            arrSystemFields.Add("AddOrgHierarchyAsPayeeType", "ORG_HIER_PAYEE_TYPE");
            arrSystemFields.Add("IsPayeeAddressSelect", "PAYEE_ADDRESS_SELECT");
            arrSystemFields.Add("AutoReadyToPrint", "AUTO_READY_TO_PRINT");
            arrSystemFields.Add("FreezeSuppFreeText", "FREEZE_SUP_TEXT_FLAG");
            arrSystemFields.Add("FreezePayOrderFreeText", "FREEZE_PAY_TEXT_FLAG");
            arrSystemFields.Add("DateStampHTMLText", "DATE_STAMP_HTML");
            arrSystemFields.Add("MaxDiscTier", "MAX_DISC_TIER");
            arrSystemFields.Add("MaxDiscounts", "MAX_DISCOUNTS");
            arrSystemFields.Add("UnitStat", "UNIT_STAT");
            arrSystemFields.Add("AutoPopulateDpt", "AUTO_POPU_DPT");
            arrSystemFields.Add("AutoFillDpteid", "AUTO_POPU_DPT_ID");
            arrSystemFields.Add("EnhNotePolicyInClaim", "ENH_NOTE_POL_CLAIM");
            arrSystemFields.Add("BaseCurrencyType", "BASE_CURRENCY_CODE");
            arrSystemFields.Add("UseMultiCurrency", "USE_MULTI_CURRENCY");
            arrSystemFields.Add("UseClaimantName", "USE_CLAIMANT_NAME");
            arrSystemFields.Add("EnableVSS", "ENABLE_VSS");
            arrSystemFields.Add("AdjAssignmentAutoDiary", "ADJ_ASIGN_AUTO_DIARY"); 
            arrSystemFields.Add("AdjAssignAutoDiaryClm", "ADJ_AUTO_DIARY_CLM");
            arrSystemFields.Add("RestrictRequiredDiary", "RES_REQ_DIARY"); 
            arrSystemFields.Add("EnableFAS", "ENABLE_FAS");
            arrSystemFields.Add("FileLocationSelection", "FILE_LOCATION");
            arrSystemFields.Add("SharedLocation", "SHARED_LOCATION");
            arrSystemFields.Add("FASServer", "FAS_SERVER");
            arrSystemFields.Add("FASUserId", "FAS_USER_ID");
            arrSystemFields.Add("FASPassword", "FAS_PASSWORD");
            arrSystemFields.Add("FASFolder", "FAS_FOLDER");
            arrSystemFields.Add("EnableClaimActivityLog", "CLAIM_ACT_LOG");
            arrSystemFields.Add("UsePolicyInterface", "USE_POLICY_INTERFACE");
            arrSystemFields.Add("StatusActive", "STATUS_ACTIVE");
            arrSystemFields.Add("StrataWare", "USE_STRATAWARE");
            arrSystemFields.Add("EnableSingleuser", "ENABLESINGLEUSER");
            arrSystemFields.Add("StratawareUserID", "STRATAWARE_USER_ID");
            arrSystemFields.Add("AllowPolicySearch", "ALLOW_POLICY_SEARCH");  
            arrSystemFields.Add("UseCodeMapping", "USE_CODE_MAPPING");
            arrSystemFields.Add("UploadCheckTotal", "UPLOAD_CHECK_TOTAL");
            arrSystemFields.Add("EnableTPAAccess", "Enable_TPA_Access"); 
            arrSystemFields.Add("PolicySearchCount", "POLICY_SEARCH_COUNT");
            arrSystemFields.Add("ShowMediaViewButton", "SHOW_MEDIA_VIEW");
            arrSystemFields.Add("OpenPointPolicy", "OPEN_POINT_POLICY");
            arrSystemFields.Add("AddClaimantPI", "ADD_CLAIMANT_PI"); 
            arrSystemFields.Add("AddAdjAsPI", "ADD_ADJ_AS_PI");
            arrSystemFields.Add("CurrentDateForDiaries", "USE_CUR_DATE_DIARY");
            arrSystemFields.Add("NotifyAssignerOfCompletion", "NOTIFY_ASSIGNER");
            arrSystemFields.Add("FNOLReserve", "FNOL_RESERVE");
            arrSystemFields.Add("SearchCodeDescription", "SEARCH_CODE_DESC");
            arrSystemFields.Add("ClaimantLength", "CLAIMANT_LENGTH");
            arrSystemFields.Add("AllowNotesAtClaimant", "ENH_NOTE_CLMNT");
            arrSystemFields.Add("NoReqFieldsForPolicySearch", "NO_REQ_FLD_POLSEARCH"); 
            arrSystemFields.Add("UseStagingPolicySystem", "USE_STAGING_POL_SYS");
            arrSystemFields.Add("UseEntityRole", "USE_ENTITY_ROLE"); 
            arrSystemFields.Add("UseInsuredClaimDept", "INS_CLM_DEPT_FLAG");
            arrSystemFields.Add("UseTPA", "USE_TPA");
            arrSystemFields.Add("UseDCIReportingFields", "USE_DCI_FIELDS");
            arrSystemFields.Add("UseCLUEReportingFields", "USE_CLUE_FIELDS");
            arrSystemFields.Add("UseNMVTISReqFields", "USE_NMVTIS_FIELDS");
            arrSystemFields.Add("UseImgRight", "USE_IMAGE_RIGHT");
            arrSystemFields.Add("UseImgRightWebService", "USE_IMAGE_RIGHT_WS");
            arrSystemFields.Add("AllowAutoLogin", "ALLOW_AUTO_LOGIN");  
            arrSystemFields.Add("AddModifyAddress", "ADD_ADDRESS_FLAG");  
            arrSystemFields.Add("AllowSummaryForBookedReserve", "ALW_SMR_BOOKED_RES");
            arrSystemFields.Add("AllowEditingOfEnhNotesPdfReport", "ENH_NOTE_PDF_EDITING"); 
            arrSystemFields.Add("EnhNotesPDFReportEditingPassword", "ENH_NOTE_PDF_PASWORD"); 
            arrSystemFields.Add("UseDigital360", "USE_DIGITAL_360");
            arrSystemFields.Add("Digital360Url", "DIGITAL_360_URL");
            arrSystemFields.Add("Digital360UserId", "DIGITAL_360_User_Id");
            arrSystemFields.Add("Digital360Password", "DIGITAL_360_PASSWORD");
            arrSystemFields.Add("Digital360OrganizationId", "DIGITAL_ORG_ID");
            arrSystemFields.Add("Digital360TemplateId", "DIGITAL_TEMPLATE_ID");
            arrSystemFields.Add("UseScope", "USE_SCOPE");
            arrSystemFields.Add("ScopeUrl", "SCOPE_URL");

            arrSystemFields.Add("EventTypeCode", "EVENT_TYPE_CODE");

            arrSystemFields.Add("EventStatusCode", "EVENT_STATUS_CODE");

            arrSystemFields.Add("ClaimTypeCode", "CLAIM_TYPE_CODE");

            arrSystemFields.Add("ClaimStatusCode", "CLAIM_STATUS_CODE");

            arrSystemFields.Add("DepartmentCode", "DEPARTMENT_CODE");
            arrSystemFields.Add("CreateClaim", "CREATE_CLAIM");
            arrSystemFields.Add("ClaimLob", "CLAIM_LOB");

            arrSystemFields.Add("PolicyLobCode", "POLICY_LOB_CODE");


            arrSystemFields.Add("EventTypeCode360", "EVENT_TYPE_CODE_360");

            arrSystemFields.Add("EventStatusCode360", "EVT_STATUS_CODE_360");

            arrSystemFields.Add("DepartmentCode360", "DEPT_CODE_360");

            arrSystemFields.Add("ClaimTypeCodeVA360", "CLM_TYP_CODE_VA_360");

            arrSystemFields.Add("ClaimTypeCodeGC360", "CLM_TYP_CODE_GC_360");

            arrSystemFields.Add("ClaimStatusCode360", "CLM_STATUS_CODE_360");

            arrSystemFields.Add("PolicyLobCodeGC360", "POL_LOB_CODE_GC_360");

            arrSystemFields.Add("PolicyLobCodeVA360", "POL_LOB_CODE_VA_360");
            arrSystemFields.Add("UseSSO", "USE_SSO");
            arrSystemFields.Add("UseRuleEngine", "USE_RULE_ENGINE");
            arrSystemFields.Add("UseMedicalManagement", "USE_MED_MNGMT");
            arrSystemFields.Add("UseDocumentSearch", "IS_ELASTIC_ENABLED");
            arrSystemFields.Add("CheckUserLimit", "CHK_MAN_PAY_LIMITS");
            arrSystemFields.Add("PayeeOrder", "CHK_PAYEE_ORDER");
            arrSystemFields.Add("EnhancedNotesThreshold", "ENH_NOTE_LIMIT");
            arrSystemFields.Add("RmxVPEnable", "RMX_VP_ENABLE");
            arrSystemFields.Add("VPAuthToken", "VP_AUTH_TOKEN");
            arrSystemFields.Add("VPAPIURL", "VP_API_URL");
            arrSystemFields.Add("UseToken", "USE_TOKEN");
            arrSystemFields.Add("UseIncidentCollection", "USE_INCIDENT_DATA");
            arrSystemFields.Add("UseCDTIntegration", "USE_CDTIntegration");
            arrSystemFields.Add("CDTIntegrationURL", "CDTIntegrationURL");
            arrSystemFields.Add("ODGRTWEnable", "ODG_RTW_ENABLE");
            arrSystemFields.Add("ODGRTWAPIURL", "ODG_RTWAPI_URL");
            arrSystemFields.Add("ODGRTWAuthToken", "ODG_RTWAuth_Token");

            arrSystemFields.Add("ODGMTGuidelinesEnable", "ODG_MT_GL_Enable");
            arrSystemFields.Add("ODGMTUserName", "ODG_MTUser_Name");
            arrSystemFields.Add("ODGMTPwd", "ODG_MTPwd");
            arrSystemFields.Add("ODGRMTURL", "ODGR_MTURL");
            arrSystemFields.Add("XybionMBREnable", "USE_XYBION_MBR");
            arrSystemFields.Add("XybionMBRURL", "XybionMBRURL");

            arrSystemFields.Add("XybionMBRUserName", "Xybion_MBR_UserName");
            arrSystemFields.Add("XybionMBRPassword", "Xybion_MBR_Password");
            arrSystemFields.Add("XybionMBRDownloadStatus", "XYBION_MBR_DOWNLOAD");  
            arrSystemFields.Add("XybionMBRUploadStatus", "XYBION_MBR_UPLOAD");  
            arrSystemFields.Add("XybionMBRReserveTypeCodeXyb", "XYBION_MBR_RSV_TYPE");
            arrSystemFields.Add("XybionMBRTransTypeCodeXyb", "XYBION_MBR_TRANS_TY");
            arrSystemFields.Add("XybionMBRReserveSubTypeCodeXyb", "XYBION_MBR_RESSUB_TY");
            arrSystemFields.Add("XybionMBRBankAccXyb", "XYBION_MBR_BANK_ACC");
            arrSystemFields.Add("ODGRCENABLE", "ODG_RC_ENABLE");
            arrSystemFields.Add("ODGRCAPIURL", "ODG_RCAPI_URL");
            arrSystemFields.Add("ODGRCAUTHTOKEN", "ODG_RCAUTH_TOKEN");
            arrSystemFields.Add("MemoHeight", "MEMO_HEIGHT");
            arrSystemFields.Add("CanvasDocumentType", "CANVAS_DOCUMENT_TYPE");
        }

       
        /// <summary>
        /// Get method returns the data
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            XmlElement objTempElement = null;
            DbConnection objCon = null;
            XmlDocument objDocTemp = null; 
            XmlNode objNode = null; 
            string strTemp = string.Empty;
            int iDbData = 0;
            int iMin = 0;
            int iMax = 0;
            int iRecmnd = 0;
            int iFinHisEval = 0;
            int iStateEval = 0;
            int iOrderBankAccount = 0;
            int iUseLegacyComments = 0;
            bool blnIsTaskExist = false;
            bool blnSuccess = false;
            string smtpserver = string.Empty;
            TaskManager objTaskMgr = null;
            UserLogin objUserlogin = null;
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            string sValues = string.Empty;
            bool bReturn = false;
            int iLevelCount = 0;
            SysSettings objSysSetting = null;
            string smtpUserName = string.Empty;
            string smtpPassword = string.Empty;
            try
            {
                XMLDoc = p_objXmlDocument;

                if (p_objXmlDocument.SelectSingleNode("//control[@name='hdAction']").InnerText == "FinHistChange")
                    return FinHistChange(p_objXmlDocument);
                base.Get();

                GetSystemSettings(p_objXmlDocument);
                DataTable dtSettings = RMConfigurationSettings.GetSMTPServerSettings(m_iClientId, connectionStrings);

                if (dtSettings.Rows.Count > 0)
                {
                    smtpserver = dtSettings.Rows[0]["SMTP_SERVER"].ToString();
                    smtpUserName = dtSettings.Rows[0]["SMTP_USER_NAME"].ToString();
                    smtpPassword = dtSettings.Rows[0]["SMTP_PASSWORD"].ToString();
                }


                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='SmtpSvr']");
                if ((!string.IsNullOrEmpty(smtpUserName)) && (!string.IsNullOrEmpty(smtpPassword)))
                {
                    objElm.InnerText = smtpserver;
                }

                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    if (objCon.DatabaseType.ToString() != Constants.DB_ORACLE)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='OracleCaseIns']");
                        if (objElm != null)
                        {
                            objElm.SetAttribute("hideExceptOracle", "true");
                            objElm.RemoveAttribute("title");
                        }
                    }
                    else
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='OracleCaseIns']");
                        if (objElm != null)
                        {
                            objElm.SetAttribute("hideExceptOracle", "false");
                        }
                    }

                    objTempElement = p_objXmlDocument.CreateElement("USELCLOB");
                    objTempElement.InnerText = RMConfigurationManager.GetAppSetting(configKeys, "UseLCLOB", ConnectString, m_iClientId);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);

                    objTempElement = p_objXmlDocument.CreateElement("USECLOUDEMAILSETTTING");
                    if ((!string.IsNullOrEmpty(smtpUserName)) && (!string.IsNullOrEmpty(smtpPassword)))
                    {
                        objTempElement.InnerText = "true";
                    }
                    else
                    {
                        objTempElement.InnerText = "false";
                    }
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);
                    objElm = null;
                    iFinHisEval = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT FIN_HIST_EVAL FROM SYS_PARMS WHERE ROW_ID=1"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FinHis");
                    if (objElm != null)
                    {
                        objElm.InnerText = iFinHisEval.ToString();
                    }
                    objElm = null;
                    iStateEval = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STATE_EVAL FROM SYS_PARMS WHERE ROW_ID=1"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/State");
                    if (objElm != null)
                    {
                        objElm.InnerText = iStateEval.ToString();
                    }
                    objElm = null;
                    iOrderBankAccount = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT ORDER_BANK_ACC FROM SYS_PARMS WHERE ROW_ID=1"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/OrderBankAcct");
                    if (objElm != null)
                    {
                        objElm.InnerText = iOrderBankAccount.ToString();
                    }

                    objElm = null;
                    string data = objCon.ExecuteString("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + intUserId + "");
                    if (data != null && data != "")
                    {
                        XmlDocument dataXmlDoc = new XmlDocument();
                        dataXmlDoc.LoadXml(data);

                        XmlElement dataElement = (XmlElement)dataXmlDoc.SelectSingleNode("setting");
                        if (dataElement["IgnoreSSNChecking"] != null && dataElement["IgnoreSSNChecking"].InnerText != null)
                        {
                            iDbData = Conversion.ConvertStrToInteger(dataElement["IgnoreSSNChecking"].InnerText);
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='IgnoreSSNChecking']");
                            if (objElm != null)
                            {
                                if (iDbData == 1)
                                    objElm.InnerText = "True";
                                else
                                    objElm.InnerText = "";
                            }
                        }
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CASE_MGT_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseCaseMgmt']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DCI_FIELDS'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDCIReportingFields']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CDTIntegration'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseCDTIntegration']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }
                    objElm = null;
                    string urlData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CDTIntegrationURL'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='CDTIntegrationURL']");
                    if (objElm != null)
                    {
                        objElm.InnerText = urlData;
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TOKEN'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseToken']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_INCIDENT_DATA'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseIncidentCollection']");
                    if (objElm != null)
                    {
                        switch (iDbData)
                        {
                            case 0:
                                objElm.SetAttribute("value", "Off");
                                objElm.InnerText = "0";
                                break;
                            case -1:
                                objElm.SetAttribute("value", "Evaluation");
                                objElm.InnerText = "-1";
                                break;
                            case -2:
                                objElm.SetAttribute("value", "Licence");
                                objElm.InnerText = "-2";
                                break;
                            default:
                                objElm.SetAttribute("value", "Off");
                                objElm.InnerText = "0";
                                break;
                        }
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CANVAS_DOCUMENT_TYPE'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CanvasDocumentType']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "0";
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TEMP_ACCESS_LINK'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseTempAccess']");
                    if (objElm != null)
                    {
                        switch (iDbData)
                        {
                            case 0:
                                objElm.SetAttribute("value", "Off");
                                objElm.InnerText = "0";
                                break;
                            case -1:
                                objElm.SetAttribute("value", "Evaluation");
                                objElm.InnerText = "-1";
                                break;
                            case -2:
                                objElm.SetAttribute("value", "Licence");
                                objElm.InnerText = "-2";
                                break;
                            default:
                                objElm.SetAttribute("value", "Off");
                                objElm.InnerText = "0";
                                break;
                        }
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLUE_FIELDS'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseCLUEReportingFields']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLAIM_DEL_TOOL'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseClaimDelTool']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENB_CUSTOM_HIERARHCY'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }
                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLAIM_LINK_LEVEL'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/SelectedClaimLink");
                    if (objElm != null)
                    {
                        objElm.InnerText = Convert.ToString(iDbData);
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJ_AUTOASSIGN_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAutoAdj']");
                    if (objElm != null)
                    {
                        if (iDbData == 0)
                        {
                            objElm.InnerText = "";
                        }
                        else if (iDbData == 1 || iDbData == 2)
                        {
                            objElm.InnerText = "True";
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignAdj");
                            if (objElm != null)
                            {
                                objElm.InnerText = iDbData.ToString();
                            }
                        }
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RPT_DATE_AUTO_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAutoClaimReported']");
                    if (objElm != null)
                    {
                        if (iDbData == 0)
                        {
                            objElm.InnerText = "";
                        }
                        else if (iDbData == 1 || iDbData == 2)
                        {
                            objElm.InnerText = "True";
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignClaimReported");
                            if (objElm != null)
                            {
                                objElm.InnerText = (iDbData == 1) ? (3).ToString() : iDbData.ToString();
                            }
                        }
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TM_EMAIL_NOTI'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                    if (objElm != null)
                    {
                        if (objElm.InnerText == true.ToString())
                        {

                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                            if (objElm != null)
                            {
                                objElm.InnerText = iDbData.ToString();
                            }
                        }
                        //// GetTMUserNameList(ref p_objXmlDocument);
                    }

                    objElm = null;
                    string strUserList = string.Empty;

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TASK_MGR_JOBFILES'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskMgrJobFiles']");
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }
                    objElm = null;

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SCRPT_EDI_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseScriptEditor']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='PSO_REP_FLAG'"), out blnSuccess);
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UsePSOReportingSys']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_USER_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CodeList']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "500";

                        iMin = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_MIN_LIMIT'"));
                        iMax = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_MAX_LIMIT'"));
                        iRecmnd = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_RM_LIMIT'"));
                        objElm.SetAttribute("tooltip", "Min : " + iMin + ", Max : " + iMax + ", Recommended : " + iRecmnd);
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_USER_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultLkpUp']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "500";

                        iMin = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_MIN_LIMIT'"));
                        iMax = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_MAX_LIMIT'"));
                        iRecmnd = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_RM_LIMIT'"));
                        objElm.SetAttribute("tooltip", "Min : " + iMin + ", Max : " + iMax + ", Recommended : " + iRecmnd);
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENH_USER_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultEnhNot']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "40";
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CASE_MGT_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseCaseMgmt']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }


                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLAIM_DEL_TOOL'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseClaimDelTool']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='QUALITY_MGT_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseQualityMgt']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ALL_TRANS_TYPES'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAllTransTypes']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }
                    string sData;
                    sData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SSN_MASK_JURIS'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PrivacySettingsText']");
                    if (objElm != null)
                    {
                        objElm.InnerText = sData;
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='BRS_2ND_TBL'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BRS2FeeTbl']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    objElm = null;
                    iUseLegacyComments = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT USE_LEGACY_COMMENTS FROM SYS_PARMS WHERE ROW_ID=1"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/hdUseLgcyComments");
                    if (objElm != null)
                    {
                        objElm.InnerText = iUseLegacyComments.ToString();
                    }
                    iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT COUNT(USE_ENH_POL_FLAG) FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE IN('241','242','243','845') AND USE_ENH_POL_FLAG=-1"), out blnSuccess);
                    if (iDbData == 0)
                    {
                        objTempElement = p_objXmlDocument.CreateElement("DisableControl");
                        objTempElement.InnerText = "BillingFlag";
                        p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);
                        objCon.ExecuteString("UPDATE SYS_PARMS SET USE_BILLING_FLAG=0");
                    }
                    objTempElement = p_objXmlDocument.CreateElement("EnhPolicyStatus");
                    objTempElement.InnerText = Convert.ToString(iDbData);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);
                    p_objXmlDocument = LoadTandEBankAcc(p_objXmlDocument);

                    objTaskMgr = new TaskManager(m_iClientId, configKeys, connectionStrings);
                    objTaskMgr.GetTasksForTaskMgrDiary(null, out blnIsTaskExist);
                    p_objXmlDocument.SelectSingleNode("//control[@name='hdUpdateTasks']").InnerText = blnIsTaskExist.ToString();
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RMXLSSEnable']");
                    if (objElm != null && objElm.InnerText != "True")
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ShowLSSInvoice']");
                        if (objElm != null)
                        {
                            objElm.InnerText = "";
                        }
                        XmlElement element = p_objXmlDocument.CreateElement("DisableControls");
                        XmlElement element1 = p_objXmlDocument.CreateElement("Item");
                        element1.InnerText = "ShowLSSInvoice";
                        element.AppendChild(element1);
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form");
                        if (objElm != null)
                            objElm.AppendChild(element);

                    }
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name='PSOEventTypes']");
                    objDocTemp = GetPSOEventType(ref strTemp);
                    objNode = p_objXmlDocument.ImportNode(objDocTemp.DocumentElement, true);

                    objElm.SetAttribute("codeid", strTemp);
                    objElm.AppendChild(objNode);
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOCLIST_USER_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DocList']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "20";
                    }
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DIARYLIST_USER_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiaryList']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "10";
                    }

                    iDbData = objCon.ExecuteInt("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJTRNSFR_GRID_LIMIT'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterTransfer']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "10";
                    }
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='PAY_HISTORY_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PaymentHistory']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "10";
                    }


                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RECENT_EVENTS_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentEvents']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "10";
                    }

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_NOTES_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentNotesConversation']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "1";
                    }
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_ATTCH_LIMIT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "1";
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='POLICY_SYSTEM_UPDATE'"));
                    if (iDbData == 0 || iDbData == 1)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicySysUpdate");
                        if (objElm != null)
                        {
                            objElm.InnerText = iDbData.ToString();
                        }
                    }
                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='POLICY_CVG_TYPE'"));
                    if (iDbData == 0 || iDbData == 1)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicyCvgType");
                        if (objElm != null)
                        {
                            objElm.InnerText = iDbData.ToString();
                        }
                    }

                    objElm = null;

                    iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='STRATAWARE_USER_ID'"), out bReturn);
                    if (iDbData > 0)
                    {
                        objUserlogin = new UserLogin(iDbData, m_iClientId, configKeys, connectionStrings);

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='StratawareUserName']");

                        if (objElm != null)
                        {
                            objElm.InnerText = objUserlogin.objUser.FirstName + " " + objUserlogin.objUser.LastName;
                        }

                    }

                    iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ENTITY_ROLE'"), out blnSuccess);
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseEntityRole']");
                    if (objElm != null)
                    {
                        if (iDbData == -1)
                            objElm.InnerText = "True";
                        else
                            objElm.InnerText = "";
                    }

                    objElm = null;
                    XmlElement xCustomHierarchy = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/CustomHierarchySetup");
                    if (xCustomHierarchy != null)
                    {
                        xCustomHierarchy.ParentNode.RemoveChild(xCustomHierarchy);
                    }
                    objTempElement = (XmlElement)p_objXmlDocument.CreateElement("CustomHierarchySetup");
                    StringBuilder sbSql = null;
                    sbSql = new StringBuilder();
                    sbSql.Append("SELECT TABLE_NAME,TABLE_ID  FROM GLOSSARY_TEXT WHERE TABLE_ID IN(SELECT TABLE_ID FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE=11) ORDER BY TABLE_ID");

                    objLstRow = p_objXmlDocument.CreateElement("listhead");

                    objRowTxt = p_objXmlDocument.CreateElement("EditLevel");
                    objRowTxt.SetAttribute("colname", "EditLevel");
                    objRowTxt.InnerText = "Hierarchy Level";
                    objLstRow.AppendChild(objRowTxt);

                    objTempElement.AppendChild(objLstRow);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);



                    objRowTxt = p_objXmlDocument.CreateElement("Level");
                    objRowTxt.InnerText = "Level";
                    objLstRow.AppendChild(objRowTxt);

                    objTempElement.AppendChild(objLstRow);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);

                    DbReader objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString());
                    while (objRead.Read())
                    {
                        iLevelCount = iLevelCount + 1;
                        objLstRow = p_objXmlDocument.CreateElement("listrow");
                        objRowTxt = p_objXmlDocument.CreateElement("EditLevel");
                        objRowTxt.InnerText = objRead.GetString("TABLE_NAME");
                        objLstRow.AppendChild(objRowTxt);

                        sValues = sValues + objRowTxt.InnerText + "|";
                        objRowTxt = p_objXmlDocument.CreateElement("Level");
                        objRowTxt.InnerText = Convert.ToString(iLevelCount);
                        objLstRow.AppendChild(objRowTxt);

                        sValues = sValues + objRowTxt.InnerText + "|" + Convert.ToString(objRead.GetInt32("TABLE_ID")) + "*";
                        objTempElement.AppendChild(objLstRow);

                    }


                    objLstRow = p_objXmlDocument.CreateElement("listrow");
                    objLstRow.SetAttribute("type", "new");
                    objRowTxt = p_objXmlDocument.CreateElement("EditLevel");
                    objRowTxt.InnerText = "";
                    objLstRow.AppendChild(objRowTxt);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);

                    objRowTxt = p_objXmlDocument.CreateElement("Level");
                    objRowTxt.InnerText = "";
                    objLstRow.AppendChild(objRowTxt);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);

                    objRowTxt = p_objXmlDocument.CreateElement("RowId");
                    objRowTxt.InnerText = "";
                    objLstRow.AppendChild(objRowTxt);

                    objTempElement.AppendChild(objLstRow);
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);



                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/HierarchyLevelValues");
                    objElm.InnerText = sValues.ToString();

                    objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                    XmlElement elem = p_objXmlDocument.CreateElement("IsFinancialkeyClaimType");
                    if (Conversion.ConvertObjToBool(objSysSetting.FilterfinancialkeywithPolicyLOB, m_iClientId))
                    {
                        elem.InnerText = "False";
                    }
                    else
                    {
                        elem.InnerText = "True";
                    }
                    p_objXmlDocument.ChildNodes[0].AppendChild(elem);
                }
                return XMLDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Get.GetErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
                objTempElement = null;
                objTaskMgr = null;
                objDocTemp = null; 
                objNode = null; 
                objUserlogin = null;
            }
        }
        public XmlDocument GetCustomHierarchyLists(XmlDocument p_objXmlDocument)
        {
            return p_objXmlDocument;
        }
        /// <summary>
        /// Gets the PSO excluded Event type
        /// </summary>
        /// <returns>Xml containing the Event types</returns>
        private XmlDocument GetPSOEventType(ref string strCodeId)//asif
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            string sSQL = "";
            DbReader objReader = null;
            try
            {
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("PSOEventType");
                objDOM.AppendChild(objElemParent);

                sSQL = "Select SYS_EVENT_TYPE_PSO.EVENT_TYPE_CODE, CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_EVENT_TYPE_PSO, CODES_TEXT, CODES Where SYS_EVENT_TYPE_PSO.EVENT_TYPE_CODE = CODES.CODE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODES_TEXT.CODE_DESC";

                using (objReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("EventType");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("EVENT_TYPE_CODE")));
                        objElemTemp.InnerText = objReader.GetString("SHORT_CODE") + " " + objReader.GetString("CODE_DESC");
                        objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = strCodeId + " " + Conversion.ConvertObjToStr(objReader.GetValue("EVENT_TYPE_CODE"));
                    }
                }

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
            }
        }

       
        /// <summary>
        /// Takes the xml with data as input and saves back to Database
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data</param>
        /// <returns>xml document with saved data</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            DbConnection objCon = null;
            XmlElement objElm = null;
            string sSQL = string.Empty;
            string sParamValue = string.Empty;

            StringBuilder strSQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            DbCommand objCmd = null;
            SysSettings objSysSetting = null;
            try
            {
                XMLDoc = p_objXmlDocument;
                XmlNodeList xCheckControlCount = p_objXmlDocument.SelectNodes("//control");
                if (xCheckControlCount == null || xCheckControlCount.Count == 0)
                {
                    SaveDigital360Settings(p_objXmlDocument);
                }
                else
                {
                    UseLegacyCommentsTrigger(p_objXmlDocument); 
                    base.Save();

                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FASPassword']") != null)
                    {
                        objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FASPassword']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if ((string.IsNullOrEmpty(objSysSetting.FASPassword))
                                || (RMCryptography.EncryptString(objSysSetting.FASPassword) != objElm.InnerText))
                            {
                                objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                            }
                        }
                    }
                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnhNotesPDFReportEditingPassword']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnhNotesPDFReportEditingPassword']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if ((string.IsNullOrEmpty(objSysSetting.EnhNotesPDFReportEditingPassword))
                                || (RMCryptography.EncryptString(objSysSetting.EnhNotesPDFReportEditingPassword) != objElm.InnerText))
                            {
                                objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                            }
                        }
                    }

                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthEnitity']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthEnitity']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            objElm.InnerText = Conversion.ConvertObjToStr(Math.Truncate(Conversion.ConvertStrToDouble(objElm.InnerText)));
                        }
                    }

                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthOthers']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthOthers']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            objElm.InnerText = Conversion.ConvertObjToStr(Math.Truncate(Conversion.ConvertStrToDouble(objElm.InnerText)));
                        }
                    }

                    objElm = null;
                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='AutoPopulateDpt']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='AutoPopulateDpt']");
                        if (objElm.InnerText == "False")
                        {
                            XmlNode objNodeTemp = p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='AutoFillDpteid']");
                            if (objNodeTemp != null && ((XmlElement)objNodeTemp).GetAttribute("codeid") == "")
                            {
                                ((XmlElement)objNodeTemp).SetAttribute("codeid", "0");
                            }

                        }

                    }
                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionMBRPassword']") != null)
                    {
                        objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionMBRPassword']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if ((string.IsNullOrEmpty(objSysSetting.XybionMBRPassword))
                                || (RMCryptography.EncryptString(objSysSetting.XybionMBRPassword) != objElm.InnerText))
                            {
                                objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                            }
                        }
                    }
                    SaveSystemSettings(p_objXmlDocument);
                    using (objCon = DbFactory.GetDbConnection(ConnectString))
                    {
                        objCon.Open();

                        objCmd = objCon.CreateCommand();

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseCaseMgmt']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'CASE_MGT_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'CASE_MGT_FLAG'");
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseToken']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_TOKEN'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TOKEN'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        string sql = string.Empty;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseTempAccess']");
                        if (objElm != null)
                        {
                            switch (objElm.InnerXml)
                            {
                                case "0":
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TEMP_ACCESS_LINK'");
                                    break;
                                case "-1":
                                    objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_TEMP_ACCESS_LINK'");
                                    string data = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVALUATION_MODE_TIME'");
                                    if (string.IsNullOrEmpty(data))
                                    {
                                        string evaluationModeTime = RMCryptography.EncryptString(Claims.Common.Conversion.ToDbDateTime(DateTime.Now)).ToString();
                                        sql = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '" + evaluationModeTime + "' WHERE PARM_NAME = 'EVALUATION_MODE_TIME'";
                                        objCon.ExecuteNonQuery(sql);
                                    }
                                    break;
                                case "-2":
                                    objCon.ExecuteNonQuery(sSQL + "-2' WHERE PARM_NAME = 'USE_TEMP_ACCESS_LINK'");
                                    break;
                                default:
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TEMP_ACCESS_LINK'");
                                    break;
                            }
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        string sql1 = string.Empty;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseIncidentCollection']");
                        if (objElm != null)
                        {
                            switch (objElm.InnerXml)
                            {
                                case "0":
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_INCIDENT_DATA'");
                                    break;
                                case "-1":
                                    objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_INCIDENT_DATA'");
                                    string data = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVAL_IC_MODE_TIME'");
                                    if (string.IsNullOrEmpty(data))
                                    {
                                        string evaluationModeTime = RMCryptography.EncryptString(Claims.Common.Conversion.ToDbDateTime(DateTime.Now)).ToString();
                                        sql1 = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '" + evaluationModeTime + "' WHERE PARM_NAME = 'EVAL_IC_MODE_TIME'";
                                        objCon.ExecuteNonQuery(sql1);
                                    }
                                    break;
                                case "-2":
                                    objCon.ExecuteNonQuery(sSQL + "-2' WHERE PARM_NAME = 'USE_INCIDENT_DATA'");
                                    break;
                                default:
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_INCIDENT_DATA'");
                                    break;
                            }
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDCIReportingFields']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseCLUEReportingFields']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseClaimDelTool']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'ENB_CUSTOM_HIERARHCY'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'ENB_CUSTOM_HIERARHCY'");
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/SelectedClaimLink");
                        if (objElm != null)
                        {

                            objCon.ExecuteNonQuery(sSQL + objElm.InnerText + " WHERE PARM_NAME = 'CLAIM_LINK_LEVEL'");

                        }
                        sParamValue = (0).ToString();

                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAutoAdj']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == true.ToString())
                            {
                                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignAdj");
                                if (objElm != null && (objElm.InnerText == (1).ToString() || objElm.InnerText == (2).ToString()))
                                {
                                    sParamValue = objElm.InnerText;
                                }
                            }
                            strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'ADJ_AUTOASSIGN_FLAG'", "~STR_PARM_VALUE~"));
                            dictParams.Add("STR_PARM_VALUE", sParamValue);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAutoClaimReported']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == true.ToString())
                            {
                                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignClaimReported");
                                if (objElm != null)
                                {
                                    if (objElm.InnerText == (3).ToString())
                                    {
                                        objElm.InnerText = (1).ToString();
                                    }
                                }
                                if (objElm != null && (objElm.InnerText == (1).ToString() || objElm.InnerText == (2).ToString()))
                                {
                                    sParamValue = objElm.InnerText;
                                }
                            }
                            strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'RPT_DATE_AUTO_FLAG'", "~STR_PARM_VALUE~"));
                            dictParams.Add("STR_PARM_VALUE", sParamValue);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        sParamValue = (1).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']") != null)
                        {
                            objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                            if (!string.IsNullOrEmpty(objElm.InnerText))
                            {
                                if (objElm.InnerText == true.ToString())
                                {
                                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                                    if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                                    {
                                        sParamValue = objElm.InnerText;
                                    }
                                    else
                                    {
                                        sParamValue = "0";
                                    }
                                }
                            }
                            else
                            {
                                sParamValue = "1";
                            }
                            strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'TM_EMAIL_NOTI'", "~STR_PARM_VALUE~"));
                            dictParams.Add("STR_PARM_VALUE", sParamValue);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }



                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        objCon.ExecuteNonQuery("DELETE FROM TM_EMAIL_NOTIFICATION_USERLIST");
                        if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']") != null)
                        {
                            objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                            if (!string.IsNullOrEmpty(objElm.InnerText))
                            {
                                if (objElm.InnerText == true.ToString())
                                {
                                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserIdStr']");
                                    if (objElm != null)
                                    {
                                        string strUser = objElm.InnerText.ToString();
                                        DbWriter objWriter = null;
                                        int iUserId = 0;

                                        foreach (string sId in strUser.Split(' '))
                                        {
                                            if (!string.IsNullOrEmpty(sId))
                                            {
                                                objWriter = DbFactory.GetDbWriter(ConnectString);
                                                objWriter.Tables.Add("TM_EMAIL_NOTIFICATION_USERLIST");
                                                iUserId = Conversion.ConvertStrToInteger(sId.Substring(1));
                                                objWriter.Fields.Add("USER_ID", iUserId);
                                                if (sId.StartsWith("G"))
                                                    objWriter.Fields.Add("IS_GROUP", -1);
                                                else
                                                    objWriter.Fields.Add("IS_GROUP", 0);
                                                objWriter.Execute();
                                                objWriter = null;
                                            }
                                        }

                                    }
                                }
                            }
                        }
                        ///// GetTMUserNameList(ref p_objXmlDocument);

                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskMgrJobFiles']") != null)
                        {
                            objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskMgrJobFiles']");
                            if (!string.IsNullOrEmpty(objElm.InnerText) && objElm.InnerText == true.ToString())
                            {

                                sParamValue = "-1";
                            }
                            else
                            {
                                sParamValue = "0";
                            }
                            strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'TASK_MGR_JOBFILES'", "~STR_PARM_VALUE~"));
                            dictParams.Add("STR_PARM_VALUE", sParamValue);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }

                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL = new StringBuilder();
                        strSQL.Append("UPDATE SYS_PARMS SET FIN_HIST_EVAL = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FinHis");
                        if (objElm != null)
                        {
                            strSQL.Append(string.Format(" {0} ", "~FIN_HIST_EVAL~"));
                            dictParams.Clear();
                            dictParams.Add("FIN_HIST_EVAL", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        strSQL = new StringBuilder();
                        strSQL.Append("UPDATE SYS_PARMS SET STATE_EVAL = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/State");
                        if (objElm != null)
                        {
                            strSQL.Append(string.Format(" {0} ", "~STATE_EVAL~"));
                            dictParams.Clear();
                            dictParams.Add("STATE_EVAL", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        strSQL = new StringBuilder();
                        strSQL.Append("UPDATE SYS_PARMS  SET ORDER_BANK_ACC = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/OrderBankAcct");
                        if (objElm != null)
                        {
                            strSQL.Append(string.Format(" {0} ", "~ORDER_BANK_ACC~"));
                            dictParams.Clear();
                            dictParams.Add("ORDER_BANK_ACC", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseScriptEditor']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UsePSOReportingSys']");
                        if (objElm != null)
                        {
                            if (string.Compare(objElm.InnerText, "True", true) == 0)
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'PSO_REP_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'PSO_REP_FLAG'");
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CodeList']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'CODES_USER_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PrivacySettingsText']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'SSN_MASK_JURIS'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultLkpUp']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'SRCH_USER_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultEnhNot']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'ENH_USER_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DocList']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'DOCLIST_USER_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiaryList']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'DIARYLIST_USER_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterTransfer']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'ADJTRNSFR_GRID_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PaymentHistory']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'PAY_HISTORY_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentEvents']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'RECENT_EVENTS_LIMIT'", "~STR_PARM_VALUE~"));
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentNotesConversation']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(sSQL + " ~STR_PARM_VALUE~ WHERE PARM_NAME = 'CLM_CON_NOTES_LIMIT'");
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
                        if (objElm != null)
                        {
                            strSQL = new StringBuilder();
                            strSQL.Append(sSQL + " ~STR_PARM_VALUE~ WHERE PARM_NAME = 'CLM_CON_ATTCH_LIMIT'");
                            dictParams.Clear();
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseQualityMgt']");
                        if (objElm != null)
                        {

                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");

                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAllTransTypes']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");

                        }


                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BRS2FeeTbl']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'BRS_2ND_TBL'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'BRS_2ND_TBL'");

                        }


                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name='PSOEventTypes']");
                        objCon.ExecuteNonQuery("DELETE from SYS_EVENT_TYPE_PSO");
                        if (objElm != null)
                        {
                            string strEventTypes = objElm.GetAttribute("codeid");
                            string[] straEventTypes = strEventTypes.Split(' ');
                            foreach (string strEventType in straEventTypes)
                            {
                                if (!string.IsNullOrEmpty(strEventType.Trim()))
                                {
                                    objCon.ExecuteNonQuery("INSERT INTO SYS_EVENT_TYPE_PSO(EVENT_TYPE_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                                        + strEventType + "','" + strUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")");
                                }
                            }
                        }
                        XmlDocument objDocTemp = null;
                        XmlNode objNode = null;
                        string strTemp = string.Empty;
                        objDocTemp = GetPSOEventType(ref strTemp);
                        objNode = p_objXmlDocument.ImportNode(objDocTemp.DocumentElement, true);

                        objElm.SetAttribute("codeid", strTemp);
                        objElm.AppendChild(objNode);

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='MultiCovgPerClm']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                            {
                                objCon.ExecuteNonQuery("UPDATE SYS_PARMS_LOB SET USE_ENH_POL_FLAG = 0,USE_RSV_WK = 0 WHERE LINE_OF_BUS_CODE IN (241,242,243,845,847)");
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME IN ('USE_DI_LOB','USE_PC_LOB','USE_VA_LOB')");
                                objCon.ExecuteNonQuery("UPDATE SYS_PARMS SET AUTO_SELECT_POLICY = 0");
                                objCon.ExecuteNonQuery("UPDATE SYS_PARMS SET ACC_LINK_FLAG = -1");
                            }
                            else
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME ='USE_POLICY_INTERFACE'");
                            }

                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='AutoPopulateDpt']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "False")
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='AUTO_POPU_DPT_ID'");
                            }
                        }
                        sParamValue = "0";
                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicySysUpdate");
                        if (objElm != null && (objElm.InnerText == "1" || objElm.InnerText == "0"))
                        {
                            sParamValue = objElm.InnerText;
                        }

                        objCon.ExecuteNonQuery(sSQL + sParamValue + "' WHERE PARM_NAME = 'POLICY_SYSTEM_UPDATE'");

                        sParamValue = "0";
                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicyCvgType");
                        if (objElm != null && (objElm.InnerText == "1" || objElm.InnerText == "0"))
                        {
                            sParamValue = objElm.InnerText;
                        }

                        objCon.ExecuteNonQuery(sSQL + sParamValue + "' WHERE PARM_NAME = 'POLICY_CVG_TYPE'");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='StrataWare']");
                        if (objElm != null)
                        {
                            if (!string.Equals(objElm.InnerText, "True", StringComparison.InvariantCultureIgnoreCase))
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='EnableSingleuser'");
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
                            }


                        }
                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnableSingleuser']");
                        if (objElm != null)
                        {
                            if (!string.Equals(objElm.InnerText, "True", StringComparison.InvariantCultureIgnoreCase))
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
                            }


                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseEntityRole']");
                        if (objElm != null)
                        {

                            if (objElm.InnerText == "True")
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");


                        }
                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='UseMultiCurrency']");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "True")
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='USE_BRS'");

                            }
                        }
                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='BaseCurrencyType']");
                        if (objElm != null)
                            objElm.InnerText = UTILITY.GetCode(objElm.Attributes["codeid"].Value, ConnectString, m_iClientId, configKeys, connectionStrings);
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/HierarchyLevelValues");
                        XmlElement objcustomehierarchyflag = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
                        if (objElm != null && Conversion.ConvertStrToBool(objcustomehierarchyflag.InnerText))
                        {
                            string[] strLevels = objElm.InnerText.Split('|');
                            strLevels = strLevels.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                            string sColName = string.Empty;
                            sSQL = "CREATE TABLE CUSTOM_HIERARCHY ( ";
                            if (objCon.DatabaseType.ToString() == Constants.DB_SQLSRVR)
                            {
                                for (int i = 0; i < strLevels.Length - 1; i++)
                                {
                                    sColName = sColName + strLevels[i].Replace(" ", "_").ToUpper() + "_EID INT NULL" + ",";
                                }
                                sColName = sColName.TrimEnd(',');
                            }
                            else if (objCon.DatabaseType.ToString() == Constants.DB_ORACLE)
                            {
                                for (int i = 0; i < strLevels.Length - 1; i++)
                                {

                                    sColName = sColName + strLevels[i].Replace(" ", "_").ToUpper() + "_EID NUMBER(10,0) NULL" + ",";
                                }
                                sColName = sColName.TrimEnd(',');

                            }
                            sSQL = sSQL + sColName + " )";
                            objCon.ExecuteNonQuery(sSQL);
                            int iParentTableId = 0;
                            for (int i = 0; i < strLevels.Length; i++)
                            {

                                if (i == 0)
                                {
                                    iParentTableId = UpdateGlossary(strLevels[i].Replace(" ", "_").ToUpper() + "_CH", strLevels[i], 11, 1033, 0, objCon);
                                }
                                else
                                {
                                    iParentTableId = UpdateGlossary(strLevels[i].Replace(" ", "_").ToUpper() + "_CH", strLevels[i], 11, 1033, iParentTableId, objCon);
                                }

                            }


                        }
                    }
                }

                DisableSSO();
                return XMLDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }
            finally
            {
                objElm = null;
            }
        }

        private void SaveDigital360Settings(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            string sControlType = string.Empty;
            string sValue = string.Empty;
            SysSettings objSettings = new Claims.Settings.SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);

            try
            {
                foreach (string sPropertyName in arrSystemFields.Keys)
                {
                    objNode = p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                    if (objNode != null)
                    {
                        sControlType = ((XmlElement)objNode).GetAttribute("type").Trim().ToLower();
                        switch (sControlType)
                        {
                            case "radio":
                            case "combobox":
                                sValue = ((XmlElement)objNode).GetAttribute("value").ToUpper() == "NULL" ? "null" : ((XmlElement)objNode).GetAttribute("value");
                                break;
                            case "checkbox":
                                sValue = objNode.InnerText.ToLower() == "true" ? "-1" : "0";
                                break;
                            case "date":
                                sValue = Conversion.GetDate(objNode.InnerText);
                                break;
                            case "time":
                                sValue = Conversion.GetTime(objNode.InnerText);
                                break;
                            case "code":
                                sValue = ((XmlElement)objNode).GetAttribute("codeid");
                                break;
                            case "orgh":
                                sValue = ((XmlElement)objNode).GetAttribute("codeid");
                                break;
                            case "numeric":
                                sValue = objNode.InnerText == "" ? "0" : objNode.InnerText;
                                break;
                            default:
                                XmlNode node = objNode.Attributes["codeid"];
                                if (node != null)
                                {
                                    sValue = node.Value;
                                }
                                else
                                {
                                    sValue = objNode.InnerText.ToUpper() == "NULL" ? "null" : objNode.InnerText;
                                }
                                break;
                        }
                        objSettings.AssignSystemSettings(arrSystemFields[sPropertyName].ToString(), sValue);
                    }
                }
                objSettings.SaveSystemSettings();
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }
        }
        
        private void DisableSSO()
        {
            string m_sConnectionStrSecurity = connectionStrings.RMXSecurity;
            string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_SSO'";
            bool isSSOLicenced = false;
            using (DbReader reader = DbFactory.GetDbReader(ConnectString, sQuery))
            {
                if (reader.Read())
                {
                    isSSOLicenced = Conversion.ConvertStrToBool(reader.GetString("STR_PARM_VALUE"));
                }
            }
            if (!isSSOLicenced)
            {
                sQuery = "";
                sQuery = "UPDATE AUTH_PROVIDER SET ENABLED=0 WHERE AUTH_PROVIDER_TYPE_ID=3";
                DbFactory.ExecuteNonQuery(m_sConnectionStrSecurity, sQuery);
            }
        }
       
        /// <summary>
        /// Update the Glossary table for custom hierarchy 
        /// </summary>
        /// <param name="sSysTableName">System table Name</param>
        /// <param name="sUserTableName">User Table Name</param>
        /// <param name="iGlossType">Glossary Type</param>
        /// <param name="iNLSCode">Language Code</param>
        /// <param name="lParentTableID">Parent table Id</param>
        /// <param name="objCon">Connection Object</param>
        /// <returns></returns>
        private int UpdateGlossary(string sSysTableName, string sUserTableName, int iGlossType, int iNLSCode, int lParentTableID, DbConnection objCon)
        {
            string sSQL = string.Empty;
            int iTableID = 0;
            sSQL = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '" + sSysTableName.Trim() + "'";
            iTableID = Convert.ToInt32(objCon.ExecuteScalar(sSQL));

            if (iTableID == 0)
            {

                sSQL = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
                iTableID = Convert.ToInt32(objCon.ExecuteScalar(sSQL));

                sSQL = String.Format("UPDATE GLOSSARY SET NEXT_UNIQUE_ID={0} WHERE SYSTEM_TABLE_NAME='{1}'", iTableID + 1, "GLOSSARY");
                objCon.ExecuteNonQuery(sSQL);
            }
            if (iTableID <= 0)
            {
                iTableID = 0;
            }
            if (lParentTableID == 0)
            {
                sSQL = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE, NEXT_UNIQUE_ID, " +
                       "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) " +
                       "VALUES(" + iTableID + ",'" + sSysTableName.Trim() + "'," + 11 + ",0,0,0,0,0,0)";
            }
            else
            {
                sSQL = "INSERT INTO GLOSSARY (TABLE_ID, SYSTEM_TABLE_NAME, GLOSSARY_TYPE_CODE,RELATED_TABLE_ID,NEXT_UNIQUE_ID, " +
                       "DELETED_FLAG, REQD_REL_TABL_FLAG, ATTACHMENTS_FLAG, REQD_IND_TABL_FLAG, LINE_OF_BUS_FLAG) " +
                       "VALUES(" + iTableID + ",'" + sSysTableName.Trim() + "'," + 11 + "," + lParentTableID + ",0,0,1,0,0,0)";
            }
            objCon.ExecuteNonQuery(sSQL);

            sSQL = "INSERT INTO GLOSSARY_TEXT (TABLE_ID, TABLE_NAME, LANGUAGE_CODE,DTTM_RCD_ADDED ,DTTM_RCD_LAST_UPD ,ADDED_BY_USER ,UPDATED_BY_USER) VALUES(" + iTableID + ",'" + sUserTableName + "'," + iNLSCode + ",'" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','" + DateTime.Now.ToString("yyyyMMddHHmmss") + "','SYSTEM' ,'SYSTEM')";
            objCon.ExecuteNonQuery(sSQL);

            string sTmp = DateTime.Now.ToString("yyyyMMddHHmm00");
            sSQL = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE = '" + sTmp + "'  WHERE SYSTEM_TABLE_NAME = 'GLOSSARY'";
            objCon.ExecuteNonQuery(sSQL);
            return iTableID;
        }
        
        private void GetSystemSettings(XmlDocument p_objXmlDocument)
        {
            XmlElement objXmlElement = null;
            string sControlType = string.Empty;
            string sValue = string.Empty;
            Claims.Settings.SysSettings objSettings = new Claims.Settings.SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
            foreach (string sPropertyName in arrSystemFields.Keys)
            {

                objXmlElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                if (objXmlElement != null)
                {
                    sValue = objSettings.RetrieveSystemSettings(arrSystemFields[sPropertyName].ToString());
                    sControlType = objXmlElement.GetAttribute("type").ToLower();
                    switch (sControlType)
                    {
                        case "checkbox":
                            if (sValue.Equals("-1") || sValue.Equals("1") || sValue.Equals("True"))
                                objXmlElement.InnerText = "True";
                            else
                                objXmlElement.InnerText = "";
                            break;
                        
                        case "radio":
                        case "combobox":
                            objXmlElement.SetAttribute("value", sValue);
                            break;
                        case "date":
                            objXmlElement.InnerText = Conversion.GetDBDateFormat(sValue, "d");
                            break;
                        case "time":
                            objXmlElement.InnerText = Conversion.GetDBTimeFormat(sValue, "t");
                            break;
                        case "code":
                            objXmlElement.SetAttribute("codeid", sValue);
                            objXmlElement.InnerText = UTILITY.GetCode(sValue, ConnectString, m_iClientId, configKeys, connectionStrings);
                            break;
                        case "orgh":
                            objXmlElement.SetAttribute("codeid", sValue);
                            objXmlElement.InnerText = UTILITY.GetOrg(sValue, ConnectString, m_iClientId, configKeys, connectionStrings);
                            
                            break;

                        default:
                            objXmlElement.InnerText = sValue;
                            break;
                    }
                }
            }
        }
        private void SaveSystemSettings(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            string sControlType = string.Empty;
            string sValue = string.Empty;
            Claims.Settings.SysSettings objSettings = new Claims.Settings.SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
            try
            {
                foreach (string sPropertyName in arrSystemFields.Keys)
                {
                    objNode = p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                    if (objNode != null)
                    {
                        if (sPropertyName.Equals("XybionMBREnable") && !objSettings.XybionMBREnable && objNode.InnerText.ToLower().Equals("true"))
                        {
                            this.UpdateCheckOptions();
                        }

                        sControlType = ((XmlElement)objNode).GetAttribute("type").Trim().ToLower();
                        switch (sControlType)
                        {
                            case "radio":
                            case "combobox":
                                sValue = ((XmlElement)objNode).GetAttribute("value").ToUpper() == "NULL" ? "null" : ((XmlElement)objNode).GetAttribute("value");
                                break;
                            case "checkbox":
                                sValue = objNode.InnerText.ToLower() == "true" ? "-1" : "0";
                                break;
                            case "date":
                                sValue = Conversion.GetDate(objNode.InnerText);
                                break;
                            case "time":
                                sValue = Conversion.GetTime(objNode.InnerText);
                                break;
                            case "code":
                                sValue = ((XmlElement)objNode).GetAttribute("codeid");
                                break;
                            case "orgh":
                                sValue = ((XmlElement)objNode).GetAttribute("codeid");

                                break;

                            case "numeric":
                                sValue = objNode.InnerText == "" ? "0" : objNode.InnerText;
                                break;
                            default:
                                
                                sValue = objNode.InnerText.ToUpper() == "NULL" ? "null" : objNode.InnerText;
                                break;
                        }
                        objSettings.AssignSystemSettings(arrSystemFields[sPropertyName].ToString(), sValue);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("SystemParameter.ValidateXml", m_iClientId));
                    }
                }
                objSettings.SaveSystemSettings();
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }
            
        }

        private void UpdateCheckOptions()
        {
            string sSql = string.Empty;
            try
            {
                sSql = "UPDATE CHECK_OPTIONS SET PRINT_EOB_STUB = 0, PRINT_STUB_DETAIL = 0, PRT_CLMNT_EOB = 0, PRT_PAYEE_EOB = 0, PRT_EOB_DESC = 0, EOB_DESC_NEXT = 0";
                DbFactory.ExecuteNonQuery(this.ConnectString, sSql);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Checks for the Use Case Management password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseCaseMgt(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "";
            string sPwdKey = "";
            XmlNode objNode = null;

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSCM", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseCaseMgt.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

       
        /// <summary>
        /// Checks for the Use Script Editor password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseScriptEditor(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";

            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSSE", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseScriptEditor.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Claim Deletion Tool Licensing
        /// Prateek Narula
        /// JIRA # RMA-26666
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseClaimDelTool(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSCDT", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseCliamDelTool.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }


        /// <summary>
        /// Checks for the Use Carrier Claims password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseCarrierClaims(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSCC", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseCarrierClaims.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }


        /// <summary>
        /// Checks for the Use Bill Review System password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseBRS(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSBRS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseBRS.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Checks for Activating the Lines of Business (GC,DI,PC,VA,WC and HC)  //troy9 Added HC
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseLOB(XmlDocument p_objXmlDoc, string sLOB, string clientDsn)
        {
            string sPwd = string.Empty, sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYS" + sLOB, ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Use" + sLOB + "LOB.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Checks for the Use Enhanced Policy Flag password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseEnhPol(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "";
            string sPwdKey = "";

            XmlNode objNode = null;
            string sSelectedLOB = string.Empty;
            string sSelectedLOBShortCode = string.Empty;
            ArrayList AdditionalLicenseParams = new ArrayList();
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSEP", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseEnhPol.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Generate the License key for Policy,BRS,Case Management and other modules.
        ///Additional Parameters required to Generate License.This seggregates as
        /// for which module license is being generated.
        ///Parameter 1 : Module Name e.g for Policy "ENHPOL" is used.
        ///Parameter 2 : Line of Business . This is required for Policy. 
        ///Other parameters may be added as per the requirement.
        /// </summary>
        public string GenerateLicense(ArrayList AdditionalLicenseParams)
        {
            StringBuilder sLicensekey = null;
            string sEncryptedLicensekey = string.Empty;

            try
            {
                sLicensekey = new StringBuilder();

                foreach (string sVal in AdditionalLicenseParams)
                {
                    if (!string.IsNullOrEmpty(sVal))
                    {
                        sLicensekey.Append(sVal);
                    }
                }

                sEncryptedLicensekey = RMCryptography.EncryptString(sLicensekey.ToString());

                return sEncryptedLicensekey;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.GenLicense.Err", m_iClientId), p_objEx);
            }
            finally
            {
                sLicensekey = null;
            }
        }

        /// <summary>
        /// Checks for the Use Billing System Flag password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UsePolicyBilling(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }

                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSEP", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UsePolicyBilling.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Financial History Change
        /// </summary>
        /// <param name="p_objXmlDoc">Input xml document</param>
        /// <returns>xml input</returns>
        private XmlDocument FinHistChange(XmlDocument p_objXmlDoc)
        {
            DbConnection objCon = null;
            try
            {
                using (objCon = DbFactory.GetDbConnection(base.ConnectString))
                {
                    objCon.Open();
                    objCon.ExecuteNonQuery("UPDATE GLOSSARY SET DTTM_LAST_UPDATE = '00000000' WHERE SYSTEM_TABLE_NAME = 'FINANCIAL_HIST'");
                }
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.FinHistChange.Err", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Get the Time and Expense details
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        private XmlDocument LoadTandEBankAcc(XmlDocument p_objXmlDocument)
        {
            int iFlag = 0;
            string sSQL = "";
            DbReader objRdr = null;
            XmlElement objBankAccElm = null;
            XmlNode objNod = null;
            try
            {
                objNod = p_objXmlDocument.SelectSingleNode("//control[@name='SubBankAcc']");
                if (objNod != null)
                    
                    if (objNod.InnerText == "False")
                    {
                        using (objRdr = DbFactory.GetDbReader(ConnectString, "SELECT USE_SUB_ACCOUNT FROM SYS_PARMS"))
                        {
                            if (objRdr.Read())
                                iFlag = objRdr.GetInt16("USE_SUB_ACCOUNT");
                        }
                    }
                    else
                    {
                        iFlag = Conversion.ConvertStrToInteger(objNod.InnerText);
                    }
               
                if (iFlag == 0)
                    sSQL = "SELECT ACCOUNT_NAME,ACCOUNT_ID FROM ACCOUNT WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY ACCOUNT_NAME ASC";
                else
                    sSQL = "SELECT SUB_ACC_NAME,SUB_ROW_ID FROM BANK_ACC_SUB WHERE OWNER_EID=0 OR OWNER_EID IS NULL ORDER BY SUB_ACC_NAME ASC";
                
                objBankAccElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BankAccount']");
                objBankAccElm.InnerText = "";
                if (objBankAccElm != null)
                {
                    using (objRdr = DbFactory.GetDbReader(ConnectString, sSQL))
                    {
                        if (objRdr.Read())
                        {
                            if (iFlag == 0)
                            {
                                objBankAccElm.SetAttribute("value", objRdr.GetString("ACCOUNT_NAME"));
                                objBankAccElm.InnerText = objRdr.GetInt32("ACCOUNT_ID").ToString();
                            }
                            else
                            {
                                objBankAccElm.SetAttribute("value", objRdr.GetString("SUB_ACC_NAME"));
                                objBankAccElm.InnerText = objRdr.GetInt32("SUB_ROW_ID").ToString();
                            }
                        }
                    }
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.LoadTandEBankAcc.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objBankAccElm = null;
                objNod = null;
            }
        }

        /// <summary>
        /// Checks for the Use Incident Collection password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        /// <param name="clientDsn"></param>
        public XmlDocument UseIncidentCollection(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode = null;
            string sql = string.Empty;
            string licenseModuleNumber = string.Empty;
            string licensename = string.Empty;
            string licensedate = string.Empty;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwdKey = objNode.InnerText;
                    if (sPwdKey.Equals(RMCryptography.EncryptString(USE_MASTER_KEY)) && File.Exists(umFilepath))
                    {
                        IsUseMaster = true;
                        licensedate = DateTime.Now.ToString("yyyyMMdd");
                        licenseModuleNumber = "-1";
                    }
                    else
                    {
                        licensename = RMCryptography.DecryptString(sPwdKey);
                        licenseModuleNumber = licensename.Split(':').Last();
                        licensedate = licensename.Split(':')[1];
                    }
                }

                DateTime updateDate = DateTime.MinValue;
                DateTime.TryParseExact(licensedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out updateDate);

                if (!(DateTime.Now.Date >= updateDate.AddDays(-1) && DateTime.Now.Date < updateDate.AddDays(8)))
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-2";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                    return p_objXmlDoc;
                }

                if (sPwdKey == GetlicenseSetting(clientDsn, "SYSINCDCL", Conversion.ConvertStrToInteger(licenseModuleNumber), licensedate) || IsUseMaster)
                {
                    string encryptedlicenseModulenumber = RMCryptography.EncryptString(licenseModuleNumber);
                    sql = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + encryptedlicenseModulenumber + "' WHERE PARM_NAME = 'LICENSE_DC'";
                    DbFactory.ExecuteNonQuery(ConnectString, sql);
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseIncidentCollection.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Checks for the Use PSO Reporting System password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UsePSOReportingSys(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSPSORS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UsePSOReportingSys.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        private void UseLegacyCommentsTrigger(XmlDocument p_objXmlDoc)
        {
            int iUseLegacyComments = 0;
            int iUseLgcyComments = 0;
            int iTriggerExist = 0;
            DbReader objRdr = null;
            XmlNode objNode = null;
            DbConnection objDBCon = null;
            string sSQL = "";
            try
            {
                using (objDBCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objDBCon.Open();
                    using (objRdr = objDBCon.ExecuteReader("SELECT USE_LEGACY_COMMENTS FROM SYS_PARMS"))
                    {
                        if (objRdr.Read())
                            iUseLegacyComments = objRdr.GetInt16("USE_LEGACY_COMMENTS");
                    }
                    objNode = p_objXmlDoc.SelectSingleNode("//control[@name='UseLegacyComments']");
                    iUseLgcyComments = Conversion.ConvertStrToInteger(objNode.InnerText);
                    if (iUseLegacyComments != iUseLgcyComments)
                    {
                        if (objDBCon.DatabaseType.ToString() == Constants.DB_SQLSRVR)
                        {
                            sSQL = "SELECT * FROM SYSOBJECTS WHERE NAME = 'MODIFY_CLAIM_COMMENTS' AND XTYPE = 'TR'";
                        }
                        else if (objDBCon.DatabaseType.ToString() == Constants.DB_ORACLE)
                        {
                            int iIndexUID = ConnectString.IndexOf("UID=") + 4;
                            string sOwner = ConnectString.Substring(iIndexUID, ConnectString.IndexOf(";PWD") - iIndexUID);
                            sSQL = "SELECT * FROM ALL_OBJECTS WHERE OBJECT_TYPE = 'TRIGGER' AND OBJECT_NAME='MODIFY_CLAIM_COMMENTS' AND OWNER = '" + sOwner.ToUpper() + "'";
                        }

                        using (objRdr = objDBCon.ExecuteReader(sSQL))
                        {
                            if (objRdr.Read())
                                iTriggerExist = -1;
                            else
                                iTriggerExist = 0;
                        }
                        if (iUseLegacyComments == 0 && iUseLgcyComments == -1)
                        {
                            if (iTriggerExist == 0)
                            {
                                RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                                if (objDBCon.DatabaseType.ToString() == Constants.DB_SQLSRVR)
                                {
                                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"Claims\Comment_SQL_Trigger.sql");
                                    ExcecuteScript(sPath, false, objDBCon);
                                }
                                else if (objDBCon.DatabaseType.ToString() == Constants.DB_ORACLE)
                                {
                                    string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, @"Claims\Comment_Oracle_Trigger.sql");
                                    ExcecuteScript(sPath, false, objDBCon);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;

            }
            finally
            {
                objNode = null;
            }
        }

        private void RunSql(string p_sSql, DbConnection p_objConnection)
        {
            try
            {
                p_objConnection.ExecuteNonQuery(p_sSql);
            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
        }

        private void ExcecuteScript(string p_sScriptFilePath, bool p_bIgnoreErrors, DbConnection p_objConn)
        {
            string sContent;
            bool bIsProceed = false;
            string sSQL = "";
            try
            {
                using (StreamReader objReader = File.OpenText(p_sScriptFilePath))
                {
                    while (true)
                    {
                        if ((sContent = objReader.ReadLine()) != null)
                        {
                            if (sContent.Trim() != "")
                            {
                                bIsProceed = true;

                                if (sContent.ToUpper().Trim() != "GO" && sContent.ToUpper().Trim() != "/")
                                {
                                    bIsProceed = false;

                                    sSQL += " " + sContent;
                                }

                                if (bIsProceed)
                                {
                                    if (!p_bIgnoreErrors)
                                        RunSql(sSQL, p_objConn);
                                    else
                                    {
                                        try
                                        {
                                            RunSql(sSQL, p_objConn);

                                        }
                                        catch (Exception)
                                        {
                                        }
                                    }
                                    sSQL = "";
                                }
                            }
                        }
                        else
                            break;
                    }
                    objReader.Close();
                }
            }
            catch (Exception p_objExp)
            {
                throw p_objExp;
            }
        }
       
        private void GetTMUserNameList(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            DbConnection objCon = null;
            string sSql = string.Empty;
            string sGroupName = string.Empty;
            int iUserId = 0;
            int iIsGroup = 0;
            string sLogin_Username = string.Empty;
            string sConcateUserList = string.Empty;

            string sTMUserIdStr = "";
            string sTMUserStr = "";
            string shdnTMUserStr = "";
            string shdnTMGroupStr = "";
            string slstDisplayUserList = "";
            string sDisplayName = "";
            string sDisplayValue = "";
            try
            {
               
                objCon = DbFactory.GetDbConnection(ConnectString);
                objCon.Open();
                sSql = "SELECT * FROM TM_EMAIL_NOTIFICATION_USERLIST";
                using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(ConnectString, sSql))
                {
                    while (objReader.Read())
                    {
                        sDisplayName = "";
                        iUserId = objReader.GetInt("USER_ID");
                        iIsGroup = objReader.GetInt("IS_GROUP");
                        if (iIsGroup == -1)
                            sGroupName = GetGroupName(iUserId, ConnectString);
                        else
                            sLogin_Username = GetUserName(iUserId);
                        sDisplayName = iIsGroup == -1 ? sGroupName : sLogin_Username;
                        sDisplayValue = iIsGroup == -1 ? "G" + iUserId.ToString() : "U" + iUserId.ToString();
                        if (string.IsNullOrEmpty(slstDisplayUserList))
                            slstDisplayUserList = sDisplayValue + "_" + sDisplayName;
                        else
                            slstDisplayUserList = slstDisplayUserList + "," + sDisplayValue + "_" + sDisplayName;
                        if (string.IsNullOrEmpty(sTMUserIdStr))
                        {
                            if (iIsGroup == -1)
                                sTMUserIdStr = "G" + iUserId.ToString();
                            else
                                sTMUserIdStr = "U" + iUserId.ToString();
                        }
                        else
                        {
                            if (iIsGroup == -1)

                                sTMUserIdStr = sTMUserIdStr + " G" + iUserId.ToString();
                            else
                                sTMUserIdStr = sTMUserIdStr + " U" + iUserId.ToString();
                        }
                        if (string.IsNullOrEmpty(sTMUserStr))
                            sTMUserStr = sGroupName;
                        else
                            sTMUserStr = sTMUserStr + " " + sGroupName;
                        if (iIsGroup == 0)
                        {
                            if (string.IsNullOrEmpty(shdnTMUserStr))
                            {
                                shdnTMUserStr = "U" + iUserId.ToString();
                            }
                            else
                            {
                                shdnTMUserStr = shdnTMUserStr + ",U" + iUserId.ToString();
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(shdnTMUserStr))
                            {
                                shdnTMGroupStr = "G" + iUserId.ToString();
                            }
                            else
                            {
                                shdnTMGroupStr = shdnTMUserStr + ",G" + iUserId;
                            }

                        }

                    } 
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='hdnlstDisplayUserList']");
                if (objElm != null)
                    objElm.InnerText = slstDisplayUserList;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserIdStr']");
                if (objElm != null)
                    objElm.InnerText = sTMUserIdStr;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserStr']");
                if (objElm != null)
                    objElm.InnerText = sTMUserStr;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='hdnTMUserStr']");
                if (objElm != null)
                    objElm.InnerText = shdnTMUserStr;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='hdnTMGroupStr']");
                if (objElm != null)
                    objElm.InnerText = shdnTMGroupStr;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GetGroupName(int iGroupID, string sConnStr)
        {
            string sUserName = string.Empty;

            try
            {
                sUserName = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(sConnStr, "SELECT GROUP_NAME FROM  USER_GROUPS WHERE GROUP_ID=" + iGroupID));
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("SystemParameters.GetGroupName", m_iClientId), e);//sonali
            }
            return sUserName;
        }

        private string GetUserName(int iUserId)
        {
            string sUserName = string.Empty;

            try
            {
                
                sUserName = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(connectionStrings.RMXSecurity, "SELECT DISTINCT  LOGIN_NAME FROM  USER_DETAILS_TABLE WHERE USER_ID=" + iUserId));
                
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("SystemParameters.GetUserName", m_iClientId), e);//sonali
            }
            return sUserName;
        }
       

        /// <summary>
        /// Checks for the Use Single Sign On password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseSSO(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSSSO", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseSSO.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseRuleEngine(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSRE", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseRuleEngine.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseToken(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSToken", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseRuleEngine.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Use Temporary Access
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseTempAccess(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSTA", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseTemporaryAccess.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseMedicalManagement(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }

                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSMM", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseMedicalManagement.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseDocumentSearch(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSDS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseDocumentSearch.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseODGMT(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSODGMTG", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseODGMTAndRTW.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }
        /// <summary>
        /// ODG MT And RTW Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseODGRTW(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSODGRTW", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseODGMTAndRTW.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        
        /// <summary>
        /// Xybion Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns> 
        public XmlDocument UseXybionMBR(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSXYBMBR", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseXybion.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }
       


        /// <summary>
        /// ODG Reserve Calculator Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseODGRC(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath))
                {
                    if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSODGRC", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                else
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseODGRC.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }
        private string GetlicenseSetting(string dsn, string settingName, int licenseModulenumber, string licensedate)
        {
            SysSettings objSysSetting = null;
            string licenseKey = string.Empty;
            string sSQL = string.Empty;
            try
            {
                objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                string clientName = objSysSetting.ClientName;
                string license = settingName + ":" + licensedate + ":" + clientName + ":" + dsn + ":" + licenseModulenumber;
                licenseKey = RMCryptography.EncryptString(license);
                return licenseKey;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encryptedLicense"></param>
        /// <returns></returns>
        private static string GetExactKey(string encryptedLicense)
        {
            string key = string.Empty;
            for (int i = 1; i <= encryptedLicense.Length; i++)
            {
                key = key + encryptedLicense[i - 1];
                if (i % 5 == 0 && i != encryptedLicense.Length)
                    key = key + "-";

            }
            return key.ToUpper();

        }


    }
}

