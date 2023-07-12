// <copyright file="ClaimSearchResults.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// Class to generate claim search results.
    /// </summary>
    public class ClaimSearchResults
    {
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimSearchResults"/> class.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="objConnection">objConnection.</param>
        public ClaimSearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin, DbConnection objConnection)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.DbConnection = objConnection;
            this.SetDatabasetype(this.DbConnection);
        }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        internal DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets the Database Type.
        /// </summary>
        internal string DatabaseType { get; set; }

        private static void AddClaimSuppinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_SUPP.CLAIM_ID", "CLAIM_SUPP");
        }

        private static void AddAdjusterinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("ADJUSTER_ENTITY");
            objSearchResults.Tablelist.Add("ADJUST_DATED_TEXT");
            objSearchResults.Tablelist.Add("CLAIM_ADJ_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_ADJUSTER.CLAIM_ID", "CLAIM_ADJUSTER");
            objSearchResults.Tablelist.Add("CLAIM_ADJ_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJ_ROW_ID", "CLAIM_ADJ_SUPP.ADJ_ROW_ID", "CLAIM_ADJ_SUPP");
            objSearchResults.Tablelist.Add("ADJUSTER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJUSTER_EID", "ADJUSTER_ENTITY.ENTITY_ID", "ENTITY ADJUSTER_ENTITY");
            objSearchResults.Tablelist.Add("ADJUST_DATED_TEXT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_ADJUSTER.ADJ_ROW_ID", "ADJUST_DATED_TEXT.ADJ_ROW_ID", "ADJUST_DATED_TEXT");
        }

        private static void AddUnitSalvageinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("SALVAGE_UNIT");
            objSearchResults.Tablelist.Add("UNITSALVAGE_INPOSS_NAME");
            objSearchResults.Tablelist.Add("UNITSALVAGE_YARD_ADD");
            objSearchResults.Tablelist.Add("UNTSALVAGE_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.PARENT_ID", "UNIT_X_CLAIM.UNIT_ROW_ID", "SALVAGE SALVAGE_UNIT", " SALVAGE_UNIT.PARENT_NAME = 'UnitXClaim'");
            objSearchResults.Tablelist.Add("SALVAGE_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.BUYER_EID", "UNTSALVAGE_OWNER_NAME.ENTITY_ID", "ENTITY UNTSALVAGE_OWNER_NAME");
            objSearchResults.Tablelist.Add("SALVAGE_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.POSSESSION_OF", "UNITSALVAGE_INPOSS_NAME.ENTITY_ID", "ENTITY UNITSALVAGE_INPOSS_NAME");
            objSearchResults.Tablelist.Add("SALVAGE_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE_UNIT.SALVAGE_YARD_ADDR_ID", "UNITSALVAGE_YARD_ADD.ADDRESS_ID", "ENTITY_X_ADDRESSES UNITSALVAGE_YARD_ADD");
        }

        private static void AddUnitXclaimQuotationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, bool unitxclaimadded, string criteriaQuery, LocalCache objLocalCache, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            objSearchResults.Tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            objSearchResults.Tablelist.Add("CLAIM_X_QUOTATION");
            bool bquotationadded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION.CLAIM_ID", "CLAIM_X_QUOTATION");

            if (bquotationadded && criteriaQuery.Contains(objLocalCache.GetCodeId("VQ", "QUOTATION_TYPE").ToString()))
            {
                if (!unitxclaimadded)
                {
                    objSearchResults.CreateInnerJoin("CLAIM.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "UNIT_X_CLAIM");
                }

                objSearchResults.CreateInnerJoin("CLAIM_X_QUOTATION.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION");
            }

            objSearchResults.Tablelist.Add("CLAIM_QUOTATIONS_DETAILS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_QUOTATIONS_DETAILS.QUOTATION_ID", "CLAIM_X_QUOTATION.QUOTATION_ID", "CLAIM_QUOTATIONS_DETAILS");
        }

        /// <summary>
        /// Does the claim search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="claimData">The  claim data.</param>
        /// <param name="objSearchRun">The Search Run.</param>
        /// <param name="dTempTables">dTempTables.</param>
        /// <param name="dictParams">dictParams.</param>
        public void DoClaimSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string claimData, SearchRun objSearchRun, Dictionary<string, string> dTempTables, Dictionary<string, object> dictParams)
        {
            SearchResults objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);

            string queryFields = objSearchRun.SearchQueryFields;
            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;

            objSearchResults.WhereClause = string.Empty;
            objSearchResults.FromClause = "CLAIM";
            objSearchResults.Tablelsadded.Add("CLAIM");
            using (LocalCache objLocalCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings))
            {
                AddClaimSuppinSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                this.AddEventinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery, objSearchResults);
                this.AddClaimantinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults, objSearchRun);
                AddAdjusterinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddCurrentAdjusetrInClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddUnitXclaiminClaimSearch(arrLstDisplayTables, arrLstQueryTables, criteriaQuery, objLocalCache, objSearchResults);
                this.AddPropertyinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddPropertyLossinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddLitigationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddCommentsinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery, objSearchResults);
                this.AddProgressNotesinClaimSearch(arrLstDisplayTables, arrLstQueryTables, ref queryFields, objSearchResults);
                AddArbitrationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddLeaveinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddDefendantinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddChildreninClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddFundsinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddSubrogationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                this.AddPolicyinClaimSearch(arrLstDisplayTables, arrLstQueryTables, dTempTables, objSearchResults);
                AddLiabilityLossinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                AddPolicyEnhinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
                objSearchResults.AddSuppMultiValueinSearch(arrLstDisplayTables, "CLAIM");
                this.UpdateClaimSearchCriteria(ref criteriaQuery, ref queryFields, ref justFieldNames, objSearchResults);
                objSearchResults.CreateSMVAlias(arrLstQueryTables, "CLAIM.CLAIM_ID");
                string sql = objSearchResults.FetchClaimLobs(objLocalCache, dictParams);
                objSearchResults.AppendWhereClause(sql);
            }

            claimData = objSearchResults.GetResultString(objSearchRun, justFieldNames, orderBy, "CLAIM.CLAIM_ID", dictParams);
        }

        private static void AddMMSEAICDTablesToTableList(SearchResults objSearchResults, SearchResultsHelper objSearchResultsHelper)
        {
            string icd9TempTable = ConstGlobals.MMSEAICD9TEMPTABLE;
            string icd10TempTable = ConstGlobals.MMSEAICD10TEMPTABLE;
            objSearchResultsHelper.GetTempUserData(ref icd9TempTable);
            objSearchResultsHelper.GetTempUserData(ref icd10TempTable);
            objSearchResults.Tablelist.Add(icd9TempTable);
            objSearchResults.Tablelist.Add(icd10TempTable);
        }

        private static void AddCurrentAdjusetrInClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CURRENT_ADJUSTER");
            objSearchResults.Tablelist.Add("CURRENT_ADJUSTER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CURRENT_ADJUSTER.CLAIM_ID", "CLAIM_ADJUSTER CURRENT_ADJUSTER", " CURRENT_ADJUSTER.CURRENT_ADJ_FLAG = -1");
            objSearchResults.Tablelist.Add("CURRENT_ADJUSTER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CURRENT_ADJUSTER.ADJUSTER_EID", "CURRENT_ADJUSTER_ENTITY.ENTITY_ID", "ENTITY CURRENT_ADJUSTER_ENTITY");
        }

        private static void AddUnitXclaiminClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, string criteria, LocalCache localCache, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("UNIT_X_CLAIM");
            objSearchResults.Tablelist.Add("VEHICLE");
            objSearchResults.Tablelist.Add("UNIT_X_CLAIM_SUPP");
            objSearchResults.Tablelist.Add("VEHICLE_ENTITY");
            objSearchResults.Tablelist.Add("SALVAGE_UNIT");
            objSearchResults.Tablelist.Add("UNITSALVAGE_INPOSS_NAME");
            objSearchResults.Tablelist.Add("UNITSALVAGE_YARD_ADD");
            objSearchResults.Tablelist.Add("POLICYHOLDER_ENTITY");
            objSearchResults.Tablelist.Add("COMPANY_ENTITY");
            objSearchResults.Tablelist.Add("UNTSALVAGE_OWNER_NAME");
            bool unitxclaimadded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "UNIT_X_CLAIM.CLAIM_ID", "UNIT_X_CLAIM");

            AddUnitXclaimQuotationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, unitxclaimadded, criteria, localCache, objSearchResults);
            objSearchResults.Tablelist.Add("POLICYHOLDER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.POLICYHOLDER", "POLICYHOLDER_ENTITY.ENTITY_ID", "ENTITY POLICYHOLDER_ENTITY");
            objSearchResults.Tablelist.Add("COMPANY_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.COMPANY", "COMPANY_ENTITY.ENTITY_ID", "ENTITY COMPANY_ENTITY");
            objSearchResults.Tablelist.Add("VEHICLE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.UNIT_ID", "VEHICLE.UNIT_ID", "VEHICLE");
            objSearchResults.Tablelist.Add("UNIT_X_CLAIM_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "UNIT_X_CLAIM.UNIT_ROW_ID", "UNIT_X_CLAIM_SUPP.UNIT_ROW_ID", "UNIT_X_CLAIM_SUPP");
            objSearchResults.Tablelist.Add("VEHICLE_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "VEHICLE.DRIVER_EID", "VEHICLE_ENTITY.ENTITY_ID", "ENTITY VEHICLE_ENTITY");
            objSearchResults.Tablelist.Add("UNITXCLAIM_ENT_ID_TYPE");
            objSearchResults.Tablelist.Add("COMPANY_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "COMPANY_ENTITY.ENTITY_ID", "UNITXCLAIM_ENT_ID_TYPE.ENTITY_ID", "ENT_ID_TYPE UNITXCLAIM_ENT_ID_TYPE");

            AddUnitSalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private static void AddPropertyLossinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PROPERTY_OWNER_NAME");
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTYINVOLVED");
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTYLOSS_SUPP");
            objSearchResults.Tablelist.Add("SALVAGE");
            objSearchResults.Tablelist.Add("PROPERTY_PHOLDER_NAME");
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTYLOSS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_PROPERTYLOSS.CLAIM_ID", "CLAIM_X_PROPERTYLOSS");
            objSearchResults.Tablelist.Add("PROPERTY_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.OWNER", "PROPERTY_OWNER_NAME.ENTITY_ID", "ENTITY PROPERTY_OWNER_NAME");
            objSearchResults.Tablelist.Add("PROPERTY_PHOLDER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.POLICYHOLDER", "PROPERTY_PHOLDER_NAME.ENTITY_ID", "ENTITY PROPERTY_PHOLDER_NAME");
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTYLOSS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "CLAIM_X_PROPERTYLOSS_SUPP.ROW_ID", "CLAIM_X_PROPERTYLOSS_SUPP");
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTYINVOLVED");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "CLAIM_X_PROPERTYINVOLVED.ROW_ID", "CLAIM_X_PROPERTYINVOLVED");
            AddPropertySalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private static void AddPropertySalvageinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("SALVAGE");
            objSearchResults.Tablelist.Add("PROPSALVAGE_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_PROPERTYLOSS.ROW_ID", "SALVAGE.PARENT_ID", "SALVAGE", " SALVAGE.PARENT_NAME = 'ClaimXPropertyLoss'");
            objSearchResults.Tablelist.Add("PROPSALVAGE_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "SALVAGE.BUYER_EID", "PROPSALVAGE_OWNER_NAME.ENTITY_ID", "ENTITY PROPSALVAGE_OWNER_NAME");
        }

        private static void AddLitigationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_X_LITIGATION");
            objSearchResults.Tablelist.Add("LIT_ATTORNEY");
            objSearchResults.Tablelist.Add("EXPERT");
            objSearchResults.Tablelist.Add("LITIGATION_SUPP");
            objSearchResults.Tablelist.Add("EXPERT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_LITIGATION.CLAIM_ID", "CLAIM_X_LITIGATION");
            objSearchResults.Tablelist.Add("LIT_ATTORNEY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "LIT_ATTORNEY.ENTITY_ID", "CLAIM_X_LITIGATION.CO_ATTORNEY_EID", "ENTITY LIT_ATTORNEY");
            objSearchResults.Tablelist.Add("EXPERT");
            objSearchResults.Tablelist.Add("EXPERT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LITIGATION.LITIGATION_ROW_ID", "EXPERT.LITIGATION_ROW_ID", "EXPERT");
            objSearchResults.Tablelist.Add("EXPERT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EXPERT_ENTITY.ENTITY_ID", "EXPERT.EXPERT_EID", "ENTITY EXPERT_ENTITY");
            objSearchResults.Tablelist.Add("LITIGATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LITIGATION.LITIGATION_ROW_ID", "LITIGATION_SUPP.LITIGATION_ROW_ID", "LITIGATION_SUPP");
        }

        private static void AddCommentsinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("COMMENTS_TEXTCLAIM");
            bool bcommentsadded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "COMMENTS_TEXTCLAIM.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTCLAIM");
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

                objSearchResults.CreateInnerJoin("CLAIM.CLAIM_ID", "COMMENTS_TEXTCLAIM.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTCLAIM");
                objSearchResults.AppendWhereClause(" COMMENTS_TEXTCLAIM.ATTACH_TABLE LIKE 'CLAIM'  ");
                objSearchResults.AppendWhereClause(temp);
            }
        }

        private static void AddArbitrationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_X_ARB");
            objSearchResults.Tablelist.Add("ARBITRATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_ARB.CLAIM_ID", "CLAIM_X_ARB");

            objSearchResults.Tablelist.Add("ARBITRATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "ARBITRATION_SUPP.ARBITRATION_ROW_ID", "CLAIM_X_ARB.ARBITRATION_ROW_ID", "ARBITRATION_SUPP");

            objSearchResults.Tablelist.Add("CLAIM_X_MEDIATION");
            objSearchResults.Tablelist.Add("MEDIATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_MEDIATION.CLAIM_ID", "CLAIM_X_MEDIATION");

            objSearchResults.Tablelist.Add("MEDIATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_MEDIATION.MEDIATION_ROW_ID", "MEDIATION_SUPP.MEDIATION_ROW_ID", "MEDIATION_SUPP");

            objSearchResults.Tablelist.Add("UNIT_STAT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "UNIT_STAT.CLAIM_ID", "UNIT_STAT");
        }

        private static void AddLeaveinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_LEAVE");
            objSearchResults.Tablelist.Add("LEAVE_RB_ENTITY");
            objSearchResults.Tablelist.Add("CLAIM_LV_X_DETAIL");
            objSearchResults.Tablelist.Add("CLAIM_LV_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_LEAVE.CLAIM_ID", "CLAIM_LEAVE");

            objSearchResults.Tablelist.Add("LEAVE_RB_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.REVIEWER_EID", "LEAVE_RB_ENTITY.ENTITY_ID", "ENTITY LEAVE_RB_ENTITY");

            objSearchResults.Tablelist.Add("CLAIM_LV_X_DETAIL");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.LEAVE_ROW_ID", "CLAIM_LV_X_DETAIL.LEAVE_ROW_ID", "CLAIM_LV_X_DETAIL");

            objSearchResults.Tablelist.Add("CLAIM_LV_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_LEAVE.LEAVE_ROW_ID", "CLAIM_LV_SUPP.LEAVE_ROW_ID", "CLAIM_LV_SUPP");
        }

        private static void AddDefendantinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("DEFENDANT");
            objSearchResults.Tablelist.Add("DEFEND_ENTITY");
            objSearchResults.Tablelist.Add("DEFEND_ATTORNEY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "DEFENDANT.CLAIM_ID", "DEFENDANT");

            objSearchResults.Tablelist.Add("DEFEND_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "DEFENDANT.DEFENDANT_EID", "DEFEND_ENTITY.ENTITY_ID", "ENTITY DEFEND_ENTITY");

            objSearchResults.Tablelist.Add("DEFEND_ATTORNEY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "DEFENDANT.ATTORNEY_EID", "DEFEND_ATTORNEY.ENTITY_ID", "ENTITY DEFEND_ATTORNEY");
        }

        private static void AddChildreninClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLIENT_PROGRAM");
            objSearchResults.Tablelist.Add("CLIENT_PROGRAM_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLIENT_PROG_ID", "CLIENT_PROGRAM.CLIENT_PROG_ID", "CLIENT_PROGRAM");

            objSearchResults.Tablelist.Add("MCO_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.MCO_EID", "MCO_ENTITY.ENTITY_ID", "ENTITY MCO_ENTITY");

            objSearchResults.Tablelist.Add("CATASTROPHE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CATASTROPHE_ROW_ID", "CATASTROPHE.CATASTROPHE_ROW_ID", "CATASTROPHE");

            objSearchResults.Tablelist.Add("CATASTROPHE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_SUPP.CLAIM_ID", "CLAIM_SUPP");
        }

        private static void AddFundsinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("FUNDS");
            objSearchResults.Tablelist.Add("FUNDS_SUPP");
            objSearchResults.Tablelist.Add("PAYEE_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "FUNDS.CLAIM_ID", "FUNDS");

            objSearchResults.Tablelist.Add("FUNDS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP.TRANS_ID", "FUNDS_SUPP");

            objSearchResults.Tablelist.Add("PAYEE_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "FUNDS.PAYEE_EID", "ENTITY.ENTITY_ID", "ENTITY PAYEE_ENTITY");
        }

        private static void AddSubrogationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_X_SUBRO");
            objSearchResults.Tablelist.Add("SUBRO_SPECIALIST_ENTITY");
            objSearchResults.Tablelist.Add("SUBRO_ADVPARTY_ENTITY");
            objSearchResults.Tablelist.Add("SUBRO_COMPANY_ENTITY");
            objSearchResults.Tablelist.Add("SUBRO_ADJUSTER_ENTITY");
            objSearchResults.Tablelist.Add("SUBROGATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_SUBRO.CLAIM_ID", "CLAIM_X_SUBRO");

            objSearchResults.Tablelist.Add("SUBRO_SPECIALIST_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_SPECIALIST_EID", "SUBRO_SPECIALIST_ENTITY.ENTITY_ID", "ENTITY SUBRO_SPECIALIST_ENTITY");

            objSearchResults.Tablelist.Add("SUBRO_ADVPARTY_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADVERSE_PARTY_EID", "SUBRO_ADVPARTY_ENTITY.ENTITY_ID", "ENTITY SUBRO_ADVPARTY_ENTITY");

            objSearchResults.Tablelist.Add("SUBRO_COMPANY_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADVERSE_INS_CO_EID", "SUBRO_COMPANY_ENTITY.ENTITY_ID", "ENTITY SUBRO_COMPANY_ENTITY");

            objSearchResults.Tablelist.Add("SUBRO_ADJUSTER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUB_ADV_ADJUSTER_EID", "SUBRO_ADJUSTER_ENTITY.ENTITY_ID", "ENTITY SUBRO_ADJUSTER_ENTITY");

            objSearchResults.Tablelist.Add("SUBROGATION_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUBROGATION_ROW_ID", "SUBROGATION_SUPP.SUBROGATION_ROW_ID", "SUBROGATION_SUPP");
        }

        private static void AddLiabilityLossinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_X_LIABILITYLOSS");
            objSearchResults.Tablelist.Add("CLAIM_X_LIABILITYLOSS_SUPP");
            objSearchResults.Tablelist.Add("LIABILTY_PARTY_NAME");
            objSearchResults.Tablelist.Add("LIABILTY_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIM_X_LIABILITYLOSS.CLAIM_ID", "CLAIM_X_LIABILITYLOSS");

            objSearchResults.Tablelist.Add("LIABILTY_PARTY_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.PARTY_AFFECTED", "LIABILTY_PARTY_NAME.ENTITY_ID", "ENTITY LIABILTY_PARTY_NAME");

            objSearchResults.Tablelist.Add("LIABILTY_OWNER_NAME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.POLICYHOLDER", "LIABILTY_OWNER_NAME.ENTITY_ID", "ENTITY LIABILTY_OWNER_NAME");

            objSearchResults.Tablelist.Add("CLAIM_X_LIABILITYLOSS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_LIABILITYLOSS.ROW_ID", "CLAIM_X_LIABILITYLOSS_SUPP.ROW_ID", "CLAIM_X_LIABILITYLOSS_SUPP");
        }

        private static void AddPolicyEnhinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("POLICY_ENH");
            objSearchResults.Tablelist.Add("INSURER_ENTITY_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_INSRD_ENH");
            objSearchResults.Tablelist.Add("INSURER_ENTITY_ENH");
            objSearchResults.Tablelist.Add("BROKER_ENTITY_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_CVG_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_EXP_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_RTNG_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_MCO_ENH");
            objSearchResults.Tablelist.Add("MCO_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_DCNT_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_DTIER_ENH");
            objSearchResults.Tablelist.Add("POLICY_X_TRANS_ENH");
            objSearchResults.Tablelist.Add("POLICY_ENH_SUPP");
            objSearchResults.Tablelist.Add("CVG_SUPP_ENH");
            objSearchResults.Tablelist.Add("EXP_SUPP_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PRIMARY_POLICY_ID", "POLICY_ENH.POLICY_ID", "POLICY_ENH", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_TERM_ENH.POLICY_ID", "POLICY_ENH.POLICY_ID", "POLICY_X_TERM_ENH", " POLICY_X_TERM_ENH.TERM_ID = (SELECT MAX(TERM_ID) FROM POLICY_X_TERM_ENH WHERE POLICY_ID = POLICY_ENH.POLICY_ID)");

            objSearchResults.Tablelist.Add("POLICY_X_MCO_ENH");
            objSearchResults.Tablelist.Add("MCO_ENTITY_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_MCO_ENH.POLICY_ID", "POLICY_X_MCO_ENH", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "MCO_ENTITY_ENH.ENTITY_ID", "POLICY_X_MCO_ENH.MCO_EID", "ENTITY MCO_ENTITY_ENH");

            objSearchResults.Tablelist.Add("INSURER_ENTITY_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.INSURER_EID", "INSURER_ENTITY_ENH.ENTITY_ID", "ENTITY INSURER_ENTITY_ENH");

            objSearchResults.Tablelist.Add("POLICY_X_INSRD_ENH");
            objSearchResults.Tablelist.Add("INSURED_ENTITY_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_INSRD_ENH.POLICY_ID", "POLICY_X_INSRD_ENH", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_INSRD_ENH.INSURED_EID", "INSURED_ENTITY_ENH.ENTITY_ID", "ENTITY INSURED_ENTITY_ENH");

            AddPolicyEnhChildreninClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddPolicyEnhSuppinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private static void AddPolicyEnhChildreninClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("BROKER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.BROKER_EID", "BROKER_ENTITY.ENTITY_ID", "ENTITY BROKER_ENTITY");

            objSearchResults.Tablelist.Add("POLICY_X_CVG_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_CVG_ENH.POLICY_ID", "POLICY_X_CVG_ENH", "POLICY_X_CVG_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_CVG_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID) ");

            objSearchResults.Tablelist.Add("POLICY_X_RTNG_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_RTNG_ENH.POLICY_ID", "POLICY_X_RTNG_ENH", "POLICY_X_RTNG_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_RTNG_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            objSearchResults.Tablelist.Add("POLICY_X_DCNT_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_DCNT_ENH.POLICY_ID", "POLICY_X_DCNT_ENH", "POLICY_X_DCNT_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_DCNT_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            objSearchResults.Tablelist.Add("POLICY_X_DTIER_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_DTIER_ENH.POLICY_ID", "POLICY_X_DTIER_ENH", "POLICY_X_DTIER_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_DTIER_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            objSearchResults.Tablelist.Add("POLICY_X_TRANS_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_TRANS_ENH.POLICY_ID", "POLICY_X_TRANS_ENH", "POLICY_X_TRANS_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_TRANS_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");

            objSearchResults.Tablelist.Add("POLICY_X_TERM_ENH");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_X_TERM_ENH.POLICY_ID", "POLICY_X_TERM_ENH", "POLICY_X_TERM_ENH.TRANSACTION_ID = (SELECT MAX(A.TRANSACTION_ID) FROM POLICY_X_TERM_ENH A WHERE A.POLICY_ID = POLICY_ENH.POLICY_ID)");
        }

        private static void AddPolicyEnhSuppinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("POLICY_ENH_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "POLICY_ENH_SUPP.POLICY_ID", "POLICY_ENH_SUPP");

            objSearchResults.Tablelist.Add("CVG_ENH_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "CVG_ENH_SUPP.POLICY_ID", "CVG_ENH_SUPP");

            objSearchResults.Tablelist.Add("EXP_ENH_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_ENH.POLICY_ID", "EXP_ENH_SUPP.POLICY_ID", "EXP_ENH_SUPP");
        }

        private static void AddEventChildreninSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery, SearchResults objSearchResults)
        {
            AddEventCommentsinSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery, objSearchResults);
            objSearchResults.Tablelist.Add("EVENT_X_OSHA");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OSHA.EVENT_ID", "EVENT_X_OSHA");

            objSearchResults.Tablelist.Add("RPTD_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.RPTD_BY_EID", "RPTD_ENTITY.ENTITY_ID", "ENTITY RPTD_ENTITY");

            objSearchResults.Tablelist.Add("EVENT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_SUPP.EVENT_ID", "EVENT_SUPP");

            objSearchResults.Tablelist.Add("EVENT_QM");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_QM.EVENT_ID", "EVENT_QM");

            objSearchResults.Tablelist.Add("EVENT_CAT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_CAT.CODE_ID", "CODES EVENT_CAT");

            objSearchResults.Tablelist.Add("EVENT_X_OUTCOME");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OUTCOME.EVENT_ID", "EVENT_X_OUTCOME");

            objSearchResults.Tablelist.Add("EVENT_X_OSHA_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_OSHA_SUPP.EVENT_ID", "EVENT_X_OSHA_SUPP");

            objSearchResults.Tablelist.Add("ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.DEPT_EID", "ORG_ENTITY.ENTITY_ID", "ENTITY ORG_ENTITY");

            objSearchResults.Tablelist.Add("ORG_HIE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.DEPT_EID", "ORG_HIE.DEPARTMENT_EID", "ORG_HIE");

            AddEventInterventioninSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private static void AddEventCommentsinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("COMMENTS_TEXTEVENT");
            bool commentsadded = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "COMMENTS_TEXTEVENT.ATTACH_RECORDID", "COMMENTS_TEXT COMMENTS_TEXTEVENT");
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

                objSearchResults.AppendWhereClause(" COMMENTS_TEXTEVENT.ATTACH_TABLE LIKE 'EVENT' ");
                objSearchResults.AppendWhereClause(temp);
            }
        }

        private static void AddEventInterventioninSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("EVENT_X_INTERVENT");
            objSearchResults.Tablelist.Add("EVENT_X_INT_CODES");
            objSearchResults.Tablelist.Add("INT_EMP_ENTITY");
            objSearchResults.Tablelist.Add("INT_EB_ENTITY");
            objSearchResults.Tablelist.Add("INT_SUP_ENTITY");
            objSearchResults.Tablelist.Add("EVENT_X_INT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT.EVENT_ID", "EVENT_X_INTERVENT.EVENT_ID", "EVENT_X_INTERVENT");

            objSearchResults.Tablelist.Add("EVENT_X_INT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.INTERVENT_ROW_ID", "EVENT_X_INT_SUPP.INTERVENT_ROW_ID", "EVENT_X_INT_SUPP");

            objSearchResults.Tablelist.Add("EVENT_X_INT_CODES");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.INTERVENT_ROW_ID", "EVENT_X_INT_CODES.INTERVENT_ROW_ID", "EVENT_X_INT_CODES");

            objSearchResults.Tablelist.Add("INT_EB_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.EVALUATOR_EID", "INT_EB_ENTITY.ENTITY_ID", "INT_EB_ENTITY");

            objSearchResults.Tablelist.Add("INT_EMP_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.EMPLOYEE_EID", "INT_EMP_ENTITY.ENTITY_ID", "INT_EMP_ENTITY");

            objSearchResults.Tablelist.Add("INT_SUP_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "EVENT_X_INTERVENT.SUPERVISOR_EID", "INT_SUP_ENTITY.ENTITY_ID", "INT_SUP_ENTITY");
        }

        private static void AddPatientPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PATIENT");
            objSearchResults.Tablelist.Add("PATIENT_ENTITY");
            objSearchResults.Tablelist.Add("PAT_PRI_PHYS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT.PATIENT_ID", "PATIENT", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT_ENTITY.ENTITY_ID", "PATIENT.PATIENT_EID", "ENTITY PATIENT_ENTITY");

            objSearchResults.Tablelist.Add("PAT_PRI_PHYS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PRI_PHYSICIAN_EID", "PAT_PRI_PHYS.ENTITY_ID", "ENTITY PAT_PRI_PHYS");

            objSearchResults.Tablelist.Add("PATIENT_DRG_CODES");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PATIENT_ID", "PATIENT_DRG_CODES.PATIENT_ID", "PATIENT_DRG_CODES");

            objSearchResults.Tablelist.Add("PATIENT_DIAGNOSIS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PATIENT_ID", "PATIENT_DIAGNOSIS.PATIENT_ID", "PATIENT_DIAGNOSIS");

            objSearchResults.Tablelist.Add("PI_X_DIAGNOSISVCODES");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PATIENT.PI_ROW_ID", "PI_X_DIAGNOSISVCODES.PI_ROW_ID", "PI_X_DIAGNOSISVCODES");

            objSearchResults.Tablelist.Add("PATIENT_ACT_TAKEN");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_ACT_TAKEN.PATIENT_ID", "PATIENT_ACT_TAKEN");

            objSearchResults.Tablelist.Add("PATIENT_PROCEDURE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_PROCEDURE.PATIENT_ID", "PATIENT_PROCEDURE");

            objSearchResults.Tablelist.Add("PATIENT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PATIENT_ID", "PATIENT_SUPP.PATIENT_ID", "PATIENT_SUPP");
        }

        private static void AddPhysicianPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PHYSICIAN");
            objSearchResults.Tablelist.Add("PHYS_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYSICIAN.PHYS_EID", "PHYSICIAN", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_ENTITY.ENTITY_ID", "ENTITY  PHYS_ENTITY");

            objSearchResults.Tablelist.Add("PHYS_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_SUPP.PHYS_EID", "PHYS_SUPP");

            objSearchResults.Tablelist.Add("PHYS_SUB_SPECIALTY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_SUB_SPECIALTY.PHYS_EID", "PHYS_SUB_SPECIALTY");

            objSearchResults.Tablelist.Add("PHYS_PRIVS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_PRIVS.PHYS_EID", "PHYS_PRIVS");

            objSearchResults.Tablelist.Add("PHYS_CERTS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PHYS_CERTS.PHYS_EID", "PHYS_CERTS");
        }

        private static void AddMedStaffPIinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("MED_STAFF");
            objSearchResults.Tablelist.Add("MED_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "MED_STAFF.STAFF_EID", "MED_STAFF", bclearlist: false);
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "MED_ENTITY.ENTITY_ID", "MED_STAFF.STAFF_EID", "ENTITY  MED_ENTITY");

            objSearchResults.Tablelist.Add("MED_STAFF_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "MED_STAFF_SUPP.STAFF_EID", "MED_STAFF_SUPP");

            objSearchResults.Tablelist.Add("STAFF_PRIVS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "STAFF_PRIVS.STAFF_EID", "STAFF_PRIVS");

            objSearchResults.Tablelist.Add("STAFF_CERTS");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "STAFF_CERTS.STAFF_EID", "STAFF_CERTS");
        }

        private static void AddPIInSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PI_ENTITY");
            objSearchResults.Tablelist.Add("PI_SUPP");
            objSearchResults.Tablelist.Add("PI_X_BODY_PART");
            objSearchResults.Tablelist.Add("PI_X_INJURY");
            objSearchResults.Tablelist.Add("PATIENT");
            objSearchResults.Tablelist.Add("PATIENT_ENTITY");
            objSearchResults.Tablelist.Add("PAT_PRI_PHYS");
            objSearchResults.Tablelist.Add("PATIENT_DRG_CODES");
            objSearchResults.Tablelist.Add("PATIENT_DIAGNOSIS");
            objSearchResults.Tablelist.Add("PI_X_DIAGNOSISVCODES");
            objSearchResults.Tablelist.Add("PATIENT_ACT_TAKEN");
            objSearchResults.Tablelist.Add("PATIENT_PROCEDURE");
            objSearchResults.Tablelist.Add("PATIENT_SUPP");
            objSearchResults.Tablelist.Add("PHYSICIAN");
            objSearchResults.Tablelist.Add("PHYS_ENTITY");
            objSearchResults.Tablelist.Add("PHYS_SUPP");
            objSearchResults.Tablelist.Add("PHYS_SUB_SPECIALTY");
            objSearchResults.Tablelist.Add("PHYS_PRIVS");
            objSearchResults.Tablelist.Add("PHYS_CERTS");
            objSearchResults.Tablelist.Add("MED_STAFF");
            objSearchResults.Tablelist.Add("MED_ENTITY");
            objSearchResults.Tablelist.Add("MED_STAFF_SUPP");
            objSearchResults.Tablelist.Add("STAFF_PRIVS");
            objSearchResults.Tablelist.Add("STAFF_CERTS");
            objSearchResults.Tablelist.Add("PI_X_INJURY_SUPP");
            objSearchResults.Tablelist.Add("PERSON_INVOLVED");
            objSearchResults.Tablelist.Add("PI_ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.EVENT_ID", "EVENT.EVENT_ID", "PERSON_INVOLVED");
        }

        private void AddPropertyinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("CLAIM_X_PROPERTY");
            objSearchResults.Tablelist.Add("PROPERTY_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PROP_ROW_ID", "CLAIM_X_PROPERTY.PROP_ROW_ID", "CLAIM_X_PROPERTY");
            objSearchResults.Tablelist.Add("PROPERTY_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PROPERTY_UNIT.PROPERTY_ID", "PROPERTY_UNIT.PROPERTY_ID", "PROPERTY_UNIT");
            this.AddPropertyQuotationinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
        }

        private void AddPropertyQuotationinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults)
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
                objSearchResults.CreateInnerJoin("CLAIM.CLAIM_ID", "CLAIM_X_QUOTATION.CLAIM_ID", "CLAIM_X_QUOTATION");
            }
        }

        private void AddPolicyinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, Dictionary<string, string> dTempTables, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);
            string tempTableName = ConstGlobals.POLICYTEMPTABLE;
            objSearchResultsHelper.GetTempUserData(ref tempTableName);
            objSearchResults.Tablelist.Add(tempTableName);
            objSearchResults.Tablelist.Add("INSURER_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER");
            objSearchResults.Tablelist.Add("REINSURER_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_INS_REINS");
            objSearchResults.Tablelist.Add("POLICY_X_CVG_TYPE");
            objSearchResults.Tablelist.Add("POLICY_X_MCO");
            objSearchResults.Tablelist.Add("MCO_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_SUPP");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENT_ID_TYPE");
            objSearchResults.Tablelist.Add("POLICY_X_INSURED");
            objSearchResults.Tablelist.Add("INSURED_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_CVG_TYPE");
            objSearchResults.Tablelist.Add("POLICY_X_UNIT");
            objSearchResults.Tablelist.Add("VEHICLE");
            bool addpolicysearch = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PRIMARY_POLICY_ID", tempTableName + ".POLICY_ID", tempTableName);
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
                stempsql.Append(']');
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

            objSearchResults.Tablelist.Add("POLICY_X_CVG_TYPE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_CVG_TYPE.POLICY_ID", tempTableName + ".POLICY_ID", "POLICY_X_CVG_TYPE");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENTITY");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENT_ID_TYPE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, tempTableName + ".POLICY_ID", "POLICY_X_INSURER.POLICY_ID", "POLICY_X_INSURER");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENT_ID_TYPE");
            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_INSURER.INSURER_CODE", "POLICY_X_INSURER_ENTITY.ENTITY_ID", "ENTITY POLICY_X_INSURER_ENTITY");

            objSearchResults.Tablelist.Add("POLICY_X_INSURER_ENT_ID_TYPE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_INSURER_ENTITY.ENTITY_ID", "POLICY_X_INSURER_ENT_ID_TYPE.ENTITY_ID", "ENT_ID_TYPE POLICY_X_INSURER_ENT_ID_TYPE");
            objSearchResults.Tablelist.Add("CODES");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CODES.CODE_ID", "POLICY_X_INSURER_ENT_ID_TYPE.ID_TYPE", "CODES");
            objSearchResults.Tablelist.Add("POLICY_X_MCO");
            objSearchResults.Tablelist.Add("MCO_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.POLICY_ID", tempTableName + ".POLICY_ID", "POLICY_X_MCO");
            objSearchResults.Tablelist.Add("MCO_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.MCO_EID", "MCO_ENTITY.ENTITY_ID", "ENTITY MCO_ENTITY");

            objSearchResults.Tablelist.Add("POLICY_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, tempTableName + ".POLICY_ID", "POLICY_SUPP.POLICY_ID", "POLICY_SUPP");
            objSearchResults.Tablelist.Add("POLICY_X_INSURED");
            objSearchResults.Tablelist.Add("POLICY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_INSURED.POLICY_ID", tempTableName + ".POLICY_ID", "POLICY_X_INSURED");
            objSearchResults.Tablelist.Add("INSURED_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "INSURED_ENTITY.ENTITY_ID", "POLICY_X_INSURED.INSURED_EID", "ENTITY INSURED_ENTITY");

            objSearchResults.Tablelist.Add("POLICY_X_UNIT");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, tempTableName + ".POLICY_ID", "POLICY_X_UNIT.POLICY_ID", "POLICY_X_UNIT");
            objSearchResults.Tablelist.Add("VEHICLE");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_UNIT.UNIT_ID", "VEHICLE.UNIT_ID", "VEHICLE", "POLICY_X_UNIT.UNIT_TYPE='V'");
        }

        private void AddProgressNotesinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string queryFields, SearchResults objSearchResults)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);
            if (objSearchResultsHelper.ExistsInArray(arrLstQueryTables, "CLAIM_PRG_NOTE"))
            {
                objSearchResults.CreateInnerJoin("CLAIM.CLAIM_ID", "CLAIM_PRG_NOTE.CLAIM_ID", "CLAIM_PRG_NOTE");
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

                objSearchResults.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_PRG_NOTE.CLAIM_ID", "CLAIM_PRG_NOTE");
            }
        }

        private void AddClaimantMMSEAinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults, SearchRun objSearchRun)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);
            objSearchResults.Tablelist.Add("CLAIMANT_MMSEA");
            objSearchResults.Tablelist.Add("CLMT_MMSEA_TPOC");
            AddMMSEAICDTablesToTableList(objSearchResults, objSearchResultsHelper);
            objSearchResults.Tablelist.Add("MMSEA_CLAIMANT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_BEN_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");

            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_ROW_ID", "CLAIMANT_MMSEA.CLAIMANT_ROW_ID", "CLAIMANT_MMSEA");
            objSearchResults.Tablelist.Add("CLMT_MMSEA_TPOC");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_MMSEA.CLAIMANT_ROW_ID", "CLMT_MMSEA_TPOC.CLAIMANT_ROW_ID", "CLMT_MMSEA_TPOC");
            objSearchResults.Tablelist.Add("MMSEA_CLAIMANT_REP_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_MMSEA.MMSEA_CLMT_REP_EID", "MMSEA_CLAIMANT_REP_ENTITY.ENTITY_ID", "ENTITY MMSEA_CLAIMANT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_BEN_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_MMSEA.CLAIMANT_ROW_ID", "CLAIMANT_X_MMS_CLT.CLAIMANT_ROW_ID", "CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_BEN_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_X_MMS_CLT.MMSEA_CLAIMANT_EID", "CLAIMANT_X_MMS_CLT_BEN_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_X_MMS_CLT_BEN_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_MMSEA.CLAIMANT_ROW_ID", "CLAIMANT_X_MMS_CLT.CLAIMANT_ROW_ID", "CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_X_MMS_CLT.MMSEA_CLMNT_RP_EID", "CLAIMANT_X_MMS_CLT_REP_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_X_MMS_CLT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_X_MMS_CLT_REP_ENTITY.PARENT_EID", "CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");
            this.AddClaimantMMSEAPArtiesToCLaimICDCodesInSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults, objSearchRun, "CT_MMS_X_DIAGNOSIS_ICD10");
            this.AddClaimantMMSEAPArtiesToCLaimICDCodesInSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults, objSearchRun, "CT_MMS_X_DIAGNOSIS");
        }

        private void AddClaimantMMSEAPArtiesToCLaimICDCodesInSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults, SearchRun objSearchRun, string icdTableName)
        {
            string icdtempTable = string.Empty;
            string tempTable = string.Empty;
            string indexName = string.Empty;
            string codeTable = string.Empty;
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);
            if (icdTableName == "CT_MMS_X_DIAGNOSIS_ICD10")
            {
                tempTable = ConstGlobals.MMSEAICD10TEMPTABLE;
                indexName = "MMICD10T";
                icdtempTable = ConstGlobals.MMSEAICD10TEMPTABLE;
                codeTable = "CDC_ICD10_Diagnosis_Code";
            }
            else
            {
                tempTable = ConstGlobals.MMSEAICD9TEMPTABLE;
                indexName = "MMICD9T";
                icdtempTable = ConstGlobals.MMSEAICD9TEMPTABLE;
                codeTable = "CDC_DIAGNOSIS_CODE";
            }

            objSearchResultsHelper.GetTempUserData(ref icdtempTable);
            objSearchResults.Tablelist.Add(icdtempTable);
            bool addinSearch = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_MMSEA.CLAIMANT_ROW_ID", icdtempTable + ".CLAIMANT_ROW_ID", icdtempTable);
            Field searchFieldIcd = objSearchRun.SearchFields.FirstOrDefault(x => x.Table == icdTableName && x.Name == "CDC_ICD_DIGNS_CODE" && x.CodeValues.Any());
            if (searchFieldIcd != null)
            {
                searchFieldIcd.CodeTable = codeTable;
                SearchXml objSearchXml = new SearchXml(this.userLogin, this.configuration, this.connectionStrings);
                objSearchXml.SetCodeValues(searchFieldIcd);
            }

            DisplayField displayFieldIcd = objSearchRun.DisplayFields.FirstOrDefault(x => x.Table == icdTableName && x.Name == "CDC_ICD_DIGNS_CODE");
            bool commaSeparatedListRequired = false;
            if (displayFieldIcd != null)
            {
                commaSeparatedListRequired = displayFieldIcd.IsCommaListRequired;
            }

            if (addinSearch)
            {
                tempTable = tempTable.Replace("[", string.Empty).Replace("]", string.Empty);
                StringBuilder stempsql = this.MMSEAPArtiesToCLaimICDCodesQuery(commaSeparatedListRequired, tempTable, icdTableName, searchFieldIcd);
                this.DbConnection.ExecuteNonQuery(objSearchResultsHelper.PrepareTempSQL(stempsql.ToString()));
                this.DbConnection.ExecuteNonQuery(objSearchResultsHelper.PrepareTempSQL("CREATE INDEX " + indexName + "_" + this.userLogin.UserId + " ON " + icdtempTable + "(CLAIMANT_ROW_ID)"));
            }
        }

        private StringBuilder MMSEAPArtiesToCLaimICDCodesQuery(bool commaSeparatedListRequired, string tempTable, string icdTableName, Field searchFieldIcd)
        {
            StringBuilder stempsql = new StringBuilder();
            if (commaSeparatedListRequired)
            {
                if (this.DatabaseType == Constants.DB_SQLSRVR)
                {
                    stempsql.Append("SELECT * [INTO ");
                    stempsql.Append(tempTable);
                    stempsql.Append(']');
                    stempsql.Append(" FROM (SELECT ( ");
                    stempsql.Append("STUFF((SELECT ' ,' + CAST(CDC_ICD_DIGNS_CODE AS VARCHAR(25))squarebracketstarttext()squarebracketend ");
                    stempsql.Append("FROM ");
                    stempsql.Append(icdTableName);
                    stempsql.Append(" WHERE CLAIMANT_MMSEA.CLAIMANT_ROW_ID = ");
                    stempsql.Append(icdTableName);
                    stempsql.Append(".CLAIMANT_ROW_ID ");
                    if (searchFieldIcd != null)
                    {
                        stempsql.Append(" AND " + icdTableName + ".CDC_ICD_DIGNS_CODE IN (" + searchFieldIcd.CodeList + ")");
                    }

                    stempsql.Append("FOR XML PATH(''), TYPE) ");
                    stempsql.Append(".value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') ");
                    stempsql.Append(")CDC_ICD_DIGNS_CODE, CLAIMANT_MMSEA.CLAIMANT_ROW_ID ");
                    stempsql.Append(" FROM ");
                    stempsql.Append(" CLAIMANT INNER JOIN CLAIMANT_MMSEA ON CLAIMANT.CLAIMANT_ROW_ID = CLAIMANT_MMSEA.CLAIMANT_ROW_ID ");
                    stempsql.Append(" )A2 ");
                }
                else if (this.DatabaseType == Constants.DB_ORACLE)
                {
                    stempsql.Append("SELECT [INTO ");
                    stempsql.Append(tempTable);
                    stempsql.Append(']');
                    stempsql.Append(" CLAIMANT_MMSEA.CLAIMANT_ROW_ID,(SELECT LISTAGG(CDC_ICD_DIGNS_CODE, ',')");
                    stempsql.Append(" FROM " + icdTableName + " WHERE " + icdTableName + " .CLAIMANT_ROW_ID = CLAIMANT_MMSEA.CLAIMANT_ROW_ID");
                    stempsql.Append(")CDC_ICD_DIGNS_CODE");
                    stempsql.Append(" FROM CLAIMANT INNER JOIN CLAIMANT_MMSEA ON CLAIMANT.CLAIMANT_ROW_ID = CLAIMANT_MMSEA.CLAIMANT_ROW_ID ");
                }
            }
            else
            {
                stempsql.Append("SELECT * [INTO ");
                stempsql.Append(tempTable);
                stempsql.Append(']');
                stempsql.Append(" FROM (SELECT ");
                stempsql.Append(icdTableName + ".CLAIMANT_ROW_ID,CDC_ICD_DIGNS_CODE ");
                stempsql.Append("FROM ");
                stempsql.Append(" CLAIMANT INNER JOIN CLAIMANT_MMSEA ON CLAIMANT.CLAIMANT_ROW_ID = CLAIMANT_MMSEA.CLAIMANT_ROW_ID");
                stempsql.Append(" INNER JOIN " + icdTableName + " ON " + icdTableName + ".CLAIMANT_ROW_ID = CLAIMANT_MMSEA.CLAIMANT_ROW_ID");
                if (searchFieldIcd != null)
                {
                    stempsql.Append(" WHERE CT_MMS_X_DIAGNOSIS_ICD10.CDC_ICD_DIGNS_CODE IN (");
                    stempsql.Append(searchFieldIcd.CodeList);
                    stempsql.Append(") ");
                }

                stempsql.Append(" )A3 ");
            }

            return stempsql;
        }

        private void AddEventinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery, SearchResults objSearchResults)
        {
            objSearchResults.Tablelist.Add("PHYS_SUB_SPECIALTY");
            objSearchResults.Tablelist.Add("PHYS_SUPP");
            objSearchResults.Tablelist.Add("PHYS_ENTITY");
            objSearchResults.Tablelist.Add("PHYSICIAN");
            objSearchResults.Tablelist.Add("PATIENT_SUPP");
            objSearchResults.Tablelist.Add("PATIENT_PROCEDURE");
            objSearchResults.Tablelist.Add("PATIENT_ACT_TAKEN");
            objSearchResults.Tablelist.Add("PI_X_DIAGNOSISVCODES");
            objSearchResults.Tablelist.Add("PATIENT_DIAGNOSIS");
            objSearchResults.Tablelist.Add("PATIENT_DRG_CODES");
            objSearchResults.Tablelist.Add("PAT_PRI_PHYS");
            objSearchResults.Tablelist.Add("PATIENT_ENTITY");
            objSearchResults.Tablelist.Add("PATIENT");
            objSearchResults.Tablelist.Add("PI_X_INJURY");
            objSearchResults.Tablelist.Add("PI_X_BODY_PART");
            objSearchResults.Tablelist.Add("EVENT_QM");
            objSearchResults.Tablelist.Add("EVENT_SUPP");
            objSearchResults.Tablelist.Add("EVENT_CAT");
            objSearchResults.Tablelist.Add("COMMENTS_TEXTEVENT");
            objSearchResults.Tablelist.Add("PI_SUPP");
            objSearchResults.Tablelist.Add("PI_ENTITY");
            objSearchResults.Tablelist.Add("PHYS_PRIVS");
            objSearchResults.Tablelist.Add("PHYS_CERTS");
            objSearchResults.Tablelist.Add("MED_STAFF");
            objSearchResults.Tablelist.Add("MED_ENTITY");
            objSearchResults.Tablelist.Add("MED_STAFF_SUPP");
            objSearchResults.Tablelist.Add("STAFF_PRIVS");
            objSearchResults.Tablelist.Add("STAFF_CERTS");
            objSearchResults.Tablelist.Add("EVENT_X_OUTCOME");
            objSearchResults.Tablelist.Add("EVENT_X_INT_SUPP");
            objSearchResults.Tablelist.Add("INT_SUP_ENTITY");
            objSearchResults.Tablelist.Add("INT_EMP_ENTITY");
            objSearchResults.Tablelist.Add("INT_EB_ENTITY");
            objSearchResults.Tablelist.Add("EVENT_X_INT_CODES");
            objSearchResults.Tablelist.Add("EVENT_X_INTERVENT");
            objSearchResults.Tablelist.Add("PI_X_INJURY_SUPP");
            objSearchResults.Tablelist.Add("EVENT");
            objSearchResults.Tablelist.Add("ORG_ENTITY");
            objSearchResults.Tablelist.Add("PERSON_INVOLVED");
            objSearchResults.Tablelist.Add("ORG_HIE");
            bool addeventsearch = objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.EVENT_ID", "EVENT.EVENT_ID", "EVENT");
            if (addeventsearch)
            {
                this.AddEventinSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery, objSearchResults);
            }
        }

        private void AddClaimantinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, SearchResults objSearchResults, SearchRun objSearchRun)
        {
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin, this.DbConnection);
            objSearchResults.Tablelist.Add("CLAIMANT");
            objSearchResults.Tablelist.Add("CLAIMANT_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_ATTORNEY");
            objSearchResults.Tablelist.Add("CLAIMANT_ATTORNEY_FIRM_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_EMPLOYEE");
            objSearchResults.Tablelist.Add("CLAIMANT_SUPP");
            objSearchResults.Tablelist.Add("CLAIMANT_MMSEA");
            AddMMSEAICDTablesToTableList(objSearchResults, objSearchResultsHelper);
            objSearchResults.Tablelist.Add("CLMT_MMSEA_TPOC");
            objSearchResults.Tablelist.Add("MMSEA_CLAIMANT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_BEN_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_X_MMS_CLT_REP_FIRM_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIMANT.CLAIM_ID", "CLAIMANT");
            objSearchResults.Tablelist.Add("CLAIMANT_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_EID", "CLAIMANT_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_ATTORNEY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.ATTORNEY_EID", "CLAIMANT_ATTORNEY.ENTITY_ID", "ENTITY CLAIMANT_ATTORNEY");
            objSearchResults.Tablelist.Add("CLAIMANT_ATTORNEY_FIRM_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT_ATTORNEY.PARENT_EID", "CLAIMANT_ATTORNEY_FIRM_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_ATTORNEY_FIRM_ENTITY");
            objSearchResults.Tablelist.Add("CLAIMANT_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_ROW_ID", "CLAIMANT_SUPP.CLAIMANT_ROW_ID", "CLAIMANT_SUPP");
            this.AddClaimantMMSEAinClaimSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults, objSearchRun);
        }

        private void AddEventinSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, ref string criteriaQuery, SearchResults objSearchResults)
        {
            AddPIInSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddEventChildreninSearch(arrLstDisplayTables, arrLstQueryTables, ref criteriaQuery, objSearchResults);

            objSearchResults.Tablelist.Add("PI_ENTITY");
            objSearchResults.Tablelist.Add("PI_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_EID", "PI_ENTITY.ENTITY_ID", "ENTITY PI_ENTITY");

            objSearchResults.Tablelist.Add("PI_X_INJURY_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.EVENT_ID", "PERSON_INVOLVED.EVENT_ID", "PERSON_INVOLVED");

            objSearchResults.Tablelist.Add("PI_X_INJURY_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_INJURY_SUPP.PI_ROW_ID", "PI_X_INJURY_SUPP");

            objSearchResults.Tablelist.Add("PI_SUPP");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_SUPP.PI_ROW_ID", "PI_SUPP");

            objSearchResults.Tablelist.Add("PI_X_BODY_PART");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_BODY_PART.PI_ROW_ID", "PI_X_BODY_PART");

            objSearchResults.Tablelist.Add("PI_X_INJURY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.PI_ROW_ID", "PI_X_INJURY.PI_ROW_ID", "PI_X_INJURY");

            objSearchResults.Tablelist.Add("PI_ORG_ENTITY");
            objSearchResults.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "PERSON_INVOLVED.DEPT_ASSIGNED_EID", "PI_ORG_ENTITY.ENTITY_ID", "ENTITY PI_ORG_ENTITY");

            AddPatientPIinSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddPhysicianPIinSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);
            AddMedStaffPIinSearch(arrLstDisplayTables, arrLstQueryTables, objSearchResults);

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
                objSearchResults.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_LITIGATION.CLAIM_ID", "CLAIM_X_LITIGATION ");
                objSearchResults.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_POLICY.CLAIM_ID", "CLAIM_X_POLICY");
            }

            if (personInvIncluded && objSearchResults.FromClause.IndexOf("PERSON_INVOLVED") < 0)
            {
                objSearchResults.CreateOuterJoin("PERSON_INVOLVED.EVENT_ID", "EVENT.EVENT_ID", "PERSON_INVOLVED");
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(" ( ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.CLAIM_X_LITIGATION + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM_X_LITIGATION.LITIGATION_ROW_ID )");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.CLAIM + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM.CLAIM_ID ) ");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.POLICY + "' AND PERSON_INVOLVED.PARENT_ROW_ID = CLAIM_X_POLICY.POLICY_ID ) ");
                stringBuilder.Append(" OR ( UPPER(PERSON_INVOLVED.PARENT_TABLE_NAME) = '" + Globalization.PIParentComponent.EVENT + "' AND PERSON_INVOLVED.PARENT_ROW_ID = EVENT.EVENT_ID ) )");
                objSearchResults.AppendWhereClause(stringBuilder.ToString());
            }
        }

        private void UpdateClaimSearchCriteria(ref string criteriaQuery, ref string queryFields, ref string justFieldNames, SearchResults objSearchResults)
        {
            if (objSearchResults.SysSettingsGlobal.UseEntityRole)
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
            if (objSearchResults.WhereClause.Contains("EVENT.EVENT_DESCRIPTION LIKE N'"))
            {
                objSearchResults.WhereClause = objSearchResults.WhereClause.Replace("EVENT.EVENT_DESCRIPTION LIKE N'", "EVENT.EVENT_DESCRIPTION LIKE '%");
            }

            objSearchResults.WhereClause = objSearchResults.WhereClause.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            objSearchResults.WhereClause = objSearchResults.WhereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
            objSearchResults.WhereClause = objSearchResults.WhereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");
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

                objSearchResults.AppendWhereClause(criteriaQuery);
            }
        }

        private void SetDatabasetype(DbConnection dbConnection)
        {
            if (dbConnection.State == ConnectionState.Open)
            {
                this.DatabaseType = dbConnection.DatabaseType.ToString();
            }
            else
            {
                using (dbConnection = DbFactory.GetDbConnection(this.userLogin.objRiskmasterDatabase.ConnectionString))
                {
                    this.DatabaseType = dbConnection.DatabaseType.ToString();
                }
            }
        }
    }
}
