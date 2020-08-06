using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Security.Encryption;
using Claims.Settings;
using System;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Claims.Models;

namespace Claims.Application.RMUtilities
{
    /// <summary>
    ///Purpose :   This class Creates, Edits, Fetches Line of business information.
    /// </summary>
    public class LOCParms
	{
        #region Input XML
        /*
		<LOBParms>
			<Options>
			<ReserveOptions>
			<optClosedReserves1>0</optClosedReserves1>
			<optClosedReserves2>0</optClosedReserves2>
			<optClosedReserves3>0</optClosedReserves3>
			<optReserveTracking>1</optReserveTracking> 
			<optClosedReserves4>
			</optClosedReserves4>
			<AdjustReservesCheck>0</AdjustReservesCheck>
			<AutoAdjustPerReserve>-1</AutoAdjustPerReserve>
			<CollResBal>0</CollResBal>
			<chkInsuff>0</chkInsuff>
			<ResClaimType>0</ResClaimType>
			<ReserveClaimTypes></ReserveClaimTypes>
			<NoResAdjBelowZero>
			</NoResAdjBelowZero>
			<ClaimTypes>55</ClaimTypes>
			<ReserveTypes>375 376 1069 378</ReserveTypes>
	         
			</ReserveOptions>
			<ClaimOptions>
			<IncClmTypeFlag>0</IncClmTypeFlag>
			<IncYearFlag>-1</IncYearFlag>
			<IncLobCodeFlag>0</IncLobCodeFlag>
			<IncOrgFlag>0</IncOrgFlag>
			<optTrigger>1</optTrigger>
			<LevelTypes>1006</LevelTypes>
			<Duplicate>-1</Duplicate>
			<PeriodTypes>1737</PeriodTypes>
	      
			<CaptionTypes>1007</CaptionTypes>

			<UseAdjusterText>0</UseAdjusterText>
			<DupClaimCriteria>
	      
			</DupClaimCriteria>
			</ClaimOptions>
			<AutoCloseOptions>
			<AutoCloseTransTypeCode>375</AutoCloseTransTypeCode>
			</AutoCloseOptions>
			<AutoAdjustOptions>
			<AutoAdjustTransTypeCode>3787</AutoAdjustTransTypeCode>

			</AutoAdjustOptions>
			</Options>
			<LineOfBusiness>
	  
			</LineOfBusiness>
		</LOBParms>
		*/
        #endregion

        #region Output Xml
        /*
		 <LOBParms>
		<Options>
			<ReserveOptions>
			<optClosedReserves1>0</optClosedReserves1>
			<optClosedReserves2>0</optClosedReserves2>
			<optClosedReserves3>0</optClosedReserves3>
			<optClosedReserves4>
			</optClosedReserves4>
			<AdjustReservesCheck>0</AdjustReservesCheck>
			<AutoAdjustPerReserve>-1</AutoAdjustPerReserve>
			<CollResBal>0</CollResBal>
			<chkInsuff>0</chkInsuff>
			<ResClaimType>0</ResClaimType>
			<NoResAdjBelowZero>
			</NoResAdjBelowZero>
			<optReserveTracking>1</optReserveTracking>
			<ClaimTypes>
				<Types value="4547">11 - 11</Types>
				<Types value="4548">33 - 33</Types>
				<Types value="4085">97 - 8</Types>
				<Types value="2439">APD - Auto Property Damage</Types>
				<Types value="55">BI - Bodily Injury</Types>
				<Types value="1736">EO - Errors &amp; Omissions</Types>
				<Types value="59">NA. - Not Applicable</Types>
				<Types value="4084">OP - oj</Types>
				<Types value="60">PD - Property Damage</Types>
				<Types value="5243">TST - TEST MITS4939</Types>
			</ClaimTypes>
			<ReserveTypes>
				<Reserves>
				<Reserve value="369">I Indemnity</Reserve>
				<Reserve value="370">M Medical</Reserve>
				<Reserve value="371">L Litigation</Reserve>
				<Reserve value="372">C Compensation</Reserve>
				<Reserve value="374">O Other</Reserve>
				<Reserve value="375">PD Property Damage</Reserve>
				<Reserve value="376">BI Bodily Injury</Reserve>
				<Reserve value="377">CA Cargo</Reserve>
				<Reserve value="378">EQ Equipment</Reserve>
				<Reserve value="1068">A Adjusting</Reserve>
				<Reserve value="1069">LG Legal</Reserve>
				<Reserve value="3562">NONPOST Non-Postable</Reserve>
				<Reserve value="4004">MJ MJ</Reserve>
				</Reserves>
			</ReserveTypes>
			</ReserveOptions>
			<ClaimOptions>
			<IncClmTypeFlag>0</IncClmTypeFlag>
			<IncYearFlag>-1</IncYearFlag>
			<IncLobCodeFlag>0</IncLobCodeFlag>
			<IncOrgFlag>0</IncOrgFlag>
			<optTrigger>1</optTrigger>
			<LevelTypes>
				<Types value="1005">Client</Types>
				<Types value="1006" selected="1">Company</Types>
				<Types value="1007">Operation</Types>
				<Types value="1008">Region</Types>
				<Types value="1009">Division</Types>
				<Types value="1010">Location</Types>
				<Types value="1011">Facility</Types>
				<Types value="1012">Department</Types>
			</LevelTypes>
			<Duplicate>-1</Duplicate>
			<PeriodTypes>
				<Types value="1737" selected="1">PB - Bi-Weekly</Types>
				<Types value="1038">PD - Day</Types>
				<Types value="1040">PM - Month</Types>
				<Types value="1041">PQ - Quarter</Types>
				<Types value="1039">PW - Week</Types>
				<Types value="1042">PY - Year</Types>
			</PeriodTypes>
			<CaptionTypes>
				<Types value="1005">Client</Types>
				<Types value="1006">Company</Types>
				<Types value="1007" selected="1">Operation</Types>
				<Types value="1008">Region</Types>
				<Types value="1009">Division</Types>
				<Types value="1010">Location</Types>
				<Types value="1011">Facility</Types>
			</CaptionTypes>
			<UseAdjusterText>0</UseAdjusterText>
			<DupClaimCriteria>
				<Types value="0">0 - No Additional Criteria</Types>
				<Types value="1">1 - Department and Event Date within X Days</Types>
				<Types value="2">2 - Operation Org Level, Clmnt Last Name and Event Date within X Days</Types>
				<Types value="3" selected="1">3 - Dept, Clm Type, Clmnt SS#, and Event Date within 56 Days</Types>
			</DupClaimCriteria>
			</ClaimOptions>
			<AutoCloseOptions>
			<AutoCloseTransTypeCode>
				<Types value="375">PD Property Damage</Types>
			</AutoCloseTransTypeCode>
			</AutoCloseOptions>
			<AutoAdjustOptions>
			<AutoAdjustTransTypeCode>
				<Types value="3787">AFRT Air Freight</Types>
			</AutoAdjustTransTypeCode>
			</AutoAdjustOptions>
		</Options>
		<LineOfBusiness>
			<Types value="844">DI - Short Term Disability</Types>
			<Types value="241">GC - General Claims</Types>
			<Types value="242">VA - Vehicle Accident Claims</Types>
			<Types value="243">WC - Workers' Compensation </Types>
            <Types value="847">HC - Health Claims</Types>
		</LineOfBusiness>
	</LOBParms>
		*/
        #endregion

        #region Private variables
        /// <summary>
        /// String Array for Base Class fields
        /// </summary>
        private string[,] arrFields = {
            {"CLM_ACC_LMT_FLAG","CLM_ACC_LMT_FLAG"},
            {"NO_WEEKS_PER_MONTH","NO_WEEKS_PER_MONTH"},
            {"PAY_DET_LMT_FLAG","PAY_DET_LMT_FLAG"},
            {"PAY_LMT_FLAG","PAY_LMT_FLAG"},
            {"PRT_CHK_LMT_FLAG","PRT_CHK_LMT_FLAG"},
            {"RES_LMT_FLAG","RES_LMT_FLAG"},
            {"LINE_OF_BUS_CODE","LINE_OF_BUS_CODE"},
            {"EVENT_TRIGGER","EVENT_TRIGGER"},
            {"EST_NUM_OF_CLAIMS","EST_NUM_OF_CLAIMS"},
            {"PER_CL_LMT_FLAG","PER_CL_LMT_FLAG"},
            {"DUP_PAY_CRITERIA","DUP_PAY_CRITERIA"},
            {"DUP_NUM_DAYS","DUP_NUM_DAYS"},
            {"USE_CLAIM_PROGRESS_NOTES","USE_CLAIM_PROGRESS_NOTES"},
            {"USE_CLAIM_COMMENTS","USE_CLAIM_COMMENTS"},
            {"IncludeScheduledChecks","INC_SCHEDULED_CHECKS"},
            {"optClosedReserves1","BAL_TO_ZERO"},
            {"optClosedReserves3","NEG_BAL_TO_ZERO"},
            {"AllocateAutoChecks","ALLOCATION_FUNDSAUTO"},
            {"DisplayAllocation","DISPLAY_ALLOCATION"},
            {"RsvAdjType","RSV_ADJ_TYPE"},
            {"AdjRsvPercent","ADJ_RSV_PERCENT"},
            {"AdjustReservesCheck","ADJ_RSV"},
            {"AutoAdjustPerReserve","ADJ_RSV_CLAIM"},
            {"UseReserveWorksheet","USE_RSV_WK"},
            {"AttachReserveWorksheet","ATTACH_RSV_WK"},
            {"ReasonCommentsRequiredRSW","REASON_COMMENTS_RSV_WK"},
            {"CollResBal","COLL_IN_RSV_BAL"},
            {"CollIncBal","COLL_IN_INCUR_BAL"},
            {"chkInsuff","INSUF_FUNDS_FLAG"},
            {"chkInsuffAutoPay","USE_AUTOCHK_RESERVE_FLAG"},
            {"chkEnableDiary","ENABLE_DIARY_FLAG"},
            {"chkEnableDiaryForAutoChecks","DIARY_FLAG_FOR_AUTO_CHECKS"},
            {"ResClaimType","RES_BY_CLM_TYPE"},
            {"IncClmTypeFlag","INC_CLM_TYPE_FLAG"},
            {"IncYearFlag","INC_YEAR_FLAG"},
            {"NoResAdjBelowZero","NONEG_RES_ADJ_FLAG"},
            {"IncLobCodeFlag","INC_LOB_CODE_FLAG"},
            {"IncOrgFlag","INC_ORG_FLAG"},
            {"LevelTypes","ORG_TABLE_ID"},
            {"Duplicate","DUPLICATE_FLAG"},
            {"PeriodTypes","DURATION_CODE"},
            {"CaptionTypes","CAPTION_LEVEL"},
            {"UseAdjusterText","USE_ADJTEXT"},
            {"UseISOClaimSubmission","USE_ISO_SUBMISSION"},
            {"UseEnhPol","USE_ENH_POL_FLAG"},
            {"IsPolicyFilter","IS_POLICY_FILTER"},
             {"AllowToApplyDedPayments", "ALLOW_TO_APPLY_DED"},
             {"DedRecTransactionType", "DED_REC_TRANS_TYPE"},
             {"DedRecReserveType", "DED_REC_RESERVE_TYPE"},
             {"DedRecTransactionTypeMapping", "DED_REC_TRANS_TYPE"},
             {"DedRecReserveTypeMapping", "DED_REC_RESERVE_TYPE"},
             {"ShowRecoveryReserveRowWhenDeductibleIsOn", "SHOW_RECOVERY_RESERVE_ROW"},
            {"DedRecoveryIdentifierChar", "DED_RECOVERY_IDENTIFIER_CHAR"},
            {"EnableDiminishingDedFirstParty", "DIM_DED_FP_FLAG"},
            {"EnableSharedAggregateDedThirdParty", "SHARED_AGG_DED_TP_FLAG"},
            {"EnableDistributionDedAmtToSubsequentPmtThirdParty", "DIS_DED_AMT_SUB_PMT_TP_FLAG"},
            {"DimPercentPeryrNum","DIM_PERCENT_PERYR_NUM"},
            {"PreventPrintZeroCheck","PREVENT_ZEROCHECK_FLAG"},
            {"DirectToPrinter","DIRECT_TO_PRINTER"},
             {"PrinterName","PRINTER_NAME"},
              {"PaperBinForLetters","LETTER_PAPER_BIN"},
              {"PreventCollectionForAllRsvTypes", "RESTRICT_COLL_ALL_RSV_TYPE"},
              {"PreventCollectionForPerRsvTypes", "RESTRICT_COLL_PER_RSV_TYPE"},
              {"AddRecoveryReservetoTotalBalanceAmount","ADD_RCV_RSV_TO_BAL_AMT"},
              {"AddRecoveryReservetoTotalIncurredAmount","ADD_RCV_RSV_TO_INC_AMT"},
              {"PerRsvCollInRsvBal","PER_RSV_COLL_IN_RSV_BAL"},
              {"PerRsvCollInIncBal","PER_RSV_COLL_IN_INCR_BAL"},
              {"ManualDedRecoveryIdentifierChar", "MAN_DED_RECOVERY_IDENTIFIER"},
              {"PolClaimDuplicateCriteria","POL_DUP_CLM_CRITERIA"},
              {"PolClaimDupXDays","POL_DUP_NUM_DAYS"},
               {"UseLimitTracking","USE_LIMIT_TRACKING"},
               {"UseMultipleClasses","USE_MULTIPLE_CLASSES"},
               {"DeceasedPartyValidation","DECEASED_PARTY_VALIDATION"},
              {"UseAWD","USE_AWD"},
               {"DisablePaymentDateValidation","DIS_PAY_DATE_VALIDATION"}
        };

		/// <summary>
		/// Connection string
		/// </summary>
		private string m_sDSN = string.Empty;
        private string m_sUserName = string.Empty;
        /// <summary>
        /// Language code of the user logged in
        /// </summary>
        private int m_iLangCode = 0; 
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
        public string DSN
		{
			set
			{
				m_sDSN=value;
			}	

		}
       
        public int LanguageCode
        {
            get
            {
                return m_iLangCode;
            }
            set
            {
                m_iLangCode = value;
            }
        }
        public string DedReserveType { get; set; }
        public string DedTransactionType { get; set; }
		#endregion

		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <param name="p_sConnectString">Connection string</param>
		public LOCParms(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys) 
		{
            localConfig = configJson;
            m_sDSN =p_sConnectString;
            m_iClientId = p_iClientId; 
            connectionStrings = ConnectionStringKeys;
        }

        // Changes made for Audit table
        public LOCParms(string p_sConnectString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_sDSN = p_sConnectString;
            m_sUserName = p_sUserName;
            m_iClientId = p_iClientId; 
            connectionStrings = ConnectionStringKeys;
        }
		#endregion

		#region Public Functions
		
		/// <summary>
		/// Gets the Reserve type
		/// </summary>
		/// <param name="p_objDOC">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the Reserve types</returns>
		public XmlDocument GetReserveType(XmlDocument p_objDOC)
		{
			XmlDocument objDOM=null;
			XmlNode objNode=null;
			XmlElement objElemParent=null;
			XmlElement objElemChild=null;
			XmlElement objElemTemp=null;
			string sSQL="";
			string sLobCode="";
			string sReserveByClaim="";
			string sClaimCode="";
			DbReader objReader=null;
			try
			{
				objNode=p_objDOC.SelectSingleNode(".//LineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sLobCode=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//ResClaimType");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sReserveByClaim=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//SelectedClaimTypes");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					{
						sClaimCode=objNode.InnerText;
					}
				}
				objDOM =new XmlDocument();
				objElemParent = objDOM.CreateElement("LOBParms");
				objDOM.AppendChild(objElemParent);
				objElemChild=objDOM.CreateElement("Reserves");
				objDOM.FirstChild.AppendChild(objElemChild);
				if (Conversion.ConvertStrToBool(sReserveByClaim.Trim()))
                {   
                    sSQL = "SELECT SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_CLM_TYPE_RES, CODES_TEXT, CODES " +
                    "WHERE SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                    "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_CLM_TYPE_RES.LINE_OF_BUS_CODE = " + sLobCode + " AND SYS_CLM_TYPE_RES.CLAIM_TYPE_CODE=" + sClaimCode +
                    " ORDER BY CODES_TEXT.CODE_DESC";
					
						
				}
				else
                {   
                    sSQL = "SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES " +
                        "WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                        "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + sLobCode +
                        " ORDER BY CODES_TEXT.CODE_DESC";
				}
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("Reserve");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_TYPE_CODE")));

                        objElemTemp.InnerText = objReader.GetString("SHORT_CODE") + " " + objReader.GetString("CODE_DESC");
                        objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);
                    }
                }
				return objDOM;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId),p_objEx);
			}
			finally
			{
				objDOM=null;
				objNode=null;
				objElemParent=null;
				objElemChild=null;
				objElemTemp=null;
			}
		}
		/// <summary>
		/// Updates Claim Reserve Type
		/// </summary>
		/// <param name="p_objDOC">Input Xml containing parameters</param>
		/// <returns>True/False</returns>
		public bool UpdateSysClaimTypeReserve(XmlDocument p_objDOC)
		{
			string sSQL="";
			XmlNode objNode=null;
			string sLobCode="";
			int iTableId=0;
			LocalCache objCache=null;
			ArrayList alSql=null;
			DbReader objRead=null;
			DbReader objRead1=null;
			string sResByClaimType="";
			try
			{
				objNode=p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sLobCode=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//ResClaimType");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sResByClaimType=objNode.InnerText;
				}
			
				alSql=new ArrayList();

				for(int i=13;i<= arrFields.GetUpperBound(0);i++)
				{
					string sValue1=arrFields[i,0];
					string sValue2=arrFields[i,1];
					p_objDOC.PreserveWhitespace=false;
					objNode=p_objDOC.SelectSingleNode(".//"+sValue1);
					string sTemp="";
					if(objNode != null)
					{
						if (objNode.Attributes["type"]!=null)
						{
							if (objNode.Attributes["type"].Value.Equals("checkbox") || objNode.Attributes["type"].Value.Equals("radio"))
							{
								if (objNode.InnerText!=null)
								{
									if (Conversion.ConvertStrToBool(objNode.InnerText.Trim()))
									{
										sTemp="-1";
									}
									else
									{
										sTemp="0";
									}
								}
								else
								{
									sTemp="0";
								}
							}
							sSQL += String.Format(" {0} = {1}," , sValue2, sTemp == ""? "null" : "'" + sTemp + "'");
						}
						else
						{
							if (objNode.InnerText!=null)
							{
								sSQL += String.Format(" {0} = {1}," , sValue2, objNode.InnerText.ToUpper() == ""? "null" : "'" + objNode.InnerText + "'");
							}
						}
					}
				}
				if(sSQL != string.Empty)
				{
					sSQL = sSQL.Substring(0,sSQL.Length - 1);
					sSQL = String.Format("UPDATE {0} SET {1} WHERE {2}","SYS_PARMS_LOB",sSQL," LINE_OF_BUS_CODE ="+sLobCode);
				}
				alSql.Add(sSQL);
				
				sSQL="DELETE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = "+sLobCode;
				alSql.Add(sSQL);

				if (!Conversion.ConvertStrToBool(sResByClaimType))
				{
					sSQL="DELETE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE = "+sLobCode;
					alSql.Add(sSQL);
					
					sSQL = "SELECT DISTINCT RESERVE_TYPE_CODE, LINE_OF_BUS_CODE FROM";
					sSQL = sSQL + " SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = " + sLobCode;

                    using (objRead = DbFactory.GetDbReader(m_sDSN, sSQL))
                    {
                        if (objRead != null)
                        {
                            objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);
                            iTableId = objCache.GetTableId("CLAIM_TYPE");
                            objCache.Dispose();
                            while (objRead.Read())
                            {
                                sSQL = "SELECT DISTINCT CLAIM_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = " + sLobCode;
                                using (objRead1 = DbFactory.GetDbReader(m_sDSN, sSQL))
                                {
                                    if (objRead1 != null)
                                    {
                                        while (objRead1.Read())
                                        {
                                            sSQL = "INSERT INTO SYS_CLM_TYPE_RES (LINE_OF_BUS_CODE, RESERVE_TYPE_CODE, CLAIM_TYPE_CODE) VALUES('" + objRead.GetValue(1) + "','" + objRead.GetValue(0) + "','" + objRead1.GetValue(0) + "')";
                                            alSql.Add(sSQL);
                                        }
                                    }
                                }

                                sSQL = "INSERT INTO SYS_LOB_RESERVES(reserve_type_code,LINE_OF_BUS_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('" + objRead.GetValue(0) + "','" + objRead.GetValue(1) + "','" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                                alSql.Add(sSQL);
                            }
                        }
                    }			
				}
				else
				{
                    using (objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                        iTableId = objCache.GetTableId("CLAIM_TYPE");

					sSQL="INSERT INTO SYS_CLM_TYPE_RES (LINE_OF_BUS_CODE, RESERVE_TYPE_CODE, CLAIM_TYPE_CODE) ";
					sSQL = sSQL + "SELECT CODES.LINE_OF_BUS_CODE, SYS_LOB_RESERVES.RESERVE_TYPE_CODE, CODES.CODE_ID "
						+"FROM SYS_LOB_RESERVES, CODES WHERE CODES.LINE_OF_BUS_CODE = " + sLobCode + " AND CODES.TABLE_ID = " +iTableId.ToString()
						+" AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = CODES.LINE_OF_BUS_CODE";
					alSql.Add(sSQL);
				}

				sSQL="UPDATE GLOSSARY SET DTTM_LAST_UPDATE ="+Conversion.ToDbDateTime(DateTime.Now)+ " WHERE SYSTEM_TABLE_NAME ='SYS_LOB_RESERVES'";
				alSql.Add(sSQL);
                UTILITY.Save(alSql, m_sDSN, m_iClientId);
				return true;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.UpdateSysClaimTypeReserve.Error", m_iClientId),p_objEx);
			}
		}
		
		/// <summary>
		/// Saves duplicate number of Days
		/// </summary>
		/// <param name="p_objDOC">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public XmlDocument SaveDupNoOfDays(XmlDocument p_objDOC)
		{
			string sSQL="";
			XmlNode objNode=null;
			ArrayList alSql=null;
			string sDupPayCriteria="";
			string sLobCode="";
			SortedList objList=null;
			XmlElement objElemTempTypes=null;
			XmlElement objElemTemp=null;
			string sDupDays="";
            StringBuilder sbSQL = null; 
            DbConnection objConn = null; 
			try
			{
				alSql=new ArrayList();
				objNode=p_objDOC.SelectSingleNode(".//DupCriteriaValues");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sDupPayCriteria=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//LineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sLobCode=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//DupNoOfDays");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					{
						sSQL="UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS="+objNode.InnerText
							+",DUP_PAY_CRITERIA="+ sDupPayCriteria+ " WHERE LINE_OF_BUS_CODE= " + sLobCode;
						alSql.Add(sSQL);
					}
				}
				
				objList=new SortedList();

                sbSQL = new StringBuilder();
                objConn = DbFactory.GetDbConnection(m_sDSN);
                objConn.Open();
                
                objList.Add(0, "0 - No Additional Criteria");
                objList.Add(1, "1 - Department and Event Date within X Days");
                objList.Add(2, "2 - Operation Org Level and Event Date within X Days");
                objList.Add(3, "3 - Dept, Clm Type and Event Date within X Days");
               
                    objList.Add(4, "4 - Policy Number, Claim Type and Event Date within X days");
             
				objElemTemp = (XmlElement)p_objDOC
					.SelectSingleNode("//DupClaimCriteria");
				objElemTemp.InnerText="";
				IDictionaryEnumerator objEnum=objList.GetEnumerator();
				sDupDays=objNode.InnerText;

				while (objEnum.MoveNext())
				{
					objElemTempTypes=p_objDOC.CreateElement("Types");
					objElemTempTypes.SetAttribute("value",objEnum.Key.ToString());
					objElemTempTypes.InnerText=objEnum.Value.ToString();
					if (sDupPayCriteria.ToString().Equals(objEnum.Key.ToString()))
					{
						objElemTempTypes.SetAttribute("selected","1");
						if (!sDupDays.Trim().Equals(""))
						{
							objElemTempTypes.InnerText=objElemTempTypes.InnerText.Replace("X",sDupDays);
						}
					}
					objElemTemp.AppendChild(objElemTempTypes);
				}
				return p_objDOC;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", m_iClientId),p_objEx);
			}
			finally
			{
			    objNode=null;
			    alSql=null;
                objList = null;
                objElemTempTypes = null;
                objElemTemp = null;
			}
			
		}
       
        /// <summary>
        /// SaveDupPolNoOfDays
        /// </summary>
        /// <param name="p_objDOC"></param>
        /// <returns></returns>
        public bool SaveDupPolNoOfDays(XmlDocument p_objDOC)
        {
            string sSQL = string.Empty;
            XmlNode objNode = null;
            string sDupPayCriteria = string.Empty;
            string sDupFlag = string.Empty;
            string sLobCode = string.Empty;
            string sDupDays = string.Empty;
            ArrayList alSql = null;
            try
            {
                alSql = new ArrayList();
                objNode = p_objDOC.SelectSingleNode(".//SelectedPolClaimDuplicateCriteria");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        sDupPayCriteria = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//PolClaimDupXDays");
                if (Conversion.ConvertStrToBool(sDupFlag)) sDupFlag = "-1"; else  sDupFlag = "0";
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                    {
                        sSQL = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS=" + objNode.InnerText
                            + ",POL_DUP_CLM_CRITERIA=" + sDupPayCriteria + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                        alSql.Add(sSQL);
                    }
                }
                UTILITY.Save(alSql, m_sDSN, m_iClientId);
                return true;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", m_iClientId), p_objEx);
            }
        }
       
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument Get(XmlDocument  p_objXmlDocument)
		{
			XmlDocument objDOM=null;
			XmlElement objElemParent=null;
			XmlElement objElemChild=null;
			XmlElement objElemTempTypes=null;
			XmlElement objElemTemp=null;
			DbReader objReader=null;
			StringBuilder objSql=null;
			XmlNode objNode=null;
			LocalCache objCache=null;
            StringBuilder sbSQL = null;
            DbConnection objConn = null; 
			int iTableId=0;
			string sDupDays= string.Empty;
			string sOrgId = string.Empty;
			string sDurationCode= string.Empty;
			string sCaptionLevel= string.Empty;
			int iDupCriteria=0;
			SortedList objList=null;
			string sResByClaimType= string.Empty;
			DataSet objDs=null;
			XmlDocument objDocTemp=null;
			string sTemp= string.Empty;
			string sLobCode= string.Empty;
			int iCount=0;
            XmlElement objElem = null;
            bool bAddLOB = false;
            SysSettings objSysSettings = null;
            string sIsPolicySystemInterface = string.Empty;
            string sPrinterName = string.Empty;
            string selectedItem = "0";
			try
			{
                objSysSettings = new SysSettings(m_sDSN, m_iClientId, localConfig, connectionStrings);
				objNode=p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					{
						if (!string.IsNullOrEmpty(objNode.InnerText) && objNode.InnerText != "0")
							sLobCode=objNode.InnerText;
					}
				}
				objDOM =new XmlDocument();
                using (objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                {
                    objElem = objDOM.CreateElement("LOB");
                    objDOM.AppendChild(objElem);
                    objElemParent = objDOM.CreateElement("LOBParms");
                    objDOM.FirstChild.AppendChild(objElemParent);
                    objElemChild = objDOM.CreateElement("Options");
                    objDOM.FirstChild.FirstChild.AppendChild(objElemChild);
                    iTableId = objCache.GetTableId("LINE_OF_BUSINESS");

                    using (objDs = UTILITY.GetCodeList(iTableId.ToString(), m_sDSN, m_iClientId))
                    {
                        objElemTemp = objDOM.CreateElement("LineOfBusiness");
                        if (objDs.Tables[0] != null)
                        {
                            foreach (DataRow dr in objDs.Tables[0].Rows)
                            {
                                bAddLOB = false;
                                switch (Conversion.ConvertObjToStr(dr["SHORT_CODE"]))
                                {
                                    case "GC":
                                        if (objSysSettings.UseGCLOB)
                                            bAddLOB = true;
                                        break;
                                    case "DI":
                                        if (objSysSettings.UseDILOB)
                                            bAddLOB = true;
                                        break;
                                    case "PC":
                                        if (objSysSettings.UsePCLOB)
                                            bAddLOB = true;
                                        break;
                                    case "VA":
                                        if (objSysSettings.UseVALOB)
                                            bAddLOB = true;
                                        break;
                                    case "WC":
                                        if (objSysSettings.UseWCLOB)
                                            bAddLOB = true;
                                        break;
                                    case "HC":
                                        if (objSysSettings.UseHCLOB)
                                            bAddLOB = true;
                                        break;
                                    case "LC":
                                        if (objSysSettings.UseLCLOB)
                                            bAddLOB = true;
                                        break;
                                }

                                if (bAddLOB)
                                {
                                    objElemTempTypes = objDOM.CreateElement("Types");
                                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["SHORT_CODE"] + " - " + Conversion.ConvertObjToStr(dr["CODE_DESC"])));
                                    objElemTemp.AppendChild(objElemTempTypes);
                                    if (sLobCode.Trim().Equals(""))
                                        sLobCode = Conversion.ConvertObjToStr(dr["CODE_ID"]);
                                    if (sLobCode.Trim().Equals(Conversion.ConvertObjToStr(dr["CODE_ID"])))
                                    {
                                        selectedItem = Conversion.ConvertObjToStr(dr["CODE_ID"]);
                                    }
                                    iCount++;
                                }
                            }
                        }
                    }

                    objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);

                    objElemTemp = objDOM.CreateElement("SelectedLineOfBusiness");
                    objElemTemp.InnerText = selectedItem;
                    objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);
                    selectedItem = "0";

                    if (!sLobCode.Equals(""))
                    {
                        objSql = new StringBuilder();

                        objSql.Append("SELECT ");

                        for (int i = 0; i <= arrFields.GetUpperBound(0); i++)
                        {
                            if (i > 0)
                            {
                                objSql.Append(", ");
                            }
                            objSql.Append(arrFields[i, 1]);

                        }

                        objSql.Append(string.Format(" FROM {0} WHERE LINE_OF_BUS_CODE = {1}", "SYS_PARMS_LOB", sLobCode));
                        using (objReader = DbFactory.GetDbReader(m_sDSN, objSql.ToString()))
                        {
                            if (objReader.Read())
                            {
                                sOrgId = Conversion.ConvertObjToStr(objReader.GetValue("ORG_TABLE_ID"));
                                sDurationCode = Conversion.ConvertObjToStr(objReader.GetValue("DURATION_CODE"));
                                sCaptionLevel = Conversion.ConvertObjToStr(objReader.GetValue("CAPTION_LEVEL"));


                                objElemParent = objDOM.CreateElement("ReserveOptions");
                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                                objElemTemp = objDOM.CreateElement("optClosedReserves1");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("BAL_TO_ZERO"));

                                objElemParent.AppendChild(objElemTemp);

                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("optClosedReserves3");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NEG_BAL_TO_ZERO"));

                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("optClosedReserves4");
                                if (objReader.GetInt16("BAL_TO_ZERO") == 0 && objReader.GetInt16("NEG_BAL_TO_ZERO") == 0)
                                    objElemTemp.InnerText = "-1";
                                else
                                    objElemTemp.InnerText = "0";

                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("AdjustReservesCheck");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ADJ_RSV"));
                                objElemParent.AppendChild(objElemTemp);

                                string sRSWTemp = string.Empty;
                                objElemTemp = objDOM.CreateElement("UseReserveWorksheet");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_RSV_WK"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("AttachReserveWorksheet");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ATTACH_RSV_WK"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("ReasonCommentsRequiredRSW");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("REASON_COMMENTS_RSV_WK"));
                                objElemParent.AppendChild(objElemTemp);

                                //objElemTemp = objDOM.CreateElement("RSWCLaimTypes");

                                using (objDs = DbFactory.GetDataSet(m_sDSN, "SELECT CLAIM_TYPE_CODE FROM SYS_LOB_RSW_CLAIM_TYPE WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId))
                                {
                                    if (objDs.Tables[0] != null)
                                    {
                                        foreach (DataRow dr in objDs.Tables[0].Rows)
                                        {
                                            //objElemTempTypes = objDOM.CreateElement("Types");
                                            //objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]));
                                            sRSWTemp = sRSWTemp + " " + Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]);
                                            //objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["CLAIM_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                                            //objElemTemp.AppendChild(objElemTempTypes);
                                        }
                                    }
                                }

                                //objElemTemp.SetAttribute("codeid", sRSWTemp);
                                //objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("GetAllRSWClaimTypes");
                                objElemTemp.InnerText = sRSWTemp;
                                objElemParent.AppendChild(objElemTemp);

                                //objElemTemp = objDOM.CreateElement("RSWCLaimStatus");
                                sRSWTemp = string.Empty;

                                using (objDs = DbFactory.GetDataSet(m_sDSN, "SELECT CLAIM_STATUS_CODE FROM SYS_LOB_RSW_CLAIM_STATUS WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId))
                                {
                                    if (objDs.Tables[0] != null)
                                    {
                                        foreach (DataRow dr in objDs.Tables[0].Rows)
                                        {
                                            //objElemTempTypes = objDOM.CreateElement("Types");
                                            //objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]));
                                            sRSWTemp = sRSWTemp + " " + Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]);
                                            //objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["CLAIM_STATUS_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                                            //objElemTemp.AppendChild(objElemTempTypes);
                                        }
                                    }
                                }

                                //objElemTemp.SetAttribute("codeid", sRSWTemp);
                                //objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("GetAllRSWClaimStatus");
                                objElemTemp.InnerText = sRSWTemp;
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("AutoAdjustPerReserve");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ADJ_RSV_CLAIM"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("CollResBal");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("COLL_IN_RSV_BAL"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("CollIncBal");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("COLL_IN_INCUR_BAL"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("PerRsvCollInRsvBal");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("PER_RSV_COLL_IN_RSV_BAL"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("PerRsvCollInIncBal");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("PER_RSV_COLL_IN_INCR_BAL"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("chkInsuff");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INSUF_FUNDS_FLAG"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("chkInsuffAutoPay");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_AUTOCHK_RESERVE_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("chkEnableDiary");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ENABLE_DIARY_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("chkEnableDiaryForAutoChecks");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIARY_FLAG_FOR_AUTO_CHECKS"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("ResClaimType");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("RES_BY_CLM_TYPE"));
                                sResByClaimType = objElemTemp.InnerText;
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("NoResAdjBelowZero");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NONEG_RES_ADJ_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("AddRecoveryReservetoTotalBalanceAmount");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ADD_RCV_RSV_TO_BAL_AMT"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("AddRecoveryReservetoTotalIncurredAmount");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ADD_RCV_RSV_TO_INC_AMT"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("RsvAdjType");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("RSV_ADJ_TYPE"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("AllocateAutoChecks");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ALLOCATION_FUNDSAUTO"));
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("DisplayAllocation");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DISPLAY_ALLOCATION"));
                                objElemParent.AppendChild(objElemTemp);



                                objElemTemp = objDOM.CreateElement("AdjRsvPercent");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ADJ_RSV_PERCENT"));
                                objElemParent.AppendChild(objElemTemp);

                                if (Conversion.ConvertObjToStr(objReader.GetValue("RESTRICT_COLL_ALL_RSV_TYPE")) != "-1")
                                {
                                    objElemTemp = objDOM.CreateElement("PreventCollectionForAllRsvTypes");
                                    objElemTemp.InnerText = "0";
                                    objElemParent.AppendChild(objElemTemp);
                                }
                                else
                                {
                                    objElemTemp = objDOM.CreateElement("PreventCollectionForAllRsvTypes");
                                    objElemTemp.InnerText = "-1";
                                    objElemParent.AppendChild(objElemTemp);
                                }

                                if (Conversion.ConvertObjToStr(objReader.GetValue("RESTRICT_COLL_PER_RSV_TYPE")) != "-1")
                                {
                                    objElemTemp = objDOM.CreateElement("PreventCollectionForPerRsvTypes");
                                    objElemTemp.InnerText = "0";
                                    objElemParent.AppendChild(objElemTemp);
                                }
                                else
                                {
                                    objElemTemp = objDOM.CreateElement("PreventCollectionForPerRsvTypes");
                                    objElemTemp.InnerText = "-1";
                                    objElemParent.AppendChild(objElemTemp);
                                }

                                iTableId = objCache.GetTableId("CLAIM_TYPE");
                                objSql = new StringBuilder();
                                objSql.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.LINE_OF_BUS_CODE FROM CODES,CODES_TEXT");
                                objSql.Append(" WHERE CODES.TABLE_ID =" + iTableId.ToString());
                                objSql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND ");
                                objSql.Append(" (CODES.LINE_OF_BUS_CODE = " + sLobCode);
                                objSql.Append(" OR CODES.LINE_OF_BUS_CODE = 0 ) AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
                                objSql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");

                                objSql = CommonFunctions.PrepareMultilingualQuery(objSql.ToString(), "CLAIM_TYPE", this.LanguageCode, localConfig);

                                objDs = DbFactory.GetDataSet(m_sDSN, objSql.ToString(), m_iClientId);

                                objNode = p_objXmlDocument.SelectSingleNode(".//SelectedClaimTypes");
                                if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                                {
                                    sTemp = objNode.InnerText;
                                }

                                objElemTemp = objDOM.CreateElement("ClaimTypes");
                                if (objDs.Tables[0] != null)
                                {
                                    for (int i = 0; i < objDs.Tables[0].Rows.Count; i++)
                                    {
                                        DataRow dr = objDs.Tables[0].Rows[i];

                                        if ((i == 0) && (string.IsNullOrEmpty(sTemp) || sTemp == "0"))
                                        {
                                            sTemp = Conversion.ConvertObjToStr(dr[0]);
                                        }

                                        objElemTempTypes = objDOM.CreateElement("Types");
                                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr[0]));
                                        objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr[1] + " - " + Conversion.ConvertObjToStr(dr[2])));

                                        if (sTemp.Trim().Equals(Conversion.ConvertObjToStr(dr[0])))
                                        {
                                            selectedItem = Conversion.ConvertObjToStr(dr[0]);
                                            break;
                                        }
                                        objElemTemp.AppendChild(objElemTempTypes);
                                    }

                                }

                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("SelectedClaimTypes");
                                objElemTemp.InnerText = selectedItem;
                                objElemParent.AppendChild(objElemTemp);
                                selectedItem = "0";

                                //objElemTemp = objDOM.CreateElement("ReserveTypes");

                                string strTemp = string.Empty;
                                if (sResByClaimType.Trim().Equals("-1"))
                                {
                                   GetReserveType(sLobCode, sTemp, true, ref strTemp);
                                }
                                else
                                {
                                    GetReserveType(sLobCode, sTemp, false, ref strTemp);
                                }

                                //objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);

                                //objElemTemp.SetAttribute("codeid", strTemp);
                                //objElemTemp.AppendChild(objNode);
                                //objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("ReserveTypeIds");
                                objElemTemp.InnerText = strTemp;
                                objElemParent.AppendChild(objElemTemp);

                                strTemp = string.Empty;
                                this.GetMedicalReserveType(sLobCode, ref strTemp);
                                objElemTemp = objDOM.CreateElement("MedicalReserveTypeIds");
                                objElemTemp.InnerText = strTemp;
                                objElemParent.AppendChild(objElemTemp);


                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                                strTemp = string.Empty;
                                objElemTemp = objDOM.CreateElement("PerReserveTypesBalance");
                                objDocTemp = this.GetPerReserveType(sLobCode, -1, ref strTemp);
                                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);
                                objElemTemp.SetAttribute("codeid", strTemp);
                                objElemTemp.AppendChild(objNode);
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("PerReserveTypesBalanceIds");
                                objElemTemp.InnerText = strTemp;
                                objElemParent.AppendChild(objElemTemp);

                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                                strTemp = string.Empty;
                                objElemTemp = objDOM.CreateElement("PerReserveTypesIncurred");
                                objDocTemp = this.GetPerReserveType(sLobCode, 0, ref strTemp);
                                objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);
                                objElemTemp.SetAttribute("codeid", strTemp);
                                objElemTemp.AppendChild(objNode);
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("PerReserveTypesIncurredIds");
                                objElemTemp.InnerText = strTemp;
                                objElemParent.AppendChild(objElemTemp);

                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                                objElemParent = objDOM.CreateElement("ClaimOptions");

                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                                objElemTemp = objDOM.CreateElement("IncClmTypeFlag");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INC_CLM_TYPE_FLAG"));
                                objElemParent.AppendChild(objElemTemp); objElemTemp = objDOM.CreateElement("IncYearFlag");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INC_YEAR_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("IncLobCodeFlag");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INC_LOB_CODE_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("IncOrgFlag");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INC_ORG_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("optTrigger");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("EVENT_TRIGGER"));
                                if (objElemTemp.InnerText == "-1")
                                {
                                    objElemTemp.InnerText = "1";
                                }
                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("LevelTypesList");
                                objDs = DbFactory.GetDataSet(m_sDSN, "select GLOSSARY_TEXT.table_id,table_name from glossary,GLOSSARY_TEXT where glossary_type_code=5 and GLOSSARY_TEXT.table_id=glossary.table_id", m_iClientId);
                                if (objDs.Tables[0] != null)
                                {
                                    foreach (DataRow dr in objDs.Tables[0].Rows)
                                    {
                                        objElemTempTypes = objDOM.CreateElement("Types");
                                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["table_id"]));
                                        objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["table_name"]));
                                        if (sOrgId.Trim().Equals(Conversion.ConvertObjToStr(dr["table_id"])))
                                            selectedItem = Conversion.ConvertObjToStr(dr["table_id"]);

                                        objElemTemp.AppendChild(objElemTempTypes);
                                    }

                                }
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("LevelTypes");
                                objElemTemp.InnerText = selectedItem;
                                objElemParent.AppendChild(objElemTemp);
                                selectedItem = "0";

                                objElemTemp = objDOM.CreateElement("Duplicate");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DUPLICATE_FLAG"));
                                objElemParent.AppendChild(objElemTemp);
                                iTableId = objCache.GetTableId("PERIOD_TYPES");
                                objDs = UTILITY.GetCodeList(iTableId.ToString(), m_sDSN, m_iClientId);
                                objElemTemp = objDOM.CreateElement("PeriodTypesList");
                                if (objDs.Tables[0] != null)
                                {

                                    foreach (DataRow dr in objDs.Tables[0].Rows)
                                    {
                                        objElemTempTypes = objDOM.CreateElement("Types");
                                        objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                                        objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["SHORT_CODE"] + " - " + Conversion.ConvertObjToStr(dr["CODE_DESC"])));
                                        if (sDurationCode.Trim().Equals(Conversion.ConvertObjToStr(dr["CODE_ID"])))
                                            selectedItem = Conversion.ConvertObjToStr(dr["CODE_ID"]);

                                        objElemTemp.AppendChild(objElemTempTypes);
                                    }

                                }
                                objElemParent.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("PeriodTypes");
                                objElemTemp.InnerText = selectedItem;
                                objElemParent.AppendChild(objElemTemp);
                                selectedItem = "0";

                                string sDupPolClmDownFlag = Conversion.ConvertObjToStr(objReader.GetValue("POL_DUP_CLM_CRITERIA"));
                                if (sDupPolClmDownFlag != "-1")
                                {
                                    objElemTemp = objDOM.CreateElement("PolClaimDuplicateFlag");
                                    objElemTemp.InnerText = "-1";
                                    objElemParent.AppendChild(objElemTemp);
                                }

                            }

                            objElemTemp = objDOM.CreateElement("CaptionTypesList");
                            objDs = DbFactory.GetDataSet(m_sDSN, "SELECT TABLE_ID, TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID BETWEEN 1005 AND 1012 ORDER BY TABLE_ID", m_iClientId);
                            if (objDs.Tables[0] != null)
                            {

                                foreach (DataRow dr in objDs.Tables[0].Rows)
                                {
                                    objElemTempTypes = objDOM.CreateElement("Types");
                                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["table_id"]));
                                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["TABLE_NAME"]));
                                    if (sCaptionLevel.Trim().Equals(Conversion.ConvertObjToStr(dr["table_id"])))
                                        selectedItem = Conversion.ConvertObjToStr(dr["table_id"]);

                                    objElemTemp.AppendChild(objElemTempTypes);
                                }
                            }
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("CaptionTypes");
                            objElemTemp.InnerText = selectedItem;
                            objElemParent.AppendChild(objElemTemp);
                            selectedItem = "0";

                            objElemTemp = objDOM.CreateElement("UseAdjusterText");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_ADJTEXT"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("UseEnhancedNotes");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_CLAIM_PROGRESS_NOTES"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("UseLimitTracking");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_LIMIT_TRACKING"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("UseMultipleClasses");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_MULTIPLE_CLASSES"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("DeceasedPartyValidation");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DECEASED_PARTY_VALIDATION"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("WeeksPerMonth");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("NO_WEEKS_PER_MONTH"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("UseClaimComments");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_CLAIM_COMMENTS"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("UseISOClaimSubmission");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_ISO_SUBMISSION"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("UseAWD");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_AWD"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("UseEnhPol");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_ENH_POL_FLAG"));
                            if (!IsActCodeRequired())
                                objElemTemp.SetAttribute("IsActCodeReq", "Y");
                            else
                                objElemTemp.SetAttribute("IsActCodeReq", "N");
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("IsPolicyFilter");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("IS_POLICY_FILTER"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("UseMultiCurrency");
                            objElemTemp.InnerText = objSysSettings.UseMultiCurrency.ToString();
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("DirectToPrinter");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIRECT_TO_PRINTER"));
                            objElemParent.AppendChild(objElemTemp);
                            objNode = p_objXmlDocument.SelectSingleNode(".//PrinterName");
                            if (objNode != null)
                            {
                                if (objNode.InnerText != null)
                                {
                                    if (objNode.InnerText != "")
                                        sPrinterName = objNode.InnerText;
                                }
                            }
                            objElemTemp = objDOM.CreateElement("PrinterName");
                            if (sPrinterName != "")
                                objElemTemp.InnerText = sPrinterName;
                            else
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("PRINTER_NAME"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("PaperBinForLetters");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("LETTER_PAPER_BIN"));
                            objElemParent.AppendChild(objElemTemp);
                            objList = new SortedList();
                            if (objReader.GetValue("DUP_PAY_CRITERIA") != DBNull.Value)
                            {
                                sDupDays = Conversion.ConvertObjToStr(objReader.GetValue("DUP_NUM_DAYS"));
                            }
                            else
                            {
                                sDupDays = "0";
                            }
                            objElemTemp = objDOM.CreateElement("DupNoOfDays");
                            objElemTemp.InnerText = sDupDays;
                            objElemParent.AppendChild(objElemTemp);
                            if (objReader.GetValue("DUP_PAY_CRITERIA") != DBNull.Value)
                            {
                                iDupCriteria = Conversion.ConvertObjToInt(objReader.GetValue("DUP_PAY_CRITERIA"), m_iClientId);
                            }
                            else
                            {
                                iDupCriteria = 0;
                            }


                            sbSQL = new StringBuilder();
                            objConn = DbFactory.GetDbConnection(m_sDSN);
                            objConn.Open();

                            objElemTemp = objDOM.CreateElement("DupCriteriaValues");
                            objElemTemp.InnerText = iDupCriteria.ToString();
                            objElemParent.AppendChild(objElemTemp);
                           
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);                            

                            objList = new SortedList();
                            if (objReader.GetValue("POL_DUP_CLM_CRITERIA") != DBNull.Value)
                            {
                                sDupDays = Conversion.ConvertObjToStr(objReader.GetValue("POL_DUP_NUM_DAYS"));
                            }
                            else
                            {
                                sDupDays = "0";
                            }
                            objElemTemp = objDOM.CreateElement("PolClaimDupXDays");
                            objElemTemp.InnerText = sDupDays;
                            objElemParent.AppendChild(objElemTemp);

                            if (objReader.GetValue("POL_DUP_CLM_CRITERIA") != DBNull.Value)
                            {
                                iDupCriteria = Conversion.ConvertObjToInt(objReader.GetValue("POL_DUP_CLM_CRITERIA"), m_iClientId);
                            }
                            else
                            {
                                iDupCriteria = -1;
                            }

                            objElemTemp = objDOM.CreateElement("SelectedPolClaimDuplicateCriteria");
                            objElemTemp.InnerText = iDupCriteria.ToString(); ;
                            objElemParent.AppendChild(objElemTemp);
                            selectedItem = "0";

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);


                            objElemParent = objDOM.CreateElement("AutoAdjustOptions");
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            objElemTemp = objDOM.CreateElement("AutoAdjustTransTypeCode");
                            string strTempAutoAdjustTypes = string.Empty;

                            objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_RES_AUTOADJ WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                            if (objDs.Tables[0] != null)
                            {

                                foreach (DataRow dr in objDs.Tables[0].Rows)
                                {
                                    objElemTempTypes = objDOM.CreateElement("Types");
                                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]));
                                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                                    objElemTemp.AppendChild(objElemTempTypes);
                                    strTempAutoAdjustTypes = strTempAutoAdjustTypes + " " + Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]);
                                }
                            }

                            objElemTemp.SetAttribute("codeid", strTempAutoAdjustTypes);
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("AutoAdjustTransTypeCodeListIds");
                            objElemTemp.InnerText = strTempAutoAdjustTypes;
                            objElemParent.AppendChild(objElemTemp);

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            objElemParent = objDOM.CreateElement("CollOptions");
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                            objElemTemp = objDOM.CreateElement("RsvCollRsvTypeCode");
                            string strTempElemTempTypes = string.Empty;

                            objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                            if (objDs.Tables[0] != null)
                            {
                                foreach (DataRow dr in objDs.Tables[0].Rows)
                                {
                                    objElemTempTypes = objDOM.CreateElement("Types");
                                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]));
                                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                                    objElemTemp.AppendChild(objElemTempTypes);
                                    strTempElemTempTypes = strTempElemTempTypes + " " + Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]);
                                }
                            }
                            objElemTemp.SetAttribute("codeid", strTempElemTempTypes);
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("RsvCollRsvTypeCodeListIds");
                            objElemTemp.InnerText = strTempElemTempTypes;
                            objElemParent.AppendChild(objElemTemp);

                            objElemParent = objDOM.CreateElement("AutoCloseOptions");

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                            objElemTemp = objDOM.CreateElement("AutoCloseTransTypeCode");
                            strTempElemTempTypes = string.Empty;
                            objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_TRANS_CLOSE WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
                            if (objDs.Tables[0] != null)
                            {

                                foreach (DataRow dr in objDs.Tables[0].Rows)
                                {
                                    objElemTempTypes = objDOM.CreateElement("Types");
                                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]));
                                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                                    objElemTemp.AppendChild(objElemTempTypes);
                                    strTempElemTempTypes = strTempElemTempTypes + " " + Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]);
                                }
                            }
                            objElemTemp.SetAttribute("codeid", strTempElemTempTypes);
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("AutoCloseTransTypeCodeIds");
                            objElemTemp.InnerText = strTempElemTempTypes;
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("IncludeScheduledChecks");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("INC_SCHEDULED_CHECKS"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemParent = objDOM.CreateElement("DeductibleOptions");

                            objElemTemp = objDOM.CreateElement("AllowToApplyDedPayments");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ALLOW_TO_APPLY_DED"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("systemcontrol");
                            objElemTemp.SetAttribute("name", "DedRecTransactionType");
                            objElemTemp.SetAttribute("codeid", Conversion.ConvertObjToStr(objReader.GetValue("DED_REC_TRANS_TYPE")));
                            objElemTemp.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(objReader.GetValue("DED_REC_TRANS_TYPE")), m_sDSN, m_iClientId, localConfig, connectionStrings);
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("systemcontrol");
                            objElemTemp.SetAttribute("name", "DedRecReserveType");
                            objElemTemp.SetAttribute("codeid", Conversion.ConvertObjToStr(objReader.GetValue("DED_REC_RESERVE_TYPE")));
                            objElemTemp.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(objReader.GetValue("DED_REC_RESERVE_TYPE")), m_sDSN, m_iClientId, localConfig, connectionStrings);
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("ToStoreMasterRecoveryCode");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objCache.GetCodeId("R", "MASTER_RESERVE"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("systemcontrol");
                            objElemTemp.SetAttribute("name", "DedRecTransactionTypeMapping");
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("systemcontrol");
                            objElemTemp.SetAttribute("name", "DedRecReserveTypeMapping");
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("ToStoreMasterRecoveryCodeMapping");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objCache.GetCodeId("R", "MASTER_RESERVE"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("ShowRecoveryReserveRowWhenDeductibleIsOn");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SHOW_RECOVERY_RESERVE_ROW"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("DedRecoveryIdentifierChar");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DED_RECOVERY_IDENTIFIER_CHAR"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("ManualDedRecoveryIdentifierChar");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("MAN_DED_RECOVERY_IDENTIFIER"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("EnableDiminishingDedFirstParty");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIM_DED_FP_FLAG"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("EnableSharedAggregateDedThirdParty");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("SHARED_AGG_DED_TP_FLAG"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("EnableDistributionDedAmtToSubsequentPmtThirdParty");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIS_DED_AMT_SUB_PMT_TP_FLAG"));
                            objElemParent.AppendChild(objElemTemp);
                            objElemTemp = objDOM.CreateElement("DiminishingPercent");
                            objElemTemp.InnerText = string.Format("{0:f2}", objReader.GetDouble("DIM_PERCENT_PERYR_NUM"));
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("PreventPrintZeroCheck");
                            objElemTemp.InnerText = objReader.GetValue("PREVENT_ZEROCHECK_FLAG").ToString();
                            objElemParent.AppendChild(objElemTemp);
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            objElemParent = objDOM.CreateElement("DeductibleReserveMappingOptions");
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            //objElemTemp = objDOM.CreateElement("DedReserveType");

                            string strtemp = string.Empty;
                            if (sResByClaimType.Trim().Equals("-1"))
                            {
                               GetReserveTypeForDedTab(sLobCode, sTemp, true, ref strtemp);

                            }
                            else
                            {
                                GetReserveTypeForDedTab(sLobCode, sTemp, false, ref strtemp);
                            }

                            //objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);

                            //objElemTemp.SetAttribute("codeid", strtemp);
                            //if (objNode != null)
                            //{
                            //    objElemTemp.AppendChild(objNode);
                            //}
                            //objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("DeductibleReservesTypeIds");
                            objElemTemp.InnerText = strtemp;
                            objElemParent.AppendChild(objElemTemp);

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                            objElemParent = (XmlElement)objDOM.SelectSingleNode("//DeductibleReserveMappingOptions");

                            objElemTemp = objDOM.CreateElement("Grid");

                            objDocTemp = GetDedResMappingDetails(sLobCode);

                            objNode = objDOM.ImportNode(objDocTemp.DocumentElement, true);
                            objElemTemp.AppendChild(objNode);
                            objElemParent.AppendChild(objElemTemp);
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                            objElemParent = objDOM.CreateElement("PaymentOptions");
                            objElemTemp = objDOM.CreateElement("DisablePaymentDateValidation");
                            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIS_PAY_DATE_VALIDATION"));
                            objElemParent.AppendChild(objElemTemp);
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                        }
                    }

                    objNode = objDOM.SelectSingleNode("//IsPolicyFilter");
                    using (objReader = DbFactory.GetDbReader(m_sDSN, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME ='USE_POLICY_INTERFACE'"))
                    {
                        if (objReader.Read())
                        {
                            sIsPolicySystemInterface = objReader["STR_PARM_VALUE"].ToString();
                        }
                    }
                    XmlAttribute PolicySysAttr = objDOM.CreateAttribute("IsPolicySystemInterface");
                    PolicySysAttr.Value = sIsPolicySystemInterface;

                    objNode.Attributes.Append(PolicySysAttr);
                }
				return objDOM;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.Get.Error", m_iClientId),p_objEx);
			}
			finally
			{
				objDOM=null;
				objElemParent=null;
				objElemChild=null;
				objElemTempTypes=null;
				objElemTemp=null;
				objSql=null;
				objNode=null;                
				objList=null;
				objDs=null;
				objDocTemp=null;
                objSysSettings = null;
			}
			
		}

        private XmlDocument GetPerReserveType(string sLobCode, int sRsvIncrCode, ref string strCodeId)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            DbReader objReader = null;
            try
            {
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("Reserves");
                objDOM.AppendChild(objElemParent);
                string sSQL = string.Format("SELECT SYS_RES_COLL_IN_RSV_INCR_BAL.RES_TYPE_CODE,CODES_TEXT.SHORT_CODE,CODES_TEXT.CODE_DESC FROM SYS_RES_COLL_IN_RSV_INCR_BAL, CODES_TEXT, CODES" +
                       " WHERE SYS_RES_COLL_IN_RSV_INCR_BAL.RES_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                       " CODES_TEXT.CODE_ID = CODES.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = {0} AND CODES.DELETED_FLAG <> -1 " +
                       " AND SYS_RES_COLL_IN_RSV_INCR_BAL.LINE_OF_BUS_CODE = {1} AND SYS_RES_COLL_IN_RSV_INCR_BAL.COLL_IN_RSV_BAL={2} " +
                       " ORDER BY CODES_TEXT.CODE_DESC", m_iLangCode, sLobCode, sRsvIncrCode);
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("Reserve");
                        objElemTemp.SetAttribute("value", Convert.ToString(objReader.GetValue(0)));
                        objElemTemp.InnerText = objReader.GetString(1) + " " + objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = strCodeId + " " + Conversion.ConvertObjToStr(objReader.GetValue(0));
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
                throw new RMAppException(Globalization.GetString("LOCParms.GetPerReserveType.Error",m_iClientId), p_objEx);
            }
            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
            }
        }

		/// <summary>
		/// Saves the data to the database
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>True/False</returns>
		public XmlDocument Save(XmlDocument p_objXmlDocument,string sDataSrcName)
		{
			ArrayList alQuery=null;
			XmlNode objNode=null;
			string sSql = string.Empty;
			bool sDuplicateClaimCriteriaDisabled=false;
			bool bClm_AdjTxtDisabled=false;
			bool bClm_PrgNotesDisabled=false;
			string sLobCode= string.Empty;
			string sDupPayCriteria= string.Empty;
            bool bPreviousAllocateFundsAuto = false;
            bool bCurrentAllocateFundsAuto = false;
            try
			{
				objNode=p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");
				if (objNode!=null && objNode.InnerText != null)
                    sLobCode = objNode.InnerText;

                bPreviousAllocateFundsAuto = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sDSN, "SELECT ALLOCATION_FUNDSAUTO FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + sLobCode), m_iClientId);

                for (int i=13;i<= arrFields.GetUpperBound(0);i++)
				{
					string sValue1=arrFields[i,0];
					string sValue2=arrFields[i,1];
					p_objXmlDocument.PreserveWhitespace=false;
					objNode=p_objXmlDocument.SelectSingleNode(".//"+sValue1);
					string sTemp="";
					if(objNode != null)
					{
						if (objNode.Attributes["type"]!=null)
						{
							if (objNode.Attributes["type"].Value.Equals("checkbox") || objNode.Attributes["type"].Value.Equals("radio"))
							{
								if (objNode.InnerText!=null)
								{
									if (Conversion.ConvertStrToBool(objNode.InnerText.Trim()))
									{
										sTemp="-1";
									}
									else
									{
										sTemp="0";
									}
								}
								else
								{
									sTemp="0";
								}
							}
							sSql += String.Format(" {0} = {1}," , sValue2, sTemp == ""? "null" : "'" + sTemp + "'");
						}
						else
						{
							if (objNode.InnerText!=null)
							{
								sSql += String.Format(" {0} = {1}," , sValue2, objNode.InnerText.ToUpper() == ""? "null" : "'" + objNode.InnerText + "'");
							}
						}
					}
				}
				if(sSql != string.Empty)
				{
					sSql = sSql.Substring(0,sSql.Length - 1);
                    sSql = sSql + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now);
					sSql = String.Format("UPDATE {0} SET {1} WHERE {2}","SYS_PARMS_LOB",sSql," LINE_OF_BUS_CODE ="+sLobCode);
				}
				alQuery=new ArrayList();
				alQuery.Add(sSql);
				SaveAutoOptions(alQuery,p_objXmlDocument,"SYS_TRANS_CLOSE", "AutoCloseTransTypeCodeIds");
				SaveAutoOptions(alQuery,p_objXmlDocument,"SYS_RES_AUTOADJ", "AutoAdjustTransTypeCodeListIds");
                SaveCollOptions(alQuery, p_objXmlDocument, "SYS_RES_COLL_NOT_ALLOWED", "RsvCollRsvTypeCodeListIds"); 
                SavePerReserveTypes(alQuery, p_objXmlDocument);
				SaveReserveTypes(alQuery,p_objXmlDocument);
                if (sLobCode.Equals("844") || sLobCode.Equals("243"))
                {
                    SaveMedicalReserveTypes(alQuery, p_objXmlDocument);
                }

                SaveRSWClaimTypesAndStatus(alQuery, p_objXmlDocument);
				objNode=p_objXmlDocument.SelectSingleNode("//Duplicate");
				if(objNode != null)
				{
					if (objNode.InnerText !=null)
					{
						if (!Conversion.ConvertStrToBool(objNode.InnerText))
						{
                            sSql = "UPDATE SYS_PARMS_LOB SET DUPLICATE_FLAG=0,DUP_PAY_CRITERIA=-1,DUP_NUM_DAYS=0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" +Conversion.ToDbDateTime(DateTime.Now)+ "WHERE LINE_OF_BUS_CODE =" + sLobCode;
							sDuplicateClaimCriteriaDisabled = true;
							alQuery.Add(sSql);
						}
						else
						{
							sSql = "UPDATE SYS_PARMS_LOB SET DUPLICATE_FLAG=-1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" +Conversion.ToDbDateTime(DateTime.Now)+ "WHERE LINE_OF_BUS_CODE ="+sLobCode;
							alQuery.Add(sSql);
						}
					}
				}
                objNode = p_objXmlDocument.SelectSingleNode(".//DupCriteriaValues");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        sDupPayCriteria = objNode.InnerText;
                }
                if (sDupPayCriteria.Trim() == "")
                    sDupPayCriteria = "0";

                if (!sDuplicateClaimCriteriaDisabled)
                {
                    objNode = p_objXmlDocument.SelectSingleNode(".//DupNoOfDays");
                    if (objNode != null)
                    {
                        if (objNode.InnerText != null)
                        {
                            sSql = "UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS=" + objNode.InnerText
                                + ",DUP_PAY_CRITERIA=" + sDupPayCriteria + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                            alQuery.Add(sSql);
                        }
                    }
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//PolClaimDuplicateFlag");
                bool bDupPolClmDowFlg = false;
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                    {
                        if (!Conversion.ConvertStrToBool(objNode.InnerText))
                        {
                            sSql = "UPDATE SYS_PARMS_LOB SET POL_DUP_CLM_CRITERIA=-1,POL_DUP_NUM_DAYS=0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                            sDuplicateClaimCriteriaDisabled = true;
                            alQuery.Add(sSql);
                        }
                        else
                        {
                            bDupPolClmDowFlg = true;
                            sSql = "UPDATE SYS_PARMS_LOB SET UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                            alQuery.Add(sSql);
                        }
                    }
                }
                
				objNode=p_objXmlDocument.SelectSingleNode("//IncOrgFlag");
				if(objNode != null)
				{
					if (objNode.InnerText !=null)
					{
						if (!Conversion.ConvertStrToBool(objNode.InnerText))
                        {
                            
                            sSql = "UPDATE SYS_PARMS_LOB SET ORG_TABLE_ID=0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
							alQuery.Add(sSql);
						}
					}
				}
				objNode=p_objXmlDocument.SelectSingleNode("//WeeksPerMonth");
				if(objNode != null)
				{
					if (objNode.InnerText !=null)
					{
                       
                        if (objNode.InnerText == "")
                            objNode.InnerText = "0";
                       
                        sSql = "UPDATE SYS_PARMS_LOB SET NO_WEEKS_PER_MONTH = " + objNode.InnerText + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
							alQuery.Add(sSql);
					}
				}
				objNode=p_objXmlDocument.SelectSingleNode("//optTrigger");
				if(objNode != null)
				{
					if (objNode.InnerText !=null)
					{
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET EVENT_TRIGGER=" + objNode.InnerText + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
						alQuery.Add(sSql);
					}
				}

                               
                string sDupPolClamCriteria = string.Empty;
                bool bDupPolClmCriteriaDisabled = false;
                objNode = p_objXmlDocument.SelectSingleNode(".//SelectedPolClaimDuplicateCriteria");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                    {
                        if (bDupPolClmDowFlg)
                        {
                            sDupPolClamCriteria = objNode.InnerText;
                        }
                        else
                        {
                            sDupPolClamCriteria = "-1";
                        }
                    }
                }
                if (string.IsNullOrEmpty(sDupPolClamCriteria.Trim()))
                    sDupPolClamCriteria = "-1";
                if (!bDupPolClmCriteriaDisabled)
                {
                    objNode = p_objXmlDocument.SelectSingleNode(".//PolClaimDupXDays");
                    if (objNode != null)
                    {
                        if (objNode.InnerText != null)
                        {
                            sSql = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS=" + (string.IsNullOrEmpty(objNode.InnerText) ? "0" : objNode.InnerText)
                                + ",POL_DUP_CLM_CRITERIA=" + sDupPolClamCriteria + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                            alQuery.Add(sSql);
                        }
                    }
                }
                
				objNode=p_objXmlDocument.SelectSingleNode(".//UseAdjusterText");
				if (objNode!=null)
				{
					if (!Conversion.ConvertStrToBool(objNode.InnerText))
                    {
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_ADJTEXT = 0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
						bClm_AdjTxtDisabled = true;
						alQuery.Add(sSql);
					}
					else
					{
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_ADJTEXT = -1 , USE_CLAIM_COMMENTS = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
						bClm_AdjTxtDisabled = false;
						alQuery.Add(sSql);
					}
				}


				objNode=p_objXmlDocument.SelectSingleNode(".//UseEnhancedNotes");
				if (objNode!=null)
				{
					if (!Conversion.ConvertStrToBool(objNode.InnerText))
                    {
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_CLAIM_PROGRESS_NOTES = 0 , USE_CLAIM_COMMENTS = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
						bClm_PrgNotesDisabled = true;
						alQuery.Add(sSql);
					}
					else
					{
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_CLAIM_PROGRESS_NOTES = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
						bClm_PrgNotesDisabled = false;
						alQuery.Add(sSql);
					}
				}

                objNode = p_objXmlDocument.SelectSingleNode(".//UseEnhPol");
                if (objNode != null)
                {
                    if (!Conversion.ConvertStrToBool(objNode.InnerText))
                    {
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_ENH_POL_FLAG = 0 ,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                        alQuery.Add(sSql);
                    }
                    else
                    {
                        sSql = "UPDATE SYS_PARMS_LOB SET USE_ENH_POL_FLAG = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                        alQuery.Add(sSql);
                    }
                }

                objNode = p_objXmlDocument.SelectSingleNode(".//IsPolicyFilter");
                if (objNode != null)
                {
                    if (!Conversion.ConvertStrToBool(objNode.InnerText))
                    {
                        sSql = "UPDATE SYS_PARMS_LOB SET IS_POLICY_FILTER = 0 ,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                        alQuery.Add(sSql);
                    }
                    else
                    {
                        sSql = "UPDATE SYS_PARMS_LOB SET IS_POLICY_FILTER = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                        alQuery.Add(sSql);
                    }
                }

				if(bClm_AdjTxtDisabled == true && bClm_PrgNotesDisabled == false)
				
				{
					objNode=p_objXmlDocument.SelectSingleNode(".//UseClaimComments");
					if (objNode!=null)
					{
						if (!Conversion.ConvertStrToBool(objNode.InnerText))
                        {
                            
                            sSql = "UPDATE SYS_PARMS_LOB SET USE_CLAIM_COMMENTS = 0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
							alQuery.Add(sSql);
						}
						else
						{
                            
                            sSql = "UPDATE SYS_PARMS_LOB SET USE_CLAIM_COMMENTS = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
							alQuery.Add(sSql);
						}
					}
				}
                StringBuilder sbSql = null;
                sbSql = new StringBuilder();
               
    
                objNode = p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DedRecTransactionType']");
                if (objNode != null && objNode.Attributes["codeid"] != null)
                {

                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("UPDATE SYS_PARMS_LOB SET DED_REC_TRANS_TYPE='").Append(objNode.Attributes["codeid"].Value);
                    sbSql.Append("' ,UPDATED_BY_USER= '").Append(m_sUserName);
                    sbSql.Append("',DTTM_RCD_LAST_UPD= ").Append(Conversion.ToDbDateTime(DateTime.Now));
                    sbSql.Append(" WHERE LINE_OF_BUS_CODE = ").Append(sLobCode);
                    alQuery.Add(sbSql.ToString());
                }
                objNode = p_objXmlDocument.SelectSingleNode("//systemcontrol[@name='DedRecReserveType']");
                if (objNode != null && objNode.Attributes["codeid"] != null)
                {
                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("UPDATE SYS_PARMS_LOB SET DED_REC_RESERVE_TYPE='").Append(objNode.Attributes["codeid"].Value);
                    sbSql.Append("' ,UPDATED_BY_USER= '").Append(m_sUserName);
                    sbSql.Append("',DTTM_RCD_LAST_UPD= ").Append(Conversion.ToDbDateTime(DateTime.Now));
                    sbSql.Append(" WHERE LINE_OF_BUS_CODE = ").Append(sLobCode);
                    alQuery.Add(sbSql.ToString());
                  
                }
                
                objNode = p_objXmlDocument.SelectSingleNode("//DiminishingPercent");
                if (objNode != null)
                {
                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("UPDATE SYS_PARMS_LOB SET DIM_PERCENT_PERYR_NUM='").Append(objNode.InnerText);
                    sbSql.Append("' ,UPDATED_BY_USER= '").Append(m_sUserName);
                    sbSql.Append("',DTTM_RCD_LAST_UPD= ").Append(Conversion.ToDbDateTime(DateTime.Now));
                    sbSql.Append(" WHERE LINE_OF_BUS_CODE = ").Append(sLobCode);
                    alQuery.Add(sbSql.ToString());                  
                }

                objNode = p_objXmlDocument.SelectSingleNode("//DedRecoveryIdentifierChar");
                if (objNode != null)
                {
                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("UPDATE SYS_PARMS_LOB SET DED_RECOVERY_IDENTIFIER_CHAR='").Append(objNode.InnerText);
                    sbSql.Append("' ,UPDATED_BY_USER= '").Append(m_sUserName);
                    sbSql.Append("',DTTM_RCD_LAST_UPD= ").Append(Conversion.ToDbDateTime(DateTime.Now));
                    sbSql.Append(" WHERE LINE_OF_BUS_CODE = ").Append(sLobCode);
                    alQuery.Add(sbSql.ToString());
                }

                objNode = p_objXmlDocument.SelectSingleNode("//ManualDedRecoveryIdentifierChar");
                if (objNode != null)
                {
                    sbSql.Remove(0, sbSql.Length);
                    sbSql.Append("UPDATE SYS_PARMS_LOB SET MAN_DED_RECOVERY_IDENTIFIER='").Append(objNode.InnerText);
                    sbSql.Append("' ,UPDATED_BY_USER= '").Append(m_sUserName);
                    sbSql.Append("',DTTM_RCD_LAST_UPD= ").Append(Conversion.ToDbDateTime(DateTime.Now));
                    sbSql.Append(" WHERE LINE_OF_BUS_CODE = ").Append(sLobCode);
                    alQuery.Add(sbSql.ToString());
                }
                objNode=p_objXmlDocument.SelectSingleNode(".//DisablePaymentDateValidation");
                if (objNode != null)
                {
                    if (Conversion.ConvertStrToBool(objNode.InnerText))
                    {
                        
                        sSql = "UPDATE SYS_PARMS_LOB SET DIS_PAY_DATE_VALIDATION = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                        bClm_AdjTxtDisabled = true;
                        alQuery.Add(sSql);
                    }
                }
                UTILITY.Save(alQuery, m_sDSN, m_iClientId);
                bCurrentAllocateFundsAuto = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sDSN, "SELECT ALLOCATION_FUNDSAUTO FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + sLobCode), m_iClientId);

                if(bPreviousAllocateFundsAuto != bCurrentAllocateFundsAuto)
                {
                    ScheduleTMForResBal(sDataSrcName, sLobCode);
                }
                return p_objXmlDocument;
            }
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.Save.Error", m_iClientId),p_objEx);
			}
		}


        private void ScheduleTMForResBal(string datasourcename,string sLobCode)
        {
            UserLogin objUserLogin = null;
            TaskManager objTaskManager = null;
            string sModule = string.Empty;
            string sReportType = string.Empty;
            string sTMConnectionString = string.Empty;
            int iTimer = 2;

            try
            {
                objUserLogin = new UserLogin(m_sUserName, datasourcename, m_iClientId, localConfig, connectionStrings);
                objTaskManager = new TaskManager(objUserLogin, m_iClientId, localConfig, connectionStrings);
                ScheduleDetails objSchedule;
                string sModulename = string.Empty;
                int iTypeId = 0;
                objSchedule = new ScheduleDetails();
                objSchedule.ScheduleState = 1;
                objSchedule.ScheduleTypeId = 1;
                sTMConnectionString = connectionStrings.TaskManagerDataSource;
                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE SYSTEM_MODULE_NAME  = 'Resbal' ";

                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], m_iClientId);
                    }
                    else
                    {
                        throw new Exception("TaskNotFound");
                    }
                }
                objSchedule.TaskTypeId = iTypeId;
                objSchedule.IntervalTypeId = 0;
                objSchedule.Interval = 0;
                objSchedule.TrigDirectory = "";
                objSchedule.FinalRunDTTM = "";
                objSchedule.TaskName = "Reserve Balance";
                objSchedule.Mon = 0;
                objSchedule.Tue = 0;
                objSchedule.Wed = 0;
                objSchedule.Thu = 0;
                objSchedule.Fri = 0;
                objSchedule.Sat = 0;
                objSchedule.Sun = 0;
                objSchedule.Jan = 0;
                objSchedule.Feb = 0;
                objSchedule.Mar = 0;
                objSchedule.Apr = 0;
                objSchedule.May = 0;
                objSchedule.Jun = 0;
                objSchedule.Jul = 0;
                objSchedule.Aug = 0;
                objSchedule.Sep = 0;
                objSchedule.Oct = 0;
                objSchedule.Nov = 0;
                objSchedule.Dec = 0;
                objSchedule.Config = "<Task Name=\"Reserve Balance\" cmdline=\"yes\"><Path>Resbal.exe</Path><Args><arg>"
                          + "-ds " + objUserLogin.objRiskmasterDatabase.DataSourceName
                            + "</arg><arg>"
                            + "-ru " + objUserLogin.LoginName
                            + "</arg><arg type=\"password\">"
                            + RMCryptography.EncryptString(string.Format("-rp {0}", "NOPWD4TM")).ToString()
                            + "</arg><arg type=\"Resbal\">-j jobid"
                             + "</arg><arg type=\"ResbalOption\">"
                            + "-op 1"
                           + "</arg>" +
                           "<arg type =\"Resballob\">"   + "-lob "+ sLobCode+"</arg>"
                          +   "<arg type=\"CorrectReserveHistory\">"
                            + "-rh False"
                            + "</arg><arg type=\"clientid\">"
                            + "-ci " + m_iClientId

                            + "</arg></Args><EmailNotificationArgs><arg type = \"EmailSend\">-ES 0</arg> <arg type = \"EmailTaskStatus\">-ETT 1</arg><arg type = \"EmailToAddr\">-EToAdd</arg> <arg type = \"JobFilesSend\">-JFS 0</arg></EmailNotificationArgs></Task>";




                #region Duplicacy check

                int iAlreadyScheduledCount = 0;
                Regex regex = new Regex(@"^(?<start>.*){(?<driver>Oracle.*)}(?<end>.*)$", RegexOptions.IgnoreCase);
                if (regex.Match(sTMConnectionString).Success)
                {
                    //for Oracle db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE TO_CHAR(LOWER(CONFIG)) = TO_CHAR(LOWER('" + objSchedule.Config + "'))";
                }
                else
                {
                    //for sql serevr db
                    sSql = "SELECT COUNT(*) FROM TM_SCHEDULE WHERE LOWER(CONFIG) = LOWER('" + objSchedule.Config + "')";
                }
                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        Int32.TryParse(objRdr[0].ToString(), out iAlreadyScheduledCount);
                    }
                }
                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return;
                }

                #endregion
                objSchedule.TimeToRun = Conversion.GetTime(DateTime.Now.TimeOfDay.Add(new TimeSpan(0, iTimer, 0)).ToString());
                objSchedule.NextRunDTTM = Conversion.ToDbDateTime(DateTime.Now);
                objSchedule.DayOfMonth = 0;
                objTaskManager.SaveSettings(objSchedule);
                iTimer++;

            }
            catch (Exception e)
            {
                throw new Exception("TaskScheduleException", e.InnerException);
            }
        }
        
        private bool SavePerReserveTypes(ArrayList alQuery, XmlDocument p_objXmlDocument)
        {
            string[] arrIds = null;
            XmlNode objNode = null;
            DbConnection objConn = null;
            string sSQL = string.Empty, sLobCode = string.Empty, sPerReserveTypesBalance = string.Empty, sPerReserveTypesIncurred = string.Empty;
            try
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        sLobCode = objNode.InnerText;
                }
                objNode = p_objXmlDocument.SelectSingleNode(".//PerReserveTypesBalanceIds");
                if (objNode != null)
                {
                    if (objNode.InnerText != null && !string.IsNullOrEmpty(objNode.InnerText))
                        sPerReserveTypesBalance = objNode.InnerText;
                }
                objNode = p_objXmlDocument.SelectSingleNode(".//PerReserveTypesIncurredIds");
                if (objNode != null)
                {
                    if (objNode.InnerText != null && !string.IsNullOrEmpty(objNode.InnerText))
                        sPerReserveTypesIncurred = objNode.InnerText;
                }

                using (objConn = DbFactory.GetDbConnection(m_sDSN))
                {
                    objConn.Open();
                    objConn.ExecuteNonQuery("DELETE FROM SYS_RES_COLL_IN_RSV_INCR_BAL WHERE LINE_OF_BUS_CODE = " + sLobCode);
                }
                arrIds = sPerReserveTypesBalance.Split(' ');
                if (arrIds.Length > 0)
                {
                    foreach (string item in arrIds)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            sSQL = string.Format("INSERT INTO SYS_RES_COLL_IN_RSV_INCR_BAL values ({0},{1},-1)", sLobCode, item);
                            alQuery.Add(sSQL);
                        }
                    }
                }
                
                arrIds = null;
                arrIds = sPerReserveTypesIncurred.Split(' ');
                if (arrIds.Length > 0)
                {
                    foreach (string item in arrIds)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            sSQL = string.Format("INSERT INTO SYS_RES_COLL_IN_RSV_INCR_BAL values ({0},{1},0)", sLobCode, item);
                            alQuery.Add(sSQL);
                        }
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SavePerReserveTypes.Error", m_iClientId), p_objEx);
            }
            return true;
        }
        
		#endregion

		#region Private Functions
		private bool SaveReserveTypes(ArrayList p_alSql,XmlDocument p_objDOC)
		{
			string sSQL="";
			string[] arrIds=null;
			XmlNode objNode=null;
			DbReader objRead=null;
			DbConnection objConn = null;
			string sResByClaimType="";
			string sClaimType="";
			string sLobCode="";
			try
			{
				objNode=p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sLobCode=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//ResClaimType");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sResByClaimType=objNode.InnerText;
				}
			
				if (Conversion.ConvertStrToBool(sResByClaimType.Trim()))
                {
					objNode=p_objDOC.SelectSingleNode(".//SelectedClaimTypes");
					if (objNode!=null)
					{
						if (objNode.InnerText!=null)
							sClaimType=objNode.InnerText;
					}
					sSQL="DELETE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE="+sLobCode+" AND claim_type_code="+sClaimType;
					p_alSql.Add(sSQL);
					objNode=p_objDOC.SelectSingleNode("//ReserveTypeIds");
					if (objNode!=null)
					{
						if (objNode.InnerText!=null)
						{
							if (!objNode.InnerText.Trim().Equals(""))
							{
								arrIds= objNode.InnerText.Trim().Split(new char[] { ' ' });
                                //arrIds=objNode.InnerText.Split(' '.ToString().ToCharArray());
                                foreach (string sTemp in arrIds)
								{
									if (!sTemp.Trim().Equals(""))
									{
										sSQL="INSERT INTO SYS_CLM_TYPE_RES(reserve_type_code,LINE_OF_BUS_CODE,claim_type_code) VALUES('"+sTemp+"','"+sLobCode+"','"+sClaimType+"')";
										p_alSql.Add(sSQL);
									}
								}
							}
						}
					}
				}
				else
				{
					objNode=p_objDOC.SelectSingleNode("//GetClaimReserveTypes");
					if (objNode!=null)
					{
                        using (objConn = DbFactory.GetDbConnection(m_sDSN))
                        {
                            objConn.Open();
                            objConn.ExecuteNonQuery("DELETE from SYS_LOB_RESERVES where LINE_OF_BUS_CODE=" + sLobCode);
                        }

						if (objNode.InnerText!=null)
						{
							if (!objNode.InnerText.Trim().Equals(""))
							{
								//arrIds=objNode.InnerText.Split(' '.ToString().ToCharArray());
								arrIds= objNode.InnerText.Trim().Split(new char[] { ' ' });
                                foreach (string sTemp in arrIds)
								{
									if (!sTemp.Trim().Equals(""))
									{
										sSQL="SELECT reserve_type_code FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE="+sLobCode +"AND reserve_type_code="+sTemp;
                                        using (objRead = DbFactory.GetDbReader(m_sDSN, sSQL))
                                        {
                                            if (!objRead.Read())
                                            {

                                                sSQL = "INSERT INTO SYS_LOB_RESERVES(reserve_type_code,LINE_OF_BUS_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                                                    + sTemp + "','" + sLobCode + "','" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                                                p_alSql.Add(sSQL);
                                            }
                                        }
									}
				
								}
							}
						}
					}
				}
				
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.SaveReserveTypes.Error", m_iClientId),p_objEx);
			}
			return true;
        }

        private void SaveMedicalReserveTypes(ArrayList p_alSql, XmlDocument p_objDOC)
        {
            string sSQL = string.Empty;
            string[] arrIds = null;
            XmlNode objNode = null;
            string sLobCode = string.Empty;
            Dictionary<string, object> sqlParamater = new Dictionary<string, object>();
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sLobCode = objNode.InnerText;
                }

                objNode = p_objDOC.SelectSingleNode("//MedicalReserveTypeIds");
                if (objNode != null)
                {
                    using (DbConnection objConn = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objConn.Open();
                        objConn.ExecuteNonQuery("DELETE from SYS_LOB_MED_RESERVES where LINE_OF_BUS_CODE=" + sLobCode);
                    }

                    if (objNode.InnerText != null)
                    {
                        if (!objNode.InnerText.Trim().Equals(string.Empty))
                        {
                            arrIds = objNode.InnerText.Split(' ');
                            foreach (string sTemp in arrIds)
                            {
                                if (!sTemp.Trim().Equals(string.Empty))
                                {
                                    sqlParamater.Add("lobCode", sLobCode);
                                    sqlParamater.Add("sTemp", sTemp);
                                    sSQL = "SELECT reserve_type_code FROM SYS_LOB_MED_RESERVES WHERE LINE_OF_BUS_CODE= ~lobCode~ AND reserve_type_code=~sTemp~";
                                    using (DbReader objRead = DbFactory.ExecuteReader(m_sDSN, sSQL, sqlParamater))
                                    {
                                        sqlParamater.Clear();
                                        if (!objRead.Read())
                                        {
                                            sSQL = "INSERT INTO SYS_LOB_MED_RESERVES(reserve_type_code,LINE_OF_BUS_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                                                + sTemp + "','" + sLobCode + "','" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                                            p_alSql.Add(sSQL);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveReserveTypes.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// function to save Claim Type and Status used for Reserve WorkSheet
        /// </summary>
        /// <param name="p_alSql"></param>
        /// <param name="p_objDOC"></param>
        /// <returns></returns>
        private bool SaveRSWClaimTypesAndStatus(ArrayList p_alSql, XmlDocument p_objDOC)
        {
            string sSQL = string.Empty;
            string[] arrRSW = null;
            XmlNode objNode = null;
            string sLobCode = string.Empty;
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sLobCode = objNode.InnerText;
                }

                objNode = p_objDOC.SelectSingleNode("//GetAllRSWClaimTypes");
                if (objNode != null)
                {
                    sSQL = "DELETE from SYS_LOB_RSW_CLAIM_TYPE where LINE_OF_BUS_CODE=" + sLobCode;
                    p_alSql.Add(sSQL);
                    if (!string.IsNullOrEmpty(objNode.InnerText))
                    {
                        if (!objNode.InnerText.Trim().Equals(string.Empty))
                        {
                            arrRSW = objNode.InnerText.Trim().Split(new char[] { ' ' });
                            foreach (string sClaimType in arrRSW)
                            {
                                if (!sClaimType.Trim().Equals(string.Empty))
                                {
                                    sSQL = "INSERT INTO SYS_LOB_RSW_CLAIM_TYPE(LINE_OF_BUS_CODE,CLAIM_TYPE_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES("
                                                + sLobCode + "," + sClaimType + ",'" + m_sUserName + "','" + Conversion.ToDbDateTime(DateTime.Now) + "')";
                                    p_alSql.Add(sSQL);
                                }
                            }
                        }

                    }
                }

                objNode = p_objDOC.SelectSingleNode("//GetAllRSWClaimStatus");
                if (objNode != null)
                {

                    sSQL = "DELETE from SYS_LOB_RSW_CLAIM_STATUS where LINE_OF_BUS_CODE=" + sLobCode;
                    p_alSql.Add(sSQL);
                    if (objNode.InnerText != null)
                    {
                        if (!objNode.InnerText.Trim().Equals(""))
                        {
                            arrRSW = objNode.InnerText.Trim().Split(new char[] { ' ' });
                            //arrRSW = objNode.InnerText.Split(','.ToString().ToCharArray());
                            foreach (string sClaimStatus in arrRSW)
                            {
                                if (!sClaimStatus.Trim().Equals(""))
                                {
                                    sSQL = "INSERT INTO SYS_LOB_RSW_CLAIM_STATUS(LINE_OF_BUS_CODE,CLAIM_STATUS_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES("
                                                + sLobCode + "," + sClaimStatus + ",'" + m_sUserName + "','" + Conversion.ToDbDateTime(DateTime.Now) + "')";
                                    p_alSql.Add(sSQL);
                                }
                            }
                        }

                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveRSWClaimTypesAndStatus.Error", m_iClientId), p_objEx);
            }
            finally
            {
                arrRSW = null;
                objNode = null;
            }
            return true;
        }

        /// <summary>
		/// Gets the Reserve type
		/// </summary>
		/// <param name="p_sLobCode">LOB code</param>
		/// <param name="p_sClaimCode">Claim code</param>
		/// <param name="bReserveByClaim">Reserve based to claim type or not</param>
		/// <returns>Xml containing the Reserve types</returns>
		public XmlDocument GetReserveType(string p_sLobCode,string p_sClaimCode,bool bReserveByClaim,ref string strCodeId)
		{
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            string sSQL=string.Empty;
			DbReader objReader=null;
			try
			{
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("Reserves");
                objDOM.AppendChild(objElemParent);

                if (bReserveByClaim)
                {  
                    sSQL = "SELECT SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_CLM_TYPE_RES, CODES_TEXT, CODES " +
                    "WHERE SYS_CLM_TYPE_RES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                    "CODES_TEXT.CODE_ID = CODES.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND CODES.DELETED_FLAG <> -1 AND SYS_CLM_TYPE_RES.LINE_OF_BUS_CODE = " + p_sLobCode + " AND SYS_CLM_TYPE_RES.CLAIM_TYPE_CODE=" + p_sClaimCode +
                    " ORDER BY CODES_TEXT.CODE_DESC";
					
						
				}
				else
                {   
                    sSQL = "SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES " +
                        "WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                        "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES_TEXT.LANGUAGE_CODE = 1033  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode +
                        " ORDER BY CODES_TEXT.CODE_DESC";
				}

                StringBuilder sbSQL = new StringBuilder();
                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "RESERVE_TYPE", this.LanguageCode, localConfig);
                using (objReader = DbFactory.GetDbReader(m_sDSN, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("Reserve");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        objElemTemp.InnerText = objReader.GetString(1) + " " + objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = strCodeId + " " + Conversion.ConvertObjToStr(objReader.GetValue(0));
                    }
                }
				
				return objDOM;
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId),p_objEx);
			}
			//finally
			//{
			//	objDOM=null;
			//	objElemParent=null;
			//	objElemTemp=null;
			//}
		}

        /// <summary>
		/// Gets the Reserve type
		/// </summary>
		/// <param name="p_sLobCode">LOB code</param>
		/// <returns>Xml containing the Reserve types</returns>
		public void GetMedicalReserveType(string p_sLobCode, ref string strCodeId)
        {
            StringBuilder sbSQL = new StringBuilder();
            try
            {
                string sSQL = "SELECT SYS_LOB_MED_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_MED_RESERVES, CODES_TEXT, CODES " +
                    "WHERE SYS_LOB_MED_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                    "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES_TEXT.LANGUAGE_CODE = 1033  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_MED_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode +
                    " ORDER BY CODES_TEXT.CODE_DESC";

                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "RESERVE_TYPE", this.LanguageCode, this.localConfig);
                using (DbReader objReader = DbFactory.GetDbReader(this.m_sDSN, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        strCodeId = strCodeId + " " + Conversion.ConvertObjToStr(objReader.GetValue(0));
                    }
                }
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", this.m_iClientId), p_objEx);
            }
        }

        public void GetReserveTypeForDedTab(string p_sLobCode, string p_sClaimCode, bool bReserveByClaim, ref string strCodeId)
        {
            //XmlDocument objDOM = null;
            //XmlElement objElemParent = null;
            //XmlElement objElemTemp = null;
            ///DbReader objReader = null;
            //LocalCache objCache = null;
            int iCodeId = 0;
            try
            {
                //objDOM = new XmlDocument();

                //objElemParent = objDOM.CreateElement("DeductibleReserves");
                //objDOM.AppendChild(objElemParent);
                using (LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                    iCodeId = Convert.ToInt32(objCache.GetCodeId("R", "MASTER_RESERVE"));

                StringBuilder SQL = new StringBuilder();
                SQL.Append("SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES ");
                SQL.Append(" WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND");
                SQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND CODES.RELATED_CODE_ID <> " + iCodeId + " AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode + "");
                SQL.Append(" AND RESERVE_TYPE_CODE NOT IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE = " + p_sLobCode + ") ");
                SQL.Append("  ORDER BY CODES_TEXT.CODE_DESC");
                SQL = CommonFunctions.PrepareMultilingualQuery(SQL.ToString(), "RESERVE_TYPE", this.LanguageCode, localConfig);

                using (DbReader objReader = DbFactory.GetDbReader(m_sDSN, SQL.ToString()))
                {

                    while (objReader.Read())
                    {
                        //objElemTemp = objDOM.CreateElement("option");
                        //objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        //objElemTemp.InnerText = objReader.GetString(1) + " " + objReader.GetString(2);
                        //objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = strCodeId + " " + Conversion.ConvertObjToStr(objReader.GetValue(0));
                    }
                }

                //return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
            }
            //finally
            //{
            //    objDOM = null;
            //    objElemParent = null;
            //    objElemTemp = null;
            //}
        }

		private bool SaveAutoOptions(ArrayList p_alSql,XmlDocument p_objDOC,string p_sTableName,string p_sTagName)
		{
			string[] arrIds=null;
			XmlNode objNode=null;
			string sLobCode=string.Empty;
			try
			{
				objNode=p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
						sLobCode=objNode.InnerText;
				}
				objNode=p_objDOC.SelectSingleNode(".//DupNoOfDays");
				string sSQL="DELETE FROM "+p_sTableName+" WHERE LINE_OF_BUS_CODE="+sLobCode;
				p_alSql.Add(sSQL);
				objNode=p_objDOC.SelectSingleNode("//"+p_sTagName);
				if (objNode!=null)
				{
					if (objNode.InnerText!=null)
					{
						if (!objNode.InnerText.Trim().Equals(""))
						{
							arrIds = objNode.InnerText.Trim().Split(new char[] { ' ' });
                            //arrIds=objNode.InnerText.Split(','.ToString().ToCharArray());
                            foreach (string sTemp in arrIds)
							{
								if (!sTemp.Trim().Equals(""))
								{
									sSQL="INSERT INTO "+p_sTableName +" VALUES('"+sTemp+"','"+sLobCode+"')";
									p_alSql.Add(sSQL);
								}
							}
						}
					}
				}
				
			}
			catch(RMAppException p_objEx)
			{
				throw p_objEx;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LOCParms.SaveAutoOptions.Error", m_iClientId),p_objEx);
			}
			finally
			{
				arrIds=null;
				objNode=null;
			}
			return true;
		}
        
        private bool SaveCollOptions(ArrayList p_alSql, XmlDocument p_objDOC, string p_sTableName, string p_sTagName)
        {
            string[] arrIds = null;
            XmlNode objNode = null;
            string sLobCode = string.Empty;
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        sLobCode = objNode.InnerText;
                }
                
                string sSQL = "DELETE FROM " + p_sTableName + " WHERE LINE_OF_BUS_CODE=" + sLobCode;
                p_alSql.Add(sSQL);
                objNode = p_objDOC.SelectSingleNode("//" + p_sTagName);
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                    {
                        if (!objNode.InnerText.Trim().Equals(""))
                        {
                            arrIds = objNode.InnerText.Trim().Split(new char[] { ' ' });
                            //arrIds = objNode.InnerText.Split(','.ToString().ToCharArray());
                            foreach (string sTemp in arrIds)
                            {
                                if (!sTemp.Trim().Equals(""))
                                {
                                    sSQL = "INSERT INTO " + p_sTableName + " VALUES('" + sTemp + "','" + sLobCode + "')";
                                    p_alSql.Add(sSQL);
                                }
                            }
                        }
                    }
                }

            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveAutoOptions.Error", m_iClientId), p_objEx);
            }
            finally
            {
                arrIds = null;
                objNode = null;
            }
            return true;
        }
       
        /// <summary>
        /// Purpose - This function checks the Enhanced Policy Flags in SYS_PARMS_LOB table
        /// </summary>
        private bool IsActCodeRequired()
        {
            string sSQL = "";
            bool bIsActCodeReqd = false;

            try
            {
                sSQL = "SELECT COUNT(USE_ENH_POL_FLAG) FROM SYS_PARMS_LOB WHERE USE_ENH_POL_FLAG = -1 AND LINE_OF_BUS_CODE <> 844";
                bIsActCodeReqd = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sDSN, sSQL), m_iClientId) > 0 ? true : false;
                return bIsActCodeReqd;    
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.ActivationCodeRequired.Error", m_iClientId), p_objEx);
            }
        }
        public bool SaveDedReserveMapping(XmlDocument p_objInputXMLDoc)
        {
            string sSQL = "";           
            DbConnection objCon = null;
            XmlElement objDedResXMLEle = null;
            string sRCodeId = string.Empty;
            string sDRCodeId = string.Empty;
            string sRSTCodeId = string.Empty;
            string sTCodeId = string.Empty;
            int iLOBcode = 0;
            bool bIsAvailable = false;
            DbReader objReader = null;
            List<String> columnData = new List<String>();
            try
            {
                objDedResXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//DeductibleReserveMapping/AddCode");
                sRCodeId = objDedResXMLEle.GetElementsByTagName("RCode").Item(0).InnerText;
                sDRCodeId = objDedResXMLEle.GetElementsByTagName("DRCode").Item(0).InnerText;
                sRSTCodeId = objDedResXMLEle.GetElementsByTagName("RSTCode").Item(0).InnerText;
                sTCodeId = objDedResXMLEle.GetElementsByTagName("Tcode").Item(0).InnerText;
                iLOBcode = Conversion.ConvertObjToInt((objDedResXMLEle.GetElementsByTagName("LOBCode").Item(0).InnerText), m_iClientId);

                StringBuilder SQL = new StringBuilder();
                SQL.Append("SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT INNER JOIN CLAIM ON RESERVE_CURRENT.CLAIM_ID = CLAIM.CLAIM_ID");
                SQL.Append(" INNER JOIN CODES ON RESERVE_CURRENT.RESERVE_TYPE_CODE=CODES.CODE_ID INNER JOIN CODES PARENT ON CODES.RELATED_CODE_ID= PARENT.CODE_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR FUNDS.STOP_PAY_FLAG != 0 )");//stop pay void IC changes
                SQL.AppendFormat(" WHERE PARENT.SHORT_CODE = 'R' AND CLAIM.LINE_OF_BUS_CODE ={0} AND RESERVE_TYPE_CODE NOT IN (SELECT DED_RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE DED_RESERVE_TYPE_CODE = {1} AND LOB_CODE = {0}) AND RESERVE_TYPE_CODE = {1}", iLOBcode, sDRCodeId);
                objReader = DbFactory.GetDbReader(m_sDSN, SQL.ToString());
                RMAppException thisError = new RMAppException();

                if (objReader.Read())
                {
                    columnData.Add(Convert.ToString(objReader.GetInt32(0)));
                }
                //Checking if Deductible reserve type is already used in making collection.
                if (columnData.Contains(sDRCodeId))
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.RecoveryReserveTypeAlreadyMapped.Error", m_iClientId), thisError);
                }
                else
                {
                    //Checking if Deductible reserve type already mapped, if yes throw error to select other option
                    sSQL = "SELECT COUNT(DED_RESERVE_TYPE_CODE) FROM DED_RESERVE_MAPPING WHERE LOB_CODE = "+ iLOBcode +" AND DED_RESERVE_TYPE_CODE= " + sDRCodeId;
                    bIsAvailable = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sDSN, sSQL), m_iClientId) > 0 ? true : false;

                    if (bIsAvailable)
                    {
                        throw new RMAppException(Globalization.GetString("RMUtilities.DeductibleReserveAlreadyMapped.Error", m_iClientId), thisError);
                    }
                    else
                    {
                        sSQL = "INSERT INTO DED_RESERVE_MAPPING(ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE,LOB_CODE)" +
                                    "VALUES(" + Utilities.GetNextUID(m_sDSN, "DED_RESERVE_MAPPING", m_iClientId) + ",'" + sRCodeId + "','" + sDRCodeId + "','" + sRSTCodeId + "','" + sTCodeId + "'," + iLOBcode + ")";
                    }

                    using (objCon = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objCon.Open();
                        objCon.ExecuteNonQuery(sSQL);
                    }
                }
                return true;
            }
            catch (RMAppException p_objRMExp)
            {                
                throw p_objRMExp;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", m_iClientId), p_objExp);
            }
            finally
            {
                if (objDedResXMLEle != null)
                    objDedResXMLEle = null;
            }
           
        }

        public XmlDocument DeleteDedReserveMapping(XmlDocument p_objXmlDocument)
        {
            string sRowId = string.Empty;
            XmlElement objElm = null;
            DbConnection objConn = null;
            string sSQL = string.Empty;
            XmlElement ObjLob = null;
            string sLobId = string.Empty;
            DbConnection objConnLob = null;
            string sSQLLob = string.Empty;
            DbReader objReader = null;
            List<String> columnData = new List<String>();
            try
            {
                objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                ObjLob = (XmlElement)p_objXmlDocument.SelectSingleNode("//LOBCode");
                sLobId = ObjLob.InnerText;

               
                if (objElm != null)
                    sRowId = objElm.InnerText;
                RMAppException thisError = new RMAppException();
                StringBuilder SQL = new StringBuilder();
                SQL.Append(" SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT");
                SQL.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR  FUNDS.STOP_PAY_FLAG != 0)");//stp pay void IC changes
                SQL.Append(" WHERE RESERVE_TYPE_CODE IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE ROW_ID = " + sRowId + " AND LOB_CODE = " + sLobId+ " )");
                objReader = DbFactory.GetDbReader(m_sDSN, SQL.ToString());
                if (objReader.Read())
                {
                    columnData.Add(Convert.ToString(objReader.GetInt32(0)));
                }

                //Checking if Deductible reserve type is already used in making collection.
                if (columnData.Count > 0)
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.DeletionOfRecoveryReserveTypeAlreadyMapped.Error", m_iClientId), thisError);
                }

                using (objConn = DbFactory.GetDbConnection(m_sDSN))
                {
                    objConn.Open();

                    if (sRowId != "")
                        sSQL = "DELETE FROM DED_RESERVE_MAPPING  WHERE LOB_CODE= " + sLobId + " AND ROW_ID IN(" + sRowId + ")";

                    objConn.ExecuteNonQuery(sSQL);
                }

                objConnLob = DbFactory.GetDbConnection(m_sDSN);
                objConnLob.Open();
                if (sLobId != "")
                {
                    sSQLLob = "UPDATE SYS_PARMS_LOB SET ALLOW_TO_APPLY_DED = 0  WHERE LINE_OF_BUS_CODE= " + sLobId + "";                  
                }
                objConnLob.ExecuteNonQuery(sSQLLob);
               
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Delete.Error", m_iClientId), p_objEx);
            }
        }

        public XmlDocument GetDedResMappingDetails(string LobCode)
        {
            XmlNode objElemParent = null;
            XmlElement objElemTemp = null;
            string sTableName = string.Empty;
            string sCodeType = string.Empty;
            XmlDocument objDOM = null;
            string sSQL = "";
            DbReader objReader = null;
            try
            {
                
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("ReserveMapping");
                objDOM.AppendChild(objElemParent);


                sSQL = "SELECT ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE=" + LobCode;
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    string sKey = string.Empty;
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("MappedCodes");

                        objElemTemp.SetAttribute("rcode", this.GetCodeInfo(objReader.GetValue("RESERVE_TYPE_CODE").ToString()).ToString());
                        objElemTemp.SetAttribute("drcode", this.GetCodeInfo(objReader.GetValue("DED_RESERVE_TYPE_CODE").ToString()).ToString());
                        objElemTemp.SetAttribute("rstcode", this.GetCodeInfo(objReader.GetValue("RESERVE_SUB_TYPE_CODE").ToString()).ToString());
                        objElemTemp.SetAttribute("RowId", Conversion.ConvertObjToStr(objReader.GetValue("ROW_ID")));
                        objElemTemp.SetAttribute("trcode", this.GetCodeInfo(objReader.GetValue("DED_TRANS_TYPE_CODE").ToString()).ToString());

                        objDOM.FirstChild.AppendChild(objElemTemp);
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
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error", m_iClientId), p_objEx);
            }
        }
        public XmlDocument GetDedReserveType(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM = null;
            XmlElement objElemParent = null;
            XmlElement objElemTemp = null;
            StringBuilder sSQL = null;
            DbReader objReader = null;
            XmlNode objNode = null;
            string p_iLOBCode = string.Empty;
            int iCodeId = 0;
            //LocalCache objCache = null;
            
            try
            {
                using (LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                    iCodeId = Convert.ToInt32(objCache.GetCodeId("R", "MASTER_RESERVE"));

                objNode = p_objXmlDocument.SelectSingleNode(".//LOB");
                if (objNode != null)
                {
                    if (objNode.InnerText != null)
                        p_iLOBCode = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                objElemParent = objDOM.CreateElement("Reserves");
                objDOM.AppendChild(objElemParent);
                sSQL = new StringBuilder();


                sSQL.Append("SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES ");
                sSQL.Append(" WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND");
                sSQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND CODES.RELATED_CODE_ID <> " + iCodeId + " AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + p_iLOBCode + "");
                sSQL.Append(" AND RESERVE_TYPE_CODE NOT IN (select RESERVE_TYPE_CODE from DED_RESERVE_MAPPING) ");
                sSQL.Append("  ORDER BY CODES_TEXT.CODE_DESC");
                sSQL = CommonFunctions.PrepareMultilingualQuery(sSQL.ToString(), "RESERVE_TYPE", this.LanguageCode, localConfig);
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        objElemTemp = objDOM.CreateElement("Types");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_TYPE_CODE")));
                        objElemTemp.InnerText = objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                    }
                }

                return objDOM;
            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }

            finally
            {
                objDOM = null;
                objElemParent = null;
                objElemTemp = null;
                sSQL = null;
            }
        }
        private string GetCodeInfo(string sCodeId)
        {
            LocalCache objCache = null;            
            bool bSuccess = false;
            string sShortCode = string.Empty;
            string sCodeDesc = string.Empty;
            
            try
            {
                using (objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                    objCache.GetCodeInfo(Conversion.CastToType<int>(sCodeId, out bSuccess), ref sShortCode, ref sCodeDesc);

                return string.Format("{0} {1}", sShortCode, sCodeDesc);
            }
            catch
            {
                throw;
            } 
        }
		#endregion
	}
}
