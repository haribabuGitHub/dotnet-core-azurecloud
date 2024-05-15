// <copyright file="CodesListManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Text;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Common.Financials;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Conversion = Claims.Common.Conversion;
    using RMConfigurationManager = Claims.Common.RMConfigurationManager;
    using RMSessionManager = Claims.Common.RMSessionManager;

    /// <summary>
    /// The code list manager.
    /// </summary>
    public class CodesListManager : ICodesListManager
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly string authToken = string.Empty;
        readonly Dictionary<string, object> sqlParameters = new Dictionary<string, object>();

        /// <summary>
        /// Max no of Codes displayed on one page. Used for Paging on the screen.
        /// </summary>
        private int maxCodesPerPage = 1;

        private CodesHelper Helper { get => new CodesHelper(this.configuration, this.connectionStrings, this.m_sConnectionString, this.m_iClientId, this.m_userLogin.objUser.NlsCode, this.authToken); }

        public CodesListManager()
        {
            // default constructor is needed to inject dependency
        }

        public CodesListManager(int p_iClientId, UserLogin oLogin, IConfiguration configuration, ConnectionStrings connStrings, int maxRecordOnPage)
        {
            this.connectionStrings = connStrings;
            this.m_sConnectionString = oLogin.objRiskmasterDatabase.ConnectionString;
            this.m_iClientId = p_iClientId;
            this.m_userLogin = oLogin;
            this.maxCodesPerPage = maxRecordOnPage;
            this.m_bIsOracle = DbFactory.IsOracleDatabase(m_sConnectionString);
            this.configuration = configuration;
            this.m_sLanguageCode = oLogin.objUser.NlsCode.ToString();
            this.authToken = oLogin.AuthToken;
        }

        /// <summary>
        /// The user login.
        /// </summary>
        protected UserLogin m_userLogin;
        private string m_sConnectionString = string.Empty;
        private int m_iClientId = 0;
        private int DedTransType = 0;
        private bool DedTransTrue = false;
        private bool m_bIsSecurityDatabase = false;
        private bool m_bIsOracle = false;
        private int m_userid = 0;
        private int iPolSystemId = 0;
        private string m_sLanguageCode = string.Empty;
        private const int Stop_Pay_Approval = 9706;
        private const int Stop_Pay_Initiation = 9705;
        private bool allCodes = false;
        private string useMultiLingual = string.Empty;

        public bool CodesTable { get; set; } = false;

        public string DBID { get; set; } = "";

        public bool OrgSec { get; set; } = false;

        public int userid
        {
            get
            {
                return this.m_userid;
            }
            set
            {
                this.m_userid = value;
            }
        }

        public bool bIsMobileAdjuster { get; set; } = false;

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
                    maxCodesPerPage = int.MaxValue;
                }
            }
        }

        /// <summary>
        /// Gets the codes list for the entity according to page number.
        /// </summary>
        /// <param name="p_objRequest"> CodeTypeRequestParam code.</param>
        /// <param name="p_sTableName">Table Name for the Codes.</param>
        /// <param name="p_sSessionDsnId">DSN Id stored in the session.</param>
        /// <param name="p_lPageNumber">Current Page Number.</param>
        /// <param name="iLangCode"> Lang Code.</param>
        /// <param name="bShowCodesInMultiplePages">Show Codes in Multiple Pages.</param>
        /// <param name="sysTableName">System Table Name.</param>
        /// <returns>XML Document containing the codes list.</returns>
        public CodeListType GetCodes(CodeTypeRequestParam p_objRequest, string p_sTableName, string p_sSessionDsnId, long p_lPageNumber, int iLangCode, bool bShowCodesInMultiplePages = true, string sysTableName = null)
        {
            this.GetDetailsFromDb(ref p_objRequest);
            long p_lDeptEId = Conversion.ConvertStrToLong(p_objRequest.DeptEId);
            long p_lRecordCount = Conversion.ConvertStrToLong(p_objRequest.RecordCount);
            p_objRequest.SessionClaimId = p_objRequest.ClaimId;
            int iMonthNow = 0;
            int iDay = 0;
            int iLOB = 0;
            string sToday = string.Empty;
            long lFacEId = 0;
            long lLocEId = 0;
            long lDivEId = 0;
            long lRegEId = 0;
            long lOprEId = 0;
            long lComEId = 0;
            long lCliEId = 0;
            StringBuilder querySQL = null;
            string sLOBSQL = string.Empty;
            string sLimitsSQL = string.Empty;
            string sAdjDTTFilter = string.Empty;
            CodeListType objCodeList = null;
            ColLobSettings objColLobSettings = null;
            int sessionClaimId = 0;
            long lClaimantEid;
            sessionClaimId = Conversion.CastToType<int>(p_objRequest.SessionClaimId, out _);
            string sInsParentEid = string.Empty;
            long lPolCvgRoWId = 0;
            bool bConverted = false;
            bool bIsFirstFinal = false;

            SysSettings sysSettings = null;
            LocalCache objCache = null;
            DbConnection objConn = null;
            FinancialData objFinancialData = null;
            string sLookupTemp = string.Empty;
            string escapeSequence = string.Empty;
            bool bOracleCaseInSensitive = false;
            string sLookupDesc = string.Empty;
            this.GetSearchIndex(ref p_objRequest);

            try
            {
                sysSettings = new SysSettings(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                bOracleCaseInSensitive = this.m_bIsOracle && (sysSettings.OracleCaseIns == 1 || sysSettings.OracleCaseIns == -1);
                objCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                bool p_bDescriptionSearch = false;

                this.AddLookupParameters(ref p_objRequest, sysSettings, out sLookupTemp, out escapeSequence, out sLookupDesc, out p_bDescriptionSearch);

                this.SetPageNumber(p_lPageNumber);

                iMonthNow = DateTime.Now.Month;
                iDay = DateTime.Now.Day;

                sToday = DateTime.Now.Year.ToString();
                objColLobSettings = new ColLobSettings(this.m_sConnectionString, this.m_iClientId);

                objFinancialData = new FinancialData(this.m_iClientId, this.m_sConnectionString);

                objFinancialData.GetFinancialKeyForClaim(sessionClaimId, Conversion.ConvertStrToBool(sysSettings.FilterfinancialkeywithPolicyLOB.ToString()));

                p_objRequest.PolicyDate = this.Helper.GetPolicyDate(p_objRequest.SessionClaimId, sysSettings, p_objRequest.LOB, this.configuration, this.connectionStrings);

                this.SetFieldNameLob(ref p_objRequest, out iLOB);

                this.CreateTodayDate(iMonthNow, iDay, ref sToday);

                p_lDeptEId = this.SetDeptEId(p_lDeptEId, p_objRequest);

                lClaimantEid = this.SetClaimantEid(p_objRequest);

                this.Helper.GetOrgEid(p_lDeptEId, ref lFacEId, ref lLocEId, ref lDivEId, ref lRegEId, ref lOprEId, ref lComEId, ref lCliEId);

                if (p_sTableName.Equals(string.Empty))
                {
                    return null;
                }

                querySQL = new StringBuilder();
                string tmpTableName = string.Empty;
                sInsParentEid = this.Helper.GetParentEid(p_objRequest.InsuredEid);
                this.SetTableName(ref p_sTableName, ref tmpTableName);

                switch (p_sTableName.ToLower())
                {
                    case "states":
                        this.StatesQuery(bOracleCaseInSensitive, p_objRequest, sysSettings, querySQL, escapeSequence, objCache);
                        break;
                    case "coverage_group":
                        this.CoverageGroupQuery(p_objRequest, sessionClaimId, querySQL, escapeSequence, sToday);
                        break;
                    case "cust_rate":
                        this.CustRateQuery(querySQL, p_objRequest);
                        break;
                    case "event_type":
                    case "claim_type":
                        this.EventClaimQuery(sToday, querySQL, p_objRequest, p_sTableName, p_bDescriptionSearch, escapeSequence, bOracleCaseInSensitive, sLookupTemp, this.m_bIsOracle, sLookupDesc, sysSettings, objCache, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);
                        break;
                    case "account":
                        querySQL.Append(" SELECT ACCOUNT_ID, ACCOUNT_NUMBER, ACCOUNT_NAME, NULL ");
                        querySQL.Append(" FROM ACCOUNT");
                        querySQL.Append(" ORDER BY ACCOUNT_ID ");
                        break;
                    case "claim":
                        this.ClaimQuery(bOracleCaseInSensitive, p_objRequest, querySQL, escapeSequence);
                        break;
                    case "rm_sys_users":
                        this.m_bIsSecurityDatabase = true;
                        querySQL.Append(" SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME");
                        querySQL.Append(" FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID");
                        querySQL.Append(" AND USER_DETAILS_TABLE.DSNID = " + this.m_userLogin.objRiskmasterDatabase.DataSourceId.ToString());
                        this.AppendSysUsersLookupQuery(bOracleCaseInSensitive, p_objRequest, querySQL, escapeSequence);

                        querySQL.Append(" ORDER BY USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME");
                        break;
                    case "user_groups":
                        querySQL.Append(" SELECT GROUP_ID,GROUP_NAME FROM USER_GROUPS ");
                        querySQL.Append(" ORDER BY GROUP_ID ");
                        break;
                    case "trans_types":
                        this.sqlParameters.Clear();
                        this.Helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
                        bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out bConverted);
                        this.CodesTable = true;
                        querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                        querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                        querySQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");

                        this.IncidentQuery(p_objRequest.IsIncident, querySQL);
                        this.SplitTransTypeFilterQuery(ref p_objRequest, iLOB, querySQL, objColLobSettings);
                        this.TransTypeSkipLobCheck(p_objRequest, querySQL, objCache, iLOB, sessionClaimId);

                        this.TransTypePolicy(p_objRequest, querySQL, sysSettings, bIsFirstFinal, lClaimantEid);
                        querySQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
                        querySQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                        querySQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        querySQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");
                        CodesHelper.AppendSearchString(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, querySQL, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, this.m_bIsOracle, sysSettings, p_objRequest, this.sqlParameters);
                        this.TransTypeLOBQuery(p_objRequest, querySQL);
                        this.TransTypeResFilterQuery(p_objRequest, querySQL, sysSettings, bIsFirstFinal, objFinancialData);
                        this.AppendOrghGroupDetailsQuery(querySQL, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);
                        CodesHelper.EvaluateTriggerDatesFunds(querySQL, p_objRequest, sToday, p_objRequest.SessionClaimId, this.sqlParameters);
                        this.RemoveFromQuery(querySQL);
                        this.TransTypeSessionClaimQuery(sessionClaimId, p_objRequest, querySQL);
                        this.ParentCodeIDQuery(ref p_objRequest, querySQL, ref this.DedTransType, ref this.DedTransTrue);
                        this.SplitTransFilterQuery(p_objRequest, querySQL, p_sTableName);
                        querySQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                    case "reserve_type":
                        this.ReserveTypeQuery(p_objRequest, querySQL, escapeSequence, p_bDescriptionSearch, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, sysSettings, p_sTableName, objCache, iLOB, objColLobSettings, objConn, sessionClaimId, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId, sToday, objFinancialData, lClaimantEid);
                        querySQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                    case "reserve_sub_type":

                        querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, REL_COD.SHORT_CODE RCODE ");
                        querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES ");
                        querySQL.Append(" LEFT OUTER JOIN CODES REL_COD ON CODES.RELATED_CODE_ID = REL_COD.CODE_ID ");
                        querySQL.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID = GLOSSARY.TABLE_ID ");
                        querySQL.Append(" AND GLOSSARY.SYSTEM_TABLE_NAME = 'RESERVE_SUB_TYPE' ");
                        querySQL.Append(" AND CODES.DELETED_FLAG != -1 ");
                        this.ReserveSubTypeQuery(p_objRequest, querySQL, escapeSequence, p_bDescriptionSearch, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, sysSettings);

                        break;
                    case "tempglossary_":
                        p_sTableName = tmpTableName;
                        querySQL.Append(" SELECT GLOSSARY.TABLE_ID, GLOSSARY.SYSTEM_TABLE_NAME, GLOSSARY_TEXT.TABLE_NAME, NULL");
                        querySQL.Append(" FROM GLOSSARY, GLOSSARY_TEXT");
                        querySQL.Append(" WHERE GLOSSARY.TABLE_ID=GLOSSARY_TEXT.TABLE_ID");
                        querySQL.Append(" AND GLOSSARY.GLOSSARY_TYPE_CODE=" + p_sTableName.Substring(9));
                        break;
                    case "entity":
                        this.EntityQuery(this.bIsMobileAdjuster, p_objRequest, querySQL, sysTableName);
                        break;
                    case "orgh":
                        this.OrghQuery(this.bIsMobileAdjuster, p_objRequest, querySQL);
                        break;
                    case "customhierarchy":
                        this.CustomHierarchyQuery(this.bIsMobileAdjuster, p_objRequest, querySQL);
                        break;
                    case "ssn_format_list":
                        querySQL.Append("SELECT SSN_ROWID, SSN_FORMAT_DESC FROM SSN_FORMAT_LIST");
                        break;
                    default:
                        this.Helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
                        bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out bConverted);
                        this.CodesTable = true;
                        sLOBSQL = this.CodesTableLobQuery(p_objRequest, p_sTableName);

                        this.CodesTablePolicyIdQuery(p_objRequest, p_sTableName, querySQL, objConn, objCache, bIsFirstFinal, ref this.iPolSystemId);

                        this.CodesTableCoverageTypeQuery(p_objRequest, p_sTableName, querySQL, sessionClaimId, lClaimantEid, bIsFirstFinal, this.iPolSystemId);

                        this.CodesTableMasterReserveQuery(ref p_objRequest, p_sTableName);

                        this.AdjTextTypeQuery(ref p_objRequest, querySQL, p_sTableName);

                        this.CodesTableMmseaDataQuery(p_objRequest, querySQL);

                        querySQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
                        querySQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
                        querySQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
                        querySQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");

                        CodesHelper.AppendSearchString(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, querySQL, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, this.m_bIsOracle, sysSettings, p_objRequest, this.sqlParameters);

                        this.CodesTablesLobQuery(sLOBSQL, p_objRequest, querySQL);

                        this.CodesTableDepartmentQuery(p_objRequest, sInsParentEid, querySQL, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);

                        this.CodesTableDateTriggersQuery(p_objRequest, querySQL, sToday);

                        this.CodesTableStopPayCheckQuery(ref p_objRequest, querySQL, p_sTableName, objCache);

                        this.CodesTableFilterQuery(ref p_objRequest, querySQL, p_sTableName, objCache);

                        this.CodesTableCurrencyQuery(p_sTableName, sysSettings, querySQL);

                        this.CodesTableLossCodeQuery(p_objRequest, sysSettings, lClaimantEid, p_sTableName, objConn, bIsFirstFinal, querySQL, ref this.iPolSystemId);

                        this.CodesTableDisabilityCategoryQuery(p_objRequest, lClaimantEid, p_sTableName, objConn, bIsFirstFinal, querySQL);

                        this.CodesTableDisabilityTypeQuery(p_objRequest, lClaimantEid, p_sTableName, objConn, bIsFirstFinal, querySQL);

                        if (this.OrgSec)
                        {
                            CodesHelper.GetExtraFilter(p_sTableName, querySQL, this.m_sConnectionString, this.m_userid);
                        }

                        this.CodesTableClaimTypeCodeQuery(p_objRequest, querySQL, p_sTableName, objCache);

                        this.CodesTableReserveSubTypeQuery(p_objRequest, querySQL, objFinancialData, p_sTableName, bIsFirstFinal, objConn, sessionClaimId, ref lPolCvgRoWId);

                        this.CodesTableRuleEngineQuery(p_objRequest, querySQL, p_sTableName);

                        querySQL.Append(" ORDER BY CODES.SHORT_CODE");
                        break;
                }

                this.AmaliRecoveryReserve(p_objRequest, querySQL, p_bDescriptionSearch, escapeSequence, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, sysSettings);
                if (this.CodesTable && this.Helper.IsMultiLingual(this.configuration))
                {
                    querySQL = this.Helper.PrepareMultilingualQuery(querySQL.ToString(), p_sTableName, this.m_sLanguageCode, this.m_iClientId);
                    this.sqlParameters.Add("p_sTableName", p_sTableName);
                }

                objCodeList = this.Helper.GetCodesList(sessionClaimId, querySQL.ToString(), p_lPageNumber, p_sTableName, p_objRequest, bShowCodesInMultiplePages, this.maxCodesPerPage, this.iPolSystemId, this.bIsMobileAdjuster, this.m_bIsSecurityDatabase, this.CodesTable, this.sqlParameters, bOracleCaseInSensitive, this.m_bIsOracle);

                this.sqlParameters.Clear();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.GetCodes.Error", this.m_iClientId), p_objExp);
            }
            finally
            {
                sysSettings = null;
                if (objCache != null)
                {
                    objCache.Dispose();
                }

                if (objConn != null)
                {
                    objConn.Close();
                    objConn.Dispose();
                }
            }

            return objCodeList;
        }

        /// <summary>
        /// Gets the Quick Payment Control No.
        /// </summary>
        /// <param name="p_objRequest"> CodeTypeRequestParam code.</param>
        /// <param name="p_lPageNumber">Current Page Number.</param>
        /// <returns>Document containing the codes list.</returns>
        public CodeListType QuickPaymentLookupData(CodeTypeRequestParam p_objRequest, long p_lPageNumber)
        {
            bool bOracleCaseInSensitive; // Whether case sensitive search is required for Oracle
            StringBuilder sSQL = new StringBuilder(); // SQL for searching for the code
            string sConnectionString;
            bool bIsSecurityDB;
            DbConnection objConn;
            string sLookupDesc;
            CodeListType objCodeList;
            SysSettings objSysSetting;
            LocalCache objCache;
            string sLookupTemp;
            string sRecordsPerPage = string.Empty;
            string escapeSequence;
            string p_sLookupString;
            int iCurrentPageNumber = 0;
            try
            {
                objSysSetting = new SysSettings(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                objCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                objConn = DbFactory.GetDbConnection(this.m_sConnectionString);
                objConn.Open();
                sConnectionString = this.m_sConnectionString;
                bIsSecurityDB = false;
                bool p_bDescriptionSearch = false;
                this.AddLookupParameters(ref p_objRequest, objSysSetting, out sLookupTemp, out escapeSequence, out sLookupDesc, out p_bDescriptionSearch);
                this.SetPageNumber(p_lPageNumber);
                bOracleCaseInSensitive = this.m_bIsOracle && (objSysSetting.OracleCaseIns == 1 || objSysSetting.OracleCaseIns == -1);
                p_sLookupString = p_objRequest.LookupString;
                if (bOracleCaseInSensitive)
                {
                    p_sLookupString = p_objRequest.LookupString.ToUpper();
                }

                if (p_objRequest.FormName.ToUpper().Equals("FUNDS"))
                {
                    objCache.GetSystemInfo("QCKLKPUP_USER_LIMIT", ref sRecordsPerPage);
                    this.GetPaymentsSelectQuery(sSQL, sRecordsPerPage);
                    GetPaymentsOracleSenstiveQuery(bOracleCaseInSensitive, sSQL, escapeSequence, p_sLookupString);
                    this.GetPaymentsOracleSPecificQuery(sSQL, sRecordsPerPage);
                }

                objCodeList = this.FormSpecificMethod(p_objRequest, sSQL, sConnectionString, bIsSecurityDB, objSysSetting, objCache, iCurrentPageNumber);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.QuickLookup.Error", this.m_iClientId), p_objExp);
            }

            return objCodeList;
        }

        /// <summary>
        /// Get Details From DB.
        /// </summary>
        /// <param name="p_objRequest">CodeType Request Param.</param>
        private void GetDetailsFromDb(ref CodeTypeRequestParam p_objRequest)
        {
            if (!string.IsNullOrEmpty(p_objRequest.ClaimId) && Conversion.ConvertStrToInteger(p_objRequest.ClaimId) > 0)
            {
                p_objRequest = this.Helper.GetDetailsByID<CodeTypeRequestParam>(p_objRequest, p_objRequest.ClaimId);
            }
        }

        private void GetSearchIndex(ref CodeTypeRequestParam p_objRequest)
        {
            if (string.IsNullOrEmpty(p_objRequest.Index))
            {
                p_objRequest.Index = " ";
            }
        }

        private void AddLookupParameters(ref CodeTypeRequestParam p_objRequest, SysSettings sysSettings, out string p_sLookupTemp, out string escapeSeq, out string p_sLookupDesc, out bool pDescSearch)
        {
            p_sLookupTemp = string.Empty;
            escapeSeq = string.Empty;
            p_sLookupDesc = string.Empty;
            pDescSearch = false;
            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
            {
                p_objRequest.LookupString = CodesHelper.GetLookupString(p_objRequest.LookupString, sysSettings, out p_sLookupTemp, out escapeSeq, out p_sLookupDesc, out pDescSearch);
            }

            if (string.IsNullOrEmpty(p_objRequest.FormName))
            {
                p_objRequest.FormName = " ";
            }

            if (string.IsNullOrEmpty(p_objRequest.TypeLimits))
            {
                p_objRequest.TypeLimits = " ";
            }
        }

        private long SetPageNumber(long p_lPageNumber)
        {
            if (p_lPageNumber == 0)
            {
                return 1;
            }

            return p_lPageNumber;
        }

        private void SetFieldNameLob(ref CodeTypeRequestParam p_objRequest, out int iLOB)
        {
            iLOB = 0;
            if (string.IsNullOrEmpty(p_objRequest.PayCol))
            {
                p_objRequest.PayCol = " ";
            }

            if (string.IsNullOrEmpty(p_objRequest.FieldName))
            {
                p_objRequest.FieldName = " ";
            }

            if (string.IsNullOrEmpty(p_objRequest.LOB))
            {
                p_objRequest.LOB = "";
            }
            else
            {
                iLOB = Conversion.ConvertStrToInteger(p_objRequest.LOB);
            }
        }

        /// <summary>
        /// Create Today Date.
        /// </summary>
        /// <param name="iMonthNow">Selected Month.</param>
        /// <param name="iDay">Selected Day.</param>
        /// <param name="sToday">Selected Today.</param>
        private void CreateTodayDate(int iMonthNow, int iDay, ref string sToday)
        {
            if (iMonthNow < 10)
            {
                sToday = sToday + "0" + iMonthNow.ToString();
            }
            else
            {
                sToday = sToday + iMonthNow.ToString();
            }

            if (iDay < 10)
            {
                sToday = sToday + "0" + iDay.ToString();
            }
            else
            {
                sToday = sToday + iDay.ToString();
            }
        }

        private long SetDeptEId(long p_lDeptEId, CodeTypeRequestParam p_objRequest)
        {
            if (p_lDeptEId == 0 && p_objRequest.EventId != "" && p_objRequest.EventId != "0")
            {
                int iEventId = Conversion.ConvertStrToInteger(p_objRequest.EventId);
                Dictionary<string, object> sqlParam = new Dictionary<string, object>();
                sqlParam.Add("p_EventId", iEventId);
                using (DbReader objRdr = DbFactory.ExecuteReader(this.m_sConnectionString, "SELECT DEPT_EID FROM EVENT WHERE EVENT_ID =~p_EventId~", sqlParam))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        long lDeptEId = Conversion.ConvertObjToInt64(objRdr["DEPT_EID"], this.m_iClientId);
                        if (lDeptEId > 0)
                        {
                            return lDeptEId;
                        }
                    }
                }
            }

            return p_lDeptEId;
        }

        private long SetClaimantEid(CodeTypeRequestParam p_objRequest)
        {
            if (!string.IsNullOrEmpty(p_objRequest.TransId))
            {
                Dictionary<string, object> sqlParam = new Dictionary<string, object>();
                sqlParam.Add("p_TransId", p_objRequest.TransId);
                using (DbReader objRdr = DbFactory.ExecuteReader(this.m_sConnectionString, "SELECT RESERVE_CURRENT.CLAIMANT_EID FROM FUNDS_TRANS_SPLIT,RESERVE_CURRENT WHERE TRANS_ID =~p_TransId~ AND FUNDS_TRANS_SPLIT.RC_ROW_ID=RESERVE_CURRENT.RC_ROW_ID ", sqlParam))
                {
                    if (objRdr != null && objRdr.Read())
                    {
                        return Conversion.ConvertObjToInt64(objRdr["CLAIMANT_EID"], this.m_iClientId);
                    }
                }
            }

            return 0;
        }

        private void SetTableName(ref string p_sTableName, ref string tmpTableName)
        {
            if ((p_sTableName.Length > 8) && p_sTableName.ToLower().Substring(0, 9).Equals("glossary_"))
            {
                tmpTableName = p_sTableName.ToLower();
                p_sTableName = "tempglossary_";
            }
        }

        /// <summary>
        ///  State Query.
        /// </summary>
        /// <param name="bOracleCaseInSensitive"> Oracle Case In Sensitive.</param>
        /// <param name="p_objRequest">CodeTypeRequestParam object.</param>
        /// <param name="sysSettings"> System Settings.</param>
        /// <param name="querySQL"> SQL query.</param>
        /// <param name="escapeSequence"> Escape Sequence.</param>
        /// <param name="objCache">Local Cache.</param>
        private void StatesQuery(bool bOracleCaseInSensitive, CodeTypeRequestParam p_objRequest, SysSettings sysSettings, StringBuilder querySQL, string escapeSequence, LocalCache objCache)
        {
            if (bOracleCaseInSensitive)
            {
                this.StateOracleCaseInSensitiveQuery(p_objRequest, sysSettings, querySQL, escapeSequence, objCache);
            }
            else
            {
                this.StateOracleCaseSensitiveQuery(p_objRequest, sysSettings, querySQL, escapeSequence, objCache);
            }

            if (!string.IsNullOrEmpty(p_objRequest.Filter))
            {
                querySQL.Append(" AND " + p_objRequest.Filter);
            }

            querySQL.Append(" ORDER BY STATES.STATE_ID ");
        }

        /// <summary>
        /// Coverage Group Query.
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="sessionClaimId"></param>
        /// <param name="querySQL"></param>
        /// <param name="escapeSequence"></param>
        /// <param name="sToday"></param>
        private void CoverageGroupQuery(CodeTypeRequestParam p_objRequest, int sessionClaimId, StringBuilder querySQL, string escapeSequence, string sToday)
        {
            string sDateOfPolicy = string.Empty;
            int iLangcode = 0;
            iLangcode = Conversion.ConvertStrToInteger(RMConfigurationManager.GetAppSetting(this.configuration, "RMABaseLangCodeWithCulture", this.m_iClientId, Conversion.ConvertStrToInteger(this.m_sLanguageCode), this.authToken).ToString().Split('|')[0]);
            if (sessionClaimId > 0 && !(string.IsNullOrEmpty(p_objRequest.SessionClaimId) || string.Compare(p_objRequest.SessionClaimId.Trim(), "undefined", true) == 0) && (string.Compare(p_objRequest.PolicyId, "0") != 0) && !string.IsNullOrEmpty(p_objRequest.PolicyId))
            {
                sDateOfPolicy = DbFactory.ExecuteAsType<string>(this.m_sConnectionString, string.Format("SELECT EFFECTIVE_DATE FROM POLICY WHERE POLICY_ID = {0}", p_objRequest.PolicyId));
            }

            querySQL.Length = 0;
            querySQL.Append(@" SELECT CG.COVERAGE_GROUP_ID, CG.COV_GROUP, CGT.GROUP_DESCRIPTION");
            querySQL.AppendFormat(" FROM COVERAGE_GROUP CG INNER JOIN COVERAGE_GROUP_TEXT CGT ON CG.COVERAGE_GROUP_ID = CGT.COVERAGE_GROUP_ID WHERE CGT.LANGUAGE_CODE = {0} AND CG.DELETED_FLAG !=-1 AND CG.COVERAGE_GROUP_ID > 0 ", iLangcode);

            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
            {
                querySQL.Append(" AND UPPER(CG.COV_GROUP) LIKE UPPER('" + p_objRequest.LookupString + "'" + escapeSequence + ") AND UPPER(CG.COV_GROUP) >= UPPER(~p_sIndex~)");
                this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
            }

            if (!string.IsNullOrEmpty(p_objRequest.Filter))
            {
                querySQL.Append(" AND " + p_objRequest.Filter);
            }

            querySQL.Append(" AND ((CG.TRIGGER_DATE_FIELD IS NULL) ");

            CodesHelper.TriggerDateCovGroup(sToday, "today", querySQL);

            if (!string.IsNullOrEmpty(p_objRequest.EventDate))
            {
                CodesHelper.TriggerDateCovGroup(p_objRequest.EventDate, "eventdate", querySQL);
            }

            if (!string.IsNullOrEmpty(p_objRequest.ClaimDate))
            {
                CodesHelper.TriggerDateCovGroup(p_objRequest.ClaimDate, "claimdate", querySQL);
            }

            if (!string.IsNullOrEmpty(sDateOfPolicy))
            {
                CodesHelper.TriggerDateCovGroup(sDateOfPolicy, "policydate", querySQL);
            }

            querySQL.Append(") ORDER BY CG.COV_GROUP");
        }

        private void CustRateQuery(StringBuilder querySQL, CodeTypeRequestParam p_objRequest)
        {
            querySQL.Append(@" SELECT RATE_TABLE_ID, EFFECTIVE_DATE, EXPIRATION_DATE, TABLE_NAME FROM CUST_RATE ");
            if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
            {
                querySQL.Append(" WHERE CUST_RATE.CUSTOMER_EID = " + p_objRequest.LOB);
            }
        }

        private void EventClaimQuery(string sToday, StringBuilder querySQL, CodeTypeRequestParam p_objRequest, string p_sTableName,
            bool p_bDescriptionSearch, string escapeSequence, bool bOracleCaseInSensitive, string sLookupTemp, bool m_bIsOracle, string sLookupDesc,
            SysSettings sysSettings, LocalCache objCache, long p_lDeptEId, long lFacEId, long lLocEId, long lDivEId, long lRegEId, long lOprEId, long lComEId, long lCliEId)
        {
            this.CodesTable = true;
            string[] sarrSplit;
            string[] sarrSplit1;
            string sLOBSQL = string.Empty;
            string sLimitsSQL = string.Empty;
            if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
            {
                sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
            }
            else
            {
                sLOBSQL = string.Empty;
            }

            if (p_objRequest.TypeLimits.Trim().Length > 0)
            {
                sarrSplit = p_objRequest.TypeLimits.Split('|');
                for (int i = 0; i < sarrSplit.Length; i++)
                {
                    sarrSplit1 = sarrSplit[i].Split(',');
                    if (Conversion.ConvertStrToBool(sarrSplit1[1]) == false)
                    {
                        sLimitsSQL = sLimitsSQL + "," + sarrSplit1[0];
                    }
                }

                if (sLimitsSQL.Trim().Length > 0)
                {
                    sLimitsSQL = " AND CODES.CODE_ID NOT IN (" + sLimitsSQL.Substring(2) + ") ";
                }
            }
            else
            {
                sLimitsSQL = string.Empty;
            }

            querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, C2.SHORT_CODE");

            querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
            querySQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME='" + p_sTableName.ToUpper() + "'");
            querySQL.Append(" AND GLOSSARY.TABLE_ID=CODES.TABLE_ID");
            querySQL.Append(" AND CODES.CODE_ID=CODES_TEXT.CODE_ID");
            querySQL.Append(" AND CODES_TEXT.LANGUAGE_CODE=1033");
            querySQL.Append(" AND  (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL)");

            CodesHelper.AppendSearchLobLimit(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, sLOBSQL, sLimitsSQL, bOracleCaseInSensitive, querySQL, sLookupTemp, m_bIsOracle, sLookupDesc, sysSettings, p_objRequest, this.sqlParameters);

            if (p_objRequest.IsIncident)
            {
                querySQL.Append(CodesHelper.DatafieldString);
            }

            this.AppendDeletedFlag(p_sTableName, p_objRequest, querySQL);

            if (p_lDeptEId > 0)
            {
                this.AppendOrghGroupDetailsQuery(querySQL, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);
            }
            else
            {
                this.AppendSearchTable(p_objRequest, querySQL);
            }

            this.EventClaimTriggerDateFilter(p_sTableName, p_objRequest, querySQL, sToday, objCache);

            querySQL.Append(" ORDER BY CODES.SHORT_CODE");
        }

        private void ClaimQuery(bool bOracleCaseInSensitive, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence)
        {
            querySQL.Append(" SELECT CLAIM_ID, CLAIM_NUMBER, NULL , NULL ");
            querySQL.Append(" FROM CLAIM");

            if (bOracleCaseInSensitive)
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" WHERE UPPER(CLAIM_NUMBER) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(CLAIM_NUMBER) >= ~p_sIndexupper~ ");
                    this.sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" WHERE CLAIM_NUMBER LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND CLAIM_NUMBER >= ~p_sIndex~ ");
                    this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }

            querySQL.Append(" ORDER BY CLAIM_ID ");
        }

        private void RecoveryQueryReserveType(bool bExcludeRecovery, bool bOnlyRecovery, StringBuilder querySQL)
        {
            if (bExcludeRecovery)
            {
                querySQL.Append(" AND CODES.RELATED_CODE_ID = CODES_MASTER_RES_TYPE.CODE_ID AND CODES_MASTER_RES_TYPE.SHORT_CODE <> 'R' ");
            }
            else if (bOnlyRecovery)
            {
                querySQL.Append(" AND CODES.RELATED_CODE_ID = CODES_MASTER_RES_TYPE.CODE_ID AND CODES_MASTER_RES_TYPE.SHORT_CODE = 'R' ");
            }
        }

        private void ExcludeRecoveryReserves(CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (p_objRequest.ExcludeRecoveryReserves)
            {
                querySQL.Append(" AND CODES.RELATED_CODE_ID != (SELECT CODES.CODE_ID FROM CODES_TEXT INNER JOIN CODES ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES_TEXT.SHORT_CODE = 'R' AND CODES.TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'MASTER_RESERVE'))");
            }

            if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
            {
                querySQL.Append(" AND (CODES.LINE_OF_BUS_CODE = ~p_sLOB_ER~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ");
                this.sqlParameters.Add("p_sLOB_ER", p_objRequest.LOB);
            }
        }

        private void TransTypeLOBQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (p_objRequest.LOB.Trim() != "")
            {
                querySQL.Append(" AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ");
                this.sqlParameters.Add("p_sLOB", p_objRequest.LOB);
            }
        }

        private void TransTypeResFilterQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, SysSettings sysSettings, bool bIsFirstFinal, FinancialData objFinancialData)
        {
            long lPolCvgRoWId = 0;
            if (sysSettings.UseResFilter == false && bIsFirstFinal)
            {
                string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                using (DbConnection objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                {
                    objConn.Open();
                    this.iPolSystemId = objConn.ExecuteInt(sPolSql);

                    string sSQLCovg = this.PolicyCoverageQuery(this.iPolSystemId, p_objRequest);
                    lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                }

                if (objFinancialData != null && !objFinancialData.FinancialKey.ReserveSubTypeCode)
                {
                    querySQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT ");
                    querySQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                    querySQL.Append(" WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid);
                    querySQL.Append("AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                }
            }
        }

        private void AppendOrghGroupDetailsQuery(StringBuilder querySQL, long p_lDeptEId, long lFacEId, long lLocEId, long lDivEId, long lRegEId, long lOprEId, long lComEId, long lCliEId)
        {
            if (p_lDeptEId > 0)
            {
                querySQL.Append(" AND (CODES.ORG_GROUP_EID=" + p_lDeptEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lFacEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lLocEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lDivEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lRegEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lOprEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lComEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID=" + lCliEId);
                querySQL.Append(" OR CODES.ORG_GROUP_EID IS NULL ");
                querySQL.Append(" OR CODES.ORG_GROUP_EID=0) ");
            }
        }

        private void RemoveFromQuery(StringBuilder querySQL)
        {
            if (querySQL.ToString().Substring(querySQL.Length - 2, 1) == ")")
            {
                querySQL.Remove(querySQL.Length - 2, 1);
            }
        }

        private void TransTypeSessionClaimQuery(int sessionClaimId, CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (sessionClaimId <= 0 || string.IsNullOrEmpty(p_objRequest.SessionClaimId) || p_objRequest.SessionClaimId.ToLower().Trim() == "undefined")
            {
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT')");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM')");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE'))");
            }
            else
            {
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "'))");
            }
        }

        private void ParentCodeIDQuery(ref CodeTypeRequestParam p_objRequest, StringBuilder querySQL, ref int DedTransType, ref bool DedTransTrue)
        {
            if (string.IsNullOrEmpty(p_objRequest.ParentCodeID) && !string.IsNullOrEmpty(p_objRequest.RcRowId))
            {
                p_objRequest.ParentCodeID = this.Helper.GetResTypeCodeId(p_objRequest.RcRowId);
            }

            if ((p_objRequest.ParentCodeID != "") && (p_objRequest.ParentCodeID != null) && (p_objRequest.ParentCodeID != "0"))
            {
                querySQL.Append(" AND CODES.RELATED_CODE_ID= " + p_objRequest.ParentCodeID);
            }

            if (p_objRequest.Filter == "CODES.RELATED_CODE_ID IN(dedtranstype)")
            {
                DedTransType = Convert.ToInt32(DbFactory.ExecuteScalar(this.m_sConnectionString, "SELECT DISTINCT DED_TRANS_TYPE_CODE FROM DED_RESERVE_MAPPING WHERE DED_RESERVE_TYPE_CODE=" + p_objRequest.ParentCodeID));
                DedTransTrue = true;
            }
        }

        private void SplitTransFilterQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName)
        {
            if (!string.IsNullOrEmpty(p_objRequest.Filter))
            {
                if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1)
                {
                    int index = p_objRequest.Filter.LastIndexOf("IN");
                    string sTemp = p_objRequest.Filter.Substring(index + 2);
                    if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                    {
                        p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                    }

                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
                else if (p_objRequest.Filter == "ReserveTranstypeAml")
                {
                    querySQL.Clear();
                    querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,CODES.SHORT_CODE ");
                    querySQL.Append(" FROM CODES,CODES_TEXT,GLOSSARY ");
                    querySQL.Append(" WHERE CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.TABLE_ID = GLOSSARY.TABLE_ID ");
                    querySQL.Append(" AND GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");
                    querySQL.Append(" AND CODES.DELETED_FLAG != -1 ");
                    querySQL.Append(" AND CODES.RELATED_CODE_ID=" + p_objRequest.ParentCodeID);
                }
                else
                {
                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
            }

            if (!string.IsNullOrEmpty(p_objRequest.RelatedCodeId))
            {
                querySQL.Append(" AND (CODES.RELATED_CODE_ID IN(" + p_objRequest.RelatedCodeId + "))");
            }
        }

        private void AppendTriggerFields(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, int sessionClaimId)
        {
            if (querySQL.ToString().Substring(querySQL.Length - 2, 1) == ")")
            {
                querySQL.Remove(querySQL.Length - 2, 1);
            }

            if (sessionClaimId <= 0 || string.IsNullOrEmpty(p_objRequest.SessionClaimId))
            {
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT')");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM')");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE'))");
            }
            else
            {
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");

                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "'))");
            }
        }

        private void ReserveTypeQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence, bool p_bDescriptionSearch, string sLookupTemp, string sLookupDesc,
                                            bool bOracleCaseInSensitive, SysSettings sysSettings, string p_sTableName, LocalCache objCache, int iLOB, ColLobSettings objColLobSettings,
                                            DbConnection objConn, int sessionClaimId, long p_lDeptEId, long lFacEId, long lLocEId, long lDivEId, long lRegEId, long lOprEId, long lComEId, long lCliEId,
                                            string sToday, FinancialData objFinancialData, long lClaimantEid)
        {
            this.sqlParameters.Clear();

            this.Helper.GetFundSplitData(Conversion.ConvertStrToInteger(p_objRequest.TransId), p_objRequest);
            bool bIsFirstFinal = Conversion.CastToType<bool>(p_objRequest.IsFFPmt, out _);

            this.ExcludeRecoveryParam(ref p_objRequest, bIsFirstFinal, out bool bExcludeRecovery, out bool bOnlyRecovery);

            this.CodesTable = true;
            querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC, REL_COD.SHORT_CODE RCODE ");
            this.RecoveryQuery(bExcludeRecovery, bOnlyRecovery, querySQL);

            querySQL.Append(" LEFT OUTER JOIN CODES REL_COD ON CODES.RELATED_CODE_ID = REL_COD.CODE_ID ");
            querySQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = '" + p_sTableName.ToUpper() + "' ");
            this.IncidentQuery(p_objRequest.IsIncident, querySQL);

            this.AppendFormNameQuery(ref p_objRequest, p_sTableName, querySQL, objCache);

            this.AppendSplitTxnTypeFilterQurey(ref p_objRequest, iLOB, querySQL, objColLobSettings);

            this.SkipLobCheck(p_objRequest, querySQL, objCache, objConn, objColLobSettings, sessionClaimId, bIsFirstFinal, lClaimantEid);

            this.FirstFinalQuery(bIsFirstFinal, p_objRequest, querySQL, objConn, objFinancialData);

            querySQL.Append(" AND GLOSSARY.TABLE_ID = CODES.TABLE_ID ");
            querySQL.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID ");
            querySQL.Append(" AND CODES_TEXT.LANGUAGE_CODE = 1033 ");
            querySQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL) ");

            this.RecoveryQueryReserveType(bExcludeRecovery, bOnlyRecovery, querySQL);

            CodesHelper.AppendSearchString(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, querySQL, sLookupTemp, sLookupDesc, bOracleCaseInSensitive, this.m_bIsOracle, sysSettings, p_objRequest, this.sqlParameters);

            this.ExcludeRecoveryReserves(p_objRequest, querySQL);

            this.AppendOrghGroupDetailsQuery(querySQL, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);

            CodesHelper.EvaluateTriggerDatesFunds(querySQL, p_objRequest, sToday, p_objRequest.SessionClaimId, this.sqlParameters);

            this.AppendTriggerFields(p_objRequest, querySQL, sessionClaimId);

            if (!string.IsNullOrEmpty(p_objRequest.Filter))
            {
                if (this.IsInORFilter(p_objRequest))
                {
                    int index = p_objRequest.Filter.LastIndexOf("IN");
                    string sTemp = p_objRequest.Filter.Substring(index + 2);
                    if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                    {
                        p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                    }

                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
                else
                {
                    querySQL.Append(" AND " + p_objRequest.Filter);
                }

                if (p_objRequest.SkipLobCheck)
                {
                    querySQL.Append(" ");
                }
                else
                {
                    querySQL.Append(" AND Codes.CODE_ID IN(select RESERVE_TYPE_CODE from Sys_lob_reserves where LINE_OF_BUS_CODE=~p_sLOB~) ");
                    this.sqlParameters.Add("p_sLOB", p_objRequest.LOB);
                }
            }

            if (!string.IsNullOrEmpty(p_objRequest.RelatedCodeId))
            {
                querySQL.Append(" AND (CODES.RELATED_CODE_ID IN(" + p_objRequest.RelatedCodeId + "))");
            }
        }

        private bool IsInORFilter(CodeTypeRequestParam p_objRequest)
        {
            return p_objRequest.Filter.ToUpper().IndexOf("IN") > -1 && !(p_objRequest.Filter.ToUpper().IndexOf("LIKE") > -1);
        }

        private void ExcludeRecoveryParam(ref CodeTypeRequestParam p_objRequest, bool bIsFirstFinal, out bool bExcludeRecovery, out bool bOnlyRecovery)
        {
            bExcludeRecovery = false;
            bOnlyRecovery = false;

            if (((!string.IsNullOrEmpty(p_objRequest.Filter)) && (p_objRequest.Filter.Equals("LOBRSVMLTCD") || p_objRequest.Filter.Equals("LOBINCRMLTCD"))) || (p_objRequest.PayCol.Equals("payment") && bIsFirstFinal))
            {
                bExcludeRecovery = true;
                p_objRequest.Filter = string.Empty;
            }

            if (p_objRequest.PayCol.Equals("collection") && bIsFirstFinal)
            {
                bOnlyRecovery = true;
            }
        }

        private void RecoveryQuery(bool bExcludeRecovery, bool bOnlyRecovery, StringBuilder querySQL)
        {
            if (bExcludeRecovery || bOnlyRecovery)
            {
                querySQL.Append(" FROM CODES_TEXT,GLOSSARY, CODES CODES_MASTER_RES_TYPE, CODES ");
            }
            else
            {
                querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES ");
            }
        }

        private void IncidentQuery(bool isIncident, StringBuilder querySQL)
        {
            if (isIncident)
            {
                querySQL.Append(CodesHelper.DatafieldString);
            }
        }

        private void AppendFormNameQuery(ref CodeTypeRequestParam p_objRequest, string p_sTableName, StringBuilder querySQL, LocalCache objCache)
        {
            if (p_sTableName.ToUpper().Equals("RESERVE_TYPE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToUpper() == "RESERVE_TYPE_DED_FILTER")
            {
                querySQL.Append("AND CODES.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID  NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R'))");
                p_objRequest.Filter = string.Empty;
            }
            else if (p_objRequest.FormName.ToUpper().Equals("LOBPARAMETERS") && p_sTableName.ToUpper().Equals("RESERVE_TYPE") && p_objRequest.FieldName == "lstMedicalReserveTypes_multicode")
            {
                querySQL.Append(string.Format("AND CODES.RELATED_CODE_ID = {0} ", objCache.GetCodeId("E", "MASTER_RESERVE")));
            }
        }

        private void AppendSplitTxnTypeFilterQurey(ref CodeTypeRequestParam p_objRequest, int iLOB, StringBuilder querySQL, ColLobSettings objColLobSettings)
        {
            if ((!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter == "Split_Trans_Type")
            {
                if (iLOB > 0)
                {
                    if (objColLobSettings[iLOB].PreventCollectionAllReserve == -1)
                    {
                        querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')) ");
                    }
                    else if (objColLobSettings[iLOB].PreventCollectionPerReserve == -1)
                    {
                        if (!string.IsNullOrEmpty(p_objRequest.LOB))
                        {
                            querySQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.LOB + ")");
                        }

                        querySQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RES_TYPE_CODE FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE = " + p_objRequest.LOB + ")");
                    }
                }

                p_objRequest.Filter = string.Empty;
            }
        }

        private void SplitTransTypeFilterQuery(ref CodeTypeRequestParam p_objRequest, int iLOB, StringBuilder querySQL, ColLobSettings objColLobSettings)
        {
            if ((!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter == "Split_Trans_Type")
            {
                if (iLOB > 0)
                {
                    if (objColLobSettings[iLOB].PreventCollectionAllReserve == -1)
                    {
                        querySQL.Append(" AND C2.CODE_ID IN (SELECT CODE_ID FROM CODES WHERE CODES.RELATED_CODE_ID IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')) ");
                    }
                    else if (objColLobSettings[iLOB].PreventCollectionPerReserve == -1)
                    {
                        querySQL.Append(" AND C2.CODE_ID NOT IN (SELECT RES_TYPE_CODE FROM SYS_RES_COLL_NOT_ALLOWED WHERE LINE_OF_BUS_CODE = " + p_objRequest.LOB + ")");
                    }
                }

                p_objRequest.Filter = string.Empty;
            }
        }

        private void TransTypeSkipLobCheck(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, LocalCache objCache, int iLOB, int sessionClaimId)
        {
            if (p_objRequest.SkipLobCheck)
            {
                querySQL.Append(" ");
            }
            else
            {
                string sTableID = string.Empty;
                string sPolSql = string.Empty;
                string sClaimChkSql = string.Empty;
                string sGetReserveExternalSql = string.Empty;
                string sPolicySystemCode = string.Empty;
                int iIncludeClaimType = Int32.MinValue;

                if (objCache == null)
                {
                    objCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                }

                sTableID = objCache.GetTableId("RESERVE_TYPE").ToString();

                if (!string.IsNullOrEmpty(p_objRequest.PolicyId))
                {
                    sPolSql = "SELECT POLICY.POLICY_SYSTEM_ID, POLICY_X_WEB.POLICY_SYSTEM_CODE FROM POLICY, POLICY_X_WEB";
                    sPolSql = sPolSql + " WHERE POLICY_ID=" + p_objRequest.PolicyId + " AND POLICY_X_WEB.POLICY_SYSTEM_ID=POLICY.POLICY_SYSTEM_ID";
                    using (DbConnection objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                    {
                        objConn.Open();

                        using (DbReader objRdr = objConn.ExecuteReader(sPolSql))
                        {
                            if (objRdr != null && objRdr.Read())
                            {
                                iPolSystemId = Conversion.ConvertObjToInt(objRdr["POLICY_SYSTEM_ID"], m_iClientId);
                                sPolicySystemCode = Conversion.ConvertObjToStr(objRdr["POLICY_SYSTEM_CODE"]);
                            }
                        }

                        if (iPolSystemId > 0)
                        {
                            sClaimChkSql = "SELECT INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES WHERE RMX_TABLE_ID = " + sTableID + " AND POLICY_SYSTEM_TYPE_ID = " + sPolicySystemCode.Trim();
                            iIncludeClaimType = objConn.ExecuteInt(sClaimChkSql);
                        }
                    }
                }

                ColLobSettings objColLobSettings = new ColLobSettings(this.m_sConnectionString, this.m_iClientId);
                this.TransTypeColLobSettingsQuery(p_objRequest, querySQL, objColLobSettings, iLOB, iIncludeClaimType, sTableID, sessionClaimId);
            }
        }

        private void TransTypeColLobSettingsQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, ColLobSettings objColLobSettings, int iLOB, int iIncludeClaimType, string sTableID, int sessionClaimId)
        {
            if (objColLobSettings[iLOB] is object)
            {
                if (objColLobSettings[iLOB].ResByClmType && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
                {
                    int iClaimTypeCode = 0;
                    using (DbConnection objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                    {
                        objConn.Open();
                        iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                    }

                    if (!iClaimTypeCode.Equals(default(int)))
                    {
                        querySQL.AppendFormat(" AND C2.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE= {0} AND CLAIM_TYPE_CODE = {1})", p_objRequest.LOB, iClaimTypeCode);
                    }
                }
                else if (Conversion.ConvertStrToInteger(p_objRequest.LOB) > 0)
                {
                    querySQL.Append(" AND C2.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.LOB + ")");
                }

                this.TransTypeResByClmType(p_objRequest, querySQL, objColLobSettings, iIncludeClaimType, sessionClaimId, iLOB, sTableID);
            }
        }

        private void TransTypeResByClmType(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, ColLobSettings objColLobSettings, int iIncludeClaimType, int sessionClaimId, int iLOB, string sTableID)
        {
            if (objColLobSettings[iLOB].ResByClmType == false && iIncludeClaimType == 1 && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
            {
                using (DbReader objRdr = DbFactory.GetDbReader(m_sConnectionString, "SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId))
                {
                    if (objRdr.Read())
                    {
                        int iClaimTypeCode = 0;
                        iClaimTypeCode = objRdr.GetInt("CLAIM_TYPE_CODE");
                        querySQL.Append(" AND C2.CODE_ID IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + iPolSystemId.ToString() + " AND CLAIM_TYPE_CODE = " + iClaimTypeCode + " AND RMX_TABLE_ID = " + sTableID + ")");
                    }
                }
            }
        }

        private void TransTypePolicy(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, SysSettings sysSettings, bool bIsFirstFinal, long lClaimantEid)
        {
            if (!sysSettings.UseResFilter && !bIsFirstFinal && !string.IsNullOrEmpty(p_objRequest.PolUnitRowId))
            {
                querySQL.Append(" AND C2.CODE_ID IN (SELECT DISTINCT(RESERVE_TYPE_CODE) ");
                querySQL.Append(" FROM RESERVE_CURRENT ");
                querySQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                querySQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID ");
                querySQL.Append(" WHERE POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId);
                querySQL.Append(" AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId);
                querySQL.Append(" AND POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE =" + p_objRequest.CovTypeCodeId);
                querySQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId);
                querySQL.Append(" AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
            }
        }

        private void SkipLobCheck(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, LocalCache objCache, DbConnection objConn, ColLobSettings objColLobSettings, int sessionClaimId,
            bool bIsFirstFinal, long lClaimantEid)
        {
            if (p_objRequest.SkipLobCheck)
            {
                querySQL.Append(" ");
            }
            else
            {
                string sTableID = string.Empty;
                string sGetReserveExternalSql = string.Empty;
                int iIncludeClaimType = Int32.MinValue;
                this.PolicyQuery(p_objRequest, objConn, objCache, out sTableID, out iIncludeClaimType);
                this.SessionClaimIdQuery(p_objRequest, sessionClaimId, objConn, querySQL);
                this.ClaimTypeCodeQuery(p_objRequest, iIncludeClaimType, sessionClaimId, objConn, querySQL, sTableID);
                this.PolicyQueryFirstFinal(p_objRequest, bIsFirstFinal, querySQL, lClaimantEid);
            }
        }

        private void PolicyQuery(CodeTypeRequestParam p_objRequest, DbConnection objConn, LocalCache objCache, out string sTableID, out int iIncludeClaimType)
        {
            iIncludeClaimType = Int32.MinValue;
            sTableID = string.Empty;
            if (Conversion.ConvertStrToInteger(p_objRequest.PolicyId) > 0)
            {
                string sPolSql = string.Empty;
                string sClaimChkSql = string.Empty;
                string sPolicySystemCd = string.Empty;
                if (objCache == null)
                {
                    objCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                }

                sTableID = objCache.GetTableId("RESERVE_TYPE").ToString();

                sPolSql = "SELECT POLICY.POLICY_SYSTEM_ID, POLICY_X_WEB.POLICY_SYSTEM_CODE FROM POLICY, POLICY_X_WEB";
                sPolSql = sPolSql + " WHERE POLICY_ID=" + p_objRequest.PolicyId + " AND POLICY_X_WEB.POLICY_SYSTEM_ID=POLICY.POLICY_SYSTEM_ID";
                using (objConn = DbFactory.GetDbConnection(this.m_sConnectionString))
                {
                    objConn.Open();
                    using (DbReader objRdr = objConn.ExecuteReader(sPolSql))
                    {
                        if (objRdr.Read())
                        {
                            this.iPolSystemId = Conversion.ConvertObjToInt(objRdr["POLICY_SYSTEM_ID"], this.m_iClientId);
                            sPolicySystemCd = Conversion.ConvertObjToStr(objRdr["POLICY_SYSTEM_CODE"]);
                        }
                    }

                    if (iPolSystemId > 0)
                    {
                        sClaimChkSql = "SELECT INCLUDE_CLAIM_TYPE FROM PS_MAP_TABLES WHERE RMX_TABLE_ID = " + sTableID + " AND POLICY_SYSTEM_TYPE_ID =" + sPolicySystemCd;
                        iIncludeClaimType = objConn.ExecuteInt(sClaimChkSql);
                    }
                }
            }
        }

        private void SessionClaimIdQuery(CodeTypeRequestParam p_objRequest, int sessionClaimId, DbConnection objConn, StringBuilder querySQL)
        {
            if (sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
            {
                int iClaimTypeCode = 0;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                }

                querySQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_CLM_TYPE_RES WHERE LINE_OF_BUS_CODE=" + p_objRequest.LOB + " AND CLAIM_TYPE_CODE =" + iClaimTypeCode + ")");
            }
            else
            {
                if (!string.IsNullOrEmpty(p_objRequest.LOB))
                {
                    querySQL.Append(" AND CODES.CODE_ID IN(SELECT RESERVE_TYPE_CODE FROM SYS_LOB_RESERVES WHERE LINE_OF_BUS_CODE=" + p_objRequest.LOB + ")");
                }
            }
        }

        private void PolicyQueryFirstFinal(CodeTypeRequestParam p_objRequest, bool bIsFirstFinal, StringBuilder querySQL, long lClaimantEid)
        {
            if ((string.Compare(p_objRequest.PolicyId, "0") != 0) && !string.IsNullOrEmpty(p_objRequest.PolicyId) && !bIsFirstFinal)
            {
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(RESERVE_TYPE_CODE) ");
                querySQL.Append(" FROM RESERVE_CURRENT ");
                querySQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                querySQL.Append(" INNER JOIN POLICY_X_CVG_TYPE ON COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID ");
                querySQL.Append(" WHERE POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId);
                querySQL.Append(" AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId);
                querySQL.Append(" AND POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE =" + p_objRequest.CovTypeCodeId);
                querySQL.Append(" AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId);
                querySQL.Append(" AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
            }
        }

        private void ClaimTypeCodeQuery(CodeTypeRequestParam p_objRequest, int iIncludeClaimType, int sessionClaimId, DbConnection objConn, StringBuilder querySQL, string sTableID)
        {
            if (iIncludeClaimType == 1 && sessionClaimId > 0 && (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)))
            {
                int iClaimTypeCode = 0;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    iClaimTypeCode = objConn.ExecuteInt("SELECT CLAIM_TYPE_CODE FROM CLAIM WHERE CLAIM_ID = " + sessionClaimId);
                }

                querySQL.Append(" AND CODES.CODE_ID IN (SELECT RMX_CODE_ID FROM POLICY_CODE_MAPPING WHERE POLICY_SYSTEM_ID = " + iPolSystemId.ToString() + " AND CLAIM_TYPE_CODE = " + iClaimTypeCode + " AND RMX_TABLE_ID = " + sTableID + ")");
            }
        }

        private void FirstFinalQuery(bool bIsFirstFinal, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, DbConnection objConn, FinancialData objFinancialData)
        {
            if (bIsFirstFinal)
            {
                long lPolCvgRoWId = 0;
                string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    iPolSystemId = objConn.ExecuteInt(sPolSql);
                    string sSQLCovg = string.Empty;
                    sSQLCovg = PolicyCoverageQuery(iPolSystemId, p_objRequest);

                    lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                }

                if (objFinancialData != null && !objFinancialData.FinancialKey.ReserveSubTypeCode)
                {
                    querySQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_TYPE_CODE FROM RESERVE_CURRENT ");
                    querySQL.Append(" INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID ");
                    querySQL.Append(" WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid);
                    querySQL.Append("AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                }
            }
        }

        private string PolicyCoverageQuery(int iPolSystemId, CodeTypeRequestParam p_objRequest)
        {
            string sSQLCovg = "SELECT POLCVG_ROW_ID from POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " and COVERAGE_TYPE_CODE = " + p_objRequest.CovTypeCodeId;
            if (iPolSystemId > 0)
            {
                if (!string.IsNullOrEmpty(p_objRequest.CovgSeqNum))
                {
                    sSQLCovg = string.Concat(sSQLCovg, " AND CVG_SEQUENCE_NO = '" + p_objRequest.CovgSeqNum + "'");
                }

                if (!string.IsNullOrEmpty(p_objRequest.TransSeqNum))
                {
                    sSQLCovg = string.Concat(sSQLCovg, " AND TRANS_SEQ_NO = '" + p_objRequest.TransSeqNum + "'");
                }

                if (!string.IsNullOrEmpty(p_objRequest.CoverageKey))
                {
                    sSQLCovg = string.Concat(sSQLCovg, " AND COVERAGE_KEY = '" + p_objRequest.CoverageKey + "'");
                }
            }

            return sSQLCovg;
        }

        private void ReserveSubTypeQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence, bool p_bDescriptionSearch, string sLookupTemp, string sLookupDesc,
                                     bool bOracleCaseInSensitive, SysSettings sysSettings)
        {
            CodesHelper.AppendSearchString(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, querySQL,
                sLookupTemp, sLookupDesc, bOracleCaseInSensitive, m_bIsOracle, sysSettings, p_objRequest, this.sqlParameters);

            if (p_objRequest.IsIncident)
            {
                querySQL.Append(CodesHelper.DatafieldString);
            }

            if (!string.IsNullOrEmpty(p_objRequest.Filter))
            {
                if (p_objRequest.Filter.ToUpper().IndexOf("IN") > -1)
                {
                    int index = p_objRequest.Filter.LastIndexOf("IN");
                    string sTemp = p_objRequest.Filter.Substring(index + 2);
                    if (!(sTemp.IndexOf("(") > -1 && sTemp.IndexOf(")") > -1))
                    {
                        p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp + ")");
                    }

                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
                else if (p_objRequest.Filter == "ReserveSubTypeAml")
                {
                    querySQL.Append(" AND CODES.RELATED_CODE_ID =" + p_objRequest.ParentCodeID);
                }
                else
                {
                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
            }

            if (!string.IsNullOrEmpty(p_objRequest.RelatedCodeId))
            {
                querySQL.Append(" AND (CODES.RELATED_CODE_ID IN(" + p_objRequest.RelatedCodeId + "))");
            }

            if (!string.IsNullOrEmpty(p_objRequest.ParentCodeID) && string.Equals(p_objRequest.FieldName, "ReserveSubTypeCodeXyb", StringComparison.InvariantCultureIgnoreCase) && string.Equals(p_objRequest.FormName, "generalsystemparameter", StringComparison.InvariantCultureIgnoreCase))
            {
                querySQL.Append(" AND CODES.RELATED_CODE_ID =" + p_objRequest.ParentCodeID);
            }
        }

        private void EntityQuery(bool bIsMobileAdjuster, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string sysTableName)
        {
            if (bIsMobileAdjuster)
            {
                querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                querySQL.Append("GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
            }
            else
            {
                if (string.Compare(p_objRequest.FormName, "TableField", true) == 0 && sysTableName == "PI_SUPP")
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =7 ");
                    querySQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                }
                else
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE = 4 ");
                    querySQL.Append("OR GLOSSARY_TYPE_CODE = 5 OR GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                }
            }
        }

        private void OrghQuery(bool bIsMobileAdjuster, CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (bIsMobileAdjuster)
            {
                querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                querySQL.Append("GLOSSARY_TYPE_CODE =5 ORDER BY SYSTEM_TABLE_NAME");
            }
            else
            {
                if (string.Compare(p_objRequest.FormName, "TableField", true) == 0)
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =5 ");
                    querySQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                }
                else
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =5 ");
                    querySQL.Append("or GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                }
            }
        }

        private void CustomHierarchyQuery(bool bIsMobileAdjuster, CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (bIsMobileAdjuster)
            {
                querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE ");
                querySQL.Append("GLOSSARY_TYPE_CODE =11 ORDER BY SYSTEM_TABLE_NAME");
            }
            else
            {
                if (string.Compare(p_objRequest.FormName, "TableField", true) == 0)
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =11 ");
                    querySQL.Append("ORDER BY SYSTEM_TABLE_NAME");
                }
                else
                {
                    querySQL.Append("SELECT TABLE_ID, SYSTEM_TABLE_NAME FROM GLOSSARY WHERE GLOSSARY_TYPE_CODE =11 ");
                    querySQL.Append("or GLOSSARY_TYPE_CODE =7 ORDER BY SYSTEM_TABLE_NAME");
                }
            }
        }

        /// <summary>
        /// AppendSys Users LookupQuery.
        /// </summary>
        /// <param name="bOracleCaseInSensitive"></param>
        /// <param name="p_objRequest"></param>
        /// <param name="querySQL"></param>
        /// <param name="escapeSequence"></param>
        private void AppendSysUsersLookupQuery(bool bOracleCaseInSensitive, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence)
        {
            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
            {
                if (bOracleCaseInSensitive)
                {
                    querySQL.Append(" AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString.Replace("%", "*") + "'" + escapeSequence + ")");
                }
                else
                {
                    querySQL.Append(" AND (USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " OR USER_DETAILS_TABLE.LOGIN_NAME LIKE '" + p_objRequest.LookupString.Replace("%", "*") + "'" + escapeSequence + ")");
                    querySQL.Append(" AND USER_DETAILS_TABLE.LOGIN_NAME >= ~p_sIndex~");
                    this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
        }

        private void AppendDeletedFlag(string p_sTableName, CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (!(p_sTableName.ToLower().Equals("event_type") && p_objRequest.FormName.ToLower().Equals("userprivileges")))
            {
                querySQL.Append(" AND (CODES.DELETED_FLAG = 0 OR CODES.DELETED_FLAG IS NULL)");
            }
        }

        private void EventClaimTriggerDateFilter(string p_sTableName, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string sToday, LocalCache objCache)
        {
            if (!(p_sTableName.ToLower().Equals("event_type") && p_objRequest.FormName.ToLower().Equals("userprivileges")))
            {
                CodesHelper.EvaluateTriggerDatesClaimEvent(querySQL, p_objRequest, sToday, p_objRequest.SessionClaimId, this.sqlParameters);
            }

            if (p_objRequest.Filter != "")
            {
                querySQL.Append(" AND " + p_objRequest.Filter);
            }

            if (!string.IsNullOrEmpty(p_objRequest.PolicyLOB) && (Conversion.ConvertStrToInteger(p_objRequest.PolicyLOB) > 0) && string.Equals(p_sTableName, "CLAIM_TYPE", StringComparison.InvariantCultureIgnoreCase) &&
                (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimva", StringComparison.InvariantCultureIgnoreCase) ||
                string.Equals(p_objRequest.FormName, "claimdi", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimpc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
            {
                objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 = " + p_objRequest.PolicyLOB + " AND REL_TYPE_CODE = " + objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG =0)");
            }
        }

        private void AppendSearchTable(CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (p_objRequest.Title != "Search" && p_objRequest.FormName != "TableField" && p_objRequest.FormName != "search" && !p_objRequest.FormName.ToLower().Equals("userprivileges"))
            {
                querySQL.Append(" AND (CODES.ORG_GROUP_EID IS NULL ");
                querySQL.Append(" OR CODES.ORG_GROUP_EID=0) ");
            }
        }

        /// <summary>
        /// State Oracle CaseInSensitive Query.
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="sysSettings"></param>
        /// <param name="querySQL"></param>
        /// <param name="escapeSequence"></param>
        /// <param name="objCache"></param>

        private void StateOracleCaseInSensitiveQuery(CodeTypeRequestParam p_objRequest, SysSettings sysSettings, StringBuilder querySQL, string escapeSequence, LocalCache objCache)
        {
            if (string.IsNullOrEmpty(p_objRequest.CountryID))
            {
                this.StateCountryCaseInSensitiveQuery(sysSettings, p_objRequest, querySQL, escapeSequence);
            }
            else
            {
                if (sysSettings.SearchCodeDescription == 0)
                {
                    querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE UPPER(COUNTRY_ID) = '" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                    {
                        querySQL.Append(" AND UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~");
                        this.sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                    }
                }
                else
                {
                    querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE UPPER(COUNTRY_ID) = '" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                }

                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" AND ((UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~) OR (UPPER(STATE_NAME) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                    this.sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
            }
        }

        /// <summary>
        /// State Oracle Case SensitiveQuery.
        /// </summary>
        /// <param name="p_objRequest"></param>
        /// <param name="sysSettings"></param>
        /// <param name="querySQL"></param>
        /// <param name="escapeSequence"></param>
        /// <param name="objCache"></param>
        private void StateOracleCaseSensitiveQuery(CodeTypeRequestParam p_objRequest, SysSettings sysSettings, StringBuilder querySQL, string escapeSequence, LocalCache objCache)
        {
            if (string.IsNullOrEmpty(p_objRequest.CountryID))
            {
                this.StateCountryCaseSensitiveQuery(sysSettings, p_objRequest, querySQL, escapeSequence);
            }
            else
            {
                if (sysSettings.SearchCodeDescription == 0)
                {
                    querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES  WHERE  COUNTRY_ID ='" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                    {
                        querySQL.Append(" AND STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~");
                        this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                    }
                }
                else
                {
                    querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES  WHERE  COUNTRY_ID ='" + objCache.GetShortCode(Convert.ToInt32(p_objRequest.CountryID)).ToUpper() + "' AND (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL )");
                    if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                    {
                        querySQL.Append(" AND ((STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~ ) OR (STATE_NAME like '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                        this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                    }
                }
            }
        }

        private void StateCountryCaseSensitiveQuery(SysSettings sysSettings, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence)
        {
            querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL ) AND STATE_ROW_ID > 0 ");
            if (sysSettings.SearchCodeDescription == 0)
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" AND STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~");
                    this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" AND ((STATE_ID LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND STATE_ID >= ~p_sIndex~ ) OR (STATE_NAME like '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                    this.sqlParameters.Add("p_sIndex", p_objRequest.Index);
                }
            }
        }

        private void StateCountryCaseInSensitiveQuery(SysSettings sysSettings, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string escapeSequence)
        {
            querySQL.Append("SELECT STATE_ROW_ID, STATE_ID, STATE_NAME STATENAME,COUNTRY_ID FROM STATES WHERE (DELETED_FLAG = 0 OR DELETED_FLAG IS NULL ) AND STATE_ROW_ID > 0 ");
            if (sysSettings.SearchCodeDescription == 0)
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" AND UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~");
                    this.sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    querySQL.Append(" AND ((UPPER(STATE_ID) LIKE '" + p_objRequest.LookupString + "'" + escapeSequence + " AND UPPER(STATE_ID) >= ~p_sIndexupper~) OR (UPPER(STATE_NAME) LIKE '%" + p_objRequest.LookupString + "'" + escapeSequence + "))");
                    this.sqlParameters.Add("p_sIndexupper", p_objRequest.Index.ToUpper());
                }
            }
        }

        private void AmaliRecoveryReserve(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, bool p_bDescriptionSearch, string escapeSequence, string sLookupTemp, string sLookupDesc, bool bOracleCaseInSensitive, SysSettings sysSettings)
        {
            if (p_objRequest.Filter.ToUpper() == "AMALIRECOVERYRESERVE")
            {
                querySQL.Clear();

                querySQL.Append(" SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.SHORT_CODE FROM CODES_TEXT");
                querySQL.Append(" LEFT OUTER JOIN CODES ON CODES.CODE_ID = CODES_TEXT.CODE_ID");
                querySQL.Append(" LEFT OUTER JOIN GLOSSARY ON GLOSSARY.TABLE_ID = CODES.TABLE_ID");
                querySQL.Append(" WHERE GLOSSARY.SYSTEM_TABLE_NAME = 'RESERVE_TYPE'");
                querySQL.Append(" AND CODES.RELATED_CODE_ID IN(SELECT CODE_ID FROM CODES WHERE TABLE_ID IN(SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = 'MASTER_RESERVE') AND SHORT_CODE = 'R') ");
                CodesHelper.AppendSearchString(p_objRequest.LookupString, p_bDescriptionSearch, escapeSequence, querySQL, sLookupTemp, sLookupDesc,
                        bOracleCaseInSensitive, m_bIsOracle, sysSettings, p_objRequest, this.sqlParameters);

                querySQL.Append(" ORDER BY CODES.SHORT_CODE");
            }
        }

        private string CodesTableLobQuery(CodeTypeRequestParam p_objRequest, string p_sTableName)
        {
            string sLOBSQL = "";
            if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
            {
                if (p_sTableName.ToLower().Equals("note_type_code"))
                {
                    if (p_objRequest.FormName.ToLower().Equals("event"))
                    {
                        sLOBSQL = "";
                    }
                    else
                    {
                        sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
                    }
                }
                else
                {
                    if (Conversion.ConvertStrToLong(p_objRequest.LOB) > 0)
                    {
                        sLOBSQL = " AND (CODES.LINE_OF_BUS_CODE =~p_sLOB~ OR CODES.LINE_OF_BUS_CODE IS NULL OR CODES.LINE_OF_BUS_CODE = 0) ";
                    }
                    else
                    {
                        sLOBSQL = string.Empty;
                    }
                }
            }

            return sLOBSQL;
        }

        private void CodesTablePolicyIdQuery(CodeTypeRequestParam p_objRequest, string p_sTableName, StringBuilder querySQL, DbConnection objConn, LocalCache objCache, bool bIsFirstFinal, ref int iPolSystemId)
        {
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

                    this.CodesTableAppendPolicyId(iPolSystemId, p_objRequest, querySQL, p_sTableName, bIsFirstFinal);
                }
                else
                {
                    querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                    querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                    querySQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
                    if (p_objRequest.IsIncident)
                    {
                        querySQL.Append(CodesHelper.DatafieldString);
                    }
                }
            }
            else
            {
                querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                this.CodesTableDependentQuery(p_objRequest, querySQL, p_sTableName);

                string sTempSql = string.Empty;
                int iRecCount = 0;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();

                    if (CodesTableJurisAiaCheck(p_objRequest, p_sTableName, "AIA_CODE_12"))
                    {
                        sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                        this.sqlParameters.Add("p_sJurisdiction", p_objRequest.Jurisdiction);
                        iRecCount = objConn.ExecuteInt(sTempSql);
                        this.CodesTableJurisQuery(p_objRequest, iRecCount, querySQL, objCache);
                    }
                    else if (CodesTableJurisAiaCheck(p_objRequest, p_sTableName, "AIA_CODE_34"))
                    {
                        sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                        this.sqlParameters.Add("p_sJurisdiction", p_objRequest.Jurisdiction);
                        iRecCount = objConn.ExecuteInt(sTempSql);
                        this.CodesTableJDTOAIAQuery(iRecCount, querySQL, objCache);
                    }
                    else if (CodesTableJurisAiaCheckHc(p_objRequest, p_sTableName))
                    {
                        sTempSql = "SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0";
                        this.sqlParameters.Add("p_sJurisdiction", p_objRequest.Jurisdiction);
                        iRecCount = objConn.ExecuteInt(sTempSql);
                        this.CodesTableDependentIdQuery(p_objRequest, iRecCount, querySQL, objCache);
                    }
                }
            }
        }

        private void CodesTableCoverageTypeQuery(CodeTypeRequestParam p_objRequest, string p_sTableName, StringBuilder querySQL, int sessionClaimId, long lClaimantEid, bool bIsFirstFinal, int iPolSystemId)
        {
            if (string.Compare(p_sTableName, "COVERAGE_TYPE", true) == 0)
            {
                if (!p_objRequest.FieldName.Contains("supp") && !(sessionClaimId == 0 && lClaimantEid == 0))
                {
                    this.CodesTableSuppCoverageQuery(p_objRequest, lClaimantEid, querySQL, bIsFirstFinal, iPolSystemId);
                }

                if (iPolSystemId > 0)
                {
                    querySQL.Append(" ) C WHERE B.COVERAGE_TYPE_CODE = C.COVERAGE_TYPE_CODE");
                    querySQL.Append(" )A ");
                    querySQL.Append(" ,CODES_TEXT, GLOSSARY");
                    querySQL.Append(" ,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                    querySQL.Append(" WHERE ");
                    querySQL.Append(" A.COVERAGE_TYPE_CODE=CODES.CODE_ID AND A.COVERAGE_TYPE_CODE=CODES_TEXT.CODE_ID");
                    querySQL.Append(" AND UPPER(GLOSSARY.SYSTEM_TABLE_NAME) ='" + p_sTableName + "'");
                }
            }
        }

        private void CodesTableMasterReserveQuery(ref CodeTypeRequestParam p_objRequest, string p_sTableName)
        {
            if (p_sTableName.ToUpper().Equals("MASTER_RESERVE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && (p_objRequest.Filter.IndexOf("(") > -1 && p_objRequest.Filter.IndexOf(")") > -1))
            {
                p_objRequest.Filter = p_objRequest.Filter.Replace("(", "").Replace(")", "").Trim();
            }
        }

        private void AdjTextTypeQuery(ref CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName)
        {
            if (this.IsAdjTextType(p_objRequest, p_sTableName))
            {
                XmlDocument objXmlDocument = null;
                objXmlDocument = new XmlDocument();
                string strContent = RMSessionManager.GetCustomContent(m_iClientId, this.configuration, this.connectionStrings);
                if (!string.IsNullOrEmpty(strContent))
                {
                    objXmlDocument.LoadXml(strContent);
                    XmlNode objSearch = objXmlDocument.SelectSingleNode("//RMAdminSettings/SpecialSettings/text");
                    this.IsSearchNull(objSearch, querySQL);
                }
            }
            else if (p_sTableName.ToUpper().Equals("MASTER_RESERVE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToUpper() == "MASTER_RESERVE_DED_FILTER")
            {
                querySQL.Append("AND CODES.CODE_ID NOT IN (SELECT CODE_ID FROM CODES_TEXT WHERE SHORT_CODE = 'R')");
                p_objRequest.Filter = "";
            }
            else if (p_sTableName.ToUpper().Equals("DISTRIBUTION_TYPE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToLower() == "distributiontype_filter")
            {
                querySQL.Append(" AND CODES.SHORT_CODE NOT IN ( 'MAL' ) ");
                p_objRequest.Filter = "";
            }
            else if (p_sTableName.ToUpper().Equals("API_TYPE") && (!string.IsNullOrEmpty(p_objRequest.Filter)) && p_objRequest.Filter.ToLower() == "(apitype_filter) ")
            {
                querySQL.Append(" AND CODES.SHORT_CODE NOT IN ( 'RMAPI' ) ");
                p_objRequest.Filter = "";
            }
        }

        private void IsSearchNull(XmlNode objSearch, StringBuilder querySQL)
        {
            if (objSearch != null && objSearch.InnerText != "")
            {
                string[] sarrFilter;
                string sAdjDTTFilter = string.Empty;
                sAdjDTTFilter = objSearch.InnerText;
                sarrFilter = sAdjDTTFilter.Split(',');
                if (sarrFilter.Length > 0)
                {
                    querySQL.Append(" AND CODES.SHORT_CODE IN (");
                    for (int f = 0; f < sarrFilter.Length; f++)
                    {
                        querySQL.Append(string.Format("'{0}',", sarrFilter[f].Trim().ToUpper()));
                    }

                    querySQL.Remove(querySQL.Length - 1, 1);
                    querySQL.Append(")");
                }
            }
        }

        private void CodesTableMmseaDataQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (p_objRequest.FormName.ToUpper().Equals("MMSEADATA"))
            {
                querySQL.Append(" AND (CODES.RELATED_CODE_ID =(SELECT CODE_ID FROM CODES WHERE SHORT_CODE='Y' AND TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME='CMS_ACCEPTED')) OR CODES.RELATED_CODE_ID=0)");
            }
        }

        private void CodesTablesLobQuery(string sLOBSQL, CodeTypeRequestParam p_objRequest, StringBuilder querySQL)
        {
            if (!string.IsNullOrEmpty(sLOBSQL))
            {
                querySQL.Append(sLOBSQL);
                this.sqlParameters.Add("p_sLOB", p_objRequest.LOB);
            }
        }

        private void CodesTableDepartmentQuery(CodeTypeRequestParam p_objRequest, string sInsParentEid, StringBuilder querySQL, long p_lDeptEId, long lFacEId, long lLocEId, long lDivEId, long lRegEId, long lOprEId, long lComEId, long lCliEId)
        {
            if (p_lDeptEId > 0)
            {
                this.AppendOrghGroupDetailsQuery(querySQL, p_lDeptEId, lFacEId, lLocEId, lDivEId, lRegEId, lOprEId, lComEId, lCliEId);

                if (this.IsExposerForm(p_objRequest) && !string.IsNullOrEmpty(sInsParentEid))
                {
                    querySQL.Append(" OR CODES.ORG_GROUP_EID IN ( ");
                    querySQL.Append(sInsParentEid);
                    querySQL.Append(")");
                }

                querySQL.Append(" OR CODES.ORG_GROUP_EID=0 ) ");
            }
            else
            {
                if (this.IsUserPrivilegesForm(p_objRequest))
                {
                    querySQL.Append(" AND (CODES.ORG_GROUP_EID IS NULL ");
                    if (this.IsExposerForm(p_objRequest) && !string.IsNullOrEmpty(sInsParentEid))
                    {
                        querySQL.Append(" OR CODES.ORG_GROUP_EID IN ( ");
                        querySQL.Append(sInsParentEid);
                        querySQL.Append(")");
                    }

                    querySQL.Append(" OR CODES.ORG_GROUP_EID=0) ");
                }
            }
        }

        private void CodesTableDateTriggersQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string sToday)
        {
            if (!string.IsNullOrEmpty(p_objRequest.ClaimId))
            {
                querySQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='CLAIM.DATE_OF_CLAIM' AND CODES.EFF_START_DATE<='" + p_objRequest.ClaimDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.ClaimDate + "') ");

                if (!string.IsNullOrEmpty(p_objRequest.EventDate) && p_objRequest.EventDate.Length > 0)
                {
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE IS NULL) ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<=~p_sEventDate~ AND CODES.EFF_END_DATE>=~p_sEventDate~) ");
                    this.sqlParameters.Add("p_sEventDate", p_objRequest.EventDate);
                }

                if (!string.IsNullOrEmpty(p_objRequest.PolicyId))
                {
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND (CODES.EFF_END_DATE IS NULL OR CODES.EFF_END_DATE='')) ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND (CODES.EFF_START_DATE IS NULL OR CODES.EFF_START_DATE='') AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                    querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                }

                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.EventId))
            {
                querySQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='EVENT.DATE_OF_EVENT' AND CODES.EFF_START_DATE<='" + p_objRequest.EventDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.EventDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else if (string.IsNullOrEmpty(p_objRequest.ClaimId) && !string.IsNullOrEmpty(p_objRequest.PolicyId))
            {
                querySQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='POLICY.EFFECTIVE_DATE' AND CODES.EFF_START_DATE<='" + p_objRequest.PolicyDate + "' AND CODES.EFF_END_DATE>='" + p_objRequest.PolicyDate + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "'))");
            }
            else
            {
                querySQL.Append(" AND ((CODES.TRIGGER_DATE_FIELD IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE IS NULL) ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE IS NULL AND CODES.EFF_END_DATE>='" + sToday + "') ");
                querySQL.Append(" OR (CODES.TRIGGER_DATE_FIELD='SYSTEM_DATE' AND CODES.EFF_START_DATE<='" + sToday + "' AND CODES.EFF_END_DATE>='" + sToday + "')) ");
            }
        }

        private void CodesTableStopPayCheckQuery(ref CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName, LocalCache objCache)
        {
            if (p_sTableName == "STOP_PAY_STATUS" && (p_objRequest.FormName == "funds" || p_objRequest.FormName == "transaction") && !string.IsNullOrEmpty(p_objRequest.TransId))
            {
                int iStopPayStatusID = 0;

                if (string.IsNullOrEmpty(p_objRequest.Filter) || p_objRequest.Filter == "0")
                {
                    if (m_userLogin.IsAllowedEx(Stop_Pay_Initiation))
                    {
                        querySQL.Append(" AND CODES.SHORT_CODE IN ('R') ");
                    }
                }
                else
                {
                    iStopPayStatusID = Convert.ToInt32(p_objRequest.Filter);
                    if (m_userLogin.IsAllowedEx(Stop_Pay_Approval))
                    {
                        this.CodesTableStopPayQuery(iStopPayStatusID, objCache, querySQL);
                    }
                }

                p_objRequest.Filter = "";
            }
        }

        private void CodesTableStopPayQuery(int iStopPayStatusID, LocalCache objCache, StringBuilder querySQL)
        {
            if (iStopPayStatusID == objCache.GetCodeId("R", "STOP_PAY_STATUS"))
            {
                querySQL.Append(" AND CODES.SHORT_CODE IN ('A' ,'C')");
            }
            else if (iStopPayStatusID == objCache.GetCodeId("A", "STOP_PAY_STATUS"))
            {
                querySQL.Append(" AND CODES.SHORT_CODE IN ('X')");
            }
            else if (iStopPayStatusID == objCache.GetCodeId("C", "STOP_PAY_STATUS"))
            {
                querySQL.Append(" AND CODES.SHORT_CODE IN ('A')");
            }
            else if (iStopPayStatusID == objCache.GetCodeId("X", "STOP_PAY_STATUS"))
            {
                querySQL.Append(" AND CODES.SHORT_CODE IN ('A')");
            }
        }

        private void CodesTableFilterQuery(ref CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName, LocalCache objCache)
        {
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
                    {
                        p_objRequest.Filter = p_objRequest.Filter.Replace(sTemp, "(" + sTemp);
                    }

                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
                else
                {
                    querySQL.Append(" AND " + p_objRequest.Filter);
                }
            }
        }

        private void CodesTableCurrencyQuery(string p_sTableName, SysSettings sysSettings, StringBuilder querySQL)
        {
            if (p_sTableName == "CURRENCY_TYPE" && sysSettings.UseMultiCurrency == 0)
            {
                querySQL.Append(" AND " + "CODES.CODE_ID=" + sysSettings.BaseCurrencyType);
            }
        }

        private void CodesTableLossCodeQuery(CodeTypeRequestParam p_objRequest, SysSettings sysSettings, long lClaimantEid, string p_sTableName, DbConnection objConn, bool bIsFirstFinal, StringBuilder querySQL, ref int iPolSystemId)
        {
            if (p_sTableName == "LOSS_CODES" && !string.IsNullOrEmpty(p_objRequest.PolicyId))
            {
                bool success;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    using (DbReader objReader = Helper.GetPolicyInfo(p_objRequest.PolicyId, objConn))
                    {
                        if (objReader.Read())
                        {
                            p_objRequest.PolicyLOB = Convert.ToString(objReader.GetValue("POLICY_LOB_CODE"));
                            iPolSystemId = Conversion.CastToType<int>(objReader.GetValue("POLICY_SYSTEM_ID").ToString(), out success);
                        }
                    }
                }

                string sLTemp = string.Empty;
                if (bIsFirstFinal)
                {
                    sLTemp = "SELECT DISTINCT LOSS_CODE FROM CVG_LOSS_LOB_MAPPING WHERE POLICY_LOB=" + p_objRequest.PolicyLOB + " AND CVG_TYPE_CODE=" + p_objRequest.CovTypeCodeId;
                    sLTemp = string.Concat(sLTemp, " AND POLICY_SYSTEM_ID = " + iPolSystemId);
                    querySQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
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
                        querySQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
                    }
                }
            }
        }

        private void CodesTableDisabilityCategoryQuery(CodeTypeRequestParam p_objRequest, long lClaimantEid, string p_sTableName, DbConnection objConn, bool bIsFirstFinal, StringBuilder querySQL)
        {
            if (p_sTableName == "DISABILITY_CATEGORY" && !bIsFirstFinal)
            {
                StringBuilder sLTemp = new StringBuilder();

                if (IsClaimentId(p_objRequest, lClaimantEid))
                {
                    sLTemp.Append("SELECT RELATED_CODE_ID FROM COVERAGE_X_LOSS,RESERVE_CURRENT,CODES WHERE RESERVE_CURRENT.POLCVG_LOSS_ROW_ID= COVERAGE_X_LOSS.CVG_LOSS_ROW_ID ");
                    if (!string.IsNullOrEmpty(p_objRequest.SessionClaimId) && Conversion.ConvertStrToInteger(p_objRequest.SessionClaimId) > 0)
                    {
                        sLTemp.Append(" AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId + "");
                    }

                    if (lClaimantEid > 0)
                    {
                        sLTemp.Append(" AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + " AND CODES.CODE_ID = COVERAGE_X_LOSS.LOSS_CODE ");
                    }

                    querySQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp.ToString() + ") ");
                }
            }
        }

        private void CodesTableDisabilityTypeQuery(CodeTypeRequestParam p_objRequest, long lClaimantEid, string p_sTableName, DbConnection objConn, bool bIsFirstFinal, StringBuilder querySQL)
        {
            if (p_sTableName == "DISABILITY_TYPE")
            {
                string sCvgType = string.Empty;
                if (p_objRequest.FormName.ToUpper() == "RESERVELISTINGBOB" || p_objRequest.FormName.ToUpper() == "RESERVECURRENT")
                {
                    if (!string.IsNullOrEmpty(p_objRequest.CovTypeCodeId))
                    {
                        sCvgType = Helper.GetCoverageType(p_objRequest.CovTypeCodeId).ToString();
                    }
                }
                else
                {
                    sCvgType = p_objRequest.CovTypeCodeId;
                }

                this.CodesTableGetPolicySystemId(p_objRequest, sCvgType, objConn, ref iPolSystemId);

                if (bIsFirstFinal || p_objRequest.FormName.ToUpper() == "RESERVELISTINGBOB" || p_objRequest.FormName.ToUpper() == "RESERVECURRENT")
                {
                    this.CodesTableReserveListingLob(p_objRequest, querySQL, sCvgType, iPolSystemId);
                }
                else
                {
                    this.CodesTableLossCodeClaimentQuery(p_objRequest, querySQL, lClaimantEid, iPolSystemId);
                }
            }
        }

        private void CodesTableGetPolicySystemId(CodeTypeRequestParam p_objRequest, string sCvgType, DbConnection objConn, ref int iPolSystemId)
        {
            if (!string.IsNullOrEmpty(sCvgType))
            {
                bool success;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    using (DbReader objReader = Helper.GetPolicyInfo(p_objRequest.PolicyId, objConn))
                    {
                        if (objReader.Read())
                        {
                            p_objRequest.PolicyLOB = Convert.ToString(objReader.GetValue("POLICY_LOB_CODE"));
                            iPolSystemId = Conversion.CastToType<int>(objReader.GetValue("POLICY_SYSTEM_ID").ToString(), out success);
                        }
                    }
                }
            }
        }

        private void CodesTableReserveListingLob(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string sCvgType, int iPolSystemId)
        {
            string sLTemp = "SELECT DISTINCT LOSS_CODE FROM CVG_LOSS_LOB_MAPPING ";
            if (!string.IsNullOrEmpty(sCvgType))
            {
                sLTemp = string.Concat(sLTemp, " WHERE POLICY_LOB=" + p_objRequest.PolicyLOB + " AND CVG_TYPE_CODE=" + sCvgType + "");
            }

            sLTemp = string.Concat(sLTemp, " AND POLICY_SYSTEM_ID = " + iPolSystemId);
            querySQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
        }

        private void CodesTableLossCodeClaimentQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, long lClaimantEid, int iPolSystemId)
        {
            if (!(string.Compare(p_objRequest.SessionClaimId, "0", true) == 0 && string.Compare(lClaimantEid.ToString(), "0", true) == 0))
            {
                string sLTemp = "SELECT DISTINCT LOSS_CODE ";
                sLTemp = string.Concat(sLTemp, " FROM COVERAGE_X_LOSS CXL ");
                sLTemp = string.Concat(sLTemp, " INNER JOIN RESERVE_CURRENT RC ON RC.POLCVG_LOSS_ROW_ID= CXL.CVG_LOSS_ROW_ID ");
                sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_CVG_TYPE PXCT ON PXCT.POLCVG_ROW_ID = CXL.POLCVG_ROW_ID ");
                sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY_X_UNIT PXU ON PXU.POLICY_UNIT_ROW_ID = PXCT.POLICY_UNIT_ROW_ID ");
                if (iPolSystemId > 0)
                {
                    sLTemp = string.Concat(sLTemp, " INNER JOIN POLICY P ON P.POLICY_ID = PXU.POLICY_ID AND P.POLICY_SYSTEM_ID = " + iPolSystemId);
                }

                this.CodesTableLossCodeClaimentEidQuery(p_objRequest, lClaimantEid, ref sLTemp);

                querySQL.Append(" AND " + "CODES.CODE_ID IN (" + sLTemp + ") ");
            }
        }

        private void CodesTableLossCodeClaimentEidQuery(CodeTypeRequestParam p_objRequest, long lClaimantEid, ref string sLTemp)
        {
            if (!string.IsNullOrEmpty(p_objRequest.SessionClaimId))
            {
                sLTemp = string.Concat(sLTemp, " WHERE RC.CLAIM_ID  = " + p_objRequest.SessionClaimId);
            }

            if (lClaimantEid > 0)
            {
                sLTemp = string.Concat(sLTemp, " AND RC.CLAIMANT_EID = " + lClaimantEid);
            }
        }

        private void CodesTableClaimTypeCodeQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName, LocalCache objCache)
        {
            if (!string.IsNullOrEmpty(p_objRequest.ClaimType) && (Conversion.ConvertStrToInteger(p_objRequest.ClaimType) > 0) && string.Equals(p_sTableName, "POLICY_CLAIM_LOB", StringComparison.InvariantCultureIgnoreCase) && (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimva", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimdi", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimpc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase)))
            {
                objCache = new LocalCache(m_sConnectionString, m_iClientId, configuration, this.connectionStrings);
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE1 FROM CODE_X_CODE WHERE CODE2 = " + p_objRequest.ClaimType + " AND REL_TYPE_CODE = " + objCache.GetCodeId("POLTOCT", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG =0)");
            }
        }

        private void CodesTableReserveSubTypeQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, FinancialData objFinancialData, string p_sTableName, bool bIsFirstFinal, DbConnection objConn, int sessionClaimId, ref long lPolCvgRoWId)
        {
            if (p_sTableName == "RESERVE_SUB_TYPE" && bIsFirstFinal && (objFinancialData != null) && objFinancialData.FinancialKey.ReserveSubTypeCode)
            {
                string sPolSql = "SELECT POLICY_SYSTEM_ID FROM POLICY WHERE POLICY_ID=" + p_objRequest.PolicyId;
                using (objConn = DbFactory.GetDbConnection(m_sConnectionString))
                {
                    objConn.Open();
                    iPolSystemId = objConn.ExecuteInt(sPolSql);
                    string sSQLCovg = PolicyCoverageQuery(iPolSystemId, p_objRequest);

                    lPolCvgRoWId = objConn.ExecuteInt(sSQLCovg);
                }

                if (sessionClaimId > 0 || (!string.IsNullOrEmpty(p_objRequest.SessionClaimId)) || (p_objRequest.SessionClaimId.ToLower().Trim() != "undefined"))
                {
                    querySQL.Append(" AND CODES.CODE_ID NOT IN (SELECT RESERVE_CATEGORY FROM RESERVE_CURRENT INNER JOIN COVERAGE_X_LOSS ON COVERAGE_X_LOSS.CVG_LOSS_ROW_ID = RESERVE_CURRENT.POLCVG_LOSS_ROW_ID WHERE CLAIM_ID = " + p_objRequest.SessionClaimId + " AND CLAIMANT_EID = " + p_objRequest.ClaimantEid + " AND RESERVE_TYPE_CODE=" + p_objRequest.ParentCodeID + " AND COVERAGE_X_LOSS.LOSS_CODE = " + p_objRequest.LossTypeCodeId + " AND COVERAGE_X_LOSS.POLCVG_ROW_ID = " + lPolCvgRoWId + ")");
                }
            }
        }

        private void CodesTableRuleEngineQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName)
        {
            if (p_sTableName == "RULE_ENGINE_TYPE")
            {
                querySQL.Append(" AND CODES.SHORT_CODE NOT IN ('RULEEDITOR','RMA') ");
            }

            if (!string.IsNullOrEmpty(p_objRequest.DependentId))
            {
                string pkey = string.Empty;
                string parentCode = Helper.CodeRelation(p_objRequest.DependentId, out pkey);
                querySQL.Append(" AND (CTR.PARENT_CODE IN(" + parentCode + ")  AND CTR.FORM_NAME = '" + p_objRequest.FormName + "' OR CTR.RELATION_ID IN(" + pkey + "))");
            }
        }

        private bool IsClaimentId(CodeTypeRequestParam p_objRequest, long lClaimantEid)
        {
            return !(string.Compare(p_objRequest.SessionClaimId, "0", true) == 0 && string.Compare(lClaimantEid.ToString(), "0", true) == 0);
        }

        private bool IsExposerForm(CodeTypeRequestParam p_objRequest)
        {
            return !string.IsNullOrEmpty(p_objRequest.InsuredEid) && p_objRequest.FormName == "exposure";
        }

        private bool IsUserPrivilegesForm(CodeTypeRequestParam p_objRequest)
        {
            return p_objRequest.Title != "Search" && p_objRequest.Title != "ExpRateParms" && p_objRequest.FormName.ToLower() != "userprivileges";
        }

        private bool IsAdjTextType(CodeTypeRequestParam p_objRequest, string p_sTableName)
        {
            return (p_objRequest.FormName == "adjusterdatedtext") && (p_sTableName == "ADJ_TEXT_TYPE");
        }

        private void CodesTableSuppCoverageQuery(CodeTypeRequestParam p_objRequest, long lClaimantEid, StringBuilder querySQL, bool bIsFirstFinal, int iPolSystemId)
        {
            if (bIsFirstFinal)
            {
                if (iPolSystemId > 0)
                {
                    querySQL.Append(" POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND CODES_TEXT.CODE_ID=POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE");
                }
                else
                {
                    querySQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(COVERAGE_TYPE_CODE) FROM POLICY_X_CVG_TYPE WHERE ");
                    querySQL.Append(" POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + ")");
                }
            }
            else
            {
                if (iPolSystemId > 0)
                {
                    querySQL.Append(" POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND CODES_TEXT.CODE_ID=POLICY_X_CVG_TYPE.COVERAGE_TYPE_CODE");
                    querySQL.Append(" AND POLICY_X_CVG_TYPE.POLCVG_ROW_ID = COVERAGE_LOSS.POLCVG_ROW_ID AND COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=RESERVE_CURRENT.POLCVG_LOSS_ROW_ID  AND RESERVE_CURRENT.CLAIM_ID = " + p_objRequest.SessionClaimId + " AND RESERVE_CURRENT.CLAIMANT_EID = " + lClaimantEid);
                }
                else
                {
                    querySQL.Append(" AND CODES.CODE_ID IN (SELECT DISTINCT(COVERAGE_TYPE_CODE) FROM POLICY_X_CVG_TYPE,RESERVE_CURRENT,COVERAGE_X_LOSS WHERE COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=RESERVE_CURRENT.POLCVG_LOSS_ROW_ID AND   COVERAGE_X_LOSS.POLCVG_ROW_ID = POLICY_X_CVG_TYPE.POLCVG_ROW_ID");
                    if (p_objRequest.PolUnitRowId != string.Empty)
                    {
                        querySQL.Append(" AND POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID =" + p_objRequest.PolUnitRowId + " AND RESERVE_CURRENT.CLAIM_ID =" + p_objRequest.SessionClaimId + " AND RESERVE_CURRENT.CLAIMANT_EID =" + lClaimantEid + ")");
                    }
                    else
                    {
                        querySQL.Append(")");
                    }
                }
            }
        }

        private void CodesTableDependentQuery(CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName)
        {
            if (!string.IsNullOrEmpty(p_objRequest.DependentId))
            {
                querySQL.Append(" INNER JOIN CODE_TYPE_RELATION CTR on CTR.CHILD_CODE = codes.CODE_ID");
            }

            querySQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
            if (p_objRequest.IsIncident)
            {
                querySQL.Append(CodesHelper.DatafieldString);
            }
        }

        private void CodesTableJDTOAIAQuery(int iRecCount, StringBuilder querySQL, LocalCache objCache)
        {
            if (iRecCount > 0)
            {
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA34", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
            }
        }

        private void CodesTableDependentIdQuery(CodeTypeRequestParam p_objRequest, int iRecCount, StringBuilder querySQL, LocalCache objCache)
        {
            if (iRecCount > 0)
            {
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA56", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
                if (!string.IsNullOrEmpty(p_objRequest.DependentId))
                {
                    string pkey = string.Empty;
                    string parentCode = Helper.CodeRelation(p_objRequest.DependentId, out pkey);
                    querySQL.Append(" AND (CTR.PARENT_CODE IN(" + parentCode + ")  AND CTR.FORM_NAME = '" + p_objRequest.FormName + "' OR CTR.RELATION_ID IN(" + pkey + "))");
                }
            }
        }

        private bool CodesTableJurisAiaCheck(CodeTypeRequestParam p_objRequest, string p_sTableName, string table)
        {
            return !string.IsNullOrEmpty(p_objRequest.Jurisdiction) && (string.Compare(p_objRequest.Jurisdiction, "0") != 0) && string.Equals(p_sTableName, table, StringComparison.InvariantCultureIgnoreCase) &&
                        (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase));
        }

        private bool CodesTableJurisAiaCheckHc(CodeTypeRequestParam p_objRequest, string p_sTableName)
        {
            return !string.IsNullOrEmpty(p_objRequest.Jurisdiction) && (string.Compare(p_objRequest.Jurisdiction, "0") != 0) && string.Equals(p_sTableName, "AIA_CODE_56", StringComparison.InvariantCultureIgnoreCase) && (string.Equals(p_objRequest.FormName, "claimgc", StringComparison.InvariantCultureIgnoreCase) ||
                       string.Equals(p_objRequest.FormName, "claimwc", StringComparison.InvariantCultureIgnoreCase) || string.Equals(p_objRequest.FormName, "claimhc", StringComparison.InvariantCultureIgnoreCase));
        }

        private void CodesTableJurisQuery(CodeTypeRequestParam p_objRequest, int iRecCount, StringBuilder querySQL, LocalCache objCache)
        {
            if (iRecCount > 0)
            {
                querySQL.Append(" AND CODES.CODE_ID IN (SELECT CODE2 FROM CODE_X_CODE WHERE CODE1 =~p_sJurisdiction~ AND REL_TYPE_CODE = " + objCache.GetCodeId("JDTOAIA12", "CODE_REL_TYPE").ToString() + " AND DELETED_FLAG = 0)");
                this.sqlParameters.Add("p_sJurisdiction", p_objRequest.Jurisdiction);
            }
        }

        private void CodesTableAppendPolicyId(int iPolSystemId, CodeTypeRequestParam p_objRequest, StringBuilder querySQL, string p_sTableName, bool bIsFirstFinal)
        {
            if ((iPolSystemId > 0) && string.Compare(p_sTableName, "COVERAGE_TYPE", true) == 0)
            {
                querySQL.Append(" SELECT DISTINCT A.COVERAGE_TYPE_CODE CODE_ID,CODES.SHORT_CODE,");
                querySQL.Append(" COVERAGE_TEXT CODE_DESC, C2.SHORT_CODE,CVG_SEQUENCE_NO, TRANS_SEQ_NO, COVERAGE_KEY");
                querySQL.Append(" FROM ");
                querySQL.Append(" ( ");
                querySQL.Append(" SELECT C.POLCVG_ROW_ID, CODE_DESC, COVERAGE_TEXT, SHORT_CODE,C.COVERAGE_TYPE_CODE ,CVG_SEQUENCE_NO,B.CNT,TRANS_SEQ_NO, COVERAGE_KEY FROM ");
                querySQL.Append(" ( ");
                querySQL.Append(" SELECT COVERAGE_TYPE_CODE,COUNT(*) CNT FROM POLICY_X_CVG_TYPE WHERE POLICY_UNIT_ROW_ID=" + p_objRequest.PolUnitRowId + " GROUP BY COVERAGE_TYPE_CODE");
                querySQL.Append(" )B,");
                querySQL.Append(" (");
                querySQL.Append(" SELECT POLICY_X_CVG_TYPE.POLCVG_ROW_ID, CODE_DESC, COVERAGE_TEXT, SHORT_CODE,COVERAGE_TYPE_CODE ,CVG_SEQUENCE_NO, TRANS_SEQ_NO, COVERAGE_KEY");
                querySQL.Append(" FROM POLICY_X_CVG_TYPE");
                if (!bIsFirstFinal)
                {
                    querySQL.Append(" ,RESERVE_CURRENT,COVERAGE_X_LOSS");
                }

                querySQL.Append(" ,CODES_TEXT");
                querySQL.Append(" WHERE");
            }
            else
            {
                querySQL.Append(" SELECT CODES.CODE_ID, CODES.SHORT_CODE, CODES_TEXT.CODE_DESC,C2.SHORT_CODE");
                querySQL.Append(" FROM CODES_TEXT,GLOSSARY,CODES FULL OUTER JOIN CODES C2 ON CODES.RELATED_CODE_ID = C2.CODE_ID");
                querySQL.Append(" WHERE UPPER(GLOSSARY.SYSTEM_TABLE_NAME) = '" + p_sTableName.ToUpper() + "' ");
                if (p_objRequest.IsIncident)
                {
                    querySQL.Append(CodesHelper.DatafieldString);
                }
            }
        }

        /// <summary>
        /// GetMaxRecordsonPage.
        /// </summary>
        /// <returns>max record.</returns>
        public int GetMaxRecordsonPage()
        {
            int iReturn = 0;
            SysSettings objSettings = null;
            try
            {
                if (this.allCodes)
                {
                    return int.MaxValue;
                }

                objSettings = new SysSettings(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);

                if (objSettings.CodeUserLimit > 0)
                {
                    iReturn = objSettings.CodeUserLimit;
                }
                else
                {
                    iReturn = 100;
                }
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }

            return iReturn;
        }

        /// <summary>
        /// Lookup Method.
        /// </summary>
        /// <param name="p_objRequest">Request Object.</param>
        /// <param name="p_sTableName">Table Name.</param>
        /// <param name="p_sSessionDsnId">DSN Id.</param>
        /// <param name="p_lPageNumber">PageNo.</param>
        /// <param name="iLangCode">language Code.</param>
        /// <param name="bShowCodesInMultiplePages">Show Multiple Pages.</param>
        /// <param name="sysTableName">System Table.</param>
        /// <returns>Return Lookup Search List.</returns>
        public CodeListType QuickLookupData(CodeTypeRequestParam p_objRequest, string p_sTableName, string p_sSessionDsnId, long p_lPageNumber, int iLangCode, bool bShowCodesInMultiplePages = true, string sysTableName = null) // stara Mits 16667 ,p_sCountryID added for  JIRA - 49859//p_sSynId added for RMA-87589
        {
            string sToday;
            bool bOracleCaseInSensitive; // Whether case sensitive search is required for Oracle
            StringBuilder sSQL = new StringBuilder(); // SQL for searching for the code
            string sConnectionString;
            bool bIsSecurityDB;
            DbConnection objConn = null;
            string sSystemTableName;
            string sLookupDesc;
            CodeListType objCodeList;
            SysSettings objSysSetting;
            LocalCache objCache;
            string sLookupTemp;
            string p_sIndex = string.Empty;
            string sRecordsPerPage = string.Empty;
            string escapeSequence;
            string p_sLookupString;
            int iCurrentPageNumber = 0;
            string sParentCodeID = string.Empty; // claimId if passed
            try
            {
                objSysSetting = new SysSettings(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                objCache = new LocalCache(this.m_sConnectionString, this.m_iClientId, this.configuration, this.connectionStrings);
                objConn = DbFactory.GetDbConnection(this.m_sConnectionString);
                objConn.Open();
                this.m_sLanguageCode = iLangCode.ToString();
                sConnectionString = this.m_sConnectionString;
                bIsSecurityDB = false;
                bool p_bDescriptionSearch = false;
                this.AddLookupParameters(ref p_objRequest, objSysSetting, out sLookupTemp, out escapeSequence, out sLookupDesc, out p_bDescriptionSearch);
                this.SetPageNumber(p_lPageNumber);
                sToday = Conversion.ToDbDate(Conversion.GetOverRideDate(this.m_iClientId, this.configuration, this.connectionStrings));
                if (string.IsNullOrEmpty(p_sIndex))
                {
                    p_sIndex = " ";
                }

                this.sqlParameters.Add("p_sIndex", p_sIndex);
                this.sqlParameters.Add("p_sIndexupper", p_sIndex.ToUpper());
                bOracleCaseInSensitive = this.m_bIsOracle && (objSysSetting.OracleCaseIns == 1 || objSysSetting.OracleCaseIns == -1);
                p_sLookupString = p_objRequest.LookupString;
                if (bOracleCaseInSensitive)
                {
                    p_sLookupString = p_objRequest.LookupString.ToUpper();
                }

                if (p_objRequest.FormName.ToUpper().Equals("ADJUSTERS") && !string.IsNullOrEmpty(sParentCodeID))
                {
                    this.GetAdjusterQuery(bOracleCaseInSensitive, sSQL, objCache, escapeSequence, p_sLookupString, sParentCodeID);
                }
                else
                {
                    if (p_objRequest.FormName.ToUpper().Equals("ADJUSTERS") || p_objRequest.FormName.ToUpper().Equals("EMPLOYEE") || p_objRequest.FormName.ToUpper().Equals("CLAIM_ADMIN_TPA") || p_objRequest.FormName.ToUpper().Equals("WC_DEF_CLAIM_ADMIN") || p_objRequest.FormName.ToUpper().Equals("INSURERS") || p_objRequest.FormName.ToUpper().Equals("DEFAULT_PARENT") || p_objRequest.FormName.ToUpper().Equals("TAX_ENTITY"))
                    {
                        objCache.GetSystemInfo("QCKLKPUP_USER_LIMIT", ref sRecordsPerPage);
                        sSystemTableName = this.GetTableName(p_objRequest);
                        this.GetSelectQuery(sSQL, sRecordsPerPage);
                        this.GetEntityRoleSpecificQuery(sSQL, sSystemTableName, objSysSetting, objCache);
                        this.GetOracleSenstiveQuery(bOracleCaseInSensitive, sSQL, sSystemTableName, objSysSetting, escapeSequence, p_sLookupString);
                        this.SubQuery(sToday, sSQL, sRecordsPerPage, objSysSetting);
                    }
                    else
                    {
                        this.GetOtherFormsQuery(sToday, bOracleCaseInSensitive, sSQL, objCache, sRecordsPerPage, escapeSequence, p_sLookupString);
                    }
                }

                this.GetMultiLingualQuery(p_objRequest, ref sSQL);
                objCodeList = this.FormSpecificMethod(p_objRequest, sSQL, sConnectionString, bIsSecurityDB, objSysSetting, objCache, iCurrentPageNumber);
                this.sqlParameters.Clear();
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objExp)
            {
                 throw new RMAppException(Globalization.GetString("CodesListManager.QuickLookup.Error", this.m_iClientId), p_objExp);
            }
            finally
            {
                objConn?.Dispose();
            }

            return objCodeList;
        }

        private static void GetPaymentsOracleSenstiveQuery(bool bOracleCaseInSensitive, StringBuilder sSQL, string escapeSequence, string p_sLookupString)
        {
            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" WHERE UPPER(FUNDS.CTL_NUMBER) LIKE '" + p_sLookupString + "'" + escapeSequence + ") ");
            }
            else
            {
                sSQL.Append(" WHERE FUNDS.CTL_NUMBER LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
            }
        }

        private static void GetLookUptext(ref string sText, DataRow dr, ref string sHoldValue, string sReaderValue, ref QuickCodeType code)
        {
            sHoldValue = Conversion.ConvertObjToStr(dr[sReaderValue]);
            switch (sReaderValue)
            {
                case "BIRTH_DATE":
                    sHoldValue = Conversion.ConvertObjToStr(dr[sReaderValue]);
                    sText = sText + " " + sHoldValue.Substring(5, 2) + "/" + sHoldValue.Substring(sHoldValue.Length - 2, 2) + "/" + sHoldValue.Substring(0, 4);
                    break;
                case "ADDR1":
                case "ADDR2":
                case "ADDR3":
                case "ADDR4":
                    code.Addr = sHoldValue;
                    break;
                case "CITY":
                    code.City = sHoldValue;
                    break;
                case "STATE_NAME":
                    code.State = sHoldValue;
                    break;
                case "COUNTRY":
                case "COUNTRY_NAME":
                    code.Country = sHoldValue;
                    break;
                case "ZIP_CODE":
                    code.ZipCode = sHoldValue;
                    break;
                case "LAST_NAME":
                case "FIRST_NAME":
                    sHoldValue = Conversion.ConvertObjToStr(dr[sReaderValue]);
                    if (sHoldValue != string.Empty && sHoldValue != null)
                    {
                        sText = sText + sHoldValue + " ";
                    }

                    break;
            }
        }

        private void GetMultiLingualQuery(CodeTypeRequestParam p_objRequest, ref StringBuilder sSQL)
        {
            CodeListType objCodeList = new CodeListType();
            objCodeList.Codes = new System.Collections.Generic.List<CodeType>();
            if (this.CodesTable && this.IsMultiLingual())
            {
                sSQL = this.PrepareMultilingualQuery(sSQL.ToString(), p_objRequest.FormName.ToUpper());
            }
        }

        private CodeListType FormSpecificMethod(CodeTypeRequestParam p_objRequest, StringBuilder sSQL, string sConnectionString, bool bIsSecurityDB, SysSettings objSysSetting, LocalCache objCache, int iCurrentPageNumber)
        {
            CodeListType objCodeList;
            if (p_objRequest.FormName.ToLower() == "liabilitylosses")
            {
                objCodeList = this.GetQuickLookupData(sSQL.ToString(), sConnectionString, bIsSecurityDB, iCurrentPageNumber, objCache, objSysSetting, true);
            }
            else if (p_objRequest.FormName.ToLower() == "funds")
            {
                objCodeList = this.GetPaymentControlQuickLookupData(sSQL.ToString(), sConnectionString, bIsSecurityDB, iCurrentPageNumber, objCache);
            }
            else
            {
                objCodeList = this.GetQuickLookupData(sSQL.ToString(), sConnectionString, bIsSecurityDB, iCurrentPageNumber, objCache, objSysSetting);
            }

            return objCodeList;
        }

        private void GetOtherFormsQuery(string sToday, bool bOracleCaseInSensitive, StringBuilder sSQL, LocalCache objCache, string sRecordsPerPage, string escapeSequence, string p_sLookupString)
        {
            if (this.m_bIsOracle)
            {
                sSQL.Append("SELECT * FROM (");
                sSQL.Append(" SELECT E.ENTITY_ID, E.LAST_NAME, E.FIRST_NAME, E.ADDR1, E.CITY, E.EMAIL_ADDRESS,ST.STATE_NAME ,CT.CODE_DESC COUNTRY,E.ZIP_CODE,ROW_NUMBER() OVER (PARTITION BY E.ENTITY_ID ORDER BY E.ENTITY_ID) ROWNUMBER ");
            }
            else
            {
                sSQL.Append(" SELECT TOP " + sRecordsPerPage + " E.ENTITY_ID, E.LAST_NAME, E.FIRST_NAME, E.ADDR1, E.CITY, E.EMAIL_ADDRESS,ST.STATE_NAME ,CT.CODE_DESC COUNTRY,E.ZIP_CODE");
            }

            sSQL.Append(" FROM ENTITY E ");
            sSQL.Append(" LEFT OUTER JOIN STATES ST ON E.STATE_ID=ST.STATE_ROW_ID "); // 35758
            sSQL.Append(" LEFT OUTER JOIN CODES  C ON E.COUNTRY_CODE=C.CODE_ID AND C.TABLE_ID = " + objCache.GetTableId("COUNTRY").ToString());  // 35758
            sSQL.Append(" LEFT OUTER JOIN CODES_TEXT CT ON CT.CODE_ID =C.CODE_ID "); // 35758
            sSQL.Append(" WHERE (E.DELETED_FLAG = 0 OR E.DELETED_FLAG IS NULL) ");
            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" AND UPPER(E.LAST_NAME) LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
                sSQL.Append(" AND UPPER(E.LAST_NAME) >= ~p_sIndexupper~ ");
            }
            else
            {
                sSQL.Append(" AND E.LAST_NAME LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
                sSQL.Append(" AND E.LAST_NAME >= ~p_sIndexupper~ ");
            }

            // rsriharsha for RMA 19399 Starts
            // achauhan46 RMA-59614 starts
            sSQL.AppendFormat(" AND (E.EFFECTIVE_DATE IS NULL OR E.EFFECTIVE_DATE = '' OR E.EFFECTIVE_DATE<='{0}') ", sToday)
              .AppendFormat(" AND (E.EXPIRATION_DATE IS NULL OR E.EXPIRATION_DATE = '' OR E.EXPIRATION_DATE>='{0}')", sToday);

            // rsriharsha for RMA 19399 Ends
            // avipinsrivas End
            sSQL.Append(" ORDER BY E.LAST_NAME, E.FIRST_NAME ");

            // Ashish Ahuja
            if (this.m_bIsOracle)
            {
                sSQL.Append(") WHERE ROWNUM <= " + sRecordsPerPage);
            }
        }

        private void SubQuery(string sToday, StringBuilder sSQL, string sRecordsPerPage, SysSettings objSysSetting)
        {
            sSQL.Append(" AND (E.DELETED_FLAG = 0 OR E.DELETED_FLAG IS NULL) ");
            if (objSysSetting.StatusActive)
            {
                sSQL.AppendFormat(" AND (E.EFFECTIVE_DATE IS NULL OR E.EFFECTIVE_DATE = '' OR E.EFFECTIVE_DATE<='{0}') ", sToday)
                    .AppendFormat(" AND (E.EXPIRATION_DATE IS NULL OR E.EXPIRATION_DATE = '' OR E.EXPIRATION_DATE>='{0}')", sToday);
            }

            sSQL.Append(" ORDER BY E.LAST_NAME, E.FIRST_NAME ");
            if (this.m_bIsOracle)
            {
                sSQL.Append(") WHERE ROWNUM <= " + sRecordsPerPage);
            }
        }

        private void GetEntityRoleSpecificQuery(StringBuilder sSQL, string sSystemTableName, SysSettings objSysSetting, LocalCache objCache)
        {
            if (!objSysSetting.UseEntityRole)
            {
                sSQL.Append(" INNER JOIN GLOSSARY G ON E.ENTITY_TABLE_ID = G.TABLE_ID ");
            }

            if (sSystemTableName.ToUpper() == "PHYSICIAN")
            {
                sSQL.Append(" INNER JOIN PHYSICIAN P ON P.PHYS_EID = E.ENTITY_ID ");
            }

            sSQL.Append(" LEFT OUTER JOIN STATES ST ON E.STATE_ID=ST.STATE_ROW_ID "); // 35758
            sSQL.Append(" LEFT OUTER JOIN CODES  C ON E.COUNTRY_CODE=C.CODE_ID AND C.TABLE_ID = " + objCache.GetTableId("COUNTRY").ToString()); // 35758
            sSQL.Append(" LEFT OUTER JOIN CODES_TEXT CT ON CT.CODE_ID =C.CODE_ID "); // 35758

            if (objSysSetting.UseEntityRole && (sSystemTableName.ToUpper() == "ADJUSTERS" || sSystemTableName.ToUpper().Equals("CLAIM_ADMIN_TPA") || sSystemTableName.ToUpper().Equals("WC_DEF_CLAIM_ADMIN") || sSystemTableName.ToUpper().Equals("INSURERS") || sSystemTableName.ToUpper().Equals("DEFAULT_PARENT") || sSystemTableName.ToUpper().Equals("TAX_ENTITY")))
            {
                sSQL.Append(" INNER JOIN ENTITY_X_CATEGORY EC ON E.ENTITY_ID = EC.ENTITY_ID");
            }
        }

        private void GetAdjusterQuery(bool bOracleCaseInSensitive, StringBuilder sSQL, LocalCache objCache, string escapeSequence, string p_sLookupString, string sParentCodeID)
        {
            sSQL.Append("SELECT CLAIM_ADJUSTER.ADJUSTER_EID ADJ_ROW_ID, LAST_NAME, FIRST_NAME, ");
            sSQL.Append(" ENTITY.ADDR1, ENTITY.CITY,ENTITY.EMAIL_ADDRESS,ST.STATE_NAME ,CT.CODE_DESC COUNTRY_NAME,ENTITY.ZIP_CODE");
            sSQL.Append(" FROM CLAIM_ADJUSTER");
            sSQL.Append(" INNER JOIN ENTITY ON ENTITY.ENTITY_ID = CLAIM_ADJUSTER.ADJUSTER_EID");
            sSQL.Append(" LEFT OUTER JOIN STATES ST ON ENTITY.STATE_ID=ST.STATE_ROW_ID ");
            sSQL.Append(" LEFT OUTER JOIN CODES  C ON ENTITY.COUNTRY_CODE=C.CODE_ID  AND C.TABLE_ID  = " + objCache.GetTableId("COUNTRY").ToString()); // 35758
            sSQL.Append(" LEFT OUTER JOIN CODES_TEXT CT ON CT.CODE_ID =C.CODE_ID ");
            sSQL.Append(" WHERE CLAIM_ID = " + sParentCodeID);

            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" AND UPPER(LAST_NAME) LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
            }
            else
            {
                sSQL.Append(" AND LAST_NAME LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
            }
        }

        private string GetTableName(CodeTypeRequestParam p_objRequest)
        {
            string sSystemTableName;
            if (p_objRequest.FormName.ToUpper().Equals("ADJUSTERS") || p_objRequest.FormName.ToUpper().Equals("CLAIM_ADMIN_TPA") || p_objRequest.FormName.ToUpper().Equals("WC_DEF_CLAIM_ADMIN") || p_objRequest.FormName.ToUpper().Equals("INSURERS") || p_objRequest.FormName.ToUpper().Equals("DEFAULT_PARENT") || p_objRequest.FormName.ToUpper().Equals("TAX_ENTITY"))
            {
                sSystemTableName = p_objRequest.FormName.ToUpper();
            }
            else
            {
                sSystemTableName = "EMPLOYEES";
            }

            return sSystemTableName;
        }

        private void GetOracleSenstiveQuery(bool bOracleCaseInSensitive, StringBuilder sSQL, string sSystemTableName, SysSettings objSysSetting, string escapeSequence, string p_sLookupString)
        {
            if (bOracleCaseInSensitive)
            {
                sSQL.Append(" WHERE UPPER(E.LAST_NAME) LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
                sSQL.Append(" AND UPPER(E.LAST_NAME) >= ~p_sIndexupper~ ");
                if (!objSysSetting.UseEntityRole)
                {
                    sSQL.Append(" AND UPPER(G.SYSTEM_TABLE_NAME)= ~SYSTEMTABLENAME~");
                    this.sqlParameters.Add("SYSTEMTABLENAME", sSystemTableName.ToUpper());
                }
            }
            else
            {
                sSQL.Append(" WHERE E.LAST_NAME LIKE '" + p_sLookupString + "'" + escapeSequence + " ");
                sSQL.Append(" AND E.LAST_NAME >= ~p_sIndex~ ");
                if (!objSysSetting.UseEntityRole)
                {
                    sSQL.Append(" AND G.SYSTEM_TABLE_NAME= ~SYSTEMTABLENAME~");
                    this.sqlParameters.Add("SYSTEMTABLENAME", sSystemTableName);
                }
            }

            if (objSysSetting.UseEntityRole && (sSystemTableName.ToUpper() == "ADJUSTERS" || sSystemTableName.ToUpper().Equals("CLAIM_ADMIN_TPA") || sSystemTableName.ToUpper().Equals("WC_DEF_CLAIM_ADMIN") || sSystemTableName.ToUpper().Equals("INSURERS") || sSystemTableName.ToUpper().Equals("DEFAULT_PARENT") || sSystemTableName.ToUpper().Equals("TAX_ENTITY")))
            {
                this.GetFormSpecificErOnQuery(sSQL, sSystemTableName);
            }
        }

        private void GetFormSpecificErOnQuery(StringBuilder sSQL, string sSystemTableName)
        {
            string codeIds = this.GetCategoryCodeId(sSystemTableName);
            if (!string.IsNullOrEmpty(codeIds))
            {
                sSQL.Append(" AND EC.CODE_ID IN (" + codeIds + ")");
            }
            else
            {
                throw new RMAppException(string.Format(Globalization.GetString("Claims.CatergoryNotConfigured.Error", this.m_iClientId), sSystemTableName));
            }
        }

        private string GetCategoryCodeId(string sSystemTableName)
        {
            List<string> codeIds = new List<string>();
            string sql = $"SELECT ct.SHORT_CODE FROM CODES_TEXT ct JOIN CODES c ON c.CODE_ID = ct.CODE_ID JOIN GLOSSARY g ON g.TABLE_ID = c.TABLE_ID WHERE ct.CODE_DESC = '{sSystemTableName}' AND g.SYSTEM_TABLE_NAME = 'ER_CATEGORY' AND c.DELETED_FLAG = 0";
            string shortCode = string.Empty;
            using (DbReader objReader = DbFactory.ExecuteReader(this.m_userLogin.objRiskmasterDatabase.ConnectionString, sql))
            {
                if (objReader.Read())
                {
                    shortCode = Convert.ToString(objReader.GetValue("SHORT_CODE"));
                }
            }

            if (!string.IsNullOrEmpty(shortCode))
            {
                sql = $"SELECT C.CODE_ID FROM CODES C INNER JOIN CODES D ON C.RELATED_CODE_ID = D.CODE_ID INNER JOIN GLOSSARY G ON D.TABLE_ID = G.TABLE_ID WHERE G.SYSTEM_TABLE_NAME = 'ER_CATEGORY' AND D.SHORT_CODE = '{shortCode}' AND c.DELETED_FLAG = 0 ";
                using (DbReader objReader = DbFactory.ExecuteReader(this.m_userLogin.objRiskmasterDatabase.ConnectionString, sql))
                {
                    while (objReader.Read())
                    {
                        codeIds.Add(Convert.ToString(objReader.GetValue("CODE_ID")));
                    }
                }
            }

            return string.Join(",", codeIds);
        }

        private void GetSelectQuery(StringBuilder sSQL, string sRecordsPerPage)
        {
            if (this.m_bIsOracle)
            {
                sSQL.Append("SELECT * FROM ( SELECT");
            }
            else
            {
                sSQL.Append("SELECT DISTINCT TOP " + sRecordsPerPage);
            }

            sSQL.Append(" E.ENTITY_ID, E.LAST_NAME, E.FIRST_NAME, E.ADDR1, E.CITY, E.EMAIL_ADDRESS,ST.STATE_NAME ,CT.CODE_DESC COUNTRY,E.ZIP_CODE ");   // avipinsrivas Start : Worked for 7480 (Issue of 4634 - Epic 340)//35758 Add Address detail
            if (this.m_bIsOracle)
            {
                sSQL.Append(",ROW_NUMBER() OVER (PARTITION BY E.LAST_NAME ORDER BY E.LAST_NAME) ROWNUMBER");
            }

            sSQL.Append(" FROM ENTITY E ");
        }

        private void GetPaymentsOracleSPecificQuery(StringBuilder sSQL, string sRecordsPerPage)
        {
            if (this.m_bIsOracle)
            {
                sSQL.Append(" ) WHERE ROWNUM <= " + sRecordsPerPage);
            }
        }

        private void GetPaymentsSelectQuery(StringBuilder sSQL, string sRecordsPerPage)
        {
            if (this.m_bIsOracle)
            {
                sSQL.Append("SELECT * FROM ( SELECT");
            }
            else
            {
                sSQL.Append("SELECT DISTINCT TOP " + sRecordsPerPage);
            }

            sSQL.Append(" FUNDS.TRANS_ID,FUNDS.CTL_NUMBER ");
            if (this.m_bIsOracle)
            {
                sSQL.Append(",ROW_NUMBER() OVER (PARTITION BY FUNDS.TRANS_ID ORDER BY FUNDS.TRANS_ID) ROWNUMBER");
            }

            sSQL.Append(" FROM FUNDS ");
        }

        private bool IsMultiLingual()
        {
            if (string.IsNullOrEmpty(this.useMultiLingual))
            {
                this.useMultiLingual = RMConfigurationManager.GetAppSetting(this.configuration, "UseMultiLingual", this.m_iClientId, Conversion.ConvertStrToInteger(this.m_sLanguageCode), this.authToken).ToString(); // RMA-57212
            }

            if (this.useMultiLingual == "false")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private StringBuilder PrepareMultilingualQuery(string p_sSQL, string p_sTableName)
        {
            StringBuilder sReturn = new StringBuilder();
            int sBaseLangCode = Conversion.ConvertStrToInteger(RMConfigurationManager.GetAppSetting(this.configuration, "RMABaseLangCodeWithCulture", this.m_iClientId, Conversion.ConvertStrToInteger(this.m_sLanguageCode), this.authToken).ToString().Split('|')[0]);
            int iIndex = p_sSQL.IndexOf("ORDER BY");
            int iOrderIndex = -1;
            string sOrderByCmd = p_sSQL.Substring(iIndex);
            string sOrderByQuery = string.Empty;
            string[] arrOrderByQueries = null;
            p_sSQL = p_sSQL.Replace(sOrderByCmd, string.Empty);
            StringBuilder sOrderBy = new StringBuilder();
            this.sqlParameters.Add("p_sTableName", p_sTableName);
            if (!string.IsNullOrEmpty(sOrderByCmd))
            {
                arrOrderByQueries = sOrderByCmd.Split(',');
                int i = 1;
                foreach (string sQuery in arrOrderByQueries)
                {
                    sOrderByQuery = sQuery.Replace("ORDER BY", string.Empty);
                    sOrderByQuery = sOrderByQuery.Trim();
                    iOrderIndex = p_sSQL.IndexOf(sOrderByQuery, 0);
                    sOrderByQuery = p_sSQL.Substring(iOrderIndex, sOrderByQuery.Length);
                    p_sSQL = p_sSQL.Remove(iOrderIndex, sOrderByQuery.Length);
                    p_sSQL = p_sSQL.Insert(iOrderIndex, sOrderByQuery + " CODE" + i);
                    sOrderBy.Append(sOrderBy + sQuery.Replace(sOrderByQuery, " CODE" + i) + ",");
                    i++;
                }
            }

            sReturn.Append(p_sSQL.Replace("1033", this.m_sLanguageCode.ToString()) + " UNION " + p_sSQL.Replace("1033", sBaseLangCode.ToString()) + @" AND CODES.CODE_ID NOT IN (SELECT CODES.CODE_ID FROM CODES INNER JOIN CODES_TEXT
                                          ON CODES.CODE_ID = CODES_TEXT.CODE_ID WHERE CODES.TABLE_ID = (SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = '~p_sTableName~') AND CODES_TEXT.LANGUAGE_CODE = " + this.m_sLanguageCode.ToString() + ")");
            if (!string.IsNullOrEmpty(sOrderBy.ToString()))
            {
                string sComma = sOrderBy.ToString().Substring(sOrderBy.Length - 1, 1);
                if (!string.IsNullOrEmpty(sComma))
                {
                    sOrderBy.Append(sOrderBy.ToString().Substring(0, sOrderBy.Length - 1));
                }

                sReturn.Append(sOrderBy.ToString());
            }

            return sReturn;
        }

        /// <summary>
        /// Formatted lookup filtered options.
        /// </summary>
        /// <param name="p_sSQL">SQL Query.</param>
        /// <param name="sConnectionString">Connection String.</param>
        /// <param name="bIsSecurityDB">Security DB ID.</param>
        /// <param name="p_iPageNumber">Page No.</param>
        /// <param name="objCache">Cache object.</param>
        /// <param name="objSyssettings">Sys Setting object.</param>
        /// <param name="liablityLosses">Liability Loss Default Value.</param>
        /// <returns>Returns the formatted lookup filtered options.</returns>
        private CodeListType GetQuickLookupData(string p_sSQL, string sConnectionString, bool bIsSecurityDB, int p_iPageNumber, LocalCache objCache, SysSettings objSyssettings, bool liablityLosses = false)
        {
            string sText = string.Empty;
            string parentText = string.Empty;
            int iCodeID;
            CodeListType retCodes = null;
            int iRecordCount = 0;
            bool bInSuccess;
            int iRecordsPerPage;
            string sRecordsPerPage = string.Empty;
            int iStartIndex;
            int iEndIndex;
            int iTotalNumberOfPages = 0;
            int iLoopCounter = 0;
            DataSet objDS;
            DataTable dt = null;
            try
            {
                retCodes = new CodeListType();
                if (!string.IsNullOrEmpty(p_sSQL))
                {
                    retCodes.Codes = new System.Collections.Generic.List<CodeType>();
                    objDS = this.GetRecordCount(p_sSQL, sConnectionString, bIsSecurityDB, objCache, ref iRecordCount, ref sRecordsPerPage);
                    iRecordsPerPage = Conversion.CastToType<int>(sRecordsPerPage, out bInSuccess);
                    QuickCodeType code = null;
                    this.GetPagingSpecificData(ref p_iPageNumber, iRecordCount, iRecordsPerPage, out iStartIndex, out iEndIndex, ref iTotalNumberOfPages);
                    retCodes.PageCount = iTotalNumberOfPages.ToString();
                    retCodes.ThisPage = p_iPageNumber.ToString();

                    // foreach (DataRow dr in dt.Rows)
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        if (iLoopCounter >= iStartIndex && iLoopCounter <= iEndIndex)
                        {
                            code = new QuickCodeType();
                            iCodeID = Conversion.ConvertObjToInt(dr[0], this.m_iClientId);
                            code.Id = iCodeID;

                            // create innertext by combining all the columns
                            sText = string.Empty;

                            // Prashant MITS 35072 starts- Commented
                            this.GetFormattedString(liablityLosses, ref sText, objDS, dr, ref code);
                            code.Desc = sText;
                            code.ParentDesc = parentText;
                            code.RelatedCodeId = objCache.GetRelatedCodeId(iCodeID);

                            // For the parent
                            this.GetParent(bIsSecurityDB, objCache, iCodeID, code);
                            retCodes.Codes.Add(code);
                        }
                        else
                        {
                            if (iLoopCounter > iEndIndex)
                            {
                                break;
                            }
                        }

                        iLoopCounter++;
                    }
                }

                retCodes.IsEntityRoleEnabled = objSyssettings.UseEntityRole;
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.QuickLookup.Error", this.m_iClientId), p_objExp);
            }
            finally
            {
                if (dt != null)
                {
                    dt.Clear();
                    dt.Dispose();
                }
            }

            return retCodes;
        }

        private void GetParent(bool bIsSecurityDB, LocalCache objCache, int iCodeID, CodeType code)
        {
            if (!bIsSecurityDB)
            {
                code.ParentShortCode = objCache.GetShortCode(objCache.GetRelatedCodeId(iCodeID)) + " " + objCache.GetCodeDesc(objCache.GetRelatedCodeId(iCodeID));
            }
        }

        private DataSet GetRecordCount(string p_sSQL, string sConnectionString, bool bIsSecurityDB, LocalCache objCache, ref int iRecordCount, ref string sRecordsPerPage)
        {
            DataSet objDS;
            using (objDS = DbFactory.ExecuteDataSet(sConnectionString, p_sSQL, this.sqlParameters, this.m_iClientId)) // asharma431 for RMA-26788
            {
                if (objDS.Tables.Count > 0)
                {
                    iRecordCount = objDS.Tables[0].Rows.Count;
                }
            }

            if (!bIsSecurityDB)
            {
                // akaur9 11/03/2011 gets the user limit from the main DB not from the security DB so putiing the stmt the if block MITS 26518
                objCache.GetSystemInfo("QCKLKPUP_USER_LIMIT", ref sRecordsPerPage);
            }

            return objDS;
        }

        private void GetPagingSpecificData(ref int p_iPageNumber, int iRecordCount, int iRecordsPerPage, out int iStartIndex, out int iEndIndex, ref int iTotalNumberOfPages)
        {
            if (p_iPageNumber > 0)
            {
                if (iRecordCount > iRecordsPerPage)
                { // MGaba2:MITS 18913:Deleting record was disabling links
                    iTotalNumberOfPages = (int)Math.Ceiling((double)iRecordCount / iRecordsPerPage);
                }
                else
                {
                    iTotalNumberOfPages = 1;
                }

                iStartIndex = (p_iPageNumber - 1) * iRecordsPerPage;
                iEndIndex = iStartIndex + (iRecordsPerPage - 1);
                if (iEndIndex > (iRecordCount - 1))
                {
                    if (p_iPageNumber != 1 && (iRecordCount == iStartIndex))
                    {
                        p_iPageNumber -= 1;
                        iStartIndex = (p_iPageNumber - 1) * iRecordsPerPage;
                        iEndIndex = iStartIndex + (iRecordsPerPage - 1);
                    }
                    else
                    {
                        iEndIndex = iRecordCount - 1;
                    }
                }
            }
            else
            {
                iStartIndex = 0;
                iEndIndex = iRecordCount - 1;
            }
        }

        private void GetFormattedString(bool liablityLosses, ref string sText, DataSet objDS, DataRow dr, ref QuickCodeType code)
        {
            string sHoldValue = string.Empty; // Parijat : MITS 18834
            string sReaderValue; // Prashant MITS 35072
            foreach (DataColumn col in objDS.Tables[0].Columns)
            {
                if (col.Ordinal == 0)
                {
                    continue;
                }

                sReaderValue = col.ColumnName.ToUpper().ToString();
                if (liablityLosses)
                {
                    this.LibilityLossText(ref sText, dr, ref sHoldValue, sReaderValue);
                }
                else
                {
                    GetLookUptext(ref sText, dr, ref sHoldValue, sReaderValue, ref code);
                }
            }
        }

        private void LibilityLossText(ref string sText, DataRow dr, ref string sHoldValue, string sReaderValue)
        {
            switch (sReaderValue)
            {
                case "LAST_NAME":
                    sText = Conversion.ConvertObjToStr(dr[sReaderValue]);
                    break;
                case "FIRST_NAME":
                    if (!string.IsNullOrEmpty(Conversion.ConvertObjToStr(dr[sReaderValue])))
                    {
                        sText = sText + ", " + Conversion.ConvertObjToStr(dr[sReaderValue]);
                    }

                    break;

                default:
                    sHoldValue = Conversion.ConvertObjToStr(dr[sReaderValue]);
                    if (sHoldValue != string.Empty && sHoldValue != null)
                    {
                        sText = sText + sHoldValue + " ";
                    }

                    break;
            }
        }

        private CodeListType GetPaymentControlQuickLookupData(string p_sSQL, string sConnectionString, bool bIsSecurityDB, int p_iPageNumber, LocalCache objCache)
        {
            string sText;
            int iCodeID;
            CodeListType retCodes = null;
            int iRecordCount = 0;
            bool bInSuccess;
            int iRecordsPerPage;
            string sRecordsPerPage = string.Empty;
            int iStartIndex;
            int iEndIndex;
            int iTotalNumberOfPages = 0;
            int iLoopCounter = 0;
            DataSet objDS;
            DataTable dt = null;
            try
            {
                retCodes = new CodeListType();
                if (!string.IsNullOrEmpty(p_sSQL))
                {
                    retCodes.Codes = new System.Collections.Generic.List<CodeType>();
                    objDS = this.GetRecordCount(p_sSQL, sConnectionString, bIsSecurityDB, objCache, ref iRecordCount, ref sRecordsPerPage);
                    iRecordsPerPage = Conversion.CastToType<int>(sRecordsPerPage, out bInSuccess);
                    QuickCodeType code = null;
                    this.GetPagingSpecificData(ref p_iPageNumber, iRecordCount, iRecordsPerPage, out iStartIndex, out iEndIndex, ref iTotalNumberOfPages);
                    retCodes.PageCount = iTotalNumberOfPages.ToString();
                    retCodes.ThisPage = p_iPageNumber.ToString();

                    // foreach (DataRow dr in dt.Rows)
                    foreach (DataRow dr in objDS.Tables[0].Rows)
                    {
                        if (iLoopCounter >= iStartIndex && iLoopCounter <= iEndIndex)
                        {
                            code = new QuickCodeType();
                            iCodeID = Conversion.ConvertObjToInt(dr[0], this.m_iClientId);
                            code.Id = iCodeID;
                            sText = Conversion.ConvertObjToStr(dr[1]);
                            code.Desc = sText;
                            retCodes.Codes.Add(code);
                        }
                        else
                        {
                            if (iLoopCounter > iEndIndex)
                            {
                                break;
                            }
                        }

                        iLoopCounter++;
                    }
                }
            }
            catch (Exception p_objExp)
            {
                throw new RMAppException(Globalization.GetString("CodesListManager.QuickLookup.Error", this.m_iClientId), p_objExp);
            }
            finally
            {
                if (dt != null)
                {
                    dt.Clear();
                    dt.Dispose();
                }
            }

            return retCodes;
        }
    }
}