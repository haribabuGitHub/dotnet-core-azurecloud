
namespace Search.API.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Text.RegularExpressions;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;
    using Search.API.Helpers;

    public enum SupplementalFieldTypes
    {
        SuppTypeText = 0,
        SuppTypeNumber = 1,
        SuppTypeCurrency = 2,
        SuppTypeDate = 3,
        SuppTypeTime = 4,
        SuppTypeMemo = 5,
        SuppTypeCode = 6,
        SuppTypePrimaryKey = 7,
        SuppTypeEntity = 8,
        SuppTypeState = 9,
        SuppTypeClaimLookup = 10,
        SuppTypeFreeText = 11,
        SuppTypeEventLookup = 12,
        SuppTypeVehicleLookup = 13,
        SuppTypeMultiCode = 14,
        SuppTypeMultiState = 15,
        SuppTypeMultiEntity = 16,
        SuppTypeGrid = 17,
        SuppTypePolicyTrackingLookup = 18,
        SuppTypePolicyManagementLookup = 19,
        SuppTypeSecondaryKey = 20,
        SuppTypeAttachedRecord = 21,
        SuppTypeUserLookup = 22,
        SuppTypeHyperlink = 23,
        SuppTypeHTML = 25,
        SuppHistoryGrid = 26,
        SuppTypeCheckBox = 31,
        SuppTypeMultiTextCode = 34,
        SuppTypeAttachmentIC = 35,
        SuppTypeMultiEntityIC = 36,
        SuppTypeProgressNoteIC = 40,
        SuppTypeAdminTrackingLookup = 41,
        SuppTypeEmail = 42
    }
    /// <summary>
    /// Class for creating result list of search.
    /// </summary>
    public class ResultList
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        /// <summary>
        /// The object user login
        /// </summary>
        private readonly UserLogin objUserLogin = null;

        /// <summary>
        /// The page count
        /// </summary>
        private readonly long pageCount = 0;

        /// <summary>
        /// The attached record
        /// </summary>
        private string attachedRecord = string.Empty;
        private string databaseType = string.Empty;
        private int caseSen = 0;

        /// <summary>
        /// The print search results
        /// </summary>
        private bool printSearchResults = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultList"/> class.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="configuration">The client ids.</param>
        /// <param name="connectionStrings">The connection strings.</param>
        public ResultList(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.objUserLogin = userLogin;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Searches the run.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <param name="isWFSearch">The restore.</param>
        /// <returns>Search Results</returns>
        public Results SearchRun(SearchRun objSearchRun, bool isPayAdvanceSearch, bool isWFSearch = false)
        {
            Results objSearchResultList = null;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (Convert.ToUInt64(objSearchRun.PageSize) < 1)
            {
               objSearchRun.PageSize = Convert.ToString(this.GetRecordsPerPage());
            }

            bool ret = this.DoSearch(string.Empty, objSearchRun, ref objSearchResultList, isPayAdvanceSearch, isWFSearch);

            if (ret && this.pageCount > 0)
            {
                objResultListHelper.GetResultPage(Convert.ToInt64(objSearchRun.RowStart), objSearchResultList);
            }

            return objSearchResultList;
        }

        /// <summary>
        /// Gets the records per page.
        /// </summary>
        /// <returns>Records per Page</returns>
        public int GetRecordsPerPage()
        {
            int returnValue = 0;
            StringBuilder sqlQuery = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            sqlQuery.AppendFormat("SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = {0}", "~sSearchUserLimit~");
            dictParams.Add("sSearchUserLimit", "SRCH_USER_LIMIT");
            using (DbReader objReader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sqlQuery.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        returnValue = Conversion.ConvertObjToInt(objReader.GetValue("STR_PARM_VALUE"), this.objUserLogin.ClientId);
                        if (returnValue < 10)
                        {
                            returnValue = 10;
                    }
                    }
                    else
                    {
                        returnValue = 10;
                    }
                }

            return returnValue;
        }

        /// <summary>
        /// Does the search.
        /// </summary>
        /// <param name="resultsPath">The results path.</param>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <param name="isWFSearch">isWFSearch.</param>
        /// <returns>Search Results.</returns>
        private bool DoSearch(string resultsPath, SearchRun objSearchRun, ref Results objSearchResultList, bool isPayAdvanceSearch,  bool isWFSearch = false)
        {
            int numDisplay = 0;
            int cnt = 0;
            int viewId = 0;
            string criteria = string.Empty;
            string searchQueryFields = string.Empty;       ////display fields piggy backed onto criteria query
            string searchJustFieldNames = string.Empty;
            string criteriaAddendum = string.Empty;
            List<string> arrlstQueryTables = null;
            List<string> arrlstDisplayTables = null;
            List<string> arrlstDisplayFields = null;
            ArrayList arrlstColumnHeaders = null;
            ArrayList arrlstFieldTypes = null;
            List<Tuple<string, string>> orderbylist = null;
            long results = 0;
            SearchResults objSearchResults = null;
            LocalCache objCache = null;
            SysSettings objSysSettings = null;
            List<string> arrlstTextSuppFields = null;
            string codeFieldRestrict = string.Empty;
            bool settingOn = true;
            SearchRender objGetSearchJSON = null;
            bool includeSecondaryCritria = false;
            int adminSearchCount = 0;
            bool multiValues = false;
            Field objField = null;
            try
            {
                SearchXml objSearch = new SearchXml(this.objUserLogin, this.configuration, this.connectionStrings);
                objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.objUserLogin);
                ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);
                arrlstDisplayTables = new List<string>();
                arrlstQueryTables = new List<string>();
                arrlstDisplayFields = new List<string>();
                arrlstTextSuppFields = new List<string>();
                objGetSearchJSON = new SearchRender();
                objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                viewId = objResultListHelper.SetViewID(objSearchRun);
                objSysSettings = new SysSettings(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                this.SetDatabasetype(objSysSettings);
                if (!string.IsNullOrEmpty(codeFieldRestrict))
                {
                    codeFieldRestrict = objResultListHelper.GetCodeFieldRestricted(objSearchRun);
                }

                objGetSearchJSON.ViewID = viewId;
                objGetSearchJSON.CatId = objSearchRun.CatId.ToString();
                objSearch.GetSearchJson(objGetSearchJSON, objSearchRun, isPayAdvanceSearch);
                switch (Convert.ToInt32(objGetSearchJSON.CatId))
                {
                    case ConstGlobals.CLAIM_SEARCH:
                        objResultListHelper.AddUnique(arrlstQueryTables, "CLAIM");
                        searchJustFieldNames = "CLAIM.EVENT_ID,CLAIM.LINE_OF_BUS_CODE,CLAIM.CLAIM_ID";
                        objResultListHelper.SetSearchQuertTable(objGetSearchJSON, arrlstQueryTables);

                        break;
                }

                criteriaAddendum = searchJustFieldNames;
                if (!Convert.ToBoolean(Convert.ToInt32(objSearchRun.LookUpId)))
                {
                    var searchproperties = objGetSearchJSON.SearchFields;
                    List<Field> lstfield = objSearchRun.SearchFields;
                    if (searchproperties != null)
                    {
                        objField = new Field();
                        objGetSearchJSON.SearchFields.ForEach(searchproperty =>
                        {
                            objField = searchproperty;
                            settingOn = objResultListHelper.CheckUtilSettings(objField, objSysSettings);
                            if (!settingOn)
                            {
                                return;
                            }

                            objResultListHelper.GetSearchfields(objField, lstfield);
                            objField.First = false;
                            this.SetCriteria(objSearchRun, objField, ref criteria, arrlstQueryTables, ref includeSecondaryCritria, criteriaAddendum, ref adminSearchCount);
                        });
                        this.SetQuickLookupCriteria(ref criteria, objSearchRun, objField, arrlstQueryTables);
                    }
                }

                var displayproperties = objGetSearchJSON.DisplayFields;
                numDisplay = displayproperties.Count;
                arrlstColumnHeaders = new ArrayList(numDisplay);
                arrlstFieldTypes = new ArrayList(numDisplay);
                cnt = 0;
                objField = new Field();

                objGetSearchJSON.SearchFields.ForEach(displayproperty =>
                {
                    objField = displayproperty;
                    cnt += 1;
                    settingOn = objResultListHelper.CheckUtilSettings(objField, objSysSettings);
                    if (!settingOn)
                    {
                        return;
                    }
                    searchJustFieldNames = objResultListHelper.SetsearchJustFieldNames(searchJustFieldNames, objField, arrlstTextSuppFields, cnt, ref multiValues);
                    arrlstColumnHeaders.Add(objField.Text);
                    objResultListHelper.SetArrlstFieldTypes(arrlstFieldTypes, objField);
                    searchQueryFields = this.SetSearchQueryAndDisplayField(arrlstQueryTables, searchQueryFields, objField, cnt, arrlstDisplayTables, arrlstDisplayFields, multiValues);
                    orderbylist = objResultListHelper.SetOrderByList(objField, objSearchRun, cnt, arrlstFieldTypes);
                });

                objSearchRun.SearchQueryFields = searchQueryFields;
                objSearchRun.SearchJustFieldNames = searchJustFieldNames;
                objSearchRun.Criteria = criteria;

                string completeData = string.Empty;
                completeData = this.CallSearches(isWFSearch, orderbylist, objSearchRun, arrlstTextSuppFields, arrlstQueryTables, arrlstDisplayTables);
                results = objSearchResults.GenJsonResults(resultsPath, objSearchRun, ref objSearchResultList, arrlstFieldTypes, arrlstColumnHeaders, completeData);
                return results != 0;
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.SearchError", this.objUserLogin.ClientId), this.objUserLogin.objUser.NlsCode.ToString(), this.configuration), p_objException);
            }
            finally
            {
                if (objCache != null)
                {
                    objCache.Dispose();
                }

                objSearchResults = null;
                arrlstQueryTables = null;
                arrlstDisplayTables = null;
                arrlstDisplayFields = null;
                arrlstColumnHeaders = null;
                arrlstFieldTypes = null;
                objSysSettings = null;
                arrlstTextSuppFields = null;
            }
        }

        private void SetDatabasetype(SysSettings objSysSettings)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(this.objUserLogin.objRiskmasterDatabase.ConnectionString))
            {
                objConn.Open();
                this.databaseType = objConn.DatabaseType.ToString();
            }
            this.caseSen = objSysSettings.OracleCaseIns;
            this.caseSen = ((this.databaseType == Constants.DB_ORACLE) && (this.caseSen == 1 || this.caseSen == -1)) ? 1 : 0;
        }

        private string CallSearches(bool isWFSearch, List<Tuple<string, string>> orderbylist, SearchRun objSearchRun, List<string> arrlstTextSuppFields, List<string> arrlstQueryTables, List<string> arrlstDisplayTables)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin,this.configuration,this.connectionStrings);

            SearchResults objSearchResults = null;
            string completeData = string.Empty;

            using (DbConnection dbConnection = DbFactory.GetDbConnection(this.objUserLogin.objRiskmasterDatabase.ConnectionString))
            {
                dbConnection.Open();
                objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.objUserLogin)
                {
                    DbConnection = dbConnection,
                    TotalRecords = Convert.ToInt64(objSearchRun.TotalRecords),
                    PrintSearch = this.printSearchResults
                };
                switch (objSearchRun.CatId)
                {
                    case ConstGlobals.CLAIM_SEARCH: //// Claim search
                        if (isWFSearch)
                        {
                            this.printSearchResults = true;
                            objSearchResults.PrintSearch = true;
                        }
                        if (objResultListHelper.EvaluateDistinct(objSearchRun.SearchJustFieldNames, arrlstTextSuppFields) == " DISTINCT ")
                        {
                            objSearchRun.SearchJustFieldNames = " DISTINCT " + objSearchRun.SearchJustFieldNames;
                        }

                        objSearchResults.DoClaimSearch(orderbylist, arrlstQueryTables, arrlstDisplayTables, ref completeData, objSearchRun);  ////Mits 18356
                        break;
                }
            }
            return completeData;
        }

        private void SetQuickLookupCriteria(ref string criteria, SearchRun objSearchRun, Field objField, List<string> arrlstQueryTables)
        {
            string searchValue;
            string searchOperator = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (!string.Equals(objSearchRun.QuickLookupValue, null))
            {
                objField.Name = "LAST_NAME";
                string x = "'";
                string y = objSearchRun.QuickLookupValue;
                object[] array = new string[3];
                array[0] = x;
                array[1] = y;
                array[2] = x;
                searchValue = string.Concat(array);
                objField.Table = "ENTITY";

                if (objSearchRun.CatId == ConstGlobals.CLIENTPROGRAM_SEARCH
                    && string.Equals(objSearchRun.FormName.ToLower(), "clientprog"))
                {
                    objField.Name = "CLIENT_PROG_NUMBER";
                    objField.Table = "CLIENT_PROGRAM";
                }
                if (objSearchRun.CatId == ConstGlobals.BANKACCOUNT_SEARCH
                    && string.Equals(objSearchRun.FormName.ToLower(), "bankaccount"))
                {
                    objField.Name = "ACCOUNT_NAME";
                    objField.Table = "ACCOUNT";
                }

                if (searchValue.IndexOf("*", 0) > -1)
                {
                    searchOperator = "LIKE";
                    searchValue = searchValue.Replace("*", "%");
                }
                if (this.caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.ToUpper();
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteria(SearchRun objSearchRun, Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria, string criteriaAddendum, ref int adminSearchCount)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.Id != null)
            {
                switch (objField.Type)
                {
                    case GlobalConstants.TEXT: ////field type "Text"
                        this.GetCriteriaOnTextType(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.SSN: ////field type "SSN"
                        string searchValue = objField.SearchInputValue ?? objField.Operation;
                        string searchOperator = objField.Operation;
                        this.GetCriteriaOnSSnType(objField, ref criteria, arrlstQueryTables, searchValue, searchOperator);
                        break;
                    case GlobalConstants.NUMERIC: ////field type "Currency" and "Numeric"
                        this.GetCriteriaOnNumericType(objField, ref criteria, arrlstQueryTables);

                        break;
                    case GlobalConstants.CURRENCY:
                        this.GetCaseOnCurrencyType(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.CODE_LOOKUP:
                        this.GetCriteriaOnLookUpType(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.ORGH_LOOKUP: ////field type "orgh"
                        this.GetCaseOnOrgLookUpType(objField, ref criteria, arrlstQueryTables, objSearchRun, ref adminSearchCount);
                        break;

                    case GlobalConstants.CHECK_BOX:
                        this.GetCriteriaOnCheckboxType(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.DATE: ////field type "date"
                        this.GetCaseCriteriaOnDate(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.TIME: ////field type "time"
                        this.GetCriteriaOntime(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.TABLE_LIST: ////field type "tablelist"
                        this.GetCaseTABLELIST(objField, ref criteria, arrlstQueryTables, objSearchRun);
                        break;
                    case GlobalConstants.TEXTML:
                    case GlobalConstants.FREECODE:
                        this.GetCriteriaOnTextMLOrFreeCode(objField, ref criteria, arrlstQueryTables);
                        break;
                    case GlobalConstants.CODE_MULTILOOKUP:
                        this.GetCriteriaOnMultiCodeType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ENTITY_LIST:
                        objResultListHelper.SuppleFieldCheck(objField);
                        this.GetCriteriaOnEntityListType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ATTACHEDRECORD: ////field type "attachedrecord"
                        this.GetCriteriaATTACHEDRECORD(objField, ref criteria, arrlstQueryTables, ref includeSecondaryCritria);
                        break;
                    ////Handle the User lookup foe Query Tables
                    case GlobalConstants.USER_LOOKUP:
                    case GlobalConstants.USER_MULTILOOKUP:
                        this.GetCriteriaOnUserMultiLookUpType(objField, ref criteria, arrlstQueryTables, criteriaAddendum);
                        break;
                    case GlobalConstants.ENTITY:
                        this.GetCriteriaOnEntityType(objField, ref criteria, arrlstQueryTables, objSearchRun, ref adminSearchCount);
                        break;
                }
            }

        }

        private void GetCaseCriteriaOnDate(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchOperator;
            string searchValue = string.Empty;
            string searchValueEnd = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            searchOperator = !string.IsNullOrEmpty(objField.Operation) ? objField.Operation.ToUpper() : objField.Operation;
            if (objField.StartDate != null)
            {
                searchValue = objField.StartDate.Trim();
            }

            if (objField.EndDate != null)
            {
                searchValueEnd = objField.EndDate.Trim();
            }

            if (searchValue != string.Empty && objResultListHelper.IsDate(searchValue, Conversion.GetDateFormatForLanguageCode(this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configuration, this.connectionStrings)))
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }
                if (searchOperator != "BETWEEN")
                {
                    objResultListHelper.GetCriteriaOnOperater(objField, ref criteria, searchOperator, searchValue, this.caseSen);
                }
                else
                {
                    objResultListHelper.GetCriteriaOnOperaterBetween(objField, ref criteria,  searchValueEnd, searchValue, this.caseSen);
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }

        }

        private void GetCriteriaOnMultiCodeType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string alias;
            string searchTmp;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            objResultListHelper.SuppleFieldCheck(objField);
            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (objField.IsSupp)
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = objResultListHelper.SetSearchOperator(searchOperator);
                    alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    searchTmp = "(" + searchValue + ")";
                    criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " " + searchTmp + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                    ////Add table to table list (if not already there)
                    objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
                }
            }
            else
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = objResultListHelper.SetSearchOperator(searchOperator);
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    searchTmp = "(" + searchValue + ")";
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchTmp;
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private void GetCriteriaATTACHEDRECORD(Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string secondaryValue;
            string secondaryField = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null)
            {
                searchValue = objField.SearchInputValue;
            }

            searchOperator = objField.Operation;
            if (!string.IsNullOrEmpty(searchOperator))
            {
                secondaryValue = this.SetFieldName(objField, searchOperator, ref includeSecondaryCritria, arrlstQueryTables, ref secondaryField);
                this.attachedRecord = objField.Name;
                if (includeSecondaryCritria)
                {
                    this.attachedRecord = objField.Name + ",|~@^ " + secondaryField;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                if (searchValue != string.Empty || (includeSecondaryCritria && secondaryValue != string.Empty))
                {
                    if (searchValue.Contains("'"))
                    {
                        searchValue = searchValue.Replace("'", string.Empty);
                    }

                    if (secondaryValue.Contains("'"))
                    {
                        secondaryValue = searchValue.Replace("'", string.Empty);
                    }

                    searchOperator = "LIKE";
                    objResultListHelper.GetCriteriaOnsearchValue(searchValue, ref criteria, searchOperator, objField, this.caseSen);
                    objResultListHelper.GetCriteriaOnsecondaryValue(secondaryValue, ref criteria, secondaryField, searchOperator, objField, includeSecondaryCritria, this.caseSen);
               }
            }
        }

        private string SetFieldName(Field objField, string searchOperator, ref bool includeSecondaryCritria, List<string> arrlstQueryTables, ref string secondaryField)
        {
            string secondaryValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            switch (searchOperator.ToLower())
            {
                case "claim":
                    objField.Name = "CLAIM_NUMBER";
                    break;
                case "entity":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                    includeSecondaryCritria = true;
                    break;
                case "claimant":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "CLAIMANT");
                    includeSecondaryCritria = true;
                    break;
                case "event":
                    objField.Name = "EVENT_NUMBER";
                    break;
                case "funds":
                    objField.Name = "CTL_NUMBER";
                    break;
                case "pi":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    objResultListHelper.AddUnique(arrlstQueryTables, "PERSON_INVOLVED");
                    includeSecondaryCritria = true;
                    break;
                case "policy":
                    objField.Name = "POLICY_NUMBER";
                    break;
                case "policyenh":
                    objField.Name = "POLICY_NAME";
                    break;
            }
            return secondaryValue;

        }

        private void GetCriteriaOnEntityListType(Field objField, ref string criteria,  List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string alias;
            string searchTmp;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (Conversion.ConvertStrToDouble(searchValue) != 0)
            {
                if (searchOperator == "=")
                {
                    searchOperator = "IN";
                }
                else if (searchOperator == "<>")
                {
                    searchOperator = "NOT IN";
                }

                alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                searchTmp = "(" + searchValue + ")";
                criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " " + searchTmp + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                ////Add table to table list (if not already there)
                objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
        }

        private void GetCaseTABLELIST(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string searchEntityTableId;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (searchValue == string.Empty || searchValue == "=")
            {
                searchEntityTableId = objSearchRun.TableId;
                if (searchEntityTableId == null)
                {
                    searchEntityTableId = string.Empty;
                }

                if (searchEntityTableId != string.Empty)
                {
                   searchValue = objResultListHelper.SetSearchValue(ref searchOperator, objField, searchEntityTableId);
                }
                else
                {
                    if (objSearchRun.TableRestrict != null)
                    {
                        searchEntityTableId = objSearchRun.TableRestrict;
                    }

                    if (searchEntityTableId == "PHYSICIANS,MEDICAL_STAFF,EMPLOYEES")
                    {
                        StringBuilder values = new StringBuilder();
                        string opt = string.Empty;
                        objResultListHelper.SetValues(objField, ref values, ref opt, ref criteria);
                    }
                }
            }

            objResultListHelper.SetCriteriaTABLELIST(objSearchRun, ref criteria, searchValue, searchOperator, objField, arrlstQueryTables);
        }

        private void GetCriteriaOnTextMLOrFreeCode(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValue = string.Empty;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null)
            {
                searchValue = objField.SearchInputValue.Replace("|^|", Environment.NewLine);
            }

            searchOperator = objField.Operation;
            if (searchValue != string.Empty && searchValue != searchOperator)
            {
                searchValue = this.SQLTextArg(searchValue);
                searchOperator = "LIKE";
                if (searchValue.IndexOf("*", 0) > -1)
                {
                    searchValue = searchValue.Replace("*", "%");
                }

                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (objField.SubTable != null)
                {
                    objField.Table += objField.SubTable;
                }

                if (this.caseSen == 1)
                {
                    criteria = criteria + "(UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.Insert(searchValue.Length - 1, "%").ToUpper() + " OR " + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.Insert(searchValue.Length - 1, "\r\n").ToUpper() + ")";
                }
                else
                {

                    criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue.Insert(searchValue.Length - 1, "%") + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue.Insert(searchValue.Length - 1, "\r\n") + ")";

                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOntime(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchOperator;
            string searchValue = string.Empty;
            searchOperator = objField.Operation.ToUpper();
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.StartTime != null)
            {
                searchValue = objField.StartTime.Trim();
            }

            if (searchValue != string.Empty)
            {
                // if (Utilities.IsDate(searchValue))
                if (objResultListHelper.IsDate(searchValue, Conversion.GetDateFormatForLanguageCode(this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configuration, this.connectionStrings)))
                {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    if (searchOperator != "BETWEEN")
                    {
                        criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " '" + Conversion.GetTime(searchValue) + "'" : criteria + objField.Table + "." + objField.Name + " " + searchOperator + " '" + Conversion.GetTime(searchValue) + "'";
                    }
                    else
                    {
                        objResultListHelper.CriteriaonsearchValueTime(searchValue, ref criteria, objField, this.caseSen);
                    }
                }

                ////Add table to table list (if not already there)
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnCheckboxType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchOperator;
            string searchValue = string.Empty; 
            long searchPolicyRestrict = 0;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.SearchInputValue != null && objField.SearchInputValue.ToLower() == "true")
            {
                searchValue = "-1";
            }

            searchOperator = objField.Operation;
            if ((objSearchRun.CatId != ConstGlobals.POLICY_SEARCH) || (searchPolicyRestrict == 0) || (objField.Name != "PRIMARY_POLICY_FLG") && (searchValue != string.Empty && searchValue != searchOperator))
            {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    criteria = criteria + objField.Table + "." + objField.Name;
                    if (Conversion.ConvertStrToDouble(searchValue) != 0)
                    {
                        if (searchOperator == "=")
                        {
                            criteria += " <> 0";
                        }
                        else
                        {
                            criteria += " = 0";
                        }
                    }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
        }

        private string SetSearchQueryAndDisplayField(List<string> arrlstQueryTables, string searchQueryFields, Field objField, int cnt, List<string> arrlstDisplayTables, List<string> arrlstDisplayFields, bool multiValues)
        {
            string[] searchFieldNames;
            string searchFieldHolder;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            searchFieldHolder = (!multiValues) ? objField.Table : "SUPP_MULTI_VALUE " + objField.Table;

            if (arrlstQueryTables.Contains(searchFieldHolder))
            {
                if (searchFieldHolder.CompareTo("ATTACH_RECORDTABLE") == 0)
                {
                    objField.Name = this.attachedRecord;
                }

                if (searchQueryFields != string.Empty)
                {
                    searchQueryFields += ",";
                }

                searchFieldNames = objField.Name.Split(new string[] { ",|~@^ " }, StringSplitOptions.None);
                searchQueryFields = (searchFieldNames.Length == 1) ? searchQueryFields + objField.Table + "." + objField.Name + "  FLD" + cnt.ToString().Trim() : string.Format("{0}{1}.{2} + CASE WHEN {1}.{3} IS NULL THEN '' ELSE ', ' + {1}.{3}  END  FLD{4}", searchQueryFields, objField.Table, searchFieldNames[0], searchFieldNames[1], cnt.ToString());
                if (this.databaseType == Constants.DB_ORACLE)
                {
                    searchQueryFields = searchQueryFields.Replace("+", "||");
                }
            }
            else
            {
                objResultListHelper.SetSearchArrayDisplayField(arrlstDisplayFields, objField, arrlstDisplayTables, cnt, multiValues);
            }

            return searchQueryFields;
        }

        private void GetCaseOnOrgLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun, ref int adminSearchCount)
        {
            string searchOperator;
            string searchValue = string.Empty;
            int orgTableId = 0;

            LocalCache objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

            if (objField.CodeId != null)
            {
                searchValue = objField.CodeId;
            }

            searchOperator = objField.Operation;
            if (objSearchRun.CatId == ConstGlobals.AT_SEARCH)
            {
                this.SetCriteriaForCatAT_SEARCH(searchValue, searchOperator, ref criteria, objField, arrlstQueryTables, ref adminSearchCount);

            }
            else
            {
                if (!string.IsNullOrEmpty(searchValue))
                {
                    orgTableId = objCache.GetOrgTableId(Convert.ToInt32(searchValue));
                }

                this.GetcriteriaOrgLookUpType(ref criteria, searchValue, searchOperator,  objField, arrlstQueryTables, orgTableId);
            }
        }

        private void GetcriteriaOrgLookUpType(ref string criteria, string searchValue, string searchOperator, Field objField, List<string> arrlstQueryTables, int orgTableId)
        {
            string orgChilren;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (!objField.IsSupp)
                {
                    if (objField.Name == "INSURED_EID")
                    {
                        criteria = criteria + objField.Table + "." + objField.Name + searchOperator + searchValue;
                    }
                    else
                    {
                        orgChilren = objResultListHelper.GetOrgHierarchyChilden(searchValue, orgTableId);
                        criteria = criteria + objField.Table + "." + objField.Name + " IN (" + orgChilren + ")";
                    }
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + searchOperator + searchValue;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteriaForCatAT_SEARCH(string searchValue, string searchOperator, ref string criteria, Field objField, List<string> arrlstQueryTables, ref int adminSearchCount)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                adminSearchCount += 1;
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                criteria = criteria + "." + objField.Name + searchOperator + searchValue;
                criteria = criteria + " AND" + " ENTITY" + adminSearchCount + ".ENTITY_ID " + searchOperator + "." + objField.Name;
                objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnTextType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchTempValue = string.Empty;
            string searchOperator;
            string searchValue = objField.SearchInputValue ?? objField.Operation;
            if (!string.IsNullOrEmpty(searchValue))
            {
                searchTempValue = searchValue;
                searchTempValue = searchTempValue.Replace("'", string.Empty);
                searchTempValue = searchTempValue.Replace("/[^0-9]/g", string.Empty);
                searchTempValue = Regex.Replace(searchTempValue, "[a-zA-Z(^+)|:(+$%)-. \f\n\r\t]", string.Empty);
            }

            searchOperator = objField.Operation;
            if ((searchValue != string.Empty) && (searchOperator != string.Empty) && (searchValue != searchOperator))
            {
                this.GetSearchValueOnTextType(ref criteria, objField, searchValue, searchOperator, objSearchRun, searchTempValue, arrlstQueryTables);

            }
        }

        private void GetSearchValueOnTextType(ref string criteria, Field objField, string searchValue, string searchOperator, SearchRun objSearchRun, string searchTempValue, List<string> arrlstQueryTables)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (!objField.IsSupp && Convert.ToBoolean(Convert.ToInt16(objSearchRun.SoundEx)) && (objField.Name == "LAST_NAME" || objField.Name == "LAST_NAME_CI") && objField.Table != "FUNDS")
            {
                ////Process last name soundex lookup
                bool wildCard = false;
                if (!string.IsNullOrEmpty(searchValue) && searchValue.Substring(searchValue.Length - 1, 1) == "*")
                {
                    wildCard = true;
                }

                if (!string.IsNullOrEmpty(searchValue))
                {
                    searchValue = searchValue.Replace("*", string.Empty);
                }

                searchValue = Utilities.FindSoundexValue(searchValue);
                if (wildCard)
                {
                    searchValue = searchValue.Replace("0", string.Empty);
                    searchValue += "%";
                    searchOperator = "LIKE";
                }

                searchValue = this.SQLTextArg(searchValue);
                objField.Name = "LAST_NAME_SOUNDEX";
            }
            else
            {
                this.SetSearchValueTextType(ref searchValue, ref searchOperator, ref criteria, objField, searchTempValue);
            }

            this.CriteriaTextType(ref criteria, objField, searchValue, searchOperator);
            ////Add table to table list (if not already there)
            objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
        }

        private void CriteriaTextType(ref string criteria, Field objField, string searchValue, string searchOperator)
        {

            if (criteria != string.Empty && !criteria.ToString().EndsWith("OR"))
            {
                criteria += " AND ";
            }

            ////for oracle case sens.
            if (this.caseSen == 1)
            {

                criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.ToUpper();

            }
            else
            {
                criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue;
            }
        }

        private void SetSearchValueTextType(ref string searchValue, ref string searchOperator, ref string criteria, Field objField, string searchTempValue)
        {
            searchValue = this.SQLTextArg(searchValue);
            if (objField.Name.Substring(objField.Name.Length - 3, 3) == "_CI")
            {
                searchValue = searchValue.ToUpper();
            }
            if (searchValue.IndexOf("*", 0) > -1 && searchOperator != "<>" && searchOperator != "=")
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }
                criteria = criteria + objField.Table + "." + objField.Name + " like " + searchValue.Replace("*", "%") + " OR ";
                searchValue = searchValue.Replace("*", string.Empty);
            }
            if (searchValue.IndexOf("*", 0) > -1 && searchOperator == "<>")
            {
                searchOperator = "NOT LIKE";
                searchValue = searchValue.Replace("*", "%");
            }

            if (searchValue.IndexOf("*", 0) > -1)
            {
                searchOperator = "LIKE";
                searchValue = searchValue.Replace("*", "%");
            }
            else if (objField.Name.IndexOf("TAX_ID", 0) > -1)
            {
                this.SetSearchValueofFieldTaxID(ref searchOperator, ref searchValue);
            }
            else if (((objField.Name.IndexOf("PHONE1", 0) > -1) || (objField.Name.IndexOf("PHONE2", 0) > -1) || (objField.Name.IndexOf("FAX_NUMBER", 0) > -1) || (string.Compare(objField.Name, "phone_no", true) == 0)) && (searchTempValue.Length >= 10))
            {
                this.SetsearchValueOfFields(ref searchValue, ref searchOperator, searchTempValue);
            }
        }

        private void SetsearchValueOfFields(ref string searchValue, ref string searchOperator, string searchTempValue)
        {
            searchValue = searchValue.Replace("'", string.Empty);
            bool bEx = false;
            if ((searchValue.IndexOf("ext", 0) > 1) || (searchValue.IndexOf("Ext", 0) > 1) || (searchValue.IndexOf("EXT", 0) > 1))
            {
                bEx = true;
            }

            searchValue = searchTempValue;
            string ext = searchValue.Substring(10);

            ext = ((ext != string.Empty) || bEx) ? " Ext:" + ext : string.Empty;
            if (searchOperator == "=" || searchOperator == "<>")
            {
                this.SetSearchValueOnOperator(ref searchOperator, ref searchValue, ext);
            }
            else
            {
                searchValue = this.SQLTextArg("(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + ext);
            }
        }

        private void SetSearchValueofFieldTaxID(ref string searchOperator, ref string searchValue)
        {
            if (searchOperator == "=")
            {
                searchOperator = "IN";
            }
            else if (searchOperator == "<>")
            {
                searchOperator = "NOT IN";
            }

            if (searchValue.IndexOf("-", 0) > -1)
            {
                searchValue = searchValue.Replace("'", string.Empty);
                searchValue = "(" + this.SQLTextArg(searchValue) + "," + this.SQLTextArg(searchValue.Replace("-", string.Empty)) + ")";
            }
            else
            {
                searchValue = searchValue.Replace("'", string.Empty);
                if (searchValue.StartsWith("0") && searchValue.Length >= 5)
                {
                    searchValue = "(" + this.SQLTextArg(searchValue.Substring(0, 2) + "-" + searchValue.Substring(2)) + "," + this.SQLTextArg(searchValue.Substring(0, 3) + "-" + searchValue.Substring(3, 2) + "-" + searchValue.Substring(5)) + "," + this.SQLTextArg(searchValue) + ")";
                }
                else
                {
                    searchValue = "(" + this.SQLTextArg(string.Format("{0:###-##-####}", Conversion.ConvertStrToDouble(searchValue))) + "," + this.SQLTextArg(string.Format("{0:##-#######}", Conversion.ConvertStrToDouble(searchValue))) + "," + this.SQLTextArg(searchValue) + ")";
                }
            }
        }

        private void SetSearchValueOnOperator(ref string searchOperator, ref string searchValue, string ext)
        {
            switch (searchOperator)
            {
                case "=":
                    if (searchValue.Length > 10)
                    {
                        searchOperator = "IN";
                        searchValue = "(" + this.SQLTextArg("(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + ext) + "," + this.SQLTextArg("(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + " " + ext) + ")";
                    }
                    else
                    {
                        searchOperator = "LIKE";
                        searchValue = this.SQLTextArg("%(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + "%");
                    }

                    break;
                case "<>":
                    if (searchValue.Length > 10)
                    {
                        searchOperator = "NOT IN";
                        searchValue = "(" + this.SQLTextArg("(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + ext) + "," + this.SQLTextArg("(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + " " + ext) + ")";
                    }
                    else
                    {
                        searchOperator = "NOT LIKE";
                        searchValue = this.SQLTextArg("%(" + searchValue.Substring(0, 3) + ")" + " " + searchValue.Substring(3, 3) + "-" + searchValue.Substring(6, 4) + "%");
                    }

                    break;
            }

        }

        private void GetCriteriaOnSSnType(Field objField, ref string criteria, List<string> arrlstQueryTables, string searchValue, string searchOperator)
        {
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (searchValue != string.Empty && searchValue != searchOperator)
            { 
                this.SetSearchValueONSSnType(ref searchValue, ref searchOperator);

                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (string.Equals(searchOperator, "LIKE"))
                {
                    searchValue = this.SQLTextArg(searchValue);
                    criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue.Replace("-", string.Empty) + ") ";
                }
                else
                {
                    string isTmpValue = searchValue.Replace("-", string.Empty).Replace("'", string.Empty);
                    if (isTmpValue.Length == 9)
                    {
                        string value1 = this.SQLTextArg(isTmpValue.Substring(0, 3) + "-" + isTmpValue.Substring(3, 2) + "-" + isTmpValue.Substring(5));
                        string value2 = this.SQLTextArg(isTmpValue.Substring(0, 2) + "-" + isTmpValue.Substring(2));
                        string value3 = this.SQLTextArg(isTmpValue.Substring(0, 3) + "-" + isTmpValue.Substring(3, 3) + "-" + isTmpValue.Substring(6));

                        criteria = criteria + "(" + objField.Table + "." + objField.Name + " IN (" + value1 + ", " + value2 + ", " + value3 + ", " + this.SQLTextArg(isTmpValue) + ") ) ";
                    }
                    else
                    {
                        searchValue = this.SQLTextArg(searchValue);
                        criteria = criteria + "(" + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue + " OR " + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue.Replace("-", string.Empty) + ") ";
                    }
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);

            }
        }

        private void SetSearchValueONSSnType(ref string searchValue, ref string searchOperator)
        {
            if (searchValue.IndexOf("*", 0) > -1 && searchOperator != "<>" && searchOperator != "=")
            {
                searchValue = searchValue.Replace("*", string.Empty);
            }
            if (searchValue.IndexOf("*", 0) > -1 && searchOperator == "<>")
            {
                searchOperator = "NOT LIKE";
                searchValue = searchValue.Replace("*", "%");
            }
            if (searchValue.IndexOf("*", 0) > -1)
            {
                searchOperator = "LIKE";
                searchValue = searchValue.Replace("*", "%");
            }
        }

        private void GetCriteriaOnNumericType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
          string searchValue = (objField.SearchInputValue != null) ? objField.SearchInputValue.Replace(",", string.Empty).Trim().Replace("$", string.Empty) : objField.Operation;
          string searchOperator = objField.Operation;
          ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (searchValue != string.Empty && searchValue != searchOperator)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                searchValue = string.Format("{0:G}", searchValue);
                ////for oracle case sense.
                if (this.caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.ToUpper();
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue;
                }

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCaseOnCurrencyType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValueEnd = string.Empty;
            string searchValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);


            string searchOperator = (!string.IsNullOrEmpty(objField.Operation)) ? objField.Operation.ToUpper() : objField.Operation;
            if (objField.StartCurrency != null)
            {
                searchValue = objField.StartCurrency.Trim().Replace("$", string.Empty);
                searchValue = searchValue.Replace(",", string.Empty);
            }

            if (objField.EndCurrency != null)
            {
                searchValueEnd = objField.EndCurrency.Trim().Replace("$", string.Empty);
                searchValueEnd = searchValueEnd.Replace(",", string.Empty);
            }

            if (searchValue != string.Empty)
            {

                this.SetCriteriaCurrencyType(objField, ref criteria, searchOperator, searchValue, searchValueEnd);

                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void SetCriteriaCurrencyType(Field objField, ref string criteria, string searchOperator, string searchValue, string searchValueEnd)
        {
            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }

            searchValue = string.Format("{0:G}", searchValue);
            searchValueEnd = string.Format("{0:G}", searchValueEnd);
            if (searchOperator != "BETWEEN")
            {
                if (this.caseSen == 1)
                {
                    criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " " + searchValue.ToUpper() + string.Empty;
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchValue.ToUpper() + string.Empty;
                }
            }
            else
            {
                if (searchValueEnd != string.Empty)
                { 
                    criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN " + searchValue.ToUpper() + " AND " + searchValueEnd.ToUpper() + string.Empty : criteria + objField.Table + "." + objField.Name + " BETWEEN " + searchValue.ToUpper() + " AND " + searchValueEnd.ToUpper() + string.Empty;
                }
                else
                {
                    criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= " + searchValue.ToUpper() + string.Empty : criteria + objField.Table + "." + objField.Name + " >= " + searchValue.ToUpper() + string.Empty;
                }
            }
        }

        private void GetCriteriaOnLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValue = string.Empty;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeId != null)
            {
                searchValue = objField.CodeId;
            }

            searchOperator = objField.Operation;
            string temp = string.Empty;

            objField.SearchInputValue = objField.SearchInputValue == null ? string.Empty : objField.SearchInputValue;
            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                if (objField.Table == "WPA_DIARY_ENTRY" && (objField.Name == "NON_ROUTE_FLAG" || objField.Name == "NON_ROLL_FLAG"))
                {
                    if (objField.SearchInputValue.Contains("Yes"))
                    {
                        temp = "-1";
                    }
                    else if (objField.SearchInputValue.Contains("No"))
                    {
                        temp = "0";
                    }
                }
                else
                {
                    temp = searchValue;
                }

                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + Convert.ToInt32(temp);
                objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private void GetCriteriaOnEntityType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun, ref int adminSearchCount)
        {
            string searchValue = string.Empty;
            string searchOperator;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeId != null)
            {
                searchValue = objField.CodeId;
            }

            searchOperator = objField.Operation;
            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                if (objSearchRun.CatId == ConstGlobals.AT_SEARCH)
                {
                    adminSearchCount++;
                    if (!string.IsNullOrWhiteSpace(criteria))
                    {
                        criteria = string.Format("{0} AND ", criteria);
                    }

                    criteria = string.Format("{0}{1}{2} {3} ", criteria, objField.Name, searchOperator, searchValue);
                    criteria = string.Format("{0} AND ENTITY{1}.ENTITY_ID = {2}", criteria, adminSearchCount, objField.Name);
                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY");
                    objResultListHelper.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(criteria))
                    {
                        criteria = string.Format("{0} AND ", criteria);
                    }

                    criteria = string.Format("{0}{1}.{2} {3} {4}", criteria, objField.Table, objField.Name, searchOperator, searchValue);
                    objResultListHelper.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private void GetCriteriaOnUserMultiLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string alias;
            string searchTmp;
            string searchValue = string.Empty;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

           string searchOperator = objField.Operation;
            if (Conversion.ConvertStrToDouble(searchValue) != 0)
            {
                if (searchOperator == "=")
                {
                    searchOperator = "IN";
                }
                else if (searchOperator == "<>")
                {
                    searchOperator = "NOT IN";
                }

                alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                searchTmp = "(" + searchValue + ")";
                criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " " + searchTmp + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                ////Add table to table list (if not already there)
                objResultListHelper.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
        }
    
        /// <summary>
        /// SQLs the text argument.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>Normalized SQL</returns>
        private string SQLTextArg(string arg)
        {
            string searchTmp;
            bool bIsMultiLangEnable;
            ResultListHelper objResultListHelper = new ResultListHelper(this.objUserLogin, this.configuration, this.connectionStrings);

            if (arg == string.Empty)
            {
                searchTmp = "null";
            }
            else
            {
                bIsMultiLangEnable = objResultListHelper.GetMultiLanguageSetting();
                if (bIsMultiLangEnable)
                {
                    searchTmp = "N'" + arg.Replace("'", "''") + "'";
                }
                else
                {
                    searchTmp = "'" + arg.Replace("'", "''") + "'";
                }
            }

            return searchTmp;
        }

    }
}