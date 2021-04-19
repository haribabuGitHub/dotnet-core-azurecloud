using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using Claims.Models;
using System.Collections.Generic;
using System.Linq;
using Claims.Cache;
using Conversion = Claims.Common.Conversion;
using RMConfigurationManager = Claims.Common.RMConfigurationManager;

namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using Utilities = Claims.Common.Utilities;

    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches checks options.
    /// </summary>
    public class CheckOptions:UtilityFormBase
	{
		#region Private Functions

		new private void Initialize()
		{
			TableName = "CHECK_OPTIONS";
			KeyField = "";
			try
			{
				base.InitFields(arrFields);
				InitSystemFields();
				base.Initialize();
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Initialize.Error", m_clientId),p_objEx);
			}
		}

		private void InitSystemFields()
		{
			arrSystemFields = new Hashtable();
			arrSystemFields.Add("UseEntityApproval", "USE_ENTITY_APPROVAL");
			arrSystemFields.Add("ShowLSSInvoice", "SHOW_LSS_INVOICE");
			arrSystemFields.Add("AllowVoidClearedPmts", "ALLOW_VOID_CLRD_PMTS");
			arrSystemFields.Add("LSSChecksOnHold", "LSS_CHECKS_ON_HOLD");
			arrSystemFields.Add("AddOrgHierarchyAsPayeeType", "ORG_HIER_PAYEE_TYPE");
			arrSystemFields.Add("IsPayeeAddressSelect", "PAYEE_ADDRESS_SELECT");
			arrSystemFields.Add("AllowSummaryForBookedReserve", "ALW_SMR_BOOKED_RES");
			arrSystemFields.Add("CheckUserLimit", "CHK_MAN_PAY_LIMITS");
			arrSystemFields.Add("PayeeOrder", "CHK_PAYEE_ORDER");
			arrSystemFields.Add("AddPersonInvolvedAsPayeeType", "PI_AS_PAYEE_TYPE");
			arrSystemFields.Add("AutoReadyToPrint", "AUTO_READY_TO_PRINT");
			arrSystemFields.Add("AllowMultiSplitReserve", "ALLOW_MSPLIT_RESERVE");
			arrSystemFields.Add("FNOLReserve", "FNOL_RESERVE");
		}

		#endregion

		#region Private variables
		/// <summary>
		/// Fields mapping with database fields.
		/// </summary>
		private string[,] arrFields = {
			{"RollUpChecks","ROLLUP_CHECKS"},		
			{"UseStopPayRollupChecks","USE_STP_PAY_ROLLUP_CHK"},	
			{"AllowPostChecks","ALLOW_POST_DATE"},
			{"PrintEOBChecks","PRT_EOB_WITH_CHKS"},
			{"MaxAutoChecksBatch","MAX_AUTO_CHECKS"},
			{"PrntCheckStubEOB","PRINT_STUB_DETAIL"},								
			{"DupPayCheck","DUPLICATE_FLAG"},
			{"ProhibitDupSaveCheck","DO_NOT_SAVE_DUPS"},
			{"PayLimitExceed","SH_PAYMENT"},
			{"PayDetailLimitExceed","SH_PAY_DET"},
			{"PayNotExist","SH_NEW_PAYEE"},
            {"PerClaimPayLimitsExceeded","PER_CLAIM_PAY_LIMITS_EXCEEDED"},
            {"PerClaimPerPolicyPayLimitsExceeded","PER_CLM_PER_POL_PAY_LMT_EXCD"},
            {"PerClaimerCoveragePayLimitsExceeded","PER_CLM_PER_COV_PAY_LMT_EXCD"},
            {"DiaryToManager","SH_DIARY"},
			{"QueuePayment","QUEUED_PAYMENTS"},
			{"UseSupChain","USER_SPECIFIC_FLAG"},
			{"DaysApproval","DAYS_FOR_APPROVAL"},
			{"SpecTranTypeCodes","SH_TRANS_TYPES"},
           	{"SpecTranTypeCodes","SH_TRANS_TYPES"},
            {"PrintClmtEOB","PRT_CLMNT_EOB"},
            {"PrintPayeeEOB","PRT_PAYEE_EOB"},
            {"PrintEOBDesc","PRT_EOB_DESC"},
            {"EOBDescNextLine", "EOB_DESC_NEXT"},
			{"DirectToPrinter","DIRECT_TO_PRINTER"},
            {"PrntAddlCheckDetailsSeparate","PRT_ADDL_CHECK_SEP"},
            {"UseHoldReserve","USE_HOLD_RESERVES"},
            {"UseHoldIncurredLimits","USE_HOLD_INCURRED_LIMITS"},
            {"UseSupAppReserves","USE_SUP_APP_RESERVES"},
			{"DaysApprovalReserves","DAYS_APP_RESERVES"},
            {"HoursApprovalReserves","HOURS_APP_RESERVES"},
			{"NotifySupReserves","NOTIFY_SUP_RESERVES"},
			{"UseCurrAdjReserves","USE_CUR_ADJ_RESERVES"},
            {"HoursApproval","HOURS_FOR_APPROVAL"},
            {"PmtNotfyImmSup","PMT_NOTFY_IMM_SUP"},
            {"DisableEmailNotifyForSuperVsr","DISABLE_EMAIL_NOTIFY_FOR_SUPV"},
            {"DisableDiaryNotifyForSuperVsr","DISABLE_DIARY_NOTIFY_FOR_SUPV"},
            {"DisableEmailNotifyForPayment","DISABLE_EMAIL_NOTIFY_FOR_PYMT"},
            {"DisableDiaryNotifyForUnapprovedEntity","DISABLE_DIARY_NOTIFY_APPROVAL"},
            {"EnableCRDiary","ENABLE_DIARY_NOTIFY_FOR_CR"},
            {"EnableCREmail","ENABLE_EMAIL_NOTIFY_FOR_CR"},
            {"PrintEOBStub","PRINT_EOB_STUB"}, 
            {"LSSPaymentsOnHOLD","LSS_PAYMENT_HOLD"},
            {"UseSupAppSearch","USE_SUP_APPROVAL_SEARCH"},
            {"EnableVoidReasonComment","ENABLE_VOID_REASON"},
            {"CreateUpdateEntity","UPDATE_LSS_ENTITY"},
            {"LssCollectionOnHold","LSS_COL_ON_HOLD"},
            //{"UseSupAppPayments","USE_SUP_APP_PAYMENTS"},
            {"AutomaticChecks","SCH_DATE_AUTOCHECK"},
            {"NOCPayments","SCH_DATE_NONOCC_PMT"},
            {"CombPayments","SCH_DATE_COMBINED_PMT"},
             {"checkSchedule","WEEKEND_SCHEDULE"},
            {"SupervisoryApproval","USE_SUP_APP_PAYMENTS"},
            {"AccessGrpApprove","ALLOW_SUP_GRP_APPROVE"},
            {"AccessGrpApproveReserve","ALLOW_SUP_GRP_APPROVE_RSV"},
            {"MaxPayees","MAX_PAYEES"},
            {"IncludePrefix","INCLUDE_PREFIX"},
            {"IncludeSuffix","INCLUDE_SUFFIX"},
            {"LocalPrinter","LOCAL_PRINTER"},
            {"DefaultDistributionType","DEF_DSTRBN_TYPE_CODE"},
            {"PolicylevelAccountforLSSpayments", "POL_LVL_ACC_FOR_LSSPMT"},
            {"Showcheckmemoofrolledupchecks", "SHOW_CHKMEMO_OF_ROLLEDUP_CHKS"},
            {"AttachEOBClaim", "ATTACH_EOB_TO_CLAIM"},
            {"RmxVPEnable","RMX_VP_ENABLE" },
            {"PrintAdjusterOnStub", "PRINT_ADJ_ON_STUB"},
            {"ClearEftPymt", "CLEAR_EFT_PYMT"},
            {"EftPrintDate", "CHK_EFT_PYMT_DATE"},
        };

        /// <summary>
        /// Fields mapping with database fields.
        /// </summary>
        private string[,] fundFields = {
            {"RowId","ROW_ID"},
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
            {"AutoCrtWrkLossRest","CREATE_WL_RES_RCDS"},

            // System fields
            { "PolicyDropDown", "POLICY_DROP_DOWN" },
        };

        /// <summary>
        /// System Fields.
        /// </summary>
        protected Hashtable arrSystemFields;

        /// <summary>
        /// Connection string.
        /// </summary>
        private string m_dsn = "";

        /// <summary>
        /// User id.
        /// </summary>
        private string m_userId = "";

        /// <summary>
        /// DSN id.
        /// </summary>
        private string m_dsnId = "";

        /// <summary>
        /// Security database DSN.
        /// </summary>
        private string m_secureDSN = "";

        /// <summary>
        /// Parameter Listing for queries.
        /// </summary>
        Dictionary<string, string> dictParams = new Dictionary<string, string>();
        
        private int m_clientId = 0;

        /// <summary>
		/// IConfiguration Service.
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property.
        /// </summary>
        private ConnectionStrings connectionStrings;

        /// <summary>
        /// Where Clause for SQL query
        /// </summary>
        private string m_sWhereClause = string.Empty;

        /// <summary>
        /// Lang Code.
        /// </summary>
        private int langCode = 0;

        #endregion

        #region Properties
        /// <summary>
        /// DSN id.
        /// </summary>
        public string DSNID
		{
			set
			{
				m_dsnId=value;
			}	

		}
		/// <summary>
		/// Connection string
		/// </summary>
		public string DSN
		{
			set
			{
				m_dsn=value;
			}	

		}
		/// <summary>
		/// Security DSN
		/// </summary>
		public string SecureDSN
		{
			set
			{
				m_secureDSN=value;
			}	

		}

		/// <summary>
		/// User id
		/// </summary>
		public string UserId
		{
			set
			{
				m_userId=value;
			}	

		}

		/// <summary>
		/// WhereClause Property.
		/// </summary>
		protected string WhereClause
		{
			get { return m_sWhereClause; }
			set { m_sWhereClause = value; }
		}

		/// <summary>
		/// Gets or sets lang Code.
		/// </summary>
		public int LangCode
		{
			get { return langCode; }
			set { langCode = value; }
		}
		#endregion

		#region Constructor
		/// <summary>
		/// Constructor
		/// </summary>
        public CheckOptions(int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) : base(p_iClientId) { 
            localConfig = configJson;
            connectionStrings = ConnectionStringKeys;
        }
		/// <summary>
		/// Overloaded constructor
		/// </summary>
		/// <param name="p_dsnId">Dsn id</param>
		/// <param name="p_connectionString">Connection String</param>
        public CheckOptions(string p_dsnId, string p_connectionString, int p_clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_connectionString, p_clientId)
		{
			try
			{
                localConfig = configJson;
                connectionStrings = ConnectionStringKeys;
                ConnectString = p_connectionString;
				m_dsn=p_connectionString;
				m_dsnId=p_dsnId;
                m_clientId = p_clientId; 
				m_secureDSN= ConnectionStringKeys.RMXSecurity;
				this.Initialize(); 
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Constructor.Error", m_clientId),p_objEx);
			}
		}
		#endregion
		
		#region Public Functions
   
        public XmlDocument GetDummyData(XmlDocument p_objXmlDocument)
        {

            XMLDoc = p_objXmlDocument;
             return XMLDoc;
        }

        public Dictionary<string, string> scheduleCheck = new Dictionary<string, string>() { 
            { "0", "Friday" },
            { "1", "Monday" },
            { "2", "saturday" },
            { "3", "Thursday" }
        };

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument Get(XmlDocument p_objXmlDocument, string langCode)
		{
            //string languageCode = langCode;
            //string sDsnId=m_dsnId;
			//string sSecureDSN=m_secureDSN;
            string defDstrbnTypeScode = string.Empty;
            string defDstrbnTypeDesc = string.Empty;
			XmlElement objElement=null;
			XmlElement objParent=null;
			XmlNode objNode=null;
			DbReader objRead=null;
			int dupNoDays=0;
            int directToPrinter = 0;
            int printClmtEOB = 0;
            int printEOBDesc = 0;
            int printPayeeEOB = 0;
            int eobDescNext = 0;
            int checkPaperBin = 0;
            int eobPaperBin = 0;
            string printerName = string.Empty;
			int checkToFile=0;
			int dupPayCriteria=0;
            int preCheckOrgLvl = 0;
            StringBuilder sbSql=null;
			LocalCache objCache=null;
			XMLDoc = p_objXmlDocument;
			int dupFlag=0;
            int daysApproval = 0;
            int hoursApproval = 0;
            int zeroEscalationFunds = 1;
            int daysAppReserves = 0;
            int hoursAppReserves = 0;
            int zeroEscalationReserves = 1;
            int disableEmailNotifyForSuperVsr = 0;
            int disableDiaryNotifyForSuperVsr = 0;
            int disableEmailNotifyForPayment = 0;
            int supervisoryApproval = 0;
            int accessGrpApprove = 0;
            int accessGrpApproveReserve = 0;
            int disableDiaryNotifyForUnapprovedEntity = 0; 
            int enableCRDiary = 0;
            int enableCREmail = 0;
            int SCH_DATE_AUTOCHECK = 0;
            int SCH_DATE_NONOCC_PMT = 0;
            int SCH_DATE_COMBINED_PMT = 0;
            string WEEKEND_SCHEDULE = "";
            int maxPayees = 0;
            int disableHoldForReserve = 0;
            int disableHoldForIncurredLimit = 0;
            int defDstrbnType = 0;
            bool isSuccess = false;
            int attachEOBToClaim = 0;
            int orderBankAccount = 0;
            int printCheckEFTDate = 0;
            try
			{
				Get();

				// Get funds Settings
				this.InitFields(this.fundFields);
				this.GetFundSettings();
				this.GetSystemSettings(p_objXmlDocument);

				// Get Users and LOBs
				this.GetAddNotifyValues(p_objXmlDocument);

				// Get financial key data
				this.GetFinancialKeySetup();
				this.GetLOB(0);

                using (objCache = new LocalCache(base.ConnectString, m_clientId, localConfig, connectionStrings))
                {
                    GetPrintDistributionDetails(XMLDoc, objCache);

                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT MAX_PAYEES, DUP_NUM_DAYS,CHECK_PAPER_BIN,EOB_PAPER_BIN,PRINTER_NAME,CHECK_TO_FILE,DUP_PAY_CRITERIA,DUPLICATE_FLAG,DIRECT_TO_PRINTER,PRT_PAYEE_EOB,PRT_EOB_DESC,PRT_CLMNT_EOB,DAYS_FOR_APPROVAL,HOURS_FOR_APPROVAL,DAYS_APP_RESERVES,HOURS_APP_RESERVES,DISABLE_EMAIL_NOTIFY_FOR_SUPV,DISABLE_DIARY_NOTIFY_FOR_SUPV,DISABLE_EMAIL_NOTIFY_FOR_PYMT,PRE_CHK_ORG_LEVEL,SCH_DATE_AUTOCHECK,SCH_DATE_NONOCC_PMT,SCH_DATE_COMBINED_PMT,WEEKEND_SCHEDULE,USE_SUP_APP_PAYMENTS,ALLOW_SUP_GRP_APPROVE,ALLOW_SUP_GRP_APPROVE_RSV,USE_HOLD_RESERVES,EOB_DESC_NEXT,ENABLE_EMAIL_NOTIFY_FOR_CR,ENABLE_DIARY_NOTIFY_FOR_CR,USE_HOLD_INCURRED_LIMITS, DEF_DSTRBN_TYPE_CODE,DISABLE_DIARY_NOTIFY_APPROVAL, ZERO_ESCALATION_FUNDS, ZERO_ESCALATION_RESERVES, ATTACH_EOB_TO_CLAIM,CHK_EFT_PYMT_DATE FROM CHECK_OPTIONS ");


                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        if (objRead.Read())
                        {
                            dupNoDays = Conversion.ConvertObjToInt(objRead.GetValue("DUP_NUM_DAYS"), m_clientId);

                            checkPaperBin = Conversion.ConvertObjToInt(objRead.GetValue("CHECK_PAPER_BIN"), m_clientId);
                            eobPaperBin = Conversion.ConvertObjToInt(objRead.GetValue("EOB_PAPER_BIN"), m_clientId);
                            printerName = Conversion.ConvertObjToStr(objRead.GetValue("PRINTER_NAME"));
                            printClmtEOB = Conversion.ConvertObjToInt(objRead.GetValue("PRT_CLMNT_EOB"), m_clientId);
                            directToPrinter = Conversion.ConvertObjToInt(objRead.GetValue("DIRECT_TO_PRINTER"), m_clientId);
                            eobDescNext = Conversion.ConvertObjToInt(objRead.GetValue("EOB_DESC_NEXT"), m_clientId);
                            printPayeeEOB = Conversion.ConvertObjToInt(objRead.GetValue("PRT_PAYEE_EOB"), m_clientId);
                            printEOBDesc = Conversion.ConvertObjToInt(objRead.GetValue("PRT_EOB_DESC"), m_clientId);
                            checkToFile = Conversion.ConvertObjToInt(objRead.GetValue("CHECK_TO_FILE"), m_clientId);
                            dupPayCriteria = Conversion.ConvertObjToInt(objRead.GetValue("DUP_PAY_CRITERIA"), m_clientId);
                            preCheckOrgLvl = Conversion.ConvertObjToInt(objRead.GetValue("PRE_CHK_ORG_LEVEL"), m_clientId);
                            printCheckEFTDate = Conversion.ConvertObjToInt(objRead.GetValue("CHK_EFT_PYMT_DATE"), m_clientId);
                            dupFlag = Conversion.ConvertObjToInt(objRead.GetValue("DUPLICATE_FLAG"), m_clientId);
                            hoursApproval = Conversion.ConvertObjToInt(objRead.GetValue("HOURS_FOR_APPROVAL"), m_clientId);
                            daysApproval = Conversion.ConvertObjToInt(objRead.GetValue("DAYS_FOR_APPROVAL"), m_clientId);
                            zeroEscalationFunds = Conversion.ConvertObjToInt(objRead.GetValue("ZERO_ESCALATION_FUNDS"), m_clientId);
                            daysAppReserves = Conversion.ConvertObjToInt(objRead.GetValue("DAYS_APP_RESERVES"), m_clientId);
                            hoursAppReserves = Conversion.ConvertObjToInt(objRead.GetValue("HOURS_APP_RESERVES"), m_clientId);
                            zeroEscalationReserves = Conversion.ConvertObjToInt(objRead.GetValue("ZERO_ESCALATION_RESERVES"), m_clientId);
                            disableEmailNotifyForSuperVsr = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_EMAIL_NOTIFY_FOR_SUPV"), m_clientId);
                            disableDiaryNotifyForSuperVsr = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_DIARY_NOTIFY_FOR_SUPV"), m_clientId);
                            disableEmailNotifyForPayment = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_EMAIL_NOTIFY_FOR_PYMT"), m_clientId);
                            disableDiaryNotifyForUnapprovedEntity = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_DIARY_NOTIFY_APPROVAL"), m_clientId);
                            supervisoryApproval = Conversion.ConvertObjToInt(objRead.GetValue("USE_SUP_APP_PAYMENTS"), m_clientId);
                            accessGrpApprove = Conversion.ConvertObjToInt(objRead.GetValue("ALLOW_SUP_GRP_APPROVE"), m_clientId);
                            accessGrpApproveReserve = Conversion.ConvertObjToInt(objRead.GetValue("ALLOW_SUP_GRP_APPROVE_RSV"), m_clientId);
                            enableCRDiary = Conversion.ConvertObjToInt(objRead.GetValue("ENABLE_DIARY_NOTIFY_FOR_CR"), m_clientId);
                            enableCREmail = Conversion.ConvertObjToInt(objRead.GetValue("ENABLE_EMAIL_NOTIFY_FOR_CR"), m_clientId);
                            SCH_DATE_AUTOCHECK = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_AUTOCHECK"), m_clientId);
                            SCH_DATE_NONOCC_PMT = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_NONOCC_PMT"), m_clientId);
                            SCH_DATE_COMBINED_PMT = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_COMBINED_PMT"), m_clientId);
                            WEEKEND_SCHEDULE = Conversion.ConvertObjToStr(objRead.GetValue("WEEKEND_SCHEDULE"));

                            maxPayees = Conversion.ConvertObjToInt(objRead.GetValue("MAX_PAYEES"), m_clientId);
                            disableHoldForReserve = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("USE_HOLD_RESERVES"))), out isSuccess);
                            disableHoldForIncurredLimit = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("USE_HOLD_INCURRED_LIMITS"))), out isSuccess);
                            defDstrbnType = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("DEF_DSTRBN_TYPE_CODE"))), out isSuccess);
                            attachEOBToClaim = Conversion.ConvertObjToInt(objRead.GetValue("ATTACH_EOB_TO_CLAIM"), m_clientId);
                        }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AutomaticChecks']");
                    if (SCH_DATE_AUTOCHECK == 1 || SCH_DATE_AUTOCHECK == -1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "False";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='NOCPayments']");
                    if (SCH_DATE_NONOCC_PMT == 1 || SCH_DATE_NONOCC_PMT == -1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "False";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CombPayments']");
                    if (SCH_DATE_COMBINED_PMT == 1 || SCH_DATE_COMBINED_PMT == -1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "False";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//group/checkSchedule");
                    if (WEEKEND_SCHEDULE != "" && scheduleCheck.Any(x => x.Value == WEEKEND_SCHEDULE))
                    {
                        objNode.InnerText = scheduleCheck.FirstOrDefault(x => x.Value == WEEKEND_SCHEDULE).Key;
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TimeInterval']");
                    if (hoursApproval != 0)
                    {
                        objNode.InnerText = "1";
                        p_objXmlDocument.SelectSingleNode("//control[@name='DaysApproval']").InnerText = hoursApproval.ToString();
                    }
                    else
                    {
                        objNode.InnerText = "0";
                        p_objXmlDocument.SelectSingleNode("//control[@name='DaysApproval']").InnerText = daysApproval.ToString();
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='PreCheckOrgLvl']");
                    if (preCheckOrgLvl != 0)
                    {
                        p_objXmlDocument.SelectSingleNode("//control[@name='PreCheckOrgLvl']").InnerText = preCheckOrgLvl.ToString();
                    }
                    
                      
                     objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ddlEftPrintDate']");
                    if (printCheckEFTDate != 0)
                 {
                    p_objXmlDocument.SelectSingleNode("//control[@name='ddlEftPrintDate']").InnerText = printCheckEFTDate.ToString();
                 }
               


                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ZeroEscalationFunds']");
                    objNode.InnerText = (zeroEscalationFunds == 1 || zeroEscalationFunds == -1) ? "True" : "False";
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TimeIntervalAppRes']");
                    if (hoursAppReserves != 0)
                    {
                        objNode.InnerText = "1";
                        p_objXmlDocument.SelectSingleNode("//control[@name='DaysApprovalReserves']").InnerText = hoursAppReserves.ToString();
                    }
                    else
                    {
                        objNode.InnerText = "0";
                        p_objXmlDocument.SelectSingleNode("//control[@name='DaysApprovalReserves']").InnerText = daysAppReserves.ToString();
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ZeroEscalationReserves']");
                    objNode.InnerText = (zeroEscalationReserves == 1 || zeroEscalationReserves == -1) ? "True" : "False";
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableEmailNotifyForPayment']");
                    if (disableEmailNotifyForPayment == -1 || disableEmailNotifyForPayment == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableEmailNotifyForSuperVsr']");
                    if (disableEmailNotifyForSuperVsr == -1 || disableEmailNotifyForSuperVsr == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableDiaryNotifyForSuperVsr']");
                    if (disableDiaryNotifyForSuperVsr == -1 || disableDiaryNotifyForSuperVsr == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableDiaryNotifyForUnapprovedEntity']");
                    if (disableDiaryNotifyForUnapprovedEntity == -1 || disableDiaryNotifyForUnapprovedEntity == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EnableCRDiary']");
                    if (enableCRDiary == -1 || enableCRDiary == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EnableCREmail']");
                    if (enableCREmail == -1 || enableCREmail == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }


                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UseHoldReserve']");
                    if (disableHoldForReserve == -1 || disableHoldForReserve == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UseHoldIncurredLimits']");
                    if (disableHoldForIncurredLimit == -1 || disableHoldForIncurredLimit == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SupervisoryApproval']");
                    if (supervisoryApproval == -1 || supervisoryApproval == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AccessGrpApprove']");
                    if (accessGrpApprove == -1 || accessGrpApprove == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AccessGrpApproveReserve']");
                    if (accessGrpApproveReserve == -1 || accessGrpApproveReserve == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//PrinterName");
                    objNode.InnerText = printerName;
                    objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForChecks");
                    objNode.InnerText = checkPaperBin.ToString();
                    objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForEobs");
                    objNode.InnerText = eobPaperBin.ToString();

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupPayCheck']");
                    if (dupFlag == -1 || dupFlag == 1)
                    {
                        objNode.InnerText = "True";
                    }
                    else
                    {
                        objNode.InnerText = "";
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DefaultDistributionType']");
                    objCache.GetCodeInfo(defDstrbnType, ref defDstrbnTypeScode, ref defDstrbnTypeDesc);
                    objNode.Attributes["codeid"].Value = defDstrbnType.ToString();
                    objNode.InnerText = String.Format("{0} {1}", defDstrbnTypeScode, defDstrbnTypeDesc);

                    string orgBillLevelScode = string.Empty;
                    string orgBillLevelDesc = string.Empty;
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='OrgBillLevelEntityId']");
                    int orgBillLevelEntityId = Conversion.ConvertStrToInteger(objNode.InnerText);
                    objCache.GetOrgInfo(orgBillLevelEntityId, ref orgBillLevelScode, ref orgBillLevelDesc);
                    objNode.Attributes["codeid"].Value = orgBillLevelEntityId.ToString();
                    objNode.InnerText = string.Format("{0} {1}", orgBillLevelScode, orgBillLevelDesc);

                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT TRANS_TYPE_CODE FROM SUP_HOLD_TRANS ");
                    string strTransCodes = string.Empty;
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        while (objRead.Read())
                        {
                            strTransCodes = strTransCodes + " " + Conversion.ConvertObjToStr(objRead.GetValue("TRANS_TYPE_CODE"));
                        }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TransCodesId']");
                    objNode.InnerText = strTransCodes;

                    objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/DupNoOfDays");
                    objParent.InnerText = dupNoDays.ToString();

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']");
                    objNode.InnerText = dupPayCriteria.ToString();
                    SysSettings settings = new SysSettings(base.ConnectString, m_clientId, localConfig, connectionStrings);
                    if (settings != null && !settings.RMXLSSEnable)
                    {
                        objElement = (XmlElement)this.XMLDoc.SelectSingleNode("//control[@name='CreateUpdateEntity']");
                        if (objElement != null)
                        {
                            objElement.InnerText = string.Empty;
                        }

                        objElement = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='LSSPaymentsOnHOLD']");
                        if (objElement != null)
                        {

                            objElement.InnerText = "";
                        }
                        objElement = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='LssCollectionOnHold']");
                        if (objElement != null)
                        {

                            objElement.InnerText = "";
                        }

                        objElement = (XmlElement)this.XMLDoc.SelectSingleNode("//control[@name='PolicylevelAccountforLSSpayments']");
                        if (objElement != null)
                        {
                            objElement.InnerText = string.Empty;
                        }

                        objElement = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='ShowLSSInvoice']");
                        if (objElement != null)
                        {
                            objElement.InnerText = "";
                        }

                        XmlElement element = p_objXmlDocument.CreateElement("DisableControls");
                        XmlElement element1 = p_objXmlDocument.CreateElement("Item");
                        element1.InnerText = "createUpdateEntity";
                        element.AppendChild(element1);
                        XmlElement element2 = p_objXmlDocument.CreateElement("Item");
                        element2.InnerText = "lssPaymentsOnHOLD";
                        element.AppendChild(element2);
                        XmlElement element3 = p_objXmlDocument.CreateElement("Item");
                        element3.InnerText = "lssCollectionOnHold";
                        element.AppendChild(element3);

                        XmlElement element4 = p_objXmlDocument.CreateElement("Item");
                        element4.InnerText = "policylevelAccountforLSSpayments";
                        element.AppendChild(element4);

                        XmlElement element5 = p_objXmlDocument.CreateElement("Item");
                        element5.InnerText = "showLSSInvoice";
                        element.AppendChild(element5);

                        objElement = (XmlElement)XMLDoc.SelectSingleNode("//form");
                        if (objElement != null)
                            objElement.AppendChild(element);


                    }

                    if (settings != null && settings.RMXVPEnable)
                    {
                        objElement = (XmlElement)XMLDoc.SelectSingleNode("//form/VpSetting");
                        if (objElement != null)
                        {
                            objElement.InnerText = "True";
                        }
                    }

                    objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/OrderBankAcct");
                    if (objNode != null)
                    {
                        orderBankAccount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.ConnectString, "SELECT ORDER_BANK_ACC FROM SYS_PARMS WHERE ROW_ID = 1"), this.m_clientId);
                        objNode.InnerText = orderBankAccount.ToString();
                    }

                    // ScheduleDate
                    // ================================================================================
                    objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule");

                    XmlElement xScheduleDate = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule");
                    if (xScheduleDate != null)
                    {
                        xScheduleDate.RemoveAll();
                    }

                    objElement = (XmlElement)p_objXmlDocument.CreateElement("ScheduleDate");
                    objParent.AppendChild(objElement);
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT * FROM SCHEDULED_DATES ");

                    XmlElement objLstRow = p_objXmlDocument.CreateElement("listhead");
                    XmlElement objRowTxt = p_objXmlDocument.CreateElement("Date");
                    objRowTxt.SetAttribute("colname", "Date");
                    objRowTxt.InnerText = "Date";
                    objLstRow.AppendChild(objRowTxt);

                    objRowTxt = p_objXmlDocument.CreateElement("Description");
                    objRowTxt.SetAttribute("colname", "Description");
                    objRowTxt.InnerText = "Description";
                    objLstRow.AppendChild(objRowTxt);
                    objElement.AppendChild(objLstRow);

                    objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
                    objRead = DbFactory.GetDbReader(this.ConnectString, sbSql.ToString());
                    string sValues = string.Empty;
                    while (objRead.Read())
                    {
                        objLstRow = p_objXmlDocument.CreateElement("Schedule1");
                        sValues = Conversion.ConvertObjToStr(objRead.GetValue("Schedule_Date"));
                        objRowTxt = p_objXmlDocument.CreateElement("date");
                        objRowTxt.InnerText = Conversion.GetUIDate(sValues, this.LangCode.ToString(), this.m_clientId, this.localConfig, this.connectionStrings);
                        objLstRow.AppendChild(objRowTxt);

                        sValues = Conversion.ConvertObjToStr(objRead.GetValue("Schedule_Description"));

                        objRowTxt = p_objXmlDocument.CreateElement("description");
                        objRowTxt.InnerText = sValues;
                        objLstRow.AppendChild(objRowTxt);
                        objRowTxt = p_objXmlDocument.CreateElement("scheduleId");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SCHEDULE_ROW_ID"));
                        objLstRow.AppendChild(objRowTxt);
                        objElement.AppendChild(objLstRow);
                    }

                    this.GetPaymentNotificationList();
                }

				return this.XMLDoc;
			}
			catch (RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_clientId),p_objEx);
			}
		}

        /// <summary>
        /// Gets the duplicate criteria list.
        /// </summary>
        /// <param name="dupNoDays">The duplicate no days.</param>
        /// <returns></returns>
        private static SortedList GetDuplicateCriteriaList(int dupNoDays, int selectedValue = 0)
        {
            SortedList objList = new SortedList();
            string numberOfDays = dupNoDays > 0 ? dupNoDays.ToString() : "X";
            
            objList.Add(0, "0 - No Additional Criteria");
            objList.Add(1, string.Format("1 - Transaction Date within {0} Days", selectedValue==1?numberOfDays : "X"));
            objList.Add(2, "2 - Payment Total");
            objList.Add(3, "3 - From and To Date Range");
            objList.Add(4, "4 - Split Amount and Transaction Type");
            objList.Add(5, string.Format("5 - Payment Total and Trans Date within {0} Days", selectedValue == 5 ? numberOfDays : "X"));
            objList.Add(6, string.Format("6 - Split Amt, Trans Type, & Trans Date within {0} Days", selectedValue == 6 ? numberOfDays : "X"));
            objList.Add(7, "7 - Claims with same claimant SSN & From - To Date Range");
            objList.Add(8, string.Format("8 - Payment Total, Invoice Number, and Trans Date within {0} Days", selectedValue == 8 ? numberOfDays : "X"));
            objList.Add(9, "9 - Invoice Number per Payee");
            objList.Add(10, "10 - Claims with same Claimant SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(11, "11 - Claims with same (Payee Name or SSN) and (Overlapping Date Range Or Invoice #.)");
            objList.Add(12, string.Format("12 - Payment Total, Invoice Number, Split Amt and Trans Date within {0} Days", selectedValue == 12 ? numberOfDays : "X"));
            objList.Add(13, "13 - Claims with same Payee SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(14, "14 - Current Claim with same Claimant SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(15, "15 - Current Claim with same (Payee Name or SSN) and (Overlapping Date Range Or Invoice #.)");
            return objList;
        }

        private void GetPrintDistributionDetails(XmlDocument XMLDoc, LocalCache objCache)
        {
            string distributionType = string.Empty;
            string eftShortCode = "EFT";
            string manualShortCode = "MAL";
            XmlElement objElement = null;
            XmlNode objNode = null;
            DbReader objRead = null;
            string checkPrintMapping = string.Empty;
            StringBuilder sbSql = new StringBuilder();
            string distributionTypeCodeId = string.Empty;

            objNode = XMLDoc.SelectSingleNode("//control[@name='lstDistributionType']");            
            distributionType = objCache.GetTableId("DISTRIBUTION_TYPE").ToString();
            sbSql.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES INNER JOIN CODES_TEXT ");
            sbSql.Append("ON CODES.CODE_ID = CODES_TEXT.CODE_ID ");
            sbSql.AppendFormat(" WHERE CODES.TABLE_ID ={0}", "~sDistributionType~");
            sbSql.AppendFormat(" AND CODES.SHORT_CODE NOT IN ({0},{1})", "~sEFTShortCode~", "~sManualShortCode~");
            sbSql.Append(" AND CODES.CODE_ID NOT IN (SELECT DSTRBN_TYPE_CODE FROM CHECK_PRINT_OPTIONS)");
            sbSql.Append(" AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
            sbSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC ");
            dictParams.Add("sDistributionType", distributionType);
            dictParams.Add("sEFTShortCode", eftShortCode);
            dictParams.Add("sManualShortCode", manualShortCode);

            using (objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams))
            {
                dictParams.Clear();
                while (objRead.Read())
                {
                    distributionTypeCodeId += Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID")) + " ";
                }
            }

            objNode.InnerText = distributionTypeCodeId;
            objNode = XMLDoc.SelectSingleNode("//control[@name='lstPrintDistribution']");
            sbSql = new StringBuilder();

            sbSql.Append("SELECT DSTRBN_TYPE_CODE, CT.CODE_DESC DSTRBN_TYPE_NAME, PRINT_OPTION,");
            sbSql.Append("CASE ");
            sbSql.Append("WHEN PRINT_OPTION = 0 THEN 'To Printer Only' ");
            sbSql.Append("WHEN PRINT_OPTION = 1 THEN 'To File Only' ");
            sbSql.Append("WHEN PRINT_OPTION = 2 THEN 'To Printer and File' ");
            sbSql.Append("WHEN PRINT_OPTION = 3 THEN 'To Custom File Only' ");
            sbSql.Append("WHEN PRINT_OPTION = 4 THEN 'To Printer and Custom File Only' ");
            sbSql.Append("WHEN PRINT_OPTION = 5 THEN 'To ViewPost Only' ");
            sbSql.Append("END PRINT_OPTION_NAME ");
            sbSql.Append("From CHECK_PRINT_OPTIONS CPO INNER JOIN CODES_TEXT CT ");
            sbSql.Append("ON CPO.DSTRBN_TYPE_CODE = CT.CODE_ID");

            using (objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams))
            {
                dictParams.Clear();

                while (objRead.Read())
                {
                    objElement = XMLDoc.CreateElement("option");
                    checkPrintMapping += Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_CODE")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION")) + ",";
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_CODE")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION")));
                    objElement.SetAttribute("distributionType", Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_CODE")));
                    objElement.SetAttribute("printOption", Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION")));
                    objElement.SetAttribute("distributionTypeName", Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_NAME")));
                    objElement.SetAttribute("printOptionName", Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION_NAME")));
                    objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_NAME")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION_NAME"));
                    objNode.AppendChild(objElement);
                }
            }

            objNode = XMLDoc.SelectSingleNode("//control[@name='txtMapping']");
            objNode.InnerText = checkPrintMapping;
        }
		
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument GetAddNotifyValues(XmlDocument p_objXmlDocument)
		{
			string dsnId=m_dsnId;
			string secureDSN=m_secureDSN;
			XmlElement objElement=null;
			XmlNode objNode=null;
			DbReader objRead=null;
			StringBuilder sbSql=null;
			XMLDoc = p_objXmlDocument;
			string LOB = string.Empty;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='LOB']");
                using (LocalCache objCache = new LocalCache(base.ConnectString, m_clientId, localConfig, connectionStrings))
                    LOB = objCache.GetTableId("LINE_OF_BUSINESS").ToString();
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT ");
				sbSql.Append(" WHERE CODES.TABLE_ID ="+LOB);
				sbSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
				sbSql.Append(" AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0 ");
				sbSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC ");
                using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {
                        objElement = XMLDoc.CreateElement("label");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID")));
                        objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")).Trim() + " "
                            + Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC")).Trim();
                        objNode.AppendChild(objElement);
                    }
                }
				
				objNode=XMLDoc.SelectSingleNode("//control[@name='UserNotify']"); 
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME ");
				sbSql.Append(" FROM USER_DETAILS_TABLE,USER_TABLE ");
				sbSql.Append(" WHERE USER_DETAILS_TABLE.DSNID = "+dsnId);
				sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ");
                using (objRead = DbFactory.GetDbReader(secureDSN, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {
                        objElement = XMLDoc.CreateElement("label");
                        objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("USER_ID")));
                        objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("LAST_NAME")).Trim() + ", "
                            + Conversion.ConvertObjToStr(objRead.GetValue("FIRST_NAME")).Trim();
                        objNode.AppendChild(objElement);
                    }
                }

				return XMLDoc;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_clientId),p_objEx);
			}			
		}
        
        /// <summary>
        /// Get Duplicate criteria information
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Duplicate criteria information</param>
        /// <returns>True/False</returns>
        public XmlDocument GetDuplicateCriteria(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = null;
            string sql = string.Empty;
            DbReader objRead = null;
            string values = string.Empty;
            try
            {
                sql = "SELECT DUP_NUM_DAYS, DUP_PAY_CRITERIA FROM CHECK_OPTIONS";
                using (objRead = DbFactory.GetDbReader(base.ConnectString, sql.ToString()))
                {
                    if (objRead.Read())
                    {
                        values = objRead.GetValue("DUP_NUM_DAYS").ToString();
                        objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupNoOfDays']");
                        if (objNode != null)
                        {
                            objNode.InnerText = values;
                        }
                        values = objRead.GetValue("DUP_PAY_CRITERIA").ToString();
                        objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']");
                        if (objNode != null)
                        {
                            objNode.InnerText = values;
                        }
                    }
                }
                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.SetDuplicateCriteria.Error", m_clientId), p_objEx);
            }
        }
		
		/// <summary>
		/// Updates Duplicate criteria information
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Duplicate criteria information</param>
		/// <returns>True/False</returns>
		public XmlDocument SetDuplicateCriteria(XmlDocument p_objXmlDocument)
		{
			XmlNode objNode=null;
			SortedList objList=null;
			IDictionaryEnumerator objEnum=null;
			XmlDocument objDoc=null;
			XmlElement objElement=null;
			XmlElement objTemp=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']"); 
				int dupCriteria=Conversion.ConvertStrToInteger(objNode.InnerText);
				objNode=p_objXmlDocument.SelectSingleNode("//DupNoOfDays"); 
				int dupNoDays=Conversion.ConvertStrToInteger(objNode.InnerText);
				objDoc=new XmlDocument();
				objElement=objDoc.CreateElement("DupCriteria");
				objDoc.AppendChild(objElement);
                objList = CheckOptions.GetDuplicateCriteriaList(dupNoDays, dupCriteria);
				objEnum=objList.GetEnumerator();
				while (objEnum.MoveNext())
				{
					objTemp=objDoc.CreateElement("option");
					objTemp.SetAttribute("value",objEnum.Key.ToString());
					objTemp.InnerText=objEnum.Value.ToString();
					objElement.AppendChild(objTemp);
				}
				return objDoc;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.SetDuplicateCriteria.Error", m_clientId),p_objEx);
			}
			finally
			{
				objNode=null;
				objDoc=null;
				objTemp=null;
				objElement=null;
			}
			
		}
		/// <summary>
		/// Deletes Payment notification information
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing records to be deleted</param>
		/// <returns>True/False</returns>
		public XmlDocument DeletePaymentNotification(XmlDocument p_objXmlDocument)
		{
			string replace= string.Empty;
			XmlNode objNode=null;
			string[] arrRecord=null;
			string[] arrValue=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NotifyList']");
                string sRecord = objNode.InnerText;
				string sQL="DELETE FROM PAY_NOTIFY_USERS WHERE RECORD_ID="+sRecord;
                ArrayList arrlstSql = new ArrayList();
				arrlstSql.Add(sQL);
                UTILITY.Save(arrlstSql, m_dsn, m_clientId);

				objNode=p_objXmlDocument.SelectSingleNode("//PaymentNotifyValues");
				arrRecord=objNode.InnerText.Split("**".ToCharArray());
				for(int i=0;i<arrRecord.Length;i++)
				{
					if (!arrRecord[i].Trim().Equals(""))
					{
						replace="**"+arrRecord[i];
						arrValue=arrRecord[i].Split("|".ToCharArray());
						if (arrValue[4].Equals(sRecord))
						{
							objNode.InnerText=objNode.InnerText.Replace(replace,"");
							break;
						}
					}

				}
				return p_objXmlDocument;
				
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.DeletePaymentNotification.Error", m_clientId),p_objEx);
			}
		}
		/// <summary>
		/// Add Payment notification information 
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing data to add</param>
		/// <returns>True/False</returns>
		public XmlDocument AddPaymentNotification(XmlDocument p_objXmlDocument)
		{
			string dsnId=m_dsnId;
			int tmp=0;
			string value = string.Empty;
			string userId = string.Empty;
			string lobId = string.Empty;
			string secureDSN=m_secureDSN;
			int notifyType=0;
			int dateCriteria=0;
			XmlElement objRowTxt=null;
			XmlElement objLstRow=null;
			XmlElement objElement=null;
			XmlElement objValues=null;
			XmlNode objNode=null;
			XmlDocument objDOC=null;
			StringBuilder sbSql=null;
			DbReader objRead=null;
			string name = string.Empty;
			string recordIdString = string.Empty;
			int recordId=0;
			LocalCache objCache=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='LOB']"); 
				lobId=objNode.InnerText;
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='UserNotify']"); 
				userId=objNode.InnerText;
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NPeriod']"); 
				notifyType=Conversion.ConvertStrToInteger(objNode.InnerText);
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DateCriteria']"); 
				dateCriteria=Conversion.ConvertStrToInteger(objNode.InnerText);
				value=p_objXmlDocument.SelectSingleNode("//PaymentNotifyValues").InnerText;
				objDOC=new XmlDocument();
                recordIdString = p_objXmlDocument.SelectSingleNode("//RecordId").InnerText;
				recordId=Conversion.ConvertStrToInteger(recordIdString) -1;
                

				objElement = (XmlElement)objDOC.CreateElement("Notify");  
				objDOC.AppendChild(objElement);
				objElement = (XmlElement)objDOC.CreateElement("NotifyUsers");  
				objDOC.FirstChild.AppendChild(objElement);
				objValues = objDOC.CreateElement("Values");
				objLstRow = objDOC.CreateElement("User");
				objRowTxt = objDOC.CreateElement("UNotify");
				sbSql=new StringBuilder();

				sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME ");
				sbSql.Append(" FROM USER_DETAILS_TABLE,USER_TABLE ");
				sbSql.Append(" WHERE USER_DETAILS_TABLE.DSNID = "+dsnId);
				sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID AND USER_DETAILS_TABLE.USER_ID="+userId+"");
                using (objRead = DbFactory.GetDbReader(secureDSN, sbSql.ToString()))
                {
                    while (objRead.Read())
                    {

                        name = Conversion.ConvertObjToStr(objRead.GetValue("LAST_NAME")).Trim() + ", "
                            + Conversion.ConvertObjToStr(objRead.GetValue("FIRST_NAME")).Trim();
                    }
                }
				objRowTxt.SetAttribute("value",userId);
				
				objRowTxt.InnerText=name;
				
				objLstRow.AppendChild(objRowTxt);
				
				value=value+Conversion.ConvertObjToStr(userId)+"|";
				objRowTxt = objDOC.CreateElement("LBusiness");
                using (objCache = new LocalCache(m_dsn, m_clientId, localConfig, connectionStrings))
                    objRowTxt.InnerText = objCache.GetShortCode(Conversion.ConvertObjToInt(
                        lobId, m_clientId)) + " - " +
                        objCache.GetCodeDesc(Conversion.ConvertObjToInt(
                        lobId, m_clientId));
				objLstRow.AppendChild(objRowTxt);
				value=value+lobId+"|";
                tmp = Conversion.ConvertObjToInt(notifyType, m_clientId);
				objRowTxt = objDOC.CreateElement("NPeriod");
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NotifyPeriod']");  
				objNode=objNode.SelectSingleNode("./option[@value='"+
					tmp.ToString()+"']");
				if (objNode!=null)
				{
					objRowTxt.InnerText=objNode.InnerText;
				}
				else
				{
					objRowTxt.InnerText="";
				}
				
				objLstRow.AppendChild(objRowTxt);
				value=value+Conversion.ConvertObjToStr(tmp.ToString())+"|";
				objRowTxt = objDOC.CreateElement("DCriteria");
				if (dateCriteria >=30)
				{
					objRowTxt.InnerText="by end of month";
				}
				else if (dateCriteria >=20)
				{
					objRowTxt.InnerText="by end of week";
				}
				else
				{
                    objRowTxt.InnerText = "less/equal current date";
				}
				
				objLstRow.AppendChild(objRowTxt);
				value=value+Conversion.ConvertObjToStr(dateCriteria)+"|";
				value=value+recordId.ToString()+"**";
				
				objRowTxt = objDOC.CreateElement("RecordId");
					
				objRowTxt.InnerText="0";
				
				objLstRow.AppendChild(objRowTxt);

				objElement.AppendChild(objLstRow);
				objValues.InnerText=value;
				objDOC.FirstChild.AppendChild(objValues);
				
				return objDOC;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.AddPaymentNotification.Error", m_clientId),p_objEx);
			}
		}

		/// <summary>
		/// Saves the data to the database
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument)
		{
			XmlNodeList objXmlNodeList = null;
			XMLDoc=p_objXmlDocument;
			XmlNode objNode=null;
			string sql = string.Empty;
			//string fieldNames = string.Empty;
			//string sFieldValues = string.Empty; 
			string[] arrValues=null;
			string[] arrRecord=null;
			int dupNoDays=0;
			int dupCriteria=0;
            string deletedIds=string.Empty;
            string printerName = string.Empty; //For r5 printer
            int paperBinForChecks=0;//For r5 printer
            int paperBinForEobs=0;//For R5 Printer
            string distributionType = string.Empty;
            string printOptions = string.Empty;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            //string[] deletedIdArray = null;
            string inClause = string.Empty;
            
			try
			{

                using (objConn = DbFactory.GetDbConnection(base.ConnectString))
                {
                    objConn.Open();
                    objCommand = objConn.CreateCommand();
                    objTran = objConn.BeginTransaction();
                    objCommand.Transaction = objTran;
                    objCommand.CommandType = CommandType.Text;
                    dictParams.Clear();
                    deletedIds = XMLDoc.SelectSingleNode("//form/DeletedIds").InnerText;
                    ArrayList arrlstSql = null;
                    string sSQL = "";
                    if (!string.IsNullOrEmpty(deletedIds))
                    {
                        sSQL = "DELETE FROM PAY_NOTIFY_USERS WHERE RECORD_ID IN ({0})";
                        ///deletedIdArray = deletedIds.Split(',');
                        sSQL = string.Format(sSQL, deletedIds);
                        arrlstSql = new ArrayList();
                        arrlstSql.Add(sSQL);
                        UTILITY.Save(arrlstSql, m_dsn, m_clientId);
                        //deletedIds = string.Empty;
                    }
                    objXmlNodeList = XMLDoc.SelectNodes("//form/control");
                    foreach (XmlElement objXmlElement in objXmlNodeList)
                    {
                        switch (objXmlElement.GetAttribute("type").ToLower())
                        {
                            case "checkbox":
                                {
                                    if (objXmlElement.InnerText != null)
                                    {
                                        if (Conversion.ConvertStrToBool(objXmlElement.InnerText))
                                        {
                                            objXmlElement.InnerText = "-1";
                                        }
                                        else
                                        {
                                            objXmlElement.InnerText = "0";
                                        }
                                    }
                                    else
                                    {
                                        objXmlElement.InnerText = "0";
                                    }
                                    if (m_FieldList[objXmlElement.GetAttribute("name")] != null)
                                    {
                                        sql += String.Format(" {0} = {1},", this.m_FieldList[objXmlElement.GetAttribute("name")], "~" + this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() + "~");
                                        dictParams.Add(this.m_FieldList[objXmlElement.GetAttribute("name")].ToString(), objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText);
                                    }
                                    break;
                                }
                            case "code":
                                if (m_FieldList[objXmlElement.GetAttribute("name")] != null)
                                {
                                    sql += String.Format(" {0} = {1},", this.m_FieldList[objXmlElement.GetAttribute("name")], "~" + this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() + "~");
                                    dictParams.Add(this.m_FieldList[objXmlElement.GetAttribute("name")].ToString(), objXmlElement.GetAttribute("codeid") == string.Empty ? "0" : objXmlElement.GetAttribute("codeid"));
                                }
                                break;
                        }
                    }

                    if (!string.IsNullOrEmpty(sql))
                    {
                        sql = sql.Substring(0, sql.Length - 1);
                        sql = String.Format("UPDATE {0} SET {1} ", TableName, sql);
                    }

                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    // Save funds Settings
                    this.KeyField = "ROW_ID";
                    this.InitFields(this.fundFields);
                    this.SaveFundSettings();
                    this.KeyField = string.Empty;

                    objNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//group/OrderBankAcct");
                    if (objNode != null)
                    {
                        sql = "UPDATE SYS_PARMS  SET ORDER_BANK_ACC = ~ORDER_BANK_ACC~";
                        this.dictParams.Add("ORDER_BANK_ACC", objNode.InnerText);

                        objCommand.CommandText = sql;
                        objCommand.Parameters.Clear();
                        DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, this.dictParams);
                    }

                    this.dictParams.Clear();

                    // End of Funds settings

                    // Save System Settings
                    this.SaveSystemSettings(p_objXmlDocument);


                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='MaxAutoChecksBatch']");
                    if (string.IsNullOrEmpty(objNode.InnerText))
                    {
                        objNode.InnerText = "1";
                    }

                    sql = string.Format("UPDATE CHECK_OPTIONS SET MAX_AUTO_CHECKS={0}", "~MAX_AUTO_CHECKS~");
                    dictParams.Add("MAX_AUTO_CHECKS", objNode.InnerText);
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//group/checkSchedule");
                    sql = string.Format("UPDATE CHECK_OPTIONS SET WEEKEND_SCHEDULE={0}", "~WEEKEND_SCHEDULE~");
                    if (scheduleCheck.Any(x => x.Key == objNode.InnerText))
                    {
                        dictParams.Add("WEEKEND_SCHEDULE", scheduleCheck.FirstOrDefault(x => x.Key == objNode.InnerText).Value);
                        objCommand.CommandText = sql;
                        DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    }
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='DaysApproval']");
                    if (string.IsNullOrEmpty(objNode.InnerText))
                    {
                        objNode.InnerText = "0";
                    }
                    if (XMLDoc.SelectSingleNode("//form/control[@name='TimeInterval']").InnerText == "0")
                    {

                        sql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_FOR_APPROVAL={0} , HOURS_FOR_APPROVAL=0", "~DAYS_FOR_APPROVAL~");
                        dictParams.Add("DAYS_FOR_APPROVAL", objNode.InnerText);
                    }
                    else
                    {
                        sql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_FOR_APPROVAL=0 , HOURS_FOR_APPROVAL={0}", "~HOURS_FOR_APPROVAL~");
                        dictParams.Add("HOURS_FOR_APPROVAL", objNode.InnerText);

                    }
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='DupCriteria']");
                    sql = string.Format("UPDATE CHECK_OPTIONS SET DUP_PAY_CRITERIA={0}", "~DUP_PAY_CHECK~");
                    dictParams.Add("DUP_PAY_CHECK", objNode.InnerText);
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='PreCheckOrgLvl']");
                    sql = string.Format("UPDATE CHECK_OPTIONS SET PRE_CHK_ORG_LEVEL={0}", "~PRE_CHK_ORG_LEVEL~");
                    dictParams.Add("PRE_CHK_ORG_LEVEL", objNode.InnerText);
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                     
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='ddlEftPrintDate']");

                    sql = string.Format("UPDATE CHECK_OPTIONS SET Chk_EFT_PYMT_DATE={0}", "~Chk_EFT_PYMT_DATE~");
                    dictParams.Add("Chk_EFT_PYMT_DATE", objNode.InnerText);
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                
                    //objNode = XMLDoc.SelectSingleNode("//form/control[@name='PolicylevelAccountforLSSpayments']");
                    //sql = string.Format("UPDATE CHECK_OPTIONS SET POL_LVL_ACC_FOR_LSSPMT={0}", "~POL_LVL_ACC_FOR_LSSPMT~");
                    //dictParams.Add("POL_LVL_ACC_FOR_LSSPMT", objNode.InnerText);
                    //objCommand.CommandText = sql;
                    //DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    //objCommand.Parameters.Clear();
                    //dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='PrintAdjusterOnStub']");
                    sql = string.Format("UPDATE CHECK_OPTIONS SET PRINT_ADJ_ON_STUB={0}", "~PRINT_ADJ_ON_STUB~");
                    dictParams.Add("PRINT_ADJ_ON_STUB", objNode.InnerText);
                    objCommand.CommandText = sql;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='TransCodesId']");
                    if (objNode != null && objNode.InnerText != null)
                    {
                            sql = "DELETE FROM SUP_HOLD_TRANS";
                            objCommand.CommandText = sql;
                            DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                            objCommand.Parameters.Clear();
                            dictParams.Clear();
                            arrValues = objNode.InnerText.Trim().Split(new char[] { ' ' });

                            foreach (string strValue in arrValues)
                            {
                                if (!strValue.Trim().Equals(""))
                                {
                                    sql = string.Format("INSERT INTO SUP_HOLD_TRANS(TRANS_TYPE_CODE) VALUES ({0})", "~TRANS_TYPE_CODE~");
                                    dictParams.Add("TRANS_TYPE_CODE", strValue);
                                    objCommand.CommandText = sql;
                                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                                    objCommand.Parameters.Clear();
                                    dictParams.Clear();
                                }
                            }
                    }

                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']");
                    dupCriteria = Conversion.ConvertStrToInteger(objNode.InnerText);
                    objNode = p_objXmlDocument.SelectSingleNode("//DupNoOfDays");
                    dupNoDays = Conversion.ConvertStrToInteger(objNode.InnerText);

                    sql = string.Format("UPDATE CHECK_OPTIONS SET DUP_NUM_DAYS={0},DUP_PAY_CRITERIA={1}", "~DUP_NUM_DAYS~", "~DUP_PAY_CRITERIA~");
                    dictParams.Add("DUP_NUM_DAYS", dupNoDays.ToString());
                    dictParams.Add("DUP_PAY_CRITERIA", dupCriteria.ToString());

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = XMLDoc.SelectSingleNode("//control[@name='DaysApprovalReserves']");
                    if (string.IsNullOrEmpty(objNode.InnerText))
                    {
                        objNode.InnerText = "0";
                    }
                    if (XMLDoc.SelectSingleNode("//form/control[@name='TimeIntervalAppRes']").InnerText == "0")
                    {
                        sql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_APP_RESERVES={0} , HOURS_APP_RESERVES=0", "~DAYS_APP_RESERVES~");
                        dictParams.Add("DAYS_APP_RESERVES", objNode.InnerText);


                    }
                    else
                    {
                        sql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_APP_RESERVES=0, HOURS_APP_RESERVES={0}", "~HOURS_APP_RESERVES~");
                        dictParams.Add("HOURS_APP_RESERVES", objNode.InnerText);

                    }

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = p_objXmlDocument.SelectSingleNode("//PrinterName");
                    printerName = objNode.InnerText;
                    sql = string.Format("UPDATE CHECK_OPTIONS SET PRINTER_NAME = {0}", "~PRINTER_NAME~");
                    dictParams.Add("PRINTER_NAME", printerName);

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForChecks");
                    paperBinForChecks = Conversion.ConvertStrToInteger(objNode.InnerText);

                    sql = string.Format("UPDATE CHECK_OPTIONS SET CHECK_PAPER_BIN ={0}", "~CHECK_PAPER_BIN~");
                    dictParams.Add("CHECK_PAPER_BIN", paperBinForChecks.ToString());

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForEobs");
                    paperBinForEobs = Conversion.ConvertStrToInteger(objNode.InnerText);

                    sql = string.Format("UPDATE CHECK_OPTIONS SET EOB_PAPER_BIN ={0}", "~EOB_PAPER_BIN~");
                    dictParams.Add("EOB_PAPER_BIN", paperBinForEobs.ToString());

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='MaxPayees']");
                    if (objNode.InnerText.Trim() == "")
                    {

                        objNode.InnerText = "1";
                    }

                    sql = string.Format("UPDATE CHECK_OPTIONS SET MAX_PAYEES={0}", "~MAX_PAYEES~");
                    dictParams.Add("MAX_PAYEES", objNode.InnerText);

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='AccessGrpApprove']");
                    if (string.IsNullOrEmpty(objNode.InnerText))
                    {

                        objNode.InnerText = "1";
                    }

                    sql = string.Format("UPDATE CHECK_OPTIONS SET ALLOW_SUP_GRP_APPROVE={0}", "~ALLOW_SUP_GRP_APPROVE~");
                    dictParams.Add("ALLOW_SUP_GRP_APPROVE", objNode.InnerText);

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='AccessGrpApproveReserve']");
                    if (string.IsNullOrEmpty(objNode.InnerText))
                    {

                        objNode.InnerText = "1";
                    }

                    sql = string.Format("UPDATE CHECK_OPTIONS SET ALLOW_SUP_GRP_APPROVE_RSV={0}", "~ALLOW_SUP_GRP_APPROVE_RSV~");
                    dictParams.Add("ALLOW_SUP_GRP_APPROVE_RSV", objNode.InnerText);

                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();
                    sql = "UPDATE CHECK_OPTIONS SET ZERO_ESCALATION_FUNDS=~ZERO_ESCALATION_FUNDS~, ZERO_ESCALATION_RESERVES=~ZERO_ESCALATION_RESERVES~";
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='ZeroEscalationFunds']");
                    dictParams.Add("ZERO_ESCALATION_FUNDS", objNode.InnerText);
                    objNode = XMLDoc.SelectSingleNode("//form/control[@name='ZeroEscalationReserves']");
                    dictParams.Add("ZERO_ESCALATION_RESERVES", objNode.InnerText);
                    objCommand.CommandText = sql;

                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql, dictParams);
                    objCommand.Parameters.Clear();
                    dictParams.Clear();

                    // objNode = p_objXmlDocument.SelectSingleNode("//form/control[@name='txtMapping']");
                    // arrRecord = objNode.InnerText.Split(",".ToCharArray());
                    XmlNodeList printDistributionChildNodes = p_objXmlDocument.SelectSingleNode("//form/control[@name='lstPrintDistribution']").ChildNodes;
                    List<string> printDistributionList = new List<string>();
                    for (int i = 0; i < printDistributionChildNodes.Count; i++)
                    {
                        if (printDistributionChildNodes[i].Name == "option" && printDistributionChildNodes[i].HasChildNodes)
                        {
                            if (!string.IsNullOrEmpty(printDistributionChildNodes[i].SelectSingleNode("value").InnerText))
                            {
                                printDistributionList.Add(printDistributionChildNodes[i].SelectSingleNode("value").InnerText);
                            }
                        }
                    }

                    arrRecord = string.Join(",", printDistributionList).Split(",".ToCharArray());
                    sql = string.Format("DELETE FROM CHECK_PRINT_OPTIONS");
                    DbWriter objWriter = null;
                    DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sql);
                    for (int i = 0; i < arrRecord.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(arrRecord[i].Trim()))
                        {
                            arrValues = arrRecord[i].Split(new char[] { '|' });
                            distributionType = arrValues[0];
                            printOptions = arrValues[1];
                            objWriter = DbFactory.GetDbWriter(objCommand.Connection.ConnectionString);
                            objWriter.Tables.Add("CHECK_PRINT_OPTIONS");
                            objWriter.Fields.Add("DSTRBN_TYPE_CODE", distributionType);
                            objWriter.Fields.Add("PRINT_OPTION", printOptions);

                            if (DbFactory.GetDatabaseType(objCommand.Connection.ConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                            {
                                int iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(objCommand.Connection.ConnectionString, "SELECT SEQ_CHECK_PRINT_OPTIONS_ROW_ID.NEXTVAL FROM DUAL"));
                                objWriter.Fields.Add("ROW_ID", iRowId);
                            }
                            objWriter.Execute();
                        }
                    }

                    this.SavePaymentNotification();

                    objTran.Commit();
                    using (LocalCache objCache = new LocalCache(m_dsn, m_clientId, localConfig, connectionStrings))
                        GetPrintDistributionDetails(XMLDoc, objCache);
                }
				return XMLDoc;
			}
			catch(RMAppException p_objEx)
            {  
                objTran.Rollback();
                
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
                objTran.Rollback();
                
				throw new RMAppException(Globalization.GetString("CheckOptions.Save.Error", m_clientId),p_objEx);
			}
			finally
			{
				objXmlNodeList = null;
				objNode=null;
				arrValues=null;
                dictParams.Clear();
                objCommand = null;
                objTran = null;
			}
		}

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument GetScheduleDates(XmlDocument p_objXmlDocument)
        {
            string dsnId = m_dsnId;
            string secureDSN = m_secureDSN;
            XmlElement objElm;
            string strRowID = string.Empty;
            string values = string.Empty;
            XmlNode objNode = null;
            DbReader objRead = null;
            StringBuilder sbSql = null;
            XMLDoc = p_objXmlDocument;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowID']");
                if (objElm != null)
                    strRowID = objElm.InnerText;
                if (!string.IsNullOrEmpty(strRowID))
                {
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT * FROM SCHEDULED_DATES where SCHEDULE_ROW_ID=" + strRowID);
                    using (objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString()))
                    {
                        if (objRead.Read())
                        {
                            values = objRead.GetValue("SCHEDULE_DATE").ToString();

                            objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ScheduleDate']");
                            if (objNode != null)
                            {
                                objNode.InnerText = Conversion.GetDBDateFormat(values, "d");
                            }
                            values = objRead.GetValue("SCHEDULE_DESCRIPTION").ToString();
                            objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Description']");
                            if (objNode != null)
                            {
                                objNode.InnerText = values;
                            }
                        }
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
                throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_clientId), p_objEx);
            }
        }

        /// <summary>
        /// Function to get schedule list.
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument GetScheduleDateList(XmlDocument p_objXmlDocument)
        {
            this.XMLDoc = p_objXmlDocument;
            XmlElement objElement = null;
            try
            {
                XmlElement objParent = (XmlElement)this.XMLDoc.SelectSingleNode("//form/NotifySchedule");
                XmlElement xScheduleDate = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule");
                XmlElement scheduleDateNode = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule/ScheduleDateId");
                int scheduleDateId = string.IsNullOrEmpty(scheduleDateNode.InnerText) ? 0 : Conversion.ConvertStrToInteger(scheduleDateNode.InnerText);
                if (xScheduleDate != null)
                {
                    xScheduleDate.RemoveAll();
                }

                objElement = (XmlElement)p_objXmlDocument.CreateElement("ScheduleDate");
                objParent.AppendChild(objElement);
                XmlElement objLstRow = p_objXmlDocument.CreateElement("listhead");
                XmlElement objRowTxt = p_objXmlDocument.CreateElement("Date");
                objRowTxt.SetAttribute("colname", "Date");
                objRowTxt.InnerText = "Date";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("Description");
                objRowTxt.SetAttribute("colname", "Description");
                objRowTxt.InnerText = "Description";
                objLstRow.AppendChild(objRowTxt);
                objElement.AppendChild(objLstRow);

                StringBuilder sbSql = new StringBuilder();
                this.dictParams.Clear();
                if (scheduleDateId > 0)
                {
                    sbSql.Append(" SELECT * FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID = ~scheduleId~");
                    this.dictParams.Add("scheduleId", scheduleDateId.ToString());
                }
                else
                {
                    sbSql.Append(" SELECT * FROM SCHEDULED_DATES ");
                }

                LocalCache objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
                using (var objDbReader = DbFactory.ExecuteReader(this.ConnectString, sbSql.ToString(), this.dictParams))
                {
                    this.dictParams.Clear();
                    while (objDbReader.Read())
                    {
                        objLstRow = p_objXmlDocument.CreateElement("Schedule1");
                        string sValues = Conversion.ConvertObjToStr(objDbReader.GetValue("Schedule_Date"));
                        objRowTxt = p_objXmlDocument.CreateElement("date");
                        objRowTxt.InnerText = Conversion.GetUIDate(sValues, this.LangCode.ToString(), this.m_clientId, this.localConfig, this.connectionStrings);
                        objLstRow.AppendChild(objRowTxt);

                        sValues = Conversion.ConvertObjToStr(objDbReader.GetValue("Schedule_Description"));

                        objRowTxt = p_objXmlDocument.CreateElement("description");
                        objRowTxt.InnerText = sValues;
                        objLstRow.AppendChild(objRowTxt);
                        objRowTxt = p_objXmlDocument.CreateElement("scheduleId");
                        objRowTxt.InnerText = Conversion.ConvertObjToStr(objDbReader.GetValue("SCHEDULE_ROW_ID"));
                        objLstRow.AppendChild(objRowTxt);
                        objElement.AppendChild(objLstRow);
                    }
                }

                return this.XMLDoc;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", this.m_clientId), p_objEx);
            }
        }

        #endregion

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlIn">Xml containing the Parameters for the function</param>
        /// <param name="UserId" >It will current user login NAme</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public void SaveSchedule(XmlDocument p_objXmlIn,string  UserId,string lang_Code)
        {
                   
            XMLDoc = p_objXmlIn;
			XmlNode objNode=null;
			string sql = string.Empty;
            string userid = UserId;
            try
            {
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleDate");
                string scheduleDate = objNode.InnerText;
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleDescription");
                string scheduleDes = objNode.InnerText.Trim();
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleId");
                int scheduleId = Convert.ToInt32(objNode.InnerText);
                string addedOn = Conversion.ToDbDateTime(System.DateTime.Now);
                string dateFormat = Conversion.GetDateFormatForLanguageCode(lang_Code, m_clientId, localConfig, connectionStrings);
                scheduleDate = Conversion.ToDbDateTime(DateTime.ParseExact(scheduleDate, dateFormat, null));
                string updatedOn = addedOn;
                scheduleDate = scheduleDate.Substring(0, 8);


                sql = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";

                int nextScheduleId = Convert.ToInt32(DbFactory.ExecuteScalar(base.ConnectString, sql.ToString()));

                if (scheduleId != -1)
                {
                    sql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID=" + scheduleId;
                }
                else
                {
                    sql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_DATE='" + scheduleDate + "' AND SCHEDULE_DESCRIPTION='" + scheduleDes + "'";
                }

                int recCount = Convert.ToInt32(DbFactory.ExecuteScalar(base.ConnectString, sql.ToString()));

                if (recCount > 0)
                {
                    sql = "UPDATE SCHEDULED_DATES SET SCHEDULE_DESCRIPTION='" + scheduleDes + "',";
                    sql = sql + " SCHEDULE_DATE='" + scheduleDate + "',";
                    sql = sql + "UPDATED_BY_USER='" + userid + "',";
                    sql = sql + "DTTM_RCD_LAST_UPD='" + updatedOn + "'";

                    if (scheduleId != -1)
                    {
                        sql = sql + " WHERE SCHEDULE_ROW_ID=" + scheduleId;
                    }
                    else
                    {
                        sql = sql + " WHERE SCHEDULE_DATE='" + scheduleDate + "'";
                    }
                    DbFactory.ExecuteNonQuery(base.ConnectString, sql);
                }
                else
                {
                    sql = "INSERT INTO SCHEDULED_DATES(SCHEDULE_ROW_ID,SCHEDULE_DATE,SCHEDULE_DESCRIPTION,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,ADDED_BY_USER,UPDATED_BY_USER)";
                    sql = sql + "values (" + nextScheduleId + ",'" + scheduleDate + "','" + scheduleDes + "','" + addedOn + "',' ','" + userid + "',' ')";

                    ArrayList alQuery = new ArrayList();
                    alQuery.Add(sql);
                    sql = "UPDATE GLOSSARY SET NEXT_UNIQUE_ID=" + (nextScheduleId + 1) + " WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";
                    alQuery.Add(sql);
                    base.Save(alQuery);
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.SaveSchedule.Error", m_clientId), p_objEx);
            }
        }

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlIn">Xml containing the Parameters for the function</param>
        
        public void DeleteSchedule(XmlDocument p_objXmlIn)
        {
            XMLDoc = p_objXmlIn;
            try
            {
                string schedueId = XMLDoc.SelectSingleNode("//SetCriteria/ScheduleId").InnerText;
                string sql = "DELETE FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID=" + schedueId;
                DbFactory.ExecuteNonQuery(base.ConnectString, sql);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.DeleteSchedule.Error", m_clientId), p_objEx);
            }
            finally
            {
                XMLDoc = null;
            }
        }

        /// <summary>
        /// Function Gets data to populate Screen.
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function.</param>
        public XmlDocument GetFinancialKeys(XmlDocument p_objXmlDocument)
        {
            this.XMLDoc = p_objXmlDocument;
            this.GetFinancialKeySetup();
            return this.XMLDoc;
        }

        private void GetSystemSettings(XmlDocument p_objXmlDocument)
        {
            SysSettings objSettings = new SysSettings(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            foreach (string sPropertyName in this.arrSystemFields.Keys)
            {
                XmlElement objXmlElement = (XmlElement)p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                if (objXmlElement != null)
                {
                    string sValue = objSettings.RetrieveSystemSettings(this.arrSystemFields[sPropertyName].ToString());
                    string sControlType = objXmlElement.GetAttribute("type").ToLower();
                    switch (sControlType)
                    {
                        case "checkbox":
                            objXmlElement.InnerText = Conversion.ConvertStrToBool(sValue) ? "True" : string.Empty;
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
                            objXmlElement.InnerText = UTILITY.GetCode(sValue, this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
                            break;
                        case "orgh":
                            objXmlElement.SetAttribute("codeid", sValue);
                            objXmlElement.InnerText = UTILITY.GetOrg(sValue, this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
                            break;
                        default:
                            objXmlElement.InnerText = sValue;
                            break;
                    }
                }
            }
        }

        private void GetFundSettings()
        {
            XmlNodeList objNodeList = null;
            string sSQL = string.Empty;
            string tableName = "SYS_PARMS";
            try
            {
                if (this.KeyFieldValue == 0)
                {
                    this.KeyFieldValue = this.GetKeyFieldValue();
                }

                if (tableName != string.Empty && tableName != null)
                {
                    if (this.KeyFieldValue == 0)
                    {
                        sSQL = string.Format("SELECT * FROM {0}", tableName);
                    }
                    else
                    {
                        sSQL = string.Format("SELECT * FROM {0} WHERE {1} = {2}", tableName, this.KeyField, this.KeyFieldValue);
                    }

                    using (var reader = DbFactory.ExecuteReader(this.ConnectString, sSQL))
                    {
                        while (reader.Read())
                        {
                            foreach (string sName in this.m_FieldList.Keys)
                            {
                                if (Enumerable.Range(0, this.fundFields.GetLength(0)).Any(i => this.fundFields[i, 0] == sName))
                                {
                                    objNodeList = this.XMLDoc.GetElementsByTagName("control");
                                    foreach (XmlElement objXmlElement in objNodeList)
                                    {
                                        if (objXmlElement.GetAttribute("name") == sName && Enumerable.Range(0, reader.FieldCount).Select(i => reader.GetName(i)).Contains(this.m_FieldList[sName].ToString()))
                                        {
                                            objXmlElement.InnerText = reader[this.m_FieldList[sName].ToString()].ToString();
                                            if (objXmlElement.GetAttribute("type").ToLower() == "checkbox")
                                            {
                                                objXmlElement.InnerText = (objXmlElement.InnerText.Equals("-1") || objXmlElement.InnerText.Equals("1")) ? "True" : string.Empty;
                                            }

                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                this.LoadChildXml();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void GetFinancialKeySetup()
        {
            bool bHasFinancialSetUp = false;
            try
            {
                string sPageID = Globalization.GetPageId("FinancialKeySetup.aspx", this.m_clientId);
                LocalCache objLocalCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);

                SysSettings objSettings = new SysSettings(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
                XmlElement objXMLElement = (XmlElement)this.XMLDoc.SelectSingleNode("//FinancialKeyList");

                XmlElement objXMLChildElement = (XmlElement)objXMLElement.SelectSingleNode("listhead");
                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewElement("header"), true));
                objXMLChildElement = (XmlElement)objXMLChildElement.SelectSingleNode("header");
                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("lobColumn", this.GetMLHeaderText("lblgridLOB", sPageID)), true));
                if (this.GetFinancialKeyFilter())
                {
                    objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("financialCriteriaColumn", this.GetMLHeaderText("lblgridpolicylob", sPageID)), true));
                }
                else
                {
                    objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("financialCriteriaColumn", this.GetMLHeaderText("lblgridclaimtype", sPageID)), true));
                }

                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useClaimaintColumn", this.GetMLHeaderText("IncClaimant", sPageID)), true));
                if (objSettings.UsePolicyInterface)
                {
                    objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("usePolicyCoverageColumn", this.GetMLHeaderText("IncPolCov", sPageID)), true));

                    objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useLossTypeColumn", this.GetMLHeaderText("IncLossType", sPageID)), true));
                }

                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useReserveTypeColumn", this.GetMLHeaderText("IncReserveType", sPageID)), true));

                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useSubreserveTypeColumn", this.GetMLHeaderText("IncReserveSubType", sPageID)), true));
                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("rowId", "rowid"), true));
                objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("hasReserve", "hasreserve"), true));

                int iCounter = 0;
                string sSQL = "SELECT * FROM FINANCIAL_KEY ORDER BY ROW_ID DESC";
                using (var objDbReader = DbFactory.GetDbReader(this.ConnectString, sSQL))
                {
                    while (objDbReader.Read())
                    {
                        int iCodeId = 0;
                        string sShortCode = string.Empty;
                        string sDesc = string.Empty;
                        string sDisplayText = string.Empty;
                        objXMLChildElement = (XmlElement)this.XMLDoc.ImportNode(this.GetNewElement("option"), false);

                        bHasFinancialSetUp = true;
                        iCodeId = Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), this.m_clientId);

                        objLocalCache.GetCodeInfo(iCodeId, ref sShortCode, ref sDesc);
                        sDisplayText = sShortCode + " - " + sDesc;
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("lobColumn", sDisplayText), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("lob", iCodeId.ToString()), true));

                        iCodeId = this.GetFinancialKeyFilter() ? Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), this.m_clientId) : Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), this.m_clientId);
                        if (iCodeId == -1)
                        {
                            sDisplayText = this.GetMLHeaderText("default", sPageID);
                        }
                        else
                        {
                            objLocalCache.GetCodeInfo(iCodeId, ref sShortCode, ref sDesc);
                            sDisplayText = sShortCode + " - " + sDesc;
                        }

                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("financialCriteriaColumn", sDisplayText), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("financialCriteria", iCodeId.ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useClaimaint", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_CLAIMANT"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useClaimaintColumn", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_CLAIMANT"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useReserveType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVTYPE"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useReserveTypeColumn", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVTYPE"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useSubreserveType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVSUBTYPE"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useSubreserveTypeColumn", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_RSVSUBTYPE"), this.m_clientId).ToString()), true));
                        if (objSettings.UsePolicyInterface)
                        {
                            objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("usePolicyCoverage", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_POL_COVERAGE"), this.m_clientId).ToString()), true));
                            objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useLossType", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_LOSS_TYPE"), this.m_clientId).ToString()), true));
                            objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("usePolicyCoverageColumn", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_POL_COVERAGE"), this.m_clientId).ToString()), true));
                            objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("useLossTypeColumn", Conversion.ConvertObjToBool(objDbReader.GetValue("INC_LOSS_TYPE"), this.m_clientId).ToString()), true));
                        }

                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("rowId", Conversion.ConvertObjToInt(objDbReader.GetValue("ROW_ID"), this.m_clientId).ToString()), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("hasReserve", this.HasClaimCreated(Conversion.ConvertObjToInt(objDbReader.GetValue("POLICY_LOB"), this.m_clientId), Conversion.ConvertObjToInt(objDbReader.GetValue("CLAIM_TYPE"), this.m_clientId), this.GetFinancialKeyFilter(), Conversion.ConvertObjToInt(objDbReader.GetValue("LOB_CODE"), this.m_clientId)).ToString()), true));

                        objXMLElement.AppendChild(objXMLChildElement);
                    }
                }
                
                objXMLElement = (XmlElement)this.XMLDoc.SelectSingleNode("form");
                objXMLChildElement = (XmlElement)this.XMLDoc.ImportNode(this.GetNewElement("HasFinancialSetUp"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("HasFinancialSetUp");
                objXMLElement.InnerText = bHasFinancialSetUp.ToString();

                objXMLElement = (XmlElement)this.XMLDoc.SelectSingleNode("form");
                objXMLChildElement = (XmlElement)this.XMLDoc.ImportNode(this.GetNewElement("FilterfinancialkeywithPolicyLOB"), false);
                objXMLElement.AppendChild(objXMLChildElement);
                objXMLElement = (XmlElement)objXMLElement.SelectSingleNode("FilterfinancialkeywithPolicyLOB");
                objXMLElement.InnerText = Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(this.ConnectString, "SELECT STR_PARM_VALUE FROM  PARMS_NAME_VALUE WHERE PARM_NAME='FINANCIAL_KEY_FILTER'"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveFundSettings()
        {
            XmlNodeList objXmlNodeList = null;
            string sControlType = string.Empty;
            string sSql = string.Empty;
            string sFieldNames = string.Empty;
            string sFieldValues = string.Empty;
            DbConnection objConn = null;
            LocalCache objCache = null;
            DbWriter writer = null;
            string sFieldName, sFieldValue;
            string tableName = "SYS_PARMS";
            string whereClause = string.Empty;
            try
            {
                objConn = DbFactory.GetDbConnection(this.ConnectString);
                writer = DbFactory.GetDbWriter(objConn);
                writer.Tables.Add(tableName);
                objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);

                objXmlNodeList = this.XMLDoc.GetElementsByTagName("control");
                this.KeyFieldValue = this.GetKeyFieldValue();
                if (this.KeyFieldValue > 0 || this.m_sKeyFieldValue != string.Empty)
                {
                    foreach (XmlElement objXmlElement in objXmlNodeList)
                    {
                        if (Enumerable.Range(0, this.fundFields.GetLength(0)).Any(i => this.fundFields[i, 0] == objXmlElement.GetAttribute("name")))
                        {
                            if (!this.m_FieldList.ContainsField(objXmlElement.GetAttribute("name")))
                            {
                                continue;
                            }

                            if (this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() != this.KeyField)
                            {
                                if (this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() != this.KeyField)
                                {
                                    sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
                                    switch (sControlType)
                                    {
                                        case "radio":
                                        case "combobox":
                                            sFieldValue = objXmlElement.GetAttribute("value").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("value");
                                            break;
                                        case "chckbox":
                                            objXmlElement.InnerText = (objXmlElement.InnerText != null) ? (Conversion.ConvertStrToBool(objXmlElement.InnerText) ? "-1" : "0") : "0";
                                            sFieldValue = objXmlElement.InnerText;
                                            break;
                                        case "date":
                                            sFieldValue = Conversion.GetDate(objXmlElement.InnerText);
                                            break;
                                        case "time":
                                            sFieldValue = Conversion.GetTime(objXmlElement.InnerText);
                                            break;
                                        case "code":
                                            sFieldValue = objXmlElement.GetAttribute("codeid");
                                            break;
                                        case "orgh":
                                            sFieldValue = objXmlElement.GetAttribute("codeid");
                                            break;
                                        case "numeric":
                                            sFieldValue = objXmlElement.InnerText == string.Empty ? "0" : objXmlElement.InnerText;
                                            break;
                                        default:
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;
                                            break;
                                    }

                                    sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
                                    writer.Fields.Add(sFieldName, sFieldValue);
                                }
                            }
                        }
                    }

                    if (writer.Fields.Count > 0)
                    {
                        writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                        this.WhereClause = string.Format("{0}={1}", this.KeyField, this.KeyFieldValue);

                        if (this.m_sWhereClause != string.Empty)
                        {
                            this.WhereClause = (this.WhereClause.Length > 0) ? (this.WhereClause + " AND " + this.m_sWhereClause) : this.m_sWhereClause;
                        }

                        writer.Where.Add(this.WhereClause);
                    }
                }
                else
                {
                    this.KeyFieldValue = Claims.Common.Utilities.GetNextUID(this.ConnectString, tableName, this.m_clientId);
                    foreach (XmlElement objXmlElement in objXmlNodeList)
                    {
                        if (Enumerable.Range(0, this.fundFields.GetLength(0)).Any(i => this.fundFields[i, 0] == objXmlElement.GetAttribute("name")))
                        {
                            if (!this.m_FieldList.ContainsField(objXmlElement.GetAttribute("name")))
                            {
                                continue;
                            }

                            if (this.m_FieldList[objXmlElement.GetAttribute("name")] != null)
                            {
                                if (this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() == this.KeyField)
                                {
                                    sFieldName = Convert.ToString(this.m_FieldList[objXmlElement.GetAttribute("name")]);
                                    sFieldValue = Convert.ToString(this.KeyFieldValue);
                                    writer.Fields.Add(sFieldName, sFieldValue);
                                }
                                else if (objXmlElement.InnerText.Trim() != string.Empty)
                                {
                                    sControlType = objXmlElement.GetAttribute("type").Trim().ToLower();
                                    switch (sControlType)
                                    {
                                        case "radio":
                                        case "combobox":
                                            sFieldValue = objXmlElement.GetAttribute("value").ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("value");
                                            break;
                                        case "checkbox":
                                            objXmlElement.InnerText = (objXmlElement.InnerText != null) ? (Conversion.ConvertStrToBool(objXmlElement.InnerText) ? "-1" : "0") : "0";
                                            sFieldValue = objXmlElement.InnerText;
                                            break;
                                        case "date":
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : Conversion.GetDate(objXmlElement.InnerText);
                                            break;
                                        case "time":
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : Conversion.GetTime(objXmlElement.InnerText);
                                            break;
                                        case "code":
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");
                                            break;
                                        case "orgh":
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.GetAttribute("codeid");
                                            break;
                                        default:
                                            sFieldValue = objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText;
                                            break;
                                    }

                                    sFieldName = this.m_FieldList[objXmlElement.GetAttribute("name")].ToString();
                                    writer.Fields.Add(sFieldName, sFieldValue);
                                }
                            }
                        }

                        if (writer.Fields.Count > 0)
                        {
                            writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
                        }
                    }
                }

                if (writer.Fields.Count > 0)
                {
                    writer.Execute();
                }

                objCache.RemoveAnyKeyFromCache("SYSINF_ORACLE_CASE_INS");
            }
            finally
            {
                objXmlNodeList = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }

                if (objConn != null)
                {
                    objConn.Dispose();
                    objConn = null;
                }
            }
        }

        private void SaveSystemSettings(XmlDocument p_objXmlDocument)
        {
            SysSettings objSettings = new SysSettings(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            try
            {
                foreach (string sPropertyName in this.arrSystemFields.Keys)
                {
                    XmlNode objNode = p_objXmlDocument.SelectSingleNode("//SystemSettings/group/displaycolumn/systemcontrol[@name ='" + sPropertyName + "']");
                    if (objNode != null)
                    {
                        string sControlType = ((XmlElement)objNode).GetAttribute("type").Trim().ToLower();
                        string sValue;
                        switch (sControlType)
                        {
                            case "radio":
                            case "combobox":
                                sValue = ((XmlElement)objNode).GetAttribute("value").ToUpper() == "NULL" ? "null" : ((XmlElement)objNode).GetAttribute("value");
                                break;
                            case "checkbox":
                                objNode.InnerText = (objNode.InnerText != null) ? (Conversion.ConvertStrToBool(objNode.InnerText) ? "-1" : "0") : "0";
                                sValue = objNode.InnerText;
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
                                sValue = objNode.InnerText == string.Empty ? "0" : objNode.InnerText;
                                break;
                            default:
                                sValue = objNode.InnerText.ToUpper() == "NULL" ? "null" : objNode.InnerText;
                                break;
                        }

                        objSettings.AssignSystemSettings(this.arrSystemFields[sPropertyName].ToString(), sValue);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("CheckOptions.Save.Error", this.m_clientId));
                    }
                }

                objSettings.SaveSystemSettings();
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }
        }

        private XmlElement GetNewElement(string p_sNodeName)
        {
            XmlElement objXMLElement;
            objXMLElement = this.XMLDoc.CreateElement(p_sNodeName);
            return objXMLElement;
        }

        private XmlElement GetNewEleWithValue(string p_sNewNodeName, string p_sNodeValue)
        {
            XmlElement objXMLElement;
            objXMLElement = this.XMLDoc.CreateElement(p_sNewNodeName);
            objXMLElement.InnerText = p_sNodeValue;
            return objXMLElement;
        }

        private string GetMLHeaderText(string key, string sPageID)
        {
            try
            {
                string userLangCode = this.LangCode.ToString();
                if (userLangCode == "0")
                {
                    // set base lang code as user lang code if it is not defined
                    userLangCode = RMConfigurationManager.GetAppSetting(this.localConfig, "RMABaseLangCodeWithCulture").Split('|')[0].ToString();
                }

                return CommonFunctions.FilterBusinessMessage(Globalization.GetLocalResourceString(key, 0, sPageID, this.m_clientId), this.localConfig);
            }
            catch (Exception objException)
            {
                throw objException;
            }
        }

        private bool GetFinancialKeyFilter()
        {
            try
            {
                return Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(this.ConnectString, "SELECT STR_PARM_VALUE FROM  PARMS_NAME_VALUE WHERE PARM_NAME='FINANCIAL_KEY_FILTER'"), this.m_clientId);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private bool HasClaimCreated(int iPolicyLOB, int iClaimType, bool bUsePolicyLOBFilter, int iLOB)
        {
            string sSQL = string.Empty;
            int iRecordCount = 0;
            try
            {
                if (bUsePolicyLOBFilter)
                {
                    sSQL = iPolicyLOB < 0 ? "SELECT COUNT(CLAIM_ID)	 FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB : "SELECT COUNT( CLAIM_ID	) FROM CLAIM CL WHERE CL.LINE_OF_BUS_CODE=" + iLOB + " AND  CL.POLICY_LOB_CODE= " + iPolicyLOB;
                }
                else
                {
                    sSQL = iClaimType < 0 ? "SELECT COUNT( CLAIM_ID)	 FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB : "SELECT COUNT( CLAIM_ID	) FROM CLAIM CL WHERE  CL.LINE_OF_BUS_CODE=" + iLOB + " AND CL.CLAIM_TYPE_CODE= " + iClaimType;
                }

                iRecordCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.ConnectString, sSQL), this.m_clientId);
                if (iRecordCount > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private void GetLOB(int iCodeID)
        {
            SysSettings objSettings = new SysSettings(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            LocalCache objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            DataSet objDs = UTILITY.GetCodeList(objCache.GetTableId("LINE_OF_BUSINESS").ToString(), this.ConnectString, this.m_clientId);
            if (objDs.Tables[0] != null)
            {
                XmlElement objFormXMLElement = (XmlElement)this.XMLDoc.SelectSingleNode("form");
                XmlElement objXMLChildElement = (XmlElement)this.XMLDoc.ImportNode(this.GetNewElement("GetLOBs"), false);
                objFormXMLElement.AppendChild(objXMLChildElement);
                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    bool bAddLOB = false;
                    if ((iCodeID > 0) && (Conversion.ConvertObjToInt(dr["CODE_ID"], this.m_clientId) == iCodeID))
                    {
                        bAddLOB = true;
                    }
                    else if (iCodeID == 0)
                    {
                        switch (Conversion.ConvertObjToStr(dr["SHORT_CODE"]))
                        {
                            case "GC":
                                if (objSettings.UseGCLOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "DI":
                                if (objSettings.UseDILOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "PC":
                                if (objSettings.UsePCLOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "VA":
                                if (objSettings.UseVALOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "WC":
                                if (objSettings.UseWCLOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "HC":
                                if (objSettings.UseHCLOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                            case "LC":
                                if (objSettings.UseLCLOB)
                                {
                                    bAddLOB = true;
                                }

                                break;
                        }
                    }

                    if (bAddLOB)
                    {
                        XmlElement objXmlElement = this.XMLDoc.CreateElement("LOBData");
                        objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                        objXmlElement.SetAttribute("label", Conversion.ConvertObjToStr(dr["SHORT_CODE"]) + "- " + Conversion.ConvertObjToStr(dr["CODE_DESC"]));
                        this.XMLDoc.SelectSingleNode("//GetLOBs").AppendChild(objXmlElement);
                    }
                }
            }

            // Get Data
            XmlElement objDataElement = this.XMLDoc.CreateElement("GetData");
            objDataElement.AppendChild(this.XMLDoc.CreateElement("GetPolicyLOBs"));
            XmlElement objChildElement = this.XMLDoc.CreateElement("SelectedLOB");
            objChildElement.InnerText = this.XMLDoc.SelectSingleNode("//GetLOBs").FirstChild?.Attributes["value"].Value;
            objDataElement.AppendChild(objChildElement);
            objDataElement.AppendChild(this.XMLDoc.CreateElement("GetClaimTypes"));
            objDataElement.AppendChild(this.XMLDoc.CreateElement("UsePolicyLOBFilter"));
            objDataElement.AppendChild(this.XMLDoc.CreateElement("DefaultKeyDefined"));
            objDataElement.AppendChild(this.XMLDoc.CreateElement("UsePSI"));
            this.XMLDoc.SelectSingleNode("form").AppendChild(objDataElement);

            if (this.GetFinancialKeyFilter())
            {
                this.GetPolicyLOB(0, Conversion.ConvertStrToInteger(this.XMLDoc.SelectSingleNode("//SelectedLOB").InnerText));
            }
            else
            {
                this.GetClaimType(0, Conversion.ConvertStrToInteger(this.XMLDoc.SelectSingleNode("//SelectedLOB").InnerText));
            }

            this.XMLDoc.SelectSingleNode("//UsePolicyLOBFilter").InnerText = this.GetFinancialKeyFilter().ToString();
            this.XMLDoc.SelectSingleNode("//DefaultKeyDefined").InnerText = this.IsDefaultKeyDefined(Conversion.ConvertStrToInteger(this.XMLDoc.SelectSingleNode("//SelectedLOB").InnerText)).ToString();
            this.XMLDoc.SelectSingleNode("//UsePSI").InnerText = objSettings.UsePolicyInterface.ToString();
        }

        private void GetPolicyLOB(int iCodeId, int iLOB)
        {
            LocalCache objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            try
            {
                XmlElement objXmlElement;
                if (iCodeId >= 0)
                {
                    DbConnection objconn = DbFactory.GetDbConnection(this.ConnectString);
                    string sSQL = "SELECT DISTINCT CODES.CODE_ID FROM GLOSSARY, CODES WHERE GLOSSARY.SYSTEM_TABLE_NAME='POLICY_CLAIM_LOB' " +
                        " AND CODES.TABLE_ID= GLOSSARY.TABLE_ID AND  CODES.DELETED_FLAG <> -1 ";
                    if (iCodeId > 0)
                    {
                        sSQL = sSQL + " AND CODES.CODE_ID=" + iCodeId;
                    }
                    else
                    {
                        if (objconn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT NVL( POLICY_LOB_CODE,0) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + ") ";
                            sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT POLICY_LOB FROM FINANCIAL_KEY WHERE POLICY_LOB <> -1 AND LOB_CODE=" + iLOB + ") ";
                        }
                        else
                        {
                            sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT ISNULL( POLICY_LOB_CODE,0) FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + " ) ";
                            sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT POLICY_LOB FROM FINANCIAL_KEY WHERE POLICY_LOB <> -1 AND LOB_CODE=" + iLOB + ") ";
                        }
                    }

                    using DbReader objRdr = DbFactory.GetDbReader(this.ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        objXmlElement = this.XMLDoc.CreateElement("PolicyLOBData");
                        string sShortCode = string.Empty;
                        string sCodeDesc = string.Empty;
                        objCache.GetCodeInfo(Conversion.ConvertObjToInt(objRdr.GetValue(0), this.m_clientId), ref sShortCode, ref sCodeDesc, this.LangCode);
                        objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objRdr.GetValue(0)));
                        objXmlElement.SetAttribute("label", sShortCode + "- " + sCodeDesc);
                        this.XMLDoc.SelectSingleNode("//GetPolicyLOBs").AppendChild(objXmlElement);
                    }
                }
                else
                {
                    objXmlElement = this.XMLDoc.CreateElement("PolicyLOBData");
                    objXmlElement.SetAttribute("value", iCodeId.ToString());
                    objXmlElement.SetAttribute("label", this.GetMLHeaderText("default", Globalization.GetPageId("FinancialKeySetup.aspx", this.m_clientId)));
                    this.XMLDoc.SelectSingleNode("//GetPolicyLOBs").AppendChild(objXmlElement);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private void GetClaimType(int iCodeID, int iLOB)
        {
            LocalCache objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings);
            try
            {
                XmlElement objXmlElement;
                if (iCodeID >= 0)
                {
                    string sSQL = "SELECT DISTINCT CODES.CODE_ID FROM GLOSSARY, CODES " +
               "WHERE   GLOSSARY.SYSTEM_TABLE_NAME='CLAIM_TYPE' AND CODES.TABLE_ID= GLOSSARY.TABLE_ID AND  CODES.DELETED_FLAG <> -1 ";
                    if (iCodeID > 0)
                    {
                        sSQL = sSQL + " AND CODES.CODE_ID=" + iCodeID;
                    }
                    else
                    {
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT DISTINCT CLAIM_TYPE_CODE FROM CLAIM WHERE LINE_OF_BUS_CODE=" + iLOB + " ) ";
                        sSQL = sSQL + " AND CODES.CODE_ID NOT IN ( SELECT CLAIM_TYPE FROM FINANCIAL_KEY WHERE CLAIM_TYPE <> -1 AND LOB_CODE=" + iLOB + ") ";
                    }

                    using DbReader objRdr = DbFactory.GetDbReader(this.ConnectString, sSQL);
                    while (objRdr.Read())
                    {
                        string sShortCode = string.Empty;
                        string sCodeDesc = string.Empty;
                        objCache.GetCodeInfo(Conversion.ConvertObjToInt(objRdr.GetValue(0), this.m_clientId), ref sShortCode, ref sCodeDesc, this.LangCode);
                        objXmlElement = this.XMLDoc.CreateElement("ClaimTypeData");
                        objXmlElement.SetAttribute("value", Conversion.ConvertObjToStr(objRdr.GetValue(0)));
                        objXmlElement.SetAttribute("label", sShortCode + "- " + sCodeDesc);
                        this.XMLDoc.SelectSingleNode("//GetClaimTypes").AppendChild(objXmlElement);
                    }
                }
                else
                {
                    objXmlElement = this.XMLDoc.CreateElement("ClaimTypeData");
                    objXmlElement.SetAttribute("value", iCodeID.ToString());
                    objXmlElement.SetAttribute("label", this.GetMLHeaderText("default", Globalization.GetPageId("FinancialKeySetup.aspx", this.m_clientId)));
                    this.XMLDoc.SelectSingleNode("//GetClaimTypes").AppendChild(objXmlElement);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private bool IsDefaultKeyDefined(int lob)
        {
            int irowid = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.ConnectString, "SELECT ROW_ID FROM FINANCIAL_KEY WHERE LOB_CODE=" + lob + " AND ( (CLAIM_TYPE =-1) OR (POLICY_LOB=-1) )"), this.m_clientId);
            if (irowid > 0)
            {
                return true;
            }

            return false;
        }

        private void GetPaymentNotificationList()
        {
            DbReader objRdr;
            Dictionary<int, string> dictNotifyPeriod = new Dictionary<int, string>();
            Dictionary<int, string> dictDateCriteria = new Dictionary<int, string>();
            using (LocalCache objCache = new LocalCache(this.ConnectString, this.m_clientId, this.localConfig, this.connectionStrings))
            {
                using (objRdr = DbFactory.GetDbReader(this.ConnectString, "SELECT * FROM PAY_NOTIFY_USERS"))
                {
                    while (objRdr.Read())
                    {
                        XmlElement objXMLChildElement = (XmlElement)this.XMLDoc.ImportNode(this.GetNewElement("User"), false);
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("paymentRowId", Conversion.ConvertObjToStr(objRdr.GetValue("RECORD_ID"))), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("userId", Conversion.ConvertObjToStr(objRdr.GetValue("USER_ID"))), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("userName", objCache.GetSystemUserFullName(objRdr.GetInt16("USER_ID"), this.connectionStrings.RMXSecurity)), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("lobCode", Conversion.ConvertObjToStr(objRdr.GetValue("LINE_OF_BUS_CODE"))), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("lineOfBusiness", objCache.GetShortCode(objRdr.GetInt16("LINE_OF_BUS_CODE")) + " - " + objCache.GetCodeDesc(objRdr.GetInt16("LINE_OF_BUS_CODE"))), true));

                        int notifyType = objRdr.GetInt16("NOTIFY_TYPE");
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("notifyPeriodId", Conversion.ConvertObjToStr(notifyType % 10)), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("notifyPeriod", string.Empty), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("criteriaDateId", Conversion.ConvertObjToStr(notifyType / 10 * 10)), true));
                        objXMLChildElement.AppendChild(this.XMLDoc.ImportNode(this.GetNewEleWithValue("criteriaDate", string.Empty), true));
                        this.XMLDoc.SelectSingleNode("//NotifyUsers/PaymentNotification").AppendChild(objXMLChildElement);
                    }
                }
            }
        }

        private void SavePaymentNotification()
        {
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            string countsql = "DELETE FROM PAY_NOTIFY_USERS";
            DbFactory.ExecuteNonQuery(this.ConnectString, countsql);
            XmlNodeList userNodeList = this.XMLDoc.SelectNodes("//NotifyUsers/PaymentNotification/User");
            foreach (XmlElement objXmlElement in userNodeList)
            {
                int recordId = Claims.Common.Utilities.GetNextUID(this.ConnectString, "PAY_NOTIFY_USERS", this.m_clientId);
                string insertQuery = string.Format("INSERT INTO PAY_NOTIFY_USERS(RECORD_ID,USER_ID,LINE_OF_BUS_CODE,NOTIFY_TYPE) VALUES({0},{1},{2},{3})", "~RECORD_ID~", "~USER_ID~", "~LINE_OF_BUS_CODE~", "~NOTIFY_TYPE~");
                dictParams.Add("RECORD_ID", recordId);
                dictParams.Add("USER_ID", Conversion.ConvertObjToInt(objXmlElement.SelectSingleNode("userId").InnerText, this.m_clientId));
                dictParams.Add("LINE_OF_BUS_CODE", Conversion.ConvertObjToInt(objXmlElement.SelectSingleNode("lobCode").InnerText, this.m_clientId));
                dictParams.Add("NOTIFY_TYPE", Conversion.ConvertObjToInt(objXmlElement.SelectSingleNode("notifyPeriodId").InnerText, this.m_clientId) + Conversion.ConvertObjToInt(objXmlElement.SelectSingleNode("criteriaDateId").InnerText, this.m_clientId));
                DbFactory.ExecuteNonQuery(this.ConnectString, insertQuery, dictParams);
                dictParams.Clear();
            }
        }
    }
}
