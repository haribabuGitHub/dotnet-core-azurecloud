// <copyright file="SearchResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.RMApp;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// Class to generate search results.
    /// </summary>
    public class SearchResults
    {
        private readonly List<string> tablelist = null;
        private readonly List<string> tablelsadded = null;
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private string fromClause = string.Empty;
        private string whereClause = string.Empty;

        /// <summary>
        /// The phone numbers included.
        /// </summary>
        private bool phoneNumbersIncluded = false;

        /// <summary>
        /// The addresses included.
        /// </summary>
        private bool addressesIncluded = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResults"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        public SearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
            this.tablelist = new List<string>();
            this.tablelsadded = new List<string>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResults"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="objConnection">objConnection.</param>
        public SearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, DbConnection objConnection)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = objConnection;
            this.tablelist = new List<string>();
            this.tablelsadded = new List<string>();
        }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        public DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets the Database Type.
        /// </summary>
        public string DatabaseType { get; set; }

        /// <summary>
        /// Gets or sets the select org levels.
        /// </summary>
        /// <value>
        /// The select org levels.
        /// </value>
        public string SelOrgLevels { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the table.
        /// </summary>
        /// <value>
        /// The name of the table.
        /// </value>
        public string TableName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is org sec.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is org sec; otherwise, <c>false</c>.
        /// </value>
        public bool IsOrgSec { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether print search.
        /// </summary>
        public bool PrintSearch { get; set; }

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        public long TotalRecords { get; set; }

        /// <summary>
        /// Gets or sets the select org levels.
        /// </summary>
        /// <value>
        /// The select org levels.
        /// </value>

        /// <summary>
        /// Gets or sets the pi parent comp.
        /// </summary>
        /// <value>
        /// The  parent comp.
        /// </value>
        public string PiParentComp { get; set; }

        /// <summary>
        /// Gets or sets the system settings global.
        /// </summary>
        /// <value>
        /// The system settings global.
        /// </value>
        public SysSettings SysSettingsGlobal { get; set; }

        /// <summary>
        /// Does the claim search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="claimData">The  claim data.</param>
        /// <param name="objSearchRun">The Search Run.</param>
        public void DoClaimSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string claimData, SearchRun objSearchRun, Dictionary<string, string> dTempTables)
        {
            string queryFields = objSearchRun.SearchQueryFields;
            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;

            this.whereClause = string.Empty;
            this.fromClause = "CLAIM";
            this.tablelsadded.Add("CLAIM");
            using (LocalCache objLocalCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings))
            {
                this.AddClaimSuppinSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddEventinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery);
                this.AddClaimantinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddAdjusterinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddUnitXclaiminClaimSearch(arrLstDisplayTables, arrLstQueryTables, criteriaQuery, objLocalCache);
                this.AddPropertyinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddPropertyLossinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddLitigationinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddCommentsinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery);
                this.AddProgressNotesinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref queryFields);
                this.AddArbitrationinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddLeaveinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddDefendantinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddChildreninClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddFundsinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddSubrogationinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddPolicyinClaimSearch(arrLstDisplayTables, arrLstQueryTables, dTempTables);
                this.AddLiabilityLossinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddPolicyEnhinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
                this.AddSuppMultiValueinSearch(arrLstDisplayTables, "CLAIM");
                this.UpdateClaimSearchCriteria(ref criteriaQuery, ref queryFields, ref justFieldNames);
                this.CreateSMVAlias(arrLstQueryTables, "CLAIM.CLAIM_ID");
                string sql = this.FetchClaimLobs(objLocalCache);
                this.AppendWhereClause(sql);
            }

            claimData = this.GetResultString(objSearchRun, justFieldNames, orderBy, "CLAIM.CLAIM_ID");
        }

        /// <summary>
        /// Does the entity search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="p_sEntityData">p_sEntityData.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        public void DoEntitySearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string p_sEntityData, SearchRun objSearchRun)
        {
            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;

            this.whereClause = string.Empty;
            this.fromClause = "ENTITY";
            this.tablelsadded.Add("ENTITY");

            string where = string.Empty;

            this.SetWhereClauseExcludedRole(objSearchRun);

            if (this.SysSettingsGlobal.StatusActive)
            {
                string presentDate = Conversion.ToDbDate(Conversion.GetOverRideDate(this.userLogin.ClientId, this.configuration, this.connectionStrings));
                where = where + " ( ENTITY.EFFECTIVE_DATE <='" + presentDate + "'  OR ENTITY.EFFECTIVE_DATE IS NULL OR ENTITY.EFFECTIVE_DATE ='')";
                where = where + " AND ( ENTITY.EXPIRATION_DATE >='" + presentDate + "'  OR ENTITY.EXPIRATION_DATE IS NULL OR ENTITY.EXPIRATION_DATE ='')";
                this.AppendWhereClause(where);
            }
            else
            {
                justFieldNames = justFieldNames + ",ENTITY.EFFECTIVE_DATE EFFDATE,ENTITY.EXPIRATION_DATE EXPDATE";
            }

            this.SetWhereClauseOnEntityTableRestrict(objSearchRun, criteriaQuery);
            this.SetWhereClauseOnOrgSec();
            this.AddEntityChildInEnitySearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun);
            this.AddSuppMultiValueinSearch(arrLstDisplayTables, "ENTITY");

            ////Now Supplimental Multi-Code Field allowed
            this.CreateSMVAlias(arrLstQueryTables, "ENTITY.ENTITY_ID");
            ////add on actual criteria
            if (criteriaQuery.Trim() != string.Empty)
            {
                this.AppendWhereClause(criteriaQuery);
            }

            if (this.addressesIncluded && !this.phoneNumbersIncluded)
            {
                justFieldNames += ",ENTITY_X_ADDRESSES.ADDRESS_ID";
            }
            else if (this.phoneNumbersIncluded && !this.addressesIncluded)
            {
                justFieldNames += ",ADDRESS_X_PHONEINFO.PHONE_ID";
            }

            if (this.SelOrgLevels != string.Empty)
            {
                if (this.SysSettingsGlobal.UseEnhPolFlag == 0)
                {
                    this.tablelist.Add("POLICY p");
                    this.tablelist.Add("POLICY_X_INSURED pxi");
                }
                else
                {
                    this.tablelist.Add("POLICY_ENH p");
                    this.tablelist.Add("POLICY_X_INSRD_ENH pxi");
                }

                if (this.TableName == "INSURERS")
                {
                    where = " entity.entity_id = p.insurer_eid AND p.policy_id = pxi.policy_id AND pxi.insured_eid IN (" + this.SelOrgLevels + ")";
                    this.AppendWhereClause(where);
                }
                else if (this.TableName == "BROKER")
                {
                    where = "  entity.entity_id = p.BROKER_EID AND p.policy_id = pxi.policy_id AND pxi.insured_eid IN (" + this.SelOrgLevels + ")";
                    this.AppendWhereClause(where);
                }
            }

            if (!this.SysSettingsGlobal.StatusActive)
            {
                justFieldNames = justFieldNames + ", ENTITY.EFFECTIVE_DATE, ENTITY.EXPIRATION_DATE ";
            }

            p_sEntityData = this.GetResultString(objSearchRun, justFieldNames, orderBy, "ENTITY.ENTITY_ID");
        }

        /// <summary>
        /// Does the payment search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="p_sPaymentData">p_sEntityData.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        public void DoPaymentSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string p_sPaymentData, SearchRun objSearchRun)
        {
            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;
            string queryFields = objSearchRun.SearchQueryFields;

            this.whereClause = string.Empty;
            this.fromClause = "FUNDS";
            this.tablelsadded.Add("FUNDS");

            this.AddFundsChildInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun, ref queryFields);
            this.CreateSMVAlias(arrLstQueryTables, "FUNDS.TRANS_ID");

            if (criteriaQuery.Trim() != string.Empty)
            {
                this.AppendWhereClause(criteriaQuery);
            }

            p_sPaymentData = this.GetResultString(objSearchRun, justFieldNames, orderBy, "FUNDS.TRANS_ID");
        }

        /// <summary>
        /// Generate the search results.
        /// </summary>
        /// <param name="outputPath">outputPath.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="arrlstFieldTypes">arrlstFieldTypes.</param>
        /// <param name="arrlstColumnHeaders">arrlstColumnHeaders.</param>
        /// <param name="resultData">resultData.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        /// <returns>Search Results.</returns>
        public long GenJsonResults(string outputPath, SearchRun objSearchRun, ref Results objSearchResultList, ArrayList arrlstFieldTypes, ArrayList arrlstColumnHeaders, string resultData, IHttpContextAccessor httpContextAccessor)
        {
            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            long rowStart = Convert.ToInt32(objSearchRun.RowStart);
            long catId = objSearchRun.CatId;
            string sysEx = objSearchRun.SysEx;
            int searchViewId = objSearchRun.ViewId;
            string searchCatType;
            long claimCount;
            int fieldCount = 0;
            long maxLoop;
            FileInfo objFile;
            string[] arrClaimWholeData;
            string[] arrClaimWholeDataSeparator = { "|^|" };
            string[] arrClaimSpecificDataSeparator = { "~*~" };
            LocalCache objCache;
            string gridID;
            SearchAdditionalParameters objAdditionalParamters;
            List<IDictionary<string, object>> lstResponse;
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            lstResponse = new List<IDictionary<string, object>>();

            if (rowStart == 0)
            {
                rowStart = 1;
            }
            ////Nuke any existing search result cache files
            if (outputPath.Trim().Length > 0)
            {
                objFile = new FileInfo(outputPath + "\\searchresults-uid" + this.userLogin.UserId + ".xml");
                if (objFile.Exists)
                {
                    objFile.Delete();
                }
            }

            arrClaimWholeData = resultData.Split(arrClaimWholeDataSeparator, System.StringSplitOptions.None);
            string[] arrClaimSpecificData;
            if (arrClaimWholeData.Length > 0)
            {
                arrClaimSpecificData = arrClaimWholeData[0].Split(arrClaimSpecificDataSeparator, System.StringSplitOptions.None);
                fieldCount = arrClaimSpecificData.Length - 1;
            }

            maxLoop = arrClaimWholeData.Length;
            this.TotalRecords = long.Parse(objSearchRun.TotalRecords);
            long rowEnd = (rowStart - 1) + pageSize;
            if (rowEnd > (this.TotalRecords - 1))
            {
                rowEnd = this.TotalRecords;
            }

            objCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings);
            objAdditionalParamters = new SearchAdditionalParameters
            {
                UseEntityRole = this.SysSettingsGlobal.UseEntityRole.ToString(),
            };
            objSearchResultList = new Results();
            gridID = "search_" + searchViewId.ToString();
            for (claimCount = 0; claimCount < maxLoop; claimCount++)
            {
                dynamic dynamicExpando = new ExpandoObject();
                var objResponseJson = dynamicExpando as IDictionary<string, object>;
                arrClaimSpecificData = arrClaimWholeData[claimCount].Split(arrClaimSpecificDataSeparator, System.StringSplitOptions.None);
                objSearchResultsHelper.GetLinkOnCategoryId(catId, ref arrClaimSpecificData, ref fieldCount, objCache, objResponseJson, httpContextAccessor);

                if (arrClaimSpecificData[0].Length == 0)
                {
                    continue;
                }

                objResponseJson["pid"] = arrClaimSpecificData[0];
                dynamic objParm = new ExpandoObject();
                objParm.catId = catId;
                objParm.objCache = objCache;
                objParm.arrlstColumnHeaders = arrlstColumnHeaders;
                objParm.ignoreDynamiSearchSsnMask = objSearchRun.IgnoreDynamiSearchSsnMask;
                objParm.viewId = objSearchRun.ViewId;
                objParm.donotFormatDate = objSearchRun.DonotFormatDate;
                this.BindResponseJsonColumnHeader(objParm, arrlstFieldTypes, ref arrClaimSpecificData, ref fieldCount, objResponseJson);

                lstResponse.Add(objResponseJson);
            }

            searchCatType = catId switch
            {
                ////Claim search
                ConstGlobals.CLAIMSEARCH => "claim",
                ConstGlobals.ENTITYSEARCH => "entity",
                ConstGlobals.PAYMENTSEARCH => "funds",

                _ => throw new Claims.ExceptionTypes.RMAppException("Search not identified"),
            };
            objSearchResultList.AdditionalParams = new SearchAdditionalParameters();
            objAdditionalParamters.UseEntityRole = this.SysSettingsGlobal.UseEntityRole.ToString();
            objAdditionalParamters.SearchCat = Convert.ToString(searchCatType);
            objSearchResultList.List = lstResponse;
            objAdditionalParamters.TotalCount = this.TotalRecords.ToString();
            objAdditionalParamters.RowStart = rowStart.ToString();
            objAdditionalParamters.PageSize = pageSize.ToString();
            objAdditionalParamters.TotalPages = (((this.TotalRecords - 1) / pageSize) + 1).ToString();
            objAdditionalParamters.Sysex = sysEx;
            objAdditionalParamters.RowEnd = rowEnd.ToString();
            objAdditionalParamters.GridID = gridID;
            objSearchResultList.AdditionalParams = objAdditionalParamters;

            return ((this.TotalRecords - 1) / pageSize) + 1;
        }

        private void AddFundsChildInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun, ref string queryFields)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            this.tablelist.Add("PAYEE_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "PAYEE_ENTITY.ENTITY_ID", " ENTITY PAYEE_ENTITY");
            this.tablelist.Add("MAILTO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_EID", "MAILTO_ENTITY.ENTITY_ID", "MAILTO_ENTITY");
            this.tablelist.Add("MAILTO_ADDRESS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_ADDRESS_ID", "MAILTO_ADDRESS.ADDRESS_ID", "MAILTO_ADDRESS");
            this.tablelist.Add("FUNDS_TRANS_SPLIT");
            this.tablelist.Add("RESERVE_CURRENT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.RC_ROW_ID", "RESERVE_CURRENT.RC_ROW_ID", "RESERVE_CURRENT");
            this.tablelist.Add("FUNDS_ACCOUNT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.ACCOUNT_ID", "FUNDS_ACCOUNT.ACCOUNT_ID", "FUNDS_ACCOUNT");
            this.tablelist.Add("CLAIM");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIM");
            this.tablelist.Add("CLAIMANT_ENTITY");
            this.tablelist.Add("CLAIMANT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIMANT", "CLAIMANT.PRIMARY_CLMNT_FLAG = -1");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", "ENTITY CLAIMANT_ENTITY");
            this.tablelist.Add("ADJUSTER_ENTITY");
            this.tablelist.Add("CLAIM");
            this.tablelist.Add("CLAIM_ADJUSTER");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJ.CLAIM_ID", "FUNDS.CLAIM_ID", " CLAIM CLAIM_ADJ");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJ.CLAIM_ID", "CLAIM_ADJUSTER.CLAIM_ID", " CLAIM_ADJUSTER");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJUSTER_EID", "ADJUSTER_ENTITY.ENTITY_ID", " ADJUSTER_ENTITY");
            this.tablelist.Add("FUNDS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");
            this.tablelist.Add("FUNDS_TRANS_SPLIT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP");
            this.tablelist.Add("FUNDS_TRANS_SPLIT_BENEFIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT");
            this.tablelist.Add("FUNDS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON") && objSearchRun.Criteria.Contains("HOLD_REASON"))
            {
                this.tablelist.Add("GLOSSARY");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "HOLD_REASON.ON_HOLD_ROW_ID", "HOLD_REASON");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "HOLD_REASON.ON_HOLD_TABLE_ID", "GLOSSARY.TABLE_ID", "GLOSSARY", "GLOSSARY.SYSTEM_TABLE_NAME = 'FUNDS'");
            }
            else if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON"))
            {
                queryFields = queryFields.Replace("HOLD_REASON.", "HOLD_REASON_FUNDS.");
            }

            if (objSearchRun.Criteria.Contains("PAYEE_ENT_ID_TYPE"))
            {
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PAYEE_ENTITY.ENTITY_ID", "PAYEE_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE PAYEE_ENT_ID_TYPE", "PAYEE_ENT_ID_TYPE.DELETED_FLAG = 0");
            }

            this.tablelist.Add("CLAIMANT_ENT_ID_TYPE");
            this.tablelist.Add("CLAIMANT_ENTITY");
            this.tablelist.Add("CLAIMANT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIMANT", "CLAIMANT.PRIMARY_CLMNT_FLAG = -1");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", " ENTITY CLAIMANT_ENTITY");

            if (objSearchRun.Criteria.Contains("CLAIMANT_ENT_ID_TYPE"))
            {
                this.tablelist.Add("CLAIMANT_ENT_ID_TYPE");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE CLAIMANT_ENT_ID_TYPE", "CLAIMANT_ENT_ID_TYPE.DELETED_FLAG = 0");
            }
        }

        private void SetWhereClauseExcludedRole(SearchRun objSearchRun)
        {
            string where = " ENTITY.ENTITY_ID > 0 AND ENTITY.DELETED_FLAG = 0";
            if (!this.SysSettingsGlobal.UseEntityRole && !string.IsNullOrEmpty(this.PiParentComp))
            {
                string excludedRole = CommonFunctions.GetPIIncludedRoles(this.userLogin.objRiskmasterDatabase.ConnectionString, this.PiParentComp, true, false, true);

                if (!string.IsNullOrEmpty(excludedRole))
                {
                    if (objSearchRun.EntityTableRestrict > 0)
                    {
                        where = string.Concat(where, " AND ENTITY.ENTITY_TABLE_ID IN (", excludedRole, ",", objSearchRun.EntityTableRestrict, ")");
                    }
                    else
                    {
                        where = string.Concat(where, " AND ENTITY.ENTITY_TABLE_ID IN (", excludedRole, ")");
                    }
                }
            }

            this.AppendWhereClause(where);
        }

        private void SetWhereClauseOnEntityTableRestrict(SearchRun objSearchRun, string criteriaQuery)
        {
            string where;
            if (objSearchRun.EntityTableRestrict >= 1005 && objSearchRun.EntityTableRestrict <= 1012)
            {
                where = " ENTITY.ENTITY_TABLE_ID = " + objSearchRun.EntityTableRestrict;
                this.AppendWhereClause(where);
            }
            else if (objSearchRun.EntityTableRestrict > 0 && !this.SysSettingsGlobal.UseEntityRole)
            {
                where = "  ENTITY.ENTITY_TABLE_ID = {0}" + objSearchRun.EntityTableRestrict;
                this.AppendWhereClause(where);
            }
            else if (objSearchRun.EntityTableRestrict == -1 || objSearchRun.EntityTableRestrict == 0)
            {
                this.GetTableID(criteriaQuery);
                if (objSearchRun.SysEx != null)
                {
                    this.GetDataToFilterOtherPeople(objSearchRun);
                }
                else if (objSearchRun.EntityTableRestrict == -1)
                {
                    if (this.SysSettingsGlobal.UseEntityRole)
                    {
                        where = " (ENTITY.ENTITY_TABLE_ID=0) ";
                    }
                    else
                    {
                        where = "  (ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012) ";
                    }

                    this.AppendWhereClause(where);
                }
            }
            else if (objSearchRun.EntityTableRestrict == ConstGlobals.OrgheiSearchParm)
            {
                where = " (ENTITY.ENTITY_TABLE_ID >= 1005 AND ENTITY.ENTITY_TABLE_ID <= 1012)";
                this.AppendWhereClause(where);
            }
        }

        private void GetDataToFilterOtherPeople(SearchRun objSearchRun)
        {
            bool filterOtherPeople = false;
            string where;
            if (objSearchRun.SysEx != string.Empty && objSearchRun.SysEx.IndexOf("bFunds") != -1)
            {
                using (DbReader objReader = this.DbConnection.ExecuteReader("SELECT * FROM SYS_PARMS"))
                {
                    if (objReader.Read())
                    {
                        filterOtherPeople = Convert.ToBoolean(objReader.GetValue("FILTER_OTH_PEOPLE"));
                    }
                }

                if (this.SysSettingsGlobal.UseEntityRole)
                {
                    where = " (ENTITY.ENTITY_TABLE_ID = 0)";
                    this.AppendWhereClause(where);
                }
                else
                {
                    if (filterOtherPeople)
                    {
                        where = " ((ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012) AND ENTITY.ENTITY_TABLE_ID <> 1046)"; ////mwc 05/13/2003
                    }
                    else
                    {
                        where = " (ENTITY.ENTITY_TABLE_ID < 1005 OR ENTITY.ENTITY_TABLE_ID > 1012)";
                    }

                    this.AppendWhereClause(where);
                }
            }
        }

        private void GetTableID(string criteriaQuery)
        {
            string tableId;
            StringBuilder sbtableIds = new StringBuilder();
            string stableIds = string.Empty;
            if (this.TableName == "PHYSICIANS,MEDICAL_STAFF,EMPLOYEES" && criteriaQuery == string.Empty && this.SysSettingsGlobal.PhysicianSearchFlag)
            {
                using (DbReader objReader = this.DbConnection.ExecuteReader("SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID  AND GLOSSARY.SYSTEM_TABLE_NAME IN ( 'PHYSICIANS','MEDICAL_STAFF','EMPLOYEES' ) ORDER BY GLOSSARY_TEXT.TABLE_NAME"))
                {
                    while (objReader.Read())
                    {
                        tableId = objReader.GetValue(0).ToString();
                        sbtableIds.Append(tableId + ",");
                    }
                }

                stableIds = sbtableIds.ToString();
                stableIds = stableIds[0..^1];
                string where = "  ENTITY.ENTITY_TABLE_ID IN (" + stableIds + ")";
                this.AppendWhereClause(where);
            }
        }

        private void SetWhereClauseOnOrgSec()
        {
            bool entityAdmin = false;

            if (this.IsOrgSec)
            {
                string sqlAdmin = "SELECT GROUP_ENTITIES FROM ORG_SECURITY INNER JOIN GROUP_MAP ON ORG_SECURITY.GROUP_ID = GROUP_MAP.SUPER_GROUP_ID INNER JOIN ORG_SECURITY_USER ON GROUP_MAP.GROUP_ID = ORG_SECURITY_USER.GROUP_ID WHERE USER_ID = " + this.userLogin.UserId;
                using (DbReader objDBReader = this.DbConnection.ExecuteReader(sqlAdmin))
                {
                    while (objDBReader.Read())
                    {
                        entityAdmin = objDBReader["GROUP_ENTITIES"].ToString() == "<ALL>";
                    }
                }
            }

            if (this.IsOrgSec && !entityAdmin)
            {
                string where = " SEC_DEPT_EID IN (SELECT ENTITY_ID FROM ENTITY_MAP,ORG_SECURITY_USER,GROUP_MAP WHERE ORG_SECURITY_USER.GROUP_ID=GROUP_MAP.GROUP_ID AND GROUP_MAP.SUPER_GROUP_ID = ENTITY_MAP.GROUP_ID AND ORG_SECURITY_USER.USER_ID=" + this.userLogin.UserId + ")";
                this.AppendWhereClause(where);
            }
        }

        /// <summary>
        /// AddEntitySupinEnitySearch.
        /// </summary>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="arrLstQueryTables">arrLstQueryTables.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        private void AddEntityChildInEnitySearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun)
        {
            if (objSearchRun.EntityTableRestrict == ConstGlobals.CUSTOMHIERARCHSEARCH)
            {
                this.tablelist.Add("GLOSSARY");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_TABLE_ID", "GLOSSARY.TABLE_ID", "GLOSSARY", " GLOSSARY.GLOSSARY_TYPE_CODE=11 ");
            }

            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "ADDRESS") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "ADDRESS"))
            {
                arrLstDisplayTables.Add("ENTITY_X_ADDRESSES");
                this.addressesIncluded = true;
            }

            this.tablelist.Add("ENTITY_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_SUPP.ENTITY_ID", "ENTITY_SUPP");
            this.tablelist.Add("ENT_X_CONTACTINFO");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_X_CONTACTINFO.ENTITY_ID", "ENT_X_CONTACTINFO");
            this.tablelist.Add("ENT_X_OPERATINGAS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_X_OPERATINGAS.ENTITY_ID", "ENT_X_OPERATINGAS");
            this.tablelist.Add("ADDRESS_X_PHONEINFO");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ADDRESS_X_PHONEINFO.ENTITY_ID", "ADDRESS_X_PHONEINFO");
            this.tablelist.Add("ENTITY_X_ADDRESSES");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_ADDRESSES.ENTITY_ID", "ENTITY_X_ADDRESSES");
            this.tablelist.Add("ADDRESS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY_X_ADDRESSES.ADDRESS_ID", "ADDRESS.ADDRESS_ID", "ADDRESS");
            this.tablelist.Add("ENTITY_X_CODELICEN");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_CODELICEN.ENTITY_ID", "ENTITY_X_CODELICEN");
            this.tablelist.Add("ENT_ID_TYPE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENT_ID_TYPE.ENTITY_ID", "ENT_ID_TYPE", "  ENT_ID_TYPE.DELETED_FLAG = 0");
            if (this.SysSettingsGlobal.UseEntityRole)
            {
                this.tablelist.Add("ENTITY_X_CATEGORY");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ENTITY.ENTITY_ID", "ENTITY_X_CATEGORY.ENTITY_ID", "ENTITY_X_CATEGORY");
            }

            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "ADDRESS_X_PHONEINFO"))
            {
                this.phoneNumbersIncluded = true;
            }
        }

        private string FormatOrderBy(List<Tuple<string, string>> orderByList)
        {
            StringBuilder searchOrderBy = new StringBuilder();
            if (orderByList.Count == 0)
            {
                return string.Empty;
            }

            foreach (Tuple<string, string> orderby in orderByList)
            {
                if (searchOrderBy.Length > 0)
                {
                    searchOrderBy.Append(",");
                }

                string tablealias;
                switch (orderby.Item2)
                {
                    case "codelookuptext":
                        tablealias = ("CD_" + orderby.Item1).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".SHORT_CODE ");
                        this.CreateOuterJoin(tablealias + ".CODE_ID", orderby.Item1, " CODES " + tablealias);
                        break;
                    case "state":
                        tablealias = ("ST_" + orderby.Item1).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".STATE_ID ");
                        this.CreateOuterJoin(tablealias + ".STATE_ROW_ID", orderby.Item1, " STATES " + tablealias);
                        break;
                    case "orghlookuptext":
                        tablealias = ("ORG_" + orderby.Item1).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".ABBREVIATION ");
                        this.CreateOuterJoin(tablealias + ".ENTITY_ID", orderby.Item1, " ENTITY " + tablealias);
                        break;
                    case "tablelist":
                        tablealias = ("TBL_" + orderby.Item1).Replace(".", "_").Substring(0, 30);
                        searchOrderBy.Append(" ").Append(tablealias).Append(".TABLE_NAME ");
                        this.CreateOuterJoin(tablealias + ".TABLE_ID", orderby.Item1, " GLOSSARY_TEXT " + tablealias);
                        break;
                    default:
                        searchOrderBy.Append(" ").Append(orderby.Item1).Append(" ");
                        break;
                }
            }

            return searchOrderBy.ToString();
        }

        private bool CreateSqlJoin(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "", bool bclearlist = true)
        {
            bool breturn = false;
            if (arrLstQueryTables.Count > 0 && this.tablelist.Count > 0 && arrLstQueryTables.Where(x => this.tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateInnerJoin(joinleftclause, joinrightclause, jointable, additionalCondition);
                breturn = true;
            }
            else if (arrLstDisplayTables.Count > 0 && this.tablelist.Count > 0 && arrLstDisplayTables.Where(x => this.tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateOuterJoin(joinleftclause, joinrightclause, jointable, additionalCondition);
                breturn = true;
            }

            if (bclearlist && this.tablelist.Count > 0)
            {
                this.tablelist.Clear();
            }

            return breturn;
        }

        private void AppendWhereClause(string condition)
        {
            if (!string.IsNullOrEmpty(condition))
            {
                if (this.whereClause != string.Empty)
                {
                    this.whereClause += " AND ";
                }

                this.whereClause = this.whereClause + " " + condition;
            }
        }

        private void CreateInnerJoin(string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "")
        {
            string stemp;
            if (!string.IsNullOrEmpty(additionalCondition))
            {
                stemp = " INNER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause + " AND " + additionalCondition;
            }
            else
            {
                stemp = " INNER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause;
            }

            if (!this.tablelsadded.Contains(jointable))
            {
                this.tablelsadded.Add(jointable);
                this.fromClause += stemp;
            }
        }

        private void CreateOuterJoin(string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "")
        {
            string stemp;
            if (!string.IsNullOrEmpty(additionalCondition))
            {
                stemp = " LEFT OUTER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause + " AND " + additionalCondition;
            }
            else
            {
                stemp = " LEFT OUTER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause;
            }

            if (!this.tablelsadded.Contains(jointable.Trim()))
            {
                this.tablelsadded.Add(jointable.Trim());
                this.fromClause += stemp;
            }
        }

        private void BindResponseJsonColumnHeader(dynamic objParm, ArrayList arrlstFieldTypes, ref string[] arrClaimSpecificData, ref int fieldCount, IDictionary<string, object> objResponseJson)
        {
            int currField;
            string tmp;
            string columnHeader;
            ArrayList arrlstColumnHeaders = objParm.arrlstColumnHeaders;
            LocalCache objCache = objParm.objCache;
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            for (currField = 1; currField < fieldCount; ++currField)
            {
                if (currField > arrlstFieldTypes.Count)
                {
                    break;
                }

                tmp = objSearchResultsHelper.FormatDisplayField(objParm, arrClaimSpecificData[currField], currField, arrlstFieldTypes, objCache, this.userLogin.objUser.NlsCode.ToString());

                ////Save data
                columnHeader = objSearchResultsHelper.ReplaceSpecialCharacterToWords(arrlstColumnHeaders[currField - 1].ToString());

                if ((currField - 1) == 0 && (tmp == null || tmp == string.Empty))
                {
                    tmp = "No Data";
                }

                if (arrlstFieldTypes[currField - 1].ToString() == GlobalConstants.CURRENCY)
                {
                    objResponseJson[columnHeader] = tmp.Substring(0, 1) == "-" || tmp.Substring(0, 1) == "(" ? "(" + tmp.Substring(1).Replace(")", string.Empty) + ")" : tmp;
                }
                else
                {
                    objResponseJson[columnHeader] = tmp;
                }
            }
        }

        private void AddClaimantinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIMANT");
            this.tablelist.Add("CLAIMANT_ENTITY");
            this.tablelist.Add("CLAIMANT_ATTORNEY");
            this.tablelist.Add("CLAIMANT_EMPLOYEE");
            this.tablelist.Add("ORG_EMPLOYEE_ENTITY");
            this.tablelist.Add("CLAIMANT_SUPP");
            bool bAddClaimantInSearch = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIMANT.CLAIM_ID", "CLAIMANT");
            this.tablelist.Add("CLAIMANT_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_EID", "CLAIMANT_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_ENTITY");
            if (bAddClaimantInSearch)
            {
                this.tablelist.Add("CLAIMANT_EMPLOYEE");
                this.tablelist.Add("ORG_EMPLOYEE_ENTITY");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_EID", "CLAIMANT_EMPLOYEE.EMPLOYEE_EID", "EMPLOYEE CLAIMANT_EMPLOYEE");
                this.tablelist.Add("ORG_EMPLOYEE_ENTITY");
                this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_EMPLOYEE.DEPT_ASSIGNED_EID", "ORG_EMPLOYEE_ENTITY.ENTITY_ID", "ENTITY ORG_EMPLOYEE_ENTITY");
            }

            this.tablelist.Add("CLAIMANT_ATTORNEY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.ATTORNEY_EID", "CLAIMANT_ATTORNEY.ENTITY_ID", "ENTITY CLAIMANT_ATTORNEY");
            this.tablelist.Add("CLAIMANT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_ROW_ID", "CLAIMANT_SUPP.CLAIMANT_ROW_ID", "CLAIMANT_SUPP");
        }

        private void AddAdjusterinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("ADJUSTER_ENTITY");
            this.tablelist.Add("ADJUST_DATED_TEXT");
            this.tablelist.Add("CLAIM_ADJ_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_ADJUSTER.CLAIM_ID", "CLAIM_ADJUSTER");
            this.tablelist.Add("CLAIM_ADJ_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJ_ROW_ID", "CLAIM_ADJ_SUPP.ADJ_ROW_ID", "CLAIM_ADJ_SUPP");
            this.tablelist.Add("ADJUSTER_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJUSTER_EID", "ADJUSTER_ENTITY.ENTITY_ID", "ENTITY ADJUSTER_ENTITY");
            this.tablelist.Add("ADJUST_DATED_TEXT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJ_ROW_ID", "ADJUST_DATED_TEXT.ADJ_ROW_ID", "ADJUST_DATED_TEXT");
        }

        private void AddUnitXclaimQuotationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, bool unitxclaimadded, string criteriaQuery, LocalCache objLocalCache)
        {
            this.tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            this.tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            this.tablelist.Add("CLAIM_X_QUOTATION");
            bool bquotationadded = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION.CLAIM_ID", "CLAIM_X_QUOTATION");

            if (bquotationadded && criteriaQuery.Contains(objLocalCache.GetCodeId("VQ", "QUOTATION_TYPE").ToString()))
            {
                if (!unitxclaimadded)
                {
                    this.CreateInnerJoin("CLAIM.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "UNIT_X_CLAIM");
                }

                this.CreateInnerJoin("CLAIM_X_QUOTATION.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION");
            }

            this.tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_QUOTATIONS_DETAILS.QUOTATION_ID", "CLAIM_X_QUOTATION.QUOTATION_ID", "CLAIM_QUOTATIONS_DETAILS");
        }

        private void AddUnitXclaiminClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, string criteria, LocalCache localCache)
        {
            this.tablelist.Add("UNIT_X_CLAIM");
            this.tablelist.Add("VEHICLE");
            this.tablelist.Add("UNIT_X_CLAIM_SUPP");
            this.tablelist.Add("VEHICLE_ENTITY");
            this.tablelist.Add("SALVAGE_UNIT");
            this.tablelist.Add("UNITSALVAGE_INPOSS_NAME");
            this.tablelist.Add("UNITSALVAGE_YARD_ADD");
            this.tablelist.Add("POLICYHOLDER_ENTITY");
            this.tablelist.Add("COMPANY_ENTITY");
            this.tablelist.Add("UNTSALVAGE_OWNER_NAME");
            bool unitxclaimadded = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "UNIT_X_CLAIM");

            this.AddUnitXclaimQuotationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, unitxclaimadded, criteria, localCache);
            this.tablelist.Add("POLICYHOLDER_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.POLICYHOLDER_ENTITY", "POLICYHOLDER_ENTITY.ENTITY_ID", "ENTITY POLICYHOLDER_ENTITY");
            this.tablelist.Add("COMPANY_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.COMPANY", "COMPANY_ENTITY.ENTITY_ID", "ENTITY COMPANY_ENTITY");
            this.tablelist.Add("VEHICLE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.UNIT_ID", "VEHICLE.UNIT_ID", "VEHICLE");
            this.tablelist.Add("UNIT_X_CLAIM_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.UNIT_ROW_ID", "UNIT_X_CLAIM_SUPP.UNIT_ROW_ID", "UNIT_X_CLAIM_SUPP");
            this.tablelist.Add("VEHICLE_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.DRIVER_EID", "VEHICLE_ENTITY.ENTITY_ID", "ENTITY VEHICLE_ENTITY");
            this.AddUnitSalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
        }

        private void AddUnitSalvageinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("SALVAGE_UNIT");
            this.tablelist.Add("UNITSALVAGE_INPOSS_NAME");
            this.tablelist.Add("UNITSALVAGE_YARD_ADD");
            this.tablelist.Add("UNTSALVAGE_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.PARENT_ID", "UNIT_X_CLAIM.UNIT_ROW_ID", "SALVAGE SALVAGE_UNIT", " SALVAGE_UNIT.PARENT_NAME = 'UnitXClaim'");
            this.tablelist.Add("SALVAGE_UNIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.BUYER_EID", "UNTSALVAGE_OWNER_NAME.ENTITY_ID", "ENTITY UNTSALVAGE_OWNER_NAME");
            this.tablelist.Add("SALVAGE_UNIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.POSSESSION_OF", "UNITSALVAGE_INPOSS_NAME.ENTITY_ID", "ENTITY UNITSALVAGE_INPOSS_NAME");
            this.tablelist.Add("SALVAGE_UNIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.SALVAGE_YARD_ADDR_ID", "UNITSALVAGE_YARD_ADD.ADDRESS_ID", "ENTITY_X_ADDRESSES UNITSALVAGE_YARD_ADD");
        }

        private void AddPropertyQuotationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (((objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "CLAIM_X_QUOTATION"))
                    || (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "CLAIM_QUOTATIONS_DETAILS"))
                    || (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "QUOTATION_SUPP"))
                    || (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_QUOTATION"))
                    || (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_QUOTATIONS_DETAILS"))
                    || (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "QUOTATION_SUPP")))

                   && !objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_X_QUOTATION"))
            {
                this.CreateInnerJoin("CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION.CLAIM_ID", "CLAIM_X_QUOTATION");
            }
        }

        private void AddPropertyinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_X_PROPERTY");
            this.tablelist.Add("PROPERTY_UNIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PROP_ROW_ID", "CLAIM_X_PROPERTY.PROP_ROW_ID", "CLAIM_X_PROPERTY");
            this.tablelist.Add("PROPERTY_UNIT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PROPERTY_UNIT.PROPERTY_ID", "PROPERTY_UNIT.PROPERTY_ID", "PROPERTY_UNIT");
            this.AddPropertyQuotationinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
        }

        private void AddPropertyLossinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("PROPERTY_OWNER_NAME");
            this.tablelist.Add("CLAIM_X_PROPERTYINVOLVED");
            this.tablelist.Add("CLAIM_X_PROPERTYLOSS_SUPP");
            this.tablelist.Add("SALVAGE");
            this.tablelist.Add("PROPERTY_PHOLDER_NAME");
            this.tablelist.Add("CLAIM_X_PROPERTYLOSS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_PROPERTYLOSS.CLAIM_ID", "CLAIM_X_PROPERTYLOSS");
            this.tablelist.Add("PROPERTY_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.OWNER", "PROPERTY_OWNER_NAME.ENTITY_ID", "ENTITY PROPERTY_OWNER_NAME");
            this.tablelist.Add("PROPERTY_PHOLDER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.POLICYHOLDER", "PROPERTY_PHOLDER_NAME.ENTITY_ID", "ENTITY PROPERTY_PHOLDER_NAME");
            this.tablelist.Add("CLAIM_X_PROPERTYLOSS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "CLAIM_X_PROPERTYLOSS_SUPP.ROW_ID", "CLAIM_X_PROPERTYLOSS_SUPP");
            this.tablelist.Add("CLAIM_X_PROPERTYINVOLVED");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "CLAIM_X_PROPERTYINVOLVED.ROW_ID", "CLAIM_X_PROPERTYINVOLVED");
            this.AddPropertySalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
        }

        private void AddPropertySalvageinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("SALVAGE");
            this.tablelist.Add("PROPSALVAGE_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "SALVAGE.PARENT_ID", "SALVAGE", " SALVAGE.PARENT_NAME = 'ClaimXPropertyLoss'");
            this.tablelist.Add("PROPSALVAGE_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE.BUYER_EID", "PROPSALVAGE_OWNER_NAME.ENTITY_ID", "ENTITY PROPSALVAGE_OWNER_NAME");
        }

        private void AddLitigationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_X_LITIGATION");
            this.tablelist.Add("LIT_ATTORNEY");
            this.tablelist.Add("EXPERT");
            this.tablelist.Add("LITIGATION_SUPP");
            this.tablelist.Add("EXPERT_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_LITIGATION.CLAIM_ID", "CLAIM_X_LITIGATION");
            this.tablelist.Add("LIT_ATTORNEY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "LIT_ATTORNEY.ENTITY_ID", "CLAIM_X_LITIGATION.CO_ATTORNEY_EID", "ENTITY LIT_ATTORNEY");
            this.tablelist.Add("EXPERT");
            this.tablelist.Add("EXPERT_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LITIGATION.LITIGATION_ROW_ID", "EXPERT.LITIGATION_ROW_ID", "EXPERT");
            this.tablelist.Add("EXPERT_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EXPERT_ENTITY.ENTITY_ID", "EXPERT.EXPERT_EID", "ENTITY EXPERT_ENTITY");
            this.tablelist.Add("LITIGATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LITIGATION.LITIGATION_ROW_ID", "LITIGATION_SUPP.LITIGATION_ROW_ID", "LITIGATION_SUPP");
        }

        private void AddCommentsinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery)
        {
            this.tablelist.Add("COMMENTS_TEXTCLAIM");
            bool bcommentsadded = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "COMMENTS_TEXTCLAIM.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTCLAIM");
            if (bcommentsadded)
            {
                string temp = string.Empty;
                int index = criteriaQuery.IndexOf("UPPER(LTRIM(RTRIM(COMMENTS_TEXTCLAIM");
                if (index == -1)
                {
                    index = criteriaQuery.IndexOf("LTRIM(RTRIM(COMMENTS_TEXTCLAIM");
                }

                if (index == -1)
                {
                    index = criteriaQuery.IndexOf("COMMENTS_TEXTCLAIM");
                }

                if (index != -1)
                {
                    index -= 1;    //// To include the bracket '(' before COMMENTCLAIM
                    temp = criteriaQuery.Substring(index);
                    criteriaQuery = criteriaQuery.Replace(temp, string.Empty);
                    index = temp.IndexOf("AND");
                    if (index != -1)
                    {
                        criteriaQuery += temp.Substring(index + 3);
                        temp = temp.Substring(0, index);
                    }

                    criteriaQuery = criteriaQuery.TrimEnd();
                    if (criteriaQuery.EndsWith("AND"))
                    {
                        criteriaQuery = criteriaQuery[0..^3];
                    }
                }

                this.CreateInnerJoin("CLAIM.CLAIM_ID", "COMMENTS_TEXTCLAIM.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTCLAIM");
                this.AppendWhereClause(" COMMENTS_TEXTCLAIM.ATTACH_TABLE LIKE 'CLAIM'  ");
                this.AppendWhereClause(temp);
            }
        }

        private void AddProgressNotesinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string queryFields)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_PRG_NOTE"))
            {
                this.CreateInnerJoin("CLAIM.CLAIM_ID", "CLAIM_PRG_NOTE.CLAIM_ID", "CLAIM_PRG_NOTE");
                if (queryFields.Contains("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH"))
                {
                    queryFields = this.DatabaseType == Constants.DB_ORACLE ? queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(SUBSTR(NOTE_MEMO_CARETECH,0,4000) AS VARCHAR2(4000))") : queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(NOTE_MEMO_CARETECH AS VARCHAR(MAX))");
                }
            }
            else if (objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "CLAIM_PRG_NOTE"))
            {
                if (queryFields.Contains("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH"))
                {
                    queryFields = this.DatabaseType == Constants.DB_ORACLE ? queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(SUBSTR(NOTE_MEMO_CARETECH,0,4000) AS VARCHAR2(4000))") : queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(NOTE_MEMO_CARETECH AS VARCHAR(MAX))");
                }

                this.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_PRG_NOTE.CLAIM_ID", "CLAIM_PRG_NOTE");
            }
        }

        private void AddArbitrationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_X_ARB");
            this.tablelist.Add("ARBITRATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_ARB.CLAIM_ID", "CLAIM_X_ARB");

            this.tablelist.Add("ARBITRATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ARBITRATION_SUPP.ARBITRATION_ROW_ID", "CLAIM_X_ARB.ARBITRATION_ROW_ID", "ARBITRATION_SUPP");

            this.tablelist.Add("CLAIM_X_MEDIATION");
            this.tablelist.Add("MEDIATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_MEDIATION.CLAIM_ID", "CLAIM_X_MEDIATION");

            this.tablelist.Add("MEDIATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_MEDIATION.MEDIATION_ROW_ID", "MEDIATION_SUPP.MEDIATION_ROW_ID", "MEDIATION_SUPP");

            this.tablelist.Add("UNIT_STAT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "UNIT_STAT.CLAIM_ID", "UNIT_STAT");
        }

        private void AddLeaveinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_LEAVE");
            this.tablelist.Add("LEAVE_RB_ENTITY");
            this.tablelist.Add("CLAIM_LV_X_DETAIL");
            this.tablelist.Add("CLAIM_LV_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_LEAVE.CLAIM_ID", "CLAIM_LEAVE");

            this.tablelist.Add("LEAVE_RB_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.REVIEWER_EID", "LEAVE_RB_ENTITY.ENTITY_ID", "ENTITY LEAVE_RB_ENTITY");

            this.tablelist.Add("CLAIM_LV_X_DETAIL");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.LEAVE_ROW_ID", "CLAIM_LV_X_DETAIL.LEAVE_ROW_ID", "CLAIM_LV_X_DETAIL");

            this.tablelist.Add("CLAIM_LV_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.LEAVE_ROW_ID", "CLAIM_LV_SUPP.LEAVE_ROW_ID", "CLAIM_LV_SUPP");
        }

        private void AddDefendantinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("DEFENDANT");
            this.tablelist.Add("DEFEND_ENTITY");
            this.tablelist.Add("DEFEND_ATTORNEY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "DEFENDANT.CLAIM_ID", "DEFENDANT");

            this.tablelist.Add("DEFEND_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "DEFENDANT.DEFENDANT_EID", "DEFEND_ENTITY.ENTITY_ID", "ENTITY DEFEND_ENTITY");

            this.tablelist.Add("DEFEND_ATTORNEY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "DEFENDANT.ATTORNEY_EID", "DEFEND_ATTORNEY.ENTITY_ID", "ENTITY DEFEND_ATTORNEY");
        }

        private void AddChildreninClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLIENT_PROGRAM");
            this.tablelist.Add("CLIENT_PROGRAM_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLIENT_PROG_ID", "CLIENT_PROGRAM.CLIENT_PROG_ID", "CLIENT_PROGRAM");

            this.tablelist.Add("MCO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.MCO_EID", "MCO_ENTITY.ENTITY_ID", "ENTITY MCO_ENTITY");

            this.tablelist.Add("CATASTROPHE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CATASTROPHE_ROW_ID", "CATASTROPHE.CATASTROPHE_ROW_ID", "CATASTROPHE");

            this.tablelist.Add("CATASTROPHE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_SUPP.CLAIM_ID", "CLAIM_SUPP");
        }

        private void AddFundsinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("FUNDS");
            this.tablelist.Add("FUNDS_SUPP");
            this.tablelist.Add("PAYEE_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "FUNDS");

            this.tablelist.Add("FUNDS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");

            this.tablelist.Add("PAYEE_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "ENTITY.ENTITY_ID", "ENTITY PAYEE_ENTITY");
        }

        private void AddSubrogationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_X_SUBRO");
            this.tablelist.Add("SUBRO_SPECIALIST_ENTITY");
            this.tablelist.Add("SUBRO_ADVPARTY_ENTITY");
            this.tablelist.Add("SUBRO_COMPANY_ENTITY");
            this.tablelist.Add("SUBRO_ADJUSTER_ENTITY");
            this.tablelist.Add("SUBROGATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_SUBRO.CLAIM_ID", "CLAIM_X_SUBRO");

            this.tablelist.Add("SUBRO_SPECIALIST_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_SPECIALIST_EID", "SUBRO_SPECIALIST_ENTITY.ENTITY_ID", "ENTITY SUBRO_SPECIALIST_ENTITY");

            this.tablelist.Add("SUBRO_ADVPARTY_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADVERSE_PARTY_EID", "SUBRO_ADVPARTY_ENTITY.ENTITY_ID", "ENTITY SUBRO_ADVPARTY_ENTITY");

            this.tablelist.Add("SUBRO_COMPANY_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADVERSE_INS_CO_EID", "SUBRO_COMPANY_ENTITY.ENTITY_ID", "ENTITY SUBRO_COMPANY_ENTITY");

            this.tablelist.Add("SUBRO_ADJUSTER_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADV_ADJUSTER_EID", "SUBRO_ADJUSTER_ENTITY.ENTITY_ID", "ENTITY SUBRO_ADJUSTER_ENTITY");

            this.tablelist.Add("SUBROGATION_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUBROGATION_ROW_ID", "SUBROGATION_SUPP.SUBROGATION_ROW_ID", "SUBROGATION_SUPP");
        }

        private void AddPolicyinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, Dictionary<string, string> dTempTables)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);
            string tempTableName = ConstGlobals.POLICYTEMPTABLE;
            objSearchResultsHelper.GetTempUserData(ref tempTableName);
            this.tablelist.Add(tempTableName);
            this.tablelist.Add("INSURER_ENTITY");
            this.tablelist.Add("POLICY_X_INSURER");
            this.tablelist.Add("REINSURER_ENTITY");
            this.tablelist.Add("POLICY_X_INS_REINS");
            this.tablelist.Add("POLICY_X_CVG_TYPE");
            this.tablelist.Add("POLICY_X_MCO");
            this.tablelist.Add("MCO_ENTITY");
            this.tablelist.Add("POLICY_SUPP");
            bool addpolicysearch = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PRIMARY_POLICY_ID", tempTableName + ".POLICY_ID", tempTableName);
            if (addpolicysearch)
            {
                string defaultColumn = "POLICY.POLICY_ID";
                string columns = dTempTables.FirstOrDefault(x => x.Key == tempTableName).Value.ToString();
                columns = string.IsNullOrEmpty(columns) ? defaultColumn : columns + "," + defaultColumn;
                string tempTable = ConstGlobals.POLICYTEMPTABLE;
                tempTable = tempTable.Replace("[", string.Empty).Replace("]", string.Empty);
                StringBuilder stempsql = new StringBuilder();
                stempsql.Append("SELECT * [INTO ");
                stempsql.Append(tempTable);
                stempsql.Append("]");
                stempsql.Append(" FROM (SELECT  ");
                stempsql.Append(columns);
                stempsql.Append(" FROM CLAIM, POLICY WHERE CLAIM.PRIMARY_POLICY_ID = POLICY.POLICY_ID ");
                stempsql.Append(" UNION ");
                stempsql.Append(" SELECT ");
                stempsql.Append(columns);
                stempsql.Append(" FROM CLAIM,POLICY,CLAIM_X_POLICY WHERE CLAIM.CLAIM_ID = CLAIM_X_POLICY.CLAIM_ID AND POLICY.POLICY_ID = CLAIM_X_POLICY.POLICY_ID) A1 ");

                this.DbConnection.ExecuteNonQuery(objSearchResultsHelper.PrepareTempSQL(stempsql.ToString()));
                this.DbConnection.ExecuteNonQuery(objSearchResultsHelper.PrepareTempSQL("CREATE INDEX CLPOLT_" + this.userLogin.UserId + " ON " + tempTableName + "(POLICY_ID)"));
            }

            this.tablelist.Add("POLICY_X_CVG_TYPE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_CVG_TYPE.POLICY_ID", tempTableName + ".POLICY_ID", "POLICY_X_CVG_TYPE");

            this.tablelist.Add("POLICY_X_MCO");
            this.tablelist.Add("MCO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.POLICY_ID", tempTableName + ".POLICY_ID", "POLICY_X_MCO");

            this.tablelist.Add("MCO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.MCO_EID", "MCO_ENTITY.ENTITY_ID", "ENTITY MCO_ENTITY");

            this.tablelist.Add("POLICY_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, tempTableName + ".POLICY_ID", "POLICY_SUPP.POLICY_ID", "POLICY_SUPP");
        }

        private void AddLiabilityLossinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_X_LIABILITYLOSS");
            this.tablelist.Add("CLAIM_X_LIABILITYLOSS_SUPP");
            this.tablelist.Add("LIABILTY_PARTY_NAME");
            this.tablelist.Add("LIABILTY_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_LIABILITYLOSS.CLAIM_ID", "CLAIM_X_LIABILITYLOSS");

            this.tablelist.Add("LIABILTY_PARTY_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.PARTY_AFFECTED", "LIABILTY_PARTY_NAME.ENTITY_ID", "ENTITY LIABILTY_PARTY_NAME");

            this.tablelist.Add("LIABILTY_OWNER_NAME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.POLICYHOLDER", "LIABILTY_OWNER_NAME.ENTITY_ID", "ENTITY LIABILTY_OWNER_NAME");

            this.tablelist.Add("CLAIM_X_LIABILITYLOSS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.ROW_ID", "CLAIM_X_LIABILITYLOSS_SUPP.ROW_ID", "CLAIM_X_LIABILITYLOSS_SUPP");
        }

        private void AddPolicyEnhinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("POLICY_ENH");
            this.tablelist.Add("INSURER_ENTITY_ENH");
            this.tablelist.Add("POLICY_X_INSRD_ENH");
            this.tablelist.Add("INSURER_ENTITY_ENH");
            this.tablelist.Add("BROKER_ENTITY_ENH");
            this.tablelist.Add("POLICY_X_CVG_ENH");
            this.tablelist.Add("POLICY_X_EXP_ENH");
            this.tablelist.Add("POLICY_X_RTNG_ENH");
            this.tablelist.Add("POLICY_X_MCO_ENH");
            this.tablelist.Add("MCO_ENTITY");
            this.tablelist.Add("POLICY_X_DCNT_ENH");
            this.tablelist.Add("POLICY_X_DTIER_ENH");
            this.tablelist.Add("POLICY_X_TRANS_ENH");
            this.tablelist.Add("POLICY_ENH_SUPP");
            this.tablelist.Add("CVG_SUPP_ENH");
            this.tablelist.Add("EXP_SUPP_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PRIMARY_POLICY_ID", "POLICY_ENH.POLICY_ID", "POLICY_ENH", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_TERM_ENH.POLICY_ID", "POLICY_ENH.POLICY_ID", "POLICY_X_TERM_ENH", " POLICY_X_TERM_ENH.TERM_ID = (SELECT MAX(TERM_ID) FROM POLICY_X_TERM_ENH WHERE POLICY_ID = POLICY_ENH.POLICY_ID)");

            this.tablelist.Add("POLICY_X_MCO_ENH");
            this.tablelist.Add("MCO_ENTITY_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_MCO_ENH.POLICY_ID", "POLICY_X_MCO_ENH", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "MCO_ENTITY_ENH.ENTITY_ID", "POLICY_X_MCO_ENH.MCO_EID", "ENTITY MCO_ENTITY_ENH");

            this.tablelist.Add("INSURER_ENTITY_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.INSURER_EID", "INSURER_ENTITY_ENH.ENTITY_ID", "ENTITY INSURER_ENTITY_ENH");

            this.tablelist.Add("POLICY_X_INSRD_ENH");
            this.tablelist.Add("INSURED_ENTITY_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_INSRD_ENH.POLICY_ID", "POLICY_X_INSRD_ENH", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_INSRD_ENH.INSURED_EID", "INSURED_ENTITY_ENH.ENTITY_ID", "ENTITY INSURED_ENTITY_ENH");

            this.AddPolicyEnhChildreninClaimSearch(arrLstDisplayTables, arrLstQueryTables);
            this.AddPolicyEnhSuppinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
        }

        private void AddPolicyEnhChildreninClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("BROKER_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.BROKER_EID", "BROKER_ENTITY.ENTITY_ID", "ENTITY BROKER_ENTITY");

            this.tablelist.Add("POLICY_X_CVG_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_CVG_ENH.POLICY_ID", "POLICY_X_CVG_ENH", "POLICY_X_CVG_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_CVG_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID) ");

            this.tablelist.Add("POLICY_X_RTNG_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_RTNG_ENH.POLICY_ID", "POLICY_X_RTNG_ENH", "POLICY_X_RTNG_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_RTNG_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            this.tablelist.Add("POLICY_X_DCNT_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_DCNT_ENH.POLICY_ID", "POLICY_X_DCNT_ENH", "POLICY_X_DCNT_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_DCNT_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            this.tablelist.Add("POLICY_X_DTIER_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_DTIER_ENH.POLICY_ID", "POLICY_X_DTIER_ENH", "POLICY_X_DTIER_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_DTIER_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            this.tablelist.Add("POLICY_X_TRANS_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_TRANS_ENH.POLICY_ID", "POLICY_X_TRANS_ENH", "POLICY_X_TRANS_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_TRANS_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            this.tablelist.Add("POLICY_X_TERM_ENH");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_TERM_ENH.POLICY_ID", "POLICY_X_TERM_ENH", "POLICY_X_TERM_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_TERM_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");
        }

        private void AddPolicyEnhSuppinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("POLICY_ENH_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_ENH_SUPP.POLICY_ID", "POLICY_ENH_SUPP");

            this.tablelist.Add("CVG_ENH_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "CVG_ENH_SUPP.POLICY_ID", "CVG_ENH_SUPP");

            this.tablelist.Add("EXP_ENH_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "EXP_ENH_SUPP.POLICY_ID", "EXP_ENH_SUPP");
        }

        private void AddEventinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery)
        {
            this.tablelist.Add("PHYS_SUB_SPECIALTY");
            this.tablelist.Add("PHYS_SUPP");
            this.tablelist.Add("PHYS_ENTITY");
            this.tablelist.Add("PHYSICIAN");
            this.tablelist.Add("PATIENT_SUPP");
            this.tablelist.Add("PATIENT_PROCEDURE");
            this.tablelist.Add("PATIENT_ACT_TAKEN");
            this.tablelist.Add("PI_X_DIAGNOSISVCODES");
            this.tablelist.Add("PATIENT_DIAGNOSIS");
            this.tablelist.Add("PATIENT_DRG_CODES");
            this.tablelist.Add("PAT_PRI_PHYS");
            this.tablelist.Add("PATIENT_ENTITY");
            this.tablelist.Add("PATIENT");
            this.tablelist.Add("PI_X_INJURY");
            this.tablelist.Add("PI_X_BODY_PART");
            this.tablelist.Add("EVENT_QM");
            this.tablelist.Add("EVENT_SUPP");
            this.tablelist.Add("EVENT_CAT");
            this.tablelist.Add("COMMENTS_TEXTEVENT");
            this.tablelist.Add("PI_SUPP");
            this.tablelist.Add("PI_ENTITY");
            this.tablelist.Add("PHYS_PRIVS");
            this.tablelist.Add("PHYS_CERTS");
            this.tablelist.Add("MED_STAFF");
            this.tablelist.Add("MED_ENTITY");
            this.tablelist.Add("MED_STAFF_SUPP");
            this.tablelist.Add("STAFF_PRIVS");
            this.tablelist.Add("STAFF_CERTS");
            this.tablelist.Add("EVENT_X_OUTCOME");
            this.tablelist.Add("EVENT_X_INT_SUPP");
            this.tablelist.Add("INT_SUP_ENTITY");
            this.tablelist.Add("INT_EMP_ENTITY");
            this.tablelist.Add("INT_EB_ENTITY");
            this.tablelist.Add("EVENT_X_INT_CODES");
            this.tablelist.Add("EVENT_X_INTERVENT");
            this.tablelist.Add("PI_X_INJURY_SUPP");
            this.tablelist.Add("EVENT");
            this.tablelist.Add("ORG_ENTITY");
            this.tablelist.Add("PERSON_INVOLVED");
            this.tablelist.Add("ORG_HIE");
            bool addeventsearch = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.EVENT_ID", "EVENT.EVENT_ID", "EVENT");
            if (addeventsearch)
            {
                this.AddEventinSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery);
            }
        }

        private void AddEventChildreninSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery)
        {
            this.AddEventCommentsinSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery);
            this.tablelist.Add("EVENT_X_OSHA");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OSHA.EVENT_ID", "EVENT_X_OSHA");

            this.tablelist.Add("RPTD_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.RPTD_BY_EID", "RPTD_ENTITY.ENTITY_ID", "ENTITY RPTD_ENTITY");

            this.tablelist.Add("EVENT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_SUPP.EVENT_ID", "EVENT_SUPP");

            this.tablelist.Add("EVENT_QM");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_QM.EVENT_ID", "EVENT_QM");

            this.tablelist.Add("EVENT_CAT");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_CAT.CODE_ID", "CODES EVENT_CAT");

            this.tablelist.Add("EVENT_X_OUTCOME");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OUTCOME.EVENT_ID", "EVENT_X_OUTCOME");

            this.tablelist.Add("EVENT_X_OSHA_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OSHA_SUPP.EVENT_ID", "EVENT_X_OSHA_SUPP");

            this.tablelist.Add("ORG_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.DEPT_EID", "ORG_ENTITY.ENTITY_ID", "ENTITY ORG_ENTITY");

            this.tablelist.Add("ORG_HIE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.DEPT_EID", "ORG_HIE.DEPARTMENT_EID", "ORG_HIE");

            this.AddEventInterventioninSearch(arrLstDisplayTables, arrLstQueryTables);
        }

        private void AddEventCommentsinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery)
        {
            this.tablelist.Add("COMMENTS_TEXTEVENT");
            bool commentsadded = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "COMMENTS_TEXTEVENT.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTEVENT");
            if (commentsadded)
            {
                string temp = string.Empty;
                int index = criteriaQuery.IndexOf("UPPER(LTRIM(RTRIM(COMMENTS_TEXTEVENT");
                if (index == -1)
                {
                    index = criteriaQuery.IndexOf("LTRIM(RTRIM(COMMENTS_TEXTEVENT");
                }

                if (index == -1)
                {
                    index = criteriaQuery.IndexOf("COMMENTS_TEXTEVENT");
                }

                if (index != -1)
                {
                    index -= 1;    //// To include the bracket '(' before COMMENTCLAIM
                    temp = criteriaQuery.Substring(index);
                    criteriaQuery = criteriaQuery.Replace(temp, string.Empty);
                    index = temp.IndexOf("AND");
                    if (index != -1)
                    {
                        criteriaQuery += temp.Substring(index + 3);
                        temp = temp.Substring(0, index);
                    }

                    criteriaQuery = criteriaQuery.TrimEnd();
                    if (criteriaQuery.EndsWith("AND"))
                    {
                        criteriaQuery = criteriaQuery[0..^3];
                    }
                }

                this.AppendWhereClause(" COMMENTS_TEXTEVENT.ATTACH_TABLE LIKE 'EVENT' ");
                this.AppendWhereClause(temp);
            }
        }

        private void AddEventInterventioninSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("EVENT_X_INTERVENT");
            this.tablelist.Add("EVENT_X_INT_CODES");
            this.tablelist.Add("INT_EMP_ENTITY");
            this.tablelist.Add("INT_EB_ENTITY");
            this.tablelist.Add("INT_SUP_ENTITY");
            this.tablelist.Add("EVENT_X_INT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_INTERVENT.EVENT_ID", "EVENT_X_INTERVENT");

            this.tablelist.Add("EVENT_X_INT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.INTERVENT_ROW_ID", "EVENT_X_INT_SUPP.INTERVENT_ROW_ID", "EVENT_X_INT_SUPP");

            this.tablelist.Add("EVENT_X_INT_CODES");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.INTERVENT_ROW_ID", "EVENT_X_INT_CODES.INTERVENT_ROW_ID", "EVENT_X_INT_CODES");

            this.tablelist.Add("INT_EB_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.EVALUATOR_EID", "INT_EB_ENTITY.ENTITY_ID", "INT_EB_ENTITY");

            this.tablelist.Add("INT_EMP_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.EMPLOYEE_EID", "INT_EMP_ENTITY.ENTITY_ID", "INT_EMP_ENTITY");

            this.tablelist.Add("INT_SUP_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.SUPERVISOR_EID", "INT_SUP_ENTITY.ENTITY_ID", "INT_SUP_ENTITY");
        }

        private void AddPatientPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("PATIENT");
            this.tablelist.Add("PATIENT_ENTITY");
            this.tablelist.Add("PAT_PRI_PHYS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT.PATIENT_ID", "PATIENT", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT_ENTITY.ENTITY_ID", "PATIENT.PATIENT_EID", "ENTITY PATIENT_ENTITY");

            this.tablelist.Add("PAT_PRI_PHYS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PRI_PHYSICIAN_EID", "PAT_PRI_PHYS.ENTITY_ID", "ENTITY PAT_PRI_PHYS");

            this.tablelist.Add("PATIENT_DRG_CODES");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PATIENT_ID", "PATIENT_DRG_CODES.PATIENT_ID", "PATIENT_DRG_CODES");

            this.tablelist.Add("PATIENT_DIAGNOSIS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PATIENT_ID", "PATIENT_DIAGNOSIS.PATIENT_ID", "PATIENT_DIAGNOSIS");

            this.tablelist.Add("PI_X_DIAGNOSISVCODES");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PI_ROW_ID", "PI_X_DIAGNOSISVCODES.PI_ROW_ID", "PI_X_DIAGNOSISVCODES");

            this.tablelist.Add("PATIENT_ACT_TAKEN");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_ACT_TAKEN.PATIENT_ID", "PATIENT_ACT_TAKEN");

            this.tablelist.Add("PATIENT_PROCEDURE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_PROCEDURE.PATIENT_ID", "PATIENT_PROCEDURE");

            this.tablelist.Add("PATIENT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_SUPP.PATIENT_ID", "PATIENT_SUPP");
        }

        private void AddPhysicianPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("PHYSICIAN");
            this.tablelist.Add("PHYS_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYSICIAN.PHYS_EID", "PHYSICIAN", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_ENTITY.ENTITY_ID", "ENTITY  PHYS_ENTITY");

            this.tablelist.Add("PHYS_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_SUPP.PHYS_EID", "PHYS_SUPP");

            this.tablelist.Add("PHYS_SUB_SPECIALTY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_SUB_SPECIALTY.PHYS_EID", "PHYS_SUB_SPECIALTY");

            this.tablelist.Add("PHYS_PRIVS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_PRIVS.PHYS_EID", "PHYS_PRIVS");

            this.tablelist.Add("PHYS_CERTS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_CERTS.PHYS_EID", "PHYS_CERTS");
        }

        private void AddMedStaffPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("MED_STAFF");
            this.tablelist.Add("MED_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "MED_STAFF.STAFF_EID", "MED_STAFF", bclearlist: false);
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "MED_ENTITY.ENTITY_ID", "MED_STAFF.STAFF_EID", "ENTITY  MED_ENTITY");

            this.tablelist.Add("MED_STAFF_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "MED_STAFF_SUPP.STAFF_EID", "MED_STAFF_SUPP");

            this.tablelist.Add("STAFF_PRIVS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "STAFF_PRIVS.STAFF_EID", "STAFF_PRIVS");

            this.tablelist.Add("STAFF_CERTS");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "STAFF_CERTS.STAFF_EID", "STAFF_CERTS");
        }

        private void AddClaimSuppinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("CLAIM_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_SUPP.CLAIM_ID", "CLAIM_SUPP");
        }

        private void AddPIInSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("PI_ENTITY");
            this.tablelist.Add("PI_SUPP");
            this.tablelist.Add("PI_X_BODY_PART");
            this.tablelist.Add("PI_X_INJURY");
            this.tablelist.Add("PATIENT");
            this.tablelist.Add("PATIENT_ENTITY");
            this.tablelist.Add("PAT_PRI_PHYS");
            this.tablelist.Add("PATIENT_DRG_CODES");
            this.tablelist.Add("PATIENT_DIAGNOSIS");
            this.tablelist.Add("PI_X_DIAGNOSISVCODES");
            this.tablelist.Add("PATIENT_ACT_TAKEN");
            this.tablelist.Add("PATIENT_PROCEDURE");
            this.tablelist.Add("PATIENT_SUPP");
            this.tablelist.Add("PHYSICIAN");
            this.tablelist.Add("PHYS_ENTITY");
            this.tablelist.Add("PHYS_SUPP");
            this.tablelist.Add("PHYS_SUB_SPECIALTY");
            this.tablelist.Add("PHYS_PRIVS");
            this.tablelist.Add("PHYS_CERTS");
            this.tablelist.Add("MED_STAFF");
            this.tablelist.Add("MED_ENTITY");
            this.tablelist.Add("MED_STAFF_SUPP");
            this.tablelist.Add("STAFF_PRIVS");
            this.tablelist.Add("STAFF_CERTS");
            this.tablelist.Add("PI_X_INJURY_SUPP");
            this.tablelist.Add("PERSON_INVOLVED");

            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.EVENT_ID", "EVENT.EVENT_ID", "PERSON_INVOLVED");
        }

        private void AddEventinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery)
        {
            this.AddPIInSearch(arrLstDisplayTables, arrLstQueryTables);
            this.AddEventChildreninSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery);

            this.tablelist.Add("PI_ENTITY");
            this.tablelist.Add("PI_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PI_ENTITY.ENTITY_ID", "ENTITY PI_ENTITY");

            this.tablelist.Add("PI_X_INJURY_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.EVENT_ID", "PERSON_INVOLVED.EVENT_ID", "PERSON_INVOLVED");

            this.tablelist.Add("PI_X_INJURY_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_INJURY_SUPP.PI_ROW_ID", "PI_X_INJURY_SUPP");

            this.tablelist.Add("PI_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_SUPP.PI_ROW_ID", "PI_SUPP");

            this.tablelist.Add("PI_X_BODY_PART");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_BODY_PART.PI_ROW_ID", "PI_X_BODY_PART");

            this.tablelist.Add("PI_X_INJURY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_INJURY.PI_ROW_ID", "PI_X_INJURY");

            this.AddPatientPIinSearch(arrLstDisplayTables, arrLstQueryTables);
            this.AddPhysicianPIinSearch(arrLstDisplayTables, arrLstQueryTables);
            this.AddMedStaffPIinSearch(arrLstDisplayTables, arrLstQueryTables);

            bool personInvIncluded = false;
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            if ((objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "PI_SUPP") && !objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PI_SUPP")) ||
                     objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "PI_ENTITY") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "PERSON_INVOLVED"))
            {
                personInvIncluded = true;
            }

            if (personInvIncluded ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PI_ENTITY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PERSON_INVOLVED") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PI_X_BODY_PART") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PI_X_INJURY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_ENTITY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_DRG_CODES") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_DIAGNOSIS") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PI_X_DIAGNOSISVCODES") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_ACT_TAKEN") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_PROCEDURE") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PATIENT_SUPP") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYSICIAN") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYS_ENTITY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYS_SUPP") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYS_SUB_SPECIALTY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYS_PRIVS") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PHYS_CERTS") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "MED_STAFF") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "MED_ENTITY") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "MED_STAFF_SUPP") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "STAFF_PRIVS") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "STAFF_CERTS") ||
                objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PAT_PRI_PHYS"))
            {
                this.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_LITIGATION.CLAIM_ID", "CLAIM_X_LITIGATION ");
                this.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_POLICY.CLAIM_ID", "CLAIM_X_POLICY");
            }

            if (personInvIncluded && this.fromClause.IndexOf("PERSON_INVOLVED") < 0)
            {
                this.CreateOuterJoin("PERSON_INVOLVED.EVENT_ID", "EVENT.EVENT_ID", "PERSON_INVOLVED");
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(" ( ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.CLAIM_X_LITIGATION + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM_X_LITIGATION.LITIGATION_ROW_ID )");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.CLAIM + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM.CLAIM_ID ) ");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.POLICY + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM_X_POLICY.POLICY_ID ) ");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.EVENT + "' AND PERSON_INVOLVED.PARENT_ROW_ID = EVENT.EVENT_ID ) )");
                this.AppendWhereClause(stringBuilder.ToString());
            }
        }

        private void AddSuppMultiValueinSearch(List<string> arrLstDisplayTables, string searchcatname)
        {
            for (int idx = 0; idx < arrLstDisplayTables.Count; idx++)
            {
                if (arrLstDisplayTables[idx].ToString().IndexOf("SUPP_MULTI_VALUE") != -1)
                {
                    long fieldId = Conversion.ConvertStrToLong(arrLstDisplayTables[idx].ToString().Substring(20));
                    string multiCodeTableAlias = "SMV" + fieldId;
                    switch (searchcatname.ToUpper())
                    {
                        case "CLAIM":
                            this.CreateOuterJoin("CLAIM.CLAIM_ID", multiCodeTableAlias + ".RECORD_ID", "SUPP_MULTI_VALUE" + " " + multiCodeTableAlias, multiCodeTableAlias + ".FIELD_ID = " + fieldId);
                            break;
                        case "ENTITY":
                            this.CreateOuterJoin("ENTITY.ENTITY_ID", multiCodeTableAlias + ".RECORD_ID", "SUPP_MULTI_VALUE" + " " + multiCodeTableAlias, multiCodeTableAlias + ".FIELD_ID = " + fieldId);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private void UpdateClaimSearchCriteria(ref string criteriaQuery, ref string queryFields, ref string justFieldNames)
        {
            if (this.SysSettingsGlobal.UseEntityRole)
            {
                criteriaQuery = criteriaQuery.Replace("PI_ENTITY.ENTITY_TABLE_ID", "PERSON_INVOLVED.ROLE_TABLE_ID");
                queryFields = queryFields.Replace("PI_ENTITY.ENTITY_TABLE_ID", "PERSON_INVOLVED.ROLE_TABLE_ID");
            }

            queryFields = queryFields.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            queryFields = queryFields.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");

            queryFields = queryFields.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");

            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");

            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");
            if (this.whereClause.Contains("EVENT.EVENT_DESCRIPTION LIKE N'"))
            {
                this.whereClause = this.whereClause.Replace("EVENT.EVENT_DESCRIPTION LIKE N'", "EVENT.EVENT_DESCRIPTION LIKE '%");
            }

            this.whereClause = this.whereClause.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            this.whereClause = this.whereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
            this.whereClause = this.whereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");

            if (!string.IsNullOrEmpty(criteriaQuery.Trim()))
            {
                if (criteriaQuery.IndexOf("CLAIM.DTTM_CLOSED") > -1)
                {
                    criteriaQuery = this.DatabaseType == Constants.DB_ORACLE ? criteriaQuery.Replace("CLAIM.DTTM_CLOSED", "SUBSTR(CLAIM.DTTM_CLOSED,1,8)") : criteriaQuery.Replace("CLAIM.DTTM_CLOSED", "SUBSTRING(CLAIM.DTTM_CLOSED,1,8)");
                }
                else if (criteriaQuery.IndexOf("CLAIM.LOSS_DESCRIPTION") > -1)
                {
                    criteriaQuery = this.DatabaseType == Constants.DB_ORACLE ? criteriaQuery.Replace("CLAIM.LOSS_DESCRIPTION", "dbms_lob.substr(CLAIM.LOSS_DESCRIPTION)") : criteriaQuery.Replace("CLAIM.LOSS_DESCRIPTION", "CAST(CLAIM.LOSS_DESCRIPTION AS VARCHAR(MAX))");
                }

                criteriaQuery = criteriaQuery.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");

                this.AppendWhereClause(criteriaQuery);
            }
        }

        /// <summary>
        /// Gets the result string.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="fieldNames">ThefieldNames.</param>
        /// <param name="orderByList">orderByList.</param>
        /// <param name="hipaaColumn">hipaaColumn.</param>
        /// <returns>Result string.</returns>
        private string GetResultString(SearchRun objSearchRun, string fieldNames, List<Tuple<string, string>> orderByList, string hipaaColumn)
        {
            int countExtra = 0;
            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            long rowStart = Convert.ToInt32(objSearchRun.RowStart);
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            if (rowStart == 0)
            {
                rowStart = 1;
            }

            long rowEnd = (rowStart - 1) + pageSize;
            string orderBy = orderByList != null ? this.FormatOrderBy(orderByList) : string.Empty;
            if ((!string.IsNullOrEmpty(hipaaColumn)) && fieldNames.ToUpper().Contains(hipaaColumn))
            {
                if (orderBy.Length > 0)
                {
                    orderBy = orderBy + ", " + hipaaColumn.ToUpper() + " ASC ";
                }
                else
                {
                    orderBy = hipaaColumn.ToUpper() + " ASC ";
                }
            }

            fieldNames = objSearchResultsHelper.ReplaceFieldName(fieldNames);
            string sqlQuery1 = objSearchResultsHelper.PrepareOtherTempSQL(fieldNames, orderBy, rowStart, rowEnd, this.fromClause, this.whereClause, this.PrintSearch);
            StringBuilder objSB = new StringBuilder();

            using (LocalCache objCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings))
            {
                using DbReader objReader = this.DbConnection.ExecuteReader(sqlQuery1);
                while (objReader.Read())
                {
                    for (int j = 0; j < objReader.FieldCount - countExtra; j++)
                    {
                        objSB.Append(Conversion.ConvertObjToStr(objReader.GetValue(j)));
                        objSB.Append("~*~");
                    }

                    objSB.Append("|^|");
                }
            }

            if (rowStart >= 1)
            {
                string sqlCount = "SELECT COUNT(1) FROM " + this.fromClause + " WHERE " + this.whereClause;
                this.TotalRecords = Conversion.ConvertStrToLong(Conversion.ConvertObjToStr(this.DbConnection.ExecuteScalar(sqlCount)));
            }

            objSearchRun.TotalRecords = this.TotalRecords.ToString();
            objSearchRun.RowStart = rowStart.ToString();
            return objSB.ToString();
        }

        /// <summary>
        /// Creates the SMV alias.
        /// </summary>
        /// <param name="arrlstArray">The array list.</param>
        /// <param name="field">The field.</param>
        private void CreateSMVAlias(List<string> arrlstArray, string field)
        {
            for (int bound = 0; bound < arrlstArray.Count; bound++)
            {
                if (arrlstArray[bound].ToString().IndexOf("SUPP_MULTI_VALUE") != -1)
                {
                    this.fromClause = string.IsNullOrEmpty(this.fromClause) ? arrlstArray[bound].ToString() : this.fromClause + "," + arrlstArray[bound];
                    this.AppendWhereClause(field + " = " + arrlstArray[bound].ToString().Substring(17) + ".RECORD_ID");
                }
            }
        }

        private string FetchClaimLobs(LocalCache objLocalCache)
        {
            int addBracket = 0;
            StringBuilder sql = new StringBuilder();
            UserLoginLimits objLimits;
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            SysParms internalSettings = new SysParms(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings);
            objLimits = new UserLoginLimits(this.userLogin.UserId, this.userLogin.GroupId, this.DbConnection, this.userLogin.ClientId);
            using (DataSet objDs = objSearchResultsHelper.GetCodeList(objLocalCache.GetTableId("LINE_OF_BUSINESS").ToString(), this.userLogin.objRiskmasterDatabase.ConnectionString))
            {
                if (objDs.Tables[0] == null)
                {
                    return string.Empty;
                }

                foreach (DataRow dr in objDs.Tables[0].Rows)
                {
                    string lineOfBussiness = dr["CODE_ID"].ToString();
                    LobSettings objLobSettings = internalSettings.ColLobSettings[Convert.ToInt32(lineOfBussiness)];
                    if (!objLobSettings.ClmAccLmtFlag)
                    {
                        if (string.IsNullOrEmpty(sql.ToString()))
                        {
                            addBracket = 1;
                            sql.Append("(  ");
                        }
                        else
                        {
                            sql.Append(" OR ");
                        }

                        sql.Append("CLAIM.LINE_OF_BUS_CODE = " + lineOfBussiness);
                        continue;
                    }

                    string[,] arr = objLimits.ClaimStatusTypeAccessList(Conversion.ConvertStrToInteger(lineOfBussiness));

                    if (arr.Length == 0)
                    {
                        if (string.IsNullOrEmpty(sql.ToString()))
                        {
                            addBracket = 1;
                            sql.Append("( CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness);
                        }
                        else
                        {
                            sql.Append(" OR CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness);
                        }

                        continue;
                    }

                    objSearchResultsHelper.GetClaimFilters(sql, arr, lineOfBussiness, ref addBracket);
                }
            }

            if (addBracket == 1)
            {
                sql.Append(")");
            }

            return sql.ToString();
        }
    }
}
