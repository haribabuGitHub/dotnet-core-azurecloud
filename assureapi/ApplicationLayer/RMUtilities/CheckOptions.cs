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
using Claims.Model;

namespace Claims.Application.RMUtilities
{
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
				base.Initialize();
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Initialize.Error", m_iClientId),p_objEx);
			}
		}
					
		#endregion

		#region Private variables
		/// <summary>
		/// Fields mapping with database fields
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
            {"UseSupAppPayments","USE_SUP_APP_PAYMENTS"},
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
                                      };

        /// <summary>
        /// Connection string
        /// </summary>
        private string m_sDSN = "";
        /// <summary>
        /// User id
        /// </summary>
        private string m_sUserId = "";
        /// <summary>
        /// DSN id
        /// </summary>
        private string m_sDsnId = "";
        /// <summary>
        /// Security database DSN
        /// </summary>
        private string m_sSecureDSN = "";
        /// <summary>
        /// Parameter Listing for queries
        /// </summary>
        System.Collections.Generic.Dictionary<string, string> dictParams = new System.Collections.Generic.Dictionary<string, string>();
        
        private int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        #endregion

        #region Properties
        /// <summary>
        /// DSN id
        /// </summary>
        public string DSNID
		{
			set
			{
				m_sDsnId=value;
			}	

		}
		/// <summary>
		/// Connection string
		/// </summary>
		public string DSN
		{
			set
			{
				m_sDSN=value;
			}	

		}
		/// <summary>
		/// Security DSN
		/// </summary>
		public string SecureDSN
		{
			set
			{
				m_sSecureDSN=value;
			}	

		}
		/// <summary>
		/// User id
		/// </summary>
		public string UserId
		{
			set
			{
				m_sUserId=value;
			}	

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
		/// <param name="p_sDsnId">Dsn id</param>
		/// <param name="p_sConnectionString">Connection String</param>
        public CheckOptions(string p_sDsnId, string p_sConnectionString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
            : base(p_sConnectionString, p_iClientId)
		{
			try
			{
                localConfig = configJson;
                connectionStrings = ConnectionStringKeys;
                ConnectString = p_sConnectionString;
				m_sDSN=p_sConnectionString;
				m_sDsnId=p_sDsnId;
                m_iClientId = p_iClientId; 
				m_sSecureDSN= ConnectionStringKeys.RMXSecurity;
				this.Initialize(); 
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Constructor.Error", m_iClientId),p_objEx);
			}
		}
		#endregion
		
		#region Public Functions
   
        public XmlDocument GetDummyData(XmlDocument p_objXmlDocument)
        {

            XMLDoc = p_objXmlDocument;
             return XMLDoc;
        }
		

		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument Get(XmlDocument p_objXmlDocument, string langCode)
		{
            string sLangCode = langCode;
            string sDsnId=m_sDsnId;
			string sSecureDSN=m_sSecureDSN;
            string sCheckPrintMapping = string.Empty;
            string sDefDstrbnTypeScode = string.Empty;
            string sDefDstrbnTypeDesc = string.Empty;
			XmlElement objElement=null;
			XmlElement objParent=null;
			string sValues="";
			XmlNode objNode=null;
			DbReader objRead=null;
			int iDupNoDays=0;
            int iDirectToPrinter = 0;
            int iPrintClmtEOB = 0;
            int iPrintEOBDesc = 0;
            int iPrintPayeeEOB = 0;
            int iEOBDescNext = 0;
            int iCheckPaperBin = 0;
            int iEobPaperBin = 0;
            string sPrinterName = string.Empty;
          
			int iCheckToFile=0;
			int iDupPayCriteria=0;
            int iPreCheckOrgLvl = 0;
            StringBuilder sbSql=null;
			LocalCache objCache=null;
			XmlElement objRowTxt=null;
			XmlElement objLstRow=null;
			XMLDoc = p_objXmlDocument;
            XmlAttribute Xattribute=null;
			int iDupFlag=0;
			string sLOB="";
            string sDistributionType = "";
            string sEFTShortCode = "EFT";
            string sManualShortCode = "MAL";
			int iTmp=0;
            int iDaysApproval = 0;
            int iHoursApproval = 0;
            int iZeroEscalationFunds = 1;
            int iDaysAppReserves = 0;
            int iHoursAppReserves = 0;
            int iZeroEscalationReserves = 1;
            int iDisableEmailNotifyForSuperVsr = 0;
            int iDisableDiaryNotifyForSuperVsr = 0;
            int iDisableEmailNotifyForPayment = 0;
            int iSupervisoryApproval = 0;
            int iAccessGrpApprove = 0;
            int iAccessGrpApproveReserve = 0;
            int iDisableDiaryNotifyForUnapprovedEntity = 0; 
            int iEnableCRDiary = 0;
            int iEnableCREmail = 0;

                int iSCH_DATE_AUTOCHECK=0;
                int iSCH_DATE_NONOCC_PMT=0;
                int iSCH_DATE_COMBINED_PMT=0;
                string WEEKEND_SCHEDULE = "";
                int iMaxPayees = 0;
           int iDisableHoldForReserve = 0;
           int iDisableHoldForIncurredLimit = 0;
           int iDefDstrbnType = 0;
           bool bIsSuccess = false;
           int iAttachEOBToClaim = 0;
			try
			{
				Get();
                objNode = p_objXmlDocument.SelectSingleNode("//LOB");
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
				sLOB=objCache.GetTableId("LINE_OF_BUSINESS").ToString();
				objCache.Dispose();
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT ");
				sbSql.Append(string.Format(" WHERE CODES.TABLE_ID ={0}","~sLOB~"));
				sbSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
				sbSql.Append(" AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0 ");
				sbSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC ");
                dictParams.Add("sLOB",sLOB);
               
                objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams);
                dictParams.Clear(); 
				while (objRead.Read())
				{
					objElement=XMLDoc.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID")));
					objElement.InnerText=Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")).Trim()+" "
						+Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC")).Trim();
					objNode.AppendChild(objElement);
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}

                sbSql = new StringBuilder();
                objNode = XMLDoc.SelectSingleNode("//control[@name='lstDistributionType']"); 
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                sDistributionType = objCache.GetTableId("DISTRIBUTION_TYPE").ToString();
                objCache.Dispose();
                sbSql = new StringBuilder();
                
                sbSql.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES INNER JOIN CODES_TEXT ");
                sbSql.Append("ON CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                sbSql.AppendFormat(" WHERE CODES.TABLE_ID ={0}", "~sDistributionType~");
                sbSql.AppendFormat(" AND CODES.SHORT_CODE NOT IN ({0},{1})", "~sEFTShortCode~", "~sManualShortCode~");
                sbSql.Append(" AND CODES.CODE_ID NOT IN (SELECT DSTRBN_TYPE_CODE FROM CHECK_PRINT_OPTIONS)");
                sbSql.Append(" AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
                sbSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC ");
                dictParams.Add("sDistributionType", sDistributionType);
                dictParams.Add("sEFTShortCode", sEFTShortCode);
                dictParams.Add("sManualShortCode", sManualShortCode);

                objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams);
                dictParams.Clear();

                while (objRead.Read())
                {
                    objElement = XMLDoc.CreateElement("option");
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID")));
                    objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC")).Trim();
                    objNode.AppendChild(objElement);
                }
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }

                sbSql = new StringBuilder();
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

                objRead = DbFactory.ExecuteReader(base.ConnectString, sbSql.ToString(), dictParams);
                dictParams.Clear();

                while (objRead.Read())
                {
                    objElement = XMLDoc.CreateElement("option");
                    sCheckPrintMapping += Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_CODE")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION")) + ",";
                    objElement.SetAttribute("value", Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_CODE")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION")));
                    objElement.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("DSTRBN_TYPE_NAME")) + "|" + Conversion.ConvertObjToStr(objRead.GetValue("PRINT_OPTION_NAME"));
                    objNode.AppendChild(objElement);
                }
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }

                objNode = XMLDoc.SelectSingleNode("//control[@name='txtMapping']");
                objNode.InnerText = sCheckPrintMapping;

                sbSql = new StringBuilder();
				
                sbSql.Append(" SELECT MAX_PAYEES, DUP_NUM_DAYS,CHECK_PAPER_BIN,EOB_PAPER_BIN,PRINTER_NAME,CHECK_TO_FILE,DUP_PAY_CRITERIA,DUPLICATE_FLAG,DIRECT_TO_PRINTER,PRT_PAYEE_EOB,PRT_EOB_DESC,PRT_CLMNT_EOB,DAYS_FOR_APPROVAL,HOURS_FOR_APPROVAL,DAYS_APP_RESERVES,HOURS_APP_RESERVES,DISABLE_EMAIL_NOTIFY_FOR_SUPV,DISABLE_DIARY_NOTIFY_FOR_SUPV,DISABLE_EMAIL_NOTIFY_FOR_PYMT,PRE_CHK_ORG_LEVEL,SCH_DATE_AUTOCHECK,SCH_DATE_NONOCC_PMT,SCH_DATE_COMBINED_PMT,WEEKEND_SCHEDULE,USE_SUP_APP_PAYMENTS,ALLOW_SUP_GRP_APPROVE,ALLOW_SUP_GRP_APPROVE_RSV,USE_HOLD_RESERVES,EOB_DESC_NEXT,ENABLE_EMAIL_NOTIFY_FOR_CR,ENABLE_DIARY_NOTIFY_FOR_CR,USE_HOLD_INCURRED_LIMITS, DEF_DSTRBN_TYPE_CODE,DISABLE_DIARY_NOTIFY_APPROVAL, ZERO_ESCALATION_FUNDS, ZERO_ESCALATION_RESERVES, ATTACH_EOB_TO_CLAIM FROM CHECK_OPTIONS ");
               

				objRead=DbFactory.GetDbReader(base.ConnectString,sbSql.ToString());
				if (objRead.Read())
				{
                    iDupNoDays = Conversion.ConvertObjToInt(objRead.GetValue("DUP_NUM_DAYS"), m_iClientId);
                    
                    iCheckPaperBin = Conversion.ConvertObjToInt(objRead.GetValue("CHECK_PAPER_BIN"), m_iClientId);
                    iEobPaperBin = Conversion.ConvertObjToInt(objRead.GetValue("EOB_PAPER_BIN"), m_iClientId);
                    sPrinterName = Conversion.ConvertObjToStr(objRead.GetValue("PRINTER_NAME"));
                    iPrintClmtEOB = Conversion.ConvertObjToInt(objRead.GetValue("PRT_CLMNT_EOB"), m_iClientId);
                    iDirectToPrinter = Conversion.ConvertObjToInt(objRead.GetValue("DIRECT_TO_PRINTER"), m_iClientId);
					iEOBDescNext = Conversion.ConvertObjToInt(objRead.GetValue("EOB_DESC_NEXT"), m_iClientId);
                    iPrintPayeeEOB = Conversion.ConvertObjToInt(objRead.GetValue("PRT_PAYEE_EOB"), m_iClientId);
                    iPrintEOBDesc = Conversion.ConvertObjToInt(objRead.GetValue("PRT_EOB_DESC"), m_iClientId); 
                    iCheckToFile = Conversion.ConvertObjToInt(objRead.GetValue("CHECK_TO_FILE"), m_iClientId);
                    iDupPayCriteria = Conversion.ConvertObjToInt(objRead.GetValue("DUP_PAY_CRITERIA"), m_iClientId);
                    iPreCheckOrgLvl = Conversion.ConvertObjToInt(objRead.GetValue("PRE_CHK_ORG_LEVEL"), m_iClientId);
                    
                    iDupFlag = Conversion.ConvertObjToInt(objRead.GetValue("DUPLICATE_FLAG"), m_iClientId);
                    iHoursApproval = Conversion.ConvertObjToInt(objRead.GetValue("HOURS_FOR_APPROVAL"), m_iClientId);
                    iDaysApproval = Conversion.ConvertObjToInt(objRead.GetValue("DAYS_FOR_APPROVAL"), m_iClientId);
                    iZeroEscalationFunds = Conversion.ConvertObjToInt(objRead.GetValue("ZERO_ESCALATION_FUNDS"), m_iClientId);
                    iDaysAppReserves = Conversion.ConvertObjToInt(objRead.GetValue("DAYS_APP_RESERVES"), m_iClientId);
                    iHoursAppReserves = Conversion.ConvertObjToInt(objRead.GetValue("HOURS_APP_RESERVES"), m_iClientId);
                    iZeroEscalationReserves = Conversion.ConvertObjToInt(objRead.GetValue("ZERO_ESCALATION_RESERVES"), m_iClientId); 
                    iDisableEmailNotifyForSuperVsr = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_EMAIL_NOTIFY_FOR_SUPV"), m_iClientId);
                    iDisableDiaryNotifyForSuperVsr = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_DIARY_NOTIFY_FOR_SUPV"), m_iClientId);
                    iDisableEmailNotifyForPayment = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_EMAIL_NOTIFY_FOR_PYMT"), m_iClientId);
                    iDisableDiaryNotifyForUnapprovedEntity = Conversion.ConvertObjToInt(objRead.GetValue("DISABLE_DIARY_NOTIFY_APPROVAL"), m_iClientId);
                    iSupervisoryApproval = Conversion.ConvertObjToInt(objRead.GetValue("USE_SUP_APP_PAYMENTS"), m_iClientId);
                    iAccessGrpApprove = Conversion.ConvertObjToInt(objRead.GetValue("ALLOW_SUP_GRP_APPROVE"), m_iClientId);
                    iAccessGrpApproveReserve = Conversion.ConvertObjToInt(objRead.GetValue("ALLOW_SUP_GRP_APPROVE_RSV"), m_iClientId);
                    iEnableCRDiary = Conversion.ConvertObjToInt(objRead.GetValue("ENABLE_DIARY_NOTIFY_FOR_CR"), m_iClientId);
                    iEnableCREmail = Conversion.ConvertObjToInt(objRead.GetValue("ENABLE_EMAIL_NOTIFY_FOR_CR"), m_iClientId);
                    iSCH_DATE_AUTOCHECK = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_AUTOCHECK"), m_iClientId);
                    iSCH_DATE_NONOCC_PMT = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_NONOCC_PMT"), m_iClientId);
                    iSCH_DATE_COMBINED_PMT = Conversion.ConvertObjToInt(objRead.GetValue("SCH_DATE_COMBINED_PMT"), m_iClientId);
                     WEEKEND_SCHEDULE = Conversion.ConvertObjToStr(objRead.GetValue("WEEKEND_SCHEDULE"));

                     iMaxPayees = Conversion.ConvertObjToInt(objRead.GetValue("MAX_PAYEES"), m_iClientId);
                     iDisableHoldForReserve = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("USE_HOLD_RESERVES"))), out bIsSuccess);
                     iDisableHoldForIncurredLimit = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("USE_HOLD_INCURRED_LIMITS"))), out bIsSuccess);
                     iDefDstrbnType = Conversion.CastToType<int>(Convert.ToString((objRead.GetValue("DEF_DSTRBN_TYPE_CODE"))), out bIsSuccess);
                     iAttachEOBToClaim = Conversion.ConvertObjToInt(objRead.GetValue("ATTACH_EOB_TO_CLAIM"), m_iClientId);
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
                   objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AutomaticChecks']");
                   if (iSCH_DATE_AUTOCHECK == 1 || iSCH_DATE_AUTOCHECK == -1)
                   {
                       objNode.InnerText = "True";
                   }
                   else 
                   {
                       objNode.InnerText = "False";
                   }
                   objNode = p_objXmlDocument.SelectSingleNode("//control[@name='NOCPayments']");
                   if (iSCH_DATE_NONOCC_PMT == 1 || iSCH_DATE_NONOCC_PMT == -1)
                   {
                       objNode.InnerText = "True";
                   }
                   else
                   {
                       objNode.InnerText = "False";
                   }
                   objNode = p_objXmlDocument.SelectSingleNode("//control[@name='CombPayments']");
                   if (iSCH_DATE_COMBINED_PMT == 1 || iSCH_DATE_COMBINED_PMT == -1)
                   {
                       objNode.InnerText = "True";
                   }
                   else
                   {
                       objNode.InnerText = "False";
                   }

                   objNode = p_objXmlDocument.SelectSingleNode("//group/checkSchedule");
                    if (WEEKEND_SCHEDULE != "")
                    {
                        objNode.InnerText = WEEKEND_SCHEDULE;
                    }
             
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TimeInterval']");
                if (iHoursApproval != 0)
                {
                    objElement = (XmlElement)objNode.SelectSingleNode("./option[@value='1']");
                    objElement.SetAttribute("selected", "1");
                    p_objXmlDocument.SelectSingleNode("//control[@name='DaysApproval']").InnerText = iHoursApproval.ToString();
                }
                else
                {
                    objElement = (XmlElement)objNode.SelectSingleNode("./option[@value='0']");
                    objElement.SetAttribute("selected", "1");
                    p_objXmlDocument.SelectSingleNode("//control[@name='DaysApproval']").InnerText = iDaysApproval.ToString();
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='PreCheckOrgLvl']");
                if(iPreCheckOrgLvl != 0)
                {
                    p_objXmlDocument.SelectSingleNode("//control[@name='PreCheckOrgLvl']").InnerText = iPreCheckOrgLvl.ToString();
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ZeroEscalationFunds']");
                objNode.InnerText = (iZeroEscalationFunds == 1 || iZeroEscalationFunds == -1) ? "True" : "False";
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='TimeIntervalAppRes']");
                if (iHoursAppReserves != 0)
                {
                    objElement = (XmlElement)objNode.SelectSingleNode("./option[@value='1']");
                    objElement.SetAttribute("selected", "1");
                    p_objXmlDocument.SelectSingleNode("//control[@name='DaysApprovalReserves']").InnerText = iHoursAppReserves.ToString();
                }
                else
                {
                    objElement = (XmlElement)objNode.SelectSingleNode("./option[@value='0']");
                    objElement.SetAttribute("selected", "1");
                    p_objXmlDocument.SelectSingleNode("//control[@name='DaysApprovalReserves']").InnerText = iDaysAppReserves.ToString();
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ZeroEscalationReserves']");
                objNode.InnerText = (iZeroEscalationReserves == 1 || iZeroEscalationReserves == -1) ? "True" : "False";
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableEmailNotifyForPayment']");
                if (iDisableEmailNotifyForPayment == -1 || iDisableEmailNotifyForPayment == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
               
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableEmailNotifyForSuperVsr']");
                if (iDisableEmailNotifyForSuperVsr == -1 || iDisableEmailNotifyForSuperVsr == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableDiaryNotifyForSuperVsr']");
                if (iDisableDiaryNotifyForSuperVsr == -1 || iDisableDiaryNotifyForSuperVsr == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DisableDiaryNotifyForUnapprovedEntity']");
                if (iDisableDiaryNotifyForUnapprovedEntity == -1 || iDisableDiaryNotifyForUnapprovedEntity == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EnableCRDiary']");
                if (iEnableCRDiary == -1 || iEnableCRDiary == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='EnableCREmail']");
                if (iEnableCREmail == -1 || iEnableCREmail == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }

                
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UseHoldReserve']");
                if (iDisableHoldForReserve == -1 || iDisableHoldForReserve == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='UseHoldIncurredLimits']");
                if (iDisableHoldForIncurredLimit == -1 || iDisableHoldForIncurredLimit == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='SupervisoryApproval']");
                if (iSupervisoryApproval == -1 || iSupervisoryApproval == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }

                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AccessGrpApprove']");
                if (iAccessGrpApprove == -1 || iAccessGrpApprove == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='AccessGrpApproveReserve']");
                if (iAccessGrpApproveReserve == -1 || iAccessGrpApproveReserve == 1)
                {
                    objNode.InnerText = "True";
                }
                else
                {
                    objNode.InnerText = "";
                }
               
                objNode = p_objXmlDocument.SelectSingleNode("//PrinterName");
                objNode.InnerText = sPrinterName;
                objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForChecks");
                objNode.InnerText =iCheckPaperBin.ToString();
                objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForEobs");
                objNode.InnerText = iEobPaperBin.ToString();
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DupPayCheck']");  
				if (iDupFlag==-1 || iDupFlag==1)
				{
					objNode.InnerText="True";
				}
				else
				{
					objNode.InnerText="";
				}
               
                objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DefaultDistributionType']");
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                objCache.GetCodeInfo(iDefDstrbnType, ref sDefDstrbnTypeScode, ref sDefDstrbnTypeDesc);
                objCache.Dispose();
                objNode.Attributes["codeid"].Value = iDefDstrbnType.ToString();
                objNode.InnerText = String.Format("{0} {1}", sDefDstrbnTypeScode, sDefDstrbnTypeDesc);
                

				sbSql=new StringBuilder();
                objNode = XMLDoc.SelectSingleNode("//form/UserNotify");
				sbSql=new StringBuilder();
                dictParams.Clear();
				sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME ");
				sbSql.Append(" FROM USER_DETAILS_TABLE,USER_TABLE ");
				sbSql.Append(string.Format(" WHERE USER_DETAILS_TABLE.DSNID = {0}","~sDsnId~"));
				sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ");
                dictParams.Add("sDsnId", sDsnId);
                objRead = DbFactory.ExecuteReader(sSecureDSN, sbSql.ToString(), dictParams);
                dictParams.Clear();
				while (objRead.Read())
				{
					objElement=XMLDoc.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(objRead.GetValue("USER_ID")));
					objElement.InnerText=Conversion.ConvertObjToStr(objRead.GetValue("LAST_NAME")).Trim()+", "
						+Conversion.ConvertObjToStr(objRead.GetValue("FIRST_NAME")).Trim();
					objNode.AppendChild(objElement);
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
			
					
				objNode=XMLDoc.SelectSingleNode("//control[@name='TransCodes']");
                objNode.Attributes.RemoveAt(3);
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT TRANS_TYPE_CODE FROM SUP_HOLD_TRANS ");
				objRead=DbFactory.GetDbReader(base.ConnectString,sbSql.ToString());
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                string strTransCodes = string.Empty;
				while (objRead.Read())
				{
					objElement=XMLDoc.CreateElement("Item");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(objRead.GetValue("TRANS_TYPE_CODE")));
                    strTransCodes = strTransCodes + " " + Conversion.ConvertObjToStr(objRead.GetValue("TRANS_TYPE_CODE"));

               
					objElement.InnerText=UTILITY.GetCode(Conversion.ConvertObjToStr(objRead.GetValue("TRANS_TYPE_CODE")),base.ConnectString,m_iClientId, localConfig, connectionStrings);
					objNode.AppendChild(objElement);
				}

                Xattribute = XMLDoc.CreateAttribute("codeid");
                Xattribute.InnerText = strTransCodes;
                objNode.Attributes.Append(Xattribute);


				objCache.Dispose();
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}

                objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/DupNoOfDays");
                objParent.InnerText = iDupNoDays.ToString();
             
				objNode=XMLDoc.SelectSingleNode("//control[@name='DupCriteria']"); 
                SortedList objList = CheckOptions.GetDuplicateCriteriaList(iDupNoDays, iDupPayCriteria);
				IDictionaryEnumerator objEnum=objList.GetEnumerator();
				while (objEnum.MoveNext())
				{
					objElement=XMLDoc.CreateElement("option");
					objElement.SetAttribute("value",objEnum.Key.ToString());
					objElement.InnerText=objEnum.Value.ToString();
					objNode.AppendChild(objElement);
				}

				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']");  
				objElement=(XmlElement)objNode.SelectSingleNode("./option[@value='"+
					iDupPayCriteria.ToString()+"']");
                
                if (!object.ReferenceEquals(objElement, null))
                {
                    objElement.SetAttribute("selected", "1");
                }

                objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifyUsers"); 
                XmlElement xPaymentNotification =(XmlElement) p_objXmlDocument.SelectSingleNode("//form/NotifyUsers/PaymentNotification");
                if (xPaymentNotification != null)
                {
                   xPaymentNotification.RemoveAll();
               
                }

                objElement = (XmlElement)p_objXmlDocument.CreateElement("PaymentNotification");
				objParent.AppendChild(objElement);
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT * FROM PAY_NOTIFY_USERS ");
			
		
				objLstRow = p_objXmlDocument.CreateElement("listhead");

                objRowTxt = p_objXmlDocument.CreateElement("UNotify");
				objRowTxt.SetAttribute("colname" , "UNotify");
				objRowTxt.InnerText="User to Notify";
				objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("LBusiness");
				objRowTxt.SetAttribute("colname" , "LBusiness");
				objRowTxt.InnerText="Line of Business";
				objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("NPeriod");
				objRowTxt.SetAttribute("colname" , "NPeriod");
				objRowTxt.InnerText="Notify Period";
				objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("DCriteria");
				objRowTxt.SetAttribute("colname" , "DCriteria");
				objRowTxt.InnerText="Date Criteria";
				objLstRow.AppendChild(objRowTxt);
			
							
			
				objElement.AppendChild(objLstRow);

                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
				objRead=DbFactory.GetDbReader(base.ConnectString,sbSql.ToString());
				while (objRead.Read())
				{
					objLstRow = p_objXmlDocument.CreateElement("User");
					
					objRowTxt = p_objXmlDocument.CreateElement("UNotify");
                        objNode = p_objXmlDocument.SelectSingleNode("//form/UserNotify");
					objNode=objNode.SelectSingleNode("./option[@value='"+
						Conversion.ConvertObjToStr(objRead.GetValue("USER_ID"))+"']");
					if (objNode!=null)
					{
						objRowTxt.InnerText=objNode.InnerText;
					}
					else
					{
						objRowTxt.InnerText="";
					}
					objLstRow.AppendChild(objRowTxt);
				
				
					sValues=sValues+Conversion.ConvertObjToStr(objRead.GetValue("USER_ID"))+"|";
					objRowTxt = p_objXmlDocument.CreateElement("LBusiness");
					objRowTxt.InnerText=objCache.GetShortCode(Conversion.ConvertObjToInt(
                        objRead.GetValue("LINE_OF_BUS_CODE"), m_iClientId)) + " - " +
						objCache.GetCodeDesc(Conversion.ConvertObjToInt(
                        objRead.GetValue("LINE_OF_BUS_CODE"), m_iClientId));
					objLstRow.AppendChild(objRowTxt);
					sValues=sValues+Conversion.ConvertObjToStr(objRead.GetValue("LINE_OF_BUS_CODE"))+"|";
                    iTmp = Conversion.ConvertObjToInt(objRead.GetValue("NOTIFY_TYPE"), m_iClientId) % 10;	
					objRowTxt = p_objXmlDocument.CreateElement("NPeriod");
                        objNode = p_objXmlDocument.SelectSingleNode("//form/NotifyPeriod");
					objNode=objNode.SelectSingleNode("./option[@value='"+
						iTmp.ToString()+"']");
					if (objNode!=null)
					{
						objRowTxt.InnerText=objNode.InnerText;
					}
					else
					{
						objRowTxt.InnerText="";
					}
				
					objLstRow.AppendChild(objRowTxt);
					sValues=sValues+Conversion.ConvertObjToStr(iTmp.ToString())+"|";
					objRowTxt = p_objXmlDocument.CreateElement("DCriteria");
                    if (Conversion.ConvertObjToInt(objRead.GetValue("NOTIFY_TYPE"), m_iClientId) >= 30)
					{
						objRowTxt.InnerText="by end of month";
						sValues=sValues+"30|";
					}
                    else if (Conversion.ConvertObjToInt(objRead.GetValue("NOTIFY_TYPE"), m_iClientId) >= 20)
					{
						objRowTxt.InnerText="by end of week";
						sValues=sValues+"20|";
					}
					else
					{
						objRowTxt.InnerText="less/equal current date";
						sValues=sValues+"10|";
					}
				
					objLstRow.AppendChild(objRowTxt);
					

					objRowTxt = p_objXmlDocument.CreateElement("RecordId");
					
					objRowTxt.InnerText=Conversion.ConvertObjToStr(objRead.GetValue("RECORD_ID"));
				
					sValues=sValues+objRowTxt.InnerText+"**";
					objLstRow.AppendChild(objRowTxt);

					objElement.AppendChild(objLstRow);
				}
                objLstRow = p_objXmlDocument.CreateElement("User");
                objLstRow.SetAttribute("type", "new");
                objRowTxt = p_objXmlDocument.CreateElement("UNotify");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("LBusiness");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("NPeriod");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("DCriteria");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("RecordId");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);


                objElement.AppendChild(objLstRow);
                

				objCache.Dispose();

				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
                objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/PaymentNotifyValues");
                objParent.InnerText =sValues.ToString();
				
                SysSettings settings = new SysSettings(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                if (settings != null && !settings.RMXLSSEnable)
                {
                    objElement = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='CreateUpdateEntity']");
                    if (objElement != null)
                    {
                        
                        objElement.InnerText = "";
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

                    
                    objElement = (XmlElement)XMLDoc.SelectSingleNode("//control[@name='PolicylevelAccountforLSSpayments']");
                    if (objElement != null)
                    {
                        objElement.InnerText = "";
                    }
                    
                    XmlElement element = p_objXmlDocument.CreateElement("DisableControls");
                    XmlElement element1 = p_objXmlDocument.CreateElement("Item");
                    element1.InnerText = "CreateUpdateEntity";
                    element.AppendChild(element1);
                    XmlElement element2 = p_objXmlDocument.CreateElement("Item");
                    element2.InnerText = "LSSPaymentsOnHOLD";
                    element.AppendChild(element2);
                    XmlElement element3 = p_objXmlDocument.CreateElement("Item");
                    element3.InnerText = "LssCollectionOnHold";
                    element.AppendChild(element3);

                    
                    XmlElement element4 = p_objXmlDocument.CreateElement("Item");
                    element4.InnerText = "PolicylevelAccountforLSSpayments";
                    element.AppendChild(element4);
                    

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

                objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule");
                XmlElement xScheduleDate = (XmlElement)p_objXmlDocument.SelectSingleNode("//form/NotifySchedule/ScheduleDate");
                if (xScheduleDate != null)
                {
                    xScheduleDate.RemoveAll();

                }

                objElement = (XmlElement)p_objXmlDocument.CreateElement("ScheduleDate");
                objParent.AppendChild(objElement);
                sbSql = new StringBuilder();
                sbSql.Append(" SELECT * FROM SCHEDULED_DATES ");


                objLstRow = p_objXmlDocument.CreateElement("listhead");

                
                objRowTxt = p_objXmlDocument.CreateElement("Date");
                objRowTxt.SetAttribute("colname", "Date");
                objRowTxt.InnerText = "Date";
                objLstRow.AppendChild(objRowTxt);

                
                objRowTxt = p_objXmlDocument.CreateElement("Description");
                objRowTxt.SetAttribute("colname", "Description");
                objRowTxt.InnerText = "Description";
                objLstRow.AppendChild(objRowTxt);

                objElement.AppendChild(objLstRow);

                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
                objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString());

                while (objRead.Read())
                {

                    objLstRow = p_objXmlDocument.CreateElement("Schedule1");
                    sValues = Conversion.ConvertObjToStr(objRead.GetValue("Schedule_Date")) ;
                    objRowTxt = p_objXmlDocument.CreateElement("Date");
                    objRowTxt.InnerText = Conversion.GetUIDate(sValues, sLangCode, m_iClientId, localConfig, connectionStrings);
                    objLstRow.AppendChild(objRowTxt);

                    sValues = Conversion.ConvertObjToStr(objRead.GetValue("Schedule_Description")) ;

                    objRowTxt = p_objXmlDocument.CreateElement("Description");
                    objRowTxt.InnerText = sValues;
                    objLstRow.AppendChild(objRowTxt);
                    objRowTxt = p_objXmlDocument.CreateElement("ScheduleId");
                    objRowTxt.InnerText = Conversion.ConvertObjToStr(objRead.GetValue("SCHEDULE_ROW_ID"));
                    objLstRow.AppendChild(objRowTxt);
                    objElement.AppendChild(objLstRow);
                }
              
                
                objLstRow = p_objXmlDocument.CreateElement("Schedule1");
                objLstRow.SetAttribute("type", "new");

                objRowTxt = p_objXmlDocument.CreateElement("Date");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("Description");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);

                objRowTxt = p_objXmlDocument.CreateElement("ScheduleId");
                objRowTxt.InnerText = "";
                objLstRow.AppendChild(objRowTxt);


                objElement.AppendChild(objLstRow);
                
                objCache.Dispose();

                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
                objParent = (XmlElement)p_objXmlDocument.SelectSingleNode("//ScheduleNotifyValues");
                objParent.InnerText = sValues.ToString();
				return XMLDoc;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_iClientId),p_objEx);
			}
			finally
			{
				objElement=null;
				objNode=null;
				if (objRead!=null)
				{
					objRead.Dispose();
				}
				sbSql=null;
				if (objCache!=null)
				{
					objCache.Dispose();
				}
				objRowTxt=null;
				objLstRow=null;
			}

			
		}

        /// <summary>
        /// Gets the duplicate criteria list.
        /// </summary>
        /// <param name="iDupNoDays">The i dup no days.</param>
        /// <returns></returns>
        private static SortedList GetDuplicateCriteriaList(int iDupNoDays, int iSelectedValue = 0)
        {
            SortedList objList = new SortedList();
            string numberOfDays = iDupNoDays > 0 ? iDupNoDays.ToString() : "X";
            
            objList.Add(0, "0 - No Additional Criteria");
            objList.Add(1, string.Format("1 - Transaction Date within {0} Days", iSelectedValue==1?numberOfDays : "X"));
            objList.Add(2, "2 - Payment Total");
            objList.Add(3, "3 - From and To Date Range");
            objList.Add(4, "4 - Split Amount and Transaction Type");
            objList.Add(5, string.Format("5 - Payment Total and Trans Date within {0} Days", iSelectedValue == 5 ? numberOfDays : "X"));
            objList.Add(6, string.Format("6 - Split Amt, Trans Type, & Trans Date within {0} Days", iSelectedValue == 6 ? numberOfDays : "X"));
            objList.Add(7, "7 - Claims with same claimant SSN & From - To Date Range");
            objList.Add(8, string.Format("8 - Payment Total, Invoice Number, and Trans Date within {0} Days", iSelectedValue == 8 ? numberOfDays : "X"));
            objList.Add(9, "9 - Invoice Number per Payee");
            objList.Add(10, "10 - Claims with same Claimant SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(11, "11 - Claims with same (Payee Name or SSN) and (Overlapping Date Range Or Invoice #.)");
            objList.Add(12, string.Format("12 - Payment Total, Invoice Number, Split Amt and Trans Date within {0} Days", iSelectedValue == 12 ? numberOfDays : "X"));
            objList.Add(13, "13 - Claims with same Payee SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(14, "14 - Current Claim with same Claimant SSN, Amount, From - To Date Range, and Invoice Number");
            objList.Add(15, "15 - Current Claim with same (Payee Name or SSN) and (Overlapping Date Range Or Invoice #.)");
            return objList;
        }

		
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument GetAddNotifyValues(XmlDocument p_objXmlDocument)
		{
			string sDsnId=m_sDsnId;
			string sSecureDSN=m_sSecureDSN;
			XmlElement objElement=null;
			XmlNode objNode=null;
			DbReader objRead=null;
			StringBuilder sbSql=null;
			LocalCache objCache=null;
			XMLDoc = p_objXmlDocument;
			string sLOB="";
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='LOB']");
                objCache = new LocalCache(base.ConnectString, m_iClientId, localConfig, connectionStrings);
				sLOB=objCache.GetTableId("LINE_OF_BUSINESS").ToString();
				objCache.Dispose();
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC FROM CODES,CODES_TEXT ");
				sbSql.Append(" WHERE CODES.TABLE_ID ="+sLOB);
				sbSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
				sbSql.Append(" AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0 ");
				sbSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC ");
				objRead=DbFactory.GetDbReader(base.ConnectString,sbSql.ToString());
				while (objRead.Read())
				{
					objElement=XMLDoc.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(objRead.GetValue("CODE_ID")));
					objElement.InnerText=Conversion.ConvertObjToStr(objRead.GetValue("SHORT_CODE")).Trim()+" "
						+Conversion.ConvertObjToStr(objRead.GetValue("CODE_DESC")).Trim();
					objNode.AppendChild(objElement);
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
				sbSql=new StringBuilder();
				objNode=XMLDoc.SelectSingleNode("//control[@name='UserNotify']"); 
				sbSql=new StringBuilder();
				sbSql.Append(" SELECT USER_DETAILS_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME ");
				sbSql.Append(" FROM USER_DETAILS_TABLE,USER_TABLE ");
				sbSql.Append(" WHERE USER_DETAILS_TABLE.DSNID = "+sDsnId);
				sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID ");
				objRead=DbFactory.GetDbReader(sSecureDSN,sbSql.ToString());
				while (objRead.Read())
				{
					objElement=XMLDoc.CreateElement("option");
					objElement.SetAttribute("value",Conversion.ConvertObjToStr(objRead.GetValue("USER_ID")));
					objElement.InnerText=Conversion.ConvertObjToStr(objRead.GetValue("LAST_NAME")).Trim()+", "
						+Conversion.ConvertObjToStr(objRead.GetValue("FIRST_NAME")).Trim();
					objNode.AppendChild(objElement);
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
				return XMLDoc;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_iClientId),p_objEx);
			}
			finally
			{
				objElement=null;
				objNode=null;
				if (objRead!=null)
				{
					objRead.Dispose();
				}
				sbSql=null;
				if (objCache!=null)
				{
					objCache.Dispose();
				}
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
            string sSql = "";
            DbReader objRead = null;
            string sValues = "";
            try
            {
                sSql = "SELECT DUP_NUM_DAYS, DUP_PAY_CRITERIA FROM CHECK_OPTIONS";
                objRead = DbFactory.GetDbReader(base.ConnectString, sSql.ToString());
                if (objRead.Read())
                {
                    sValues = objRead.GetValue("DUP_NUM_DAYS").ToString();
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupNoOfDays']");
                    if (objNode != null)
                    {
                        objNode.InnerText = sValues;
                    }
                    sValues = objRead.GetValue("DUP_PAY_CRITERIA").ToString();
                    objNode = p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']");
                    if (objNode != null)
                    {
                        objNode.InnerText = sValues;
                    }
                }
                if (!objRead.IsClosed)
                {
                    objRead.Close();
                }
                return p_objXmlDocument;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.SetDuplicateCriteria.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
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
			int iDupCriteria=0;
			SortedList objList=null;
			IDictionaryEnumerator objEnum=null;
			int iDupNoDays=0;
			XmlDocument objDoc=null;
			XmlElement objElement=null;
			XmlElement objTemp=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']"); 
				iDupCriteria=Conversion.ConvertStrToInteger(objNode.InnerText);
				objNode=p_objXmlDocument.SelectSingleNode("//DupNoOfDays"); 
				iDupNoDays=Conversion.ConvertStrToInteger(objNode.InnerText);
				objDoc=new XmlDocument();
				objElement=objDoc.CreateElement("DupCriteria");
				objDoc.AppendChild(objElement);
                objList = CheckOptions.GetDuplicateCriteriaList(iDupNoDays, iDupCriteria);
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
				throw new RMAppException(Globalization.GetString("CheckOptions.SetDuplicateCriteria.Error", m_iClientId),p_objEx);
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
			ArrayList arrlstSql=null;
			string sSQL="";
			string sRecord="";
			string sReplace="";
			XmlNode objNode=null;
			string[] arrRecord=null;
			string[] arrValue=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NotifyList']"); 
				sRecord=objNode.InnerText;
				sSQL="DELETE FROM PAY_NOTIFY_USERS WHERE RECORD_ID="+sRecord;
				arrlstSql=new ArrayList();
				arrlstSql.Add(sSQL);
                UTILITY.Save(arrlstSql, m_sDSN, m_iClientId);

				objNode=p_objXmlDocument.SelectSingleNode("//PaymentNotifyValues");
				arrRecord=objNode.InnerText.Split("**".ToCharArray());
				for(int i=0;i<arrRecord.Length;i++)
				{
					if (!arrRecord[i].Trim().Equals(""))
					{
						sReplace="**"+arrRecord[i];
						arrValue=arrRecord[i].Split("|".ToCharArray());
						if (arrValue[4].Equals(sRecord))
						{
							objNode.InnerText=objNode.InnerText.Replace(sReplace,"");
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
				throw new RMAppException(Globalization.GetString("CheckOptions.DeletePaymentNotification.Error", m_iClientId),p_objEx);
			}
			finally
			{
				arrlstSql=null;
				objNode=null;
			}
			

		}
		/// <summary>
		/// Add Payment notification information 
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing data to add</param>
		/// <returns>True/False</returns>
		public XmlDocument AddPaymentNotification(XmlDocument p_objXmlDocument)
		{
			string sDsnId=m_sDsnId;
			int iTmp=0;
			string sValue="";
			string sUserId="";
			string sLobId="";
			string sSecureDSN=m_sSecureDSN;
			int iNotifyType=0;
			int iDateCriteria=0;
			XmlElement objRowTxt=null;
			XmlElement objLstRow=null;
			XmlElement objElement=null;
			XmlElement objValues=null;
			XmlNode objNode=null;
			XmlDocument objDOC=null;
			StringBuilder sbSql=null;
			DbReader objRead=null;
			string sName="";
			string sRecordId="";
			int iRecordId=0;
			LocalCache objCache=null;
			try
			{
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='LOB']"); 
				sLobId=objNode.InnerText;
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='UserNotify']"); 
				sUserId=objNode.InnerText;
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NPeriod']"); 
				iNotifyType=Conversion.ConvertStrToInteger(objNode.InnerText);
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DateCriteria']"); 
				iDateCriteria=Conversion.ConvertStrToInteger(objNode.InnerText);
				sValue=p_objXmlDocument.SelectSingleNode("//PaymentNotifyValues").InnerText;
				objDOC=new XmlDocument();
				sRecordId=p_objXmlDocument.SelectSingleNode("//RecordId").InnerText;
				iRecordId=Conversion.ConvertStrToInteger(sRecordId)-1;
                objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);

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
				sbSql.Append(" WHERE USER_DETAILS_TABLE.DSNID = "+sDsnId);
				sbSql.Append(" AND USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID AND USER_DETAILS_TABLE.USER_ID="+sUserId+"");
				objRead=DbFactory.GetDbReader(sSecureDSN,sbSql.ToString());
				while (objRead.Read())
				{
				
					sName=Conversion.ConvertObjToStr(objRead.GetValue("LAST_NAME")).Trim()+", "
						+Conversion.ConvertObjToStr(objRead.GetValue("FIRST_NAME")).Trim();
				}
				if (!objRead.IsClosed)
				{
					objRead.Close();
				}
				objRowTxt.SetAttribute("value",sUserId);
				
				objRowTxt.InnerText=sName;
				
				objLstRow.AppendChild(objRowTxt);
				
				sValue=sValue+Conversion.ConvertObjToStr(sUserId)+"|";
				objRowTxt = objDOC.CreateElement("LBusiness");
				objRowTxt.InnerText=objCache.GetShortCode(Conversion.ConvertObjToInt(
                    sLobId, m_iClientId)) + " - " +
					objCache.GetCodeDesc(Conversion.ConvertObjToInt(
                    sLobId, m_iClientId));
				objLstRow.AppendChild(objRowTxt);
				sValue=sValue+sLobId+"|";
                iTmp = Conversion.ConvertObjToInt(iNotifyType, m_iClientId);
				objRowTxt = objDOC.CreateElement("NPeriod");
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='NotifyPeriod']");  
				objNode=objNode.SelectSingleNode("./option[@value='"+
					iTmp.ToString()+"']");
				if (objNode!=null)
				{
					objRowTxt.InnerText=objNode.InnerText;
				}
				else
				{
					objRowTxt.InnerText="";
				}
				
				objLstRow.AppendChild(objRowTxt);
				sValue=sValue+Conversion.ConvertObjToStr(iTmp.ToString())+"|";
				objRowTxt = objDOC.CreateElement("DCriteria");
				if (iDateCriteria >=30)
				{
					objRowTxt.InnerText="by end of month";
				}
				else if (iDateCriteria >=20)
				{
					objRowTxt.InnerText="by end of week";
				}
				else
				{
                    objRowTxt.InnerText = "less/equal current date";
				}
				
				objLstRow.AppendChild(objRowTxt);
				sValue=sValue+Conversion.ConvertObjToStr(iDateCriteria)+"|";
				sValue=sValue+iRecordId.ToString()+"**";
				
				objRowTxt = objDOC.CreateElement("RecordId");
					
				objRowTxt.InnerText="0";
				
				objLstRow.AppendChild(objRowTxt);

				objElement.AppendChild(objLstRow);
				objValues.InnerText=sValue;
				objDOC.FirstChild.AppendChild(objValues);
				
				return objDOC;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("CheckOptions.AddPaymentNotification.Error", m_iClientId),p_objEx);
			}
			finally
			{
                if (objRead != null)
                {
                    objRead.Dispose();
                }
                sbSql = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }

				objDOC=null;
				
				objNode=null;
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
			string sSql = string.Empty;
			string sFieldNames = string.Empty;
			string sFieldValues = string.Empty; 
			string[] arrValues=null;
			string[] arrRecord=null;
			string sUserId="";
			string sLobId="";
			int iNotifyType=0;
			int iRecordId=0;
			int iDupNoDays=0;
			int iDupCriteria=0;
            string sDeletedIds=string.Empty;
            string sPrinterName = string.Empty; //For r5 printer
            int iPaperBinForChecks=0;//For r5 printer
            int iPaperBinForEobs=0;//For R5 Printer
            string sDistributionType = string.Empty;
            string sPrintOptions = string.Empty;
            DbConnection objConn = null;
            DbTransaction objTran = null;
            DbCommand objCommand = null;
            string[] deletedIds = null;
            string inClause = string.Empty;
            
			try
			{
                
                objConn = DbFactory.GetDbConnection(base.ConnectString);
                objConn.Open();
                objCommand = objConn.CreateCommand();
                objTran = objConn.BeginTransaction();
                objCommand.Transaction = objTran;
                objCommand.CommandType = CommandType.Text;
                dictParams.Clear();
                sDeletedIds = XMLDoc.SelectSingleNode("//form/DeletedIds").InnerText;
                ArrayList arrlstSql=null;
                string sSQL="";
                if (sDeletedIds != "")
                {
                   sSQL = "DELETE FROM PAY_NOTIFY_USERS WHERE RECORD_ID IN ({0})";
                   deletedIds = sDeletedIds.Split(',');
                   sSQL = string.Format(sSQL, sDeletedIds);
                   arrlstSql = new ArrayList();
                   arrlstSql.Add(sSQL);
                   UTILITY.Save(arrlstSql, m_sDSN, m_iClientId);
                    sDeletedIds = string.Empty;
                }
                objXmlNodeList = XMLDoc.SelectNodes("//form/control");
				foreach(XmlElement objXmlElement in objXmlNodeList)
				{
                    switch(objXmlElement.GetAttribute("type").ToLower())
                    {
                        case "checkbox":
					    {
						    if (objXmlElement.InnerText!=null)
						    {
							    if (objXmlElement.InnerText.Equals("True"))
							    {
								    objXmlElement.InnerText="-1";
							    }
							    else
							    {
								    objXmlElement.InnerText="0";
							    }
						    }
						    else
						    {
							    objXmlElement.InnerText="0";
						    }
						    if(m_FieldList[objXmlElement.GetAttribute("name")] != null)
						    {
                                sSql += String.Format(" {0} = {1},", this.m_FieldList[objXmlElement.GetAttribute("name")], "~" + this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() + "~");
                                dictParams.Add(this.m_FieldList[objXmlElement.GetAttribute("name")].ToString(), objXmlElement.InnerText.ToUpper() == "NULL" ? "null" : objXmlElement.InnerText);
						    }
                            break;
					    }
                        case "code":
                        if (m_FieldList[objXmlElement.GetAttribute("name")] != null)
                        {
                            sSql += String.Format(" {0} = {1},", this.m_FieldList[objXmlElement.GetAttribute("name")], "~" + this.m_FieldList[objXmlElement.GetAttribute("name")].ToString() + "~");
                            dictParams.Add(this.m_FieldList[objXmlElement.GetAttribute("name")].ToString(), objXmlElement.GetAttribute("codeid") == string.Empty ? "0" : objXmlElement.GetAttribute("codeid"));
                        }
                        break;
                    }

				}
				if(sSql != string.Empty)
				{
					sSql = sSql.Substring(0,sSql.Length - 1);
					sSql = String.Format("UPDATE {0} SET {1} ",TableName,sSql);
				}
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='MaxAutoChecksBatch']"); 
				if (objNode.InnerText.Trim()=="")
				{
                    objNode.InnerText = "1";
				}
                 
                sSql = string.Format("UPDATE CHECK_OPTIONS SET MAX_AUTO_CHECKS={0}", "~MAX_AUTO_CHECKS~");
                dictParams.Add("MAX_AUTO_CHECKS", objNode.InnerText);
				objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear(); 
                objNode = XMLDoc.SelectSingleNode("//group/checkSchedule");
                sSql = string.Format("UPDATE CHECK_OPTIONS SET WEEKEND_SCHEDULE={0}", "~WEEKEND_SCHEDULE~");
                dictParams.Add("WEEKEND_SCHEDULE", objNode.InnerText);
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='DaysApproval']"); 
				if (objNode.InnerText.Trim()=="")
				{
					objNode.InnerText="0";
				}
                if (XMLDoc.SelectSingleNode("//form/control[@name='TimeInterval']").InnerText == "0")
                {
                    
                    sSql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_FOR_APPROVAL={0} , HOURS_FOR_APPROVAL=0", "~DAYS_FOR_APPROVAL~");
                    dictParams.Add("DAYS_FOR_APPROVAL", objNode.InnerText);
                }
                else
                {
                    sSql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_FOR_APPROVAL=0 , HOURS_FOR_APPROVAL={0}", "~HOURS_FOR_APPROVAL~");
                    dictParams.Add("HOURS_FOR_APPROVAL", objNode.InnerText);
                   
                }
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear(); 
                objNode = XMLDoc.SelectSingleNode("//form/DuplicatePaymentCheck");
                sSql = string.Format("UPDATE CHECK_OPTIONS SET DUP_PAY_CRITERIA={0}", "~DUP_PAY_CHECK~");
                dictParams.Add("DUP_PAY_CHECK", objNode.InnerText);
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='PreCheckOrgLvl']");
                sSql = string.Format("UPDATE CHECK_OPTIONS SET PRE_CHK_ORG_LEVEL={0}", "~PRE_CHK_ORG_LEVEL~");
                dictParams.Add("PRE_CHK_ORG_LEVEL", objNode.InnerText);
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='PolicylevelAccountforLSSpayments']");
                sSql = string.Format("UPDATE CHECK_OPTIONS SET POL_LVL_ACC_FOR_LSSPMT={0}", "~POL_LVL_ACC_FOR_LSSPMT~");
                dictParams.Add("POL_LVL_ACC_FOR_LSSPMT", objNode.InnerText);
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='PrintAdjusterOnStub']");
                sSql = string.Format("UPDATE CHECK_OPTIONS SET PRINT_ADJ_ON_STUB={0}", "~PRINT_ADJ_ON_STUB~");
                dictParams.Add("PRINT_ADJ_ON_STUB", objNode.InnerText);
                objCommand.CommandText = sSql;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = XMLDoc.SelectSingleNode("//form/TransValues");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					{
						sSql = "DELETE FROM SUP_HOLD_TRANS";
                        objCommand.CommandText = sSql;
                        DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                        objCommand.Parameters.Clear();
                        dictParams.Clear();
						arrValues=objNode.InnerText.Split(new char [] {','});
                        
						foreach(string strValue in arrValues)
						{
							if (!strValue.Trim().Equals(""))
							{
                                sSql = string.Format("INSERT INTO SUP_HOLD_TRANS(TRANS_TYPE_CODE) VALUES ({0})", "~TRANS_TYPE_CODE~");
                                dictParams.Add("TRANS_TYPE_CODE" , strValue);
                                objCommand.CommandText = sSql;
                                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                                objCommand.Parameters.Clear();
                                dictParams.Clear();
							}
						}
					}
				}
				sSql="DELETE FROM PAY_NOTIFY_USERS";
                
				 
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
				objNode=p_objXmlDocument.SelectSingleNode("//PaymentNotifyValues");
				arrRecord=objNode.InnerText.Split("**".ToCharArray());
                
				for(int i=0;i<arrRecord.Length;i++)
				{
					if (!arrRecord[i].Trim().Equals(""))
					{
						arrValues=arrRecord[i].Split(new char [] {'|'});
						sUserId=arrValues[0];
						sLobId=arrValues[1];
						iNotifyType=Conversion.ConvertStrToInteger(arrValues[2])+Conversion.ConvertStrToInteger(arrValues[3]);
                        iRecordId = Utilities.GetNextUID(m_sDSN, "PAY_NOTIFY_USERS", m_iClientId);
                         
                        sSql = string.Format("INSERT INTO PAY_NOTIFY_USERS(RECORD_ID,USER_ID,LINE_OF_BUS_CODE,NOTIFY_TYPE) VALUES({0},{1},{2},{3})", "~RECORD_ID~", "~USER_ID~", "~LINE_OF_BUS_CODE~", "~NOTIFY_TYPE~");
                        dictParams.Add("RECORD_ID", iRecordId.ToString());
                        dictParams.Add("USER_ID", sUserId);
                        dictParams.Add("LINE_OF_BUS_CODE", sLobId);
                        dictParams.Add("NOTIFY_TYPE", iNotifyType.ToString());
                          
                        objCommand.CommandText = sSql;
                        
                        DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                        objCommand.Parameters.Clear();
                        dictParams.Clear();
                        
					}
				}
				objNode=p_objXmlDocument.SelectSingleNode("//control[@name='DupCriteria']"); 
				iDupCriteria=Conversion.ConvertStrToInteger(objNode.InnerText);
				objNode=p_objXmlDocument.SelectSingleNode("//DupNoOfDays"); 
				iDupNoDays=Conversion.ConvertStrToInteger(objNode.InnerText);
                 
                sSql = string.Format("UPDATE CHECK_OPTIONS SET DUP_NUM_DAYS={0},DUP_PAY_CRITERIA={1}", "~DUP_NUM_DAYS~", "~DUP_PAY_CRITERIA~");
                dictParams.Add("DUP_NUM_DAYS", iDupNoDays.ToString());
                dictParams.Add("DUP_PAY_CRITERIA", iDupCriteria.ToString());
				 
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = XMLDoc.SelectSingleNode("//control[@name='DaysApprovalReserves']");
                if (objNode.InnerText.Trim() == "")
                {
                    objNode.InnerText = "0";
                }
                if (XMLDoc.SelectSingleNode("//form/control[@name='TimeIntervalAppRes']").InnerText == "0")
                {
                    sSql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_APP_RESERVES={0} , HOURS_APP_RESERVES=0", "~DAYS_APP_RESERVES~");
                    dictParams.Add("DAYS_APP_RESERVES", objNode.InnerText);
                    

                }
                else
                {                     
                    sSql = string.Format("UPDATE CHECK_OPTIONS SET DAYS_APP_RESERVES=0, HOURS_APP_RESERVES={0}", "~HOURS_APP_RESERVES~");
                    dictParams.Add("HOURS_APP_RESERVES", objNode.InnerText);
                    
                }
               
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = p_objXmlDocument.SelectSingleNode("//PrinterName"); 
                sPrinterName=objNode.InnerText;
                sSql = string.Format("UPDATE CHECK_OPTIONS SET PRINTER_NAME = {0}", "~PRINTER_NAME~");
                dictParams.Add("PRINTER_NAME", sPrinterName);
                 
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForChecks");
                iPaperBinForChecks = Conversion.ConvertStrToInteger(objNode.InnerText);
                 
                sSql = string.Format("UPDATE CHECK_OPTIONS SET CHECK_PAPER_BIN ={0}", "~CHECK_PAPER_BIN~");
                dictParams.Add("CHECK_PAPER_BIN", iPaperBinForChecks.ToString());
                 
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = p_objXmlDocument.SelectSingleNode("//PaperBinForEobs");
                iPaperBinForEobs = Conversion.ConvertStrToInteger(objNode.InnerText);
                 
                sSql = string.Format("UPDATE CHECK_OPTIONS SET EOB_PAPER_BIN ={0}", "~EOB_PAPER_BIN~");
                dictParams.Add("EOB_PAPER_BIN", iPaperBinForEobs.ToString());
                 
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='MaxPayees']");
                if (objNode.InnerText.Trim() == "")
                {
                   
                    objNode.InnerText = "1";
                }
                 
                sSql = string.Format("UPDATE CHECK_OPTIONS SET MAX_PAYEES={0}", "~MAX_PAYEES~");
                dictParams.Add("MAX_PAYEES", objNode.InnerText);
               
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();

                objNode = XMLDoc.SelectSingleNode("//form/control[@name='AccessGrpApprove']");
                if (objNode.InnerText.Trim() == "")
                {

                    objNode.InnerText = "1";
                }
                
                sSql = string.Format("UPDATE CHECK_OPTIONS SET ALLOW_SUP_GRP_APPROVE={0}", "~ALLOW_SUP_GRP_APPROVE~");
                dictParams.Add("ALLOW_SUP_GRP_APPROVE", objNode.InnerText);
                
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();

                objNode = XMLDoc.SelectSingleNode("//form/control[@name='AccessGrpApproveReserve']");
                if (objNode.InnerText.Trim() == "")
                {

                    objNode.InnerText = "1";
                }
                
                sSql = string.Format("UPDATE CHECK_OPTIONS SET ALLOW_SUP_GRP_APPROVE_RSV={0}", "~ALLOW_SUP_GRP_APPROVE_RSV~");
                dictParams.Add("ALLOW_SUP_GRP_APPROVE_RSV", objNode.InnerText);
                
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                sSql = "UPDATE CHECK_OPTIONS SET ZERO_ESCALATION_FUNDS=~ZERO_ESCALATION_FUNDS~, ZERO_ESCALATION_RESERVES=~ZERO_ESCALATION_RESERVES~";
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='ZeroEscalationFunds']");
                dictParams.Add("ZERO_ESCALATION_FUNDS", objNode.InnerText);
                objNode = XMLDoc.SelectSingleNode("//form/control[@name='ZeroEscalationReserves']");
                dictParams.Add("ZERO_ESCALATION_RESERVES", objNode.InnerText);
                objCommand.CommandText = sSql;
                
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql, dictParams);
                objCommand.Parameters.Clear();
                dictParams.Clear();
                objNode = p_objXmlDocument.SelectSingleNode("//form/control[@name='txtMapping']");
                arrRecord = objNode.InnerText.Split(",".ToCharArray());
                sSql = string.Format("DELETE FROM CHECK_PRINT_OPTIONS");
                DbWriter objWriter = null;
                DbFactory.ExecuteNonQuery(objCommand.Connection.ConnectionString, sSql);
                for (int i = 0; i < arrRecord.Length; i++)
                {
                    if (!arrRecord[i].Trim().Equals(""))
                    {
                        arrValues = arrRecord[i].Split(new char[] { '|' });
                        sDistributionType = arrValues[0];
                        sPrintOptions = arrValues[1];
                        objWriter = DbFactory.GetDbWriter(objCommand.Connection.ConnectionString);
                        objWriter.Tables.Add("CHECK_PRINT_OPTIONS");
                        objWriter.Fields.Add("DSTRBN_TYPE_CODE", sDistributionType);
                        objWriter.Fields.Add("PRINT_OPTION", sPrintOptions);

                        if (DbFactory.GetDatabaseType(objCommand.Connection.ConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                        {
                            int iRowId = Convert.ToInt32(DbFactory.ExecuteScalar(objCommand.Connection.ConnectionString, "SELECT SEQ_CHECK_PRINT_OPTIONS_ROW_ID.NEXTVAL FROM DUAL"));
                            objWriter.Fields.Add("ROW_ID", iRowId);
                        }
                        objWriter.Execute();
                    }
                }
                objTran.Commit();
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
                
				throw new RMAppException(Globalization.GetString("CheckOptions.Save.Error", m_iClientId),p_objEx);
			}
			finally
			{
				objXmlNodeList = null;
				objNode=null;
				arrValues=null;
                dictParams.Clear();
                if (objConn != null)
                    objConn.Dispose();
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
            string sDsnId = m_sDsnId;
            string sSecureDSN = m_sSecureDSN;
            XmlElement objElm;
            string strRowID = string.Empty;
            string sValues = "";
            XmlNode objNode = null;
            DbReader objRead = null;
            StringBuilder sbSql = null;
            LocalCache objCache = null;
            XMLDoc = p_objXmlDocument;
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//control[@name='RowID']");
                if (objElm != null)
                    strRowID = objElm.InnerText;
                if (strRowID != null && strRowID !="")
                {
                    sbSql = new StringBuilder();
                    sbSql.Append(" SELECT * FROM SCHEDULED_DATES where SCHEDULE_ROW_ID=" + strRowID);
                    objRead = DbFactory.GetDbReader(base.ConnectString, sbSql.ToString());
                    if (objRead.Read())
                    {
                        sValues = objRead.GetValue("SCHEDULE_DATE").ToString();

                        objNode = p_objXmlDocument.SelectSingleNode("//control[@name='ScheduleDate']");
                        if (objNode != null)
                        {
                            objNode.InnerText = Conversion.GetDBDateFormat(sValues, "d");
                        }
                        sValues = objRead.GetValue("SCHEDULE_DESCRIPTION").ToString();
                        objNode = p_objXmlDocument.SelectSingleNode("//control[@name='Description']");
                        if (objNode != null)
                        {
                            objNode.InnerText = sValues;
                        }
                    }
                    if (!objRead.IsClosed)
                       {
                            objRead.Close();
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
                throw new RMAppException(Globalization.GetString("CheckOptions.Get.Error", m_iClientId), p_objEx);
            }
            finally
            {
                objNode = null;
                if (objRead != null)
                {
                    objRead.Dispose();
                }
                sbSql = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }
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
            ArrayList alQuery=null;
			XmlNode objNode=null;
			string sSql = string.Empty;
            Int32 iRecCount = 0;
            Int32 iNextScheduleId = 0;
            string sUserid = UserId;
            string sAddedOn = "";
            string sUpdatedOn = "";
            string sScheduleDes = string.Empty;
            string sScheduleDate = string.Empty;
            Int32 iScheduleId = 0;
            try
            {
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleDate");
                sScheduleDate = objNode.InnerText;
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleDescription");
                sScheduleDes = objNode.InnerText.Trim();
                objNode = XMLDoc.SelectSingleNode("//Document/ScheduleDate/ScheduleId");
                iScheduleId = Convert.ToInt32(objNode.InnerText);
                sAddedOn = Conversion.ToDbDateTime(System.DateTime.Now);
                string dateFormat = Conversion.GetDateFormatForLanguageCode(lang_Code, m_iClientId, localConfig, connectionStrings);
                sScheduleDate = Conversion.ToDbDateTime(DateTime.ParseExact(sScheduleDate, dateFormat, null));
                sUpdatedOn = sAddedOn;
                sScheduleDate = sScheduleDate.Substring(0, 8);


                sSql = "SELECT NEXT_UNIQUE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";

                iNextScheduleId = Convert.ToInt32(DbFactory.ExecuteScalar(base.ConnectString, sSql.ToString()));

                if (iScheduleId != -1)
                {
                    sSql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID=" + iScheduleId;
                }
                else
                {
                    sSql = "SELECT COUNT(SCHEDULE_ROW_ID) FROM SCHEDULED_DATES WHERE SCHEDULE_DATE='" + sScheduleDate + "' AND SCHEDULE_DESCRIPTION='" + sScheduleDes + "'";
                }

                iRecCount = Convert.ToInt32(DbFactory.ExecuteScalar(base.ConnectString, sSql.ToString()));

                if (iRecCount > 0)
                {
                    sSql = "UPDATE SCHEDULED_DATES SET SCHEDULE_DESCRIPTION='" + sScheduleDes + "',";
                    sSql = sSql + " SCHEDULE_DATE='" + sScheduleDate + "',";
                    sSql = sSql + "UPDATED_BY_USER='" + sUserid + "',";
                    sSql = sSql + "DTTM_RCD_LAST_UPD='" + sUpdatedOn + "'";

                    if (iScheduleId != -1)
                    {
                        sSql = sSql + " WHERE SCHEDULE_ROW_ID=" + iScheduleId;
                    }
                    else
                    {
                        sSql = sSql + " WHERE SCHEDULE_DATE='" + sScheduleDate + "'";
                    }
                    DbFactory.ExecuteNonQuery(base.ConnectString, sSql);
                }
                else
                {
                    sSql = "INSERT INTO SCHEDULED_DATES(SCHEDULE_ROW_ID,SCHEDULE_DATE,SCHEDULE_DESCRIPTION,DTTM_RCD_ADDED,DTTM_RCD_LAST_UPD,ADDED_BY_USER,UPDATED_BY_USER)";
                    sSql = sSql + "values (" + iNextScheduleId + ",'" + sScheduleDate + "','" + sScheduleDes + "','" + sAddedOn + "',' ','" + sUserid + "',' ')";

                    alQuery = new ArrayList();
                    alQuery.Add(sSql);
                    sSql = "UPDATE GLOSSARY SET NEXT_UNIQUE_ID=" + (iNextScheduleId + 1) + " WHERE SYSTEM_TABLE_NAME ='SCHEDULED_DATES'";
                    alQuery.Add(sSql);
                    base.Save(alQuery);
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.SaveSchedule.Error", m_iClientId), p_objEx);
            }
            finally
            {

                alQuery = null;
                objNode = null;
            }
        }

        /// <summary>
        /// Function Gets data to populate Screen
        /// </summary>
        /// <param name="p_objXmlIn">Xml containing the Parameters for the function</param>
        
        public void DeleteSchedule(XmlDocument p_objXmlIn)
        {
            XMLDoc = p_objXmlIn;

            string sSchedueId = string.Empty;
            string sSql = string.Empty;

            try
            {
                sSchedueId = XMLDoc.SelectSingleNode("//SetCriteria/ScheduleId").InnerText;
                sSql = "DELETE FROM SCHEDULED_DATES WHERE SCHEDULE_ROW_ID=" + sSchedueId;
                DbFactory.ExecuteNonQuery(base.ConnectString, sSql);
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("CheckOptions.DeleteSchedule.Error", m_iClientId), p_objEx);
            }
            finally
            {
                XMLDoc = null;
            }
        }
    }
}
