// <copyright company="CSC" file="ResultList.cs">
// Copyright © 2016, CSC
// [Copyright]
// </copyright>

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
    using Search.API.Models;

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
        #region Private Variables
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

        #endregion

        #region Constructor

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

        #endregion



        /// <summary>
        /// Searches the run.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <param name="isWFSearch">The restore.</param>
        /// <returns>Search Results</returns>
        public Results SearchRun (SearchRun objSearchRun, bool isPayAdvanceSearch, bool isWFSearch = false)
        {
            bool ret;
            Results objSearchResultList = null;
            if (Convert.ToUInt64(objSearchRun.PageSize) < 1)
            {
               objSearchRun.PageSize = Convert.ToString(this.GetRecordsPerPage());
            }

            ret = this.DoSearch(string.Empty, objSearchRun, ref objSearchResultList, isPayAdvanceSearch, isWFSearch);

            if (ret && this.pageCount > 0)
            {
                this.GetResultPage(Convert.ToInt64(objSearchRun.RowStart), objSearchResultList);
            }

            return objSearchResultList;
        }

        /// <summary>
        /// Gets the records per page.
        /// </summary>
        /// <returns>Records per Page</returns>
        public int GetRecordsPerPage()
        {
            StringBuilder sqlQuery;
            int returnValue = 0;
            Dictionary<string, object> dictParams;

                sqlQuery = new StringBuilder();
                dictParams = new Dictionary<string, object>();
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


        #region Get Result Page

        /// <summary>
        /// Gets the result page.
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchResultPath">The search result path.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        private void GetResultPage(long start, Results objSearchResultList)
        {
            long totalRecords;
            long totalPages;
            long pageSize;
            long rowStart;
            long rowEnd;
            try
            {
                totalRecords = Convert.ToInt32(objSearchResultList.AdditionalParams.TotalCount);
                totalPages = Convert.ToInt32(objSearchResultList.AdditionalParams.TotalPages);
                pageSize = Convert.ToInt32(objSearchResultList.AdditionalParams.PageSize);
                if ((totalRecords <= 0) || (totalPages <= 0))
                {
                    return;
                }

                rowStart = start;
                rowEnd = rowStart - 1 + pageSize;
                if (rowEnd > (totalRecords - 1))
                {
                    rowEnd = totalRecords;
                }

                objSearchResultList.AdditionalParams.RowStart = rowStart.ToString();
                objSearchResultList.AdditionalParams.RowEnd = rowEnd.ToString();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.GetResultPage.Error", this.objUserLogin.ClientId), p_objException);
            }
        }

        #endregion

        #region Get Restrincted Search Field

        /// <summary>
        /// Gets the code field restricted.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        private string GetCodeFieldRestricted(SearchRun objSearchRun)
        {
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            string codeFieldRestrictID = string.Empty;
            string codeFieldRestrict = string.Empty;

            objSearchRun.SearchFields = new List<Field>();
            Field objfield = new Field();
            if (objSearchRun.CodeFieldRestrict != null)
            {
                codeFieldRestrict = objSearchRun.CodeFieldRestrict.Trim();
            }

            if (objSearchRun.CodeFieldRestrictId != null)
            {
                codeFieldRestrictID = objSearchRun.CodeFieldRestrictId;
            }

            querySql = new StringBuilder();
            querySql.AppendFormat("SELECT  FIELD_NAME,FIELD_DESC,FIELD_TABLE,FIELD_TYPE,CODE_TABLE FROM SEARCH_DICTIONARY WHERE FIELD_ID = {0}", "~CodeFieldRestrict~");
            dictParams = new Dictionary<string, object>
            {
                { "CodeFieldRestrict", codeFieldRestrict }
            };
            using (DbReader objreader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
            {
                if (objreader.Read())
                {
                    objfield.IsSupp = false;
                    objfield.Table = objreader.GetString("FIELD_TABLE");
                    objfield.Name = objreader.GetString("FIELD_NAME");
                    objfield.CodeTable = objreader.GetString("CODE_TABLE");
                    objfield.Type = objreader.GetInt16("FIELD_TYPE").ToString();
                    objfield.Text = objreader.GetString("FIELD_DESC");
                    objfield.CodeId = codeFieldRestrictID;
                    objfield.TableID = objreader.GetString("FIELD_TABLE");
                    objfield.Operation = "=";
                    objSearchRun.SearchFields.Add(objfield);
                }

            }
            return codeFieldRestrict;
        }

        #endregion

        /// <summary>
        /// Gets the org hierarchy children.
        /// </summary>
        /// <param name="orgEntityId">The org entity identifier.</param>
        /// <param name="orgEntityLevel">The org entity level.</param>
        /// <returns>Hierarchy Children</returns>
        private string GetOrgHierarchyChilden(string orgEntityId, int orgEntityLevel)
        {
            string searchEntityLevel;
            ArrayList arrChildEntityLevels;
            StringBuilder childEntities;
            string querySql;
            try
            {
                searchEntityLevel = this.SetOrgLevel(orgEntityLevel.ToString());
                arrChildEntityLevels = new ArrayList();
                while (orgEntityLevel < 1012)
                {
                    orgEntityLevel++;
                    arrChildEntityLevels.Add(this.SetOrgLevel(orgEntityLevel.ToString()));
                }

                childEntities = new StringBuilder();
                childEntities.Append(orgEntityId);
                foreach (string searchLevel in arrChildEntityLevels)
                {
                    querySql = string.Format("SELECT DISTINCT {0} FROM ORG_HIERARCHY WHERE {1} = {2}", searchLevel, searchEntityLevel, orgEntityId);
                    using DbReader objDb = DbFactory.GetDbReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, querySql);
                    while (objDb.Read())
                    {
                        childEntities.AppendFormat(",{0}", objDb.GetInt32(searchLevel));
                    }
                }

                return childEntities.ToString();
            }
            catch (Exception p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.GetOrgHierarchyChilden.Error", this.objUserLogin.ClientId), p_objException);
            }
        }

        #region Perform search


        /// <summary>
        /// Does the search.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="resultsPath">The results path.</param>
        /// <param name="lookupOnlyViewID">The lookup only view identifier.</param>
        /// <param name="totalRecords">The total records.</param>
        /// <param name="objSearchRun">The object search run.</param>
        /// <param name="objSearchResultList">The object search result list.</param>
        /// <param name="sortData">The sort data.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnId">The DSN identifier.</param>
        /// <param name="langId">The language identifier.</param>
        /// <param name="isPayAdvanceSearch">isPayAdvanceSearch.</param>
        /// <returns>Search Results</returns>
        /// <exception/>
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
            #endregion
            try
            {
                SearchXml objSearch = new SearchXml(this.objUserLogin, this.configuration, this.connectionStrings);
                objSearchResults = new SearchResults(this.configuration, this.connectionStrings, this.objUserLogin);

                arrlstDisplayTables = new List<string>();
                arrlstQueryTables = new List<string>();
                arrlstDisplayFields = new List<string>();
                arrlstTextSuppFields = new List<string>();
                objGetSearchJSON = new SearchRender();
                objCache = new LocalCache(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                viewId = this.SetViewID(objSearchRun);
                objSysSettings = new SysSettings(this.objUserLogin.objRiskmasterDatabase.ConnectionString, this.objUserLogin.ClientId, this.configuration, this.connectionStrings);

                this.SetDatabasetype(objSysSettings);
                if (!string.IsNullOrEmpty(codeFieldRestrict))
                {
                    codeFieldRestrict = this.GetCodeFieldRestricted(objSearchRun);
                }
                objGetSearchJSON.ViewID = viewId;
                objGetSearchJSON.CatId = objSearchRun.CatId.ToString();
                objSearch.GetSearchJson(objGetSearchJSON, objSearchRun, isPayAdvanceSearch);
                switch (Convert.ToInt32(objGetSearchJSON.CatId))
                {
                    case ConstGlobals.CLAIM_SEARCH:
                        this.AddUnique(arrlstQueryTables, "CLAIM");
                        searchJustFieldNames = "CLAIM.EVENT_ID,CLAIM.LINE_OF_BUS_CODE,CLAIM.CLAIM_ID";
                        this.SetSearchQuertTable(objGetSearchJSON, arrlstQueryTables);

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
                            settingOn = this.CheckUtilSettings(objField, objSysSettings);
                            if (!settingOn)
                            {
                                return;
                            }
                            this.GetSearchfields(objField, lstfield);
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

                    settingOn = this.CheckUtilSettings(objField, objSysSettings);
                    if (!settingOn)
                    {
                        return;
                    }
                    searchJustFieldNames = this.SetsearchJustFieldNames(searchJustFieldNames, objField, arrlstTextSuppFields, cnt, ref multiValues);
                    arrlstColumnHeaders.Add(objField.Text);
                    this.SetArrlstFieldTypes(arrlstFieldTypes, objField);
                    ////For Multi-Code, Multi-State, Multi-Entity
                    searchQueryFields = this.SetSearchQueryAndDisplayField(arrlstQueryTables, objField, cnt, arrlstDisplayTables, arrlstDisplayFields, multiValues);

                    orderbylist = this.SetOrderByList(objField, objSearchRun, cnt, arrlstFieldTypes);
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

        private void GetSearchfields( Field objField, List<Field> lstfield)
        {
            foreach (Field obj1 in lstfield)
            {
                if (string.Equals(objField.Name, obj1.Name, StringComparison.InvariantCultureIgnoreCase) && string.Equals(objField.Table, obj1.Table, StringComparison.InvariantCultureIgnoreCase))
                {
                    objField.SearchInputValue = obj1.SearchInputValue;
                    objField.Operation = obj1.Operation;
                    objField.StartCurrency = obj1.StartCurrency;
                    objField.EndCurrency = obj1.EndCurrency;
                    objField.StartDate = obj1.StartDate;
                    objField.StartTime = obj1.StartTime;
                    objField.EndDate = obj1.EndDate;
                    objField.EndTime = obj1.EndTime;
                    objField.CodeList = obj1.CodeList;
                    objField.CodeId = obj1.CodeId;
                    objField.TableID = obj1.TableID;
                    objField.TableValues = obj1.TableValues;
                    objField.FirstName = obj1.FirstName;
                    objField.First = true;
                }

                if (objField.First)
                {
                    break;
                }
            }
        }

        private string SetsearchJustFieldNames(string searchJustFieldNames, Field objField, List<string> arrlstTextSuppFields, int cnt, ref bool multiValues)
        {
            if (objField.SubTable != null)
            {
                objField.Table += objField.SubTable;
            }

            this.SetSearchSuppField(objField, arrlstTextSuppFields, ref multiValues);

            if (searchJustFieldNames != string.Empty)
            {
                searchJustFieldNames += ",";
            }

            searchJustFieldNames = searchJustFieldNames + objField.Table + "." + objField.Name + "  FLD" + cnt;
            return searchJustFieldNames;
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
                        if (objSearchResults.EvaluateDistinct(objSearchRun.SearchJustFieldNames, arrlstTextSuppFields) == " DISTINCT ")
                        {
                            objSearchRun.SearchJustFieldNames = " DISTINCT " + objSearchRun.SearchJustFieldNames;
                        }

                        objSearchResults.DoClaimSearch(orderbylist, arrlstQueryTables, arrlstDisplayTables, ref completeData, objSearchRun);  ////Mits 18356
                        break;
                }
            }
            return completeData;
        }
        private void SetArrlstFieldTypes(ArrayList arrlstFieldTypes, Field objField)
        {
            if (!string.IsNullOrEmpty(objField.CodeTable) && objField.CodeTable.ToUpper() == "STATES")
            {
                arrlstFieldTypes.Add("state");
            }
            else if (!string.IsNullOrEmpty(objField.Type) && objField.Type.ToLower() == GlobalConstants.USER_LOOKUP)
            {
                arrlstFieldTypes.Add(objField.Type + '|' + objField.UserGroups);
            }
            else if (!string.IsNullOrEmpty(objField.Type) && objField.Type.ToLower() == GlobalConstants.USER_MULTILOOKUP)
            {
                arrlstFieldTypes.Add(objField.Type + '|' + objField.UserGroups);
            }
            else
            {
                arrlstFieldTypes.Add(objField.Type);
            }
        }

        private string SetSearchQueryAndDisplayField(List<string> arrlstQueryTables,  Field objField, int cnt, List<string> arrlstDisplayTables, List<string> arrlstDisplayFields, bool multiValues)
        {
            string searchQueryFields = string.Empty;
            string[] searchFieldNames;
            string searchFieldHolder;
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
                this.SetSearchArrayDisplayField(arrlstDisplayFields, objField, arrlstDisplayTables, cnt, multiValues); 
            }

            return searchQueryFields;
        }

        private void SetSearchArrayDisplayField(List<string> arrlstDisplayFields, Field objField, List<string> arrlstDisplayTables, int cnt,  bool multiValues)
        {
            int index;

            string tmpFieldTable = ((objField.IsSupp && multiValues) ? "SUPP_MULTI_VALUE " : string.Empty) + objField.Table;
            this.AddUnique(arrlstDisplayTables, tmpFieldTable);
            if (arrlstDisplayTables.Count != arrlstDisplayFields.Count)
            {
                if (arrlstDisplayFields.Capacity < arrlstDisplayTables.Count)
                {
                    arrlstDisplayFields.Capacity = arrlstDisplayTables.Count;
                }

                for (int countArray = arrlstDisplayFields.Count; countArray < arrlstDisplayTables.Count; countArray++)
                {
                    arrlstDisplayFields.Add(string.Empty);
                }
            }

            index = this.IndexInArray(arrlstDisplayTables, tmpFieldTable);
            if (arrlstDisplayFields[index].ToString() != string.Empty)
            {
                arrlstDisplayFields[index] = arrlstDisplayFields[index] + ",";
            }

            arrlstDisplayFields[index] = arrlstDisplayFields[index] + objField.Table + "." + objField.Name + "  FLD" + cnt.ToString().Trim();

        }

        private int SetViewID(SearchRun objSearchRun)
        {
            int viewId;
            if (Convert.ToInt64(objSearchRun.LookUpId) != 0)
            {
                objSearchRun.LookUpId = "-1";
            }

            if (!Convert.ToBoolean(Convert.ToInt32(objSearchRun.LookUpId)))
            {
                objSearchRun.SoundEx = "-1";

                if ((objSearchRun.ViewId == 0) && !string.IsNullOrEmpty(objSearchRun.ViewName))
                {
                    Dictionary<string, string> dicparms = new Dictionary<string, string>
                    {
                        { "viewname", objSearchRun.ViewName }
                    };
                    objSearchRun.ViewId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.objUserLogin.objRiskmasterDatabase.ConnectionString, "SELECT VIEW_ID FROM SEARCH_VIEW WHERE VIEW_NAME=~viewname~", dicparms), this.objUserLogin.ClientId);
                }

                viewId = objSearchRun.ViewId;
            }
            else
            {
                objSearchRun.SoundEx = "0";
                viewId = Convert.ToInt32(objSearchRun.LookUpId);
            }
            return viewId;
        }
        private void SetSearchSuppField(Field objField, List<string> arrlstTextSuppFields, ref bool multiValues)
        {
            StringBuilder querySql;
            Dictionary<string, object> dictParams; 

            if (objField.IsSupp && (objField.Type.Equals("textml") || objField.Type.Equals("text") || objField.Type.Equals("freecode")))
            {
                querySql = new StringBuilder();
                querySql.AppendFormat("SELECT FIELD_TYPE FROM SUPP_DICTIONARY WHERE SUPP_TABLE_NAME = {0} AND SYS_FIELD_NAME = {1} ", "~FieldTable~", "~FieldName~");
                dictParams = new Dictionary<string, object>
                {
                    { "FieldTable", objField.Table },
                    { "FieldName", objField.Name }
                };
                int fieldTextType;
                using DbReader objDBReader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams);
                if (objDBReader.Read())
                {
                    fieldTextType = objDBReader.GetInt("FIELD_TYPE");
                    if (fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMemo) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeFreeText) || fieldTextType.Equals((int)SupplementalFieldTypes.SuppTypeMultiTextCode))
                    {
                        this.AddUnique(arrlstTextSuppFields, objField.Table + "." + objField.Name);
                    }
                }
            }


            ////For Multi-Code, Multi-State, Multi-Entity
            multiValues = false;
            if (objField.IsSupp)
            {
                switch (Convert.ToInt32(objField.FieldType))
                {
                    case 14:
                    case 15:
                    case 16:
                    //// Handled the case for User Lookup
                    case 22:
                        objField.Table = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                        objField.Name = "CODE_ID";
                        multiValues = true;
                        break;
                }
            }
        }
        private void SetQuickLookupCriteria(ref string criteria, SearchRun objSearchRun, Field objField, List<string> arrlstQueryTables)
        {
            string searchValue;
            string searchOperator = string.Empty;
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

                this.AddUnique(arrlstQueryTables, objField.Table);
            }
        }

        private List<Tuple<string, string>> SetOrderByList(Field objField, SearchRun objSearchRun, int cnt, ArrayList arrlstFieldTypes)
        {
            List<Tuple<string, string>> orderbylist;
            orderbylist = new List<Tuple<string, string>>();
            string sort1 = string.Empty;
            string sort2 = string.Empty;
            string sort3 = string.Empty;
            Tuple<string, string> orderby;
            if (!string.IsNullOrEmpty(objSearchRun.SortFields))
            {
                string[] sort = objSearchRun.SortFields.Split(',');
                if (sort != null)
                {
                    switch (sort.Length)
                    {
                        case 1:
                            sort1 = sort[0];
                            break;
                        case 2:
                            sort1 = sort[0];
                            sort2 = sort[1];
                            break;
                        case 3:
                            sort1 = sort[0];
                            sort2 = sort[1];
                            sort3 = sort[2];
                            break;
                    }
                }
            }

            if ((!Convert.ToBoolean(Convert.ToInt16(objSearchRun.LookUpId))) && (string.Equals(objField.Table + "." + objField.Name, sort1, StringComparison.InvariantCultureIgnoreCase))
                    ||
                    (string.Equals(objField.Table + "." + objField.Name, sort2, StringComparison.InvariantCultureIgnoreCase))
                        ||
                    (string.Equals(objField.Table + "." + objField.Name, sort3, StringComparison.InvariantCultureIgnoreCase)))
                {
                    orderby = Tuple.Create(objField.Table + "." + objField.Name, arrlstFieldTypes[cnt - 1].ToString());
                    orderbylist.Add(orderby);
                }

            return orderbylist;
        }
        private void SetCriteria(SearchRun objSearchRun, Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria, string criteriaAddendum, ref int adminSearchCount)
        {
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
                        this.SuppleFieldCheck(objField);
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

            searchOperator = !string.IsNullOrEmpty(objField.Operation) ? objField.Operation.ToUpper() : objField.Operation;
            if (objField.StartDate != null)
            {
                searchValue = objField.StartDate.Trim();
            }

            if (objField.EndDate != null)
            {
                searchValueEnd = objField.EndDate.Trim();
            }

            if (searchValue != string.Empty && this.IsDate(searchValue, Conversion.GetDateFormatForLanguageCode(this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configuration, this.connectionStrings)))
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }
                if (searchOperator != "BETWEEN")
                {
                    this.GetriteriaOnOperater(objField, ref criteria, searchOperator, searchValue);
                }
                else
                {
                    this.GetriteriaOnOperaterBetween(objField, ref criteria,  searchValueEnd, searchValue);
                }

                this.AddUnique(arrlstQueryTables, objField.Table);
            }

        }
        private void GetriteriaOnOperater(Field objField, ref  string criteria, string searchOperator, string searchValue)
        {
            if (string.Compare(searchOperator, "=", true) == 0 && (string.Compare(objField.Name, "DTTM_RCD_ADDED", true) == 0) || (string.Compare(objField.Name, "DTTM_RCD_LAST_UPD", true) == 0))
            {
                criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + "LIKE" + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "%" + "'" : criteria + objField.Table + "." + objField.Name + " " + "LIKE" + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "%" + "'";
            }
            else
            {
                criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " " + searchOperator + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'" : criteria + objField.Table + "." + objField.Name + " " + searchOperator + " '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
            }
        }
        private void GetriteriaOnOperaterBetween(Field objField, ref string criteria, string searchValueEnd, string searchValue)
        {
                if (searchValueEnd != string.Empty)
                {
                    if (this.caseSen == 1)
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "' AND '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                    }
                    else
                    {
                        criteria = criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "' AND '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                    }
                }
                else
                {
                    if (this.caseSen == 1)
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                    }
                    else
                    {
                        criteria = criteria + objField.Table + "." + objField.Name + " >= '" + Conversion.ToDbDate(DateTime.Parse(searchValue)) + "'";
                    }
                }
            
        }
        private void GetCriteriaOnMultiCodeType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string alias;
            string searchTmp;
            this.SuppleFieldCheck(objField);
            if (objField.CodeList != null)
            {
                searchValue = objField.CodeList;
            }

            searchOperator = objField.Operation;
            if (objField.IsSupp)
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = this.SetSearchOperator(searchOperator);
                    alias = "SMV" + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    searchTmp = "(" + searchValue + ")";
                    criteria = criteria + "(" + alias + ".CODE_ID " + searchOperator + " " + searchTmp + " AND " + alias + ".FIELD_ID = " + Conversion.ConvertStrToDouble(objField.Id.Substring(5));
                    criteria = criteria + " AND " + alias + ".RECORD_ID = " + criteriaAddendum + ")";
                    ////Add table to table list (if not already there)
                    this.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
                }
            }
            else
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0)
                {
                    searchOperator = this.SetSearchOperator(searchOperator);
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    searchTmp = "(" + searchValue + ")";
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + searchTmp;
                    this.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }

        private string SetSearchOperator(string searchOperator)
        {
            switch (searchOperator)
            {
                case "=":
                    searchOperator = "IN";
                    break;
                case "<>":
                    searchOperator = "NOT IN";
                    break;
            }
            return searchOperator;
        }
        private void GetCriteriaATTACHEDRECORD(Field objField, ref string criteria, List<string> arrlstQueryTables, ref bool includeSecondaryCritria)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string secondaryValue;
            string secondaryField = string.Empty;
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

                this.AddUnique(arrlstQueryTables, objField.Table);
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
                    this.GetCriteriaOnsearchValue(searchValue, ref criteria, searchOperator, objField);
                    this.GetCriteriaOnsecondaryValue(secondaryValue, ref criteria, secondaryField, searchOperator, objField, includeSecondaryCritria);
               }
            }
        }
        private void GetCriteriaOnsearchValue(string searchValue, ref string criteria, string searchOperator, Field objField)
        {
            searchValue = searchValue.IndexOf("*", 0) > -1 ? searchValue.Replace("*", "%") : "%" + searchValue + "%";

            if (searchValue != string.Empty)
            {
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                if (this.caseSen == 1)
                {
                    criteria = criteria + "(UPPER(LTRIM(RTRIM(" + objField.Table + "." + objField.Name + "))))" + searchOperator + " N'" + searchValue.ToUpper() + "'";
                }
                else
                {
                    criteria = criteria + "(LTRIM(RTRIM(" + objField.Table + "." + objField.Name + ")))" + searchOperator + " N'" + searchValue + "'";
                }
            }
        }
        private void GetCriteriaOnsecondaryValue(string secondaryValue, ref string criteria, string secondaryField, string searchOperator, Field objField, bool includeSecondaryCritria)
        {
            if (includeSecondaryCritria && secondaryValue != string.Empty)
            {
                secondaryValue = secondaryValue.IndexOf("*", 0) > -1 ? secondaryValue.Replace("*", "%") : "%" + secondaryValue + "%";
                if (secondaryValue != string.Empty)
                {
                    if (criteria != string.Empty)
                    {
                        criteria += " AND ";
                    }

                    if (this.caseSen == 1)
                    {
                        criteria = criteria + "(UPPER(LTRIM(RTRIM(" + objField.Table + "." + secondaryField + "))))" + searchOperator + " N'" + secondaryValue.ToUpper() + "'";
                    }
                    else
                    {
                        criteria = criteria + "(LTRIM(RTRIM(" + objField.Table + "." + secondaryField + ")))" + searchOperator + " N'" + secondaryValue + "'";
                    }
                }
            }
        }
        private string SetFieldName(Field objField, string searchOperator, ref bool includeSecondaryCritria, List<string> arrlstQueryTables, ref string secondaryField)
        {
            string secondaryValue = string.Empty;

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

                    this.AddUnique(arrlstQueryTables, "ENTITY");
                    includeSecondaryCritria = true;
                    break;
                case "claimant":
                    objField.Name = "LAST_NAME";
                    secondaryField = "FIRST_NAME";
                    if (!string.IsNullOrEmpty(objField.FirstName))
                    {
                        secondaryValue = objField.FirstName;
                    }

                    this.AddUnique(arrlstQueryTables, "CLAIMANT");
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

                    this.AddUnique(arrlstQueryTables, "PERSON_INVOLVED");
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
                this.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
        }
        private void SuppleFieldCheck(Field objField)
        {
            switch (Convert.ToInt32(objField.FieldType))
            {
                case 14:
                case 15:
                case 16:
                    if (!objField.IsSupp)
                    {
                        throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.SupplementalError", this.objUserLogin.ClientId), this.objUserLogin.objUser.NlsCode.ToString(), this.configuration) + objField.Type);
                    }

                    break;
                default:
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultList.DoSearch.FieldError", this.objUserLogin.ClientId), this.objUserLogin.objUser.NlsCode.ToString(), this.configuration) + objField.Type);
            }
        }
        private void GetCaseTABLELIST(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchValue = string.Empty;
            string searchOperator;
            string searchEntityTableId;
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
                   searchValue = this.SetSearchValue(ref searchOperator, objField, searchEntityTableId);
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
                        this.SetValues(objField, ref values, ref opt, ref criteria);
                    }
                }
            }
            this.SetCriteriaTABLELIST(objSearchRun, ref criteria, searchValue, searchOperator, objField, arrlstQueryTables);
        }
        private void SetCriteriaTABLELIST(SearchRun objSearchRun, ref string criteria, string searchValue, string searchOperator, Field objField, List<string> arrlstQueryTables)
        {
            long entityTableRestrict = 0;

            if ((objSearchRun.CatId != ConstGlobals.ENTITY_SEARCH) || (entityTableRestrict <= 0) || (objField.Name != "ENTITY_TABLE_ID") && (!(entityTableRestrict >= 1005 && entityTableRestrict <= 1012) && (criteria != string.Empty)))
            {
                if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
                {
                    criteria += " AND ";
                    criteria = criteria + objField.Table + "." + objField.Name + " " + searchOperator + " " + Conversion.ConvertStrToDouble(searchValue);
                }

                ////Add table to table list (if not already there)
                this.AddUnique(arrlstQueryTables, objField.Table);
            }

        }

        private void SetValues(Field objField, ref StringBuilder values, ref string opt, ref string criteria)
        {
            foreach (TableValue obj2 in objField.TableValues)
            {
                if (values.Length != 0)
                {
                    values.Append(",");
                }

                values.Append(obj2.TableId);
                opt = "IN";
            }
            if (criteria != string.Empty)
            {
                criteria += " AND ";
            }
            criteria = criteria + objField.Table + "." + objField.Name + " " + opt + " " + "(" + values + ")";

        }
        private string SetSearchValue(ref string searchOperator, Field objField, string searchEntityTableId)
        {
            string searchValue = string.Empty;
            StringBuilder querySql;
            Dictionary<string, object> dictParams;
            querySql = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            querySql.AppendFormat("SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = {0}", "~EntityType~");
            dictParams.Add("EntityType", Convert.ToInt16(searchEntityTableId));
            using (DbReader objReader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, querySql.ToString(), dictParams))
            {
                if (objReader.Read())
                {
                    searchValue = objReader.GetString("TABLE_ID");
                    searchOperator = "=";
                }
                else
                {
                    foreach (TableValue obj2 in objField.TableValues)
                    {
                        if (obj2.TableIdText == searchEntityTableId.ToUpper())
                        {
                            searchValue = obj2.TableId;
                            searchOperator = "=";
                        }
                    }
                }
            }
            return searchValue;
        }
        private void GetCriteriaOnTextMLOrFreeCode(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValue = string.Empty;
            string searchOperator;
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

                this.AddUnique(arrlstQueryTables, objField.Table);
            }
        }
        private void GetCriteriaOntime(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchOperator;
            string searchValue = string.Empty;
         
            searchOperator = objField.Operation.ToUpper();

            if (objField.StartTime != null)
            {
                searchValue = objField.StartTime.Trim();
            }

            if (searchValue != string.Empty)
            {
                // if (Utilities.IsDate(searchValue))
                if (this.IsDate(searchValue, Conversion.GetDateFormatForLanguageCode(this.objUserLogin.objUser.NlsCode.ToString(), this.objUserLogin.ClientId, this.configuration, this.connectionStrings)))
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
                        this.CriteriaonsearchValueTime(searchValue, ref criteria, objField);
                    }
                }

                ////Add table to table list (if not already there)
                this.AddUnique(arrlstQueryTables, objField.Table);
            }

        }

        private void CriteriaonsearchValueTime(string searchValue, ref string criteria, Field objField)
        {
            string searchValueEnd = string.Empty;
            if (objField.EndTime != null)
            {
                searchValueEnd = objField.EndTime.Trim();
            }
            if (searchValueEnd != string.Empty)
            {

                if (this.caseSen == 1)
                {
                    if ((Convert.ToInt32(objField.StartTime.Replace(":", ""))) > (Convert.ToInt32(objField.EndTime.Replace(":", ""))))
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + "235959" + "' OR '" + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + "000000" + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                    }
                    else
                    {
                        criteria = criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                    }
                }
                else
                {                  
                    criteria = (Convert.ToInt32(objField.StartTime.Replace(":", ""))) > (Convert.ToInt32(objField.EndTime.Replace(":", ""))) ? criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + "235959" + "'" + " OR " + objField.Table + "." + objField.Name + " BETWEEN '" + "000000" + "' AND '" + Conversion.GetTime(searchValueEnd) + "'" : criteria + objField.Table + "." + objField.Name + " BETWEEN '" + Conversion.GetTime(searchValue) + "' AND '" + Conversion.GetTime(searchValueEnd) + "'";
                }
            }

            else
            {
                criteria = this.caseSen == 1 ? criteria + "UPPER(" + objField.Table + "." + objField.Name + ")" + " >= '" + Conversion.GetTime(searchValue) + "'" : criteria + objField.Table + "." + objField.Name + " >= '" + Conversion.GetTime(searchValue) + "'";
            }
        }

        private void GetCriteriaOnCheckboxType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun)
        {
            string searchOperator;
            string searchValue = string.Empty; 
            long searchPolicyRestrict = 0;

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

                    this.AddUnique(arrlstQueryTables, objField.Table);
                }            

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
                        orgChilren = this.GetOrgHierarchyChilden(searchValue, orgTableId);
                        criteria = criteria + objField.Table + "." + objField.Name + " IN (" + orgChilren + ")";
                    }
                }
                else
                {
                    criteria = criteria + objField.Table + "." + objField.Name + searchOperator + searchValue;
                }

                this.AddUnique(arrlstQueryTables, objField.Table);
            }


        }
        private void SetCriteriaForCatAT_SEARCH(string searchValue, string searchOperator, ref string criteria, Field objField, List<string> arrlstQueryTables, ref int adminSearchCount)
        {
            if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
            {
                adminSearchCount += 1;
                if (criteria != string.Empty)
                {
                    criteria += " AND ";
                }

                criteria = criteria + "." + objField.Name + searchOperator + searchValue;
                criteria = criteria + " AND" + " ENTITY" + adminSearchCount + ".ENTITY_ID " + searchOperator + "." + objField.Name;
                this.AddUnique(arrlstQueryTables, "ENTITY");
                this.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                this.AddUnique(arrlstQueryTables, objField.Table);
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
            this.AddUnique(arrlstQueryTables, objField.Table);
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

                this.AddUnique(arrlstQueryTables, objField.Table);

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

                this.AddUnique(arrlstQueryTables, objField.Table);
            }
        }
        private void GetCaseOnCurrencyType(Field objField, ref string criteria, List<string> arrlstQueryTables)
        {
            string searchValueEnd = string.Empty;
            string searchValue = string.Empty;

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
               
                this.AddUnique(arrlstQueryTables, objField.Table);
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
            if (objField.CodeId != null)
            {
                searchValue = objField.CodeId;
            }

            searchOperator = objField.Operation;
            string temp = string.Empty;
            if (objField.SearchInputValue == null)
            {
                objField.SearchInputValue = string.Empty;
            }
            else if (Conversion.ConvertStrToDouble(searchValue) != 0 && searchValue != searchOperator)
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
                this.AddUnique(arrlstQueryTables, objField.Table);
            }
        }
        private void GetCriteriaOnEntityType(Field objField, ref string criteria, List<string> arrlstQueryTables, SearchRun objSearchRun, ref int adminSearchCount)
        {
            string searchValue = string.Empty;
            string searchOperator;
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
                    this.AddUnique(arrlstQueryTables, "ENTITY");
                    this.AddUnique(arrlstQueryTables, "ENTITY" + adminSearchCount);
                    this.AddUnique(arrlstQueryTables, objField.Table);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(criteria))
                    {
                        criteria = string.Format("{0} AND ", criteria);
                    }

                    criteria = string.Format("{0}{1}.{2} {3} {4}", criteria, objField.Table, objField.Name, searchOperator, searchValue);
                    this.AddUnique(arrlstQueryTables, objField.Table);
                }
            }
        }
        private void GetCriteriaOnUserMultiLookUpType(Field objField, ref string criteria, List<string> arrlstQueryTables, string criteriaAddendum)
        {
            string alias;
            string searchTmp;
            string searchValue = string.Empty;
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
                this.AddUnique(arrlstQueryTables, "SUPP_MULTI_VALUE " + alias);
            }
        }

        private void SetSearchQuertTable(SearchRender objGetSearchJSON, List<string> arrlstQueryTables)
        {
            objGetSearchJSON.DisplayFields.ForEach(objdisplayfields =>
            {
                Field objField = objdisplayfields;

                    switch (objField.Table)
                    {
                        case "PERSON_INVOLVED":
                        case "PI_ENTITY":
                        case "EVENT_SUPP":
                        case "PI_X_BODY_PART":
                        case "RPTD_ENTITY":
                        case "PI_SUPP":
                        case "EVENT":
                            this.AddUnique(arrlstQueryTables, "EVENT");
                            break;
                        case "EVENT_X_OSHA_SUPP":
                            this.AddUnique(arrlstQueryTables, "EVENT_X_OSHA_SUPP");
                            break;
                        case "PI_X_INJURY_SUPP":
                            this.AddUnique(arrlstQueryTables, "PI_X_INJURY_SUPP");
                            break;
                        case "CLAIM_X_ARB":
                            this.AddUnique(arrlstQueryTables, "CLAIM_X_ARB");
                            break;
                    }

                    switch (objField.SearchInputValue)
                    {
                        case "PropSalvage":
                            this.AddUnique(arrlstQueryTables, "CLAIM_X_PROPERTYLOSS");
                            break;
                        case "UnitSalvage":
                            this.AddUnique(arrlstQueryTables, "UNIT_X_CLAIM");
                            break;
                    }


                objField.Table = string.Empty;
                objField.SearchInputValue = string.Empty;
            });

        }


        #region Add unique tables

        /// <summary>
        /// Adds the unique.
        /// </summary>
        /// <param name="arrlstTable">The array list table.</param>
        /// <param name="item">The item.</param>
        private void AddUnique(List<string> arrlstTable, string item)
        {
            if (!arrlstTable.Contains(item))
            {
                arrlstTable.Add(item);
            }
        }

        #endregion

        #region Quote the string

        /// <summary>
        /// SQLs the text argument.
        /// </summary>
        /// <param name="arg">The argument.</param>
        /// <returns>Normalized SQL</returns>
        private string SQLTextArg(string arg)
        {
            string searchTmp;
            bool bIsMultiLangEnable;
            
                if (arg == string.Empty)
                {
                    searchTmp = "null";
                }
                else
                {
                    bIsMultiLangEnable = this.GetMultiLanguageSetting();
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

        #endregion

        #region SetOrgLevel

        /// <summary>
        /// Sets the org level.
        /// </summary>
        /// <param name="orgEntityTblId">The org entity table identifier.</param>
        /// <returns>Org Level</returns>
        private string SetOrgLevel(string orgEntityTblId)
        {
            var setOrgLevel = orgEntityTblId switch
            {
                "1005" => "CLIENT_EID",
                "1006" => "COMPANY_EID",
                "1007" => "OPERATION_EID",
                "1008" => "REGION_EID",
                "1009" => "DIVISION_EID",
                "1010" => "LOCATION_EID",
                "1011" => "FACILITY_EID",
                "1012" => "DEPARTMENT_EID",
                _ => "DEPARTMENT_EID",
            };
            return setOrgLevel;
        }
        #endregion

    



        #region Check Utility settings
        /// <summary>
        /// Checks the utility settings.
        /// </summary>
        /// <param name="searchFieldTable">The search field table.</param>
        /// <param name="searchFieldName">Name of the search field.</param>
        /// <param name="objSettings">The object settings.</param>
        /// <returns>Utility Settings</returns>
        private bool CheckUtilSettings(Field objField, SysSettings objSettings)
        {
            bool returnValue = true;

                switch (objField.Table)
                {
                    case "ENTITY_X_ADDRESSES":
                        returnValue = objSettings.UseMultipleAddresses;
                        break;
                    case "PATIENT_ENTITY":
                    case "PHYS_ENTITY":
                    case "ENTITY":
                    case "MED_ENTITY":
                    case "ORG_ENTITY":
                    if (objField.Name == "ENTITY_APPROVAL_STATUS")
                    {
                        returnValue = objSettings.UseEntityApproval;
                    }
                        break;
                }

            return returnValue;
        }

        #endregion Check Utility settings

        /// <summary>
        /// Gets the value
        /// </summary>
        /// <returns></returns>
        public bool GetMultiLanguageSetting()
        {
            string sQuery = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='USE_MULTI_LANG'";
            using (DbReader reader = DbFactory.GetDbReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sQuery))
            {
                if (reader.Read())
                {
                    return Conversion.ConvertStrToBool(Conversion.ConvertObjToStr(reader.GetValue("STR_PARM_VALUE")));
                }
            }
            return false;
        }

        /// <summary>
        /// Get search Category List
        /// </summary>
        /// <param name="catId"></param>
        internal List<object> GetSearchCategoryList(int catId)
        {
            Dictionary<string, int> dictParams = new Dictionary<string, int>();
            string sql;
            List<object> SearchList = new List<object>();
            
                sql = "SELECT VIEW_ID, VIEW_NAME FROM SEARCH_VIEW WHERE CAT_ID = ~catid~";
                dictParams.Add("catid", catId);

                using (DbReader reader = DbFactory.ExecuteReader(this.objUserLogin.objRiskmasterDatabase.ConnectionString, sql, dictParams))
                {
                    while (reader.Read())
                    {
                        SearchList.Add(new
                        {
                            name = Conversion.ConvertObjToInt(reader.GetValue("VIEW_ID"), this.objUserLogin.ClientId),
                            value = Conversion.ConvertObjToStr(reader.GetValue("VIEW_NAME"))
                        });
                    }
                }

            return SearchList;
        }

        private int IndexInArray(List<string> p_arrlstArray, string p_sItem)
        {
            if (p_arrlstArray.Contains(p_sItem))
            {
                return p_arrlstArray.IndexOf(p_sItem);
            }
            else
            {
                return -1;
            }
        }

        private bool IsDate(string p_sDate, string dateFormat)
        {
            bool bRetVal;
            try
            {
                DateTime.ParseExact(p_sDate, dateFormat, CultureInfo.InvariantCulture);
                bRetVal = true;
            }
            catch
            {
                return false;
            }

            return bRetVal;
        }

    }
}