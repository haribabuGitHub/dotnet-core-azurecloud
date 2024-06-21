using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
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
using Claims.Security;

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
        private readonly int m_iClientId = 0;
        /// <summary>
        /// Two dimensional array for the fields mapping
        /// </summary>
        private readonly string[,] arrFields = {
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
        readonly string umFilepath = AppDomain.CurrentDomain.BaseDirectory + "/umFile.txt";
        bool IsUseMaster = false;
        private readonly string strUserName = string.Empty;
        private readonly int intUserId = 0;
        private readonly int nativeLangCode = 0;
        private readonly UserLogin objuser = null;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration configKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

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
        public SystemParameter(string p_sConnString, UserLogin objuserlogin, int languageCode, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
           : base(p_sConnString, objuserlogin, p_iClientId, configJson, ConnectionStringKeys)
        {
            ConnectString = p_sConnString;
            objuser = objuserlogin;
            nativeLangCode = languageCode;
            m_iClientId = p_iClientId;
            configKeys = configJson;
            connectionStrings = ConnectionStringKeys;
            this.Initialize();
        }

        #region System Parameter Modules Names
        private const string USE_MASTER_KEY = "USEMASTER";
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
            arrSystemFields = new Hashtable
            {
                { "UseMultipleAddresses", "USE_MUL_ADDRESSES" },
                { "UseOutlook", "USE_OUTLOOK" },
                { "FileSizeLimitForOutlook", "SIZE_LIMIT_OUTLOOK" },
                { "OrgTimeZoneLevel", "ORG_TIMEZONE_LEVEL" },
                { "TaskManagerDiary", "TASK_MGR_DIARY" },
                { "TaskManagerDiaryNotification", "TASK_MGR_DIARY_NOTI" },
                { "TaskManagerEmail", "TASK_MGR_EMAIL" },
                { "TMDiaryNotification", "TM_DIR_NOTI" },
                { "TaskMgrJobFiles", "TASK_MGR_JOBFILES" },
                { "AutoNumPin", "AUTO_NUM_PIN" },
                { "UsePolicyLOBFilter", "USE_POLICY_LOB" },
                { "UseBRS", "USE_BRS" },
                { "UseGCLOB", "USE_GC_LOB" },
                { "UseDILOB", "USE_DI_LOB" },
                { "UsePCLOB", "USE_PC_LOB" },
                { "UseVALOB", "USE_VA_LOB" },
                { "UseWCLOB", "USE_WC_LOB" },
                { "UseHCLOB", "USE_HC_LOB" },
                { "UseLCLOB", "USE_LC_LOB" },
                { "UseTempAccess", "USE_TEMP_ACCESS_LINK" },
                { "MulBodyInjIllMapping", "USE_MUL_BODY_INJ_ILL" },
                { "UsePaperVisionInterface", "USE_PAPERVISION" },
                { "UseAdjusterStatusTracking", "USE_ADJ_STATUS_TRACK" },
                { "ResultQuickLkpUp", "QCKLKPUP_USER_LIMIT" },
                { "TypeaheadLengthOthers", "TYPEAHEAD_OTHERS" },
                { "TypeaheadLengthEnitity", "TYPEAHEAD_ENTITY" },
                { "DoOfacCheck", "DO_OFAC_CHECK" },
                { "ResultPayeeCheckReview", "RECORDS_PAYEE_REVIEW" },
                { "FreezeSuppFreeText", "FREEZE_SUP_TEXT_FLAG" },
                { "FreezePayOrderFreeText", "FREEZE_PAY_TEXT_FLAG" },
                { "DateStampHTMLText", "DATE_STAMP_HTML" },
                { "MaxDiscTier", "MAX_DISC_TIER" },
                { "MaxDiscounts", "MAX_DISCOUNTS" },
                { "UnitStat", "UNIT_STAT" },
                { "AutoPopulateDpt", "AUTO_POPU_DPT" },
                { "AutoFillDpteid", "AUTO_POPU_DPT_ID" },
                { "EnhNotePolicyInClaim", "ENH_NOTE_POL_CLAIM" },
                { "UseClaimantName", "USE_CLAIMANT_NAME" },
                { "EnableVSS", "ENABLE_VSS" },
                { "AdjAssignmentAutoDiary", "ADJ_ASIGN_AUTO_DIARY" },
                { "AdjAssignAutoDiaryClm", "ADJ_AUTO_DIARY_CLM" },
                { "RestrictRequiredDiary", "RES_REQ_DIARY" },
                { "EnableFAS", "ENABLE_FAS" },
                { "FileLocationSelection", "FILE_LOCATION" },
                { "SharedLocation", "SHARED_LOCATION" },
                { "FASServer", "FAS_SERVER" },
                { "FASUserId", "FAS_USER_ID" },
                { "FASPassword", "FAS_PASSWORD" },
                { "FASFolder", "FAS_FOLDER" },
                { "UseMediaViewInterface", "USE_MEDIA_VIEW" },
                { "EnableClaimActivityLog", "CLAIM_ACT_LOG" },
                { "UsePolicyInterface", "USE_POLICY_INTERFACE" },
                { "StatusActive", "STATUS_ACTIVE" },
                { "StrataWare", "USE_STRATAWARE" },
                { "EnableSingleuser", "ENABLESINGLEUSER" },
                { "StratawareUserID", "STRATAWARE_USER_ID" },
                { "AllowPolicySearch", "ALLOW_POLICY_SEARCH" },
                { "UseCodeMapping", "USE_CODE_MAPPING" },
                { "UploadCheckTotal", "UPLOAD_CHECK_TOTAL" },
                { "EnableTPAAccess", "Enable_TPA_Access" },
                { "PolicySearchCount", "POLICY_SEARCH_COUNT" },
                { "ShowMediaViewButton", "SHOW_MEDIA_VIEW" },
                { "OpenPointPolicy", "OPEN_POINT_POLICY" },
                { "AddClaimantPI", "ADD_CLAIMANT_PI" },
                { "AddAdjAsPI", "ADD_ADJ_AS_PI" },
                { "CurrentDateForDiaries", "USE_CUR_DATE_DIARY" },
                { "NotifyAssignerOfCompletion", "NOTIFY_ASSIGNER" },
                { "SearchCodeDescription", "SEARCH_CODE_DESC" },
                { "AllowNotesAtClaimant", "ENH_NOTE_CLMNT" },
                { "UseDraftNotes", "USE_DRFTNOTE_SETTNGS" },
                { "NoReqFieldsForPolicySearch", "NO_REQ_FLD_POLSEARCH" },
                { "UseEntityRole", "USE_ENTITY_ROLE" },
                { "UseInsuredClaimDept", "INS_CLM_DEPT_FLAG" },
                { "UseTPA", "USE_TPA" },
                { "UseDCIReportingFields", "USE_DCI_FIELDS" },
                { "UseCLUEReportingFields", "USE_CLUE_FIELDS" },
                { "UseClientProgram", "USE_CLIENT_PROGRAM" },
                { "UseNMVTISReqFields", "USE_NMVTIS_FIELDS" },
                { "UseImgRight", "USE_IMAGE_RIGHT" },
                { "UseImgRightWebService", "USE_IMAGE_RIGHT_WS" },
                { "AllowAutoLogin", "ALLOW_AUTO_LOGIN" },
                { "AddModifyAddress", "ADD_ADDRESS_FLAG" },
                { "AllowEditingOfEnhNotesPdfReport", "ENH_NOTE_PDF_EDITING" },
                { "EnhNotesPDFReportEditingPassword", "ENH_NOTE_PDF_PASWORD" },
                { "UseDigital360", "USE_DIGITAL_360" },
                { "Open360GlobalNetInSepWindow", "GLOBAL360NET_SEP_WIN" },
                { "Digital360Url", "DIGITAL_360_URL" },
                { "Digital360Token", "DIGITAL_360_TOKEN" },
                { "UseScope", "USE_SCOPE" },
                { "ScopeUrl", "SCOPE_URL" },
                { "EventTypeCode", "EVENT_TYPE_CODE" },
                { "EventStatusCode", "EVENT_STATUS_CODE" },
                { "ClaimTypeCode", "CLAIM_TYPE_CODE" },
                { "ClaimStatusCode", "CLAIM_STATUS_CODE" },
                { "DepartmentCode", "DEPARTMENT_CODE" },
                { "CreateClaim", "CREATE_CLAIM" },
                { "ClaimLob", "CLAIM_LOB" },
                { "PolicyLobCode", "POLICY_LOB_CODE" },
                { "UseSSO", "USE_SSO" },
                { "UseRuleEngine", "USE_RULE_ENGINE" },
                { "UseMedicalManagement", "USE_MED_MNGMT" },
                { "UseDocumentSearch", "IS_ELASTIC_ENABLED" },
                { "UseXybionDocumentInterface", "USE_XYBION_DOC_KEY" },
                { "XybioncommonUser", "XYBION_COM_USER" },
                { "XybionSSORedirect", "XYBION_SSO_REDIRECT" },
                { "EnhancedNotesThreshold", "ENH_NOTE_LIMIT" },
                { "RmxAmlEnable", "RMX_AML_ENABLE" },
                { "AmaliAddURL", "AML_ADD_URL" },
                { "AmaliTokenURL", "AML_TOKEN_URL" },
                { "ReserveTypeCodeAml", "AML_RESERVE_TYPE" },
                { "AmaliUser", "AML_USER" },
                { "TransTypeCodeAml", "AML_TRANS_TYPE" },
                { "AmaliPwd", "AML_PWD" },
                { "ReserveSubtypecodeAml", "AML_RESERVE_SUB_TYPE" },
                { "AmlBankAcc", "AML_BNKACT" },
                { "RmxVPEnable", "RMX_VP_ENABLE" },
                { "VPAuthToken", "VP_AUTH_TOKEN" },
                { "VPAPIURL", "VP_API_URL" },
                { "UseToken", "USE_TOKEN" },
                { "IsEmailIdInToken", "ADD_EMAIL_TOKEN" },
                { "UseIncidentCollection", "USE_INCIDENT_DATA" },
                { "UseCDTIntegration", "USE_CDTIntegration" },
                { "CDTIntegrationURL", "CDTIntegrationURL" },
                { "XybionDocumentBaseUrl", "XYBION_DOC_BASE_URL" },
                { "XybionDocumentUserName", "XYBION_DOC_USER_ID" },
                { "XybionDocumentPassword", "XYBION_DOC_PASS" },
                { "XybionDocumentQuery", "XYBION_DOC_QUERY_ID" },
                { "XybionDocumentRootFolder", "XYBION_DOC_ROOT_ID" },
                { "XybionThirdPartIdentifier", "XYBION_TP_IDENTIFIER" },
                { "UsePremonition", "USE_PREMONITION" },
                { "OpenPremonitionInNewWindow", "PREMONITION_NEW_WIN" },
                { "PremonitionAppURL", "PREMONITION_APP_URL" },
                { "PremonitionTPInd", "PREMONITION_TP_IND" },
                { "UseEntityCleanUp", "USE_ENTITY_CLEANUP" },
                { "ChangePayeeName", "CHANGE_PAYEE_NAME" },
                { "ODGRTWEnable", "ODG_RTW_ENABLE" },
                { "ODGRTWAPIURL", "ODG_RTWAPI_URL" },
                { "ODGRTWAuthToken", "ODG_RTWAuth_Token" },
                { "ODGRiskScoreEnable", "ODG_RISKSCORE_Enable" },
                { "ODGInterfaceName", "ODG_INTERFACE_NAME" },
                { "ODGMTUserName", "ODG_MTUser_Name" },
                { "ODGMTPwd", "ODG_MTPwd" },
                { "ODGRMTURL", "ODGR_MTURL" },
                { "XybionMBREnable", "USE_XYBION_MBR" },
                { "XybionMBRURL", "XybionMBRURL" },
                { "XybionTPIName", "XYBION_TPI_NAME" },
                { "XybionMBRUserName", "Xybion_MBR_UserName" },
                { "XybionMBRPassword", "Xybion_MBR_Password" },
                { "XybionMBRDownloadStatus", "XYBION_MBR_DOWNLOAD" },
                { "XybionMBRUploadStatus", "XYBION_MBR_UPLOAD" },
                { "XybionMBRBankAccXyb", "XYBION_MBR_BANK_ACC" },
                { "ODGRCENABLE", "ODG_RC_ENABLE" },
                { "ODGRCAPIURL", "ODG_RCAPI_URL" },
                { "ODGRCAUTHTOKEN", "ODG_RCAUTH_TOKEN" },
                { "MemoHeight", "MEMO_HEIGHT" },
                { "CanvasDocumentType", "CANVAS_DOCUMENT_TYPE" },
                { "NoteType", "NOTE_TYPE_ID" },

                { "EnableImportTool", "ENABLE_IMPORT_TOOL" },
                { "EnableExtractTool", "ENABLE_EXTRACT_TOOL"  },
                { "ImportToolSharedLocation", "IT_SHARED_LOCATION" },
                { "ImportToolServer", "IT_SFTP_SERVER" },
                { "ImportToolUserId", "IT_SFTP_USER_ID" },
                { "ImportToolFileLocSelection", "IT_FILE_LOCATION" },
                { "ImportToolDbTypeSelection","IT_STAG_DB_TYPE"},
                { "ImportToolPassword", "IT_SFTP_PASSWORD" },
                { "ImportToolFolder", "IT_SFTP_FOLDER" },
                { "ImportToolStagingConnectionStr", "IT_STAG_CONN" },
                { "ImportToolStagingDatabase", "IT_STAG_DB" },
                { "ImportExtractToolFilepath","IT_ET_S3_FILEPATH" },
                { "ImportExtractToolBucketName","IT_ET_S3_BUCKET" },
                { "ImportExtractToolAccesKey","IT_ET_S3_ACCESS" },
                { "ImportExtractToolSecretKey","IT_ET_S3_SECRET" },
                { "ImportExtractToolRegion","IT_ET_S3_REGION" },


                { "ElasticSearchLimit", "ELASTIC_LIMIT" },
                { "ElasticIndexName", "ELASTIC_INDEX_NAME" },
                { "ElasticSearchPWD", "ELASTIC_SEARCH_PWD" },
                { "ElasticSearchUser", "ELASTIC_USER" },
                { "ElasticSearchURL", "ELASTC_SEARCH_URL" },
                { "ElasticSearchAPI", "ELASTIC_SEARCH_API" },
                { "ElasticSearchFileSize", "ELASTIC_FILE_SIZE" },
                { "ElasticSearchAllowOCR", "ELASTIC_ALLOW_OCR" },
                { "ElasticSearchTikaOCRUrl", "ELASTIC_TIKA_OCR" },
                { "ElasticSearchTikaNonOCRUrl", "ELASTIC_TIKA_NONOCR" },
                { "ElasticSearchFileUpdateLimit", "ELASTIC_FILE_UPD_LT" },
                { "ElasticSearchFileReIndexLimit", "ELASTIC_REINDEX_LT" },

                { "UseCountyOfOriginforPrem", "USE_EVENTCOUNTY_PREM" },
                { "DocAttachNotficationDefaultUser", "DOC_ATT_NTY_DLT_USR" },
                { "DocAttachEmailSubjectFormat", "DOC_ATT_EML_SUB_FMT" },
                { "DocAttachEmailBodyFormat", "DOC_ATT_EML_BDY_FMT" },


                { "UseCopart", "USE_COPART" },
                { "CopartThirdPartyInterface", "COPART_TP_IND" },
                { "CopartSellerCodeSold", "CPRT_VSOLD_SEL_CODE" },
                { "CopartSellerCodeAppraised", "CPRT_VAPPR_SEL_CODE" },
                { "CopartCompanyCode", "CPRT_CMP_CODE" },
                { "CopartVendorCode", "CPRT_VDR_CODE" },
                { "PrioritizeAdj", "PRIORITIZE_ADJUSTERS" },
                { "CopartUrl", "CPRT_API_URL" },
                { "UseWorkflow", "USE_WORKFLOW" },
                { "WorkflowUrl", "WORKFLOW_URL" },
                { "UseThemeDarkMode", "USE_THEME_DARK_MODE" },
                { "TransparentModeId", "TRANSPARENT_MODE_ID" },
                { "UseTransparentMode", "USE_TRANSPARENT_MODE" },
                { "ThemeColor", "THEME_COLOR" },
                { "CopartApsAuthUrl", "CPRT_APS_AUTH_URL"},
                { "CopartApsUrl", "CPRT_APS_URL"},
                {"CopartApsUserName", "CPRT_APS_USERNAME"},
                {"CopartApsPwd", "CPRT_APS_PWD"},                
                {"UseVerisk", "USE_VERISK"},
                {"VeriskAuthToken", "VERISK_AUTH_TOKEN"},
                {"HailService", "HAIL_SERVICE"},
                {"HailHistoryService", "HAIL_HIST_SRVCE"},
                {"WindService", "WIND_SRVCE"},
                {"WindHistoryService", "WIND_HIST_SRVCE"},
                {"LightningService", "LIGHT_SRVCE"},
                {"LightningHistoryService", "LIGHT_HIST_SRVCE"},
                {"VeriskMicroserviceUrl", "VMICROSERVICE_URL"},

                { "UseRiskStream", "USE_RISKSTREAM" },
                { "RiskStreamAPIURL", "RISKSTREAM_API_URL" },
                { "ClaimsToRiskStream", "CLAIMS_TO_RISKSTREAM" },
                { "RiskStreamTPInd", "RISKSTREAM_TPI" },
                { "RSDepartment", "RS_DEPART" },
                { "RSAutoCreateFNOL", "RS_AUTO_CREATE_FNOL" },
                { "RSFnolStatusCode", "RS_FNOL_STATUS_CODE" },

                { "UseFrancoSignor", "USE_FRANCO_SIGNOR" },
                {"FrancoEndPointUrl", "FRANCO_ENDPOINT_URL" },
                {"FrancoUser", "FRANCO_USER" },
                { "FrancoPwd", "FRANCO_PWD" }
                ,
                {"UseIvans", "USE_IVANS"}, //Ivans start               
                {"TpIdentifier", "IVANS_TP_IDENTIFIER"},
                {"IvansMicroserviceUrl", "IMICROSERVICE_URL"},
                 { "AdjusterTransferThreshold", "ADJ_TRANSFER_TASKVAL" },
                { "ExecSummaryinOfflineMode", "EXECSUMMARY_OFFLINE" },
                { "ExecSummaryNotesThreshold", "EXECSUMM_NOTE_LIMIT" },
                { "ExecSummarySplitThreshold", "EXECSUMM_SPLIT_LIMIT" },
        };
        }
        public void GetTextData(string Data, XmlElement objElm)
        {
            if (objElm != null)
            {
                objElm.InnerText = Data;
            }
        }
        public XmlElement GetNodeAttributeValue(XmlDocument p_objXmlDocument, string sSQL, string node, DbConnection objCon, int caseType)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString(sSQL));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode(node);
            if (objElm != null)
            {
                switch (caseType)
                {
                    case 1:
                       objElm.InnerText = iDbData.ToString();
                        break;
                    case 2:
                        objElm.InnerText = (iDbData == -1) ? "True" : "";
                        break;
                }
            }
            return objElm;
        }

        /// <summary>
        /// Get method returns the data
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml structure document</param>
        /// <returns>Xml Document with Data</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm ;
            string smtpserver = string.Empty;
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
                    objElm.InnerText = objElm.InnerText switch
                    {
                        "F" => "1",
                        "S" => "2",
                        _ => "0",
                    };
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
                SetXmlDocument(p_objXmlDocument,smtpUserName,smtpPassword);
                return XMLDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Get.GetErr", m_iClientId), p_objEx);
            }
        }
        private void SetXmlDocument(XmlDocument p_objXmlDocument,string smtpUserName,string smtpPassword)
        {
            XmlElement objElm;
            XmlElement objTempElement;
            DbConnection objCon;
            StringBuilder strSQLStmt = new StringBuilder();
            int iDbData;
            TaskManager objTaskMgr;
            int caseType;
            try
            {
                using (objCon = DbFactory.GetDbConnection(ConnectString))
                {
                    objCon.Open();
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='OracleCaseIns']");
                    SetOracleCaseInsValue(objElm, objCon);

                    objTempElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//USECLOUDEMAILSETTTING");
                    objTempElement = GetCloudEmailSetting(p_objXmlDocument, objTempElement);
                    objTempElement.InnerText = (!string.IsNullOrEmpty(smtpUserName) && !string.IsNullOrEmpty(smtpPassword)) ? "True" : "False";
                    p_objXmlDocument.ChildNodes[0].AppendChild(objTempElement);

                    strSQLStmt.Append("SELECT FIN_HIST_EVAL FROM SYS_PARMS WHERE ROW_ID = 1");
                    caseType = 1;
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/FinHis", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STATE_EVAL FROM SYS_PARMS WHERE ROW_ID=1");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/State", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT ORDER_BANK_ACC FROM SYS_PARMS WHERE ROW_ID=1");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/OrderBankAcct", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    this.SetSSNValue(p_objXmlDocument, objCon);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CASE_MGT_FLAG'");
                    caseType = 2;
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseCaseMgmt']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DCI_FIELDS'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseDCIReportingFields']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CDTIntegration'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseCDTIntegration']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CDTIntegrationURL'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='CDTIntegrationURL']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    string urlData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CDTIntegrationURL'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='CDTIntegrationURL']");
                    if (objElm != null)
                    {
                        objElm.InnerText = urlData;
                    }
                    this.SetDocAttachEmailValue(p_objXmlDocument, objCon);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TOKEN'");
                    this.SetTokenIncidentData(p_objXmlDocument, objCon, "//systemcontrol[@name='UseToken']", strSQLStmt.ToString());
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_INCIDENT_DATA'");
                    this.SetTokenIncidentData(p_objXmlDocument, objCon, "//systemcontrol[@name='UseIncidentCollection']", strSQLStmt.ToString());
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    this.SetProgNoteValue(p_objXmlDocument, objCon);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENH_NOTE_LMT_EXCEED'");
                    caseType = 1;
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/RBAttachNotesToClaimAndEmail", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CANVAS_DOCUMENT_TYPE'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='CanvasDocumentType']");
                    if (objElm != null)
                    {
                        this.SetLimitvalue(iDbData, "0");
                    }
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_TEMP_ACCESS_LINK'");
                    this.SetTokenIncidentData(p_objXmlDocument, objCon, "//systemcontrol[@name='UseTempAccess']", strSQLStmt.ToString());
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATTCH_NTFY_OPT'");
                    this.SetDocAttachNtfyOpt(p_objXmlDocument, objCon, "//group/DocumentAttachNotificationOption", strSQLStmt.ToString());
                    strSQLStmt.Remove(0, strSQLStmt.Length);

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

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TEMP_ACCESS_COUNT'");
                    this.SetTempAccessCount(p_objXmlDocument, objCon, "//systemcontrol[@name='TempAccessCount']", strSQLStmt.ToString(), iDbData);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    this.SetEvalValue(p_objXmlDocument, objCon);
                    caseType = 2;
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ENTITY_CLEANUP'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseEntityCleanUp']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLUE_FIELDS'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseCLUEReportingFields']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLIENT_PROGRAM'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseClientProgram']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLAIM_DEL_TOOL'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='UseClaimDelTool']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENB_CUSTOM_HIERARHCY'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='EnableCustomHierarchy']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLAIM_LINK_LEVEL'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/SelectedClaimLink");
                    if (objElm != null)
                    {
                        objElm.InnerText = Convert.ToString(iDbData);
                    }
                    caseType = 1;
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJ_AUTOASSIGN_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/RBAutoAssignAdj", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RPT_DATE_AUTO_FLAG'"));
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignClaimReported");
                    if (objElm != null)
                    {
                        objElm.InnerText = (iDbData == 1) ? (3).ToString() : iDbData.ToString();
                    }

                    this.GetTMDiaryUserNameList(ref p_objXmlDocument);
                    this.SetTaskManagerEmailDetails(p_objXmlDocument, objCon);
                    SetTaskManagerDiaryDetails(p_objXmlDocument, objCon);
                    this.GetRSDiaryUserNameList(ref p_objXmlDocument);
                    caseType = 2;
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TASK_MGR_JOBFILES'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//systemcontrol[@name='TaskMgrJobFiles']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SCRPT_EDI_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseScriptEditor']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SCRPT_EDI_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseScriptEditor']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='PSO_REP_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UsePSOReportingSys']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    this.SetCodesUserLimitValue(p_objXmlDocument, objCon);
                    this.SetSerchUserLimitValue(p_objXmlDocument, objCon);
                    this.SetEnhUserLimitValue(p_objXmlDocument, objCon);
                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CASE_MGT_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseCaseMgmt']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_CLAIM_DEL_TOOL'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseClaimDelTool']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='QUALITY_MGT_FLAG'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseQualityMgt']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ALL_TRANS_TYPES'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='UseAllTransTypes']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    string sData;
                    sData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SSN_MASK_JURIS'");
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PrivacySettingsText']");
                    if (objElm != null)
                    {
                        objElm.InnerText = sData;
                    }

                    strSQLStmt.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='BRS_2ND_TBL'");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//control[@name='BRS2FeeTbl']", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    strSQLStmt.Append("SELECT USE_LEGACY_COMMENTS FROM SYS_PARMS WHERE ROW_ID=1");
                    this.GetNodeAttributeValue(p_objXmlDocument, strSQLStmt.ToString(), "//group/hdUseLgcyComments", objCon, caseType);
                    strSQLStmt.Remove(0, strSQLStmt.Length);

                    iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT COUNT(USE_ENH_POL_FLAG) FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE IN('241','242','243','845') AND USE_ENH_POL_FLAG=-1"), out bool blnSuccess);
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

                    objTaskMgr = new TaskManager(m_iClientId, configKeys, connectionStrings);
                    objTaskMgr.GetTasksForTaskMgrDiary(null, out bool blnIsTaskExist);
                    this.SetLssValue(p_objXmlDocument);
                    this.GetPSOEventType(ref p_objXmlDocument);
                    this.GetRSClaimType(ref p_objXmlDocument);
                    this.SetDocDiaryUserLimitValue(p_objXmlDocument, objCon);
                    this.SetAdjtrnsferPayHistoryUserLimit(p_objXmlDocument, objCon);
                    this.SetRecentEventNotesLimit(p_objXmlDocument, objCon);
                    this.SetRecentAttachConLimit(p_objXmlDocument,objCon);
                    this.SetRecentClaimsLimit(p_objXmlDocument, objCon);
                    this.SetPolicySystemCoverageValue(p_objXmlDocument, objCon);
                    this.SetFasSystemValue(p_objXmlDocument, objCon);
                    this.SetEntityRoleValue(p_objXmlDocument, objCon);
                    this.SetTokenApiValue(p_objXmlDocument, objCon);
                    this.SetupCustomHierarchy(p_objXmlDocument);

                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Get.GetErr", m_iClientId), p_objEx);
            }
        }

        private static XmlElement GetCloudEmailSetting(XmlDocument p_objXmlDocument, XmlElement objTempElement)
        {
            if (objTempElement == null)
            {
                objTempElement = p_objXmlDocument.CreateElement("USECLOUDEMAILSETTTING");
            }

            return objTempElement;
        }

        private void SetOracleCaseInsValue(XmlElement objElm, DbConnection objCon)
        {
            if (objElm != null)
            {
                if (objCon.DatabaseType.ToString() != Constants.DB_ORACLE)
                {
                    objElm.SetAttribute("hideExceptOracle", "true");
                    objElm.RemoveAttribute("title");
                }
                else
                {
                    objElm.SetAttribute("hideExceptOracle", "false");
                }
            }
        }

        private void SetProgNoteValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData ;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='NOTE_TYPE_ID'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='NoteType']");
            if (objElm != null && iDbData == 0)
                objElm.InnerText = "";

            string dataProgNote = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_PROGNOTE_OUTLK'");
            string decryptedstring = RMCryptography.DecryptString(dataProgNote);
            string value = decryptedstring.Split(':')[0];
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseProgressNotesUsingOutlook']");
            objElm.InnerText = (!string.IsNullOrEmpty(value) && objElm != null) ? value : "0";

            string dataDraftNote = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DRFTNOTE_SETTNGS'");
            string draftdecryptedstring = RMCryptography.DecryptString(dataDraftNote);
            string draftvalue = draftdecryptedstring.Split(':')[0];
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDraftNotes']");
            objElm.InnerText = (!string.IsNullOrEmpty(draftvalue) && (objElm != null)) ? draftvalue : "0";
            string dataAdjStatusTrack ;
            dataAdjStatusTrack = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ADJ_STATUS_TRACK'");
            string adjstatusdecryptedstring = RMCryptography.DecryptString(dataAdjStatusTrack);
            string adjstatusvalue = adjstatusdecryptedstring.Split(':')[0];
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseAdjusterStatusTracking']");
            objElm.InnerText = (!string.IsNullOrEmpty(adjstatusvalue) && objElm != null) ? adjstatusvalue : "0";
        }

        private void SetDocAttachEmailValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string bodyFormatData = objCon.ExecuteString("SELECT STR_PARM_VALUE_LARGE_TEXT FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATT_EML_BDY_FMT'");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailBodyFormat']");
            if (!String.IsNullOrEmpty(bodyFormatData) && objElm != null)
            {
                string formatString = bodyFormatData.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">");
                objElm.InnerText = formatString;
            }


            string subFormatData = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOC_ATT_EML_SUB_FMT'");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailSubjectFormat']");
            if (objElm != null)
            {
                objElm.InnerText = subFormatData;
            }
        }

        private void SetupCustomHierarchy(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            ColLobSettings objLobSettings;
            XmlElement objLstRow;
            XmlElement objRowTxt;
            int iLevelCount = 0;
            StringBuilder sValues = new StringBuilder();
            SysSettings objSysSetting;
            XmlElement objTempElement;
            objLobSettings = new ColLobSettings(ConnectString, m_iClientId);
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsEnhancedPolicy']");
            if (objElm != null)
            {
                bool isEnhancedPolicyEnabled = objLobSettings[241].UseEnhPolFlag == -1 || objLobSettings[242].UseEnhPolFlag == -1 || objLobSettings[243].UseEnhPolFlag == -1 || objLobSettings[845].UseEnhPolFlag == -1 || objLobSettings[844].UseEnhPolFlag == -1 || objLobSettings[847].UseEnhPolFlag == -1 || objLobSettings[846].UseEnhPolFlag == -1;
                objElm.InnerText = Convert.ToString(isEnhancedPolicyEnabled);
            }

            XmlElement xCustomHierarchy = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/CustomHierarchySetup");
            if (xCustomHierarchy != null)
            {
                xCustomHierarchy.ParentNode.RemoveChild(xCustomHierarchy);
            }
            objTempElement = p_objXmlDocument.CreateElement("CustomHierarchySetup");
            StringBuilder sbSql;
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

            using (DbReader objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
            {
                while (objRead.Read())
                {
                    iLevelCount++;
                    objLstRow = p_objXmlDocument.CreateElement("listrow");
                    objRowTxt = p_objXmlDocument.CreateElement("EditLevel");
                    objRowTxt.InnerText = objRead.GetString("TABLE_NAME");
                    objLstRow.AppendChild(objRowTxt);

                    sValues.Append(objRowTxt.InnerText);
                    sValues.Append("|");
                    objRowTxt = p_objXmlDocument.CreateElement("Level");
                    objRowTxt.InnerText = Convert.ToString(iLevelCount);
                    objLstRow.AppendChild(objRowTxt);

                    sValues.Append(objRowTxt.InnerText + "|" + Convert.ToString(objRead.GetInt32("TABLE_ID")) + "*");
                    objTempElement.AppendChild(objLstRow);
                }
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
            if (!string.IsNullOrEmpty(sValues.ToString()))
            {
                objElm.InnerText = sValues.ToString();
            }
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


            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsMulticurrency']");
            if (objElm != null)
            {
                objElm.InnerText = Convert.ToString(objSysSetting.UseMultiCurrency);
            }

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='IsFinancialkeyPolicyType']");
            if (objElm != null)
            {
                objElm.InnerText = Convert.ToString(objSysSetting.FilterfinancialkeywithPolicyLOB);
            }
        }

        private void SetTokenApiValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string tokenApiHit;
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
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ModeTokenApiHit']");
            if (objElm != null)
            {
                objElm.InnerText = modeTokenApiHit;
            }
        }

        private void SetFasSystemValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='FAS_SYSTEM'"));
            if (iDbData == 0 || iDbData == 1)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FASSystem");
                if (objElm != null)
                {
                    objElm.InnerText = iDbData.ToString();
                }
            }
        }

        private void SetEntityRoleValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = Conversion.CastToType<int>(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_ENTITY_ROLE'"), out _);
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseEntityRole']");
            if (objElm != null)
            {
                objElm.InnerText = iDbData == -1 ? "True" : "";
            }
        }

        private void SetPolicySystemCoverageValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='POLICY_SYSTEM_UPDATE'"));
            if (iDbData == 0 || iDbData == 1)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicySysUpdate");
                if (objElm != null)
                {
                    objElm.InnerText = iDbData.ToString();
                }
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='POLICY_CVG_TYPE'"));
            if (iDbData == 0 || iDbData == 1)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicyCvgType");
                if (objElm != null)
                {
                    objElm.InnerText = iDbData.ToString();
                }
            }
        }

        private void SetDocDiaryUserLimitValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DOCLIST_USER_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DocList']");
            
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "20"); 
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='DIARYLIST_USER_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='DiaryList']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }

            iDbData = objCon.ExecuteInt("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJTRNSFR_GRID_LIMIT'");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterTransfer']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='PAY_HISTORY_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PaymentHistory']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RECENT_EVENTS_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentEvents']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_NOTES_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentNotesConversation']");
            if (objElm != null)
            {
                    objElm.InnerText = SetLimitvalue(iDbData, "1"); 
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_ATTCH_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
            if (objElm != null)
            {
                    objElm.InnerText = SetLimitvalue(iDbData, "1");
            }
        }

        private void SetAdjtrnsferPayHistoryUserLimit(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = objCon.ExecuteInt("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJTRNSFR_GRID_LIMIT'");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='AdjusterTransfer']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='PAY_HISTORY_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='PaymentHistory']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }
          
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RECENT_EVENTS_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentEvents']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_NOTES_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentNotesConversation']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "1");
            }
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_ATTCH_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "1");
            }
        }

        private void SetRecentEventNotesLimit(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RECENT_EVENTS_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentEvents']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_NOTES_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentNotesConversation']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "1");
            }

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_ATTCH_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "1");
            }
        }
        private void SetRecentAttachConLimit(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CLM_CON_ATTCH_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentAttachmentsConversation']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "1");
            }
        }

        private void SetRecentClaimsLimit(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='RECENT_CLAIM_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentClaims']");
            if (objElm != null)
            {
                objElm.InnerText = SetLimitvalue(iDbData, "10");
            }
        }
        private string SetLimitvalue(int iDbData, string dlimit)
        {
          String setLimitValue=  iDbData > 0 ? iDbData.ToString() : dlimit;
          return setLimitValue;
        }

        private void SetLssValue(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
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
        }

        private void SetCodesUserLimitValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm ;
            int iDbData;
            int iMin;
            int iMax;
            int iRecmnd;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_USER_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='CodeList']");
            if (objElm != null)
            {
                objElm.InnerText = iDbData > 0 ? iDbData.ToString() : "500";
                iMin = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_MIN_LIMIT'"));
                iMax = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_MAX_LIMIT'"));
                iRecmnd = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='CODES_RM_LIMIT'"));
                objElm.SetAttribute("tooltip", "Min : " + iMin + ", Max : " + iMax + ", Recommended : " + iRecmnd);
            }
        }
        private void SetSerchUserLimitValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
            int iMin;
            int iMax;
            int iRecmnd;

            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_USER_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultLkpUp']");
            if (objElm != null)
            {
                objElm.InnerText = iDbData > 0 ? iDbData.ToString() : "500";
                iMin = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_MIN_LIMIT'"));
                iMax = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_MAX_LIMIT'"));
                iRecmnd = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='SRCH_RM_LIMIT'"));
                objElm.SetAttribute("tooltip", "Min : " + iMin + ", Max : " + iMax + ", Recommended : " + iRecmnd);
            }
        }
        private void SetEnhUserLimitValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
           
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ENH_USER_LIMIT'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='ResultEnhNot']");
            if (objElm != null)
            {
                objElm.InnerText = iDbData > 0 ? iDbData.ToString() : "40";
            }
        }
        private void SetTaskManagerEmailDetails(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TM_EMAIL_NOTI'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
            if (objElm != null)
            {
                if (Conversion.ConvertStrToBool(objElm.InnerText))
                {
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
                    if (objElm != null)
                    {
                        objElm.InnerText = (iDbData == 0) ? "1" : "2";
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
        }

        private static void SetTaskManagerDiaryDetails(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='TASK_MGR_DIARY_NOTI'"));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='TMDiaryNotification']");
            if (objElm != null)
            {
                if (Conversion.ConvertStrToBool(objElm.InnerText))
                {
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiaryNotification']");
                    if (objElm != null)
                    {
                        objElm.InnerText = (iDbData == 0) ? "1" : "2";
                    }
                }
                else
                {
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiaryNotification']");
                    if (objElm != null)
                    {
                        objElm.InnerText = "0";
                    }
                }

            }
        }

        private void SetEvalValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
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
            else if (objElm1 != null && !string.IsNullOrEmpty(decryptedEvaluationDays) && !string.IsNullOrEmpty(decryptedIncidentEvalStartDate) && incidentMode == -1)
            {
                string dataCollectionDate = Conversion.ToDate(decryptedIncidentEvalStartDate).AddDays(Conversion.ConvertStrToDouble(decryptedEvaluationDays)).ToShortDateString();
                objElm1.InnerText = Conversion.GetUIDate(dataCollectionDate, nativeLangCode.ToString(), m_iClientId, configKeys, connectionStrings);
            }
            
          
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
        }

        private void SetTempAccessCount(XmlDocument p_objXmlDocument, DbConnection objCon, string node, string strSQLStmt,int iDbData)
        {
            XmlElement objElm ;
            int remainingCount = 0;
            int totalCount = 0;
            string encryptedCount = objCon.ExecuteString(strSQLStmt);
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode(node);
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
                    objElm.InnerText = remainingCount < 0 ? "-1:-1" : remainingCount + ":" + totalCount;
                }
                else
                    objElm.InnerText = "0:0";
            }
        }

        private void SetDocAttachNtfyOpt(XmlDocument p_objXmlDocument, DbConnection objCon, string node, string strSQLStmt)
        {
            XmlElement objElm;
            int iDbData ;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString(strSQLStmt));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode(node);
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
        }

        private void SetTokenIncidentData(XmlDocument p_objXmlDocument, DbConnection objCon,string node,string strSQLStmt)
        {
            XmlElement objElm;
            int iDbData;
            iDbData = Conversion.ConvertStrToInteger(objCon.ExecuteString(strSQLStmt));
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode(node);
            if (objElm != null)
            {
                switch (iDbData)
                {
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
            string datacollectiontemplates = objCon.ExecuteString("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_DC_TEMPLATES'");
            string decryptedtemplatestring = RMCryptography.DecryptString(datacollectiontemplates);
            string templatevalue = decryptedtemplatestring.Split(':')[0];
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDefaultTemplates']");
            if (objElm != null)
            {
                objElm.InnerText = !string.IsNullOrEmpty(templatevalue) ? templatevalue : "0";
            }
        }

        private void SetSSNValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm ;
            int iDbData;
            string data = objCon.ExecuteString("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = " + intUserId + "");
            if (!string.IsNullOrEmpty(data))
            {
                XmlDocument dataXmlDoc = new XmlDocument();
                dataXmlDoc.LoadXml(data);

                XmlElement dataElement = (XmlElement)dataXmlDoc.SelectSingleNode("setting");
                if (dataElement["IgnoreSSNChecking"] != null && dataElement["IgnoreSSNChecking"].InnerText != null)
                {
                    iDbData = Conversion.ConvertStrToInteger(dataElement["IgnoreSSNChecking"].InnerText);
                    objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='IgnoreSSNChecking']");
                    if(objElm != null)
                        objElm.InnerText = iDbData == 1 ? "True" : "";
                }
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
            XmlElement objElm ;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp ;
            XmlElement objElemParent;
            XmlNode objNode ;
            DbReader objReader;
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
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Assignes RSClaimType
        /// </summary>
        private void GetRSClaimType(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp;
            XmlElement objElemParent;
            XmlNode objNode;
            DbReader objReader;
            try
            {
                objElemParent = objDOM.CreateElement("RSClaimType");
                objDOM.AppendChild(objElemParent);
                string sSQL = "Select RS_CLAIM_TYPE.CLAIM_TYPE_CODE, CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM RS_CLAIM_TYPE, CODES_TEXT, CODES Where RS_CLAIM_TYPE.CLAIM_TYPE_CODE = CODES.CODE_ID AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG <> -1 ORDER BY CODES_TEXT.CODE_DESC";

                using (objReader = DbFactory.GetDbReader(ConnectString, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("RSClaimId");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("CLAIM_TYPE_CODE")));
                        objDOM.FirstChild.AppendChild(objElemTemp);
                    }
                }

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='RSClaimTypeIdList']");
                if (objElm != null)
                {
                    objElm.RemoveChild(objElm.FirstChild);
                    objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                    objElm.AppendChild(objNode);
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.GetRSClaimType.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Takes the xml with data as input and saves back to Database
        /// </summary>
        /// <param name="p_objXmlDocument">Input xml document with data</param>
        /// <returns>xml document with saved data</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            SysSettings objSysSetting ;
            string defaultTime = "0.0";
            try
            {
                objSysSetting = new SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);
                XMLDoc = p_objXmlDocument;

                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnhNoteTime']");
                if (objElm != null && string.IsNullOrEmpty(objElm.InnerText))
                {
                    objElm.InnerText = defaultTime;
                }
                objElm = SetDefaultVal(p_objXmlDocument);
                
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FileLocationSelection']");
                if (objElm != null)
                {
                    objElm.InnerText = SetInnerValue(objElm.InnerText);
                }
                int AdjTransfer =Conversion.ConvertStrToInteger(RMConfigurationManager.GetNameValueSectionSettings("TransferThreshold", connectionStrings.RMXSecurity, m_iClientId, configKeys, objuser.objUser.NlsCode, objuser.AuthToken)["AdjTransfer"]);
                if (Conversion.ConvertStrToInteger(p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='AdjusterTransferThreshold']").InnerText)> AdjTransfer)
                {
                    string error = Globalization.GetString("SystemParameter.Save.SaveErrAdjustertransferLimit", m_iClientId).Replace("******", AdjTransfer.ToString());
                    throw new RMAppException(error);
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
                    this.SetFASPasswordValue(p_objXmlDocument, objSysSetting);
                    this.SetImportToolPasswordValue(p_objXmlDocument, objSysSetting);
                    this.SetEnhNotesPDFReportEditingPasswordValue(p_objXmlDocument, objSysSetting);
                    this.SetEnitityLengthValue(p_objXmlDocument);
                    this.SetXybionMBRPasswordValue(p_objXmlDocument, objSysSetting);
                    this.SetAutoPopulateDptValue(p_objXmlDocument);
                    this.SetTypeaheadLengthOthersValue(p_objXmlDocument);
                    this.SetXybionDocumentPasswordValue(p_objXmlDocument, objSysSetting);
                    this.SetElasticSearchPWDValue(p_objXmlDocument, objSysSetting);
                    this.SaveSystemSettings(p_objXmlDocument);
                    this.UpdateParamNameVal(p_objXmlDocument);
              
                }
                DisableSSO();
                objSysSetting.SaveSystemSettings();
                return XMLDoc;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }
        }

        private void SetFASPasswordValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FASPassword']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='FASPassword']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.FASPassword))
                        || (RMCryptography.EncryptString(objSysSetting.FASPassword) != objElm.InnerText)))
                {
                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                }
            }
        }
		private void SetImportToolPasswordValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ImportToolPassword']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ImportToolPassword']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.FASPassword))
                        || (RMCryptography.EncryptString(objSysSetting.FASPassword) != objElm.InnerText)))
                {
                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                }
            }
        }
        private void SetEnhNotesPDFReportEditingPasswordValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnhNotesPDFReportEditingPassword']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnhNotesPDFReportEditingPassword']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.EnhNotesPDFReportEditingPassword))
                        || (RMCryptography.EncryptString(objSysSetting.EnhNotesPDFReportEditingPassword) != objElm.InnerText)))
                {
                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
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
        }
        private void SetEnitityLengthValue(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;

            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthEnitity']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthEnitity']");
                if (!string.IsNullOrEmpty(objElm.InnerText))
                {
                    objElm.InnerText = Conversion.ConvertObjToStr(Math.Truncate(Conversion.ConvertStrToDouble(objElm.InnerText)));
                }
            }
        }

        private void SetTypeaheadLengthOthersValue(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;

            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthOthers']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TypeaheadLengthOthers']");
                if (!string.IsNullOrEmpty(objElm.InnerText))
                {
                    objElm.InnerText = Conversion.ConvertObjToStr(Math.Truncate(Conversion.ConvertStrToDouble(objElm.InnerText)));
                }
            }
        }
        private void SetAutoPopulateDptValue(XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;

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
        }
        private void SetXybionMBRPasswordValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionMBRPassword']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionMBRPassword']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.XybionMBRPassword))
                        || (RMCryptography.EncryptString(objSysSetting.XybionMBRPassword) != objElm.InnerText)))
                {

                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                }
            }
        }
        private void SetXybionDocumentPasswordValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionDocumentPassword']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='XybionDocumentPassword']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.XybionDocumentPassword))
                        || (RMCryptography.EncryptString(objSysSetting.XybionDocumentPassword) != objElm.InnerText)))
                {
                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                }
            }
        }
        private void SetElasticSearchPWDValue(XmlDocument p_objXmlDocument, SysSettings objSysSetting)
        {
            XmlElement objElm;
            
            if ((XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ElasticSearchPWD']") != null)
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='ElasticSearchPWD']");
                if (!string.IsNullOrEmpty(objElm.InnerText) && ((string.IsNullOrEmpty(objSysSetting.ElasticSearchPWD))
                        || (RMCryptography.EncryptString(objSysSetting.ElasticSearchPWD) != objElm.InnerText)))
                {
                    objElm.InnerText = RMCryptography.EncryptString(objElm.InnerText);
                }
            }
        }

        private void UpdateParamNameVal(XmlDocument p_objXmlDocument)
        {
            DbConnection objCon;
            DbCommand objCmd;
            StringBuilder strSQL = new StringBuilder();
            string sSQL;
            XmlElement objElm;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            using (objCon = DbFactory.GetDbConnection(ConnectString))
            {
                objCon.Open();

                objCmd = objCon.CreateCommand();

                sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseCaseMgmt']");
                if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                    objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'CASE_MGT_FLAG'");
                else
                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'CASE_MGT_FLAG'");

                strSQL.Append("UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE_LARGE_TEXT  = ~AttachEmailBody~  WHERE PARM_NAME = 'DOC_ATT_EML_BDY_FMT'");
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DocAttachEmailBodyFormat']");
                if (objElm != null && (!String.IsNullOrEmpty(objElm.InnerText)))
                {
                    string formatString = objElm.InnerText.Replace("<", "&lt;").Replace(">", "&gt;");
                    dictParams.Add("AttachEmailBody", formatString);
                    objCmd.CommandText = strSQL.ToString();
                    objCmd.Parameters.Clear();
                    DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
                    dictParams.Clear();
                    strSQL.Clear();
                }

                sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDefaultTemplates']");
                int templatelength = 8;
                string templaterandomNumber = RMUTIL.GenerateRandomKey(templatelength);
                string templateencryptedRandomNumber = string.Empty;

                if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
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
                this.UpdateTempAccessValue(p_objXmlDocument, objCon);
                this.UpdateDocAttachNotificationValue(p_objXmlDocument,objCon);
                this.UpdateNotifyAdjuterValue(p_objXmlDocument, objCon);
                this.UpdateTokenValue(p_objXmlDocument, objCon);
                this.UpdateIncidentDataValue(p_objXmlDocument, objCon);
                this.UpdateDCIReportingValue(p_objXmlDocument, objCon);
                this.UpdateCLUEReportingValue(p_objXmlDocument, objCon);
                this.UpdateAdjusterStatusTrackingValue(p_objXmlDocument, objCon);
                this.UpdateClientProgramValue(p_objXmlDocument, objCon);
                this.UpdateClaimDelToolValue(p_objXmlDocument, objCon);
                this.UpdateNotetypeValue(p_objXmlDocument, objCon);
                this.UpdateProgressNotesUsingOutlookValue(p_objXmlDocument, objCon);
                this.UpdateDraftNotesSettingValue(p_objXmlDocument, objCon);
                strSQL.Clear();
                this.UpdateEnhNoteLimitValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateEnableCustomHierarchyValue(p_objXmlDocument, objCon);
                this.UpdateClaimLinkValue(p_objXmlDocument, objCon);
                this.UpdateAutoAssignAdjValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateAutoAssignClaimReportedValue(p_objXmlDocument, dictParams, objCmd);
                dictParams.Clear();
                strSQL.Clear();
                this.UpdateTMEmailNotification(p_objXmlDocument, dictParams, objCmd);
                dictParams.Clear();
                strSQL.Clear();
                this.UpdateTMUserListValue(p_objXmlDocument, objCon);
                dictParams.Clear();
                this.UpdateTMDiaryNotification(p_objXmlDocument, dictParams, objCmd);
                dictParams.Clear();
                this.UpdateTMDiaryUserListValue(p_objXmlDocument, objCon);
                dictParams.Clear();
                this.UpdateRSDiaryUserListValue(p_objXmlDocument, objCon);
                strSQL.Clear();
                this.UpdateTaskMgrJobFilesValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateFinHisValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateStateEvalValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateOrderBankAcctValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateScriptEditorValue(p_objXmlDocument, objCon);
                this.UpdatePSOReportingSysValue(p_objXmlDocument, objCon);
                this.UpdateCodeListValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateSSNMaskJurisValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateSrchDocEnchDairyUserLimitValue(p_objXmlDocument,  dictParams, objCmd);
                this.UpdateAdjusterTransferGridLimitValue(p_objXmlDocument,  dictParams, objCmd);
                this.UpdatePaymentHistoryLimitValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateRecentEventsValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateRecentClaimsValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateRecentNotesConversationValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateAttachmentsConversationValue(p_objXmlDocument, dictParams, objCmd);
                this.UpdateQualityMgtValue(p_objXmlDocument, objCon);
                this.UpdateTransTypesValue(p_objXmlDocument, objCon);
                this.UpdateBRS2FeeTblValue(p_objXmlDocument, objCon);
                this.InsertRSClaimType(p_objXmlDocument, objCon);
                this.InsertPSOEventType(p_objXmlDocument, objCon);
                this.UpdatePolicyInterfaceValue(p_objXmlDocument, objCon);
                this.UpdateAutoPopulateDptValue(p_objXmlDocument, objCon);
                this.UpdatePolicySysUpdateValue(p_objXmlDocument, objCon);
                this.UpdatePolicyCvgTypeValue(p_objXmlDocument, objCon);
                this.UpdateFASSystemValue(p_objXmlDocument, objCon);
                this.UpdateStrataWareValue(p_objXmlDocument, objCon);
                this.UpdateDocumentAttachNotificationValue(p_objXmlDocument, objCon);
                this.UpdateUseEntityRoleValue(p_objXmlDocument, objCon); 
                this.UpdateBRSSettingValue(p_objXmlDocument, objCon); 
                this.CreateCustomHierarchyLevel(p_objXmlDocument, objCon);
            }
        }

        private void CreateCustomHierarchyLevel(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='BaseCurrencyType']");
            if (objElm != null)
                objElm.InnerText = UTILITY.GetCode(objElm.Attributes["codeid"].Value, ConnectString, m_iClientId, configKeys, connectionStrings);
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/HierarchyLevelValues");
            XmlElement objcustomehierarchyflag = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
            
            if (objElm != null && Conversion.ConvertStrToBool(objcustomehierarchyflag.InnerText))
            {
                string[] strLevels = objElm.InnerText.Split('|');
                strLevels = strLevels.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
                if (strLevels.Length > 0)
                {
                    CreateCustomHierarchyTable(objCon, strLevels);
                    UpdateGlossaryCustomHierarchy(strLevels, objCon);
                }
            }
        }

        private void CreateCustomHierarchyTable(DbConnection objCon, string[] strLevels)
        {
            StringBuilder sColName = new StringBuilder();
            string sSQL;
            sSQL = "CREATE TABLE CUSTOM_HIERARCHY ( ";
            if (objCon.DatabaseType.ToString() == Constants.DB_SQLSRVR)
            {
                for (int i = 0; i < strLevels.Length - 1; i++)
                {
                    sColName.Append(strLevels[i].Replace(" ", "_").ToUpper() + "_EID INT NULL" + ",");
                }
                if (!string.IsNullOrEmpty(sColName.ToString()))
                {
                    sColName.Append(sColName.ToString().TrimEnd(','));
                }
                
            }
            else if (objCon.DatabaseType.ToString() == Constants.DB_ORACLE)
            {
                for (int i = 0; i < strLevels.Length - 1; i++)
                {
                    sColName.Append(strLevels[i].Replace(" ", "_").ToUpper() + "_EID NUMBER(10,0) NULL" + ",");
                }
                if (!string.IsNullOrEmpty(sColName.ToString()))
                {
                    sColName.Append(sColName.ToString().TrimEnd(','));
                }
            }
            sSQL = sSQL + sColName + " )";
            objCon.ExecuteNonQuery(sSQL);
        }

        private void UpdateGlossaryCustomHierarchy(string[] strLevels,DbConnection objCon)
        {
            int iParentTableId = 0;
            for (int i = 0; i < strLevels.Length; i++)
            {
                iParentTableId = (i == 0) ? UpdateGlossary(strLevels[i].Replace(" ", "_").ToUpper() + "_CH", strLevels[i],  1033, 0, objCon) : UpdateGlossary(strLevels[i].Replace(" ", "_").ToUpper() + "_CH", strLevels[i],  1033, iParentTableId, objCon);
            }
        }

        private void UpdateFASSystemValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sParamValue;
            XmlElement objElm ;
            string sSQL ;
            sParamValue = "0";
            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/FASSystem");
            if (objElm != null && (objElm.InnerText == "1" || objElm.InnerText == "0"))
            {
                sParamValue = objElm.InnerText;
            }

            objCon.ExecuteNonQuery(sSQL + sParamValue + "' WHERE PARM_NAME = 'FAS_SYSTEM'");
        }
        private void UpdateStrataWareValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='StrataWare']");
            if (objElm != null && (!Conversion.ConvertStrToBool(objElm.InnerText)))
            {
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='EnableSingleuser'");
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
            }
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='EnableSingleuser']");
            if (objElm != null && (!Conversion.ConvertStrToBool(objElm.InnerText)))
            {
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='STRATAWARE_USER_ID'");
            }
        }
        private void UpdateDocumentAttachNotificationValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/DocumentAttachNotificationOption");
            if (objElm != null && (objElm.InnerText == "0"))
            {
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='DOC_ATT_NTY_DLT_USR'");
            }
        }
        private void UpdateUseEntityRoleValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;
            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseEntityRole']");
            if (objElm != null)
            {
                if (Conversion.ConvertStrToBool(objElm.InnerText))
                    objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");
                else
                    objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_ENTITY_ROLE'");
            }
        }
        private void UpdateBRSSettingValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name ='UseMultiCurrency']");
            if (objElm != null && (Conversion.ConvertStrToBool(objElm.InnerText)))
            {
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='USE_BRS'");
            }
        }

        private void UpdatePolicyInterfaceValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='MultiCovgPerClm']");
            if (objElm is object)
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
        }
        private void UpdateAutoPopulateDptValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='AutoPopulateDpt']");
            if (objElm != null && (!Conversion.ConvertStrToBool(objElm.InnerText)))
            {
                objCon.ExecuteNonQuery("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '0' WHERE PARM_NAME='AUTO_POPU_DPT_ID'");
            }
        }

        private void UpdatePolicySysUpdateValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sParamValue;
            XmlElement objElm;
            string sSQL;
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
        }
        private void UpdatePolicyCvgTypeValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sParamValue;
            XmlElement objElm;
            string sSQL;
            sParamValue = "0";
            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/PolicyCvgType");
            if (objElm != null && (objElm.InnerText == "1" || objElm.InnerText == "0"))
            {
                sParamValue = objElm.InnerText;
            }
            objCon.ExecuteNonQuery(sSQL + sParamValue + "' WHERE PARM_NAME = 'POLICY_CVG_TYPE'");
        }
        private void InsertPSOEventType(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='PSOEventIdList']/PsoEvent");
            objCon.ExecuteNonQuery("DELETE from SYS_EVENT_TYPE_PSO");
            if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='PSOEventIdList']/PsoEvent/EventId").Count != 0)
            {
                XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='PSOEventIdList']/PsoEvent/EventId");
                string strEventType;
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
        }

        private void InsertRSClaimType(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='RSClaimTypeIdList']/RSClaimType");
            objCon.ExecuteNonQuery("DELETE from RS_CLAIM_TYPE");
            if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='RSClaimTypeIdList']/RSClaimType/RSClaimId").Count != 0)
            {
                XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='RSClaimTypeIdList']/RSClaimType/RSClaimId");
                string strClaimType;
                foreach (XmlNode node in nodes)
                {
                    if (node != null && ((XmlElement)node).HasAttributes)
                    {
                        strClaimType = ((XmlElement)node).Attributes["value"].Value;
                        if (!string.IsNullOrEmpty(strClaimType))
                        {
                            objCon.ExecuteNonQuery("INSERT INTO RS_CLAIM_TYPE(CLAIM_TYPE_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                                + strClaimType + "','" + strUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")");
                        }
                    }
                }
            }
        }

        private void UpdateScriptEditorValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseScriptEditor']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'SCRPT_EDI_FLAG'");

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UsePSOReportingSys']");

            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'PSO_REP_FLAG'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'PSO_REP_FLAG'");
           
        }

        private void UpdatePSOReportingSysValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UsePSOReportingSys']");

            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'PSO_REP_FLAG'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'PSO_REP_FLAG'");
        }

        private void UpdateCodeListValue(XmlDocument p_objXmlDocument,Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            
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
        }

        private void UpdateSSNMaskJurisValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";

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
        }

        private void UpdateSrchDocEnchDairyUserLimitValue(XmlDocument p_objXmlDocument,Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";

            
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
           
        }

        private void UpdateAdjusterTransferGridLimitValue(XmlDocument p_objXmlDocument,Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";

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
            
        }

        private void UpdatePaymentHistoryLimitValue(XmlDocument p_objXmlDocument,Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";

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
            
        }

        private void UpdateRecentEventsValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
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
        }

        private void UpdateRecentClaimsValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RecentClaims']");
            if (objElm != null)
            {
                strSQL = new StringBuilder();
                strSQL.Append(string.Format(sSQL + " {0} WHERE PARM_NAME = 'RECENT_CLAIM_LIMIT'", "~STR_PARM_VALUE~"));
                dictParams.Clear();
                dictParams.Add("STR_PARM_VALUE", objElm.InnerText);

                objCmd.CommandText = strSQL.ToString();
                objCmd.Parameters.Clear();
                DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
            }
        }
        private void UpdateRecentNotesConversationValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            XmlElement objElm;
            StringBuilder strSQL;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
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
        }

        private void UpdateAttachmentsConversationValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            XmlElement objElm;
            StringBuilder strSQL;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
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
        }
        private void UpdateQualityMgtValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseQualityMgt']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'QUALITY_MGT_FLAG'");
        }

        private void UpdateTransTypesValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseAllTransTypes']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'USE_ALL_TRANS_TYPES'");
        }

        private void UpdateBRS2FeeTblValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='BRS2FeeTbl']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "'-1' WHERE PARM_NAME = 'BRS_2ND_TBL'");
            else
                objCon.ExecuteNonQuery(sSQL + "'0' WHERE PARM_NAME = 'BRS_2ND_TBL'");
        }

        private void UpdateTaskMgrJobFilesValue(XmlDocument p_objXmlDocument,  Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            string sParamValue ;
            XmlElement objElm ;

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

            dictParams.Clear();
            strSQL.Clear();
        }

        private void UpdateFinHisValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;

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
        }

        private void UpdateStateEvalValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;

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
        }
        private void UpdateOrderBankAcctValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL;
            XmlElement objElm;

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
        }
        private void UpdateTMUserListValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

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
                        
                        foreach (XmlNode node in nodes)
                        {
                            SaveTMUserList(node);
                        }
                    }
                }
            }
        }

        private void UpdateTMDiaryUserListValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

            objCon.ExecuteNonQuery("DELETE FROM TM_DIARY_NOTIFICATION_USERLIST");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMDiaryUserIdList']/UserGroup");
            if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='TMDiaryUserIdList']/UserGroup/TMUserGroup").Count != 0)
            {
                XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='TMDiaryUserIdList']/UserGroup/TMUserGroup");

                foreach (XmlNode node in nodes)
                {
                    SaveTMDiaryUserList(node);
                }
            }

        }
        private void UpdateRSDiaryUserListValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;

            objCon.ExecuteNonQuery("DELETE FROM RS_DIARY_NOTIFICATION_USERLIST");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='RSDiaryUserIdList']/UserGroup");
            if (objElm != null && p_objXmlDocument.SelectNodes("//systemcontrol[@name='RSDiaryUserIdList']/UserGroup/RSUserGroup").Count != 0)
            {
                XmlNodeList nodes = p_objXmlDocument.SelectNodes("//systemcontrol[@name='RSDiaryUserIdList']/UserGroup/RSUserGroup");

                foreach (XmlNode node in nodes)
                {
                    SaveRSDiaryUserList(node);
                }
            }

        }
        private void SaveTMUserList(XmlNode node)
        {
            string strUser;
            DbWriter objWriter;
            int iUserId;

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
                }
            }
        }


        private void SaveTMDiaryUserList(XmlNode node)
        {
            string strUser;
            DbWriter objWriter;
            int iUserId;

            if (node != null && ((XmlElement)node).HasAttributes)
            {
                strUser = ((XmlElement)node).Attributes["value"].Value;
                if (!string.IsNullOrEmpty(strUser))
                {
                    objWriter = DbFactory.GetDbWriter(ConnectString);
                    objWriter.Tables.Add("TM_DIARY_NOTIFICATION_USERLIST");
                    iUserId = Conversion.ConvertStrToInteger(strUser.Split("_")[1]);
                    objWriter.Fields.Add("USER_ID", iUserId);
                    if (strUser.ToUpper().StartsWith("G"))
                        objWriter.Fields.Add("IS_GROUP", -1);
                    else
                        objWriter.Fields.Add("IS_GROUP", 0);
                    objWriter.Execute();
                }
            }
        }

        private void SaveRSDiaryUserList(XmlNode node)
        {
            string strUser;
            DbWriter objWriter;
            int iUserId;

            if (node != null && ((XmlElement)node).HasAttributes)
            {
                strUser = ((XmlElement)node).Attributes["value"].Value;
                if (!string.IsNullOrEmpty(strUser))
                {
                    objWriter = DbFactory.GetDbWriter(ConnectString);
                    objWriter.Tables.Add("RS_DIARY_NOTIFICATION_USERLIST");
                    iUserId = Conversion.ConvertStrToInteger(strUser.Split("_")[1]);
                    objWriter.Fields.Add("USER_ID", iUserId);
                    if (strUser.ToUpper().StartsWith("G"))
                        objWriter.Fields.Add("IS_GROUP", -1);
                    else
                        objWriter.Fields.Add("IS_GROUP", 0);
                    objWriter.Execute();
                }
            }
        }

        private void UpdateTMEmailNotification(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            string sParamValue ;
            XmlElement objElm;

            strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
            if (objElm != null)
            {
                sParamValue = (objElm.InnerText == "1" && !string.IsNullOrEmpty(objElm.InnerText)) ? "0" : "1";
                strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'TM_EMAIL_NOTI'", "~STR_PARM_VALUE~"));
                dictParams.Add("STR_PARM_VALUE", sParamValue);
                objCmd.CommandText = strSQL.ToString();
                objCmd.Parameters.Clear();
                DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
            }
        }
        
        private void UpdateTMDiaryNotification(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            string sParamValue;
            XmlElement objElm;

            strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='TaskManagerDiaryNotification']");
            if (objElm != null)
            {
                sParamValue = (objElm.InnerText == "1" && !string.IsNullOrEmpty(objElm.InnerText)) ? "0" : "1";
                strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'TASK_MGR_DIARY_NOTI'", "~STR_PARM_VALUE~"));
                dictParams.Add("STR_PARM_VALUE", sParamValue);
                objCmd.CommandText = strSQL.ToString();
                objCmd.Parameters.Clear();
                DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
            }
        }

        private void UpdateEnhNoteLimitValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            XmlElement objElm;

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
        }

        private void UpdateEnableCustomHierarchyValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;
           
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='EnableCustomHierarchy']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'ENB_CUSTOM_HIERARHCY'");
            else
                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'ENB_CUSTOM_HIERARHCY'");
        }

        private void UpdateClaimLinkValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            XmlElement objElm;
            string sSQL;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = ";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/SelectedClaimLink");
            if (objElm != null)
            {
                objCon.ExecuteNonQuery(sSQL + objElm.InnerText + " WHERE PARM_NAME = 'CLAIM_LINK_LEVEL'");
            }
        }

        private void UpdateAutoAssignAdjValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            string sParamValue;
            XmlElement objElm;

            strSQL.Append("UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = ");
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/RBAutoAssignAdj");
            if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
            {
                sParamValue = objElm.InnerText;
                strSQL.Append(string.Format(" {0} WHERE PARM_NAME = 'ADJ_AUTOASSIGN_FLAG'", "~STR_PARM_VALUE~"));
                dictParams.Add("STR_PARM_VALUE", sParamValue);
                objCmd.CommandText = strSQL.ToString();
                objCmd.Parameters.Clear();
                DbFactory.ExecuteNonQuery(objCmd.Connection.ConnectionString, strSQL.ToString(), dictParams);
            }
            dictParams.Clear();
            strSQL.Clear();
        }

        private void UpdateAutoAssignClaimReportedValue(XmlDocument p_objXmlDocument, Dictionary<string, object> dictParams, DbCommand objCmd)
        {
            StringBuilder strSQL = new StringBuilder();
            string sParamValue;
            XmlElement objElm;
            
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
        }
        private void UpdateClientProgramValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL ;
            XmlElement objElm;
            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseClientProgram']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLIENT_PROGRAM'");
            else
                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLIENT_PROGRAM'");
        }
        private void UpdateClaimDelToolValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='UseClaimDelTool']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
            else
                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLAIM_DEL_TOOL'");
        }
        private void UpdateNotetypeValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE =";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='NoteType']");
            string CodeId;

            if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
            {
                CodeId = (objElm).GetAttribute("codeid");
                objCon.ExecuteNonQuery(sSQL + CodeId + " WHERE PARM_NAME = 'NOTE_TYPE_ID'");
            }
        }
        private void UpdateProgressNotesUsingOutlookValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
            
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseProgressNotesUsingOutlook']");
            int length = 8;
            string randomNumber = RMUTIL.GenerateRandomKey(length);
            string encryptedRandomNumber;

            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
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
        private void UpdateDraftNotesSettingValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDraftNotes']");
            int draftlength = 8;
            string draftrandomNumber = RMUTIL.GenerateRandomKey(draftlength);
            string draftencryptedRandomNumber;

            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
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
        
        private void UpdateIncidentDataValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL ;
            XmlElement objElm;
           
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            string sql1;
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
        }

        private void UpdateDCIReportingValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
            
            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseDCIReportingFields']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
            else
                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_DCI_FIELDS'");
        }

        private void UpdateCLUEReportingValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;

            sSQL = "UPDATE PARMS_NAME_VALUE SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseCLUEReportingFields']");
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
                objCon.ExecuteNonQuery(sSQL + "-1' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
            else
                objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_CLUE_FIELDS'");
        }

        private void UpdateAdjusterStatusTrackingValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;

            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='UseAdjusterStatusTracking']");
            int adjstatuslength = 8;
            string adjstatusrandomNumber = RMUTIL.GenerateRandomKey(adjstatuslength);
            string adjstatusencryptedRandomNumber;
            if (objElm != null && Conversion.ConvertStrToBool(objElm.InnerText))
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

        private void UpdateTokenValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL ;
            XmlElement objElm;
            string apiHitCount;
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
                        if (objElm != null && !string.IsNullOrEmpty(objElm.InnerText))
                        {
                            apiHitCount =  this.UpdateGetApiHitCount(objElm);
                            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TokenApiHitCount']");
                            if (objElm != null)
                            {
                                objElm.InnerText = apiHitCount;
                            }
                        }

                        break;
                    default:
                        objCon.ExecuteNonQuery(sSQL + "0' WHERE PARM_NAME = 'USE_TOKEN'");
                        break;

                }
            }
        }

        private string UpdateGetApiHitCount(XmlElement objElm)
        {
            string apiHitCount =string.Empty;
            long hitCount = Conversion.ConvertObjToInt64(objElm.InnerText, m_iClientId);
            if (hitCount > 0 || hitCount == -1)
            {
                objElm.InnerText = "0";
                apiHitCount = this.UpdateApiHitCount(hitCount);
            }
            return apiHitCount;
        }

        private void UpdateTempAccessValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL ;
            XmlElement objElm;
            sSQL = "UPDATE PARMS_NAME_VALUE  SET STR_PARM_VALUE = '";
            string sql;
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
        }
        private void UpdateNotifyAdjuterValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
           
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
        }
        private void UpdateDocAttachNotificationValue(XmlDocument p_objXmlDocument, DbConnection objCon)
        {
            string sSQL;
            XmlElement objElm;
            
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
            
        }

        private XmlElement SetDefaultVal(XmlDocument p_objXmlDocument)
        {
            string defaultValues = "True";
            XmlElement objElm;
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/TMEmailNotification");
            if (objElm != null)
            {
                if (string.IsNullOrEmpty(objElm.InnerText) || objElm.InnerText == "0")
                    defaultValues = "False";
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerEmail']");
                objElm.InnerText = defaultValues;
            }

            defaultValues = "True";
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TaskManagerDiaryNotification']");
            if (objElm != null)
            {

                if (string.IsNullOrEmpty(objElm.InnerText) || objElm.InnerText == "0")
                    defaultValues = "False";
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMDiaryNotification']");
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
            return objElm;
        }

        private string SetInnerValue(string innerText)
        {
            innerText = innerText switch
            {
                "1" => "F",
                "2" => "S",
                _ => "N",
            };
            return innerText;
        }

        private void SaveDigital360Settings(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode;
            string sControlType ;
            string sValue ;
            SysSettings objSettings = new Claims.Settings.SysSettings(ConnectString, m_iClientId, configKeys, connectionStrings);

            try
            {
                foreach (string sPropertyName in arrSystemFields.Keys)
                {
                    objNode = p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                    if (objNode != null)
                    {
                        sControlType = ((XmlElement)objNode).GetAttribute("type").Trim().ToLower();
                        sValue =  GetDigital360NodeVal(objNode, sControlType);
                        
                        objSettings.AssignSystemSettings(arrSystemFields[sPropertyName].ToString(), sValue);
                    }
                }
                objSettings.SaveSystemSettings();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }
        }

        private string GetDigital360NodeVal(XmlNode objNode, string sControlType)
        {
            string sValue;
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
            return sValue;
        }

        private void DisableSSO()
        {
            string m_sConnectionStrSecurity = connectionStrings.RMXSecurity;
           StringBuilder sQuery = new StringBuilder();
            sQuery.Append("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_SSO'");
            bool isSSOLicenced = false;
            using (DbReader reader = DbFactory.GetDbReader(ConnectString, sQuery.ToString()))
            {
                if (reader.Read())
                {
                    isSSOLicenced = Conversion.ConvertStrToBool(reader.GetString("STR_PARM_VALUE"));
                }
            }
            if (!isSSOLicenced)
            {
                sQuery.Remove(0, sQuery.Length);
                sQuery.Append("UPDATE AUTH_PROVIDER SET ENABLED=0 WHERE AUTH_PROVIDER_TYPE_ID=3");
                DbFactory.ExecuteNonQuery(m_sConnectionStrSecurity, sQuery.ToString());
            }
        }

        /// <summary>
        /// Update the Glossary table for custom hierarchy 
        /// </summary>
        /// <param name="sSysTableName">System table Name</param>
        /// <param name="sUserTableName">User Table Name</param>
        /// <param name="iNLSCode">Language Code</param>
        /// <param name="lParentTableID">Parent table Id</param>
        /// <param name="objCon">Connection Object</param>
        /// <returns></returns>
        private int UpdateGlossary(string sSysTableName, string sUserTableName,  int iNLSCode, int lParentTableID, DbConnection objCon)
        {
            string sSQL;
            int iTableID;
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
            XmlElement objXmlElement;
            string sControlType ;
            string sValue ;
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
            XmlNode objNode;
            string sControlType;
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
                        objSettings.AssignSystemSettings(arrSystemFields[sPropertyName].ToString(), GetDigital360NodeVal(objNode, sControlType));
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("SystemParameter.ValidateXml", m_iClientId));
                    }
                }
                objSettings.SaveSystemSettings();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.Save.SaveErr", m_iClientId), p_objEx);
            }

        }

        private void UpdateCheckOptions()
        {
            string sSql;
            sSql = "UPDATE CHECK_OPTIONS SET PRINT_EOB_STUB = 0, PRINT_STUB_DETAIL = 0, PRT_CLMNT_EOB = 0, PRT_PAYEE_EOB = 0, PRT_EOB_DESC = 0, EOB_DESC_NEXT = 0";
            DbFactory.ExecuteNonQuery(this.ConnectString, sSql);
        }

        /// <summary>
        /// Checks for the Use Case Management password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseCaseMgt(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "";
            string sPwdKey = "";
            XmlNode objNode ;

            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// Checks for the Use Script Editor password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseScriptEditor(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";

            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// Checks for the Use Client Program password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseClientProgram(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";

            XmlNode objNode ;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            
        }


        /// <summary>
        /// Checks for the Use Carrier Claims password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseCarrierClaims(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }


        /// <summary>
        /// Checks for the Use Bill Review System password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseBRS(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// Checks for Activating the Lines of Business (GC,DI,PC,VA,WC and HC)  //troy9 Added HC
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseLOB(XmlDocument p_objXmlDoc, string sLOB, string clientDsn)
        {
            string sPwd = string.Empty, sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// Checks for the Use Enhanced Policy Flag password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseEnhPol(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "";
            string sPwdKey = "";

            XmlNode objNode;
            
            
            
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            StringBuilder sLicensekey;
            string sEncryptedLicensekey ;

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
        }

        /// <summary>
        /// Checks for the Use Billing System Flag password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UsePolicyBilling(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }

                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            XmlNode objNode;
            string sql;
            string licenseModuleNumber = string.Empty;
            string licensename;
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
                else if (sPwd != RMCryptography.EncryptString(USE_MASTER_KEY))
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

                DateTime.TryParseExact(licenseDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime updateDate);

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
            XmlNode objNode;
            string sql ;
            string licenseModuleNumber = string.Empty;
            string licensename ;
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
                else if (sPwd != RMCryptography.EncryptString(USE_MASTER_KEY))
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
                DateTime.TryParseExact(licenseDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime updateDate);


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
            XmlNode objNode;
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
            XmlNode objNode;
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
        }

        /// <summary>
        /// Checks for the Use PSO Reporting System password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UsePSOReportingSys(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            
        }

        private void UseLegacyCommentsTrigger(XmlDocument p_objXmlDoc)
        {
            int iUseLegacyComments = 0;
            int iUseLgcyComments = 0;
            int iTriggerExist = 0;
            DbReader objRdr;
            XmlNode objNode;
            DbConnection objDBCon;
            string sSQL = "";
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
                        string sOwner = ConnectString[iIndexUID..ConnectString.IndexOf(";PWD")];
                        sSQL = "SELECT * FROM ALL_OBJECTS WHERE OBJECT_TYPE = 'TRIGGER' AND OBJECT_NAME='MODIFY_CLAIM_COMMENTS' AND OWNER = '" + sOwner.ToUpper() + "'";
                    }

                    using (objRdr = objDBCon.ExecuteReader(sSQL))
                    {
                        iTriggerExist = objRdr.Read() ? -1 : 0;
                    }
                    if (iUseLegacyComments == 0 && iUseLgcyComments == -1 && iTriggerExist == 0)
                    {
                        RMConfigurator objRMConfig = new RMConfigurator(configKeys);
                        if (objDBCon.DatabaseType.ToString() == Constants.DB_SQLSRVR)
                        {
                            string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, Path.Combine("Claims", "Comment_SQL_Trigger.sql"));
                            ExcecuteScript(sPath, objDBCon);
                        }
                        else if (objDBCon.DatabaseType.ToString() == Constants.DB_ORACLE)
                        {
                            string sPath = RMConfigurator.CombineFilePath(objRMConfig.AppFilesPath, Path.Combine("Claims", "Comment_Oracle_Trigger.sql"));
                            ExcecuteScript(sPath, objDBCon);
                        }
                    }
                }
            }
        }

        private void RunSql(string p_sSql, DbConnection p_objConnection)
        {
            p_objConnection.ExecuteNonQuery(p_sSql);
        }

        private void ExcecuteScript(string p_sScriptFilePath, DbConnection p_objConn)
        {
            string sContent;
            bool bIsProceed;
            StringBuilder sSQL = new StringBuilder();
            using StreamReader objReader = File.OpenText(p_sScriptFilePath);
            while (true)
            {
                if ((sContent = objReader.ReadLine()) != null && sContent.Trim() != "")
                {

                    bIsProceed = true;

                    if (sContent.ToUpper().Trim() != "GO" && sContent.ToUpper().Trim() != "/")
                    {
                        bIsProceed = false;

                        sSQL.Append(" ");
                        sSQL.Append(sContent);
                    }

                    if (bIsProceed)
                    {
                        RunSql(sSQL.ToString(), p_objConn);
                        sSQL.Remove(0, sSQL.Length);
                    }

                }
                else
                    break;
            }
            objReader.Close();
        }

        private void GetTMUserNameList(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            int userId;
            int isGroup;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp ;
            XmlElement objElemParent;
            XmlNode objNode;

            using (DbConnection objCon = DbFactory.GetDbConnection(ConnectString))
            {
                objCon.Open();
                string sSql = "SELECT * FROM TM_EMAIL_NOTIFICATION_USERLIST";
                objElemParent = objDOM.CreateElement("UserGroup");
                objDOM.AppendChild(objElemParent);
                using DbReader objReader = Claims.Db.DbFactory.ExecuteReader(ConnectString, sSql);
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("TMUserGroup");
                    userId = objReader.GetInt("USER_ID");
                    isGroup = objReader.GetInt32("IS_GROUP");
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

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMUserIdList']");
            if (objElm != null)
            {
                objElm.RemoveChild(objElm.FirstChild);
                objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                objElm.AppendChild(objNode);
            }
        }

        private void GetTMDiaryUserNameList(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            int userId;
            int isGroup;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp;
            XmlElement objElemParent;
            XmlNode objNode;

            using (DbConnection objCon = DbFactory.GetDbConnection(ConnectString))
            {
                objCon.Open();
                string sSql = "SELECT * FROM TM_DIARY_NOTIFICATION_USERLIST";
                objElemParent = objDOM.CreateElement("UserGroup");
                objDOM.AppendChild(objElemParent);
                using DbReader objReader = Claims.Db.DbFactory.ExecuteReader(ConnectString, sSql);
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("TMUserGroup");
                    userId = objReader.GetInt("USER_ID");
                    isGroup = objReader.GetInt32("IS_GROUP");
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

            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='TMDiaryUserIdList']");
            if (objElm != null)
            {
                objElm.RemoveChild(objElm.FirstChild);
                objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                objElm.AppendChild(objNode);
            }
        }


        private void GetRSDiaryUserNameList(ref XmlDocument p_objXmlDocument)
        {
            XmlElement objElm;
            int userId;
            int isGroup;
            XmlDocument objDOM = new XmlDocument();
            XmlElement objElemTemp;
            XmlElement objElemParent;
            XmlNode objNode;

            using (DbConnection objCon = DbFactory.GetDbConnection(ConnectString))
            {
                objCon.Open();
                string sSql = "SELECT * FROM RS_DIARY_NOTIFICATION_USERLIST";
                objElemParent = objDOM.CreateElement("UserGroup");
                objDOM.AppendChild(objElemParent);
                using DbReader objReader = Claims.Db.DbFactory.ExecuteReader(ConnectString, sSql);
                while (objReader.Read())
                {
                    objElemTemp = objDOM.CreateElement("RSUserGroup");
                    userId = objReader.GetInt("USER_ID");
                    isGroup = objReader.GetInt32("IS_GROUP");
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
            objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='RSDiaryUserIdList']");
            if (objElm != null)
            {
                objElm.RemoveChild(objElm.FirstChild);
                objNode = p_objXmlDocument.ImportNode(objDOM.DocumentElement, true);
                objElm.AppendChild(objNode);
            }
        }

        /// <summary>
        /// Checks for the Use Single Sign On password
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseSSO(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseRuleEngine(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = objNode.InnerText;
                    sPwd = RMCryptography.EncryptString(sPwd);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            string plainPswd;
            long hitCount = 0;
            XmlNode objNode;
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
                else if (sPwd != RMCryptography.EncryptString(USE_MASTER_KEY))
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

                
                DateTime.TryParseExact(licensedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime updateDate);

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
            string password ;
            string evalDays = string.Empty;
            XmlNode objNode;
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
                else if (sPwd != RMCryptography.EncryptString(USE_MASTER_KEY))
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
            string password ;
            long linkCount = 0;
            XmlNode objNode ;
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
                else if (sPwd != RMCryptography.EncryptString(USE_MASTER_KEY))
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
                DateTime.TryParseExact(licensedate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime updateDate);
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
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }

                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            XmlNode objNode ;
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
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");
                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
            
        }

        /// <summary>
        /// Checks for the Use Entity Clean Up Tool
        /// </summary>
        /// <param name="p_objXmlDoc">Xml Document with data to save</param>
        public XmlDocument UseEntityCleanUp(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode ;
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
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }
        /// <summary>
        /// ODG MT And RTW Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseODGRTW(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }


        /// <summary>
        /// Xybion Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns> 
        public XmlDocument UseXybionMBR(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// <summary>
        /// ODG Reserve Calculator Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <returns></returns>
        public XmlDocument UseODGRC(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        public XmlDocument UseIBMFASSystem(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = "", sPwdKey = "";
            XmlNode objNode;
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
            XmlNode objNode;
            XmlNode objSuccessNode ;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        private string GetlicenseSetting(string dsn, string settingName, int licenseModulenumber, string licensedate)
        {
            SysSettings objSysSetting;
            string licenseKey ;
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
        /// Update Api Hit Count.
        /// </summary>
        /// <param name="hitCount">Hit Count.</param>
        private string UpdateApiHitCount(long hitCount)
        {
            long hitCountTotal = hitCount;
            SysSettings sysSettings;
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
                            hitCount += Conversion.ConvertStrToLong(plainHits.Split(':')[0]); //250
                            hitCountTotal += Conversion.ConvertStrToLong(plainHits.Split(':')[1]);
                        }
                    }
                }

                string count = RMCryptography.EncryptString(Convert.ToString(hitCount) + ":" + Convert.ToString(hitCountTotal) + ":-2"); // 200:200 = remaing/total

                using DbCommand objCommand = objConn.CreateCommand();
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

            return Convert.ToString(hitCount) + ":" + Convert.ToString(hitCountTotal);

        }

        private void UpdateCount(long generatedCount)
        {
            SysSettings sysSettings ;
            string sSql ;
            string encryptedCount ;
            string decryptedValue;
            int remainingCount = 0;
            long totalCount = 0;
            string count ;
            Dictionary<string, object> parms;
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
                    totalCount += generatedCount;
                    generatedCount += remainingCount;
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

        /// Use Copart Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseCopart(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }
       
         /// Use Verisk Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseVerisk(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                        IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSVERISK", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Verisk license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseVerisk.Err", m_iClientId), p_objEx);
            }
        }

        /// ivans starts
        /// Use Ivans Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseIvans(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSIVANS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "Ivans license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseIvans.Err", m_iClientId), p_objEx);
            }
        }
        /// ivans ends

        /// Use UseWorkflow Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseWorkflow(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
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
        }

        /// Use UseFrancoSignor Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseFrancoSignor(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSFS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "MSP Navigator license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseFrancoSignor.Err", m_iClientId), p_objEx);
            }
        }

        /// Use UseRisk Stream Using Licensing
        /// </summary>
        /// <param name="p_objXmlDoc"></param>
        /// <param name="clientDsn"></param>
        /// <returns></returns> 
        public XmlDocument UseRiskStream(XmlDocument p_objXmlDoc, string clientDsn)
        {
            string sPwd = string.Empty;
            string sPwdKey = string.Empty;
            XmlNode objNode;
            try
            {
                objNode = p_objXmlDoc.SelectSingleNode("//control[@name='Password']");

                if (objNode != null)
                {
                    sPwd = RMCryptography.EncryptString(objNode.InnerText);
                    sPwdKey = objNode.InnerText;
                }
                if (File.Exists(umFilepath) && (sPwd == RMCryptography.EncryptString(USE_MASTER_KEY)))
                {
                    IsUseMaster = true;
                }
                if (sPwdKey == RMUTIL.GetSettingPass(clientDsn, "SYSRS", ConnectString, m_iClientId, configKeys, connectionStrings) || IsUseMaster)
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "-1";
                }
                else
                {
                    p_objXmlDoc.SelectSingleNode("//control[@name='Success']").InnerText = "0";
                    p_objXmlDoc.SelectSingleNode("//control[@name='Value']").InnerText = "RiskStream license";
                }

                p_objXmlDoc.SelectSingleNode("//control[@name='Password']").InnerText = "";
                return p_objXmlDoc;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("SystemParameter.UseRiskStream.Err", m_iClientId), p_objEx);
            }
        }
    }
}

