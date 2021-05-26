using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Security.Encryption;
using Claims.Settings;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Extensions.FileProviders;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    /// <summary>
    ///Purpose :   Implements the System Parameter form
    /// </summary>
    public class SystemParameter : UtilitiesBase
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
            {"DeleteAllClaimDiaries","DELETE_ALL_CLAIM_DIARIES"},
            {"OracleCaseIns","ORACLE_CASE_INS"},
             {"MultipleReInsurer","MULTIPLE_REINSURER"},
             {"UseBrokerBES","USE_BROKER_BES"},
              {"AutoLaunchDiary","AUTO_LAUNCH_DIARY"},
            {"DefAssignedTo","DEFAULT_ASSIGNED_TO"},
            {"DenDiaries","REVIEWED_DIARIES_DEN"},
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
            {"UseLegacyComments","USE_LEGACY_COMMENTS"},
            {"RMXLSSEnable","RMX_LSS_ENABLE"},
            {"FreezeDiaryCompletionDate", "FREEZE_DIARY_COMPLETION_DT"},
             {"StratawareConsumerUrl", "CONSUMERURL"},
            {"StratwareServiceUrl", "SERVICEURL"}
        };


        private Hashtable arrSystemFields;
        string umFilepath = AppDomain.CurrentDomain.BaseDirectory + "/umFile.txt";
        bool IsUseMaster = false;
        private string strUserName = string.Empty;
        private int intUserId = 0;
        private int nativeLangCode = 0;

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
        public SystemParameter(string p_sConnString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_sConnString, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        public SystemParameter(string p_sConnString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserName, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            strUserName = p_sUserName;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        public SystemParameter(string p_sConnString, int p_sUserId, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserId, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            intUserId = p_sUserId;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        public SystemParameter(string p_sConnString, int p_sUserId, int languageCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnString, p_sUserId, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            intUserId = p_sUserId;
            nativeLangCode = languageCode;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        #region System Parameter Modules Names
        private const string USE_RULE_ENGINE_KEY = "USERULENGINE";
        private const string USE_XYBION_DOC_INTERFACE_KEY = "USEXYBION";
        private const string USE_MASTER_KEY = "USEMASTER";
        private const string USE_CDTIntegration_KEY = "UseCDTIntegration";
        private const string CDTIntegrationURL_KEY = "CDTIntegrationURL";
        private const string CANVAS_DOCUMENT_TYPE = "CanvasDocumentType";
        private const string NOTE_TYPE_ID = "NoteType";
        private const string USE_ENTITY_CLEANUP = "USEENTITYCLEANUP";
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
            arrSystemFields.Add("UsePaperVisionInterface", "USE_PAPERVISION");
            arrSystemFields.Add("UseAdjusterStatusTracking", "USE_ADJ_STATUS_TRACK");
            arrSystemFields.Add("ResultQuickLkpUp", "QCKLKPUP_USER_LIMIT");
            arrSystemFields.Add("TypeaheadLengthOthers", "TYPEAHEAD_OTHERS");
            arrSystemFields.Add("TypeaheadLengthEnitity", "TYPEAHEAD_ENTITY");
            arrSystemFields.Add("DoOfacCheck", "DO_OFAC_CHECK");
            arrSystemFields.Add("ResultPayeeCheckReview", "RECORDS_PAYEE_REVIEW");
            arrSystemFields.Add("FreezeSuppFreeText", "FREEZE_SUP_TEXT_FLAG");
            arrSystemFields.Add("FreezePayOrderFreeText", "FREEZE_PAY_TEXT_FLAG");
            arrSystemFields.Add("DateStampHTMLText", "DATE_STAMP_HTML");
            arrSystemFields.Add("MaxDiscTier", "MAX_DISC_TIER");
            arrSystemFields.Add("MaxDiscounts", "MAX_DISCOUNTS");
            arrSystemFields.Add("UnitStat", "UNIT_STAT");
            arrSystemFields.Add("AutoPopulateDpt", "AUTO_POPU_DPT");
            arrSystemFields.Add("AutoFillDpteid", "AUTO_POPU_DPT_ID");
            arrSystemFields.Add("EnhNotePolicyInClaim", "ENH_NOTE_POL_CLAIM");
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
            arrSystemFields.Add("UseMediaViewInterface", "USE_MEDIA_VIEW");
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
            arrSystemFields.Add("SearchCodeDescription", "SEARCH_CODE_DESC");
            arrSystemFields.Add("ClaimantLength", "CLAIMANT_LENGTH");
            arrSystemFields.Add("AllowNotesAtClaimant", "ENH_NOTE_CLMNT");
            arrSystemFields.Add("UseDraftNotes", "USE_DRFTNOTE_SETTNGS");
            arrSystemFields.Add("NoReqFieldsForPolicySearch", "NO_REQ_FLD_POLSEARCH");
            arrSystemFields.Add("UseStagingPolicySystem", "USE_STAGING_POL_SYS");
            arrSystemFields.Add("UseEntityRole", "USE_ENTITY_ROLE");
            arrSystemFields.Add("UseInsuredClaimDept", "INS_CLM_DEPT_FLAG");
            arrSystemFields.Add("UseTPA", "USE_TPA");
            arrSystemFields.Add("UseDCIReportingFields", "USE_DCI_FIELDS");
            arrSystemFields.Add("UseCLUEReportingFields", "USE_CLUE_FIELDS");
            arrSystemFields.Add("UseClientProgram", "USE_CLIENT_PROGRAM");
            arrSystemFields.Add("UseNMVTISReqFields", "USE_NMVTIS_FIELDS");
            arrSystemFields.Add("UseImgRight", "USE_IMAGE_RIGHT");
            arrSystemFields.Add("UseImgRightWebService", "USE_IMAGE_RIGHT_WS");
            arrSystemFields.Add("AllowAutoLogin", "ALLOW_AUTO_LOGIN");
            arrSystemFields.Add("AddModifyAddress", "ADD_ADDRESS_FLAG");
            arrSystemFields.Add("AllowEditingOfEnhNotesPdfReport", "ENH_NOTE_PDF_EDITING");
            arrSystemFields.Add("EnhNotesPDFReportEditingPassword", "ENH_NOTE_PDF_PASWORD");
            arrSystemFields.Add("UseDigital360", "USE_DIGITAL_360");
            arrSystemFields.Add("Digital360Url", "DIGITAL_360_URL");
            arrSystemFields.Add("Digital360Token", "DIGITAL_360_TOKEN");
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
            arrSystemFields.Add("UseSSO", "USE_SSO");
            arrSystemFields.Add("UseRuleEngine", "USE_RULE_ENGINE");
            arrSystemFields.Add("UseMedicalManagement", "USE_MED_MNGMT");
            arrSystemFields.Add("UseDocumentSearch", "IS_ELASTIC_ENABLED");
            arrSystemFields.Add("UseXybionDocumentInterface", "USE_XYBION_DOC_KEY");
            arrSystemFields.Add("XybioncommonUser", "XYBION_COM_USER");
            arrSystemFields.Add("XybionSSORedirect", "XYBION_SSO_REDIRECT");
            arrSystemFields.Add("EnhancedNotesThreshold", "ENH_NOTE_LIMIT");
            arrSystemFields.Add("RmxAmlEnable", "RMX_AML_ENABLE");
            arrSystemFields.Add("AmaliAddURL", "AML_ADD_URL");
            arrSystemFields.Add("AmaliTokenURL", "AML_TOKEN_URL");
            arrSystemFields.Add("ReserveTypeCodeAml", "AML_RESERVE_TYPE");
            arrSystemFields.Add("AmaliUser", "AML_USER");
            arrSystemFields.Add("TransTypeCodeAml", "AML_TRANS_TYPE");
            arrSystemFields.Add("AmaliPwd", "AML_PWD");
            arrSystemFields.Add("ReserveSubtypecodeAml", "AML_RESERVE_SUB_TYPE");
            arrSystemFields.Add("AmlBankAcc", "AML_BNKACT");
            arrSystemFields.Add("RmxVPEnable", "RMX_VP_ENABLE");
            arrSystemFields.Add("VPAuthToken", "VP_AUTH_TOKEN");
            arrSystemFields.Add("VPAPIURL", "VP_API_URL");
            arrSystemFields.Add("UseToken", "USE_TOKEN");
            arrSystemFields.Add("IsEmailIdInToken", "ADD_EMAIL_TOKEN");
            arrSystemFields.Add("UseIncidentCollection", "USE_INCIDENT_DATA");
            arrSystemFields.Add("UseCDTIntegration", "USE_CDTIntegration");
            arrSystemFields.Add("CDTIntegrationURL", "CDTIntegrationURL");
            arrSystemFields.Add("XybionDocumentBaseUrl", "XYBION_DOC_BASE_URL");
            arrSystemFields.Add("XybionDocumentUserName", "XYBION_DOC_USER_ID");
            arrSystemFields.Add("XybionDocumentPassword", "XYBION_DOC_PASS");
            arrSystemFields.Add("XybionDocumentQuery", "XYBION_DOC_QUERY_ID");
            arrSystemFields.Add("XybionDocumentRootFolder", "XYBION_DOC_ROOT_ID");
            arrSystemFields.Add("XybionThirdPartIdentifier", "XYBION_TP_IDENTIFIER");
            arrSystemFields.Add("UsePremonition", "USE_PREMONITION");
            arrSystemFields.Add("OpenPremonitionInNewWindow", "PREMONITION_NEW_WIN");
            arrSystemFields.Add("PremonitionAppURL", "PREMONITION_APP_URL");
            arrSystemFields.Add("PremonitionTPInd", "PREMONITION_TP_IND");
            arrSystemFields.Add("UseEntityCleanUp", "USE_ENTITY_CLEANUP");
            arrSystemFields.Add("ChangePayeeName", "CHANGE_PAYEE_NAME");
            arrSystemFields.Add("ODGRTWEnable", "ODG_RTW_ENABLE");
            arrSystemFields.Add("ODGRTWAPIURL", "ODG_RTWAPI_URL");
            arrSystemFields.Add("ODGRTWAuthToken", "ODG_RTWAuth_Token");
            arrSystemFields.Add("ODGRiskScoreEnable", "ODG_RISKSCORE_Enable");
            arrSystemFields.Add("ODGInterfaceName", "ODG_INTERFACE_NAME");
            arrSystemFields.Add("ODGMTUserName", "ODG_MTUser_Name");
            arrSystemFields.Add("ODGMTPwd", "ODG_MTPwd");
            arrSystemFields.Add("ODGRMTURL", "ODGR_MTURL");
            arrSystemFields.Add("XybionMBREnable", "USE_XYBION_MBR");
            arrSystemFields.Add("XybionMBRURL", "XybionMBRURL");
            arrSystemFields.Add("XybionTPIName", "XYBION_TPI_NAME");
            arrSystemFields.Add("XybionMBRUserName", "Xybion_MBR_UserName");
            arrSystemFields.Add("XybionMBRPassword", "Xybion_MBR_Password");
            arrSystemFields.Add("XybionMBRDownloadStatus", "XYBION_MBR_DOWNLOAD");
            arrSystemFields.Add("XybionMBRUploadStatus", "XYBION_MBR_UPLOAD");
            arrSystemFields.Add("XybionMBRBankAccXyb", "XYBION_MBR_BANK_ACC");
            arrSystemFields.Add("ODGRCENABLE", "ODG_RC_ENABLE");
            arrSystemFields.Add("ODGRCAPIURL", "ODG_RCAPI_URL");
            arrSystemFields.Add("ODGRCAUTHTOKEN", "ODG_RCAUTH_TOKEN");
            arrSystemFields.Add("MemoHeight", "MEMO_HEIGHT");
            arrSystemFields.Add("CanvasDocumentType", "CANVAS_DOCUMENT_TYPE");
            arrSystemFields.Add("NoteType", "NOTE_TYPE_ID");

            arrSystemFields.Add("ElasticSearchLimit", "ELASTIC_LIMIT");
            arrSystemFields.Add("ElasticIndexName", "ELASTIC_INDEX_NAME");
            arrSystemFields.Add("ElasticSearchPWD", "ELASTIC_SEARCH_PWD");
            arrSystemFields.Add("ElasticSearchUser", "ELASTIC_USER");
            arrSystemFields.Add("ElasticSearchURL", "ELASTC_SEARCH_URL");
            arrSystemFields.Add("ElasticSearchAPI", "ELASTIC_SEARCH_API");
            arrSystemFields.Add("ElasticSearchFileSize", "ELASTIC_FILE_SIZE");
            arrSystemFields.Add("ElasticSearchAllowOCR", "ELASTIC_ALLOW_OCR");
            arrSystemFields.Add("ElasticSearchTikaOCRUrl", "ELASTIC_TIKA_OCR");
            arrSystemFields.Add("ElasticSearchTikaNonOCRUrl", "ELASTIC_TIKA_NONOCR");
            arrSystemFields.Add("ElasticSearchFileUpdateLimit", "ELASTIC_FILE_UPD_LT");
            arrSystemFields.Add("ElasticSearchFileReIndexLimit", "ELASTIC_REINDEX_LT");

            arrSystemFields.Add("UseCountyOfOriginforPrem", "USE_EVENTCOUNTY_PREM");
            arrSystemFields.Add("DocAttachNotficationDefaultUser", "DOC_ATT_NTY_DLT_USR");
            arrSystemFields.Add("DocAttachEmailSubjectFormat", "DOC_ATT_EML_SUB_FMT");
            arrSystemFields.Add("DocAttachEmailBodyFormat", "DOC_ATT_EML_BDY_FMT");

            //arrSystemFields.Add("ImportToolFileLocSelection", "IT_FILE_LOCATION");
            //arrSystemFields.Add("ImportToolSharedLocation", "IT_SHARED_LOCATION");
            //arrSystemFields.Add("ImportToolServer", "IT_SFTP_SERVER");
            //arrSystemFields.Add("ImportToolUserId", "IT_SFTP_USER_ID");
            //arrSystemFields.Add("ImportToolPassword", "IT_SFTP_PASSWORD");
            //arrSystemFields.Add("ImportToolStagingConnectionStr", "IT_STAG_CONN");
            //arrSystemFields.Add("ImportToolFolder", "IT_SFTP_FOLDER");
            //arrSystemFields.Add("ImportToolStagingDatabase", "IT_STAG_DB");

            arrSystemFields.Add("UseCopart", "USE_COPART");
            arrSystemFields.Add("CopartThirdPartyInterface", "COPART_TP_IND");
            arrSystemFields.Add("CopartSellerCodeSold", "CPRT_VSOLD_SEL_CODE");
            arrSystemFields.Add("CopartSellerCodeAppraised", "CPRT_VAPPR_SEL_CODE");
            arrSystemFields.Add("CopartCompanyCode", "CPRT_CMP_CODE");
            arrSystemFields.Add("CopartVendorCode", "CPRT_VDR_CODE");
            arrSystemFields.Add("PrioritizeAdj", "PRIORITIZE_ADJUSTERS");
	        arrSystemFields.Add("CopartUrl", "CPRT_API_URL");
            arrSystemFields.Add("UseWorkflow", "USE_WORKFLOW");
            arrSystemFields.Add("WorkflowUrl", "WORKFLOW_URL");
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
            XmlElement objLstRow = null;
            XmlElement objRowTxt = null;
            string sValues = string.Empty;
            int iLevelCount = 0;
            SysSettings objSysSetting = null;
            ColLobSettings objLobSettings = null;
            string smtpUserName = string.Empty;
            string smtpPassword = string.Empty;
            try
            {
                XMLDoc = p_objXmlDocument;

                base.Get();

                GetSystemSettings(p_objXmlDocument);

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FileLocationSelection']");
                if (objElm != null)
                {
                    switch (objElm.InnerText)
                    {
                        case "F":
                            objElm.InnerText = "1";
                            break;
                        case "S":
                            objElm.InnerText = "2";
                            break;
                        default:
                            objElm.InnerText = "0";
                            break;
                    }
                }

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
                    string bodyFormatData = objCon.ExecuteString("SELECT STR_PARM_VALUE_LARGE_TEXT FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATT_EML_BDY_FMT'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailBodyFormat']");
                    if (objElm != null)
                    {

                        if (!String.IsNullOrEmpty(bodyFormatData))
                        {
                            string formatString = bodyFormatData.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">");
                            objElm.InnerText = formatString;
                        }
                    }

                    objElm = null;
                    string subFormatData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATT_EML_SUB_FMT'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailSubjectFormat']");
                    if (objElm != null)
                    {
                        objElm.InnerText = subFormatData;
                    }


                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TOKEN'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseToken']");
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
                    string datacollectiontemplates = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DC_TEMPLATES'");
                    string decryptedtemplatestring = RMCryptography.DecryptString(datacollectiontemplates);
                    string templatevalue = decryptedtemplatestring.Split(':')[0];
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDefaultTemplates']");
                    if (objElm != null)
                    {

                        if (!string.IsNullOrEmpty(templatevalue))
                        {
                            objElm.InnerText = templatevalue;
                        }
                        else
                        {
                            objElm.InnerText = "0";
                        }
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
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='NOTE_TYPE_ID'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='NoteType']");
                    if (objElm != null && iDbData == 0)
                        objElm.InnerText = "";

                    objElm = null;
                    string dataProgNote = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_PROGNOTE_OUTLK'");
                    string decryptedstring = RMCryptography.DecryptString(dataProgNote);
                    string value = decryptedstring.Split(':')[0];
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseProgressNotesUsingOutlook']");
                    if (objElm != null)
                    {
                        if (!string.IsNullOrEmpty(value))
                            objElm.InnerText = value;
                        else
                            objElm.InnerText = "0";
                    }

                    objElm = null;
                    string dataDraftNote = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DRFTNOTE_SETTNGS'");
                    string draftdecryptedstring = RMCryptography.DecryptString(dataDraftNote);
                    string draftvalue = draftdecryptedstring.Split(':')[0];
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDraftNotes']");
                    if (objElm != null)
                    {
                        if (!string.IsNullOrEmpty(draftvalue))
                            objElm.InnerText = draftvalue;
                        else
                            objElm.InnerText = "0";
                    }


                    objElm = null;
                    string dataAdjStatusTrack = string.Empty;
                    dataAdjStatusTrack = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ADJ_STATUS_TRACK'");
                    string adjstatusdecryptedstring = RMCryptography.DecryptString(dataAdjStatusTrack);
                    string adjstatusvalue = adjstatusdecryptedstring.Split(':')[0];
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseAdjusterStatusTracking']");
                    if (objElm != null)
                    {
                        if (!string.IsNullOrEmpty(adjstatusvalue))
                            objElm.InnerText = adjstatusvalue;
                        else
                            objElm.InnerText = "0";
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENH_NOTE_LMT_EXCEED'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAttachNotesToClaimAndEmail");
                    if (objElm != null)
                    {
                        objElm.InnerText = iDbData.ToString();
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CANVAS_DOCUMENT_TYPE'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='CanvasDocumentType']");
                    if (objElm != null)
                    {
                        if (iDbData > 0)
                            objElm.InnerText = iDbData.ToString();
                        else
                            objElm.InnerText = "0";
                    }

                    objElm = null;
                    string extendEvalDays = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVAL_EXPIRATION_TIME'");
                    string decryptedDays = RMCryptography.DecryptString(extendEvalDays);
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ExtendEvalMode']");
                    if (objElm != null)
                    {
                        if (!string.IsNullOrEmpty(extendEvalDays))
                            objElm.InnerText = decryptedDays;
                        else
                            objElm.InnerText = "60";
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
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATTCH_NTFY_OPT'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/DocumentAttachNotificationOption");
                    if (objElm != null)
                    {
                        switch (iDbData)
                        {
                            case 0:
                                objElm.SetAttribute("value", "None");
                                objElm.InnerText = "0";
                                break;
                            case 1:
                                objElm.SetAttribute("value", "Diary");
                                objElm.InnerText = "1";
                                break;
                            case 2:
                                objElm.SetAttribute("value", "E-Mail");
                                objElm.InnerText = "2";
                                break;
                            case 3:
                                objElm.SetAttribute("value", "Both");
                                objElm.InnerText = "3";
                                break;
                        }
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='NOTIFY_ADJU_OPTION'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/NotifyAdjuterOption");
                    if (objElm != null)
                    {
                        switch (iDbData)
                        {
                            case 1:
                                objElm.SetAttribute("value", "Notify Current Adjuster");
                                objElm.InnerText = "1";
                                break;
                            case 2:
                                objElm.SetAttribute("value", "Notify All Adjusters");
                                objElm.InnerText = "2";
                                break;

                        }
                    }

                    objElm = null;
                    int remainingCount = default(int);
                    int totalCount = default(int);
                    string encryptedCount = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TEMP_ACCESS_COUNT'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TempAccessCount']");
                    string decryptedValue = RMCryptography.DecryptString(encryptedCount);
                    if (!string.IsNullOrEmpty(decryptedValue))
                    {
                        remainingCount = Conversion.ConvertStrToInteger(decryptedValue.Split(':')[0]);
                        if (remainingCount >= 0)
                            totalCount = Conversion.ConvertStrToInteger(decryptedValue.Split(':')[1]);
                    }
                    if (objElm != null)
                    {
                        if (iDbData == -2)
                        {
                            if (remainingCount < 0)
                                objElm.InnerText = "-1:-1";
                            else
                                objElm.InnerText = remainingCount + ":" + totalCount;
                        }
                        else
                            objElm.InnerText = "0:0";
                    }

                    objElm = null;
                    string evaluationDays = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVAL_EXPIRATION_TIME'");
                    string tempEvalStartDate = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVALUATION_MODE_TIME'");
                    string incidentEvalStartDate = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='EVAL_IC_MODE_TIME'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='tempAccessEval']");
                    XmlElement objElm1 = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='incidentEval']");
                    string decryptedEvaluationDays = RMCryptography.DecryptString(evaluationDays);
                    string decryptedTempEvalStartDate = RMCryptography.DecryptString(tempEvalStartDate);
                    string decryptedIncidentEvalStartDate = RMCryptography.DecryptString(incidentEvalStartDate);
                    int tempAccessMode = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TEMP_ACCESS_LINK'"));
                    int incidentMode = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_INCIDENT_DATA'"));

                    if (objElm != null && !string.IsNullOrEmpty(decryptedEvaluationDays) && !string.IsNullOrEmpty(decryptedTempEvalStartDate) && tempAccessMode == -1)
                    {
                        string tempAccessDate = Conversion.ToDate(decryptedTempEvalStartDate).AddDays(Conversion.ConvertStrToDouble(decryptedEvaluationDays)).ToShortDateString();
                        objElm.InnerText = Conversion.GetUIDate(tempAccessDate, nativeLangCode.ToString(), m_iClientId, configKeys, connectionStrings);
                    }
                    else
                        objElm.InnerText = " ";
                    if (objElm1 != null && !string.IsNullOrEmpty(decryptedEvaluationDays) && !string.IsNullOrEmpty(decryptedIncidentEvalStartDate) && incidentMode == -1)
                    {
                        string dataCollectionDate = Conversion.ToDate(decryptedIncidentEvalStartDate).AddDays(Conversion.ConvertStrToDouble(decryptedEvaluationDays)).ToShortDateString();
                        objElm1.InnerText = Conversion.GetUIDate(dataCollectionDate, nativeLangCode.ToString(), m_iClientId, configKeys, connectionStrings);
                    }
                    else
                        objElm1.InnerText = " ";

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ENTITY_CLEANUP'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseEntityCleanUp']");
                    if (objElm != null && iDbData == -1)
                    {
                        objElm.InnerText = "True";
                    }
                    else
                        objElm.InnerText = "";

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
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLIENT_PROGRAM'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseClientProgram']");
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
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignAdj");
                    if (objElm != null)
                    {
                        objElm.InnerText = iDbData.ToString();
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RPT_DATE_AUTO_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignClaimReported");
                    if (objElm != null)
                    {
                        objElm.InnerText = (iDbData == 1) ? (3).ToString() : iDbData.ToString();
                    }

                    objElm = null;
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TM_EMAIL_NOTI'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                    if (objElm != null)
                    {
                        if (Conversion.ConvertStrToBool(objElm.InnerText))
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                            if (objElm != null)
                            {
                                if (iDbData == 0)
                                    objElm.InnerText = "1";
                                else
                                    objElm.InnerText = "2";
                            }
                        }
                        else
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                            if (objElm != null)
                            {
                                objElm.InnerText = "0";
                            }
                        }

                        GetTMUserNameList(ref p_objXmlDocument);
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
                    //p_objXmlDocument = LoadTandEBankAcc(p_objXmlDocument);

                    objTaskMgr = new TaskManager(m_iClientId, configKeys, connectionStrings);
                    objTaskMgr.GetTasksForTaskMgrDiary(null, out blnIsTaskExist);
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

                    GetPSOEventType(ref p_objXmlDocument);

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
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='FAS_SYSTEM'"));
                    if (iDbData == 0 || iDbData == 1)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FASSystem");
                        if (objElm != null)
                        {
                            objElm.InnerText = iDbData.ToString();
                        }
                    }

                    objElm = null;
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
                    string tokenApiHit = string.Empty;
                    string modeTokenApiHit = string.Empty;
                    tokenApiHit = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TOKEN_API_HIT'");
                    if (!string.IsNullOrEmpty(tokenApiHit))
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TokenApiHitCount']");

                        if (objElm != null)
                        {
                            if (RMCryptography.DecryptString(tokenApiHit).Split(':').Last() == "-2")
                            {
                                if (RMCryptography.DecryptString(tokenApiHit).Split(':')[1] == "-1")
                                    objElm.InnerText = "-1:-1";
                                else
                                    objElm.InnerText = RMCryptography.DecryptString(tokenApiHit).Split(':').First() + ":" + RMCryptography.DecryptString(tokenApiHit).Split(':')[1];

                                modeTokenApiHit = "-2";
                            }
                            else
                            {
                                objElm.InnerText = RMCryptography.DecryptString(tokenApiHit).Split(':').First() + ":" + RMCryptography.DecryptString(tokenApiHit).Split(':')[1];
                                modeTokenApiHit = "-1";
                            }
                        }
                    }
                    objElm = null;
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ModeTokenApiHit']");
                    if (objElm != null)
                    {
                        objElm.InnerText = modeTokenApiHit;
                    }

                    objElm = null;
                    objLobSettings = new ColLobSettings(ConnectString, m_iClientId);
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsEnhancedPolicy']");
                    if (objElm != null)
                    {
                        bool isEnhancedPolicyEnabled = objLobSettings[241].UseEnhPolFlag == -1 || objLobSettings[242].UseEnhPolFlag == -1 || objLobSettings[243].UseEnhPolFlag == -1 || objLobSettings[845].UseEnhPolFlag == -1 || objLobSettings[844].UseEnhPolFlag == -1 || objLobSettings[847].UseEnhPolFlag == -1 || objLobSettings[846].UseEnhPolFlag == -1;
                        objElm.InnerText = Convert.ToString(isEnhancedPolicyEnabled);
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


                    objElm = null;
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsMulticurrency']");
                    if (objElm != null)
                    {
                        objElm.InnerText = Convert.ToString(objSysSetting.UseMultiCurrency);
                    }

                    objElm = null;
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsFinancialkeyPolicyType']");
                    if (objElm != null)
                    {
                        objElm.InnerText = Convert.ToString(objSysSetting.FilterfinancialkeywithPolicyLOB);
                    }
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
            }
        }
        public XmlDocument GetCustomHierarchyLists(XmlDocument p_objXmlDocument)
        {
            return p_objXmlDocument;
        }
        /// <summary>
        /// Assignes PSO excluded Event type
        /// </summary>
        private void GetPSOEventType(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm = null;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp = null;
            XmlElement objElemParent = null;
            XmlNode objNode = null;
            DbReader objReader = null;
            try
            {
                objElemParent = objDOM.CreateElement("PsoEvent");
                objDOM.AppendChild(objElemParent);
                string sSQL = "Select SYS_EVENT_TYPE_PSO.EVENT_TYPE_CODE, CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_EVENT_TYPE_PSO, CODES_TEXT, CODES Where SYS_EVENT_TYPE_PSO.EVENT_TYPE_CODE = CODES.CODE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODES_TEXT.CODE_DESC";

                using (objReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("EventId");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("EVENT_TYPE_CODE")));
                        objDOM.FirstChild.AppendChild(objElemTemp);
                    }
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='PSOEventIdList']");
                if (objElm != null)
                {
                    objElm.RemoveChild(objElm.FirstChild);
                    objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                    objElm.AppendChild(objNode);
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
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
            string defaultTime = "0.0";
            string defaultValues = "True";
            try
            {
                objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                XMLDoc = p_objXmlDocument;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnhNoteTime']");
                if (objElm != null && objElm.InnerText == string.Empty)
                {
                    objElm.InnerText = defaultTime;
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                if (objElm != null)
                {
                    if (string.IsNullOrEmpty(objElm.InnerText) || objElm.InnerText == "0")
                        defaultValues = "False";
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                    objElm.InnerText = defaultValues;
                }

                defaultValues = "True";
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/State");
                if (objElm != null)
                {
                    if (string.IsNullOrEmpty(objElm.InnerText) || objElm.InnerText == "0")
                        defaultValues = "False";
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ShowJurisdiction']");
                    objElm.InnerText = defaultValues;
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FileLocationSelection']");
                if (objElm != null)
                {
                    switch (objElm.InnerText)
                    {
                        case "1":
                            objElm.InnerText = "F";
                            break;
                        case "2":
                            objElm.InnerText = "S";
                            break;
                        default:
                            objElm.InnerText = "N";
                            break;
                    }
                }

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
                        if (!Conversion.ConvertStrToBool(objElm.InnerText))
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

                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionDocumentPassword']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionDocumentPassword']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if ((string.IsNullOrEmpty(objSysSetting.XybionDocumentPassword))
                                || (RMCryptography.EncryptString(objSysSetting.XybionDocumentPassword) != objElm.InnerText))
                            {
                                objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                            }
                        }
                    }

                    objElm = null;
                    if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ElasticSearchPWD']") != null)
                    {
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ElasticSearchPWD']");
                        if (!string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if ((string.IsNullOrEmpty(objSysSetting.ElasticSearchPWD))
                                || (RMCryptography.EncryptString(objSysSetting.ElasticSearchPWD) != objElm.InnerText))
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
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'CASE_MGT_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'CASE_MGT_FLAG'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE_LARGE_TEXT  = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailBodyFormat']");
                        if (objElm != null)
                        {
                            if (!String.IsNullOrEmpty(objElm.InnerText))
                            {
                                string formatString = objElm.InnerText.Replace("<", "&lt;").Replace(">", "&gt;");
                                objCon.ExecuteNonQuery(sSQL + formatString + "' WHERE PARM_NAME = 'DOC_ATT_EML_BDY_FMT'");
                            }
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDefaultTemplates']");
                        int templatelength = 8;
                        string templaterandomNumber = RMUTIL.GenerateRandomKey(templatelength);
                        string templateencryptedRandomNumber = string.Empty;
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                templateencryptedRandomNumber = RMCryptography.EncryptString("-1:" + templaterandomNumber);
                                objCon.ExecuteNonQuery(sSQL + templateencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_DC_TEMPLATES'");
                            }
                            else
                            {
                                templateencryptedRandomNumber = RMCryptography.EncryptString("0:" + templaterandomNumber);
                                objCon.ExecuteNonQuery(sSQL + templateencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_DC_TEMPLATES'");
                                objCon.ExecuteNonQuery(sSQL + RMCryptography.EncryptString("0") + "' WHERE PARM_NAME = 'LICENSE_DC_TEMPLATES'");
                            }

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
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/DocumentAttachNotificationOption");
                        if (objElm != null)
                        {
                            switch (objElm.InnerXml)
                            {
                                case "0":
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'DOC_ATTCH_NTFY_OPT'");
                                    break;
                                case "1":
                                    objCon.ExecuteNonQuery(sSQL + "1' WHERE PARM_NAME = 'DOC_ATTCH_NTFY_OPT'");
                                    break;
                                case "2":
                                    objCon.ExecuteNonQuery(sSQL + "2' WHERE PARM_NAME = 'DOC_ATTCH_NTFY_OPT'");
                                    break;
                                case "3":
                                    objCon.ExecuteNonQuery(sSQL + "3' WHERE PARM_NAME = 'DOC_ATTCH_NTFY_OPT'");
                                    break;
                            }
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/NotifyAdjuterOption");
                        if (objElm != null)
                        {
                            switch (objElm.InnerXml)
                            {
                                case "1":
                                    objCon.ExecuteNonQuery(sSQL + "1' WHERE PARM_NAME = 'NOTIFY_ADJU_OPTION'");
                                    break;
                                case "2":
                                    objCon.ExecuteNonQuery(sSQL + "2' WHERE PARM_NAME = 'NOTIFY_ADJU_OPTION'");
                                    break;

                            }
                        }


                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseToken']");
                        if (objElm != null)
                        {
                            switch (objElm.InnerXml)
                            {

                                case "0":
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TOKEN'");
                                    break;
                                case "-1":
                                    objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_TOKEN'"); // EV
                                    break;
                                case "-2":
                                    objCon.ExecuteNonQuery(sSQL + "-2' WHERE PARM_NAME = 'USE_TOKEN'"); // Lice
                                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TokenApiHit']");
                                    if (objElm != null)
                                    {
                                        long hitCount = Conversion.ConvertObjToInt64(objElm.InnerText, m_iClientId);
                                        if (hitCount > 0 || hitCount == -1)
                                        {
                                            objElm.InnerText = "0";
                                            string apiHitCount = this.UpdateApiHitCount(hitCount);
                                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TokenApiHitCount']");
                                            if (objElm != null)
                                            {
                                                objElm.InnerText = apiHitCount;
                                            }

                                        }
                                    }

                                    break;
                                default:
                                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TOKEN'");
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
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseCLUEReportingFields']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseAdjusterStatusTracking']");
                        int adjstatuslength = 8;
                        string adjstatusrandomNumber = RMUTIL.GenerateRandomKey(adjstatuslength);
                        string adjstatusencryptedRandomNumber = string.Empty;
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                adjstatusencryptedRandomNumber = RMCryptography.EncryptString("-1:" + adjstatusrandomNumber);
                                objCon.ExecuteNonQuery(sSQL + adjstatusencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_ADJ_STATUS_TRACK'");
                            }
                            else
                            {
                                adjstatusencryptedRandomNumber = RMCryptography.EncryptString("0:");
                                objCon.ExecuteNonQuery(sSQL + adjstatusencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_ADJ_STATUS_TRACK'");
                            }
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseClientProgram']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLIENT_PROGRAM'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLIENT_PROGRAM'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseClaimDelTool']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
                        }
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE =";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='NoteType']");
                        string CodeId = string.Empty;

                        if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                        {
                            CodeId = (objElm).GetAttribute("codeid");
                            objCon.ExecuteNonQuery(sSQL + CodeId + " WHERE PARM_NAME = 'NOTE_TYPE_ID'");
                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseProgressNotesUsingOutlook']");
                        int length = 8;
                        string randomNumber = RMUTIL.GenerateRandomKey(length);
                        string encryptedRandomNumber = string.Empty;
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                encryptedRandomNumber = RMCryptography.EncryptString("-1:" + randomNumber);
                                objCon.ExecuteNonQuery(sSQL + encryptedRandomNumber + "' WHERE PARM_NAME = 'USE_PROGNOTE_OUTLK'");
                            }
                            else
                            {
                                encryptedRandomNumber = RMCryptography.EncryptString("0:" + randomNumber);
                                objCon.ExecuteNonQuery(sSQL + encryptedRandomNumber + "' WHERE PARM_NAME = 'USE_PROGNOTE_OUTLK'");
                            }

                        }

                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDraftNotes']");
                        int draftlength = 8;
                        string draftrandomNumber = RMUTIL.GenerateRandomKey(draftlength);
                        string draftencryptedRandomNumber = string.Empty;
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                draftencryptedRandomNumber = RMCryptography.EncryptString("-1:" + draftrandomNumber);
                                objCon.ExecuteNonQuery(sSQL + draftencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_DRFTNOTE_SETTNGS'");
                            }
                            else
                            {
                                draftencryptedRandomNumber = RMCryptography.EncryptString("0:" + draftrandomNumber);
                                objCon.ExecuteNonQuery(sSQL + draftencryptedRandomNumber + "' WHERE PARM_NAME = 'USE_DRFTNOTE_SETTNGS'");
                            }
                        }

                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAttachNotesToClaimAndEmail");
                        if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                        {
                            strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'ENH_NOTE_LMT_EXCEED'", "~STR_PARM_VALUE~"));
                            dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                            objCmd.CommandText = strSQL.ToString();
                            objCmd.Parameters.Clear();
                            DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                        }
                        dictParams.Clear();
                        strSQL.Clear();
                        sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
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
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignAdj");
                        if (objElm != null)
                        {
                            if (!string.IsNullOrEmpty(objElm.InnerText))
                                sParamValue = objElm.InnerText;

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
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignClaimReported");
                        if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                        {
                            if (objElm.InnerText == (3).ToString())
                            {
                                objElm.InnerText = (1).ToString();
                            }
                            sParamValue = objElm.InnerText;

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
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                        if (objElm != null)
                        {
                            if (!string.IsNullOrEmpty(objElm.InnerText))
                            {
                                if (objElm.InnerText == "1")
                                    sParamValue = "0";
                                else
                                    sParamValue = "1";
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
                        if ((XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification") != null)
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                            if (!string.IsNullOrEmpty(objElm.InnerText) && objElm.InnerText != "0")
                            {

                                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserIdList']/UserGroup");
                                if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='TMUserIdList']/UserGroup/TMUserGroup").Count != 0)
                                {
                                    XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='TMUserIdList']/UserGroup/TMUserGroup");
                                    string strUser = string.Empty;
                                    DbWriter objWriter = null;
                                    int iUserId = 0;
                                    foreach (XmlNode node in nodes)
                                    {
                                        if (node != null && ((XmlElement)node).HasAttributes)
                                        {
                                            strUser = ((XmlElement)node).Attributes["value"].Value;
                                            if (!string.IsNullOrEmpty(strUser))
                                            {
                                                objWriter = DbFactory.GetDbWriter(ConnectString);
                                                objWriter.Tables.Add("TM_EMAIL_NOTIFICATION_USERLIST");
                                                iUserId = Conversion.ConvertStrToInteger(strUser.Split("_")[1]);
                                                objWriter.Fields.Add("USER_ID", iUserId);
                                                if (strUser.ToUpper().StartsWith("G"))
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

                        sParamValue = (0).ToString();
                        dictParams.Clear();
                        strSQL.Clear();
                        strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
                        if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskMgrJobFiles']") != null)
                        {
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskMgrJobFiles']");
                            sParamValue = Conversion.ConvertStrToBool(objElm.InnerText) ? "-1" : "0";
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
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");
                        }


                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UsePSOReportingSys']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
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

                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");

                        }
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAllTransTypes']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");

                        }


                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BRS2FeeTbl']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'BRS_2ND_TBL'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'BRS_2ND_TBL'");

                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='PSOEventIdList']/PsoEvent");
                        objCon.ExecuteNonQuery("DELETE from SYS_EVENT_TYPE_PSO");
                        if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='PSOEventIdList']/PsoEvent/EventId").Count != 0)
                        {
                            XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='PSOEventIdList']/PsoEvent/EventId");
                            string strEventType = string.Empty;
                            foreach (XmlNode node in nodes)
                            {
                                if (node != null && ((XmlElement)node).HasAttributes)
                                {
                                    strEventType = ((XmlElement)node).Attributes["value"].Value;
                                    if (!string.IsNullOrEmpty(strEventType))
                                    {
                                        objCon.ExecuteNonQuery("INSERT INTO SYS_EVENT_TYPE_PSO(EVENT_TYPE_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                                            + strEventType + "','" + strUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")");
                                    }
                                }
                            }
                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='MultiCovgPerClm']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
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
                            if (!Conversion.ConvertStrToBool(objElm.InnerText))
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

                        sParamValue = "0";
                        sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FASSystem");
                        if (objElm != null && (objElm.InnerText == "1" || objElm.InnerText == "0"))
                        {
                            sParamValue = objElm.InnerText;
                        }

                        objCon.ExecuteNonQuery(sSQL + sParamValue + "' WHERE PARM_NAME = 'FAS_SYSTEM'");


                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='StrataWare']");
                        if (objElm != null)
                        {
                            if (!Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='EnableSingleuser'");
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
                            }


                        }
                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnableSingleuser']");
                        if (objElm != null)
                        {
                            if (!Conversion.ConvertStrToBool(objElm.InnerText))
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
                            }


                        }

                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/DocumentAttachNotificationOption");
                        if (objElm != null)
                        {
                            if (objElm.InnerText == "0")
                            {
                                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='DOC_ATT_NTY_DLT_USR'");
                            }


                        }

                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseEntityRole']");
                        if (objElm != null)
                        {

                            if (Conversion.ConvertStrToBool(objElm.InnerText))
                                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");
                            else
                                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");


                        }
                        objElm = null;
                        objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='UseMultiCurrency']");
                        if (objElm != null)
                        {
                            if (Conversion.ConvertStrToBool(objElm.InnerText))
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
                objSysSetting.SaveSystemSettings();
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
                                if (Conversion.ConvertStrToBool(objNode.InnerText))
                                    sValue = "-1";
                                else
                                    sValue = "0";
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
                            if (Conversion.ConvertStrToBool(sValue))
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
                        if (sPropertyName.Equals("XybionMBREnable") && !objSettings.XybionMBREnable && Conversion.ConvertStrToBool(objNode.InnerText))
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
                                if (Conversion.ConvertStrToBool(objNode.InnerText))
                                    sValue = "-1";
                                else
                                    sValue = "0";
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Case Management";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Script Editor";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
        /// Checks for the Use Client Program password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseClientProgram(XmlDocument p_objXmlDoc, string clientDsn)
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
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSCPROG", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Client Program";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseClientProgram.Err", m_iClientId), p_objEx);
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Claim Deletion Tool";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Carrier Claims";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Bill Review System";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    switch (sLOB)
                    {
                        case "GC":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "General Claim";
                            break;
                        case "DI":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Non-occupational Claim";
                            break;
                        case "PC":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Property Claim";
                            break;
                        case "VA":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Vehicle Accident Claim";
                            break;
                        case "WC":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Worker's Compensation Claim";
                            break;
                        case "HC":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Health Claim";
                            break;
                        case "LC":
                            p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Life Claim";
                            break;
                    }
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Enhanced Policy";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Policy Billing";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
        /// Checks for the Use data collection templates password.
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save.</param>
        /// <param name="clientDsn">DSN Id.</param>
        /// <returns>XmlDocument with success status.</returns>
        public XmlDocument UseDataCollectionTemplates(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode = null;
            string sql = string.Empty;
            string licenseModuleNumber = string.Empty;
            string licensename = string.Empty;
            string licenseDate = DateTime.Now.ToString("yyyyMMdd");
            bool inValidPasswd = false;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }

                if (sPwdKey == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(this.umFilepath))
                {
                    this.IsUseMaster = true;
                    licenseDate = DateTime.Now.ToString("yyyyMMdd");
                    licenseModuleNumber = "-1";
                }
                else if (!(sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    try
                    {
                        licensename = RMCryptography.DecryptString(sPwdKey);
                        licenseModuleNumber = licensename.Split(':').Last();
                        licenseDate = licensename.Split(':')[1];
                    }
                    catch
                    {
                        inValidPasswd = true;
                    }
                }

                DateTime updateDate = DateTime.MinValue;
                DateTime.TryParseExact(licenseDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out updateDate);

                if (!(DateTime.Now.Date >= updateDate.AddDays(-1) && DateTime.Now.Date < updateDate.AddDays(4)))
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                    return p_objXmlDoc;
                }

                if ((sPwdKey == this.GetlicenseSetting(clientDsn, "SYSTemplates", Conversion.ConvertStrToInteger(licenseModuleNumber), licenseDate) || this.IsUseMaster) && !inValidPasswd)
                {
                    string encryptedlicenseModulenumber = RMCryptography.EncryptString(licenseModuleNumber);
                    sql = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + encryptedlicenseModulenumber + "' WHERE PARM_NAME = 'LICENSE_DC_TEMPLATES'";
                    DbFactory.ExecuteNonQuery(this.ConnectString, sql);
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    // wrong licence key
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Data Collection Templates";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseIncidentCollection.Error", this.m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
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
            string licenseDate = DateTime.Now.ToString("yyyyMMdd");
            bool inValidPasswd = false;

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (sPwdKey == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(umFilepath))
                {
                    IsUseMaster = true;
                    licenseDate = DateTime.Now.ToString("yyyyMMdd");
                    licenseModuleNumber = "-1";
                }
                else if (!(sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    try
                    {
                        licensename = RMCryptography.DecryptString(sPwdKey);
                        licenseModuleNumber = licensename.Split(':').Last();
                        licenseDate = licensename.Split(':')[1];
                    }
                    catch
                    {
                        inValidPasswd = true;
                    }
                }
                DateTime updateDate = DateTime.MinValue;
                DateTime.TryParseExact(licenseDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out updateDate);


                if (!(DateTime.Now.Date >= updateDate.AddDays(-1) && DateTime.Now.Date < updateDate.AddDays(4)))
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                    return p_objXmlDoc;
                }

                if ((sPwdKey == GetlicenseSetting(clientDsn, "SYSINCDCL", Conversion.ConvertStrToInteger(licenseModuleNumber), licenseDate) || IsUseMaster) && !inValidPasswd)
                {
                    string encryptedlicenseModulenumber = RMCryptography.EncryptString(licenseModuleNumber);
                    sql = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '" + encryptedlicenseModulenumber + "' WHERE PARM_NAME = 'LICENSE_DC'";
                    DbFactory.ExecuteNonQuery(ConnectString, sql);
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Incident Collection";

                }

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
        /// Checks for the Use PaperVision Interface password.
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save.</param>
        /// <param name="clientDsn">DSN Id.</param>
        /// <returns>XmlDocument with success status.</returns>
        public XmlDocument UsePaperVisionInterface(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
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

                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(this.umFilepath))
                {
                    this.IsUseMaster = true;
                }

                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSPDS", this.ConnectString, this.m_iClientId, configKeys, connectionStrings) || this.IsUseMaster)
                {
                    // correct pwd
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    // wrong password
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "PaperVision Interface";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UsePaperVisionInterface.Error", this.m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>
        /// Checks for the Use MediaView Interface password.
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save.</param>
        /// <param name="clientDsn">DSN Id.</param>
        /// <returns>XmlDocument with success status.</returns>
        public XmlDocument UseMediaViewInterface(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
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

                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(this.umFilepath))
                {
                    this.IsUseMaster = true;
                }

                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSMVI", this.ConnectString, this.m_iClientId, configKeys, connectionStrings) || this.IsUseMaster)
                {
                    // correct pwd
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    // wrong password
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "MCM Interface";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseMediaViewInterface.Error", this.m_iClientId), p_objEx);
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "PSO Reporting";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
            string sGroupName = string.Empty;
            int userId = 0;
            int isGroup = 0;
            string slogin_Username = string.Empty;
            string displayName = string.Empty;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp = null;
            XmlElement objElemParent = null;
            XmlNode objNode = null;
            try
            {

                using (DbConnection objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    string sSql = "SELECT * FROM TM_EMAIL_NOTIFICATION_USERLIST";
                    objElemParent = objDOM.CreateElement("UserGroup");
                    objDOM.AppendChild(objElemParent);
                    using (DbReader objReader = Claims.Db.DbFactory.ExecuteReader(ConnectString, sSql))
                    {
                        while (objReader.Read())
                        {
                            objElemTemp = objDOM.CreateElement("TMUserGroup");
                            displayName = string.Empty;
                            userId = objReader.GetInt("USER_ID");
                            isGroup = objReader.GetInt32("IS_GROUP");
                            if (isGroup == -1)
                                sGroupName = GetGroupName(userId, ConnectString);
                            else
                                slogin_Username = GetUserName(userId);
                            displayName = isGroup == -1 ? sGroupName : slogin_Username;
                            if (isGroup == -1)
                            {
                                objElemTemp.SetAttribute("value", "Group_" + userId.ToString());
                            }
                            else
                            {
                                objElemTemp.SetAttribute("value", "User_" + userId.ToString());
                            }

                            objDOM.FirstChild.AppendChild(objElemTemp);
                        }
                    }
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserIdList']");
                if (objElm != null)
                {
                    objElm.RemoveChild(objElm.FirstChild);
                    objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                    objElm.AppendChild(objNode);
                }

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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Single Sign On";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Rule Engine";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
            bool IsInValidPasswd = false;
            string plainPswd = string.Empty;
            long hitCount = 0;
            XmlNode objNode = null;
            string licensedate = DateTime.Now.ToString("yyyyMMdd");

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                {
                    IsUseMaster = true;
                    hitCount = -1;
                }
                else if (!(sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    try
                    {
                        plainPswd = RMCryptography.DecryptString(sPwdKey);
                        licensedate = plainPswd.Split(':')[1];
                        hitCount = Conversion.ConvertStrToLong(plainPswd.Split(':')[4]);
                    }
                    catch
                    {
                        IsInValidPasswd = true;
                    }
                }

                DateTime updateDate = DateTime.MinValue;
                DateTime.TryParseExact(licensedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out updateDate);

                if (!(DateTime.Now.Date >= updateDate.AddDays(-1) && DateTime.Now.Date <= updateDate.AddDays(3)))
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                    return p_objXmlDoc;
                }

                if ((sPwdKey == RMUTIL.GetSettingPasswdEncrypted(configKeys, connectionStrings, clientDsn, "SYSToken", ConnectString, m_iClientId, hitCount, licensedate) || IsUseMaster) && !IsInValidPasswd)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = hitCount.ToString();
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Token";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
        /// Use Extend Evaluation Mode
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns>
        public XmlDocument UseExtendEvaluationMode(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            bool inValidPasswd = false;
            string password = string.Empty;
            string evalDays = string.Empty;
            XmlNode objNode = null;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(umFilepath))
                {
                    IsUseMaster = true;
                }
                else if (!(sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    try
                    {
                        password = RMCryptography.DecryptString(sPwdKey);
                        evalDays = password.Split(':')[3];
                    }
                    catch
                    {
                        inValidPasswd = true;
                    }
                }
                if ((sPwdKey == RMUTIL.GetEncryptedEvaluationModeLicense(clientDsn, "SYSEXTEVAL", ConnectString, m_iClientId, evalDays, configKeys, connectionStrings) || IsUseMaster) && !inValidPasswd)
                {
                    SysSettings sysSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                    string evaluationDay = RMCryptography.EncryptString(evalDays);
                    sysSettings.AssignSystemSettings("EVAL_EXPIRATION_TIME", evaluationDay, false);
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = evalDays;
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "extendevaluationmode";

                }
                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseEvaluationMode.Err", m_iClientId), p_objEx);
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
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            bool inValidPasswd = false;
            string password = string.Empty;
            long linkCount = 0;
            XmlNode objNode = null;
            string licensedate = DateTime.Now.ToString("yyyyMMdd");
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && sPwd == RMCryptography.EncryptString(USE_MASTER_KEY))
                {
                    IsUseMaster = true;
                    linkCount = -1;
                }
                else if (!(sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    try
                    {
                        password = RMCryptography.DecryptString(sPwdKey);
                        linkCount = Conversion.ConvertStrToLong(password.Split(':').Last());
                        licensedate = password.Split(':')[1];
                    }
                    catch
                    {
                        inValidPasswd = true;
                    }
                }
                DateTime updateDate = DateTime.MinValue;
                DateTime.TryParseExact(licensedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out updateDate);
                if (!(DateTime.Now.Date >= updateDate.AddDays(-1) && DateTime.Now.Date < updateDate.AddDays(4)))
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                    return p_objXmlDoc;
                }
                if ((sPwdKey == RMUTIL.GetEncryptedKey(clientDsn, "SYSTA", ConnectString, m_iClientId, linkCount, licensedate, configKeys, connectionStrings) || IsUseMaster) && !inValidPasswd)
                {
                    UpdateCount(linkCount);
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Temporaray Link Access";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Medical Management";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
        public XmlDocument UseXybionDocumentInterface(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty, sPwdKey = string.Empty;
            XmlNode objNode = null;
            ArrayList AdditionalLicenseParams = new ArrayList();

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(umFilepath))
                    IsUseMaster = true;
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYXDI", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Assure Claims Xybion Interface";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseXybionDocInterface.Err", m_iClientId), p_objEx);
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Document Search";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
        /// Checks for the Use Entity Clean Up Tool
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseEntityCleanUp(XmlDocument p_objXmlDoc, string clientDsn)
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
                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(umFilepath))
                    IsUseMaster = true;
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSECU", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Entity CleanUp";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseEntityCleanUp.Err", m_iClientId), p_objEx);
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "ODG license";

                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "ODG license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Xybion MBR license";
                }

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
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "ODG license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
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

        public XmlDocument UseIBMFASSystem(XmlDocument p_objXmlDoc, string clientDsn)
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
                if (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY) && File.Exists(umFilepath))
                    IsUseMaster = true;
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSIBMFAS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "IBM FCII FAS System";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseIBMFASSystem.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// <summary>

        /// Progress Note Using Outlook Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseProgressNoteUsingOutlook(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode = null;
            XmlNode objSuccessNode = null;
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

                objSuccessNode = p_objXmlDoc.SelectSingleNode("//control[@name='Success']");
                if (objSuccessNode != null)
                {
                    if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSPROGOUT", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                    {
                        p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                    }
                    else
                    {
                        p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                        p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Enhanced Notes using Outlook";
                    }
                }
                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = string.Empty;
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseProgressNoteOutlook.Err", m_iClientId), p_objEx);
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

        /// <summary>
        /// Update Api Hit Count.
        /// </summary>
        /// <param name="hitCount">Hit Count.</param>
        private string UpdateApiHitCount(long hitCount)
        {
            long hitCountTotal = hitCount;
            SysSettings sysSettings = null;
            try
            {
                using (DbConnection objConn = DbFactory.GetDbConnection(ConnectString))
                {
                    objConn.Open();
                    if (hitCount != -1)
                    {
                        sysSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                        string existingHitsEncrypted = sysSettings.TokenAPIHit;
                        if (!string.IsNullOrEmpty(existingHitsEncrypted))//200:200
                        {
                            string plainHits = RMCryptography.DecryptString(existingHitsEncrypted);
                            if (Conversion.ConvertStrToLong(plainHits.Split(':')[0]) != -1) //150:200
                            {
                                hitCount = hitCount + Conversion.ConvertStrToLong(plainHits.Split(':')[0]); //250
                                hitCountTotal = hitCountTotal + Conversion.ConvertStrToLong(plainHits.Split(':')[1]);
                            }
                        }
                    }

                    string count = RMCryptography.EncryptString(Convert.ToString(hitCount) + ":" + Convert.ToString(hitCountTotal) + ":-2"); // 200:200 = remaing/total

                    using (DbCommand objCommand = objConn.CreateCommand())
                    {
                        string sQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ~hitApi~  WHERE PARM_NAME = 'TOKEN_API_HIT'";
                        objCommand.Parameters.Clear();
                        DbParameter objParam = objCommand.CreateParameter();
                        objParam.Direction = ParameterDirection.Input;
                        objParam.Value = count;
                        objParam.ParameterName = "hitApi";
                        objParam.SourceColumn = "STR_PARM_VALUE";
                        objCommand.Parameters.Add(objParam);
                        objCommand.CommandText = sQL;
                        objCommand.ExecuteNonQuery();
                        sysSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                        sysSettings.AssignSystemSettings("TOKEN_API_HIT", count, true);
                    }
                }

                return Convert.ToString(hitCount) + ":" + Convert.ToString(hitCountTotal);
            }
            catch
            {
                throw;
            }
            finally
            {
                sysSettings = null;
            }
        }

        private void UpdateCount(long generatedCount)
        {
            SysSettings sysSettings = null;
            string sSql = string.Empty;
            string encryptedCount = string.Empty;
            string decryptedValue = string.Empty;
            int remainingCount = default(int);
            long totalCount = default(long);
            string count = string.Empty;
            Dictionary<string, object> parms = default(Dictionary<string, object>);
            try
            {
                parms = new Dictionary<string, object>();
                sSql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'TEMP_ACCESS_COUNT' ";
                encryptedCount = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(ConnectString, sSql));
                decryptedValue = RMCryptography.DecryptString(encryptedCount);
                if (!string.IsNullOrEmpty(decryptedValue))
                {
                    remainingCount = Conversion.ConvertStrToInteger(decryptedValue.Split(':')[0]);
                    if (remainingCount > 0)
                        totalCount = Conversion.ConvertStrToInteger(decryptedValue.Split(':')[1]);
                }
                if (remainingCount > 0)
                {
                    if (generatedCount > 0)
                    {
                        totalCount = totalCount + generatedCount;
                        generatedCount = generatedCount + remainingCount;
                    }
                    else
                        totalCount = generatedCount;
                }
                else
                    totalCount = generatedCount;
                if (generatedCount > 0)
                    count = RMCryptography.EncryptString(Convert.ToString(generatedCount) + ":" + Convert.ToString(totalCount));
                else
                    count = RMCryptography.EncryptString(Convert.ToString(generatedCount));
                string sQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ~counter~  WHERE PARM_NAME = 'TEMP_ACCESS_COUNT'";
                parms.Add("counter", count);
                DbFactory.ExecuteNonQuery(ConnectString, sQL, parms);
                sysSettings = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                sysSettings.AssignSystemSettings("TEMP_ACCESS_COUNT", count, true);
            }
            catch
            {
                throw;
            }
            finally
            {
                sysSettings = null;
            }
        }

        /// Use Copart Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseCopart(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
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
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSCOPART", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Copart license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseCopart.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }

        /// Use UseWorkflow Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseWorkflow(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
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
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSWORKFLOW", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Workflow license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseWorkflow.Err", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
            }
        }
    }
}

