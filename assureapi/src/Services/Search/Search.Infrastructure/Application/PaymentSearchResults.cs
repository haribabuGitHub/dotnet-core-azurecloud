// <copyright file="PaymentSearchResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;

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
        /// <param name="objConnection">objConnection.</param>
        public PaymentSearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, DbConnection objConnection)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.DbConnection = objConnection;
        }

        /// <summary>Gets or sets g
        ///  Gets or sets the Db Connection.
        /// </summary>
        internal DbConnection DbConnection { get; set; }

        private static void AddFundsXPayeeInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("FUNDS_X_PAYEE");
            objSearchResults.Tablelist.Add("FUNDS_X_PAYEE_ENTITY");
            objSearchResults.Tablelist.Add("FUNDSXPAYEE_PARENT1099_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_X_PAYEE.FUNDS_TRANS_ID", " FUNDS_X_PAYEE");
            objSearchResults.Tablelist.Add("FUNDS_X_PAYEE_ENTITY");
            objSearchResults.Tablelist.Add("FUNDSXPAYEE_PARENT1099_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_X_PAYEE.PAYEE_EID", "FUNDS_X_PAYEE_ENTITY.ENTITY_ID", "ENTITY FUNDS_X_PAYEE_ENTITY");
            objSearchResults.Tablelist.Add("FUNDSXPAYEE_PARENT1099_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_X_PAYEE_ENTITY.PARENT_1099_EID", "FUNDSXPAYEE_PARENT1099_ENTITY.ENTITY_ID", "ENTITY FUNDSXPAYEE_PARENT1099_ENTITY");
            if (objSearchResults.SysSettingsGlobal.UseEntityRole)
            {
                objSearchResults.Tablelist.Add("FUNDS_X_PAYEE_ENTITY");
                objSearchResults.Tablelist.Add("ENTITY_X_CATEGORY");
                objSearchResults.Tablelist.Add("FUNDSXPAYEE_PARENT1099_CATEGORY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_X_PAYEE_ENTITY.ENTITY_ID", "ENTITY_X_CATEGORY.ENTITY_ID", "ENTITY_X_CATEGORY");

                objSearchResults.Tablelist.Add("FUNDSXPAYEE_PARENT1099_CATEGORY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_X_PAYEE_ENTITY.PARENT_1099_EID", "FUNDSXPAYEE_PARENT1099_CATEGORY.ENTITY_ID", "ENTITY_X_CATEGORY FUNDSXPAYEE_PARENT1099_CATEGORY");
            }
        }

        private static void AddEventInPayementSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM");
            objSearchResults.Tablelist.Add("EVENT");
            objSearchResults.Tablelist.Add("ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIM");
            objSearchResults.Tablelist.Add("EVENT");
            objSearchResults.Tablelist.Add("ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.EVENT_ID", "EVENT.EVENT_ID", "EVENT");
            objSearchResults.Tablelist.Add("ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.DEPT_EID", "ORG_ENTITY.ENTITY_ID", "ENTITY ORG_ENTITY");
        }

        /// <summary>
        /// Do payment search.
        /// </summary>
        /// <param name="orderBy">orderBy.</param>
        /// <param name="arrLstQueryTables">arrLstQueryTables.</param>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="p_sPaymentData">p_sPaymentData.</param>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="dictParams">dictParams.</param>
        public void DoPaymentSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string p_sPaymentData, SearchRun objSearchRun, Dictionary<string, object> dictParams)
        {
            SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);

            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;
            string queryFields = objSearchRun.SearchQueryFields;

            objSearchResults.WhereClause = string.Empty;
            objSearchResults.FromClause = "FUNDS";
            objSearchResults.Tablelsadded.Add("FUNDS");

            this.AddFundsChildInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, ref queryFields, objSearchResults);
            objSearchResults.AddSuppMultiValueinSearch(arrLstDisplayTables, "FUNDS");

            objSearchResults.CreateSMVAlias(arrLstQueryTables, "FUNDS.TRANS_ID");

            if (criteriaQuery.Trim() != string.Empty)
            {
                objSearchResults.AppendWhereClause(criteriaQuery);
            }

            p_sPaymentData = objSearchResults.GetResultString(objSearchRun, justFieldNames, orderBy, "FUNDS.TRANS_ID", dictParams);
        }

        private static void AddFundsPayeeInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PAYEE_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "PAYEE_ENTITY.ENTITY_ID", " ENTITY PAYEE_ENTITY");
            objSearchResults.Tablelist.Add("MAILTO_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_EID", "MAILTO_ENTITY.ENTITY_ID", "ENTITY MAILTO_ENTITY");
            objSearchResults.Tablelist.Add("MAILTO_ADDRESS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.MAIL_TO_ADDRESS_ID", "MAILTO_ADDRESS.ADDRESS_ID", "ADDRESS MAILTO_ADDRESS");
            objSearchResults.Tablelist.Add("ENTITY_X_BANKING");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "ENTITY_X_BANKING.ENTITY_ID", "ENTITY_X_BANKING");
        }

        private void AddFundsClaimantInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "PAYEE_ENT_ID_TYPE") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "PAYEE_ENT_ID_TYPE"))
            {
                objSearchResults.Tablelist.Add("PAYEE_ENT_ID_TYPE");

                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PAYEE_ENTITY.ENTITY_ID", "PAYEE_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE PAYEE_ENT_ID_TYPE", "PAYEE_ENT_ID_TYPE.DELETED_FLAG = 0");
            }

            objSearchResults.Tablelist.Add("CLAIM");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIM");
            objSearchResults.Tablelist.Add("CLAIMANT_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIMANT", "CLAIMANT.PRIMARY_CLMNT_FLAG = -1");
            objSearchResults.Tablelist.Add("CLAIMANT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", "ENTITY CLAIMANT_ENTITY");
            objSearchResults.Tablelist.Add("CLAIM_ADJ");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJ.CLAIM_ID", "FUNDS.CLAIM_ID", " CLAIM CLAIM_ADJ");
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "ADJUSTER_ENTITY") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "ADJUSTER_ENTITY"))
            {
                objSearchResults.Tablelist.Add("ADJUSTER_ENTITY");
                objSearchResults.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_ADJUSTER.CLAIM_ID", "CLAIM_ADJUSTER");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJUSTER_EID", "ADJUSTER_ENTITY.ENTITY_ID", "ENTITY ADJUSTER_ENTITY");
            }

            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIMANT_ENT_ID_TYPE") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "CLAIMANT_ENT_ID_TYPE"))
            {
                if (!objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIMANT_ENTITY"))
                {
                    objSearchResults.CreateInnerJoin("CLAIMANT.CLAIM_ID", "FUNDS.CLAIM_ID", "CLAIMANT", "CLAIMANT.PRIMARY_CLMNT_FLAG = -1");
                    objSearchResults.CreateInnerJoin("CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT.CLAIMANT_EID", "ENTITY CLAIMANT_ENTITY");
                }

                objSearchResults.Tablelist.Add("CLAIMANT_ENT_ID_TYPE");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ENTITY.ENTITY_ID", "CLAIMANT_ENT_ID_TYPE.ENTITY_ID", " ENT_ID_TYPE CLAIMANT_ENT_ID_TYPE", "CLAIMANT_ENT_ID_TYPE.DELETED_FLAG = 0");
            }
        }

        private void AddFundsAccountInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            objSearchResults.Tablelist.Add("FUNDS_ACCOUNT");
            bool bAccountAdded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.ACCOUNT_ID", "FUNDS_ACCOUNT.ACCOUNT_ID", " ACCOUNT FUNDS_ACCOUNT");
            if (!bAccountAdded && (objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "FUNDS_ACCOUNT_ENTITY") || objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "FUNDS_ACCOUNT_ENTITY")))
            {
                objSearchResults.Tablelist.Add("FUNDS_ACCOUNT");
                objSearchResults.CreateOuterJoin("FUNDS.ACCOUNT_ID", "FUNDS_ACCOUNT.ACCOUNT_ID", " ACCOUNT FUNDS_ACCOUNT");
                bAccountAdded = true;
            }

            objSearchResults.Tablelist.Add("FUNDS_ACCOUNT");
            objSearchResults.Tablelist.Add("FUNDS_ACCOUNT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_ACCOUNT_ENTITY.ENTITY_ID", "FUNDS_ACCOUNT.BANK_EID", "ENTITY FUNDS_ACCOUNT_ENTITY");

            if (!bAccountAdded && (objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "FUNDS_ACCOUNT_ORG_ENTITY") || objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "FUNDS_ACCOUNT_ORG_ENTITY")))
            {
                objSearchResults.Tablelist.Add("FUNDS_ACCOUNT");
                objSearchResults.CreateOuterJoin("FUNDS.ACCOUNT_ID", "FUNDS_ACCOUNT.ACCOUNT_ID", " ACCOUNT FUNDS_ACCOUNT");
            }

            objSearchResults.Tablelist.Add("FUNDS_ACCOUNT");
            objSearchResults.Tablelist.Add("FUNDS_ACCOUNT_ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_ACCOUNT_ORG_ENTITY.ENTITY_ID", "FUNDS_ACCOUNT.OWNER_EID", "ENTITY FUNDS_ACCOUNT_ORG_ENTITY");
        }

        private void AddFundsSuppInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            objSearchResults.Tablelist.Add("FUNDS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "FUNDS_TRANS_SPLIT_SUPP") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "FUNDS_TRANS_SPLIT_SUPP"))
            {
                objSearchResults.Tablelist.Add("FUNDS_TRANS_SPLIT");
                objSearchResults.Tablelist.Add("FUNDS_TRANS_SPLIT_SUPP");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_SUPP");
            }
        }

        private void AddFundsChildInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string queryFields, SearchResults objSearchResults)
        {
            AddFundsPayeeInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsTransSplitInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsSuppInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsHoldReasonInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, ref queryFields, objSearchResults);
            this.AddFundsClaimantInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            this.AddFundsAccountInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddFundsXPayeeInPaymentSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddEventInPayementSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private void AddFundsTransSplitInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            objSearchResults.Tablelist.Add("FUNDS_TRANS_SPLIT");

            bool bfundsSplitAdded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");

            if (bfundsSplitAdded)
            {
                objSearchResults.CreateOuterJoin("FUNDS_TRANS_SPLIT.RC_ROW_ID", "RESERVE_CURRENT.RC_ROW_ID", "RESERVE_CURRENT");
            }
            else
            {
                if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "RESERVE_CURRENT") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "RESERVE_CURRENT"))
                {
                    objSearchResults.CreateInnerJoin("FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
                    objSearchResults.Tablelist.Add("RESERVE_CURRENT");
                    objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.RC_ROW_ID", "RESERVE_CURRENT.RC_ROW_ID", "RESERVE_CURRENT");
                }
            }

            objSearchResults.Tablelist.Add("FUNDS_TRANS_SPLIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "FUNDS_TRANS_SPLIT_BENEFIT") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "FUNDS_TRANS_SPLIT_BENEFIT"))
            {
                objSearchResults.CreateInnerJoin("FUNDS.TRANS_ID", "FUNDS_TRANS_SPLIT.TRANS_ID", "FUNDS_TRANS_SPLIT");

                objSearchResults.Tablelist.Add("FUNDS_TRANS_SPLIT_BENEFIT");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_TRANS_SPLIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT.SPLIT_ROW_ID", "FUNDS_TRANS_SPLIT_BENEFIT");
            }
        }

        private void AddFundsHoldReasonInPaymentSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string queryFields, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON") || objSearchResultsHelper.ExistsInArray(arrLstDisplayTables, "HOLD_REASON"))
            {
                objSearchResults.Tablelist.Add("HOLD_REASON");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.TRANS_ID", "HOLD_REASON.ON_HOLD_ROW_ID", "HOLD_REASON");
                objSearchResults.Tablelist.Add("GLOSSARY");
                objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "HOLD_REASON.ON_HOLD_TABLE_ID", "GLOSSARY.TABLE_ID", "GLOSSARY", "GLOSSARY.SYSTEM_TABLE_NAME = 'FUNDS'");
            }
            else if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "HOLD_REASON"))
            {
                queryFields = queryFields.Replace("HOLD_REASON.", "HOLD_REASON_FUNDS.");
            }
        }
    }
}
