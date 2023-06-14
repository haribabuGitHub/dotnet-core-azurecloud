namespace Utilities.Infrastructure.UtilitiesAdaptor
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    /// Purpose : This class Creates, Edits, Fetches Line of business information.
    /// </summary>
    public class LocParms
    {
        #region Private variables
        /// <summary>
        /// String Array for Base Class fields
        /// </summary>
        private readonly string[,] arrFields = {
            {"CLM_ACC_LMT_FLAG", "CLM_ACC_LMT_FLAG"},
            {"NO_WEEKS_PER_MONTH", "NO_WEEKS_PER_MONTH"},
            {"PAY_DET_LMT_FLAG", "PAY_DET_LMT_FLAG"},
            {"PAY_LMT_FLAG", "PAY_LMT_FLAG"},
            {"PRT_CHK_LMT_FLAG", "PRT_CHK_LMT_FLAG"},
            {"RES_LMT_FLAG", "RES_LMT_FLAG"},
            {"LINE_OF_BUS_CODE", "LINE_OF_BUS_CODE"},
            {"EVENT_TRIGGER", "EVENT_TRIGGER"},
            {"EST_NUM_OF_CLAIMS", "EST_NUM_OF_CLAIMS"},
            {"PER_CL_LMT_FLAG", "PER_CL_LMT_FLAG"},
            {"DUP_PAY_CRITERIA", "DUP_PAY_CRITERIA"},
            {"DUP_NUM_DAYS", "DUP_NUM_DAYS"},
            {"USE_CLAIM_PROGRESS_NOTES", "USE_CLAIM_PROGRESS_NOTES"},
            {"USE_CLAIM_COMMENTS", "USE_CLAIM_COMMENTS"},
            {"IncludeScheduledChecks", "INC_SCHEDULED_CHECKS"},
            {"optClosedReserves1", "BAL_TO_ZERO"},
            {"optClosedReserves3", "NEG_BAL_TO_ZERO"},
            {"AllocateAutoChecks", "ALLOCATION_FUNDSAUTO"},
            {"DisplayAllocation", "DISPLAY_ALLOCATION"},
            {"RsvAdjType", "RSV_ADJ_TYPE"},
            {"AdjRsvPercent", "ADJ_RSV_PERCENT"},
            {"AdjustReservesCheck", "ADJ_RSV"},
            {"AutoAdjustPerReserve", "ADJ_RSV_CLAIM"},
            {"UseReserveWorksheet", "USE_RSV_WK"},
            {"AttachReserveWorksheet", "ATTACH_RSV_WK"},
            {"ReasonCommentsRequiredRSW", "REASON_COMMENTS_RSV_WK"},
            {"CollResBal", "COLL_IN_RSV_BAL"},
            {"CollIncBal", "COLL_IN_INCUR_BAL"},
            {"chkInsuff", "INSUF_FUNDS_FLAG"},
            {"chkInsuffAutoPay", "USE_AUTOCHK_RESERVE_FLAG"},
            {"chkEnableDiary", "ENABLE_DIARY_FLAG"},
            {"chkEnableDiaryForAutoChecks", "DIARY_FLAG_FOR_AUTO_CHECKS"},
            {"ResClaimType", "RES_BY_CLM_TYPE"},
            {"IncClmTypeFlag", "INC_CLM_TYPE_FLAG"},
            {"IncYearFlag", "INC_YEAR_FLAG"},
            {"NoResAdjBelowZero", "NONEG_RES_ADJ_FLAG"},
            {"IncLobCodeFlag", "INC_LOB_CODE_FLAG"},
            {"IncOrgFlag", "INC_ORG_FLAG"},
            {"LevelTypes", "ORG_TABLE_ID"},
            {"Duplicate", "DUPLICATE_FLAG"},
            {"PeriodTypes", "DURATION_CODE"},
            {"CaptionTypes", "CAPTION_LEVEL"},
            {"UseAdjusterText", "USE_ADJTEXT"},
            {"UseISOClaimSubmission", "USE_ISO_SUBMISSION"},
            {"UseEnhPol", "USE_ENH_POL_FLAG"},
            {"IsPolicyFilter", "IS_POLICY_FILTER"},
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
            {"AllowCollectionsForAssociateRsvTypes", "ALLOW_COLL_ON_ASC_REC"},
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
            {"AnnuityCurrentValue","ANNUITY_CURRENT_VALUE"},
            {"UseAWD", "USE_AWD" },
            {"DisablePaymentDateValidation", "DIS_PAY_DATE_VALIDATION" },
        };

        /// <summary>
        /// Connection string
        /// </summary>
        private string m_sDSN;
        private readonly string m_sUserName = string.Empty;
        private readonly UserLogin userLogin;

        private readonly int m_iClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private readonly IConfiguration localConfig;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private readonly ConnectionStrings connectionStrings;

        #endregion

        #region Properties
        public void SetDSN(string value)
        {
            m_sDSN = value;
        }

        public int LanguageCode
        {
            get;
            set;
        }

        public string DedReserveType { get; set; }
        public string DedTransactionType { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="p_sConnectString">Connection string</param>
        public LocParms(string p_sConnectString, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            localConfig = configJson;
            m_sDSN = p_sConnectString;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKeys;
        }

        // Changes made for Audit table
        public LocParms(string p_sConnectString, string p_sUserName, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKey, UserLogin userLogin)
        {
            m_sDSN = p_sConnectString;
            m_sUserName = p_sUserName;
            m_iClientId = p_iClientId;
            connectionStrings = ConnectionStringKey;
            localConfig = configJson;
            this.userLogin = userLogin;
        }
        #endregion


        /// <summary>
        /// Gets the Reserve type
        /// </summary>
        /// <param name="p_objDOC">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the Reserve types</returns>
        public XmlDocument GetClaimReserveType(XmlDocument p_objDOC)
        {
            XmlDocument objDOM;
            string sSQL;
            string sLobCode = "";
            string sReserveByClaim = "";
            string sClaimCode = "";
            string strCodeId = string.Empty;
            DbReader objReader;
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//ResClaimType");
                if (objNode != null && objNode.InnerText != null)
                {
                    sReserveByClaim = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//SelectedClaimTypes");
                if (objNode != null && objNode.InnerText != null)
                {
                    sClaimCode = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                XmlElement objElem = objDOM.CreateElement("LOB");
                objDOM.AppendChild(objElem);
                XmlElement objElemParent = objDOM.CreateElement("LOBParms");
                objDOM.FirstChild.AppendChild(objElemParent);
                XmlElement objElemChild = objDOM.CreateElement("Options");
                objDOM.FirstChild.FirstChild.AppendChild(objElemChild);
                objElemParent = objDOM.CreateElement("ReserveOptions");
                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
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
                        strCodeId = string.Join(Conversion.ConvertObjToStr(objReader.GetValue(0)), " ", strCodeId);
                    }
                }
                XmlElement objElemTemp = objDOM.CreateElement("ReserveTypeIds");
                objElemTemp.InnerText = strCodeId;
                objElemParent.AppendChild(objElemTemp);
                return objDOM;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetClaimReserveType.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Updates Claim Reserve Type
        /// </summary>
        /// <param name="p_objDOC">Input Xml containing parameters</param>
        /// <returns>True/False</returns>
        public bool UpdateSysClaimTypeReserve(XmlDocument p_objDOC)
        {
            string sSQL = "";
            string sLobCode = "";
            int iTableId = 0;
            LocalCache objCache;
            string sResByClaimType = "";
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//ResClaimType");
                if (objNode != null && objNode.InnerText != null)
                {
                    sResByClaimType = objNode.InnerText;
                }

                ArrayList alSql = new ArrayList();

                GetNodeDetails(p_objDOC, ref sSQL, ref objNode);

                if (sSQL != string.Empty)
                {
                    sSQL = sSQL[0..^1];
                    sSQL = string.Format("UPDATE {0} SET {1} WHERE {2}", "SYS_PARMS_LOB", sSQL, " LINE_OF_BUS_CODE =" + sLobCode);
                }
                alSql.Add(sSQL);

                sSQL = "DELETE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = " + sLobCode;
                alSql.Add(sSQL);

                if (!Conversion.ConvertStrToBool(sResByClaimType))
                {
                    sSQL = "DELETE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE = " + sLobCode;
                    alSql.Add(sSQL);

                    sSQL = "SELECT DISTINCT RESERVE_TYPE_CODE, LINE_OF_BUS_CODE FROM";
                    sSQL = sSQL + " SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = " + sLobCode;
                    CheckAndInsertSysClaimType(ref sSQL, sLobCode, ref iTableId, alSql);
                }
                else
                {
                    using (objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                        iTableId = objCache.GetTableId("CLAIM_TYPE");

                    sSQL = "INSERT INTO SYS_CLM_TYPE_RES (LINE_OF_BUS_CODE, RESERVE_TYPE_CODE, CLAIM_TYPE_CODE) ";
                    sSQL = sSQL + "SELECT CODES.LINE_OF_BUS_CODE, SYS_LOB_RESERVES.RESERVE_TYPE_CODE, CODES.CODE_ID "
                        + "FROM SYS_LOB_RESERVES, CODES WHERE CODES.LINE_OF_BUS_CODE = " + sLobCode + " AND CODES.TABLE_ID = " + iTableId.ToString()
                        + " AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = CODES.LINE_OF_BUS_CODE";
                    alSql.Add(sSQL);
                }

                sSQL = "UPDATE GLOSSARY SET DTTM_LAST_UPDATE =" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE SYSTEM_TABLE_NAME ='SYS_LOB_RESERVES'";
                alSql.Add(sSQL);
                UTILITY.Save(alSql, m_sDSN, m_iClientId);
                return true;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.UpdateSysClaimTypeReserve.Error", m_iClientId), p_objEx);
            }
        }

        private void CheckAndInsertSysClaimType(ref string sSQL, string sLobCode, ref int iTableId, ArrayList alSql)
        {
            using DbReader objRead = DbFactory.GetDbReader(m_sDSN, sSQL);
            if (objRead != null)
            {
                LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings);
                iTableId = objCache.GetTableId("CLAIM_TYPE");
                objCache.Dispose();
                while (objRead.Read())
                {
                    sSQL = "SELECT DISTINCT CLAIM_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE = " + sLobCode;
                    using (DbReader objRead1 = DbFactory.GetDbReader(m_sDSN, sSQL))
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

        /// <summary>
        /// Saves duplicate number of Days
        /// </summary>
        /// <param name="p_objDOC">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument SaveDupNoOfDays(XmlDocument p_objDOC)
        {
            XmlNode objNode;
            ArrayList alSql;
            string sDupPayCriteria = "";
            string sLobCode = "";
            SortedList objList;
            StringBuilder sbSQL;
            string sDupDays;
            string sSQL;
            try
            {
                alSql = new ArrayList();
                objNode = p_objDOC.SelectSingleNode(".//DupCriteriaValues");
                if (objNode != null && objNode.InnerText != null)
                {
                    sDupPayCriteria = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//DupNoOfDays");
                if (objNode != null && objNode.InnerText != null)
                {
                    string DupNoOfDays = objNode.InnerText;
                    if (DupNoOfDays.Trim() == "")
                        DupNoOfDays = "0";

                    sSQL = "UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS=" + DupNoOfDays
                             + ",DUP_PAY_CRITERIA=" + sDupPayCriteria + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                    alSql.Add(sSQL);
                }

                objList = new SortedList();

                sbSQL = new StringBuilder();
                DbConnection objConn = DbFactory.GetDbConnection(m_sDSN);
                objConn.Open();

                objList.Add(0, "0 - No Additional Criteria");
                objList.Add(1, "1 - Department and Event Date within X Days");
                objList.Add(2, "2 - Operation Org Level and Event Date within X Days");
                objList.Add(3, "3 - Dept, Clm Type and Event Date within X Days");

                objList.Add(4, "4 - Policy Number, Claim Type and Event Date within X days");

                XmlElement objElemTemp = (XmlElement)p_objDOC
                    .SelectSingleNode("//DupClaimCriteria");
                objElemTemp.InnerText = "";
                IDictionaryEnumerator objEnum = objList.GetEnumerator();
                sDupDays = objNode?.InnerText;

                while (objEnum.MoveNext())
                {
                    XmlElement objElemTempTypes = p_objDOC.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", objEnum.Key.ToString());
                    objElemTempTypes.InnerText = objEnum.Value.ToString();
                    if (sDupPayCriteria.ToString().Equals(objEnum.Key.ToString()))
                    {
                        objElemTempTypes.SetAttribute("selected", "1");
                        if (!sDupDays.Trim().Equals(""))
                        {
                            objElemTempTypes.InnerText = objElemTempTypes.InnerText.Replace("X", sDupDays);
                        }
                    }
                    objElemTemp.AppendChild(objElemTempTypes);
                }
                return p_objDOC;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveDupNoOfDays.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// SaveDupPolNoOfDays
        /// </summary>
        /// <param name="p_objDOC"></param>
        /// <returns></returns>
        public bool SaveDupPolNoOfDays(XmlDocument p_objDOC)
        {
            string sSQL;
            string sDupPayCriteria = string.Empty;
            string sDupFlag = string.Empty;
            string sLobCode = string.Empty;
            try
            {
                ArrayList alSql = new ArrayList();
                XmlNode objNode = p_objDOC.SelectSingleNode(".//SelectedPolClaimDuplicateCriteria");
                if (objNode != null && objNode.InnerText != null)
                {
                    sDupPayCriteria = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//LineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//PolClaimDupXDays");
                if (Conversion.ConvertStrToBool(sDupFlag)) sDupFlag = "-1"; else sDupFlag = "0";
                if (objNode != null && objNode.InnerText != null)
                {
                    string PolClaimDupXDays = objNode.InnerText;
                    if (PolClaimDupXDays.Trim() == "")
                        PolClaimDupXDays = "0";

                    sSQL = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS=" + PolClaimDupXDays
                            + ",POL_DUP_CLM_CRITERIA=" + sDupPayCriteria + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                    alSql.Add(sSQL);
                }
                UTILITY.Save(alSql, m_sDSN, m_iClientId);
                return true;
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
        public XmlDocument Get(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM;
            XmlDocument objDocTemp;
            XmlElement objElemTemp = null;
            DbReader objReader;
            StringBuilder objSql;
            LocalCache objCache;
            StringBuilder sbSQL;
            DbConnection objConn;
            string sCaptionLevel = string.Empty;
            DataSet objDs;
            string sTemp = string.Empty;
            string sLobCode = string.Empty;
            int iCount = 0;
            string sIsPolicySystemInterface = string.Empty;
            string sPrinterName = string.Empty;
            string selectedItem = "0";
            SortedList objList;
            try
            {
                SysSettings objSysSettings = new SysSettings(m_sDSN, m_iClientId, localConfig, connectionStrings);
                XmlNode objNode = p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null && !string.IsNullOrEmpty(objNode.InnerText) && objNode.InnerText != "0")
                {
                    sLobCode = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                using (objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                {
                    XmlElement objElem = objDOM.CreateElement("LOB");
                    objDOM.AppendChild(objElem);
                    XmlElement objElemParent = objDOM.CreateElement("LOBParms");
                    objDOM.FirstChild.AppendChild(objElemParent);
                    XmlElement objElemChild = objDOM.CreateElement("Options");
                    objDOM.FirstChild.FirstChild.AppendChild(objElemChild);
                    int iTableId = objCache.GetTableId("LINE_OF_BUSINESS");

                    using (objDs = UTILITY.GetCodeList(iTableId.ToString(), m_sDSN, m_iClientId))
                    {
                        objElemTemp = objDOM.CreateElement("LineOfBusiness");
                        if (objDs.Tables[0] != null)
                        {
                            GetLOBNode(objDOM, objElemTemp, objDs, ref sLobCode, ref iCount, ref selectedItem);
                        }
                    }

                    objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);

                    objElemTemp = objDOM.CreateElement("SelectedLineOfBusiness");
                    objElemTemp.InnerText = selectedItem;
                    objDOM.FirstChild.FirstChild.AppendChild(objElemTemp);
                    selectedItem = "0";

                    if (!string.IsNullOrEmpty(sLobCode))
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
                                string sOrgId = Conversion.ConvertObjToStr(objReader.GetValue("ORG_TABLE_ID"));
                                string sDurationCode = Conversion.ConvertObjToStr(objReader.GetValue("DURATION_CODE"));
                                sCaptionLevel = Conversion.ConvertObjToStr(objReader.GetValue("CAPTION_LEVEL"));

                                objNode = objDOM.SelectSingleNode(".//LOB");
                                objElemTemp = objDOM.CreateElement("UseReserveWorksheet");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("USE_RSV_WK"));
                                objNode.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("AttachReserveWorksheet");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ATTACH_RSV_WK"));
                                objNode.AppendChild(objElemTemp);

                                objElemTemp = objDOM.CreateElement("ReasonCommentsRequiredRSW");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("REASON_COMMENTS_RSV_WK"));
                                objNode.AppendChild(objElemTemp);

                                string strRSWClaimTypes = string.Empty;
                                this.GetRSWClaimType(sLobCode, ref strRSWClaimTypes);

                                objElemTemp = objDOM.CreateElement("ReserveWorksheetClaimTypeIds");
                                objElemTemp.InnerText = strRSWClaimTypes;
                                objNode.AppendChild(objElemTemp);

                                string strRSWClaimStatus = string.Empty;
                                this.GetRSWClaimStatus(sLobCode, ref strRSWClaimStatus);

                                objElemTemp = objDOM.CreateElement("ReserveWorksheetClaimStatusIds");
                                objElemTemp.InnerText = strRSWClaimStatus;
                                objNode.AppendChild(objElemTemp);

                                objElemParent = objDOM.CreateElement("ReserveOptions");
                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                                objElemTemp = objDOM.CreateElement("optClosedReserves1");
                                objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("BAL_TO_ZERO"));

                                objElemParent.AppendChild(objElemTemp);
                                string sResByClaimType = GetCollBalanceDetails(objDOM, ref objElemTemp, objReader, objElemParent);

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
                                objElemTemp = GetClaimNodeDetails(objDOM, objDs, ref sTemp, ref selectedItem, objNode, objElemParent);

                                GetReserveNodeDetail(objDOM, out objElemTemp, sResByClaimType, sTemp, sLobCode, objElemParent);

                                objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                                string strTemp = string.Empty;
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
                                objElemTemp = GetNodeIncDetails(objDOM, objReader, objElemParent);

                                objElemParent.AppendChild(objElemTemp);
                                objElemTemp = objDOM.CreateElement("LevelTypesList");
                                objDs = GetGlossery(objDOM, objElemTemp, ref selectedItem, sOrgId);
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
                                GetPeriodTypeList(objDOM, objElemTemp, objDs, ref selectedItem, sDurationCode);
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
                            objDs = GetGlossaryText(objDOM, objElemTemp, sCaptionLevel, ref selectedItem);
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("CaptionTypes");
                            objElemTemp.InnerText = selectedItem;
                            objElemParent.AppendChild(objElemTemp);
                            selectedItem = "0";
                            objElemTemp = GetNodeUseSettings(objDOM, objReader, objSysSettings, objElemParent);

                            objNode = p_objXmlDocument.SelectSingleNode(".//PrinterName");
                            objElemTemp = GetNodePrinter(objDOM, objReader, ref sPrinterName, objNode, objElemParent);

                            GetDuplicateDetails(objDOM, out objElemTemp, objReader, objElemParent, out string sDupDays, out int iDupCriteria);

                            sbSQL = new StringBuilder();
                            objConn = DbFactory.GetDbConnection(m_sDSN);
                            objConn.Open();

                            objElemTemp = objDOM.CreateElement("DupCriteriaValues");
                            objElemTemp.InnerText = iDupCriteria.ToString();
                            objElemParent.AppendChild(objElemTemp);

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            objList = new SortedList();
                            GetPolicyDuplicates(objDOM, out objElemTemp, objReader, objElemParent, out sDupDays, out iDupCriteria);

                            objElemTemp = objDOM.CreateElement("SelectedPolClaimDuplicateCriteria");
                            objElemTemp.InnerText = iDupCriteria.ToString();
                            objElemParent.AppendChild(objElemTemp);
                            selectedItem = "0";

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);


                            objElemParent = objDOM.CreateElement("AutoAdjustOptions");
                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

                            objElemTemp = objDOM.CreateElement("AutoAdjustTransTypeCode");
                            string strTempAutoAdjustTypes = string.Empty;
                            objDs = GetSysResAutoAdj(objDOM, objElemTemp, sLobCode, ref strTempAutoAdjustTypes);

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
                            objDs = GetSysResColl(objDOM, objElemTemp, sLobCode, ref strTempElemTempTypes);

                            objElemTemp.SetAttribute("codeid", strTempElemTempTypes);
                            objElemParent.AppendChild(objElemTemp);

                            objElemTemp = objDOM.CreateElement("RsvCollRsvTypeCodeListIds");
                            objElemTemp.InnerText = strTempElemTempTypes;
                            objElemParent.AppendChild(objElemTemp);

                            objElemParent = objDOM.CreateElement("AutoCloseOptions");

                            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
                            objElemTemp = objDOM.CreateElement("AutoCloseTransTypeCode");
                            strTempElemTempTypes = string.Empty;
                            objDs = GetSysTransClose(objDOM, objElemTemp, sLobCode, ref strTempElemTempTypes);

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
                            GetNodeDeductibleReserve(objDOM, out objElemTemp, sLobCode, out objElemParent);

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

                    sIsPolicySystemInterface = GetNodePolicySystemInterface(objDOM, out objReader, sIsPolicySystemInterface, out objNode);

                    XmlAttribute PolicySysAttr = objDOM.CreateAttribute("IsPolicySystemInterface");
                    PolicySysAttr.Value = sIsPolicySystemInterface;
                    objNode.Attributes.Append(PolicySysAttr);
                }

                return objDOM;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.Get.Error", m_iClientId), p_objEx);
            }
        }

        private void GetRSWClaimType(string sLobCode, ref string strTempElemTempTypes)
        {
            using (DbReader objReader = DbFactory.GetDbReader(m_sDSN, "SELECT CLAIM_TYPE_CODE FROM SYS_LOB_RSW_CLAIM_TYPE WHERE LINE_OF_BUS_CODE=" + sLobCode))
            {
                while (objReader.Read())
                {
                    strTempElemTempTypes = string.Join(Conversion.ConvertObjToStr(objReader["CLAIM_TYPE_CODE"]), " ", strTempElemTempTypes);
                }
            }
        }

        private void GetRSWClaimStatus(string sLobCode, ref string strTempElemTempStatus)
        {
            using (DbReader objReader = DbFactory.GetDbReader(m_sDSN, "SELECT CLAIM_STATUS_CODE FROM SYS_LOB_RSW_CLAIM_STATUS WHERE LINE_OF_BUS_CODE=" + sLobCode))
            {
                while (objReader.Read())
                {
                    strTempElemTempStatus = string.Join(Conversion.ConvertObjToStr(objReader["CLAIM_STATUS_CODE"]), " ", strTempElemTempStatus);
                }
            }
        }

        private XmlElement GetNodeIncDetails(XmlDocument objDOM, DbReader objReader, XmlElement objElemParent)
        {
            XmlElement objElemTemp = objDOM.CreateElement("IncClmTypeFlag");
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

            return objElemTemp;
        }

        private string GetNodePolicySystemInterface(XmlDocument objDOM, out DbReader objReader, string sIsPolicySystemInterface, out XmlNode objNode)
        {
            objNode = objDOM.SelectSingleNode("//IsPolicyFilter");
            using (objReader = DbFactory.GetDbReader(m_sDSN, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME ='USE_POLICY_INTERFACE'"))
            {
                if (objReader.Read())
                {
                    sIsPolicySystemInterface = objReader["STR_PARM_VALUE"].ToString();
                }
            }

            return sIsPolicySystemInterface;
        }

        private void GetLOBNode(XmlDocument objDOM, XmlElement objElemTemp, DataSet objDs, ref string sLobCode, ref int iCount, ref string selectedItem)
        {
            bool bAddLOB;
            SysSettings objSysSettings = new SysSettings(m_sDSN, m_iClientId, localConfig, connectionStrings);
            foreach (DataRow dr in objDs.Tables[0].Rows)
            {
                bAddLOB = false;
                bAddLOB = CheckLOBFlags(bAddLOB, objSysSettings, dr);

                if (bAddLOB)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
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

        private void GetNodeDeductibleReserve(XmlDocument objDOM, out XmlElement objElemTemp, string sLobCode, out XmlElement objElemParent)
        {
            objElemParent = objDOM.CreateElement("DeductibleReserveMappingOptions");
            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);

            string strtemp = string.Empty;
            GetReserveTypeForDedTab(sLobCode, ref strtemp);
            objElemTemp = objDOM.CreateElement("DeductibleReservesTypeIds");
            objElemTemp.InnerText = strtemp;
            objElemParent.AppendChild(objElemTemp);

            objDOM.FirstChild.FirstChild.FirstChild.AppendChild(objElemParent);
            objElemParent = (XmlElement)objDOM.SelectSingleNode("//DeductibleReserveMappingOptions");
        }

        private XmlElement GetNodePrinter(XmlDocument objDOM, DbReader objReader, ref string sPrinterName, XmlNode objNode, XmlElement objElemParent)
        {
            XmlElement objElemTemp;
            if (objNode != null && objNode.InnerText != null && objNode.InnerText != "")
            {
                sPrinterName = objNode.InnerText;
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
            return objElemTemp;
        }

        private XmlElement GetNodeUseSettings(XmlDocument objDOM, DbReader objReader, SysSettings objSysSettings, XmlElement objElemParent)
        {
            XmlElement objElemTemp = objDOM.CreateElement("UseAdjusterText");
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

            objElemTemp = objDOM.CreateElement("AnnuityCurrentValue");
            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("ANNUITY_CURRENT_VALUE"));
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
            objElemTemp = objDOM.CreateElement("UseReserveAnalytics");
            objElemTemp.InnerText = objSysSettings.ODGRCENABLE.ToString();
            objElemParent.AppendChild(objElemTemp);
            objElemTemp = objDOM.CreateElement("UsePolicyInterface");
            objElemTemp.InnerText = objSysSettings.UsePolicyInterface.ToString();
            objElemParent.AppendChild(objElemTemp);
            objElemTemp = objDOM.CreateElement("DirectToPrinter");
            objElemTemp.InnerText = Conversion.ConvertObjToStr(objReader.GetValue("DIRECT_TO_PRINTER"));
            objElemParent.AppendChild(objElemTemp);
            return objElemTemp;
        }

        private void GetReserveNodeDetail(XmlDocument objDOM, out XmlElement objElemTemp, string sResByClaimType, string sTemp, string sLobCode, XmlElement objElemParent)
        {
            string strTemp = string.Empty;
            if (sResByClaimType.Trim().Equals("-1"))
            {
                GetReserveType(sLobCode, sTemp, true, ref strTemp);
            }
            else
            {
                GetReserveType(sLobCode, sTemp, false, ref strTemp);
            }

            objElemTemp = objDOM.CreateElement("ReserveTypeIds");
            objElemTemp.InnerText = strTemp;
            objElemParent.AppendChild(objElemTemp);

            strTemp = string.Empty;
            this.GetMedicalReserveType(sLobCode, ref strTemp);
            objElemTemp = objDOM.CreateElement("MedicalReserveTypeIds");
            objElemTemp.InnerText = strTemp;
            objElemParent.AppendChild(objElemTemp);
        }

        private XmlElement GetClaimNodeDetails(XmlDocument objDOM, DataSet objDs, ref string sTemp, ref string selectedItem, XmlNode objNode, XmlElement objElemParent)
        {
            XmlElement objElemTemp;
            if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
            {
                sTemp = objNode.InnerText;
            }

            objElemTemp = objDOM.CreateElement("ClaimTypes");
            CheckClaimTypes(objDOM, objElemTemp, objDs, ref sTemp, ref selectedItem);

            objElemParent.AppendChild(objElemTemp);

            objElemTemp = objDOM.CreateElement("SelectedClaimTypes");
            objElemTemp.InnerText = selectedItem;
            objElemParent.AppendChild(objElemTemp);
            selectedItem = "0";
            return objElemTemp;
        }

        private string GetCollBalanceDetails(XmlDocument objDOM, ref XmlElement objElemTemp, DbReader objReader, XmlElement objElemParent)
        {
            string sResByClaimType;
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

            objElemTemp = BindReserveTypes(objDOM, objReader, objElemParent);
            return sResByClaimType;
        }

        private bool CheckLOBFlags(bool bAddLOB, SysSettings objSysSettings, DataRow dr)
        {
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

            return bAddLOB;
        }

        private void GetPeriodTypeList(XmlDocument objDOM, XmlElement objElemTemp, DataSet objDs, ref string selectedItem, string sDurationCode)
        {
            if (objDs.Tables[0] != null)
            {

                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["CODE_ID"]));
                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["SHORT_CODE"] + " - " + Conversion.ConvertObjToStr(dr["CODE_DESC"])));
                    if (sDurationCode.Trim().Equals(Conversion.ConvertObjToStr(dr["CODE_ID"])))
                        selectedItem = Conversion.ConvertObjToStr(dr["CODE_ID"]);

                    objElemTemp.AppendChild(objElemTempTypes);
                }

            }
        }

        private DataSet GetGlossery(XmlDocument objDOM, XmlElement objElemTemp, ref string selectedItem, string sOrgId)
        {
            DataSet objDs = DbFactory.GetDataSet(m_sDSN, "select GLOSSARY_TEXT.table_id,table_name from glossary,GLOSSARY_TEXT where glossary_type_code=5 and GLOSSARY_TEXT.table_id=glossary.table_id", m_iClientId);
            if (objDs.Tables[0] != null)
            {
                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["table_id"]));
                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["table_name"]));
                    if (sOrgId.Trim().Equals(Conversion.ConvertObjToStr(dr["table_id"])))
                        selectedItem = Conversion.ConvertObjToStr(dr["table_id"]);

                    objElemTemp.AppendChild(objElemTempTypes);
                }

            }

            return objDs;
        }

        private DataSet GetGlossaryText(XmlDocument objDOM, XmlElement objElemTemp, string sCaptionLevel, ref string selectedItem)
        {
            DataSet objDs = DbFactory.GetDataSet(m_sDSN, "SELECT TABLE_ID, TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID BETWEEN 1005 AND 1012 ORDER BY TABLE_ID", m_iClientId);
            if (objDs.Tables[0] != null)
            {

                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["table_id"]));
                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr["TABLE_NAME"]));
                    if (sCaptionLevel.Trim().Equals(Conversion.ConvertObjToStr(dr["table_id"])))
                        selectedItem = Conversion.ConvertObjToStr(dr["table_id"]);

                    objElemTemp.AppendChild(objElemTempTypes);
                }
            }

            return objDs;
        }

        private void GetPolicyDuplicates(XmlDocument objDOM, out XmlElement objElemTemp, DbReader objReader, XmlElement objElemParent, out string sDupDays, out int iDupCriteria)
        {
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
        }

        private void GetDuplicateDetails(XmlDocument objDOM, out XmlElement objElemTemp, DbReader objReader, XmlElement objElemParent, out string sDupDays, out int iDupCriteria)
        {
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
        }

        private DataSet GetSysResAutoAdj(XmlDocument objDOM, XmlElement objElemTemp, string sLobCode, ref string strTempAutoAdjustTypes)
        {
            DataSet objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_RES_AUTOADJ WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
            if (objDs.Tables[0] != null)
            {

                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]));
                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                    objElemTemp.AppendChild(objElemTempTypes);
                    strTempAutoAdjustTypes = string.Join(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), " ", strTempAutoAdjustTypes);
                }
            }

            return objDs;
        }

        private DataSet GetSysResColl(XmlDocument objDOM, XmlElement objElemTemp, string sLobCode, ref string strTempElemTempTypes)
        {
            DataSet objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
            if (objDs.Tables[0] != null)
            {
                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]));
                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                    objElemTemp.AppendChild(objElemTempTypes);
                    strTempElemTempTypes = string.Join(Conversion.ConvertObjToStr(dr["RES_TYPE_CODE"]), " ", strTempElemTempTypes);
                }
            }

            return objDs;
        }

        private DataSet GetSysTransClose(XmlDocument objDOM, XmlElement objElemTemp, string sLobCode, ref string strTempElemTempTypes)
        {
            DataSet objDs = DbFactory.GetDataSet(m_sDSN, "SELECT * FROM SYS_TRANS_CLOSE WHERE LINE_OF_BUS_CODE=" + sLobCode, m_iClientId);
            if (objDs.Tables[0] != null)
            {

                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]));
                    objElemTempTypes.InnerText = UTILITY.GetCode(Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]), m_sDSN, m_iClientId, localConfig, connectionStrings);
                    objElemTemp.AppendChild(objElemTempTypes);
                    strTempElemTempTypes = string.Join(Conversion.ConvertObjToStr(dr["TRANS_TYPE_CODE"]), " ", strTempElemTempTypes);
                }
            }

            return objDs;
        }

        private void CheckClaimTypes(XmlDocument objDOM, XmlElement objElemTemp, DataSet objDs, ref string sTemp, ref string selectedItem)
        {
            if (objDs.Tables[0] != null)
            {
                for (int i = 0; i < objDs.Tables[0].Rows.Count; i++)
                {
                    DataRow dr = objDs.Tables[0].Rows[i];

                    if ((i == 0) && (string.IsNullOrEmpty(sTemp) || sTemp == "0"))
                    {
                        sTemp = Conversion.ConvertObjToStr(dr[0]);
                    }

                    XmlElement objElemTempTypes = objDOM.CreateElement("Types");
                    objElemTempTypes.SetAttribute("value", Conversion.ConvertObjToStr(dr[0]));
                    objElemTempTypes.SetAttribute("label", Conversion.ConvertObjToStr(dr[1] + " - " + Conversion.ConvertObjToStr(dr[2])));

                    if (sTemp.Trim().Equals(Conversion.ConvertObjToStr(dr[0])))
                    {
                        selectedItem = Conversion.ConvertObjToStr(dr[0]);
                    }
                    objElemTemp.AppendChild(objElemTempTypes);
                }
            }
        }

        private XmlElement BindReserveTypes(XmlDocument objDOM, DbReader objReader, XmlElement objElemParent)
        {
            XmlElement objElemTemp;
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

            if (Conversion.ConvertObjToStr(objReader.GetValue("ALLOW_COLL_ON_ASC_REC")) != "-1")
            {
                objElemTemp = objDOM.CreateElement("AllowCollectionsForAssociateRsvTypes");
                objElemTemp.InnerText = "0";
                objElemParent.AppendChild(objElemTemp);
            }
            else
            {
                objElemTemp = objDOM.CreateElement("AllowCollectionsForAssociateRsvTypes");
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

            return objElemTemp;
        }

        private XmlDocument GetPerReserveType(string sLobCode, int sRsvIncrCode, ref string strCodeId)
        {
            XmlDocument objDOM;
            DbReader objReader;
            try
            {
                objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("Reserves");
                objDOM.AppendChild(objElemParent);
                string sSQL = string.Format("SELECT SYS_RES_COLL_IN_RSV_INCR_BAL.RES_TYPE_CODE,CODES_TEXT.SHORT_CODE,CODES_TEXT.CODE_DESC FROM SYS_RES_COLL_IN_RSV_INCR_BAL, CODES_TEXT, CODES" +
                       " WHERE SYS_RES_COLL_IN_RSV_INCR_BAL.RES_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                       " CODES_TEXT.CODE_ID = CODES.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = {0} AND CODES.DELETED_FLAG <> -1 " +
                       " AND SYS_RES_COLL_IN_RSV_INCR_BAL.LINE_OF_BUS_CODE = {1} AND SYS_RES_COLL_IN_RSV_INCR_BAL.COLL_IN_RSV_BAL={2} " +
                       " ORDER BY CODES_TEXT.CODE_DESC", this.LanguageCode, sLobCode, sRsvIncrCode);
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = objDOM.CreateElement("Reserve");
                        objElemTemp.SetAttribute("value", Convert.ToString(objReader.GetValue(0)));
                        objElemTemp.InnerText = objReader.GetString(1) + " " + objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = string.Join(Conversion.ConvertObjToStr(objReader.GetValue(0)), " ", strCodeId);
                    }
                }

                return objDOM;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetPerReserveType.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Saves the data to the database
        /// </summary>
        /// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
        /// <returns>True/False</returns>
        public XmlDocument Save(XmlDocument p_objXmlDocument, string sDataSrcName)
        {
            string sSql = string.Empty;
            bool sDuplicateClaimCriteriaDisabled = false;
            bool bClm_AdjTxtDisabled = false;
            bool bClm_PrgNotesDisabled = false;
            string sLobCode = string.Empty;
            string sDupPayCriteria = string.Empty;
            bool bPreviousAllocateFundsAuto;
            bool bCurrentAllocateFundsAuto;
            try
            {
                XmlNode objNode = p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                    sLobCode = objNode.InnerText;
                PolicyFields(p_objXmlDocument);

                bPreviousAllocateFundsAuto = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sDSN, "SELECT ALLOCATION_FUNDSAUTO FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + sLobCode), m_iClientId);

                GetNodeDetails(p_objXmlDocument, ref sSql, ref objNode);
                ArrayList alQuery = new ArrayList();
                if (sSql != string.Empty)
                {
                    sSql = sSql[0..^1];
                    sSql = sSql + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now);
                    sSql = String.Format("UPDATE {0} SET {1} WHERE {2}", "SYS_PARMS_LOB", sSql, " LINE_OF_BUS_CODE =" + sLobCode);
                    alQuery.Add(sSql);
                }
                SaveAutoOptions(alQuery, p_objXmlDocument, "SYS_TRANS_CLOSE", "AutoCloseTransTypeCodeIds");
                SaveAutoOptions(alQuery, p_objXmlDocument, "SYS_RES_AUTOADJ", "AutoAdjustTransTypeCodeListIds");
                SaveCollOptions(alQuery, p_objXmlDocument, "SYS_RES_COLL_NOT_ALLOWED", "RsvCollRsvTypeCodeListIds");
                SavePerReserveTypes(alQuery, p_objXmlDocument);
                SaveReserveTypes(alQuery, p_objXmlDocument);
                if (sLobCode.Equals("844") || sLobCode.Equals("243"))
                {
                    SaveMedicalReserveTypes(alQuery, p_objXmlDocument);
                }

                SaveRSWClaimTypesAndStatus(alQuery, p_objXmlDocument);
                objNode = p_objXmlDocument.SelectSingleNode("//Duplicate");
                UpdateSysParmsLOBForDuplicates(p_objXmlDocument, ref sSql, ref sDuplicateClaimCriteriaDisabled, sLobCode, ref sDupPayCriteria, ref objNode, alQuery);

                objNode = p_objXmlDocument.SelectSingleNode("//PolClaimDuplicateFlag");
                bool bDupPolClmDowFlg = false;
                UpdateSysParmsLOBForPolClaimDup(ref sSql, ref sDuplicateClaimCriteriaDisabled, sLobCode, objNode, alQuery, ref bDupPolClmDowFlg);

                objNode = p_objXmlDocument.SelectSingleNode("//IncOrgFlag");
                UpdateSysParmsLOBForOrg(p_objXmlDocument, ref sSql, sLobCode, ref objNode, alQuery);

                bool bDupPolClmCriteriaDisabled = false;
                objNode = p_objXmlDocument.SelectSingleNode(".//SelectedPolClaimDuplicateCriteria");
                UpdateSysParmsLOBForSelPolicy(p_objXmlDocument, ref sSql, sLobCode, ref objNode, alQuery, bDupPolClmDowFlg, bDupPolClmCriteriaDisabled);

                objNode = p_objXmlDocument.SelectSingleNode(".//UseAdjusterText");
                UpdateSysParmsLOBForUseTypes(p_objXmlDocument, ref sSql, ref bClm_AdjTxtDisabled, ref bClm_PrgNotesDisabled, sLobCode, ref objNode, alQuery);

                objNode = p_objXmlDocument.SelectSingleNode(".//IsPolicyFilter");
                UpdateSysParmsLOBForIsPolicy(p_objXmlDocument, ref sSql, bClm_AdjTxtDisabled, bClm_PrgNotesDisabled, sLobCode, ref objNode, alQuery);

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
                objNode = p_objXmlDocument.SelectSingleNode(".//DisablePaymentDateValidation");
                UpdateSysParmsLOBForDisPayment(ref sSql, ref bClm_AdjTxtDisabled, sLobCode, objNode, alQuery);
                UTILITY.Save(alQuery, m_sDSN, m_iClientId);
                bCurrentAllocateFundsAuto = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(m_sDSN, "SELECT ALLOCATION_FUNDSAUTO FROM SYS_PARMS_LOB WHERE LINE_OF_BUS_CODE=" + sLobCode), m_iClientId);

                if (bPreviousAllocateFundsAuto != bCurrentAllocateFundsAuto)
                {
                    ScheduleTMForResBal(sLobCode);
                }
                return p_objXmlDocument;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.Save.Error", m_iClientId), p_objEx);
            }
        }

        private void PolicyFields(XmlDocument p_objXmlDocument)
        {
            XmlNode objNode = p_objXmlDocument.SelectSingleNode(".//UseEnhPol");
            SetFieldValues(objNode);

            objNode = p_objXmlDocument.SelectSingleNode(".//IsPolicyFilter");
            SetFieldValues(objNode);

            objNode = p_objXmlDocument.SelectSingleNode(".//DisablePaymentDateValidation");
            SetFieldValues(objNode);

            objNode = p_objXmlDocument.SelectSingleNode(".//ShowRecoveryReserveRowWhenDeductibleIsOn");
            SetFieldValues(objNode);

            objNode = p_objXmlDocument.SelectSingleNode(".//PreventPrintZeroCheck");
            SetFieldValues(objNode);

            objNode = p_objXmlDocument.SelectSingleNode(".//AllowToApplyDedPayments");
            SetFieldValues(objNode);

        }

        private void SetFieldValues(XmlNode objNode)
        {
            if (objNode != null && string.IsNullOrEmpty(objNode.InnerText))
            {
                objNode.InnerText = "0";
            }
        }

        private void UpdateSysParmsLOBForDisPayment(ref string sSql, ref bool bClm_AdjTxtDisabled, string sLobCode, XmlNode objNode, ArrayList alQuery)
        {
            if (objNode != null && Conversion.ConvertStrToBool(objNode.InnerText))
            {
                sSql = "UPDATE SYS_PARMS_LOB SET DIS_PAY_DATE_VALIDATION = -1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                bClm_AdjTxtDisabled = true;
                alQuery.Add(sSql);
            }
        }

        private void UpdateSysParmsLOBForIsPolicy(XmlDocument p_objXmlDocument, ref string sSql, bool bClm_AdjTxtDisabled, bool bClm_PrgNotesDisabled, string sLobCode, ref XmlNode objNode, ArrayList alQuery)
        {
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

            if (bClm_AdjTxtDisabled && !bClm_PrgNotesDisabled)
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//UseClaimComments");
                if (objNode != null)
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
        }

        private void UpdateSysParmsLOBForUseTypes(XmlDocument p_objXmlDocument, ref string sSql, ref bool bClm_AdjTxtDisabled, ref bool bClm_PrgNotesDisabled, string sLobCode, ref XmlNode objNode, ArrayList alQuery)
        {
            if (objNode != null)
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


            objNode = p_objXmlDocument.SelectSingleNode(".//UseEnhancedNotes");
            if (objNode != null)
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
        }

        private void UpdateSysParmsLOBForSelPolicy(XmlDocument p_objXmlDocument, ref string sSql, string sLobCode, ref XmlNode objNode, ArrayList alQuery, bool bDupPolClmDowFlg, bool bDupPolClmCriteriaDisabled)
        {
            string sDupPolClamCriteria = string.Empty;
            if (objNode != null && objNode.InnerText != null)
            {
                sDupPolClamCriteria = (bDupPolClmDowFlg) ? objNode.InnerText : "-1";
            }
            if (string.IsNullOrEmpty(sDupPolClamCriteria.Trim()))
                sDupPolClamCriteria = "-1";
            if (!bDupPolClmCriteriaDisabled)
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//PolClaimDupXDays");
                if (objNode != null && objNode.InnerText != null)
                {
                    sSql = "UPDATE SYS_PARMS_LOB SET POL_DUP_NUM_DAYS=" + (string.IsNullOrEmpty(objNode.InnerText) ? "0" : objNode.InnerText)
                            + ",POL_DUP_CLM_CRITERIA=" + sDupPolClamCriteria + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                    alQuery.Add(sSql);
                }
            }
        }

        private void UpdateSysParmsLOBForOrg(XmlDocument p_objXmlDocument, ref string sSql, string sLobCode, ref XmlNode objNode, ArrayList alQuery)
        {
            if (objNode != null && objNode.InnerText != null && !Conversion.ConvertStrToBool(objNode.InnerText))
            {
                sSql = "UPDATE SYS_PARMS_LOB SET ORG_TABLE_ID=0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                alQuery.Add(sSql);
            }
            objNode = p_objXmlDocument.SelectSingleNode("//WeeksPerMonth");
            if (objNode != null && objNode.InnerText != null)
            {
                if (objNode.InnerText == "")
                    objNode.InnerText = "0";

                sSql = "UPDATE SYS_PARMS_LOB SET NO_WEEKS_PER_MONTH = " + objNode.InnerText + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                alQuery.Add(sSql);
            }
            objNode = p_objXmlDocument.SelectSingleNode("//optTrigger");
            if (objNode != null && objNode.InnerText != null)
            {
                if (objNode.InnerText == "")
                    objNode.InnerText = "0";

                sSql = "UPDATE SYS_PARMS_LOB SET EVENT_TRIGGER=" + objNode.InnerText + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD= " + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                alQuery.Add(sSql);
            }
        }

        private void UpdateSysParmsLOBForPolClaimDup(ref string sSql, ref bool sDuplicateClaimCriteriaDisabled, string sLobCode, XmlNode objNode, ArrayList alQuery, ref bool bDupPolClmDowFlg)
        {
            if (objNode != null && objNode.InnerText != null)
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

        private void UpdateSysParmsLOBForDuplicates(XmlDocument p_objXmlDocument, ref string sSql, ref bool sDuplicateClaimCriteriaDisabled, string sLobCode, ref string sDupPayCriteria, ref XmlNode objNode, ArrayList alQuery)
        {
            if (objNode != null && objNode.InnerText != null)
            {
                if (!Conversion.ConvertStrToBool(objNode.InnerText))
                {
                    sSql = "UPDATE SYS_PARMS_LOB SET DUPLICATE_FLAG=0,DUP_PAY_CRITERIA=-1,DUP_NUM_DAYS=0,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                    sDuplicateClaimCriteriaDisabled = true;
                    alQuery.Add(sSql);
                }
                else
                {
                    sSql = "UPDATE SYS_PARMS_LOB SET DUPLICATE_FLAG=-1,UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + "WHERE LINE_OF_BUS_CODE =" + sLobCode;
                    alQuery.Add(sSql);
                }
            }
            objNode = p_objXmlDocument.SelectSingleNode(".//DupCriteriaValues");
            if (objNode != null && objNode.InnerText != null)
            {
                sDupPayCriteria = objNode.InnerText;
            }
            if (sDupPayCriteria.Trim() == "")
                sDupPayCriteria = "0";

            if (!sDuplicateClaimCriteriaDisabled)
            {
                objNode = p_objXmlDocument.SelectSingleNode(".//DupNoOfDays");
                if (objNode != null && objNode.InnerText != null)
                {
                    string DupNoOfDays = objNode.InnerText;
                    if (DupNoOfDays.Trim() == "")
                        DupNoOfDays = "0";

                    sSql = "UPDATE SYS_PARMS_LOB SET DUP_NUM_DAYS=" + DupNoOfDays
                            + ",DUP_PAY_CRITERIA=" + sDupPayCriteria + ",UPDATED_BY_USER='" + m_sUserName + "',DTTM_RCD_LAST_UPD=" + Conversion.ToDbDateTime(DateTime.Now) + " WHERE LINE_OF_BUS_CODE= " + sLobCode;
                    alQuery.Add(sSql);
                }
            }
        }

        private void GetNodeDetails(XmlDocument p_objXmlDocument, ref string sSql, ref XmlNode objNode)
        {
            for (int i = 13; i <= arrFields.GetUpperBound(0); i++)
            {
                string sValue1 = arrFields[i, 0];
                string sValue2 = arrFields[i, 1];
                p_objXmlDocument.PreserveWhitespace = false;
                objNode = p_objXmlDocument.SelectSingleNode(".//" + sValue1);
                string sTemp = "";
                if (objNode != null)
                {
                    GetNodeInnerDetails(ref sSql, objNode, sValue2, ref sTemp);
                }
            }
        }

        private void GetNodeInnerDetails(ref string sSql, XmlNode objNode, string sValue2, ref string sTemp)
        {
            if (objNode.Attributes["type"] != null)
            {
                if (objNode.Attributes["type"].Value.Equals("checkbox") || objNode.Attributes["type"].Value.Equals("radio"))
                {
                    string temp = Conversion.ConvertStrToBool(objNode.InnerText.Trim()) ? "-1" : "0";
                    sTemp = (objNode.InnerText != null) ? temp : "0";
                }
                sSql += String.Format(" {0} = {1},", sValue2, sTemp == "" ? "null" : "'" + sTemp + "'");
            }
            else if (objNode.InnerText != null)
            {
                sSql += String.Format(" {0} = {1},", sValue2, objNode.InnerText.ToUpper() == "" ? "null" : "'" + objNode.InnerText + "'");
            }
        }

        private void ScheduleTMForResBal(string sLobCode)
        {
            try
            {
                TaskManager objTaskManager = new TaskManager(userLogin, m_iClientId, localConfig, connectionStrings);
                ScheduleDetails objSchedule;                
                int iTypeId = 0;
                objSchedule = new ScheduleDetails
                {
                    ScheduleState = 1,
                    ScheduleTypeId = 1
                };
                string sTMConnectionString = connectionStrings.TaskManagerDataSource;
                string sSql = "SELECT TASK_TYPE_ID  FROM TM_TASK_TYPE  WHERE SYSTEM_MODULE_NAME  = 'Resbal' ";

                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    if (objRdr.Read())
                    {
                        iTypeId = Conversion.ConvertObjToInt(objRdr[0], m_iClientId);
                    }
                    else
                    {
                        throw new RMAppException(Globalization.GetString("TaskNotFound.Error", m_iClientId));
                    }
                }
                StringBuilder stringBuilder = new StringBuilder("<Details><ScheduleTypeId/><ScheduleTypeText/>");
                stringBuilder.AppendFormat("<LangCode>{0}</LangCode>", LanguageCode);
                stringBuilder.Append("<CronExpression>-1</CronExpression>");
                stringBuilder.Append("<CronType>-1</CronType>");
                stringBuilder.Append("<TaskTypeText>Reserve Balance</TaskTypeText>");
                stringBuilder.Append("<TaskNameLabel/><SubTaskNameLabel/>");
                stringBuilder.Append("<ScheduleId>0</ScheduleId>");
                stringBuilder.Append("<chkAdd_EmailNotification>False</chkAdd_EmailNotification>");
                stringBuilder.Append("<rbStatus_TMEmailNotification>0</rbStatus_TMEmailNotification>");
                stringBuilder.Append("<LoginUserNameToEmail/>");
                stringBuilder.Append("<chkRemove_JobFiles>False</chkRemove_JobFiles>");
                stringBuilder.AppendFormat("<TaskType>{0}</TaskType>", iTypeId);
                stringBuilder.Append("<TaskName>Reserve Balance</TaskName>");
                stringBuilder.Append("<SubTaskValue/><SubTaskId>0</SubTaskId>");
                stringBuilder.Append("<OptionsetId>0</OptionsetId>");
                stringBuilder.Append("<SystemModuleName>Resbal</SystemModuleName>");
                stringBuilder.Append("<IsDataIntegratorTask>0</IsDataIntegratorTask>");
                stringBuilder.Append("<StartDate/><EndDate/>");
                stringBuilder.Append("<chkAdd_DiaryNotification>False</chkAdd_DiaryNotification>");
                stringBuilder.Append("<chkAdd_SendDiaryNotification>False</chkAdd_SendDiaryNotification>");
                stringBuilder.Append("<txtDiaryEmailToAddr/>");
                stringBuilder.Append("<rbStatus_TMDiaryNotification>1</rbStatus_TMDiaryNotification>");
                stringBuilder.Append("<ResbalOption>1</ResbalOption>");
                stringBuilder.Append("<ResbalClaimNumber/>");
                stringBuilder.AppendFormat("<Resballob>{0}</Resballob>", sLobCode);
                stringBuilder.Append("<CorrectReserveHistory>False</CorrectReserveHistory>");
                stringBuilder.AppendFormat("<FromDate>{0}</FromDate>", Conversion.ToDbDate(DateTime.Now));
                stringBuilder.AppendFormat("<ToDate>{0}</ToDate><saved/></Details>", Conversion.ToDbDate(DateTime.Now));
                XmlDocument inXmlDocument = new XmlDocument();
                XmlDocument readXmlDocument;
                inXmlDocument.LoadXml(stringBuilder.ToString());
                objSchedule.Config = stringBuilder.ToString();
                #region Duplicacy check

                int iAlreadyScheduledCount = 0;
                sSql = string.Format("SELECT CONFIG FROM TM_SCHEDULE WHERE IS_UX_JOB = 1 AND START_DATE IS NULL AND END_DATE IS NULL AND  TASK_TYPE_ID ={0}", iTypeId);
                using (DbReader objRdr = DbFactory.ExecuteReader(sTMConnectionString, sSql))
                {
                    while (objRdr.Read())
                    {
                        readXmlDocument = new XmlDocument();
                        readXmlDocument.LoadXml(objRdr[0].ToString());
                        var xDocument = XDocument.Parse(objRdr[0].ToString());
                        CheckXmlDocumentIsMatching(xDocument, ref iAlreadyScheduledCount, userLogin);
                    }
                }

                if (iAlreadyScheduledCount > 0)
                {
                    // the task is already scheduled. Exiting in which case.
                    return;
                }

                #endregion

                objTaskManager.SaveSettings(inXmlDocument);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("TaskScheduleException.Error", m_iClientId), p_objEx);
            }
        }

        private static void CheckXmlDocumentIsMatching(XDocument outXDocument, ref int iAlreadyScheduledCount, UserLogin userLogin)
        {
            Dictionary<string, string> argsDictionary = outXDocument.Descendants("Args").Elements("arg")
              .Select(sp => new
              {
                  key = sp.Attribute("key").Value,
                  value = sp.Value
              }).ToDictionary(sp => sp.key, sp => sp.value);
            argsDictionary.TryGetValue("datasource", out string dataSource);
            argsDictionary.TryGetValue("loginname", out string loginName);
            argsDictionary.TryGetValue("resbaloption", out string resbalOption);
            argsDictionary.TryGetValue("correctreservehistory", out string correctReserveHistory);
            argsDictionary.TryGetValue("clientid", out string clientId);
            if (!string.IsNullOrEmpty(dataSource)
                && !string.IsNullOrEmpty(loginName)
                && !string.IsNullOrEmpty(resbalOption)
                && !string.IsNullOrEmpty(correctReserveHistory)
                && !string.IsNullOrEmpty(clientId)
                && dataSource == userLogin.objRiskmasterDatabase.DataSourceName
                && loginName == userLogin.LoginName
                && Conversion.ConvertObjToInt(resbalOption, userLogin.ClientId) == 1
                && correctReserveHistory.Equals("false", StringComparison.InvariantCultureIgnoreCase)
                && Conversion.ConvertObjToInt(clientId, userLogin.ClientId) == userLogin.ClientId)
            {
                iAlreadyScheduledCount = 1;
            }
        }

        private void SavePerReserveTypes(ArrayList alQuery, XmlDocument p_objXmlDocument)
        {
            string[] arrIds;
            DbConnection objConn;
            string sLobCode = string.Empty, sPerReserveTypesBalance = string.Empty, sPerReserveTypesIncurred = string.Empty;
            try
            {
                XmlNode objNode = p_objXmlDocument.SelectSingleNode(".//SelectedLineOfBusiness");

                if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sLobCode = objNode.InnerText;
                }

                objNode = p_objXmlDocument.SelectSingleNode(".//PerReserveTypesBalanceIds");
                if (objNode != null && objNode.InnerText != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sPerReserveTypesBalance = objNode.InnerText;
                }
                objNode = p_objXmlDocument.SelectSingleNode(".//PerReserveTypesIncurredIds");
                if (objNode != null && objNode.InnerText != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sPerReserveTypesIncurred = objNode.InnerText;
                }

                using (objConn = DbFactory.GetDbConnection(m_sDSN))
                {
                    objConn.Open();
                    objConn.ExecuteNonQuery("DELETE FROM SYS_RES_COLL_IN_RSV_INCR_BAL WHERE LINE_OF_BUS_CODE = " + sLobCode);
                }

                arrIds = InsertReserveIncBalance(alQuery, sLobCode, sPerReserveTypesBalance, sPerReserveTypesIncurred);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SavePerReserveTypes.Error", m_iClientId), p_objEx);
            }
        }

        private string[] InsertReserveIncBalance(ArrayList alQuery, string sLobCode, string sPerReserveTypesBalance, string sPerReserveTypesIncurred)
        {
            string sSQL;
            string[] arrIds = sPerReserveTypesBalance.Split(' ');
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

            return arrIds;
        }

        private void SaveReserveTypes(ArrayList p_alSql, XmlDocument p_objDOC)
        {
            string sSQL;
            XmlNode objNode;
            DbConnection objConn;
            string sResByClaimType = "";
            string sClaimType = "";
            string sLobCode = "";
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//ResClaimType");
                if (objNode != null && objNode.InnerText != null)
                {
                    sResByClaimType = objNode.InnerText;
                }

                if (Conversion.ConvertStrToBool(sResByClaimType.Trim()))
                {
                    objNode = p_objDOC.SelectSingleNode(".//SelectedClaimTypes");
                    if (objNode != null && objNode.InnerText != null)
                    {
                        sClaimType = objNode.InnerText;
                    }
                    sSQL = "DELETE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE=" + sLobCode + " AND claim_type_code=" + sClaimType;
                    p_alSql.Add(sSQL);
                    objNode = p_objDOC.SelectSingleNode("//ReserveTypeIds");
                    SaveSysClaimTypeReserves(p_alSql, ref sSQL, objNode, sClaimType, sLobCode);
                }
                else
                {
                    objNode = p_objDOC.SelectSingleNode("//ReserveTypeIds");
                    if (objNode != null)
                    {
                        using (objConn = DbFactory.GetDbConnection(m_sDSN))
                        {
                            objConn.Open();
                            objConn.ExecuteNonQuery("DELETE from SYS_LOB_RESERVES where LINE_OF_BUS_CODE=" + sLobCode);
                        }

                        SaveSysLOBReserves(p_alSql, objNode, sLobCode);
                    }
                }

            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveReserveTypes.Error", m_iClientId), p_objEx);
            }
        }

        private void SaveSysClaimTypeReserves(ArrayList p_alSql, ref string sSQL, XmlNode objNode, string sClaimType, string sLobCode)
        {
            string[] arrIds;
            if (objNode != null && objNode.InnerText != null && !objNode.InnerText.Trim().Equals(""))
            {
                arrIds = objNode.InnerText.Trim().Split(' ');
                foreach (string sTemp in arrIds)
                {
                    if (!string.IsNullOrWhiteSpace(sTemp))
                    {
                        sSQL = "INSERT INTO SYS_CLM_TYPE_RES(reserve_type_code,LINE_OF_BUS_CODE,claim_type_code) VALUES('" + sTemp + "','" + sLobCode + "','" + sClaimType + "')";
                        p_alSql.Add(sSQL);
                    }
                }
            }
        }

        private void SaveSysLOBReserves(ArrayList p_alSql, XmlNode objNode, string sLobCode)
        {
            string sSQL;
            string[] arrIds;

            if (objNode.InnerText != null && !objNode.InnerText.Trim().Equals(""))
            {
                arrIds = objNode.InnerText.Trim().Split(' ');
                foreach (string sTemp in arrIds)
                {
                    if (!sTemp.Trim().Equals(""))
                    {
                        sSQL = "SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + sLobCode + "AND RESERVE_TYPE_CODE=" + sTemp;
                        using DbReader objRead = DbFactory.GetDbReader(m_sDSN, sSQL);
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

        private void SaveMedicalReserveTypes(ArrayList p_alSql, XmlDocument p_objDOC)
        {
            string sSQL;
            string[] arrIds;
            string sLobCode = string.Empty;

            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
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

                    if (objNode.InnerText != null && !objNode.InnerText.Trim().Equals(string.Empty))
                    {
                        arrIds = objNode.InnerText.Split(' ');
                        sSQL = CheckAndInsertReserveTypeCode(p_alSql, arrIds, sLobCode);
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveReserveTypes.Error", m_iClientId), p_objEx);
            }
        }

        private string CheckAndInsertReserveTypeCode(ArrayList p_alSql, string[] arrIds, string sLobCode)
        {
            string sSQL = string.Empty;
            Dictionary<string, object> sqlParamater = new Dictionary<string, object>();
            foreach (string sTemp in arrIds)
            {
                if (!sTemp.Trim().Equals(string.Empty))
                {
                    sqlParamater.Add("lobCode", sLobCode);
                    sqlParamater.Add("sTemp", sTemp);
                    sSQL = "SELECT reserve_type_code FROM SYS_LOB_MED_RESERVES WHERE LINE_OF_BUS_CODE= ~lobCode~ AND reserve_type_code=~sTemp~";
                    using DbReader objRead = DbFactory.ExecuteReader(m_sDSN, sSQL, sqlParamater);
                    sqlParamater.Clear();
                    if (!objRead.Read())
                    {
                        sSQL = "INSERT INTO SYS_LOB_MED_RESERVES(reserve_type_code,LINE_OF_BUS_CODE,UPDATED_BY_USER,DTTM_RCD_LAST_UPD) VALUES('"
                            + sTemp + "','" + sLobCode + "','" + m_sUserName + "'," + Conversion.ToDbDateTime(DateTime.Now) + ")";
                        p_alSql.Add(sSQL);
                    }
                }
            }

            return sSQL;
        }

        /// <summary>
        /// function to save Claim Type and Status used for Reserve WorkSheet
        /// </summary>
        /// <param name="p_alSql"></param>
        /// <param name="p_objDOC"></param>
        /// <returns></returns>
        private void SaveRSWClaimTypesAndStatus(ArrayList p_alSql, XmlDocument p_objDOC)
        {
            string sSQL;
            string[] arrRSW;
            XmlNode objNode;
            string sLobCode = string.Empty;
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && !string.IsNullOrEmpty(objNode.InnerText))
                {
                    sLobCode = objNode.InnerText;
                }

                objNode = p_objDOC.SelectSingleNode("//ReserveWorksheetClaimTypeIds");
                if (objNode != null)
                {
                    sSQL = "DELETE from SYS_LOB_RSW_CLAIM_TYPE where LINE_OF_BUS_CODE=" + sLobCode;
                    p_alSql.Add(sSQL);
                    if (!string.IsNullOrEmpty(objNode.InnerText) && !objNode.InnerText.Trim().Equals(string.Empty))
                    {
                        arrRSW = objNode.InnerText.Trim().Split(' ');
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

                objNode = p_objDOC.SelectSingleNode("//ReserveWorksheetClaimStatusIds");
                SaveRSWClaimStatus(p_alSql, objNode, sLobCode);
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveRSWClaimTypesAndStatus.Error", m_iClientId), p_objEx);
            }
        }

        private void SaveRSWClaimStatus(ArrayList p_alSql, XmlNode objNode, string sLobCode)
        {
            string sSQL;
            string[] arrRSW;
            if (objNode != null)
            {
                sSQL = "DELETE from SYS_LOB_RSW_CLAIM_STATUS where LINE_OF_BUS_CODE=" + sLobCode;
                p_alSql.Add(sSQL);
                if (objNode.InnerText != null && !objNode.InnerText.Trim().Equals(""))
                {
                    arrRSW = objNode.InnerText.Trim().Split(' ');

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

        /// <summary>
        /// Gets the Reserve type
        /// </summary>
        /// <param name="p_sLobCode">LOB code</param>
        /// <param name="p_sClaimCode">Claim code</param>
        /// <param name="bReserveByClaim">Reserve based to claim type or not</param>
        /// <returns>Xml containing the Reserve types</returns>
        public XmlDocument GetReserveType(string p_sLobCode, string p_sClaimCode, bool bReserveByClaim, ref string strCodeId)
        {
            XmlDocument objDOM;
            string sSQL;
            DbReader objReader;
            StringBuilder sbSQL;
            try
            {
                objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("Reserves");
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

                sbSQL = new StringBuilder();
                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "RESERVE_TYPE", this.LanguageCode, localConfig);
                using (objReader = DbFactory.GetDbReader(m_sDSN, sbSQL.ToString()))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = objDOM.CreateElement("Reserve");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue(0)));
                        objElemTemp.InnerText = objReader.GetString(1) + " " + objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                        strCodeId = string.Join(Conversion.ConvertObjToStr(objReader.GetValue(0)), " ", strCodeId);
                    }
                }

                return objDOM;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Gets the Reserve type
        /// </summary>
        /// <param name="p_sLobCode">LOB code</param>
        /// <returns>Xml containing the Reserve types</returns>
        public void GetMedicalReserveType(string p_sLobCode, ref string strCodeId)
        {
            StringBuilder sbSQL;
            try
            {
                sbSQL = new StringBuilder();
                string sSQL = "SELECT SYS_LOB_MED_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_MED_RESERVES, CODES_TEXT, CODES " +
                    "WHERE SYS_LOB_MED_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND " +
                    "CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES_TEXT.LANGUAGE_CODE = 1033  AND CODES.DELETED_FLAG <> -1 AND SYS_LOB_MED_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode +
                    " ORDER BY CODES_TEXT.CODE_DESC";

                sbSQL = CommonFunctions.PrepareMultilingualQuery(sSQL, "RESERVE_TYPE", this.LanguageCode, this.localConfig);
                using DbReader objReader = DbFactory.GetDbReader(this.m_sDSN, sbSQL.ToString());
                while (objReader.Read())
                {
                    strCodeId = string.Join(Conversion.ConvertObjToStr(objReader.GetValue(0)), " ", strCodeId);
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", this.m_iClientId), p_objEx);
            }
        }

        public void GetReserveTypeForDedTab(string p_sLobCode, ref string strCodeId)
        {
            int iCodeId = 0;
            try
            {
                using (LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                    iCodeId = Convert.ToInt32(objCache.GetCodeId("R", "MASTER_RESERVE"));

                StringBuilder SQL = new StringBuilder();
                SQL.Append("SELECT SYS_LOB_RESERVES.RESERVE_TYPE_CODE,CODES_TEXT.SHORT_CODE, CODES_TEXT.CODE_DESC FROM SYS_LOB_RESERVES, CODES_TEXT, CODES ");
                SQL.Append(" WHERE SYS_LOB_RESERVES.RESERVE_TYPE_CODE = CODES_TEXT.CODE_ID AND CODES_TEXT.LANGUAGE_CODE = 1033 AND");
                SQL.Append(" CODES_TEXT.CODE_ID = CODES.CODE_ID  AND CODES.DELETED_FLAG <> -1 AND CODES.RELATED_CODE_ID <> " + iCodeId + " AND SYS_LOB_RESERVES.LINE_OF_BUS_CODE = " + p_sLobCode + "");
                SQL.Append(" AND RESERVE_TYPE_CODE NOT IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE = " + p_sLobCode + ") ");
                SQL.Append("  ORDER BY CODES_TEXT.CODE_DESC");
                SQL = CommonFunctions.PrepareMultilingualQuery(SQL.ToString(), "RESERVE_TYPE", this.LanguageCode, localConfig);

                using DbReader objReader = DbFactory.GetDbReader(m_sDSN, SQL.ToString());
                while (objReader.Read())
                {
                    strCodeId = string.Join(Conversion.ConvertObjToStr(objReader.GetValue(0)), " ", strCodeId);
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.GetReserveType.Error", m_iClientId), p_objEx);
            }
        }
        private void SaveAutoOptions(ArrayList p_alSql, XmlDocument p_objDOC, string p_sTableName, string p_sTagName)
        {
            XmlNode objNode;
            string[] arrIds;
            string sLobCode = string.Empty;
            try
            {
                objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }
                objNode = p_objDOC.SelectSingleNode(".//DupNoOfDays");
                string sSQL = "DELETE FROM " + p_sTableName + " WHERE LINE_OF_BUS_CODE=" + sLobCode;
                p_alSql.Add(sSQL);
                objNode = p_objDOC.SelectSingleNode("//" + p_sTagName);
                if (objNode != null && objNode.InnerText != null && !objNode.InnerText.Trim().Equals(""))
                {
                    arrIds = objNode.InnerText.Trim().Split(' ');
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
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveAutoOptions.Error", m_iClientId), p_objEx);
            }
        }

        private void SaveCollOptions(ArrayList p_alSql, XmlDocument p_objDOC, string p_sTableName, string p_sTagName)
        {
            string[] arrIds;
            string sLobCode = string.Empty;
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode(".//SelectedLineOfBusiness");
                if (objNode != null && objNode.InnerText != null)
                {
                    sLobCode = objNode.InnerText;
                }

                string sSQL = "DELETE FROM " + p_sTableName + " WHERE LINE_OF_BUS_CODE=" + sLobCode;
                p_alSql.Add(sSQL);
                objNode = p_objDOC.SelectSingleNode("//" + p_sTagName);
                if (objNode != null && objNode.InnerText != null && !objNode.InnerText.Trim().Equals(""))
                {
                    arrIds = objNode.InnerText.Trim().Split(' ');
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
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.SaveAutoOptions.Error", m_iClientId), p_objEx);
            }
        }

        /// <summary>
        /// Purpose - This function checks the Enhanced Policy Flags in SYS_PARMS_LOB table
        /// </summary>
        private bool IsActCodeRequired()
        {
            bool bIsActCodeReqd;
            try
            {
                string sSQL = "SELECT COUNT(USE_ENH_POL_FLAG) FROM SYS_PARMS_LOB WHERE USE_ENH_POL_FLAG = -1 AND LINE_OF_BUS_CODE <> 844";
                bIsActCodeReqd = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sDSN, sSQL), m_iClientId) > 0;
                return bIsActCodeReqd;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LOCParms.ActivationCodeRequired.Error", m_iClientId), p_objEx);
            }
        }
        public bool SaveDedReserveMapping(XmlDocument p_objInputXMLDoc)
        {
            string sSQL;
            DbConnection objCon;
            bool bIsAvailable;
            DbReader objReader;
            List<string> columnData = new List<string>();
            try
            {
                XmlElement objDedResXMLEle = (XmlElement)p_objInputXMLDoc.SelectSingleNode("//DeductibleReserveMapping/AddCode");
                string sRCodeId = objDedResXMLEle.GetElementsByTagName("RCode").Item(0).InnerText;
                string sDRCodeId = objDedResXMLEle.GetElementsByTagName("DRCode").Item(0).InnerText;
                string sRSTCodeId = objDedResXMLEle.GetElementsByTagName("RSTCode").Item(0).InnerText;
                string sTCodeId = objDedResXMLEle.GetElementsByTagName("Tcode").Item(0).InnerText;
                int iLOBcode = Conversion.ConvertObjToInt((objDedResXMLEle.GetElementsByTagName("LOBCode").Item(0).InnerText), m_iClientId);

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

                // Checking if Deductible reserve type is already used in making collection.
                if (columnData.Contains(sDRCodeId))
                {
                    throw new RMAppException(Globalization.GetString("RMUtilities.RecoveryReserveTypeAlreadyMapped.Error", m_iClientId), thisError);
                }
                else
                {
                    // Checking if Deductible reserve type already mapped, if yes throw error to select other option
                    sSQL = "SELECT COUNT(DED_RESERVE_TYPE_CODE) FROM DED_RESERVE_MAPPING WHERE LOB_CODE = " + iLOBcode + " AND DED_RESERVE_TYPE_CODE= " + sDRCodeId;
                    bIsAvailable = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sDSN, sSQL), m_iClientId) > 0;

                    if (bIsAvailable)
                    {
                        throw new RMAppException(Globalization.GetString("RMUtilities.DeductibleReserveAlreadyMapped.Error", m_iClientId), thisError);
                    }
                    else
                    {
                        sSQL = "INSERT INTO DED_RESERVE_MAPPING(ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE,LOB_CODE)" +
                                    "VALUES(" + Claims.Common.Utilities.GetNextUID(m_sDSN, "DED_RESERVE_MAPPING", m_iClientId) + ",'" + sRCodeId + "','" + sDRCodeId + "','" + sRSTCodeId + "','" + sTCodeId + "'," + iLOBcode + ")";
                    }

                    using (objCon = DbFactory.GetDbConnection(m_sDSN))
                    {
                        objCon.Open();
                        objCon.ExecuteNonQuery(sSQL);
                    }
                }

                return true;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("RMUtilities.SaveDedReserveMapping.Error", m_iClientId), p_objExp);
            }
        }

        public XmlDocument DeleteDedReserveMapping(XmlDocument p_objXmlDocument)
        {
            string sRowId = string.Empty;
            DbConnection objConn;
            string sSQL = string.Empty;
            DbConnection objConnLob;
            string sSQLLob = string.Empty;
            DbReader objReader;
            List<string> columnData = new List<string>();
            try
            {
                XmlElement objElm = (XmlElement)p_objXmlDocument.SelectSingleNode("//DeletedCode");
                XmlElement ObjLob = (XmlElement)p_objXmlDocument.SelectSingleNode("//LOBCode");
                string sLobId = ObjLob.InnerText;

                if (objElm != null)
                    sRowId = objElm.InnerText;
                RMAppException thisError = new RMAppException();
                StringBuilder SQL = new StringBuilder();
                SQL.Append(" SELECT DISTINCT RESERVE_TYPE_CODE FROM RESERVE_CURRENT");
                SQL.Append(" LEFT OUTER  JOIN FUNDS_TRANS_SPLIT FTS ON FTS.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID");
                SQL.Append(" LEFT OUTER  JOIN FUNDS ON FUNDS.TRANS_ID=FTS.TRANS_ID AND (FUNDS.VOID_FLAG != 0 OR  FUNDS.STOP_PAY_FLAG != 0)");//stp pay void IC changes
                SQL.Append(" WHERE RESERVE_TYPE_CODE IN (SELECT RESERVE_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE ROW_ID = " + sRowId + " AND LOB_CODE = " + sLobId + " )");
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
            XmlDocument objDOM;
            DbReader objReader;
            try
            {

                objDOM = new XmlDocument();
                XmlNode objElemParent = objDOM.CreateElement("ReserveMapping");
                objDOM.AppendChild(objElemParent);


                string sSQL = "SELECT ROW_ID,RESERVE_TYPE_CODE,DED_RESERVE_TYPE_CODE, RESERVE_SUB_TYPE_CODE, DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE LOB_CODE=" + LobCode;
                using (objReader = DbFactory.GetDbReader(m_sDSN, sSQL))
                {
                    while (objReader.Read())
                    {
                        XmlElement objElemTemp = objDOM.CreateElement("MappedCodes");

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
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("PolicyCodeMapping.Get.Error", m_iClientId), p_objEx);
            }
        }

        public XmlDocument GetDedReserveType(XmlDocument p_objXmlDocument)
        {
            XmlDocument objDOM;
            StringBuilder sSQL;
            DbReader objReader;
            string p_iLOBCode = string.Empty;
            int iCodeId = 0;

            try
            {
                using (LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
                    iCodeId = Convert.ToInt32(objCache.GetCodeId("R", "MASTER_RESERVE"));

                XmlNode objNode = p_objXmlDocument.SelectSingleNode(".//LOB");
                if (objNode != null && objNode.InnerText != null)
                {
                    p_iLOBCode = objNode.InnerText;
                }
                objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("Reserves");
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
                        XmlElement objElemTemp = objDOM.CreateElement("Types");
                        objElemTemp.SetAttribute("value", Conversion.ConvertObjToStr(objReader.GetValue("RESERVE_TYPE_CODE")));
                        objElemTemp.InnerText = objReader.GetString(2);
                        objDOM.FirstChild.AppendChild(objElemTemp);
                    }
                }

                return objDOM;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("GetDedReserveType.Get.Error", m_iClientId), p_objEx);
            }
        }

        private string GetCodeInfo(string sCodeId)
        {
            string sShortCode = string.Empty;
            string sCodeDesc = string.Empty;
            using (LocalCache objCache = new LocalCache(m_sDSN, m_iClientId, localConfig, connectionStrings))
            {
                objCache.GetCodeInfo(Conversion.CastToType<int>(sCodeId, out bool success), ref sShortCode, ref sCodeDesc);
            }

            return $"{sShortCode} {sCodeDesc}";
        }
    }
}