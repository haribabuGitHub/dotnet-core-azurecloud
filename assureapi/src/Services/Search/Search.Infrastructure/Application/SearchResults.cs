// <copyright company="CSC" file="SearchResults.cs">
// Copyright © 2016, CSC
// [Copyright]
// </copyright>
namespace Search.API.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.RMApp;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;
    
    /// <summary>
    /// Class to generate search results.
    /// </summary>
    public class SearchResults
    {
        /// <summary>
        /// The fullmask.
        /// </summary>
        private const int FULLMASK = 1220400601;


        /// <summary>
        /// The ismaskon.
        /// </summary>
        private const int ISMASKON = 1220400600;

        private readonly List<string> tablelist = null;

        private readonly List<string> tablelsadded = null;

        private string FromClause = string.Empty;
        private string WhereClause = string.Empty;

        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        public SearchResults(IConfiguration configuration, ConnectionStrings connectionStrings, UserLogin userLogin)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
            this.SysSettingsGlobal = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configuration, connectionStrings);
            this.DbConnection = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
            tablelist = new List<string>();
            tablelsadded = new List<string>();
        }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        public DbConnection DbConnection
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Database Type.
        /// </summary>
        public string DatabaseType
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether print search.
        /// </summary>
        public bool PrintSearch
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the total records.
        /// </summary>
        /// <value>
        /// The total records.
        /// </value>
        public long TotalRecords
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the select org levels.
        /// </summary>
        /// <value>
        /// The select org levels.
        /// </value>
        public string SelOrgLevels
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the name of the table.
        /// </summary>
        /// <value>
        /// The name of the table.
        /// </value>
        public string TableName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the pi parent comp.
        /// </summary>
        /// <value>
        /// The  parent comp.
        /// </value>
        public string PiParentComp
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the system settings global.
        /// </summary>
        /// <value>
        /// The system settings global.
        /// </value>
        public SysSettings SysSettingsGlobal
        {
            get;
            set;
        }

        /// <summary>
        /// Does the claim search.
        /// </summary>
        /// <param name="orderBy">The order by.</param>
        /// <param name="arrLstQueryTables">The array list query tables.</param>
        /// <param name="queryFields">The query fields.</param>
        /// <param name="arrLstDisplayTables">The array list display tables.</param>
        /// <param name="arrlstDisplayFields">The array list display fields.</param>
        /// <param name="criteriaQuery">The criteria query.</param>
        /// <param name="justFieldNames">The just field names.</param>
        /// <param name="retSQL">The ret SQL.</param>
        /// <param name="claimData">The  claim data.</param>
        /// <param name="objConn">The object connection.</param>
        /// <param name="orgLevel">The org level.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="arrlstTextSuppFields">The array list text supplemental fields.</param>
        /// <param name="patientUserName">Name of the patient user.</param>
        /// <param name="filterData">The filter data.</param>
        public void DoClaimSearch(List<Tuple<string, string>> orderBy, List<string> arrLstQueryTables, List<string> arrLstDisplayTables, ref string claimData, SearchRun objSearchRun)
        {
            string queryFields = objSearchRun.SearchQueryFields;
            string criteriaQuery = objSearchRun.Criteria;
            string justFieldNames = objSearchRun.SearchJustFieldNames;

            this.WhereClause = string.Empty;
            this.FromClause = "CLAIM";
            this.tablelsadded.Add("CLAIM");
            using (LocalCache objLocalCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings))
            {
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
                this.AddPolicyinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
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
        /// set the distinct.
        /// </summary>
        /// <param name="fieldsList">The fields list.</param>
        /// <param name="arrlstTextSuppFields">The array list text fields.</param>
        /// <returns>Evaluate Distinct</returns>
        public string EvaluateDistinct(string fieldsList, List<string> arrlstTextSuppFields)
        {
            Hashtable textFieldColloction = new Hashtable
            {
                ////Entity 
                { 1, "COMMENTS" },
                { 2, "HTMLCOMMENTS" },
                ////Claimant
                { 3, "INJURY_DESCRIPTION" },
                { 4, "DAMAGE_DESCRIPTION" },
                { 5, "DAMAGE_DESCRIPTION" },
                ////Unit_X_Claim
                { 8, "DAMAGE" },
                ////Vehicle
                { 9, "TYPE_OF_SERVICE" },
                { 10, "INSURANCE_COVERAGE" },
                ////CLAIM_X_LITIGATION
                { 11, "DEMAND_ALLEGATIONS" },
                ////EXPERT
                { 12, "SPECIALTY" },
                { 13, "CASE_DESCRIPTION" },
                ////ADJUST_DATED_TEXT
                { 14, "DATED_TEXT" },
                { 15, "DATED_TEXT_HTMLCOMMENTS" },
                ////FUNDS
                { 16, "NOTES" },
                ////PERSON_INVOLVED
                { 17, "REHAB_TEXT" },
                { 18, "DESC_BY_WITNESS" },
                { 19, "ADMISSION_REASON" },
                { 20, "WHY_AT_FACILITY" },
                { 21, "OTHER_TREATMENTS" },
                { 22, "OTHER_MEDCOND" },
                ////EVENT
                { 23, "EVENT_DESCRIPTION" },
                { 24, "LOCATION_AREA_DESC" },
                { 25, "PHYS_NOTES" },
                { 26, "EVENT_DESCRIPTION_HTMLCOMMENTS" },
                ////POLICY_X_CVG_TYPE
                { 27, "REMARKS" },
                { 28, "EXCEPTIONS" },
                { 29, "PA_COMMENTS" },
                { 30, "PA_REC_ACTIONS" },
                { 31, "IR_COMMENTS" },
                { 32, "IR_REC_ACTIONS" },
                { 33, "CD_COMMENTS" },
                { 34, "CD_REC_ACTIONS" },
                { 35, "QM_COMMENTS" },
                { 36, "QM_REC_ACTIONS" },
                { 37, "NOTE_MEMO_CARETECH" },
                { 38, "LOSS_DESCRIPTION" },
                { 39, "DESCRIPTION" }
            };
            foreach (object objField in textFieldColloction)
            {
                if (fieldsList.IndexOf(((DictionaryEntry)objField).Value.ToString()) >= 0)
                {
                    return string.Empty;
                }
            }

            foreach (object objTextSuppField in arrlstTextSuppFields)
            {
                if (fieldsList.IndexOf(objTextSuppField.ToString()) >= 0)
                {
                    return string.Empty;
                }
            }

            return " DISTINCT ";
        }

        private void CreateOuterJoin(string joinleftclause, string joinrightclause, string jointable)
        {
            string stemp = " LEFT OUTER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause;
            if (!this.tablelsadded.Contains(jointable.Trim()))
            {
                this.tablelsadded.Add(jointable.Trim());
                this.FromClause += stemp;
            }
        }

        private bool CreateSqlJoin(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, string joinleftclause, string joinrightclause, string jointable, string where = "", bool bclearlist = true)
        {
            bool breturn = false;
            if (arrLstQueryTables.Count > 0 && this.tablelist.Count > 0 && arrLstQueryTables.Where(x => this.tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateInnerJoin(joinleftclause, joinrightclause, jointable);
                this.AppendWhereClause(where);
                breturn = true;
            }
            else if (arrLstDisplayTables.Count > 0 && this.tablelist.Count > 0 && arrLstDisplayTables.Where(x => this.tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateOuterJoin(joinleftclause, joinrightclause, jointable);
                this.AppendWhereClause(where);
                breturn = true;
            }

            if (bclearlist && this.tablelist.Count > 0)
            {
                this.tablelist.Clear();
            }

            return breturn;
        }

        private void CreateInnerJoin(string joinleftclause, string joinrightclause, string jointable)
        {
            string stemp = " INNER JOIN " + jointable + " ON " + joinleftclause + " = " + joinrightclause;

            if (!this.tablelsadded.Contains(jointable))
            {
                this.tablelsadded.Add(jointable);
                this.FromClause += stemp;
            }
        }

        /// <summary>
        /// Generate the search results.
        /// </summary>
        /// <param name="arrlstFieldTypes">The array list field types.</param>
        /// <param name="arrlstColumnHeaders">The array list column headers.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="langCode">The language code.</param>
        /// <returns>Search Results</returns>
        public long GenJsonResults(string outputPath, SearchRun objSearchRun, ref Results objSearchResultList, ArrayList arrlstFieldTypes, ArrayList arrlstColumnHeaders, string resultData)
        {   
            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            long rowStart = Convert.ToInt32(objSearchRun.RowStart);
            long catId = objSearchRun.CatId; 
            string sysEx = objSearchRun.SysEx;
            int searchViewId = objSearchRun.ViewId; 
            string SearchCatType;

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

            ////Start search def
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

            ////Read data and create row list
            arrClaimWholeData = resultData.Split(arrClaimWholeDataSeparator, System.StringSplitOptions.None);
            string[] arrClaimSpecificData;
            if (arrClaimWholeData.Length > 0)
            {
                arrClaimSpecificData = arrClaimWholeData[0].Split(arrClaimSpecificDataSeparator, System.StringSplitOptions.None);
                fieldCount = arrClaimSpecificData.Length - 1;
            }

            maxLoop = arrClaimWholeData.Length;
            this.TotalRecords = long.Parse(objSearchRun.TotalRecords);
            ////set page bounds attributes so XSL can display correct rows
            long rowEnd = (rowStart - 1) + pageSize;
            if (rowEnd > (this.TotalRecords - 1))
            {
                rowEnd = this.TotalRecords;
            }

            objCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings);
            objAdditionalParamters = new SearchAdditionalParameters
            {
                UseEntityRole = this.SysSettingsGlobal.UseEntityRole.ToString()
            };
            objSearchResultList = new Results();
            gridID = "search_" + searchViewId.ToString();
            for (claimCount = 0; claimCount < maxLoop; claimCount++)
            {
                dynamic dynamicExpando = new ExpandoObject();
                var objResponseJson = dynamicExpando as IDictionary<string, object>;
                arrClaimSpecificData = arrClaimWholeData[claimCount].Split(arrClaimSpecificDataSeparator, System.StringSplitOptions.None);
                this.GetLinkOnCategoryId(catId, ref arrClaimSpecificData, ref fieldCount, objCache, objResponseJson);

                if (arrClaimSpecificData[0].Length == 0)
                {
                    continue;
                }

                objResponseJson["pid"] = arrClaimSpecificData[0];
                dynamic objParm = new ExpandoObject();
                objParm.catId = catId;
                objParm.objCache = objCache;
                objParm.arrlstColumnHeaders = arrlstColumnHeaders;
                this.BindResponseJsonColumnHeader(objParm, arrlstFieldTypes, ref arrClaimSpecificData, ref fieldCount, objResponseJson);

                lstResponse.Add(objResponseJson);
            }
            SearchCatType = catId switch
            {
                ////Claim search
                ConstGlobals.CLAIM_SEARCH => "claim",
                _ => throw new Claims.ExceptionTypes.RMAppException("Search not identified"),
            };
            objSearchResultList.AdditionalParams = new SearchAdditionalParameters();
            objAdditionalParamters.UseEntityRole = this.SysSettingsGlobal.UseEntityRole.ToString();
            objAdditionalParamters.SearchCat = Convert.ToString(SearchCatType);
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

        private void BindResponseJsonColumnHeader(dynamic objParm, ArrayList arrlstFieldTypes, ref string[] arrClaimSpecificData, ref int fieldCount, IDictionary<string, object> objResponseJson)
        {
            int currField;
            string tmp;
            string columnHeader;
            ArrayList arrlstColumnHeaders = objParm.arrlstColumnHeaders;
            LocalCache objCache = objParm.objCache;

            for (currField = 1; currField < fieldCount; ++currField)
            {
                if (currField > arrlstFieldTypes.Count)
                {
                    break;
                }

                tmp = this.FormatDisplayField(arrClaimSpecificData[currField], currField, arrlstFieldTypes, objCache, this.userLogin.objUser.NlsCode.ToString());

                ////Save data
                columnHeader = this.ReplaceSpecialCharacterToWords(arrlstColumnHeaders[currField - 1].ToString());

                ////This indicates it is the first column and need to replace the empty string with "<No Data>" for teh first column only
                if ((currField - 1) == 0 && (tmp == null || tmp == ""))
                {
                    tmp = "No Data";
                }

                if (arrlstFieldTypes[currField - 1].ToString() == GlobalConstants.CURRENCY)
                {
                    if (tmp.Substring(0, 1) == "-" || tmp.Substring(0, 1) == "(")
                    {
                        objResponseJson[columnHeader] = "(" + tmp.Substring(1).Replace(")", "") + ")";
                    }
                    else
                    {
                        objResponseJson[columnHeader] = tmp;
                    }
                }
                else
                {
                    objResponseJson[columnHeader] = tmp;
                }
            }
        }
        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns></returns>
        private string ReplaceSpecialCharacterToWords(string strReplace)
        {
            string strRepalceString = strReplace.Replace(" ", "SBLANK").Replace("/", "SBSLASH")
                    .Replace("~", "STILED").Replace("!", "SXCLAIMATION").Replace("@", "SATADD")
                    .Replace("#", "SHASH").Replace("$", "SDOLLAR").Replace("%", "SPERCENT").Replace("^", "SCAP")
                    .Replace("&", "SAMPERSAND").Replace("*", "SSTAR").Replace("(", "SUBRACE").Replace(")", "SLBRACE")
                    .Replace("-", "SDASH").Replace("\"", "SFSLASH").Replace("?", "SQUES").Replace(".", "SDOTS");
            return strRepalceString;
        }

        /// <summary>
        /// Replaces the special character to words.
        /// </summary>
        /// <param name="strReplace">The string replace.</param>
        /// <returns></returns>
        private string ReplaceWordsToSpecialCharacter(string strReplace)
        {
            string strRepalceString = strReplace.Replace("SBLANK", " ").Replace("SBSLASH", "/")
                    .Replace("STILED", "~").Replace("SXCLAIMATION", "!").Replace("SATADD", "@")
                    .Replace("SHASH", "#").Replace("SDOLLAR", "$").Replace("SPERCENT", "%").Replace("SCAP", "^")
                    .Replace("SAMPERSAND", "&").Replace("SSTAR", "*").Replace("SUBRACE", "(").Replace("SLBRACE", ")")
                    .Replace("SDASH", "-").Replace("SFSLASH", "\"").Replace("SQUES", "?").Replace("SDOTS", ".");
            return strRepalceString;
        }
        private void GetLinkOnCategoryId(long catId, ref string[] arrClaimSpecificData, ref int fieldCount, LocalCache objCache, IDictionary<string, object> objResponseJson)
        {
            if (catId == 1 && arrClaimSpecificData[0] != string.Empty)
            {
                int eventId = Convert.ToInt32(arrClaimSpecificData[0]);
                int lobCode = Convert.ToInt32(arrClaimSpecificData[1]);
                int claimId = Convert.ToInt32(arrClaimSpecificData[2]);
                arrClaimSpecificData = arrClaimSpecificData.Skip(2).ToArray();
                fieldCount = arrClaimSpecificData.Length - 1;
                if (eventId > 0 && claimId > 0 && catId == 1)
                {
                    string shortCode = string.Empty;
                    string shortCodeDes = string.Empty;
                    objCache.GetCodeInfo(lobCode, ref shortCode, ref shortCodeDes);
                    var properties = new Dictionary<string, string>
                    {
                        { "href", "/riskmasterapi/events/" + eventId + "/claim" + shortCode.ToLower().ToString() + "/" + claimId },
                        { "method", "GET" },
                        { "recordId", Convert.ToString(claimId) },
                        { "rel", "claim" + shortCode.ToLower().ToString() }
                    };
                    var lstLinks = new List<Dictionary<string, string>>
                    {
                        properties
                    };
                    objResponseJson["links"] = lstLinks;
                    objResponseJson["searchType"] = "claim";
                }
            }
        }

        private void AppendWhereClause(string condition)
        {
            if (!string.IsNullOrEmpty(condition))
            {
                if (this.WhereClause != string.Empty)
                {
                    this.WhereClause += " AND ";
                }

                this.WhereClause = this.WhereClause + " " + condition;
            }
        }


        private void AddClaimantinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {

            this.tablelist.Add("CLAIMANT");
            this.tablelist.Add("CLAIMANT_ENTITY");
            this.tablelist.Add("CLAIMANT_ATTORNEY");
            this.tablelist.Add("CLAIMANT_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.CLAIM_ID", "CLAIMANT.CLAIM_ID", "CLAIMANT");


            this.tablelist.Add("CLAIMANT_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIMANT.CLAIMANT_EID", "CLAIMANT_ENTITY.ENTITY_ID", "ENTITY CLAIMANT_ENTITY");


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

            AddUnitSalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables);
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
            if (((this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstDisplayTables, "CLAIM_X_QUOTATION"))
                    || (this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstDisplayTables, "CLAIM_QUOTATIONS_DETAILS"))
                    || (this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstDisplayTables, "QUOTATION_SUPP"))
                    || (this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstQueryTables, "CLAIM_X_QUOTATION"))
                    || (this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstQueryTables, "CLAIM_QUOTATIONS_DETAILS"))
                    || (this.ExistsInArray(arrLstQueryTables, "CLAIM_X_PROPERTY") && this.ExistsInArray(arrLstQueryTables, "QUOTATION_SUPP")))

                   && !(this.ExistsInArray(arrLstQueryTables, "CLAIM_X_QUOTATION")))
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

            AddPropertySalvageinClaimSearch(arrLstDisplayTables, arrLstQueryTables);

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
            if (this.ExistsInArray(arrLstQueryTables, "CLAIM_PRG_NOTE"))
            {
                this.CreateInnerJoin("CLAIM.CLAIM_ID", "CLAIM_PRG_NOTE.CLAIM_ID", "CLAIM_PRG_NOTE");
                if (queryFields.Contains("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH"))
                {
                    if (this.DatabaseType == Constants.DB_ORACLE)
                    {
                        queryFields = queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(SUBSTR(NOTE_MEMO_CARETECH,0,4000) AS VARCHAR2(4000))");
                    }
                    else
                    {
                        queryFields = queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(NOTE_MEMO_CARETECH AS VARCHAR(MAX))");
                    }
                }
            }
            else if (this.ExistsInArray(arrLstDisplayTables, "CLAIM_PRG_NOTE"))
            {
                if (queryFields.Contains("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH"))
                {
                    if (this.DatabaseType == Constants.DB_ORACLE)
                    {
                        queryFields = queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(SUBSTR(NOTE_MEMO_CARETECH,0,4000) AS VARCHAR2(4000))");
                    }
                    else
                    {
                        queryFields = queryFields.Replace("CLAIM_PRG_NOTE.NOTE_MEMO_CARETECH", "CAST(NOTE_MEMO_CARETECH AS VARCHAR(MAX))");
                    }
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
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM_X_SUBRO.SUBROGATION_SUPP", "SUBROGATION_SUPP.SUBROGATION_ROW_ID", "SUBROGATION_SUPP");
        }

        private void AddPolicyinClaimSearch(List<string> arrLstDisplayTables, List<string> arrLstQueryTables)
        {
            this.tablelist.Add("POLICY");
            this.tablelist.Add("INSURER_ENTITY");
            this.tablelist.Add("POLICY_X_INSURER");
            this.tablelist.Add("REINSURER_ENTITY");
            this.tablelist.Add("POLICY_X_INS_REINS");
            this.tablelist.Add("POLICY_X_CVG_TYPE");
            this.tablelist.Add("POLICY_X_MCO");
            this.tablelist.Add("MCO_ENTITY");
            this.tablelist.Add("POLICY_SUPP");

            bool addpolicysearch = this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "CLAIM.PRIMARY_POLICY_ID", "[CLAIM_POL_TEMP].POLICY_ID", "[CLAIM_POL_TEMP]");
            if (addpolicysearch)
            {
                string stempsql = @"SELECT * [INTO CLAIM_POL_TEMP]  FROM (SELECT  POLICY.* FROM CLAIM,POLICY WHERE 
                                 CLAIM.PRIMARY_POLICY_ID = POLICY.POLICY_ID
                                 UNION
                                  SELECT POLICY.* FROM CLAIM,POLICY,CLAIM_X_POLICY WHERE
                                     CLAIM.CLAIM_ID = CLAIM_X_POLICY.CLAIM_ID AND POLICY.POLICY_ID = CLAIM_X_POLICY.POLICY_ID) A1";
                this.ExecSearchSQL(this.PrepareTempSQL(stempsql));
                this.DbConnection.ExecuteNonQuery(this.PrepareTempSQL("CREATE INDEX CLPOLT_" + this.userLogin.UserId + " ON [CLAIM_POL_TEMP](POLICY_ID)"));
            }

            this.tablelist.Add("POLICY_X_CVG_TYPE");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_CVG_TYPE.POLICY_ID", "[CLAIM_POL_TEMP].POLICY_ID", "POLICY_X_CVG_TYPE");

            this.tablelist.Add("POLICY_X_MCO");
            this.tablelist.Add("MCO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.POLICY_ID", "[CLAIM_POL_TEMP].POLICY_ID", "POLICY_X_MCO");

            this.tablelist.Add("MCO_ENTITY");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "POLICY_X_MCO.MCO_EID", "MCO_ENTITY.ENTITY_ID", "ENTITY MCO_ENTITY");

            this.tablelist.Add("POLICY_SUPP");
            this.CreateSqlJoin(arrLstDisplayTables, arrLstQueryTables, "[CLAIM_POL_TEMP].POLICY_ID", "POLICY_SUPP.POLICY_ID", "POLICY_SUPP");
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

            if ((this.ExistsInArray(arrLstDisplayTables, "PI_SUPP") && !this.ExistsInArray(arrLstQueryTables, "PI_SUPP")) ||
                     this.ExistsInArray(arrLstDisplayTables, "PI_ENTITY") || (this.ExistsInArray(arrLstDisplayTables, "PERSON_INVOLVED")))
            {
                personInvIncluded = true;
            }

            if (personInvIncluded ||
                this.ExistsInArray(arrLstQueryTables, "PI_ENTITY") ||
                this.ExistsInArray(arrLstQueryTables, "PERSON_INVOLVED") ||
                this.ExistsInArray(arrLstQueryTables, "PI_X_BODY_PART") ||
                this.ExistsInArray(arrLstQueryTables, "PI_X_INJURY") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_ENTITY") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_DRG_CODES") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_DIAGNOSIS") ||
                this.ExistsInArray(arrLstQueryTables, "PI_X_DIAGNOSISVCODES") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_ACT_TAKEN") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_PROCEDURE") ||
                this.ExistsInArray(arrLstQueryTables, "PATIENT_SUPP") ||
                this.ExistsInArray(arrLstQueryTables, "PHYSICIAN") ||
                this.ExistsInArray(arrLstQueryTables, "PHYS_ENTITY") ||
                this.ExistsInArray(arrLstQueryTables, "PHYS_SUPP") ||
                this.ExistsInArray(arrLstQueryTables, "PHYS_SUB_SPECIALTY") ||
                this.ExistsInArray(arrLstQueryTables, "PHYS_PRIVS") ||
                this.ExistsInArray(arrLstQueryTables, "PHYS_CERTS") ||
                this.ExistsInArray(arrLstQueryTables, "MED_STAFF") ||
                this.ExistsInArray(arrLstQueryTables, "MED_ENTITY") ||
                this.ExistsInArray(arrLstQueryTables, "MED_STAFF_SUPP") ||
                this.ExistsInArray(arrLstQueryTables, "STAFF_PRIVS") ||
                this.ExistsInArray(arrLstQueryTables, "STAFF_CERTS") ||
                this.ExistsInArray(arrLstQueryTables, "PAT_PRI_PHYS"))
            {

                this.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_LITIGATION.CLAIM_ID", "CLAIM_X_LITIGATION ");
                this.CreateOuterJoin("CLAIM.CLAIM_ID", "CLAIM_X_POLICY.CLAIM_ID", "CLAIM_X_POLICY");
            }

            if (personInvIncluded && this.FromClause.IndexOf("PERSON_INVOLVED") < 0)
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
                            this.CreateOuterJoin("CLAIM.CLAIM_ID", multiCodeTableAlias + ".RECORD_ID", "SUPP_MULTI_VALUE" + multiCodeTableAlias);
                            this.AppendWhereClause(multiCodeTableAlias + ".FIELD_ID = " + fieldId);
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


            if (this.WhereClause.Contains("EVENT.EVENT_DESCRIPTION LIKE N'"))
            {
                this.WhereClause = this.WhereClause.Replace("EVENT.EVENT_DESCRIPTION LIKE N'", "EVENT.EVENT_DESCRIPTION LIKE '%");
            }
            this.WhereClause = this.WhereClause.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            this.WhereClause = this.WhereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
            this.WhereClause = this.WhereClause.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");


            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
            justFieldNames = justFieldNames.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");

            if (!string.IsNullOrEmpty(criteriaQuery.Trim()))
            {
                if (criteriaQuery.IndexOf("CLAIM.DTTM_CLOSED") > -1)
                {
                    if (this.DatabaseType == Constants.DB_ORACLE)
                    {
                        criteriaQuery = criteriaQuery.Replace("CLAIM.DTTM_CLOSED", "SUBSTR(CLAIM.DTTM_CLOSED,1,8)");
                    }
                    else
                    {
                        criteriaQuery = criteriaQuery.Replace("CLAIM.DTTM_CLOSED", "SUBSTRING(CLAIM.DTTM_CLOSED,1,8)");
                    }
                }
                else if (criteriaQuery.IndexOf("CLAIM.LOSS_DESCRIPTION") > -1)
                {
                    if (this.DatabaseType == Constants.DB_ORACLE)
                    {
                        criteriaQuery = criteriaQuery.Replace("CLAIM.LOSS_DESCRIPTION", "dbms_lob.substr(CLAIM.LOSS_DESCRIPTION)");
                    }
                    else
                    {
                        criteriaQuery = criteriaQuery.Replace("CLAIM.LOSS_DESCRIPTION", "CAST(CLAIM.LOSS_DESCRIPTION AS VARCHAR(MAX))");
                    }
                }

                this.AppendWhereClause(criteriaQuery);
            }
        }

        /// <summary>
        /// Deletes the oracle tables.
        /// </summary>
        /// <param name="sqlQuery">The SQL query.</param>
        private void DeleteOracleTables(string sqlQuery)
        {
            using DbConnection objconn = DbFactory.GetDbConnection(this.userLogin.objRiskmasterDatabase.ConnectionString);
            objconn.ExecuteNonQuery(sqlQuery);
        }

        /// <summary>
        /// Gets the code list.
        /// </summary>
        /// <param name="tableId">The table identifier.</param>
        /// <param name="connectString">The connection string.</param>
        /// <returns>Code List</returns>
        private DataSet GetCodeList(string tableId, string connectString)
        {
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            querySql = new StringBuilder();
            querySql.Append("SELECT CODES.CODE_ID,CODES.SHORT_CODE,CODES_TEXT.CODE_DESC,CODES.LINE_OF_BUS_CODE FROM CODES,CODES_TEXT");
            querySql.AppendFormat(" WHERE CODES.TABLE_ID ={0}", "~TableID~");
            querySql.Append(" AND CODES.CODE_ID = CODES_TEXT.CODE_ID AND CODES.DELETED_FLAG = 0 AND CODES.CODE_ID <> 0");
            querySql.Append(" ORDER BY CODES.SHORT_CODE,CODES_TEXT.CODE_DESC");
            dictParams = new Dictionary<string, object>
            {
                { "TableID", tableId }
            };
            return DbFactory.ExecuteDataSet(connectString, querySql.ToString(), dictParams, this.userLogin.ClientId);
        }
        private string ReplaceFieldName(string fieldnames)
        {
            fieldnames = fieldnames.Replace("FUNDS.PMT_CURRENCY_AMOUNT", "CONCAT( CONCAT( FUNDS.PMT_CURRENCY_AMOUNT , '_') , FUNDS.PMT_CURRENCY_CODE)");
            fieldnames = fieldnames.Replace("FUNDS.CLAIM_CURRENCY_AMOUNT", "CONCAT( CONCAT( FUNDS.CLAIM_CURRENCY_AMOUNT , '_') , FUNDS.CLAIM_CURRENCY_CODE)");
            return fieldnames;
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
                if (searchOrderBy.Length == 0)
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

        /// <summary>
        /// Gets the result string.
        /// </summary>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="pageNumber">The page number.</param>
        /// <param name="objConn">The object connection.</param>
        /// <param name="from">From query.</param>
        /// <param name="fieldNames">The field names.</param>
        /// <param name="whereResult">The where result.</param>
        /// <param name="orderBy">The order by.</param>
        /// <param name="hipaaColumn">The column.</param>
        /// <param name="hipaaId">The identifier.</param>
        /// <param name="retSQL">The ret SQL.</param>
        /// <returns>Result string</returns>
        private string GetResultString(SearchRun objSearchRun, string fieldNames, List<Tuple<string, string>> orderByList, string hipaaColumn)
        {
            int countExtra = 0;
            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            long rowStart = Convert.ToInt32(objSearchRun.RowStart);

            if (rowStart == 0)
            {
                rowStart = 1;
            }

            long rowEnd = (rowStart - 1) + pageSize;

            string orderBy = FormatOrderBy(orderByList);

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

            fieldNames = this.ReplaceFieldName(fieldNames);
            string sqlQuery1 = this.PrepareOtherTempSQL(fieldNames, orderBy, rowStart, rowEnd);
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
                string sqlCount = "SELECT COUNT(1) FROM " + this.FromClause + " WHERE " + this.WhereClause;
                this.TotalRecords = Conversion.ConvertStrToLong(Conversion.ConvertObjToStr((DbFactory.ExecuteScalar(this.userLogin.objRiskmasterDatabase.ConnectionString, sqlCount))));
            }

            objSearchRun.TotalRecords = this.TotalRecords.ToString();
            objSearchRun.RowStart = rowStart.ToString();
            return objSB.ToString();
        }

        /// <summary>
        /// Creates the SMV alias.
        /// </summary>
        /// <param name="arrlstArray">The array list.</param>
        /// <param name="from">From query.</param>
        /// <param name="whereResult">The where result.</param>
        /// <param name="field">The field.</param>
        private void CreateSMVAlias(List<string> arrlstArray, string field)
        {
            for (int bound = 0; bound < arrlstArray.Count; bound++)
            {
                if (arrlstArray[bound].ToString().IndexOf("SUPP_MULTI_VALUE") != -1)
                {
                    this.FromClause = string.IsNullOrEmpty(this.FromClause) ? arrlstArray[bound].ToString() : this.FromClause + "," + arrlstArray[bound];
                    this.AppendWhereClause(field + " = " + arrlstArray[bound].ToString().Substring(17) + ".RECORD_ID");
                }
            }
        }

        /// <summary>
        /// Executes the search SQL.
        /// </summary>
        /// <param name="sqlQuery">The SQL query.</param>
        /// <param name="objConn">The object connection.</param>
        private void ExecSearchSQL(string sqlQuery)
        {
            this.DbConnection.ExecuteNonQuery(this.PrepareTempSQL(sqlQuery));
        }

        private string PrepareOtherTempSQL(string fieldNames, string orderby, long startindex, long endindex)
        {
            string temp = "SELECT " + fieldNames + ", ROW_NUMBER() OVER( ORDER BY " + orderby + ")  RNO FROM " + this.FromClause + " WHERE " + this.WhereClause;

            if (this.PrintSearch)
            {
                return temp;
            }

            return "SELECT * FROM  (" + temp + " )  RESULTS WHERE RESULTS.RNO >= " + startindex + " AND RESULTS.RNO <= " + endindex;
        }

        private void CleanupSearchStoredProcOracle(string tableName)
        {
            DbCommand objCommand;
            DbParameter objParam;
            string strRegExpr = "^(?<CONN_STR_VALUE>[^;].+)UID=(?<UID_VALUE>[^;]+);PWD=(?<PWD_VALUE>[^;]+)[;]*$";
            const string USER_ID = "UID_VALUE";
            string strMatchValue;
            Match regExMatch = Regex.Match(this.userLogin.objRiskmasterDatabase.ConnectionString, strRegExpr, RegexOptions.IgnoreCase);
            strMatchValue = regExMatch.Groups[USER_ID].Value;
            objCommand = this.DbConnection.CreateCommand();
            objCommand.CommandType = System.Data.CommandType.StoredProcedure;
            objCommand.CommandText = "CLEANUPSEARCH";
            objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = tableName;
            objParam.ParameterName = "p_Table_Name";
            objCommand.Parameters.Add(objParam);
            ////deb:MITS 24404
            objParam = objCommand.CreateParameter();
            objParam.Direction = System.Data.ParameterDirection.Input;
            objParam.Value = strMatchValue;
            objParam.ParameterName = "patientUserName";
            objCommand.Parameters.Add(objParam);
            ////deb
            objCommand.ExecuteNonQuery();
        }

        private string PrepareTempSQL(string sqlQuery)
        {
            int position;
            int posTemp;
            string temp;
            string tempName;
            string shortTempName;
            string shortUserID;
            string tempOracle;
            temp = sqlQuery;
            position = temp.IndexOf("[INTO ");
            if (position != -1)
            {
                posTemp = temp.IndexOf("]", position + 6);
                tempName = temp.Substring(position + 6, posTemp - position - 6);
                switch (this.DatabaseType)
                {
                    case Constants.DB_SQLSRVR:
                        temp = temp.Substring(0, position - 1) + " INTO #" + tempName + " " + temp.Substring(posTemp + 1);
                        break;
                    case Constants.DB_ORACLE:
                        tempName = "S_" + tempName;
                        shortTempName = tempName.Length > 21 ? tempName.Substring(0, 21) : tempName;
                        shortUserID = this.userLogin.UserId.ToString().Length > 7 ? this.userLogin.UserId.ToString().Substring(0, 8) : this.userLogin.UserId.ToString();
                        this.CleanupSearchStoredProcOracle(shortTempName + "_" + shortUserID);
                        temp = "CREATE TABLE " + shortTempName + "_" + shortUserID + " PARALLEL AS " + temp.Substring(0, position - 1) + " " + temp.Substring(posTemp + 1);
                        break;
                }
            }

            ////replace temp table create (depending on DB)
            this.GetTempUserData(ref temp);

            ////Alter Index names on Oracle

            if (this.DatabaseType == Constants.DB_ORACLE && (temp.Substring(0, 13) == "CREATE INDEX " && (temp.Substring(13, 1)) != " "))
            {
                int index = temp.IndexOf("ON");
                string name = string.Empty;
                if (index != -1)
                {
                    name = temp.Substring(14);
                    name = name.Split(" ".ToCharArray())[0];
                }

                temp = "CREATE INDEX S_" + temp.Substring(14);
                if (name != string.Empty)
                {
                    tempOracle = "DROP INDEX " + "S_" + name;
                    this.DeleteOracleTables(tempOracle);
                }
            }

            return temp;
        }

        private void GetTempUserData(ref string temp)
        {
            int position = temp.IndexOf("[");
            string tempName;
            int posTemp;
            string shortTempName;
            string shortUserID;

            while (position != -1)
            {
                posTemp = temp.IndexOf("]");
                tempName = temp.Substring(position + 1, posTemp - position - 1).Trim();
                switch (this.DatabaseType)
                {
                    case Constants.DB_SQLSRVR:
                        tempName = "#" + tempName;
                        break;
                    case Constants.DB_ORACLE:
                        tempName = "S_" + tempName;
                        shortTempName = tempName.Length > 21 ? tempName.Substring(0, 21) : tempName;
                        shortUserID = this.userLogin.UserId.ToString().Length > 7 ? this.userLogin.UserId.ToString().Substring(0, 8) : this.userLogin.UserId.ToString();
                        tempName = shortTempName + "_" + shortUserID;
                        break;
                }

                temp = temp.Substring(0, position) + tempName + temp.Substring(posTemp + 1);
                position = temp.IndexOf("[");
            }

            ////Replace | with AS or blank (depending on db)
            if (this.DatabaseType == Constants.DB_ORACLE)
            {
                temp = temp.Replace("||", "^%^~rmA^%^~");
                temp = temp.Replace("|", " ");
                temp = temp.Replace("^%^~rmA^%^~", " || ");
            }
            else
            {
                temp = temp.Replace("|", " ");
            }
        }

        /// <summary>
        /// Formats the display field.
        /// </summary>
        /// <param name="moduleSpecificData">The module specific data.</param>
        /// <param name="col">The columns.</param>
        /// <param name="arrlstFieldTypes">The array list field types.</param>
        /// <param name="objCache">The object cache.</param>
        /// <param name="langCode">The language code.</param>
        /// <returns>Format Field</returns>
        private string FormatDisplayField(string moduleSpecificData, int col, ArrayList arrlstFieldTypes, LocalCache objCache, string langCode = "1033")
        {
            string result = string.Empty;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            bool inSuccess;
            try
            {
                switch (arrlstFieldTypes[col - 1].ToString())
                {
                    case GlobalConstants.CHECK_BOX:
                        result = ((moduleSpecificData != string.Empty) && (moduleSpecificData != "0")) ? "Yes" : "No";
                        break;
                    case GlobalConstants.CODE_LOOKUP:
                    case GlobalConstants.CODE:
                    case GlobalConstants.CODE_MULTILOOKUP:
                        result = this.CaseCODE_MULTILOOKUP(moduleSpecificData, objCache);
                        break;
                    case GlobalConstants.ORGH_LOOKUP:
                        result = this.CaseORGH_LOOKUP(moduleSpecificData, objCache);
                        break;
                    case GlobalConstants.STATE:
                    case GlobalConstants.MULTI_STATE:
                        objCache.GetStateInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
                        if (tmp != string.Empty && tmpResult != string.Empty)
                        {
                            filler = " - ";
                        }

                        result = tmp + filler + tmpResult;
                        break;
                    case GlobalConstants.ENTITY_LIST:
                    case GlobalConstants.ENTITY:
                        result = this.CaseENTITY(moduleSpecificData, objCache);

                        break;
                    case GlobalConstants.CURRENCY:
                        if (this.SysSettingsGlobal.UseMultiCurrency != 0)
                        {
                            result = this.CaseCURRENCY(moduleSpecificData);

                        }
                        else
                        {
                            result = CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, Conversion.ConvertStrToDouble(moduleSpecificData), this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, configuration);
                        }

                        break;
                    case GlobalConstants.NUMERIC:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.DOUBLE:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.TEXT:
                        result = moduleSpecificData;
                        break;

                    case GlobalConstants.SSN:
                        result = this.CaseSSN(moduleSpecificData);
                        break;
                    case GlobalConstants.DATE:
                        result = Conversion.GetUIDate(moduleSpecificData, langCode, this.userLogin.ClientId, this.configuration, this.connectionStrings);
                        break;
                    case GlobalConstants.TIME:
                        result = Conversion.GetDBTimeFormat(moduleSpecificData, "t");
                        break;
                    case GlobalConstants.TABLE_LIST:
                        result = objCache.GetUserTableName(Conversion.ConvertStrToLong(moduleSpecificData));
                        break;
                    case GlobalConstants.TEXTML:
                    case GlobalConstants.FREECODE:

                        result = moduleSpecificData;
                        result = result.Replace((char)13, ' ');
                        result = result.Replace((char)10, ' ');
                        break;
                    case GlobalConstants.ATTACHEDRECORD:
                        result = moduleSpecificData;
                        break;
                    case GlobalConstants.USER_LOOKUP + "|0":
                    case GlobalConstants.USER_LOOKUP + "|1":
                    case GlobalConstants.USER_MULTILOOKUP + "|0":
                    case GlobalConstants.USER_MULTILOOKUP + "|1":
                        string fieldType = arrlstFieldTypes[col - 1].ToString();
                        bool isUser = false;
                        if (Conversion.CastToType<int>(fieldType.Substring(fieldType.IndexOf("|") + 1, 1), out inSuccess) == 0)
                        {
                            isUser = true;
                        }
                        if (!isUser)
                        {
                            result = objCache.GetGroupName(Conversion.CastToType<int>(moduleSpecificData, out inSuccess), this.userLogin.DatabaseId);
                        }

                        break;
                    default:
                        throw new RMAppException(Globalization.GetString("ResultList.FormatDisplayField.FieldError", this.userLogin.ClientId));
                }

                return result;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("SearchResults.FormatDisplayField.FormatError", this.userLogin.ClientId), p_objException);
            }
        }
        private string CaseORGH_LOOKUP(string moduleSpecificData, LocalCache objCache)
        {
            string result;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            objCache.GetOrgInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
            if (tmp != string.Empty && tmpResult != string.Empty)
            {
                filler = " - ";
            }

            result = tmp + filler + tmpResult;
            return result;
        }
        private string CaseENTITY(string moduleSpecificData, LocalCache objCache)
        {
            string result;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            objCache.GetEntityInfo(Conversion.ConvertStrToLong(moduleSpecificData), ref tmp, ref tmpResult);
            result = (!string.IsNullOrEmpty(tmp) && !string.IsNullOrEmpty(tmpResult)) ? tmpResult + ", " + tmp : tmp + " " + tmpResult;
            result = result.Trim();
            return result;
        }
        private string CaseSSN(string moduleSpecificData)
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(moduleSpecificData) && ((this.userLogin.IsAllowed(FULLMASK) || this.userLogin.IsAllowed(ConstGlobals.PARTIALMASK)) && this.userLogin.IsAllowed(ISMASKON)))
            {
                result = new Regex("\\d").Replace(moduleSpecificData, "#");
            }
            else if (!string.IsNullOrEmpty(moduleSpecificData))
            {
                result = moduleSpecificData.Replace("'", string.Empty);
            }
            return result;
        }
        private string CaseCODE_MULTILOOKUP(string moduleSpecificData, LocalCache objCache)
        {
            string result;
            string tmp = string.Empty;
            string tmpResult = string.Empty;
            string filler = string.Empty;
            if (moduleSpecificData != "Yes" && moduleSpecificData != "No")
            {
                objCache.GetCodeInfo(Conversion.ConvertStrToInteger(moduleSpecificData), ref tmp, ref tmpResult);
                if (tmp != string.Empty && tmpResult != string.Empty)
                {
                    filler = " - ";
                }

                result = tmp + filler + tmpResult;
            }
            else
            {
                result = moduleSpecificData;
            }
            return result;

        }
        private string CaseCURRENCY(string moduleSpecificData)
        {
            string result = string.Empty;
            if (string.Equals(moduleSpecificData.Trim(), "_"))
            {
                result = CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, 0, this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, configuration);
            }
            else
            {
                string[] arrCurrency = moduleSpecificData.Split('_');
                if (arrCurrency != null)
                {
                    if (arrCurrency.Length > 1)
                    {
                        int iD = int.Parse(arrCurrency[1].Trim());

                        result = (iD > 0) ? CommonFunctions.ConvertByCurrencyCode(int.Parse(arrCurrency[1].Trim()), Conversion.ConvertStrToDouble(arrCurrency[0].Trim()), this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, configuration) : CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, Conversion.ConvertStrToDouble(arrCurrency[0].Trim()), this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, configuration);
                    }
                    else
                    {
                        result = CommonFunctions.ConvertByCurrencyCode(this.SysSettingsGlobal.BaseCurrencyType, Conversion.ConvertStrToDouble(arrCurrency[0].Trim()), this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, configuration);
                    }
                }
               
            }

            return result;
        }
        private bool ExistsInArray(List<string> p_arrlstArray, string p_sItem)
        {
            return p_arrlstArray.Contains(p_sItem);
        }

        private string FetchClaimLobs(LocalCache objLocalCache)
        {
            int addBracket = 0;
            StringBuilder sql = new StringBuilder();
            UserLoginLimits objLimits;
            SysParms internalSettings = new SysParms(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings);
            objLimits = new UserLoginLimits(this.userLogin.UserId, this.userLogin.GroupId, this.DbConnection, this.userLogin.ClientId);
            using (DataSet objDs = this.GetCodeList(objLocalCache.GetTableId("LINE_OF_BUSINESS").ToString(), this.userLogin.objRiskmasterDatabase.ConnectionString))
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

                    GetClaimFilters(sql, arr, lineOfBussiness, ref addBracket);
                }
            }

            if (addBracket == 1)
            {
                sql.Append(")");
            }

            return sql.ToString();
        }

        private void GetClaimFilters(StringBuilder sql, string[,] arr, string lineOfBussiness, ref int addBracket)
        {
            StringBuilder typeFilter = new StringBuilder();
            StringBuilder typeFilter1 = new StringBuilder();
            StringBuilder typeFilter2 = new StringBuilder();
            for (int i = 0; i < Convert.ToInt32(arr.Length / 2); i++)
            {
                if (arr[i, 0] != "0" && arr[i, 1] != "0")
                {
                    if (i > 0 && typeFilter.Length > 0)
                    {
                        typeFilter.Append(" AND ");

                    }

                    typeFilter.Append("NOT(CLAIM.CLAIM_TYPE_CODE =" + arr[i, 0]
                            + " AND "
                            + "CLAIM.CLAIM_STATUS_CODE =" + arr[i, 1]
                            + ")");
                }
                else if (arr[i, 0] != "0" || arr[i, 1] != "0")
                {
                    this.SettypeFilter(ref typeFilter1, arr, i, ref typeFilter2);
                }

                this.Setsql(typeFilter, typeFilter1, typeFilter2, lineOfBussiness, ref addBracket, ref sql);

            }

        }

        private void SettypeFilter(ref StringBuilder typeFilter1, string[,] arr, int i, ref StringBuilder typeFilter2)
        {
            if (arr[i, 0] == "0")
            {
                if (i > 0 && typeFilter2.Length > 0)
                {
                    typeFilter2.Append(",");
                }

                typeFilter2.Append(arr[i, 1]);

                return;
            }

            if (i > 0 && typeFilter1.Length > 0)
            {
                typeFilter1.Append(",");
            }

            typeFilter1.Append(arr[i, 0]);

        }
        private void Setsql(StringBuilder typeFilter, StringBuilder typeFilter1, StringBuilder typeFilter2, string lineOfBussiness, ref int addBracket, ref StringBuilder sql)
        {
            StringBuilder claimLimitFilter = new StringBuilder();

            if (typeFilter.Length > 0)
            {
                claimLimitFilter.Append(typeFilter);
            }

            if (typeFilter1.Length > 0)
            {
                claimLimitFilter.Append(!string.IsNullOrEmpty(claimLimitFilter.ToString()) ? " AND " : " ");
                claimLimitFilter.Append("CLAIM.CLAIM_TYPE_CODE NOT IN (" + typeFilter1 + ")");
            }

            if (typeFilter2.Length > 0)
            {
                claimLimitFilter.Append(!string.IsNullOrEmpty(claimLimitFilter.ToString()) ? " AND " : " ");
                claimLimitFilter.Append("CLAIM.CLAIM_TYPE_CODE NOT IN (" + typeFilter2 + ")");
            }

            if (string.IsNullOrEmpty(sql.ToString()))
            {
                addBracket = 1;
                sql.Append(" ((CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness + " AND " + claimLimitFilter + ")");
            }
            else
            {
                sql.Append(" OR (CLAIM.LINE_OF_BUS_CODE= " + lineOfBussiness + " AND " + claimLimitFilter + ")");
            }
        }
    }
}
