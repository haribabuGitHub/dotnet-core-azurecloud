// <copyright file="PaymentSearchResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.API.Search.Infrastructure.Application
{
    using System;
    using System.Collections.Generic;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using global::Search.Application.Models;
    using global::Search.Infrastructure.Helpers;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Class to generate payment search results.
    /// </summary>
    public class PaymentSearchResults
    {
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentSearchResults"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        public PaymentSearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
        }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        public DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets the system settings global.
        /// </summary>
        /// <value>
        /// The system settings global.
        /// </value>
        public SysSettings SysSettingsGlobal { get; set; }

        /// <summary>
        /// Do payment search.
        /// </summary>
        /// <param name="orderBy">orderBy.</param>
        /// <param name="arrLstQueryTables">arrLstQueryTables.</param>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="p_sPaymentData">p_sPaymentData.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        public void DoPaymentSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string p_sPaymentData, SearchRun objSearchRun)
        {
            SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.userLogin);

            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;
            string queryFields = objSearchRun.SearchQueryFields;

            objSearchResults.whereClause = string.Empty;
            objSearchResults.fromClause = "FUNDS";
            objSearchResults.tablelsadded.Add("FUNDS");

            this.AddFundsChildInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun, ref queryFields, objSearchResults);
            objSearchResults.CreateSMVAlias(arrLstQueryTables, "FUNDS.TRANS_ID");

            if (criteriaQuery.Trim() != string.Empty)
            {
                objSearchResults.AppendWhereClause(criteriaQuery);
            }

            p_sPaymentData = objSearchResults.GetResultString(objSearchRun, justFieldNames, orderBy, "FUNDS.TRANS_ID");
        }

        private void AddFundsPayeeInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.tablelist.Add("PAYEE_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "PAYEE_ENTITY.ENTITY_ID", " ENTITY PAYEE_ENTITY");
            objSearchResults.tablelist.Add("MAILTO_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_EID", "MAILTO_ENTITY.ENTITY_ID", "MAILTO_ENTITY");
            objSearchResults.tablelist.Add("MAILTO_ADDRESS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_ADDRESS_ID", "MAILTO_ADDRESS.ADDRESS_ID", "MAILTO_ADDRESS");
        }

        private void AddFundsClaimantInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun, SearchResults objSearchResults)
        {
            if (objSearchRun.Criteria.Contains("PAYEE_ENT_ID_TYPE"))
            {
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PAYEE_ENTITY.ENTITY_ID", "PAYEE_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE PAYEE_ENT_ID_TYPE", "PAYEE_ENT_ID_TYPE.DELETED_FLAG = 0");
            }

            objSearchResults.tablelist.Add("CLAIM");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIM");
            objSearchResults.tablelist.Add("CLAIMANT_ENTITY");
            objSearchResults.tablelist.Add("CLAIMANT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIMANT", "CLAIMANT.PRIMARY_CLMNT_FLAG = -1");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", "ENTITY CLAIMANT_ENTITY");
            objSearchResults.tablelist.Add("ADJUSTER_ENTITY");
            objSearchResults.tablelist.Add("CLAIM_ADJUSTER");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJ.CLAIM_ID", "FUNDS.CLAIM_ID", " CLAIM CLAIM_ADJ");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJ.CLAIM_ID", "CLAIM_ADJUSTER.CLAIM_ID", " CLAIM_ADJUSTER");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJUSTER_EID", "ADJUSTER_ENTITY.ENTITY_ID", " ADJUSTER_ENTITY");
            objSearchResults.tablelist.Add("CLAIMANT_ENT_ID_TYPE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", " ENTITY CLAIMANT_ENTITY");
            if (objSearchRun.Criteria.Contains("CLAIMANT_ENT_ID_TYPE"))
            {
                objSearchResults.tablelist.Add("CLAIMANT_ENT_ID_TYPE");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE CLAIMANT_ENT_ID_TYPE", "CLAIMANT_ENT_ID_TYPE.DELETED_FLAG = 0");
            }
        }

        private void AddFundsSuppInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.tablelist.Add("FUNDS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");
            objSearchResults.tablelist.Add("FUNDS_TRANS_SPLIT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP");
        }

        private void AddFundsChildInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun, ref string queryFields, SearchResults objSearchResults)
        {
            this.AddFundsPayeeInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsTransSplitInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsSuppInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);

            this.AddFundsHoldReasonInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun, ref queryFields, objSearchResults);
            this.AddFundsClaimantInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchRun, objSearchResults);
        }

        private void AddFundsTransSplitInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.tablelist.Add("FUNDS_TRANS_SPLIT");
            objSearchResults.tablelist.Add("RESERVE_CURRENT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.RC_ROW_ID", "RESERVE_CURRENT.RC_ROW_ID", "RESERVE_CURRENT");
            objSearchResults.tablelist.Add("FUNDS_ACCOUNT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.ACCOUNT_ID", "FUNDS_ACCOUNT.ACCOUNT_ID", "FUNDS_ACCOUNT");
            objSearchResults.tablelist.Add("FUNDS_TRANS_SPLIT_BENEFIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT");
        }

        private void AddFundsHoldReasonInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchRun objSearchRun, ref string queryFields, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON") && objSearchRun.Criteria.Contains("HOLD_REASON"))
            {
                objSearchResults.tablelist.Add("GLOSSARY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "HOLD_REASON.ON_HOLD_ROW_ID", "HOLD_REASON");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "HOLD_REASON.ON_HOLD_TABLE_ID", "GLOSSARY.TABLE_ID", "GLOSSARY", "GLOSSARY.SYSTEM_TABLE_NAME = 'FUNDS'");
            }
            else if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON"))
            {
                queryFields = queryFields.Replace("HOLD_REASON.", "HOLD_REASON_FUNDS.");
            }
        }
    }
}
