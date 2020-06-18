using System;
using System.Text;
using System.Xml;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Model;
using Claims.Common.Financials;
using Claims.Settings;
using Claims.Common;
using Claims.Db;


namespace Claims.Application.CodeList.CodesManager
{
    public class CodesListManager : ICodesListManager
    {
        private IConfiguration configuration;
        private ConnectionStrings connectionStrings;
        Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
        private Helper helper { get => new Helper(this.m_sConnectionString, this.m_iClientId); }

        /// <summary>
        /// Overloaded constructor, which sets the connection string.
        /// </summary>
        /// <param name="p_sConnectionstring">Database connection string</param>        
        public CodesListManager(string p_sConnectionString, int p_iClientId)
        {
            m_sConnectionString = p_sConnectionString;
            m_iClientId = p_iClientId;
            MAX_CODES_PER_PAGE = GetMaxRecordsonPage();
            m_bIsOracle = DbFactory.IsOracleDatabase(m_sConnectionString);
        }

        public CodesListManager()
        {
            // default constructor is needed to inject dependency
        }
        public CodesListManager(int p_iClientId, UserLogin oLogin, IConfiguration _configuration, ConnectionStrings connStrings)
        {
            connectionStrings = connStrings;
            m_sConnectionString = oLogin.objRiskmasterDatabase.ConnectionString;
            m_iClientId = p_iClientId;
            m_userLogin = oLogin;
            MAX_CODES_PER_PAGE = GetMaxRecordsonPage();
            m_bIsOracle = DbFactory.IsOracleDatabase(m_sConnectionString);
            configuration = _configuration;
        }

        /// <summary>
        /// Max no of Codes displayed on one page. Used for Paging on the screen
        /// </summary>
        public int MAX_CODES_PER_PAGE = 1;
        protected UserLogin m_userLogin;
        private string m_sConnectionString = string.Empty;
        private int m_iClientId = 0;
        public int DedTransType = 0;
        public bool DedTransTrue = false;
        private bool m_bIsSecurityDatabase = false;
        private bool m_bIsOracle = false;
        private bool m_bIsOrgSec = false;
        private int m_userid = 0;
        private int iPolSystemId = 0;
        private bool m_bIsMobileAdjuster = false;
        private string m_sLanguageCode = string.Empty;
        private string m_DBId = "";
        private bool m_CodesTable = false;
        private string eventDate = string.Empty;
        private const int Stop_Pay_Approval = 9706;
        private const int Stop_Pay_Initiation = 9705;
        private bool allCodes = false;

        public bool CodesTable
        {
            get
            {
                return m_CodesTable;
            }
            set
            {
                m_CodesTable = value;
            }
        }
        public string DBID
        {
            get
            {
                return m_DBId;
            }
            set
            {
                m_DBId = value;
            }
        }
        public string LanguageCode
        {
            get
            {
                return m_sLanguageCode;
            }
            set
            {
                m_sLanguageCode = value;
            }
        }
        public bool OrgSec
        {
            get
            {
                return m_bIsOrgSec;
            }
            set
            {
                m_bIsOrgSec = value;
            }
        }
        public int userid
        {
            get
            {
                return m_userid;
            }
            set
            {
                m_userid = value;
            }
        }
        public bool bIsMobileAdjuster
        {
            get
            {
                return m_bIsMobileAdjuster;
            }
            set
            {
                m_bIsMobileAdjuster = value;
            }
        }
        public bool AllCodes
        {
            get
            {
                return allCodes;
            }
            set
            {
                allCodes = value;
                if (allCodes)
                {
                    MAX_CODES_PER_PAGE = int.MaxValue;
                }
            }
        }

        private string useMultiLingual = string.Empty;

        /// <summary>
        /// Gets the codes list for the entity according to page number.
        /// </summary>
        /// <param name="p_lDeptEId">Department Id</param>
        /// <param name="p_sTableName">Table Name for the Codes</param>
        /// <param name="p_sLOB">Line Of Business</param>
        /// <param name="p_sTypeLimits">Limits for Claim_Types or Event_Types</param>
        /// <param name="p_sFormName">FormName on which the code is required</param>
        /// <param name="p_sTriggerDate">Date for filtering</param>
        /// <param name="p_sSessionDsnId">DSN Id stored in the session</param>
        /// <param name="p_sSessionLOB">LOB stored in the session</param>
        /// <param name="p_sSessionClaimId">Claim Id stored in the session</param>
        /// <param name="p_lRecordCount">Record Count</param>
        /// <param name="p_lPageNumber">Current Page Number</param>
        /// <param name="p_sInsuredEid">Insured ID</param>
        /// <returns>XML Document containing the codes list</returns>
        public CodeListType GetCodes(CodeTypeRequest p_objRequest, string p_sTableName, string p_sSessionDsnId, long p_lPageNumber,
                                     int iLangCode, bool bShowCodesInMultiplePages = true, string sysTableName = null)

        {
            if (!string.IsNullOrEmpty(p_objRequest.ClaimId) && Conversion.ConvertStrToInteger(p_objRequest.ClaimId) > 0)
                p_objRequest = helper.GetDetailsByID<CodeTypeRequest>(p_objRequest, p_objRequest.ClaimId);

            long p_lDeptEId = Conversion.ConvertStrToLong(p_objRequest.DeptEId);
            long p_lRecordCount = Conversion.ConvertStrToLong(p_objRequest.RecordCount);
            p_objRequest.SessionClaimId = p_objRequest.ClaimId;
            int iMonthNow = 0;
            int iDay = 0;
            int iLOB;
            string sToday = string.Empty;
            long lFacEId = 0;
            long lLocEId = 0;
            long lDivEId = 0;
            long lRegEId = 0;
            long lOprEId = 0;
            long lComEId = 0;
            long lCliEId = 0;
            long lClaimantEid = 0;
            StringBuilder sSQL = null;
            string sLOBSQL = string.Empty;
            string sLimitsSQL = string.Empty;
            string sAdjDTTFilter = string.Empty;
            string[] sarrSplit;
            string[] sarrSplit1;
            string[] sarrFilter;
            XmlDocument objXmlDocument = null;
            CodeListType objCodeList = null;
            ColLobSettings objColLobSettings = null;
            int sessionClaimId = 0;
            bool bSuccess = false;
            lClaimantEid = Conversion.CastToType<int>(p_objRequest.ClaimantEid, out bSuccess);
            sessionClaimId = Conversion.CastToType<int>(p_objRequest.SessionClaimId, out bSuccess);
            string sInsParentEid = string.Empty;
            long lPolCvgRoWId = 0;
            bool bConverted = false;
            bool bIsFirstFinal = false;
            
            SysSettings sysSettings = null;
            LocalCache objCache = null; 
            DbConnection objConn = null;
            bool success;
            FinancialData objFinancialData = null;
            string sLookupTemp = string.Empty;
            string escapeSequence = string.Empty;
            bool bOracleCaseInSensitive = false;
            string sLookupDesc = string.Empty;
            sqlParameters.Add("p_sLOB", p_objRequest.LOB);
            sqlParameters.Add("p_sJurisdiction", p_objRequest.Jurisdiction);
            if (string.IsNullOrEmpty(p_objRequest.Index))
                p_objRequest.Index = " ";
            sqlParameters.Add("p_sIndex", p_objRequest.Index);
            sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
            try
            {

                sysSettings = new SysSettings(m_sConnectionString, m_iClientId, this.configuration, this.connectionStrings);
                bOracleCaseInSensitive = m_bIsOracle & ((sysSettings.OracleCaseIns == 1 || sysSettings.OracleCaseIns == -1) ? true : false);
                m_sLanguageCode = helper.GetNLSCode(int.Parse(m_DBId), m_userid, configuration).ToString();
                string conStr = configuration.GetValue<string>("CacheTestDB");
                int clientId = configuration.GetValue<int>("ClientId");
                objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                    p_objRequest.LookupString = Helper.GetLookupString(p_objRequest.LookupString, sysSettings, out sLookupTemp, out escapeSequence, out sLookupDesc);
                if (string.IsNullOrEmpty(p_objRequest.FormName))
                    p_objRequest.FormName = " ";
                if (p_lPageNumber == 0)
                    p_lPageNumber = 1;

                iMonthNow = DateTime.Now.Month;
                iDay = DateTime.Now.Day;

                sToday = DateTime.Now.Year.ToString();
                objColLobSettings = new ColLobSettings(m_sConnectionString, m_iClientId);
                iLOB = Conversion.ConvertStrToInteger(p_objRequest.SessionLOB);
                objFinancialData = new FinancialData(m_iClientId, m_sConnectionString);
                objFinancialData.GetFinancialKeyForClaim(sessionClaimId, Conversion.ConvertStrToBool(sysSettings.FilterfinancialkeywithPolicyLOB.ToString()));
                p_objRequest.PolicyDate = helper.GetPolicyDate(p_objRequest.SessionClaimId, sysSettings, p_objRequest.LOB,
                                                               configuration, connectionStrings);
                if (string.IsNullOrEmpty(p_objRequest.sPayCol))
                    p_objRequest.sPayCol = " ";
                if (string.IsNullOrEmpty(p_objRequest.SessionLOB))
                    p_objRequest.SessionLOB = "0"; 

                if (iMonthNow < 10)
                    sToday = sToday + "0" + iMonthNow.ToString();
                else
                    sToday = sToday + iMonthNow.ToString();

                if (iDay < 10)
                    sToday = sToday + "0" + iDay.ToString();
                else
                    sToday = sToday + iDay.ToString();

                if (p_lDeptEId == 0 && p_objRequest.EventId != "" && p_objRequest.EventId != "0")
                {
                    int iEventId = Conversion.ConvertStrToInteger(p_objRequest.EventId);
                    Dictionary<string, object> sqlParam = new Dictionary<string, object>();
                    sqlParam.Add("p_EventId", iEventId);
                    using (DbReader objRdr = DbFactory.ExecuteReader(m_sConnectionString,
                                  "SELECT DEPT_EID FROM EVENT WHERE EVENT_ID =~p_EventId~", sqlParam))
                    {
                        if (objRdr != null && objRdr.Read())
                        {
                            long lDeptEId = Conversion.ConvertObjToInt64(objRdr["DEPT_EID"], m_iClientId);
                            if (lDeptEId > 0)
                                p_lDeptEId = lDeptEId;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(p_objRequest.TransId))
                {
                    Dictionary<string, object> sqlParam = new Dictionary<string, object>();
                    sqlParam.Add("p_TransId", p_objRequest.TransId);
                    using (DbReader objRdr = DbFactory.ExecuteReader(m_sConnectionString, "SELECT RESERVE_CURRENT.CLAIMANT_EID FROM FUNDS_TRANS_SPLIT,RESERVE_CURRENT WHERE TRANS_ID =~p_TransId~ AND FUNDS_TRANS_SPLIT.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID ", sqlParam))
                    {
                        if (objRdr != null && objRdr.Read())
                        {
                            lClaimantEid = Conversion.ConvertObjToInt64(objRdr["CLAIMANT_EID"], m_iClientId);
                        }
                    }
                }

                if (p_lDeptEId > 0)
                    helper.GetOrgEid(p_lDeptEId, ref lFacEId, ref lLocEId, ref lDivEId,
                                     ref lRegEId, ref lOprEId, ref lComEId, ref lCliEId);

                if (p_sTableName.Equals(string.Empty))
                    return null;

                sSQL = new StringBuilder();
                string tmpTableName = string.Empty;
                sInsParentEid = helper.GetParentEid(p_objRequest.InsuredEid);
                if ((p_sTableName.Length > 8) && (p_sTableName.ToLower().Substring(0, 9).Equals("glossary_")))
                {
                    tmpTableName = p_sTableName.ToLower();
                    p_sTableName = "tempglossary_";
                }
                switch (p_sTableName.ToLower())
                {
                    #region states
                    case "states":
                        if (bOracleCaseInSensitive)
                        {

                            if (string.IsNullOrEmpty(p_objRequest.CountryID))
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~");
                                }
                                else
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND ((UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~) OR (UPPER(STATE_NAME) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                                }
                            }
                            else
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE UPPER(COUNTRY_ID) = '" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~");
                                }
                                else
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE UPPER(COUNTRY_ID) = '" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                    sSQL.Append(" AND ((UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~) OR (UPPER(STATE_NAME) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");

                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(p_objRequest.CountryID))
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~");
                                }
                                else
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL) ");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND ((STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~ ) OR (STATE_NAME like '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                                }
                            }
                            else
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES  WHERE  COUNTRY_ID ='" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~");

                                }
                                else
                                {
                                    sSQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES  WHERE  COUNTRY_ID ='" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                        sSQL.Append(" AND ((STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~ ) OR (STATE_NAME like '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                        {
                            sSQL.Append(" AND " + p_objRequest.Filter);
                        }
                        sSQL.Append(" ORDER BY STATES.STATE_ID ");
                        break;
                    #endregion state

                    #region coverage_group
                    case "coverage_group":
                        string sDateOfPolicy = string.Empty;
                        int iLangcode = 0;
                        iLangcode = Conversion.ConvertStrToInteger(RMConfigurationManager.GetAppSetting(this.configuration, "RMABaseLangCodeWithCulture").ToString().Split('|')[0]);
                        if (sessionClaimId > 0 && !(string.IsNullOrEmpty(p_objRequest.SessionClaimId) || string.Compare(p_objRequest.SessionClaimId.Trim(), "undefined", true) == 0))
                            if (!(string.Compare(p_objRequest.PolicyId, "0") == 0) && !(string.IsNullOrEmpty(p_objRequest.PolicyId)))
                                sDateOfPolicy = DbFactory.ExecuteAsType<string>(m_sConnectionString, string.Format("SELECT EFFECTIVE_DATE FROM POLICY WHERE POLICY_ID = {0}", p_objRequest.PolicyId));
                        sSQL.Length = 0;
                        sSQL.Append(@" SELECT CG.COVERAGE_GROUP_ID, CG.COV_GROUP, CGT.GROUP_DESCRIPTION");
                        sSQL.AppendFormat(" FROM COVERAGE_GROUP CG INNER JOIN COVERAGE_GROUP_TEXT CGT ON CG.COVERAGE_GROUP_ID = CGT.COVERAGE_GROUP_ID WHERE CGT.LANGUAGE_CODE = {0} AND CG.DELETED_FLAG !=-1 AND CG.COVERAGE_GROUP_ID > 0 ", iLangcode);

                        if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                            sSQL.Append(" AND UPPER(CG.COV_GROUP) LIKE UPPER('" + p_objRequest.LookupString + "'" + escapeSequence + ") AND UPPER(CG.COV_GROUP) >= UPPER(~p_sIndex~)");

                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                            sSQL.Append(" AND " + p_objRequest.Filter);
                        sSQL.Append(" AND ((CG.TRIGGER_DATE_FIELD IS NULL) ");
                        sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                        sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CG.EFF_START_DATE<='" + sToday + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                        sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + sToday + "') ");
                        sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CG.EFF_START_DATE<='" + sToday + "' AND CG.EFF_END_DATE>='" + sToday + "') ");

                        if (!string.IsNullOrEmpty(p_objRequest.EventDate))
                        {
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CG.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CG.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CG.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                        }
                        if (!string.IsNullOrEmpty(p_objRequest.ClaimDate))
                        {
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CG.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CG.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CG.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                        }
                        if (!string.IsNullOrEmpty(sDateOfPolicy))
                        {
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CG.EFF_START_DATE<='" + sDateOfPolicy + "' AND (CG.EFF_END_DATE IS NULL OR CG.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CG.EFF_START_DATE IS NULL OR CG.EFF_START_DATE='') AND CG.EFF_END_DATE>='" + sDateOfPolicy + "') ");
                            sSQL.Append(" OR (CG.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CG.EFF_START_DATE<='" + sDateOfPolicy + "' AND CG.EFF_END_DATE>='" + sDateOfPolicy + "') ");
                        }

                        sSQL.Append(") ORDER BY CG.COV_GROUP");
                        break;
                    #endregion coverage_group

                    #region cust_rate
                    case "cust_rate":
                        sSQL.Append(@" SELECT RATE_TABLE_ID, EFFECTIVE_DATE, EXPIRATION_DATE, TABLE_NAME FROM CUST_RATE
								WHERE CUST_RATE.CUSTOMER_EID = " + p_objRequest.LOB);
                        break;
                    #endregion cust_rate

                    #region claimEvent
                    case "event_type":
                    case "claim_type":
                        this.CodesTable = true;
                        if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                        {
                            sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
                        }
                        else
                            sLOBSQL = string.Empty;

                        if (p_objRequest.TypeLimits.Trim().Length > 0)
                        {
                            sarrSplit = p_objRequest.TypeLimits.Split('|');
                            for (int i = 0; i < sarrSplit.Length; i++)
                            {
                                sarrSplit1 = sarrSplit[i].Split(',');
                                if (Conversion.ConvertStrToBool(sarrSplit1[1]) == false)
                                    sLimitsSQL = sLimitsSQL + "," + sarrSplit1[0];
                            }
                            if (sLimitsSQL.Trim().Length > 0)
                                sLimitsSQL = " AND CODES.CODE_ID NOT IN (" + sLimitsSQL.Substring(2) + ") ";
                        }
                        else
                            sLimitsSQL = string.Empty;


                        sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, C2.SHORT_CODE");
                        sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                        sSQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME='" + p_sTableName.ToUpper() + "'");
                        sSQL.Append(" AND GLOSSARY.TABLE_ID=CODES.TABLE_ID");
                        sSQL.Append(" AND CODES.CODE_ID=CODES_TEXT.CODE_ID");
                        sSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE=1033");
                        if (p_objRequest.IsIncident)
                        {
                            sSQL.Append(Helper.DatafieldString());
                        }
                        if (!(p_sTableName.ToLower().Equals("event_type") && p_objRequest.FormName.ToLower().Equals("userprivileges")))
                            sSQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL)");
                        sSQL.Append(sLOBSQL);
                        sSQL.Append(sLimitsSQL);

                        if (p_lDeptEId > 0)
                        {
                            sSQL.Append("	AND (CODES.ORG_GROUP_EID=" + p_lDeptEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lFacEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lLocEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lDivEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lRegEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lOprEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lComEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lCliEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID IS NULL ");
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=0) ");
                        }
                        else
                        {
                            if (p_objRequest.Title != "Search" && p_objRequest.FormName != "TableField" && p_objRequest.FormName != "search" && !p_objRequest.FormName.ToLower().Equals("userprivileges"))
                            {
                                sSQL.Append("	AND (CODES.ORG_GROUP_EID IS NULL ");
                                sSQL.Append("	OR CODES.ORG_GROUP_EID=0) ");
                            }
                        }
                        if (!(p_sTableName.ToLower().Equals("event_type") && p_objRequest.FormName.ToLower().Equals("userprivileges")))
                            Helper.EvaluateTriggerDates(sSQL, p_objRequest, sToday, p_objRequest.SessionClaimId);

                        if (p_objRequest.Filter != "")
                            sSQL.Append(" AND " + p_objRequest.Filter);
                        if (!string.IsNullOrEmpty(p_objRequest.PolicyLOB) && (Conversion.ConvertStrToInteger(p_objRequest.PolicyLOB) > 0) && string.Equals(p_sTableName, "CLAIM_TYPE", StringComparison.InvariantCultureIgnoreCase) && (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimva", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimdi", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimpc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
                        {
                            objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                            sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 = " + p_objRequest.PolicyLOB + " AND REL_TYPE_CODE = " + objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG =0)");
                        }
                        sSQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                    #endregion claimEvent

                    case "account":
                        sSQL.Append(" SELECT ACCOUNT_ID, ACCOUNT_NUMBER, ACCOUNT_NAME, NULL ");
                        sSQL.Append(" FROM ACCOUNT");
                        sSQL.Append(" ORDER BY ACCOUNT_ID ");
                        break;

                    #region claim
                    case "claim":
                        sSQL.Append(" SELECT CLAIM_ID, CLAIM_NUMBER, NULL , NULL ");
                        sSQL.Append(" FROM CLAIM");
                        sSQL.Append(" ORDER BY CLAIM_ID ");

                        if (bOracleCaseInSensitive)
                        {
                            sSQL.Append("SELECT CLAIM_ID, CLAIM_NUMBER,  NULL , NULL FROM CLAIM ");
                            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                sSQL.Append(" WHERE UPPER(CLAIM_NUMBER) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(CLAIM_NUMBER) >= ~p_sIndexupper~ ");
                        }
                        else
                        {
                            sSQL.Append("SELECT CLAIM_ID, CLAIM_NUMBER,  NULL , NULL FROM CLAIM ");
                            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                                sSQL.Append(" WHERE CLAIM_NUMBER LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND CLAIM_NUMBER >= ~p_sIndex~ ");
                        }
                        sSQL.Append(" ORDER BY CLAIM_ID ");
                        break;
                    #endregion claim

                    #region rm_sys_users
                    case "rm_sys_users":
                        m_bIsSecurityDatabase = true;
                        sSQL.Append(" SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME");
                        sSQL.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID");
                        sSQL.Append(" AND USER_DETAILS_TABLE.DSNID = " + p_sSessionDsnId);
                        if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                        {
                            if (bOracleCaseInSensitive)
                            {
                                sSQL.Append(" AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString.Replace("%", "*") + "'" + escapeSequence + ")");
                            }
                            else
                            {
                                sSQL.Append(" AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString.Replace("%", "*") + "'" + escapeSequence + ")");
                                sSQL.Append(" AND USER_DETAILS_TABLE.LOGIN_NAME >= ~p_sIndex~");
                            }
                        }

                        sSQL.Append(" ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME");
                        break;
                    #endregion rm_sys_users

                    case "user_groups":
                        sSQL.Append(" SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS ");
                        sSQL.Append(" ORDER BY GROUP_ID ");
                        break;

                    #region trans_type
                    case "trans_types":
                        if (!string.IsNullOrEmpty(p_objRequest.TransId) && Conversion.ConvertStrToInteger(p_objRequest.TransId) > 0)
                             helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
                        bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out bConverted);
                        this.CodesTable = true;
                        sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                        sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                        sSQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");
                        if (p_objRequest.IsIncident)
                        {
                            sSQL.Append(Helper.DatafieldString());
                        }
                        if ((!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter == "Split_Trans_Type")
                        {
                            if (iLOB > 0)
                            {
                                if (objColLobSettings[iLOB].PreventCollectionAllReserve == -1)
                                {
                                    sSQL.Append(" AND C2.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')) ");
                                }
                                else if (objColLobSettings[iLOB].PreventCollectionPerReserve == -1)
                                {
                                    sSQL.Append(" AND C2.CODE_ID NOT IN (SELECT RES_TYPE_CODE FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE = " + p_objRequest.SessionLOB + ")");
                                }
                            }
                            p_objRequest.Filter = "";
                        }

                        if (p_objRequest.SessionLOB.Equals(string.Empty) || p_objRequest.SessionLOB.Equals("0"))
                            sSQL.Append(" ");
                        else
                        {
                            string sTableID = string.Empty;
                            string sPolSql = string.Empty;
                            string sClaimChkSql = string.Empty;
                            string sGetReserveExternalSql = string.Empty;
                            string sPolicySystemCode = string.Empty;
                            int iIncludeClaimType = Int32.MinValue;

                            if (objCache == null)
                                objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                            sTableID = objCache.GetTableId("RESERVE_TYPE").ToString();

                            if (!string.IsNullOrEmpty(p_objRequest.PolicyId))
                            {
                                sPolSql = "SELECT POLICY.POLICY_SYSTEM_ID, POLICY_X_WEB.POLICY_SYSTEM_CODE FROM POLICY, POLICY_X_WEB";
                                sPolSql = sPolSql + " WHERE POLICY_ID=" + p_objRequest.PolicyId + " AND POLICY_X_WEB.POLICY_SYSTEM_ID=POLICY.POLICY_SYSTEM_ID";
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();

                                    using (DbReader objRdr = objConn.ExecuteReader(sPolSql))
                                    {
                                        if (objRdr != null && objRdr.Read())
                                        {
                                            iPolSystemId = Conversion.ConvertObjToInt(objRdr["POLICY_SYSTEM_ID"], m_iClientId);
                                            sPolicySystemCode = Conversion.ConvertObjToStr(objRdr["POLICY_SYSTEM_CODE"]);
                                            //objRdr.Close();
                                        }
                                    }

                                    if (iPolSystemId > 0)
                                    {
                                        sClaimChkSql = "SELECT INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES WHERE RMX_TABLE_ID = " + sTableID + " AND POLICY_SYSTEM_TYPE_ID = " + sPolicySystemCode.Trim();
                                        iIncludeClaimType = objConn.ExecuteInt(sClaimChkSql);
                                    }
                                }
                            }
                            objColLobSettings = new ColLobSettings(m_sConnectionString, m_iClientId);
                            iLOB = Conversion.ConvertStrToInteger(p_objRequest.SessionLOB);
                            if (objColLobSettings[iLOB].ResByClmType == true && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                            {

                                int iClaimTypeCode = 0;
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();
                                    iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                                }
                                if (!iClaimTypeCode.Equals(default(int)))
                                {
                                    sSQL.AppendFormat(" AND C2.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE= {0} AND CLAIM_TYPE_CODE = {1})", p_objRequest.SessionLOB, iClaimTypeCode);
                                }

                            }
                            else
                            {
                                sSQL.Append(" AND C2.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.SessionLOB + ")");
                            }
                            if (objColLobSettings[iLOB].ResByClmType == false && iIncludeClaimType == 1 && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                            {
                                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnectionString,
                                 "SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId))
                                {
                                    if (objRdr.Read())
                                    {
                                        int iClaimTypeCode = 0;
                                        iClaimTypeCode = objRdr.GetInt("CLAIM_TYPE_CODE");
                                        sSQL.Append(" AND C2.CODE_ID IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + iPolSystemId.ToString() + " AND CLAIM_TYPE_CODE = " + iClaimTypeCode + " AND RMX_TABLE_ID = " + sTableID + ")");
                                    }
                                }
                            }

                            if (sysSettings.UseResFilter == false && bIsFirstFinal == false) //if carrier claim is on and first&final=false
                            {
                                if (p_objRequest.PolUnitRowId != string.Empty)
                                {
                                    sSQL.Append(" AND C2.CODE_ID IN (SELECT DISTINCT(RESERVE_TYPE_CODE) ");
                                    sSQL.Append(" FROM RESERVE_CURRENT ");
                                    sSQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                                    sSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID ");
                                    sSQL.Append(" WHERE POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId);
                                    sSQL.Append(" AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId);
                                    sSQL.Append(" AND POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE =" + p_objRequest.CovTypeCodeId);
                                    sSQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId);
                                    sSQL.Append(" AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
                                }
                            }
                        }
                        sSQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
                        sSQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                        sSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        sSQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");

                        if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                        {
                            if (sLookupTemp.Contains("\",\""))
                            {
                                sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + sLookupDesc + "')");

                                sSQL.Append(" OR (UPPER(CODES.SHORT_CODE) LIKE '" + sLookupDesc + "' AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                            }
                            else
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                    sSQL.Append(" AND UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + "");

                                else
                                    sSQL.Append(" AND (UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR UPPER(CODES_TEXT.CODE_DESC) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + ")");

                            }
                        }

                        if (p_objRequest.LOB.Trim() != "")
                        {
                            sSQL.Append(" AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ");
                        }

                        if (sysSettings.UseResFilter == false && bIsFirstFinal)
                        {
                            string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();
                                iPolSystemId = objConn.ExecuteInt(sPolSql);

                                string sSQLCovg = string.Empty;
                                if (iPolSystemId > 0)
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                    if (!string.IsNullOrEmpty(p_objRequest.CovgSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND CVG_SEQUENCE_NO = '" + p_objRequest.CovgSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.TransSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND TRANS_SEQ_NO = '" + p_objRequest.TransSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.CoverageKey))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND COVERAGE_KEY = '" + p_objRequest.CoverageKey + "'");
                                }
                                else
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                }

                                lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                            }
                            if (objFinancialData != null)
                            {
                                if (!objFinancialData.FinancialKey.ReserveSubTypeCode)
                                {
                                    sSQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT ");
                                    sSQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                                    sSQL.Append(" WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid);
                                    sSQL.Append("AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                                }
                            }
                        }
                        if (p_lDeptEId > 0)
                        {
                            sSQL.Append("	AND (CODES.ORG_GROUP_EID=" + p_lDeptEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lFacEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lLocEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lDivEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lRegEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lOprEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lComEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lCliEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID IS NULL ");
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=0) ");
                        }

                        Helper.EvaluateTriggerDates(sSQL, p_objRequest, sToday, p_objRequest.SessionClaimId);
                        if (sSQL.ToString().Substring(sSQL.Length - 2, 1) == ")")
                        {
                            sSQL.Remove(sSQL.Length - 2, 1);
                        }
                        if (sessionClaimId <= 0 || string.IsNullOrEmpty(p_objRequest.SessionClaimId) || p_objRequest.SessionClaimId.ToLower().Trim() == "undefined")
                        {
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT')");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM')");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE'))");
                        }
                        else
                        {
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "'))");

                        }
                        if (string.IsNullOrEmpty(p_objRequest.ParentCodeID) && !(string.IsNullOrEmpty(p_objRequest.RcRowId)))
                        {
                            p_objRequest.ParentCodeID = helper.GetResTypeCodeId(p_objRequest.RcRowId);
                        }

                        if ((p_objRequest.ParentCodeID != "") && (p_objRequest.ParentCodeID != null) && (p_objRequest.ParentCodeID != "0"))
                            sSQL.Append(" AND CODES.RELATED_CODE_ID= " + p_objRequest.ParentCodeID);
                        if (p_objRequest.Filter == "CODES.RELATED_CODE_ID IN(dedtranstype)")
                        {
                            DedTransType = Convert.ToInt32(DbFactory.ExecuteScalar(m_sConnectionString, "SELECT DISTINCT DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE DED_RESERVE_TYPE_CODE=" + p_objRequest.ParentCodeID));
                            DedTransTrue = true;
                        }
                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                        {
                            if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1)
                            {
                                int index = p_objRequest.Filter.LastIndexOf("IN");
                                string sTemp = p_objRequest.Filter.Substring(index + 2);
                                if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                                    p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                                sSQL.Append(" AND " + p_objRequest.Filter);
                            }
                            else if (p_objRequest.Filter == "ReserveTranstypeAml")
                            {
                                sSQL.Clear();
                                sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,CODES.SHORT_CODE ");
                                sSQL.Append(" FROM CODES,CODES_TEXT,GLOSSARY ");
                                sSQL.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID = GLOSSARY.TABLE_ID ");
                                sSQL.Append(" AND GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");
                                sSQL.Append(" AND CODES.DELETED_FLAG != -1 ");
                                sSQL.Append(" AND CODES.RELATED_CODE_ID=" + p_objRequest.ParentCodeID);
                            }
                            else
                                sSQL.Append(" AND " + p_objRequest.Filter);
                        }
                        sSQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                    #endregion trans_type

                    #region reserve_type
                    case "reserve_type":
                        bool bExcludeRecovery = false;
                        bool bOnlyRecovery = false;
                        if (!string.IsNullOrEmpty(p_objRequest.TransId) && Conversion.ConvertStrToInteger(p_objRequest.TransId) > 0)
                            helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
                        bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out bConverted);
                        if (((!string.IsNullOrEmpty(p_objRequest.Filter)) && (p_objRequest.Filter.Equals("LOBRSVMLTCD") || (p_objRequest.Filter.Equals("LOBINCRMLTCD")))) || (p_objRequest.sPayCol.Equals("payment") && bIsFirstFinal))
                        {
                            bExcludeRecovery = true;
                            p_objRequest.Filter = "";
                        }
                        if ((p_objRequest.sPayCol.Equals("collection") && bIsFirstFinal))
                        {
                            bOnlyRecovery = true;
                        }

                        this.CodesTable = true;
                        sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, REL_COD.SHORT_CODE RCODE ");
                        if (bExcludeRecovery || bOnlyRecovery)
                            sSQL.Append(" FROM CODES_TEXT,GLOSSARY, CODES CODES_MASTER_RES_TYPE, CODES ");
                        else
                            sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES ");

                        sSQL.Append(" LEFT OUTER JOIN CODES REL_COD ON CODES.RELATED_CODE_ID = REL_COD.CODE_ID ");
                        sSQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");
                        if (p_objRequest.IsIncident)
                        {
                            sSQL.Append(Helper.DatafieldString());
                        }
                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                        {
                            if ((p_objRequest.Filter.IndexOf("(") > -1 && p_objRequest.Filter.IndexOf(")") > -1))
                                p_objRequest.Filter = p_objRequest.Filter.Replace("(", "").Replace(")", "").Trim();
                        }
                        if (p_sTableName.ToUpper().Equals("RESERVE_TYPE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToUpper() == "RESERVE_TYPE_DED_FILTER")
                        {
                            sSQL.Append("AND CODES.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID  NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R'))");
                            p_objRequest.Filter = "";
                        }
                        else if (p_objRequest.FormName.ToUpper().Equals("LOBPARAMETERS") && p_sTableName.ToUpper().Equals("RESERVE_TYPE") && p_objRequest.FieldName == "lstMedicalReserveTypes_multicode")
                        {
                            sSQL.Append(string.Format("AND CODES.RELATED_CODE_ID = {0} ", objCache.GetCodeId("E", "MASTER_RESERVE")));
                        }
                        if ((!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter == "Split_Trans_Type")
                        {
                            if (iLOB > 0)
                            {
                                if (objColLobSettings[iLOB].PreventCollectionAllReserve == -1)
                                {
                                    //only recovery reserve types
                                    sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')) ");
                                }
                                else if (objColLobSettings[iLOB].PreventCollectionPerReserve == -1)
                                {
                                    sSQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.SessionLOB + ")");
                                    sSQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RES_TYPE_CODE FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE = " + p_objRequest.SessionLOB + ")");
                                }
                            }
                            p_objRequest.Filter = "";
                        }
                        if (p_objRequest.SessionLOB.Equals(string.Empty) || p_objRequest.SessionLOB.Equals("0"))
                            sSQL.Append(" ");
                        else
                        {
                            string sTableID = string.Empty;
                            string sPolSql = string.Empty;
                            string sClaimChkSql = string.Empty;
                            string sGetReserveExternalSql = string.Empty;
                            int iIncludeClaimType = Int32.MinValue;
                            string sPolicySystemCd = string.Empty;
                            if (Conversion.ConvertStrToInteger(p_objRequest.PolicyId) > 0)
                            {
                                if (objCache == null)
                                    objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                                sTableID = objCache.GetTableId("RESERVE_TYPE").ToString();

                                sPolSql = "SELECT POLICY.POLICY_SYSTEM_ID, POLICY_X_WEB.POLICY_SYSTEM_CODE FROM POLICY, POLICY_X_WEB";
                                sPolSql = sPolSql + " WHERE POLICY_ID=" + p_objRequest.PolicyId + " AND POLICY_X_WEB.POLICY_SYSTEM_ID=POLICY.POLICY_SYSTEM_ID";
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();
                                    using (DbReader objRdr = objConn.ExecuteReader(sPolSql))
                                    {
                                        if (objRdr.Read())
                                        {
                                            iPolSystemId = Conversion.ConvertObjToInt(objRdr["POLICY_SYSTEM_ID"], m_iClientId);
                                            sPolicySystemCd = Conversion.ConvertObjToStr(objRdr["POLICY_SYSTEM_CODE"]);
                                        }
                                    }

                                    //check if we have external policy, i.e. policy system id >0
                                    if (iPolSystemId > 0)
                                    {
                                        sClaimChkSql = "SELECT INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES WHERE RMX_TABLE_ID = " + sTableID + " AND POLICY_SYSTEM_TYPE_ID =" + sPolicySystemCd;
                                        iIncludeClaimType = objConn.ExecuteInt(sClaimChkSql);
                                    }
                                }
                            }

                            objColLobSettings = new ColLobSettings(m_sConnectionString, m_iClientId);
                            iLOB = Conversion.ConvertStrToInteger(p_objRequest.SessionLOB);

                            if (sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                            {
                                int iClaimTypeCode = 0;
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();
                                    iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                                }
                                sSQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE=" + p_objRequest.SessionLOB + " AND CLAIM_TYPE_CODE =" + iClaimTypeCode + ")");

                            }
                            else
                            {
                                sSQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.SessionLOB + ")");

                            }

                            if (iIncludeClaimType == 1 && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                            {

                                int iClaimTypeCode = 0;
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();
                                    iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                                }
                                sSQL.Append(" AND CODES.CODE_ID IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + iPolSystemId.ToString() + " AND CLAIM_TYPE_CODE = " + iClaimTypeCode + " AND RMX_TABLE_ID = " + sTableID + ")");
                            }
                            if (!(string.Compare(p_objRequest.PolicyId, "0") == 0) && !(string.IsNullOrEmpty(p_objRequest.PolicyId)))
                            {
                                if (bIsFirstFinal == false)
                                {
                                    sSQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(RESERVE_TYPE_CODE) ");
                                    sSQL.Append(" FROM RESERVE_CURRENT ");
                                    sSQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                                    sSQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID ");
                                    sSQL.Append(" WHERE POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId);
                                    sSQL.Append(" AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId);
                                    sSQL.Append(" AND POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE =" + p_objRequest.CovTypeCodeId);
                                    sSQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId);
                                    sSQL.Append(" AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
                                }
                            }
                        }

                        if (bIsFirstFinal)
                        {
                            string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();
                                iPolSystemId = objConn.ExecuteInt(sPolSql);
                                string sSQLCovg = string.Empty;
                                if (iPolSystemId > 0)
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                    if (!string.IsNullOrEmpty(p_objRequest.CovgSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND CVG_SEQUENCE_NO = '" + p_objRequest.CovgSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.TransSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND TRANS_SEQ_NO = '" + p_objRequest.TransSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.CoverageKey))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND COVERAGE_KEY = '" + p_objRequest.CoverageKey + "'");

                                }
                                else
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                }

                                lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                            }
                            if (objFinancialData != null)
                            {
                                if (!objFinancialData.FinancialKey.ReserveSubTypeCode)
                                {
                                    sSQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT ");
                                    sSQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                                    sSQL.Append(" WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid);
                                    sSQL.Append("AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                                }
                            }
                        }

                        sSQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
                        sSQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                        sSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        sSQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");

                        if (bExcludeRecovery)
                            sSQL.Append(" AND CODES.RELATED_CODE_ID = CODES_MASTER_RES_TYPE.CODE_ID AND CODES_MASTER_RES_TYPE.SHORT_CODE <> 'R' ");
                        else if (bOnlyRecovery)
                            sSQL.Append(" AND CODES.RELATED_CODE_ID = CODES_MASTER_RES_TYPE.CODE_ID AND CODES_MASTER_RES_TYPE.SHORT_CODE = 'R' ");

                        if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                        {
                            if (sLookupTemp.Contains("\",\""))
                            {
                                sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + sLookupDesc + "')");
                                sSQL.Append(" OR (UPPER(CODES.SHORT_CODE) LIKE '" + sLookupDesc + "' AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                            }
                            else
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                    sSQL.Append(" AND UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " ");
                                else
                                    sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + ") OR (UPPER(CODES_TEXT.CODE_DESC) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                            }
                        }

                        if (!string.IsNullOrEmpty(p_objRequest.Filter.Trim()) && (p_objRequest.Filter == "LOBSetUp_lstRsvColl"))
                        {
                            sSQL.Append(" AND CODES.RELATED_CODE_ID != (SELECT CODES.CODE_ID FROM CODES_TEXT INNER JOIN CODES ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES_TEXT.SHORT_CODE = 'R' AND CODES.TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'MASTER_RESERVE'))");
                            p_objRequest.Filter = "";
                        }
                        if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                        {
                            sSQL.Append(" AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ");
                        }
                        if (p_lDeptEId > 0)
                        {
                            sSQL.Append("	AND (CODES.ORG_GROUP_EID=" + p_lDeptEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lFacEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lLocEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lDivEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lRegEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lOprEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lComEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=" + lCliEId);
                            sSQL.Append("	OR CODES.ORG_GROUP_EID IS NULL ");
                            sSQL.Append("	OR CODES.ORG_GROUP_EID=0) ");
                        }

                        Helper.EvaluateTriggerDates(sSQL, p_objRequest, sToday, p_objRequest.SessionClaimId);
                        if (sSQL.ToString().Substring(sSQL.Length - 2, 1) == ")")
                        {
                            sSQL.Remove(sSQL.Length - 2, 1);
                        }
                        if (sessionClaimId <= 0 || string.IsNullOrEmpty(p_objRequest.SessionClaimId))
                        {
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT')");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM')");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE'))");
                        }
                        else
                        {
                            //Helper.GetClaimEventAndPolicyDate(p_objRequest.SessionClaimId, ref sDateOfClaim, ref sDateOfEvent, ref sDateOfPolicy, objConn, sysSettings, p_objRequest.LOB, m_sConnectionString, m_iClientId, this.configuration, this.connectionStrings);
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                            sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "'))");

                        }
                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                        {
                            if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1 && !(p_objRequest.Filter.ToUpper().IndexOf("LIKE") > -1))

                            {
                                int index = p_objRequest.Filter.LastIndexOf("IN");
                                string sTemp = p_objRequest.Filter.Substring(index + 2);
                                if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                                    p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                                sSQL.Append(" AND " + p_objRequest.Filter);
                            }
                            else
                                sSQL.Append(" AND " + p_objRequest.Filter);
                            if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                            {
                                sSQL.Append(" AND Codes.CODE_ID IN(select RESERVE_TYPE_CODE from Sys_lob_reserves where LINE_OF_BUS_CODE=~p_sLOB~) ");
                            }
                        }

                        sSQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                    #endregion reserve_type

                    #region reserve_sub_type
                    case "reserve_sub_type":
                        sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, REL_COD.SHORT_CODE RCODE ");
                        sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES ");
                        sSQL.Append(" LEFT OUTER JOIN CODES REL_COD ON CODES.RELATED_CODE_ID = REL_COD.CODE_ID ");
                        sSQL.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID = GLOSSARY.TABLE_ID ");
                        sSQL.Append(" AND GLOSSARY.SYSTEM_TABLE_NAME = 'RESERVE_SUB_TYPE' ");
                        sSQL.Append(" AND CODES.DELETED_FLAG != -1 ");
                        if (p_objRequest.IsIncident)
                        {
                            sSQL.Append(Helper.DatafieldString());
                        }
                        if (!string.IsNullOrEmpty(p_objRequest.Filter))
                        {
                            if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1)
                            {
                                int index = p_objRequest.Filter.LastIndexOf("IN");
                                string sTemp = p_objRequest.Filter.Substring(index + 2);
                                if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                                    p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                                sSQL.Append(" AND " + p_objRequest.Filter);
                            }
                            else if (p_objRequest.Filter == "ReserveSubTypeAml")
                            {
                                sSQL.Append(" AND CODES.RELATED_CODE_ID =" + p_objRequest.ParentCodeID);
                            }
                            else
                                sSQL.Append(" AND " + p_objRequest.Filter);
                        }

                        if (!string.IsNullOrEmpty(p_objRequest.ParentCodeID) && string.Equals(p_objRequest.FieldName, "ReserveSubTypeCodeXyb", StringComparison.InvariantCultureIgnoreCase) && string.Equals(p_objRequest.FormName, "generalsystemparameter", StringComparison.InvariantCultureIgnoreCase))
                        {
                            sSQL.Append(" AND CODES.RELATED_CODE_ID =" + p_objRequest.ParentCodeID);
                        }
                        break;
                    #endregion reserve_sub_type

                    #region glossary
                    case "tempglossary_":
                        p_sTableName = tmpTableName;
                        sSQL.Append(" SELECT GLOSSARY.TABLE_ID, GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME, NULL");
                        sSQL.Append(" FROM GLOSSARY, GLOSSARY_TEXT");
                        sSQL.Append(" WHERE GLOSSARY.TABLE_ID=GLOSSARY_TEXT.TABLE_ID");
                        sSQL.Append(" AND GLOSSARY.GLOSSARY_TYPE_CODE=" + p_sTableName.Substring(9));
                        break;
                    #endregion glossary

                    #region entity
                    case "entity":
                        if (bIsMobileAdjuster)
                        {
                            sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                            sSQL.Append("GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                        }
                        else
                        {
                            if (string.Compare(p_objRequest.FormName, "TableField", true) == 0 && sysTableName == "PI_SUPP")
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =7 ");
                                sSQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                            }
                            else
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE = 4 ");
                                sSQL.Append("OR GLOSSARY_TYPE_CODE = 5 OR GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                            }
                        }
                        break;
                    #endregion entity

                    #region orgh
                    case "orgh":
                        if (bIsMobileAdjuster)
                        {
                            sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                            sSQL.Append("GLOSSARY_TYPE_CODE =5 ORDER BY SYSTEM_TABLE_NAME");
                        }
                        else
                        {
                            if (string.Compare(p_objRequest.FormName, "TableField", true) == 0)
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =5 ");
                                sSQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                            }
                            else
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =5 ");
                                sSQL.Append("or GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                            }
                        }
                        break;
                    #endregion entity

                    #region customhierarchy
                    case "customhierarchy":
                        if (bIsMobileAdjuster)
                        {
                            sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                            sSQL.Append("GLOSSARY_TYPE_CODE =11 ORDER BY SYSTEM_TABLE_NAME");
                        }
                        else
                        {
                            if (string.Compare(p_objRequest.FormName, "TableField", true) == 0)
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =11 ");
                                sSQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                            }
                            else
                            {
                                sSQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =11 ");
                                sSQL.Append("or GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                            }
                        }
                        break;
                    #endregion customhierarchy

                    default:
                        if (!string.IsNullOrEmpty(p_objRequest.TransId) && Conversion.ConvertStrToInteger(p_objRequest.TransId) > 0)
                            helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
                        bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out bConverted);
                        this.CodesTable = true;
                        if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                        {
                            if (p_sTableName.ToLower().Equals("note_type_code"))
                            {
                                if (p_objRequest.FormName.ToLower().Equals("event"))
                                    sLOBSQL = "";
                                else
                                    sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
                            }
                            else
                            {
                                if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                                    sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
                                else
                                    sLOBSQL = string.Empty;
                            }
                        }

                        if (!string.IsNullOrEmpty(p_objRequest.PolicyId) && !string.Equals(p_objRequest.PolicyId, "0"))
                        {
                            string sSQLPolicy = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                            if (string.Compare(p_sTableName, "COVERAGE_TYPE", true) == 0)
                            {
                                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                                {
                                    objConn.Open();
                                    iPolSystemId = objConn.ExecuteInt(sSQLPolicy);
                                }
                                if ((iPolSystemId > 0) && string.Compare(p_sTableName, "COVERAGE_TYPE", true) == 0)
                                {
                                    sSQL.Append(" SELECT DISTINCT A.COVERAGE_TYPE_CODE CODE_ID,CODES.SHORT_CODE,");
                                    sSQL.Append(" COVERAGE_TEXT CODE_DESC, C2.SHORT_CODE,CVG_SEQUENCE_NO, TRANS_SEQ_NO, COVERAGE_KEY");
                                    sSQL.Append(" FROM ");
                                    sSQL.Append(" ( ");
                                    sSQL.Append(" SELECT C.POLCVG_ROW_ID, CODE_DESC, COVERAGE_TEXT, SHORT_CODE,C.COVERAGE_TYPE_CODE ,CVG_SEQUENCE_NO,B.CNT,TRANS_SEQ_NO, COVERAGE_KEY FROM ");
                                    sSQL.Append(" ( ");
                                    sSQL.Append(" SELECT COVERAGE_TYPE_CODE,COUNT(*) CNT FROM POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " GROUP BY COVERAGE_TYPE_CODE");
                                    sSQL.Append(" )B,");
                                    sSQL.Append(" (");
                                    sSQL.Append(" SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID, CODE_DESC, COVERAGE_TEXT, SHORT_CODE,COVERAGE_TYPE_CODE ,CVG_SEQUENCE_NO, TRANS_SEQ_NO, COVERAGE_KEY");
                                    sSQL.Append(" FROM POLICY_X_CVG_TYPE");
                                    if (!bIsFirstFinal)
                                    {
                                        sSQL.Append(" ,RESERVE_CURRENT,COVERAGE_X_LOSS");
                                    }
                                    sSQL.Append(" ,CODES_TEXT");
                                    sSQL.Append(" WHERE");
                                }
                                else
                                {
                                    sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                                    sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                                    sSQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
                                    if (p_objRequest.IsIncident)
                                    {
                                        sSQL.Append(Helper.DatafieldString());
                                    }
                                }
                            }
                            else
                            {
                                sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                                sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                                sSQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
                                if (p_objRequest.IsIncident)
                                {
                                    sSQL.Append(Helper.DatafieldString());
                                }
                            }
                        }
                        else
                        {
                            sSQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                            sSQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                            if (!string.IsNullOrEmpty(p_objRequest.DependentId))
                                sSQL.Append(" INNER JOIN CODE_TYPE_RELATION CTR on CTR.CHILD_CODE = codes.CODE_ID");

                            sSQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
                            if (p_objRequest.IsIncident)
                            {
                                sSQL.Append(Helper.DatafieldString());
                            }
                            string sTempSql = string.Empty;
                            int iRecCount = 0;
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();

                                if (!string.IsNullOrEmpty(p_objRequest.Jurisdiction) && (string.Compare(p_objRequest.Jurisdiction, "0") != 0) && string.Equals(p_sTableName, "AIA_CODE_12", StringComparison.InvariantCultureIgnoreCase) &&
                                    (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
                                {
                                    sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                                    iRecCount = objConn.ExecuteInt(sTempSql);
                                    if (iRecCount > 0)
                                    {
                                        sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
                                    }
                                }
                                else if (!string.IsNullOrEmpty(p_objRequest.Jurisdiction) && (string.Compare(p_objRequest.Jurisdiction, "0") != 0) && string.Equals(p_sTableName, "AIA_CODE_34", StringComparison.InvariantCultureIgnoreCase) &&
                                    (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
                                {
                                    sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                                    iRecCount = objConn.ExecuteInt(sTempSql);
                                    if (iRecCount > 0)
                                    {
                                        sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
                                    }
                                }
                                else if (!string.IsNullOrEmpty(p_objRequest.Jurisdiction) && (string.Compare(p_objRequest.Jurisdiction, "0") != 0) && string.Equals(p_sTableName, "AIA_CODE_56", StringComparison.InvariantCultureIgnoreCase) && (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) ||
                                    string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
                                {
                                    sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                                    iRecCount = objConn.ExecuteInt(sTempSql);
                                    if (iRecCount > 0)
                                    {
                                        sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
                                        if (!string.IsNullOrEmpty(p_objRequest.DependentId))
                                        {
                                            string pkey = string.Empty;
                                            string parentCode = helper.CodeRelation(p_objRequest.DependentId, out pkey);
                                            sSQL.Append(" AND (CTR.PARENT_CODE IN(" + parentCode + ")  AND CTR.FORM_NAME = '" + p_objRequest.FormName + "' OR CTR.RELATION_ID IN(" + pkey + "))");
                                        }
                                    }
                                }
                            }
                        }
                        if (string.Compare(p_sTableName, "COVERAGE_TYPE", true) == 0)
                        {
                            if (!p_objRequest.FieldName.Contains("supp"))
                            {
                                if (!(sessionClaimId == 0 && lClaimantEid == 0))
                                {
                                    if (bIsFirstFinal)
                                    {
                                        if (iPolSystemId > 0)
                                        {
                                            sSQL.Append(" POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND CODES_TEXT.CODE_ID=POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE");
                                        }
                                        else
                                        {
                                            sSQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(COVERAGE_TYPE_CODE) FROM POLICY_X_CVG_TYPE WHERE ");
                                            sSQL.Append(" POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + ")");
                                        }
                                    }
                                    else
                                    {
                                        if ((iPolSystemId > 0))
                                        {
                                            sSQL.Append(" POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND CODES_TEXT.CODE_ID=POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE");
                                            sSQL.Append(" AND POLICY_X_CVG_TYPE.POLCVG_ROW_ID = COVERAGE_LOSS.POLCVG_ROW_ID AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=RESERVE_CURRENT.POLCVG_LOSS_ROW_ID  AND RESERVE_CURRENT.CLAIM_ID = " + p_objRequest.SessionClaimId + " AND RESERVE_CURRENT.CLAIMANT_EID = " + lClaimantEid);
                                        }
                                        else
                                        {
                                            sSQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(COVERAGE_TYPE_CODE) FROM POLICY_X_CVG_TYPE,RESERVE_CURRENT,COVERAGE_X_LOSS WHERE COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND   COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID");
                                            if (p_objRequest.PolUnitRowId != string.Empty)
                                            {
                                                sSQL.Append(" AND POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId + " AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
                                            }
                                            else
                                                sSQL.Append(")");

                                        }
                                    }
                                }

                            }
                            if ((iPolSystemId > 0))
                            {
                                sSQL.Append(" ) C WHERE B.COVERAGE_TYPE_CODE = C.COVERAGE_TYPE_CODE");
                                sSQL.Append(" )A ");
                                sSQL.Append(" ,CODES_TEXT, GLOSSARY");
                                sSQL.Append(" ,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                                sSQL.Append(" WHERE ");
                                sSQL.Append(" A.COVERAGE_TYPE_CODE=CODES.CODE_ID AND A.COVERAGE_TYPE_CODE=CODES_TEXT.CODE_ID");
                                sSQL.Append(" AND UPPER(GLOSSARY.SYSTEM_TABLE_NAME) ='" + p_sTableName + "'");
                            }
                        }

                        if (p_sTableName.ToUpper().Equals("MASTER_RESERVE") && (!string.IsNullOrEmpty(p_objRequest.Filter)))
                        {
                            if ((p_objRequest.Filter.IndexOf("(") > -1 && p_objRequest.Filter.IndexOf(")") > -1))
                                p_objRequest.Filter = p_objRequest.Filter.Replace("(", "").Replace(")", "").Trim();
                        }

                        if ((p_objRequest.FormName == "adjusterdatedtext") && (p_sTableName == "ADJ_TEXT_TYPE"))
                        {
                            objXmlDocument = new XmlDocument();
                            string strContent = RMSessionManager.GetCustomContent(m_iClientId, this.configuration, this.connectionStrings);
                            if (!string.IsNullOrEmpty(strContent))
                            {
                                objXmlDocument.LoadXml(strContent);
                                XmlNode objSearch = objXmlDocument.SelectSingleNode("//RMAdminSettings/SpecialSettings/text");
                                if (objSearch != null && objSearch.InnerText != "")
                                {
                                    sAdjDTTFilter = objSearch.InnerText;
                                    sarrFilter = sAdjDTTFilter.Split(',');
                                    if (sarrFilter.Length > 0)
                                    {
                                        sSQL.Append(" AND CODES.SHORT_CODE IN (");
                                        for (int f = 0; f < sarrFilter.Length; f++)
                                        {
                                            sSQL.Append(string.Format("'{0}',", sarrFilter[f].Trim().ToUpper()));
                                        }
                                        sSQL.Remove(sSQL.Length - 1, 1);
                                        sSQL.Append(")");
                                    }
                                }
                            }
                        }

                        else if (p_sTableName.ToUpper().Equals("MASTER_RESERVE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToUpper() == "MASTER_RESERVE_DED_FILTER")
                        {
                            sSQL.Append("AND CODES.CODE_ID NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')");
                            p_objRequest.Filter = "";
                        }

                        else if ((p_sTableName.ToUpper().Equals("DISTRIBUTION_TYPE")) && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToLower() == "distributiontype_filter")
                        {
                            sSQL.Append(" AND CODES.SHORT_CODE NOT IN ( 'MAL' ) ");
                            p_objRequest.Filter = "";
                        }

                        else if ((p_sTableName.ToUpper().Equals("API_TYPE")) && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToLower() == "(apitype_filter) ")
                        {
                            sSQL.Append(" AND CODES.SHORT_CODE NOT IN ( 'RMAPI' ) ");
                            p_objRequest.Filter = "";
                        }

                        if (p_objRequest.FormName.ToUpper().Equals("MMSEADATA"))
                        {
                            sSQL.Append(" AND (CODES.RELATED_CODE_ID =(SELECT CODE_ID FROM CODES WHERE SHORT_CODE='Y' AND TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='CMS_ACCEPTED')) OR CODES.RELATED_CODE_ID=0)");
                        }

                        sSQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
                        sSQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                        sSQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        sSQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");

                        if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                        {
                            if (sLookupTemp.Contains("\",\""))
                            {
                                sSQL.Append(" AND ((UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + sLookupDesc + "')");

                                sSQL.Append(" OR (UPPER(CODES.SHORT_CODE) LIKE '" + sLookupDesc + "' AND UPPER(CODES_TEXT.CODE_DESC) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                            }
                            else
                            {
                                if (sysSettings.SearchCodeDescription == 0)
                                    sSQL.Append(" AND UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + "");
                                else
                                    sSQL.Append(" AND (UPPER(CODES.SHORT_CODE) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR UPPER(CODES_TEXT.CODE_DESC) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + ")");
                            }
                        }

                        if (sLOBSQL != string.Empty)
                            sSQL.Append(sLOBSQL);

                        if (p_lDeptEId > 0)
                        {
                            sSQL.Append(" AND (CODES.ORG_GROUP_EID=" + p_lDeptEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lFacEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lLocEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lDivEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lRegEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lOprEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lComEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=" + lCliEId);
                            sSQL.Append(" OR CODES.ORG_GROUP_EID IS NULL ");

                            if (!string.IsNullOrEmpty(p_objRequest.InsuredEid) && p_objRequest.FormName == "exposure")
                            {
                                if (!string.IsNullOrEmpty(sInsParentEid))
                                {
                                    sSQL.Append(" OR CODES.ORG_GROUP_EID IN ( ");
                                    sSQL.Append(sInsParentEid);
                                    sSQL.Append(")");
                                }
                            }
                            sSQL.Append(" OR CODES.ORG_GROUP_EID=0 ) ");
                        }
                        else
                        {
                            if (p_objRequest.Title != "Search" && p_objRequest.Title != "ExpRateParms" && p_objRequest.FormName.ToLower() != "userprivileges")
                            {
                                sSQL.Append(" AND (CODES.ORG_GROUP_EID IS NULL ");
                                if (!string.IsNullOrEmpty(p_objRequest.InsuredEid) && p_objRequest.FormName == "exposure")
                                {
                                    if (!string.IsNullOrEmpty(sInsParentEid))
                                    {
                                        sSQL.Append(" OR CODES.ORG_GROUP_EID IN ( ");
                                        sSQL.Append(sInsParentEid);
                                        sSQL.Append(")");
                                    }
                                }
                                sSQL.Append(" OR CODES.ORG_GROUP_EID=0) ");
                            }
                        }

                        switch (p_objRequest.FormName.ToLower())
                        {
                            case "":
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
                                break;
                            case "lineofbuscodeselfinsured":
                                sSQL.Append(" AND CODES.SHORT_CODE NOT IN ('DI') ");
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
                                break;
                            case "event":
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "medwatch":
                            case "fallinfo":
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sessionClaimId = Conversion.CastToType<int>(p_objRequest.EventId, out bSuccess);
                                p_objRequest.SessionClaimId = p_objRequest.EventId;
                                if (sessionClaimId > 0 && !(string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                                {
                                    //Helper.GetEventDate(p_objRequest.SessionClaimId, ref sDateOfEvent, m_sConnectionString, m_iClientId);
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                                }
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "claimgc":
                            case "claimwc":
                            case "claimva":
                            case "claimdi":
                            case "claimpc":
                            case "claimhc":
                            case "claimant":
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                                if (!string.IsNullOrEmpty(p_objRequest.EventDate) && p_objRequest.EventDate.Length > 0)
                                {
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE IS NULL) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                                    sqlParameters.Add("p_sEventDate", p_objRequest.EventDate);
                                }
                                if (sessionClaimId > 0 && !(string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                                {
                                    // Helper.GetClaimEventAndPolicyDate(p_objRequest.SessionClaimId, ref sDateOfClaim, ref sDateOfEvent, ref sDateOfPolicy, objConn, sysSettings, p_objRequest.LOB,
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                                }
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "policy":
                                sSQL.Append("	AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "funds":
                            case "split":
                                sSQL.Append("	AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                                if (sessionClaimId <= 0 || string.IsNullOrEmpty(p_objRequest.SessionClaimId))
                                {
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT')");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM')");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE')");
                                }
                                else
                                {
                                    //Helper.GetClaimEventAndPolicyDate(p_objRequest.SessionClaimId, ref sDateOfClaim, ref sDateOfEvent, ref sDateOfPolicy, objConn, sysSettings,
                                    //p_objRequest.LOB, m_sConnectionString, m_iClientId, this.configuration, this.connectionStrings);
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                                    sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");

                                }
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + sToday + "') ");

                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "employee":
                                sSQL.Append("	AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='FUNDS.TRANS_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.SplitDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.SplitDate + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append("	OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
                                break;
                            case "search":
                                break;
                            default:
                                sSQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                                sSQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
                                break;

                        }

                        if (p_sTableName == "STOP_PAY_STATUS" && (p_objRequest.FormName == "funds" || p_objRequest.FormName == "transaction") && !string.IsNullOrEmpty(p_objRequest.TransId))
                        {
                            int iStopPayStatusID = 0;

                            if (string.IsNullOrEmpty(p_objRequest.Filter) || p_objRequest.Filter == "0")
                            {
                                if (m_userLogin.IsAllowedEx(Stop_Pay_Initiation))
                                {
                                    sSQL.Append(" AND CODES.SHORT_CODE IN ('R') ");
                                }
                            }
                            else
                            {
                                iStopPayStatusID = Convert.ToInt32(p_objRequest.Filter);


                                if (m_userLogin.IsAllowedEx(Stop_Pay_Approval))
                                {

                                    if (iStopPayStatusID == objCache.GetCodeId("R", "STOP_PAY_STATUS"))
                                    {
                                        sSQL.Append(" AND CODES.SHORT_CODE IN ('A' ,'C')");
                                    }
                                    else if (iStopPayStatusID == objCache.GetCodeId("A", "STOP_PAY_STATUS"))
                                    {
                                        sSQL.Append(" AND CODES.SHORT_CODE IN ('X')");
                                    }
                                    else if (iStopPayStatusID == objCache.GetCodeId("C", "STOP_PAY_STATUS"))
                                    {
                                        sSQL.Append(" AND CODES.SHORT_CODE IN ('A')");
                                    }
                                    else if (iStopPayStatusID == objCache.GetCodeId("X", "STOP_PAY_STATUS"))
                                    {
                                        sSQL.Append(" AND CODES.SHORT_CODE IN ('A')");
                                    }
                                }
                            }
                            p_objRequest.Filter = "";
                        }

                        if (p_objRequest.Filter != "")
                        {
                            if (p_sTableName.ToLower().Equals("ehc report types"))
                            {
                                if (p_objRequest.Filter.ToUpper().Contains("GROUP"))
                                {
                                    p_objRequest.Filter = p_objRequest.Filter.Replace("Group", objCache.GetCodeId("G", "EHC_Report_Types_Parent").ToString());
                                }
                                else if (p_objRequest.Filter.ToUpper().Contains("INDIVIDUAL"))
                                {
                                    p_objRequest.Filter = p_objRequest.Filter.Replace("Individual", objCache.GetCodeId("I", "EHC_Report_Types_Parent").ToString());
                                }

                            }
                            if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1 && !(p_objRequest.Filter.ToUpper().IndexOf("LIKE") > -1))

                            {
                                int index = p_objRequest.Filter.LastIndexOf("IN");
                                string sTemp = p_objRequest.Filter.Substring(index + 2);
                                if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                                    p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp);
                                sSQL.Append(" AND " + p_objRequest.Filter);
                            }
                            else
                                sSQL.Append(" AND " + p_objRequest.Filter);
                        }

                        if (p_sTableName == "CURRENCY_TYPE" && sysSettings.UseMultiCurrency == 0)
                        {
                            sSQL.Append(" AND " + "CODES.CODE_ID=" + sysSettings.BaseCurrencyType);
                        }

                        if (p_sTableName == "LOSS_CODES" && !string.IsNullOrEmpty(p_objRequest.PolicyId))
                        {
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();
                                using (DbReader objReader = helper.GetPolicyInfo(p_objRequest.PolicyId, objConn))
                                {
                                    if (objReader.Read())
                                    {
                                        p_objRequest.PolicyLOB = Convert.ToString(objReader.GetValue("POLICY_LOB_CODE"));
                                        iPolSystemId = Conversion.CastToType<int>(objReader.GetValue("POLICY_SYSTEM_ID").ToString(), out success);
                                        //objReader.Close();
                                    }
                                }
                            }
                            string sLTemp = string.Empty;
                            if (bIsFirstFinal)
                            {
                                sLTemp = "SELECT DISTINCT LOSS_CODE FROM CVG_LOSS_LOB_MAPPING WHERE POLICY_LOB=" + p_objRequest.PolicyLOB + " AND CVG_TYPE_CODE=" + p_objRequest.CovTypeCodeId;
                                sLTemp = string.Concat(sLTemp, " AND POLICY_SYSTEM_ID = " + iPolSystemId);
                                sSQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                            }
                            else
                            {
                                if (!(string.Compare(p_objRequest.SessionClaimId, "0", true) == 0 && string.Compare(lClaimantEid.ToString(), "0", true) == 0))
                                {
                                    sLTemp = "SELECT LOSS_CODE ";
                                    sLTemp = string.Concat(sLTemp, " FROM COVERAGE_X_LOSS CXL ");
                                    sLTemp = string.Concat(sLTemp, " INNER JOIN RESERVE_CURRENT RC ON RC.POLCVG_LOSS_ROW_ID= CXL.CVG_LOSS_ROW_ID ");
                                    if (sysSettings.UsePolicyInterface)
                                    {
                                        sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_CVG_TYPE PXCT ON PXCT.POLCVG_ROW_ID = CXL.POLCVG_ROW_ID ");
                                        sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_UNIT PXU ON PXU.POLICY_UNIT_ROW_ID = PXCT.POLICY_UNIT_ROW_ID ");
                                        sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY P ON P.POLICY_ID = PXU.POLICY_ID AND P.POLICY_SYSTEM_ID = " + iPolSystemId);
                                    }
                                    sLTemp = string.Concat(sLTemp, " WHERE RC.CLAIM_ID  = " + p_objRequest.SessionClaimId);
                                    sLTemp = string.Concat(sLTemp, " AND RC.CLAIMANT_EID = " + lClaimantEid);
                                    sSQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                                }
                            }
                        }

                        if (p_sTableName == "DISABILITY_CATEGORY")
                        {
                            p_objRequest.PolicyLOB = Convert.ToString(DbFactory.ExecuteScalar(m_sConnectionString, "SELECT POLICY_LOB_CODE FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId));

                            string sLTemp = string.Empty;
                            if (!bIsFirstFinal)
                            {
                                if (!(string.Compare(p_objRequest.SessionClaimId, "0", true) == 0 && string.Compare(lClaimantEid.ToString(), "0", true) == 0))
                                {
                                    sLTemp = "SELECT RELATED_CODE_ID FROM COVERAGE_X_LOSS,RESERVE_CURRENT,CODES WHERE RESERVE_CURRENT.POLCVG_LOSS_ROW_ID= COVERAGE_X_LOSS.CVG_LOSS_ROW_ID AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId + " AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + "  AND CODES.CODE_ID = COVERAGE_X_LOSS.LOSS_CODE";
                                    sSQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                                }
                            }
                        }

                        if (p_sTableName == "DISABILITY_TYPE")
                        {
                            string sCvgType = string.Empty;
                            if (p_objRequest.FormName.ToUpper() == "RESERVELISTINGBOB" || p_objRequest.FormName.ToUpper() == "RESERVECURRENT") //bsharma33 : RMA-3887 Reserve supplemental
                            {
                                sCvgType = helper.GetCoverageType(p_objRequest.CovTypeCodeId).ToString();
                            }
                            else
                                sCvgType = p_objRequest.CovTypeCodeId;
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();
                                using (DbReader objReader = helper.GetPolicyInfo(p_objRequest.PolicyId, objConn))
                                {
                                    if (objReader.Read())
                                    {
                                        p_objRequest.PolicyLOB = Convert.ToString(objReader.GetValue("POLICY_LOB_CODE"));
                                        iPolSystemId = Conversion.CastToType<int>(objReader.GetValue("POLICY_SYSTEM_ID").ToString(), out success);
                                        // objReader.Close();
                                    }
                                }
                            }

                            string sLTemp = string.Empty;
                            if ((bIsFirstFinal || p_objRequest.FormName.ToUpper() == "RESERVELISTINGBOB" || p_objRequest.FormName.ToUpper() == "RESERVECURRENT"))
                            {
                                sLTemp = "SELECT DISTINCT LOSS_CODE FROM CVG_LOSS_LOB_MAPPING WHERE POLICY_LOB=" + p_objRequest.PolicyLOB + " AND CVG_TYPE_CODE=" + sCvgType;
                                sLTemp = string.Concat(sLTemp, " AND POLICY_SYSTEM_ID = " + iPolSystemId);
                                sSQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                            }
                            else
                            {
                                if (!(string.Compare(p_objRequest.SessionClaimId, "0", true) == 0 && string.Compare(lClaimantEid.ToString(), "0", true) == 0))
                                {
                                    sLTemp = "SELECT LOSS_CODE ";
                                    sLTemp = string.Concat(sLTemp, " FROM COVERAGE_X_LOSS CXL ");
                                    sLTemp = string.Concat(sLTemp, " INNER JOIN RESERVE_CURRENT RC ON RC.POLCVG_LOSS_ROW_ID= CXL.CVG_LOSS_ROW_ID ");
                                    sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_CVG_TYPE PXCT ON PXCT.POLCVG_ROW_ID = CXL.POLCVG_ROW_ID ");
                                    sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_UNIT PXU ON PXU.POLICY_UNIT_ROW_ID = PXCT.POLICY_UNIT_ROW_ID ");
                                    sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY P ON P.POLICY_ID = PXU.POLICY_ID AND P.POLICY_SYSTEM_ID = " + iPolSystemId);
                                    sLTemp = string.Concat(sLTemp, " WHERE RC.CLAIM_ID  = " + p_objRequest.SessionClaimId);
                                    sLTemp = string.Concat(sLTemp, " AND RC.CLAIMANT_EID = " + lClaimantEid);
                                    sSQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                                }
                            }
                        }

                        if (m_bIsOrgSec)
                        {
                            Helper.GetExtraFilter(p_sTableName, sSQL, m_sConnectionString, m_userid);
                        }

                        if (!string.IsNullOrEmpty(p_objRequest.ClaimType) && (Conversion.ConvertStrToInteger(p_objRequest.ClaimType) > 0) && string.Equals(p_sTableName, "POLICY_CLAIM_LOB", StringComparison.InvariantCultureIgnoreCase) && (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimva", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimdi", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimpc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
                        {
                            objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                            sSQL.Append(" AND CODES.CODE_ID IN (SELECT CODE1 FROM CODE_X_CODE WHERE CODE2 = " + p_objRequest.ClaimType + " AND REL_TYPE_CODE = " + objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG =0)");
                        }

                        if (p_sTableName == "RESERVE_SUB_TYPE" && bIsFirstFinal && (objFinancialData != null) && objFinancialData.FinancialKey.ReserveSubTypeCode)
                        {
                            string sSQLCovg = string.Empty;
                            string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                            using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                            {
                                objConn.Open();
                                iPolSystemId = objConn.ExecuteInt(sPolSql);
                                if (iPolSystemId > 0)
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                    if (!string.IsNullOrEmpty(p_objRequest.CovgSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND CVG_SEQUENCE_NO = '" + p_objRequest.CovgSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.TransSeqNum))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND TRANS_SEQ_NO = '" + p_objRequest.TransSeqNum + "'");
                                    if (!string.IsNullOrEmpty(p_objRequest.CoverageKey))
                                        sSQLCovg = string.Concat(sSQLCovg, " AND COVERAGE_KEY = '" + p_objRequest.CoverageKey + "'");

                                }
                                else
                                {
                                    sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
                                }

                                lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                            }
                            if (sessionClaimId > 0 || (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)) || (p_objRequest.SessionClaimId.ToLower().Trim() != "undefined"))
                                sSQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_CATEGORY FROM RESERVE_CURRENT INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid + " AND RESERVE_TYPE_CODE=" + p_objRequest.ParentCodeID + " AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                        }

                        if (p_sTableName == "RULE_ENGINE_TYPE")
                        {
                            sSQL.Append(" AND CODES.SHORT_CODE NOT IN ('RULEEDITOR','RMA') ");
                        }

                        if (!string.IsNullOrEmpty(p_objRequest.DependentId))
                        {
                            string pkey = string.Empty;
                            string parentCode = helper.CodeRelation(p_objRequest.DependentId, out pkey);
                            sSQL.Append(" AND (CTR.PARENT_CODE IN(" + parentCode + ")  AND CTR.FORM_NAME = '" + p_objRequest.FormName + "' OR CTR.RELATION_ID IN(" + pkey + "))");
                        }

                        sSQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                }

                if (p_objRequest.Filter.ToUpper() == "AMALIRECOVERYRESERVE")
                {
                    sSQL.Clear();

                    sSQL.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.SHORT_CODE FROM CODES_TEXT");
                    sSQL.Append(" LEFT OUTER JOIN CODES ON CODES.CODE_ID = CODES_TEXT.CODE_ID");
                    sSQL.Append(" LEFT OUTER JOIN GLOSSARY ON GLOSSARY.TABLE_ID = CODES.TABLE_ID");
                    sSQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'RESERVE_TYPE'");
                    sSQL.Append(" AND CODES.RELATED_CODE_ID IN(SELECT CODE_ID FROM CODES WHERE TABLE_ID IN(SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'MASTER_RESERVE') AND SHORT_CODE = 'R') ");
                }

                objCodeList = new CodeListType();
                objCodeList.Codes = new List<CodeType>();

                if (this.CodesTable)
                {
                    if (helper.IsMultiLingual(this.configuration))
                    {
                        sSQL = Helper.PrepareMultilingualQuery(sSQL.ToString(), p_sTableName, m_sLanguageCode, this.configuration);
                    }
                }

                objCodeList = helper.GetCodesList(sessionClaimId, sSQL.ToString(), p_lRecordCount, p_lPageNumber, p_sTableName,
                                                    p_objRequest.TriggerDate, p_objRequest.FormName, p_objRequest.ShowCheckBox, p_objRequest.SortColumn, p_objRequest.SortOrder,
                                                     objCache, bShowCodesInMultiplePages, MAX_CODES_PER_PAGE, iPolSystemId,
                                                    bIsMobileAdjuster, m_bIsSecurityDatabase, this.CodesTable, sqlParameters, this.configuration,
                                                    this.connectionStrings);

                sqlParameters.Clear();
            }
            catch (RMAppException p_objExp)
            {
                throw (p_objExp);
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetCodes.Error", m_iClientId), p_objExp);
            }
            finally
            {
                sysSettings = null;
                if (objCache != null)
                    objCache.Dispose();
                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }
            return objCodeList;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetMaxRecordsonPage()
        {
            int iReturn = 0;
            SysSettings objSettings = null;
            try
            {
                if (allCodes)
                {
                    return int.MaxValue;
                }

                objSettings = new SysSettings(m_sConnectionString, m_iClientId, this.configuration, this.connectionStrings);

                if (objSettings.CodeUserLimit > 0)
                {

                    iReturn = objSettings.CodeUserLimit;
                }
                else
                {
                    iReturn = 100;
                }

            }
            catch (RMAppException p_objEx)
            {
                throw p_objEx;
            }
            catch (Exception p_objEx)
            {
                throw p_objEx;
            }
            return iReturn;

        }

    }
}
