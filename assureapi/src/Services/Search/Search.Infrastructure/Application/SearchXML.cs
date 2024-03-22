// <copyright file="SearchXML.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    
    using Search.Application.Models;

    /// <summary>
    /// The Class used to generate the view.
    /// </summary>
    public class SearchXml
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SearchXml"/> class.
        /// </summary>
        /// <param name="connectionstring">The connection string.</param>
        /// <param name="clientIds">The client Ids identifier.</param>
        /// <param name="Userlogin">The User login identifier.</param>
        private readonly UserLogin userlogin = null;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchXml"/> class.
        /// </summary>
        /// <param name="userlogin">userlogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public SearchXml(UserLogin userlogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.userlogin = userlogin;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Gets or sets the DSN identifier.
        /// </summary>
        /// <value>
        /// The DSN identifier.
        /// </value>
        public long DsnId { get; set; }

        private static void SetSearchJson(bool displayOnly, Field fields, SearchRender outSearchJson, ref int tabIndex)
        {
            if (displayOnly)
            {
                outSearchJson.DisplayFields.Add(fields);
            }
            else
            {
                fields.TabIndex = tabIndex.ToString();
                tabIndex += 1;
                outSearchJson.SearchFields.Add(fields);
            }
        }

        private static void GetFieldsOnLevel(Field fields, LocalCache objCache)
        {
            long level = Convert.ToInt64(fields.ItemType);

            if (level == 0)
            {
                fields.Level = Convert.ToString(level);
                fields.TableId = string.Empty;
                fields.Type = "orghlookuptext";
                fields.Label = fields.Text;
                dynamic params5 = new ExpandoObject();
                params5.tableName = "orgh";
                params5.sFieldName = fields.Name;
                params5.fieldTitle = string.Empty;
                params5.desSearch = string.Empty;
                params5.sFilter = string.Empty;
                params5.key = "orgh";
                fields.Params = params5;
            }
            else if (level >= 1005 && level <= 1012)
            {
                fields.Level = Convert.ToString(level);
                fields.Type = "orghlookuptext";
                fields.Label = fields.Text;
                dynamic params6 = new ExpandoObject();
                params6.tableName = "orgh";
                params6.sFieldName = fields.Name;
                params6.fieldTitle = string.Empty;
                params6.desSearch = string.Empty;
                params6.sFilter = string.Empty;
                params6.key = "orgh";
                fields.Params = params6;
            }
            else
            {
                string sTable = objCache.GetTableName(Convert.ToInt32(level));
                fields.Level = Convert.ToString(sTable);
                if (sTable != "OTHER_PEOPLE")
                {
                    fields.TableId = sTable;
                }

                fields.Type = "entity";
                fields.Label = fields.Text;
                dynamic params10 = new ExpandoObject();
                params10.tableName = fields.Table;
                params10.sFieldName = fields.Name;
                params10.fieldTitle = string.Empty;
                params10.desSearch = string.Empty;
                params10.sFilter = string.Empty;
                params10.key = "codes";
                fields.Params = params10;
            }
        }

        private static string GetQueryOnRestrictTables(string restrictTables, string[] arrRestrictTables, int catId, Field field)
        {
            string query = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT";
            if (restrictTables != "'otherpeople'")
            {
                query += string.Format(" WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND GLOSSARY.GLOSSARY_TYPE_CODE IN ( {0} ) ", field.CodeTable.Replace("|", ","));
                if (arrRestrictTables != null && arrRestrictTables.Length > 1)
                {
                    query += string.Format("AND GLOSSARY.SYSTEM_TABLE_NAME IN ( {0} ) ORDER BY GLOSSARY_TEXT.TABLE_NAME", restrictTables);
                }
                else if (catId == 27)
                {
                    query += " ORDER BY GLOSSARY_TEXT.TABLE_ID";
                }
                else
                {
                    query += " ORDER BY GLOSSARY_TEXT.TABLE_NAME";
                }
            }
            else
            {
                query += " WHERE GLOSSARY_TEXT.TABLE_ID=GLOSSARY.TABLE_ID AND GLOSSARY.GLOSSARY_TYPE_CODE=7 ORDER BY GLOSSARY_TEXT.TABLE_NAME";
            }

            return query;
        }

        private static string GetCodeIdValues(Field objField)
        {
            if (objField.CodeIDValues != null && objField.CodeIDValues.Count > 0)
            {
                return string.Join(",", objField.CodeIDValues.Select(x => x.CodeId));
            }

            return string.Empty;
        }

        private static string GetFormNameOnCatId(SearchRun objSearchRun)
        {
            string formName;
            switch (objSearchRun.CatId)
            {
                case ConstGlobals.ENTITYSEARCH:
                    formName = "ENTITY";
                    break;
                default:
                    formName = objSearchRun.FormName;
                    break;
            }

            return formName;
        }

        private static string GetSafeString(DbReader objReader, string fieldName)
        {
            if (objReader.GetValue(fieldName) != DBNull.Value && objReader.GetValue(fieldName).ToString().ToUpper() != "NULL")
            {
                return Conversion.ConvertObjToStr(objReader.GetValue(fieldName));
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets the name of the search.
        /// </summary>
        /// <param name="searchCat">The search cat.</param>
        /// <returns>Search Name.</returns>
        private static string GetSearchName(string searchCat)
        {
            string searchName;
            switch (searchCat.ToLower())
            {
                case "claimgc": // Claim search
                case "claimwc":
                case "claimva":
                case "claimdi":
                case "claim":
                case "claimlc":
                case "claimhc":
                    searchName = "Claim";
                    break;
                case "event": // Event search
                    searchName = "Event";
                    break;
                case "piemployee":
                case "employee": // employee search
                case "employee.lastname":
                case "employees":

                    searchName = "Employee";
                    break;
                case "entity":
                case "people":
                case "entitymaint":
                    searchName = "Entity";
                    break;
                case "vehicle": // vehicle search
                    searchName = "Vehicle";
                    break;
                case "policy": // policy search
                    searchName = "Policy Tracking";
                    break;
                case "payment":
                case "funds": // payment search
                    searchName = "Payment";
                    break;
                case "pipatient":
                case "patient": // patient search
                    searchName = "Patient";
                    break;
                case "piphysician":
                case "physician": // physician search
                    searchName = "Physician";
                    break;
                case "pimedstaff":
                case "medstaff": // medstaff search
                case "staff":
                    searchName = "Medical Staff";
                    break;
                case "adm":
                case "at":
                    searchName = "Admin Tracking";
                    break;
                case "dp":
                case "plan":
                case "displan": // Adding "displan" to execute "Return to Search" in case of Disability Plan
                    searchName = "Disability Plan";
                    break;
                case "policyenh":
                case "policyenhal":
                case "policyenhgl":
                case "policyenhpc":
                case "policyenhwc":
                case "policybilling":
                    searchName = "Policy Management";
                    break;
                case "leaveplan":
                    searchName = "Leave Plan";
                    break;
                case "admintracking":
                    searchName = "Admin Tracking";
                    break;
                case "propertyunit":
                    searchName = "Property";
                    break;
                case "diary":
                    searchName = "Diary";
                    break;
                case "catastrophe":
                    searchName = "Catastrophe";
                    break;
                case "driver":
                    searchName = "Driver";
                    break;
                case "address":
                    searchName = "Address";
                    break;
                case "orghierarchy":
                    searchName = "Org. Hierarchy";
                    break;
                case "customhierarchy":
                    searchName = "Custom Hierarchy";
                    break;
                case "clientprog":
                    searchName = "Client Program";
                    break;
                case "bankaccount":
                    searchName = "Bank Account";
                    break;
                default:
                    searchName = "Entity";
                    break;
            }

            return searchName;
        }

        /// <summary>
        /// Gets the sql query along with dictionary parameters to obtain serach view definition.
        /// </summary>
        /// <param name="viewId">Search View ID.</param>
        /// <param name="dictParams">Dictionary object for sql query parameters.</param>
        /// <returns>returns string builder for sql query.</returns>
        public StringBuilder GetQueryForSearchViewDef(int viewId, out Dictionary<string, object> dictParams)
        {
            dictParams = new Dictionary<string, object>();
            StringBuilder query = new StringBuilder();
            query.Append("SELECT DISTINCT SEARCH_DICTIONARY.FIELD_ID,SEARCH_VIEW_DEF.SEQ_NUM,SEARCH_VIEW_DEF.VIEW_ID,");
            query.Append(" SEARCH_DICTIONARY.FIELD_DESC,SEARCH_DICTIONARY.FIELD_NAME,SEARCH_DICTIONARY.FIELD_TABLE,SEARCH_DICTIONARY.FIELD_TYPE,");
            query.Append(" SEARCH_DICTIONARY.OPT_MASK, SEARCH_DICTIONARY.CODE_TABLE,SEARCH_VIEW_DEF.ITEM_TYPE,SEARCH_VIEW_DEF.QUERY_FIELD_TYPE AS QUERY_FIELD_TYPE,");
            query.Append(" SEARCH_DICTIONARY.DISPLAY_CAT, SEARCH_VIEW_DEF.IS_REQUIRED AS IS_REQUIRED FROM SEARCH_VIEW_DEF,SEARCH_DICTIONARY,SEARCH_VIEW_PERM");
            query.AppendFormat(" WHERE SEARCH_VIEW_DEF.VIEW_ID = {0}", "~ViewID~");
            query.Append(" AND SEARCH_VIEW_DEF.FIELD_ID = SEARCH_DICTIONARY.FIELD_ID AND SUPP_FIELD_FLAG = 0  AND SEARCH_DICTIONARY.FIELD_TYPE <> 8");
            query.Append(" AND SEARCH_VIEW_DEF.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID");
            query.AppendFormat(" AND (SEARCH_VIEW_PERM.USER_ID = {0} OR SEARCH_VIEW_PERM.GROUP_ID = {1} OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))", "~UserID~", "~GroupID~");
            query.Append(" ORDER BY SEQ_NUM ");

            dictParams.Add("ViewID", viewId.ToString());
            dictParams.Add("UserID", this.userlogin.UserId.ToString());
            dictParams.Add("GroupID", this.userlogin.GroupId.ToString());
            return query;
        }

        /// <summary>
        /// Gets the search View.
        /// </summary>
        /// <param name="outSearchJson">The out search.</param>
        /// <param name="objSearchRun">Search fields.</param>
        /// <param name="caseSen">caseSen.</param>
        /// <param name="isPayAdvanceSearch">The is from payment advance search.</param>
        public void GetSearchJson(SearchRender outSearchJson, SearchRun objSearchRun, int caseSen, bool isPayAdvanceSearch = false)
        {
            bool bestSearchDone = false;
            int viewId = 0;
            int catId = 0;
            int count = 0;
            string viewName;
            string admTable;
            string defaultChkboxValue;
            string query;
            string[] arrRestrictTables = null;
            string restrictTables;
            List<object> lstviews = new List<object>();
            Dictionary<string, object> dictParams;
            Dictionary<string, string> strDictParams = new Dictionary<string, string>();
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            int languageCode;
            bool bisDynamicSearch = false;
            outSearchJson.PageId = "255";
            outSearchJson.Id = viewId.ToString();
            outSearchJson.DsnId = this.DsnId.ToString();
            outSearchJson.SearchName = GetSearchName(objSearchRun.FormName);

            outSearchJson.UserDateFormat = Conversion.GetDateFormatForLanguageCode(this.userlogin.objUser.NlsCode.ToString(), this.userlogin.ClientId, this.configuration, this.connectionStrings);
            restrictTables = GetRestrictTableData(objSearchRun.TableRestrict, ref arrRestrictTables);
            viewId = this.GetSearchViewID(objSearchRun.FormName, Convert.ToInt32(outSearchJson.ViewID), isPayAdvanceSearch, ref bestSearchDone);

            outSearchJson.ViewID = viewId;

            dictParams = new Dictionary<string, object>();
            query = string.Format("SELECT VIEW_NAME, CAT_ID,VIEW_AT_TABLE,CHECKBOX_FLAG,DYNAMIC_SEARCH FROM SEARCH_VIEW WHERE SEARCH_VIEW.VIEW_ID ={0}", "~Viewid~");
            dictParams.Add("Viewid", viewId.ToString());

            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    viewName = Convert.ToString(objReader.GetValue(0));
                    admTable = Convert.ToString(objReader.GetValue("VIEW_AT_TABLE"));
                    defaultChkboxValue = Convert.ToString(objReader.GetBoolean("CHECKBOX_FLAG"));
                    outSearchJson.Name = viewName;
                    outSearchJson.AdmTable = admTable;
                    outSearchJson.DefaultCheckboxValue = defaultChkboxValue;
                    catId = Convert.ToInt32(objReader.GetValue(1).ToString());
                    outSearchJson.CatId = catId.ToString();
                    bestSearchDone = true;
                    bisDynamicSearch = objReader.GetBoolean("DYNAMIC_SEARCH");
                }
            }

            if (viewId == 0)
            {
                bisDynamicSearch = true;
                catId = objSearchRun.CatId;
            }
            else
            {
                this.FindBestSearchCase(outSearchJson, ref viewId, ref catId, ref bestSearchDone);
                dictParams = new Dictionary<string, object>();
                query = "SELECT DISTINCT SEARCH_VIEW.VIEW_ID, SEARCH_VIEW.VIEW_NAME FROM SEARCH_VIEW,SEARCH_VIEW_PERM " +
                " WHERE SEARCH_VIEW.CAT_ID = ~CatID~ AND SEARCH_VIEW.VIEW_ID = ~ViewID~  AND SEARCH_VIEW.VIEW_ID > -100 " +
                " AND SEARCH_VIEW.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID" +
                " AND (SEARCH_VIEW_PERM.USER_ID = ~UserID~ OR SEARCH_VIEW_PERM.GROUP_ID =~GroupID~ OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))" +
                " AND SEARCH_VIEW.VIEW_NAME NOT IN ('workflow_claims','workflow_events','workflow_transaction') ";
                dictParams.Add("CatID", catId.ToString());
                dictParams.Add("ViewID", viewId.ToString());
                dictParams.Add("UserID", this.userlogin.UserId.ToString());
                dictParams.Add("GroupID", this.userlogin.GroupId.ToString());

                using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
                {
                    if (objReader.Read())
                    {
                        dynamic views = new ExpandoObject();
                        views.id = objReader.GetValue(0).ToString();
                        views.name = objReader.GetValue(1).ToString();
                        views.catid = catId.ToString();
                        lstviews.Add(views);
                        count++;
                    }
                }

                if (count == 0 && outSearchJson.CatId == "no submit")
                {
                    outSearchJson.Name = "User or Group Lacks Permission to Use Any Search In This Category";
                }
            }

            if (!strDictParams.ContainsKey("PageId"))
            {
                strDictParams.Add("PageId", outSearchJson.PageId);
            }

            languageCode = Convert.ToInt32(outSearchJson.LangCode);
            query = string.Format("SELECT RESOURCE_KEY, RESOURCE_VALUE FROM LOCAL_RESOURCE WHERE PAGE_ID=~PageId~ AND LANGUAGE_ID={0}", Convert.ToInt32(languageCode));
            using (DbReader objReader = DbFactory.ExecuteReader(this.connectionStrings.ViewDataSource, query.ToString(), strDictParams))
            {
                while (objReader.Read())
                {
                    strDictResourceValues.Add(Convert.ToString(objReader.GetValue(0)), Convert.ToString(objReader.GetValue(1)));
                }
            }

            dynamic objExp = new ExpandoObject();
            objExp.isPayAdvanceSearch = isPayAdvanceSearch;
            objExp.restrictTables = restrictTables;
            objExp.arrRestrictTables = arrRestrictTables;
            objExp.viewId = viewId;
            objExp.catId = catId;
            List<Field> lstSearchDisplayFields = new List<Field>();
            this.PrepareSearchandDisplayField(bisDynamicSearch, objSearchRun, strDictResourceValues, objExp, lstSearchDisplayFields, caseSen);
            this.GetSuppleCollection(bisDynamicSearch, objSearchRun, strDictResourceValues, objExp, lstSearchDisplayFields, caseSen);
            this.GetSearchDisplayFieldsData(objExp, outSearchJson, objSearchRun, lstSearchDisplayFields);

            outSearchJson.IsSoundexEnabled = "false";
            outSearchJson.Views = lstviews;
            outSearchJson.IsSoundexEnabled = objSearchRun.IsSoundexEnabled;
        }

        /// <summary>
        /// GetCodeIdFromShortCode.
        /// </summary>
        /// <param name="shortCode">shortCode.</param>
        /// <param name="codeTable">.</param>
        /// <param name="fieldText">fieldText.</param>
        /// <returns>sCodeID.</returns>
        internal string GetCodeIdFromShortCode(string shortCode, string codeTable, string fieldText)
        {
            LocalCache objCache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
            string sCodeID = string.Empty;

            if (!string.IsNullOrEmpty(shortCode) && !shortCode.ToLower().Equals("null"))
            {
                sCodeID = codeTable.ToUpper() == "STATES" ? objCache.GetStateRowID(shortCode).ToString() : objCache.GetCodeId(shortCode, codeTable).ToString();
                if (codeTable.ToUpper() == "ACCOUNT")
                {
                    throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultListHelper.GetCodeIdFromShortCode.Account", this.userlogin.ClientId), this.userlogin.objUser.NlsCode.ToString(), this.configuration));
                }
                else
                {
                    return sCodeID == "0" ? throw new RMAppException(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ResultListHelper.GetCodeIdFromShortCode.FieldError", this.userlogin.ClientId), this.userlogin.objUser.NlsCode.ToString(), this.configuration) + fieldText) : sCodeID;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(shortCode) && shortCode.ToLower().Equals("null"))
                {
                    sCodeID = "null";
                }

                return sCodeID;
            }
        }

        /// <summary>
        /// Set Code Values.
        /// </summary>
        /// <param name="objField">objField.</param>
        internal void SetCodeValues(Field objField)
        {
            string codelist = string.Empty;
            if (objField.CodeValues != null)
            {
                objField.CodeValues.ForEach(code =>
                {
                    string codes = this.GetCodeIdfromCodeValues(code, objField.CodeTable, objField.Text);
                    codelist = string.IsNullOrEmpty(codelist) ? codes : codelist + "," + codes;
                });
                objField.CodeList = codelist;
                if (objField.CodeValues.Count == 1)
                {
                    objField.CodeId = this.GetCodeIdfromCodeValues(objField.CodeValues[0], objField.CodeTable, objField.Text);
                }
            }
            else if (objField.CodeIDValues != null)
            {
                objField.CodeList = GetCodeIdValues(objField);
                if (objField.CodeIDValues.Count == 1)
                {
                    objField.CodeId = objField.CodeIDValues[0].CodeId;
                }
            }
        }

        /// <summary>
        /// Get CodeId from CodeValues.
        /// </summary>
        /// <param name="code">code.</param>
        /// <param name="codeTable">codeTable.</param>
        /// <param name="fieldText">fieldText.</param>
        /// <returns>CodeId.</returns>
        internal string GetCodeIdfromCodeValues(CodeValue code, string codeTable, string fieldText)
        {
            if (code.ShortCode.ToLower() == "null")
            {
                return "null";
            }
            else
            {
                return string.IsNullOrEmpty(code.CodeId) ? this.GetCodeIdFromShortCode(code.ShortCode, codeTable, fieldText) : code.CodeId;
            }
        }

        private static void SetCodes(string[] systemCodes, Field objEField, string shortCode)
        {
            CodeValue objCode;
            objEField.CodeValues ??= new List<CodeValue>();

            foreach (string code in systemCodes)
            {
                objCode = new CodeValue();
                objCode.ShortCode = shortCode;
                objCode.CodeId = code;
                objEField.CodeValues.Add(objCode);
            }
        }

        private static string GetRestrictTableData(string tableRestrict, ref string[] arrRestrictTables)
        {
            string restrictTables = string.Empty;
            if (!string.IsNullOrEmpty(tableRestrict) && tableRestrict.Trim().Length > 0)
            {
                arrRestrictTables = tableRestrict.Split(",".ToCharArray());
                for (int index = 0; index < arrRestrictTables.Length; index++)
                {
                    restrictTables = index == 0 ? "'" + arrRestrictTables[index] + "'" : restrictTables + ",'" + arrRestrictTables[index] + "'";
                }
            }

            return restrictTables;
        }

        private void PrepareSearchandDisplayField(bool bisDynamicSearch, SearchRun objSearchRun, Dictionary<string, string> strDictResourceValues, dynamic objExp, List<Field> lstSearchDisplayFields, int caseSen)
        {
            if (bisDynamicSearch)
            {
                this.BindDynamicSearchQueryFields(objSearchRun, lstSearchDisplayFields, objExp, caseSen);
                this.BindDynamicSearchDisplayFields(objSearchRun, lstSearchDisplayFields, objExp, caseSen);
            }
            else
            {
                this.BindSearchFields(strDictResourceValues, objExp, lstSearchDisplayFields, objSearchRun);
            }
        }

        private void FindBestSearchCase(SearchRender outSearchJson, ref int viewId, ref int catId, ref bool bestSearchDone)
        {
            int searchViewId;
            string query;
            string viewName;
            string admTable;
            if (!bestSearchDone)
            {
                this.GetViewIdOnBestSearch(ref viewId);
                searchViewId = viewId;
                ////fetch view name and cat id
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                query = string.Format("SELECT VIEW_NAME, CAT_ID,VIEW_AT_TABLE FROM SEARCH_VIEW WHERE SEARCH_VIEW.VIEW_ID ={0}", "~Viewid~");
                dictParams.Add("Viewid", viewId.ToString());
                using DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams);
                while (objReader.Read())
                {
                    viewName = Convert.ToString(objReader.GetValue(0));
                    admTable = Convert.ToString(objReader.GetValue("VIEW_AT_TABLE"));
                    outSearchJson.Name = viewName;
                    outSearchJson.AdmTable = admTable;
                    outSearchJson.ViewID = searchViewId;
                    catId = Convert.ToInt32(objReader.GetValue(1).ToString());
                    outSearchJson.CatId = catId.ToString();
                    bestSearchDone = true;
                }
            }
        }

        private void GetViewIdOnBestSearch(ref int viewId)
        {
            switch (viewId)
            {
                case 1:
                    viewId = this.GetBestSuitedSearch("claim", this.userlogin.UserId, this.userlogin.GroupId);
                    break;
                case 2:
                    viewId = this.GetBestSuitedSearch("event", this.userlogin.UserId, this.userlogin.GroupId);
                    break;
                case 4:
                    viewId = this.GetBestSuitedSearch("entity", this.userlogin.UserId, this.userlogin.GroupId);
                    break;
                case 5:
                    viewId = this.GetBestSuitedSearch("vehicle", this.userlogin.UserId, this.userlogin.GroupId);
                    break;
            }
        }

        private int GetBestSuitedSearch(string searchtype, int userId, int groupId)
        {
            int viewId = this.GetBestSearch(searchtype, userId, groupId);
            if (viewId == 0)
            {
                viewId = 1;
            }

            return viewId;
        }

        private void GetSuppleCollection(bool bisSystemSearch, SearchRun objSearchRun, Dictionary<string, string> strDictResourceValues, dynamic objExp, List<Field> lstSearchDisplayFields, int caseSen)
        {
            string query;
            Dictionary<string, object> dictParams;

            if (bisSystemSearch)
            {
                this.BindSuppFiledsForDynamicSearch(objSearchRun, strDictResourceValues, lstSearchDisplayFields, bisSystemSearch, caseSen);
            }
            else
            {
                dictParams = new Dictionary<string, object>();
                query = "SELECT DISTINCT SUPP_DICTIONARY.FIELD_ID,SEARCH_VIEW_DEF.SEQ_NUM,SEARCH_VIEW_DEF.VIEW_ID," +
                " SUPP_DICTIONARY.USER_PROMPT,SUPP_DICTIONARY.SUPP_TABLE_NAME,SUPP_DICTIONARY.SYS_FIELD_NAME,SUPP_DICTIONARY.FIELD_TYPE," +
                " SUPP_DICTIONARY.IS_PATTERNED,SUPP_DICTIONARY.PATTERN,SUPP_DICTIONARY.CODE_FILE_ID,SEARCH_VIEW_DEF.ITEM_TYPE," +
                " SUPP_DICTIONARY.MULTISELECT ,SEARCH_VIEW_DEF.IS_REQUIRED  AS IS_REQUIRED FROM SEARCH_VIEW_DEF,SUPP_DICTIONARY,SEARCH_VIEW_PERM" +
                " WHERE SEARCH_VIEW_DEF.VIEW_ID = ~ViewID~" +
                " AND SEARCH_VIEW_DEF.FIELD_ID = SUPP_DICTIONARY.FIELD_ID AND SUPP_FIELD_FLAG <> 0 AND SEARCH_VIEW_DEF.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID " +
                " AND SUPP_DICTIONARY.DELETE_FLAG <> -1" +
                " AND (SEARCH_VIEW_PERM.USER_ID = ~UserID~ OR SEARCH_VIEW_PERM.GROUP_ID = ~GroupID~ OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))" +
                " ORDER BY SEARCH_VIEW_DEF.SEQ_NUM ";

                dictParams.Add("ViewID", objExp.viewId.ToString());
                dictParams.Add("UserID", this.userlogin.UserId.ToString());
                dictParams.Add("GroupID", this.userlogin.GroupId.ToString());

                this.BindSuppleBuilderResult(query, strDictResourceValues, dictParams, lstSearchDisplayFields, objSearchRun);
            }
        }

        private void BindSuppleBuilderResult(string query, Dictionary<string, string> strDictResourceValues, Dictionary<string, object> dictParams, List<Field> lstSearchDisplayFields, SearchRun objSearchRun)
        {
            string catName;
            const string searchKey = "srh";

            using (DbReader objReaderSupp = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReaderSupp.Read())
                {
                    Field field = new Field();
                    catName = GetSafeString(objReaderSupp, "USER_PROMPT");
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReaderSupp.GetValue(4)) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    field.Id = "FLDSP" + GetSafeString(objReaderSupp, "FIELD_ID");
                    field.FieldId = GetSafeString(objReaderSupp, "FIELD_ID");
                    field.SeqNum = Convert.ToInt32(objReaderSupp.GetValue("SEQ_NUM"));
                    field.Name = GetSafeString(objReaderSupp, "SYS_FIELD_NAME");
                    field.IsSupp = true;
                    field.FileID = GetSafeString(objReaderSupp, "CODE_FILE_ID");
                    field.MultiSelect = GetSafeString(objReaderSupp, "MULTISELECT");
                    field.Table = GetSafeString(objReaderSupp, "SUPP_TABLE_NAME");
                    field.Text = resourceVal ?? catName;
                    field.FieldType = GetSafeString(objReaderSupp, "FIELD_TYPE");
                    field.ItemType = GetSafeString(objReaderSupp, "ITEM_TYPE");
                    if (!string.IsNullOrEmpty(GetSafeString(objReaderSupp, "IS_REQUIRED")) && objReaderSupp.GetValue("IS_REQUIRED") != DBNull.Value)
                    {
                        field.Required = Convert.ToBoolean(objReaderSupp.GetValue("IS_REQUIRED"));
                    }

                    string fieldLink = GetFormNameOnCatId(objSearchRun) + "|" + field.Table + "|" + field.Name;
                    this.UpdateFieldtypeForSupp(field);
                    Field searchfield = objSearchRun.SearchFields.FirstOrDefault(o => o.FieldLink.ToUpper() == fieldLink.ToUpper());
                    if (searchfield != null)
                    {
                        this.GetSearchfields(field, searchfield);
                    }

                    lstSearchDisplayFields.Add(field);
                }
            }
        }

        private void BindSuppFiledsForDynamicSearch(SearchRun objSearchRun, Dictionary<string, string> strDictResourceValues, List<Field> lstSearchDisplayFields, bool isDynamicSearch, int caseSen)
        {
            StringBuilder query = new StringBuilder();
            query.Append("SELECT DISTINCT SUPP_DICTIONARY.FIELD_ID,");
            query.Append(" SUPP_DICTIONARY.USER_PROMPT,SUPP_DICTIONARY.SUPP_TABLE_NAME,SUPP_DICTIONARY.SYS_FIELD_NAME,SUPP_DICTIONARY.FIELD_TYPE, SUPP_DICTIONARY.IS_PATTERNED, SUPP_DICTIONARY.PATTERN,");
            query.Append(" SUPP_DICTIONARY.CODE_FILE_ID,SUPP_DICTIONARY.MULTISELECT FROM SUPP_DICTIONARY WHERE ");
            query.Append(" SUPP_DICTIONARY.DELETE_FLAG <> -1 ");
            if (caseSen == 1)
            {
                query.Append(" AND UPPER( SUPP_DICTIONARY.SUPP_TABLE_NAME) = ~FTABLE~");
                query.Append(" AND  UPPER(SUPP_DICTIONARY.SYS_FIELD_NAME) =~FNAME~");
            }
            else
            {
                query.Append(" AND  SUPP_DICTIONARY.SUPP_TABLE_NAME = ~FTABLE~");
                query.Append(" AND  SUPP_DICTIONARY.SYS_FIELD_NAME =~FNAME~");
            }

            if (objSearchRun.ViewId == 0 || isDynamicSearch)
            {
                ProcessSuppSearchFields(objSearchRun, query.ToString(), caseSen, strDictResourceValues, lstSearchDisplayFields);
                ProcessSuppDisplayFields(objSearchRun, query.ToString(), caseSen, strDictResourceValues, lstSearchDisplayFields);
            }
        }
        private void ProcessSuppSearchFields(SearchRun objSearchRun, string query, int caseSen, Dictionary<string, string> strDictResourceValues, List<Field> lstSearchDisplayFields)
        {
            Dictionary<string, object> dictParams;
            List<Field> searchfields = objSearchRun.SearchFields;
                foreach (Field searchfield in searchfields)
                {
                    if (!searchfield.IsSupp)
                    {
                        continue;
                    }

                    dictParams = new Dictionary<string, object>();
                    if (caseSen == 1)
                {
                        dictParams.Add("FTABLE", searchfield.Table.ToUpper().ToString());
                        dictParams.Add("FNAME", searchfield.Name.ToUpper().ToString());                        
                    }
                    else
                    {
                        dictParams.Add("FTABLE", searchfield.Table.ToString());
                        dictParams.Add("FNAME", searchfield.Name.ToString());
                    }                    

                    this.GetSuppleResourceSearchfield(query.ToString(), strDictResourceValues, dictParams, searchfield, lstSearchDisplayFields);
                }
        }

        private void ProcessSuppDisplayFields(SearchRun objSearchRun, string query, int caseSen, Dictionary<string, string> strDictResourceValues, List<Field> lstSearchDisplayFields)
        {
            Dictionary<string, object> dictParams;
                foreach (DisplayField displayfield in objSearchRun.DisplayFields)
                {
                    if (!displayfield.IsSupp)
                    {
                        continue;
                    }

                    dictParams = new Dictionary<string, object>();
                    if (caseSen == 1)
                {
                        dictParams.Add("FTABLE", displayfield.Table.ToUpper().ToString());
                        dictParams.Add("FNAME", displayfield.Name.ToUpper().ToString());
                    }
                    else
                    {
                        dictParams.Add("FTABLE", displayfield.Table.ToString());
                        dictParams.Add("FNAME", displayfield.Name.ToString());
                    }
                    this.GetSuppleResourceDisplayField(query.ToString(), strDictResourceValues, dictParams, displayfield, lstSearchDisplayFields);
            }
        }

        private void GetSuppleResourceDisplayField(string query, Dictionary<string, string> strDictResourceValues, Dictionary<string, object> dictParams, DisplayField displayField, List<Field> lstSearchDisplayFields)
        {
            string catName;
            const string searchKey = "srh";
            string displayheader;

            using (DbReader objReaderSupp = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReaderSupp.Read())
                {
                    Field field = new Field();

                    catName = Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME"));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE")) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    displayheader = resourceVal ?? catName;
                    displayheader = displayField.Text ?? displayheader;
                    field.FieldId = Convert.ToString(objReaderSupp.GetValue("FIELD_ID"));
                    field.Id = "FLDSP" + Convert.ToString(objReaderSupp.GetValue("FIELD_ID"));
                    field.Table = Convert.ToString(objReaderSupp.GetValue("SUPP_TABLE_NAME"));
                    field.Name = Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME"));
                    field.SeqNum = displayField.SeqNum;
                    field.IsSupp = true;
                    field.Text = displayheader;
                    field.FieldType = Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE"));
                    field.FileID = Convert.ToString(objReaderSupp.GetValue("CODE_FILE_ID"));
                    field.MultiSelect = Convert.ToString(objReaderSupp.GetValue("MULTISELECT"));
                    field.Pattern = Convert.ToString(objReaderSupp.GetValue("PATTERN"));
                    field.IsPattern = Convert.ToString(objReaderSupp.GetValue("IS_PATTERNED"));
                    field.ItemType = "1";
                    this.UpdateFieldtypeForSupp(field);
                    lstSearchDisplayFields.Add(field);
                }
            }
        }

        private void GetSuppleResourceSearchfield(string query, Dictionary<string, string> strDictResourceValues, Dictionary<string, object> dictParams, Field searchField, List<Field> lstSearchDisplayFields)
        {
            string catName;
            const string searchKey = "srh";
            string displayheader;

            using (DbReader objReaderSupp = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReaderSupp.Read())
                {
                    Field field = new Field();

                    catName = Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME"));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE")) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    displayheader = resourceVal ?? catName;
                    displayheader = searchField.Text ?? displayheader;
                    field.FieldId = Convert.ToString(objReaderSupp.GetValue("FIELD_ID"));
                    field.Id = "FLDSP" + Convert.ToString(objReaderSupp.GetValue("FIELD_ID"));
                    field.Table = Convert.ToString(objReaderSupp.GetValue("SUPP_TABLE_NAME"));
                    field.Name = Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME"));
                    field.SeqNum = searchField.SeqNum;
                    field.IsSupp = true;
                    field.Text = displayheader;
                    field.FieldType = Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE"));
                    field.FileID = Convert.ToString(objReaderSupp.GetValue("CODE_FILE_ID"));
                    field.MultiSelect = Convert.ToString(objReaderSupp.GetValue("MULTISELECT"));
                    field.Pattern = Convert.ToString(objReaderSupp.GetValue("PATTERN"));
                    field.IsPattern = Convert.ToString(objReaderSupp.GetValue("IS_PATTERNED"));
                    field.ItemType = "0";
                    this.UpdateFieldtypeForSupp(field);
                    this.GetSearchfields(field, searchField);
                    lstSearchDisplayFields.Add(field);
                }
            }
        }

        private void GetSearchDisplayFieldsData(dynamic objExp, SearchRender outSearchJson, SearchRun objSearchRun, List<Field> lstSearchDisplayFields)
        {
            int tabIndex = 1;
            outSearchJson.DisplayFields = new List<Field>();
            outSearchJson.SearchFields = new List<Field>();
            SysSettings objSysSettings = new SysSettings(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);

            foreach (Field objField in lstSearchDisplayFields)
            {
                bool displayOnly = objField.ItemType != "0";

                if (objExp.arrRestrictTables != null && ((objExp.isPayAdvanceSearch && objField.Name == "CLAIM_NUMBER") || ((!displayOnly) && (objSearchRun.TableRestrict != string.Empty && objSearchRun.TableRestrict != "-1" && objSearchRun.TableRestrict != "-4" && objSearchRun.TableRestrict != "otherpeople") && ((string.Compare(objSearchRun.FormName, "orghierarchy", true) != 0 || string.Compare(objExp.formName, "customhierarchy", true) != 0) && ((objField.Name == "ENTITY_TABLE_ID" && objExp.arrRestrictTables.Length < 2) || objField.Name == "PRIMARY_POLICY_FLG"))) || (objField.FieldId == string.Empty) || (objField.FieldType == "41")))
                {
                    continue;
                }

                if (!objSysSettings.UseEntityRole && objField.Table == "ENTITY_X_CATEGORY")
                {
                    continue;
                }

                SetSearchJson(displayOnly, objField, outSearchJson, ref tabIndex);
            }
        }

        private void UpdateFieldtypeForSupp(Field fields)
        {
            LocalCache objCache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
            long level;
            switch (Convert.ToUInt64(fields.FieldType))
            {
                case 0: //// Text
                case 10:
                case 12:
                case 13:
                case 18:
                case 19:
                case 42:
                    fields.Type = "text";
                    break;
                case 1:
                    fields.Type = "numeric";
                    break;
                case 2:
                    fields.Type = "currency";
                    fields.CurrencySymbol = CultureInfo.CreateSpecificCulture(CommonFunctions.GetCulture(0, NavFormType.None, this.userlogin.objRiskmasterDatabase.ConnectionString)).NumberFormat.CurrencySymbol;
                    break;
                case 3:
                    fields.Type = "date";
                    break;
                case 4:
                    fields.Type = "time";
                    break;
                case 5:

                    fields.Type = "freecode";
                    fields.CodeTable = objCache.GetTableName(Convert.ToInt32(fields.FileID));
                    fields.Cols = "30";
                    fields.Rows = "5";
                    fields.Label = fields.Text;
                    dynamic params15 = new ExpandoObject();
                    params15.tableName = objCache.GetTableName(Convert.ToInt32(fields.FileID));
                    params15.sFieldName = fields.Name;
                    params15.fieldTitle = string.Empty;
                    params15.desSearch = string.Empty;
                    params15.sFilter = string.Empty;
                    params15.key = "codes";
                    fields.Params = params15;
                    break;
                case 6:
                    string tableCodeTable = objCache.GetTableName(Convert.ToInt32(fields.FileID));
                    fields.CodeTable = tableCodeTable;
                    fields.Type = "codelookuptext";
                    fields.Label = fields.Text;
                    dynamic params4 = new ExpandoObject();
                    params4.tableName = tableCodeTable;
                    params4.sFieldName = fields.Name;
                    params4.fieldTitle = string.Empty;
                    params4.desSearch = string.Empty;
                    params4.sFilter = string.Empty;
                    params4.key = "codes";
                    fields.Params = params4;
                    break;
                case 8:
                    GetFieldsOnLevel(fields, objCache);
                    break;
                case 9:
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookuptext";
                    fields.Label = fields.Text;
                    dynamic params7 = new ExpandoObject();
                    params7.tableName = "STATES";
                    params7.sFieldName = fields.Name;
                    params7.fieldTitle = string.Empty;
                    params7.desSearch = string.Empty;
                    params7.sFilter = string.Empty;
                    params7.key = "codes";
                    fields.Params = params7;
                    break;
                case 11: // search for free text field type in supplementals
                    fields.Type = "textml";
                    fields.Cols = "30";
                    fields.Rows = "5";
                    break;
                case 14: // multicode
                    string tableMulti = objCache.GetTableName(Convert.ToInt32(fields.FileID));
                    fields.CodeTable = tableMulti;
                    fields.Type = "codelookupmultitext";
                    fields.Label = fields.Text;
                    dynamic params11 = new ExpandoObject();
                    params11.tableName = tableMulti;
                    params11.sFieldName = fields.Name;
                    params11.fieldTitle = string.Empty;
                    params11.desSearch = string.Empty;
                    params11.sFilter = string.Empty;
                    params11.key = "codes";
                    fields.Params = params11;
                    break;
                case 15: ////multistate
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookupmultitext";
                    fields.Label = fields.Text;
                    dynamic params12 = new ExpandoObject();
                    params12.tableName = "STATES";
                    params12.sFieldName = fields.Name;
                    params12.fieldTitle = string.Empty;
                    params12.desSearch = string.Empty;
                    params12.sFilter = string.Empty;
                    params12.key = "codes";
                    fields.Params = params12;
                    break;
                case 16: ////multientity
                    fields.Type = "entitylist";
                    fields.Label = fields.Text;
                    dynamic params13 = new ExpandoObject();
                    params13.tableName = fields.Table;
                    params13.sFieldName = fields.Name;
                    params13.fieldTitle = string.Empty;
                    params13.desSearch = string.Empty;
                    params13.sFilter = string.Empty;
                    params13.key = "codes";
                    fields.Params = params13;
                    level = Convert.ToInt64(fields.FileID);
                    string tableCode = objCache.GetTableName(Convert.ToInt32(fields.FileID));
                    if (level == 0)
                    {
                        fields.Level = Convert.ToString(level);
                        fields.TableId = string.Empty;
                    }
                    else if (level >= 1005 && level <= 1012)
                    {
                        fields.Level = Convert.ToString(level);
                    }
                    else
                    {
                        fields.TableId = Convert.ToString(level);
                        if (tableCode != "OTHER_PEOPLE")
                        {
                            fields.TableId = tableCode;
                        }
                    }

                    break;
                case 21:
                    fields.Type = "attachedrecord";
                    break;
                case 22:
                    fields.MultiSelect = Convert.ToString(fields.MultiSelect);
                    fields.Type = fields.MultiSelect != "-1" ? "userlookuptext" : "userlookupmultitext";
                    this.GetFiledsOnGroups(fields);
                    break;
                case 31:
                    fields.Type = "checkbox";
                    break;
                default:
                    fields.Type = string.Empty;
                    break;
            }
        }

        private void GetFiledsOnGroups(Field fields)
        {
            string query;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            query = string.Format("SELECT USER_GROUP_IND FROM SUPP_USERGROUP_DICT WHERE FIELD_ID = {0}", "~FieldID~");
            dictParams.Add("FieldID", fields.FieldId);
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query, dictParams))
            {
                if (objReader.Read())
                {
                    fields.UserGroups = objReader.GetInt32("USER_GROUP_IND").ToString();
                }
            }

            if (fields.UserGroups == "0")
            {
                fields.Group = false;
                fields.User = true;
            }
            else
            {
                fields.Group = true;
                fields.User = false;
            }

            fields.Label = fields.Text;
            dynamic params8 = new ExpandoObject();
            params8.tableName = Convert.ToString(fields.MultiSelect);
            params8.sFieldName = fields.Name;
            params8.fieldTitle = string.Empty;
            params8.desSearch = string.Empty;
            params8.sFilter = string.Empty;
            params8.key = "users";
            fields.Params = params8;
        }

        private void UpdateFieldType(Field fields, string restrictTables, int catId, string[] arrRestrictTables)
        {
            LocalCache objCache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
            long level;
            long curr = Convert.ToInt64(fields.FieldType);
            string query;
            switch (curr)
            {
                case 1:
                    fields.Type = (fields.Name == "TAX_ID") ? "ssn" : "text";
                    break;
                case 2:
                    fields.Type = "currency";
                    fields.CurrencySymbol = CultureInfo.CreateSpecificCulture(CommonFunctions.GetCulture(0, NavFormType.None, this.userlogin.objRiskmasterDatabase.ConnectionString)).NumberFormat.CurrencySymbol;
                    break;
                case 3:
                    fields.Type = "codelookuptext";
                    fields.Label = fields.Text;
                    dynamic params1 = new ExpandoObject();
                    params1.tableName = fields.CodeTable;
                    params1.sFieldName = fields.Name;
                    params1.fieldTitle = string.Empty;
                    params1.desSearch = string.Empty;
                    params1.sFilter = string.Empty;
                    params1.key = "codes";
                    fields.Params = params1;
                    break;
                case 4:
                    fields.Level = "0";
                    fields.Type = "orghlookuptext";
                    fields.Label = fields.Text;
                    dynamic params2 = new ExpandoObject();
                    params2.tableName = "orgh";
                    params2.sFieldName = fields.Name;
                    params2.fieldTitle = string.Empty;
                    params2.desSearch = string.Empty;
                    params2.sFilter = string.Empty;
                    params2.key = "orgh";
                    fields.Params = params2;
                    break;
                case 5: // Flag
                    fields.Type = "checkbox";
                    break;
                case 6: // State
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookuptext";
                    fields.Label = fields.Text;
                    dynamic params3 = new ExpandoObject();
                    params3.tableName = "STATES";
                    params3.sFieldName = fields.Name;
                    params3.fieldTitle = string.Empty;
                    params3.desSearch = string.Empty;
                    params3.sFilter = string.Empty;
                    params3.key = "codes";
                    fields.Params = params3;
                    break;
                case 7: // Date
                    fields.Type = "date";
                    break;
                case 9: // Glossary
                    fields.Type = "tablelist";
                    List<TableValue> lstTableValues = new List<TableValue>();
                    query = GetQueryOnRestrictTables(restrictTables, arrRestrictTables, catId, fields);
                    using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query))
                    {
                        while (objReader.Read())
                        {
                            TableValue tablevalues = new TableValue();

                            tablevalues.TableId = objReader.GetValue(0).ToString();
                            tablevalues.TableIdText = objReader.GetValue(1).ToString();

                            lstTableValues.Add(tablevalues);
                        }

                        fields.TableValues = lstTableValues;
                    }

                    break;
                case 10: // Free Text (memo)
                    fields.Type = "textml";
                    fields.Cols = "30";
                    fields.Rows = "5";
                    fields.SubTable = fields.CodeTable;
                    break;
                case 11: // Number
                    fields.Type = "numeric";
                    break;
                case 14:
                    fields.Type = "codelookupmultitext";
                    fields.Label = fields.Text;
                    dynamic params5 = new ExpandoObject();
                    params5.tableName = fields.CodeTable;
                    params5.sFieldName = fields.Name;
                    params5.fieldTitle = string.Empty;
                    params5.desSearch = string.Empty;
                    params5.sFilter = string.Empty;
                    params5.key = "codes";
                    fields.Params = params5;
                    break;
                case 15: // multistate
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookupmultitext";
                    fields.Label = fields.Text;
                    dynamic params6 = new ExpandoObject();
                    params6.tableName = "STATES";
                    params6.sFieldName = fields.Name;
                    params6.fieldTitle = string.Empty;
                    params6.desSearch = string.Empty;
                    params6.sFilter = string.Empty;
                    params6.key = "codes";
                    fields.Params = params6;
                    break;
                case 16: ////multientity
                    fields.Type = "entitylist";
                    fields.Label = fields.Text;
                    dynamic params13 = new ExpandoObject();
                    params13.tableName = fields.Table;
                    params13.sFieldName = fields.Name;
                    params13.fieldTitle = string.Empty;
                    params13.desSearch = string.Empty;
                    params13.sFilter = string.Empty;
                    params13.key = "codes";
                    fields.Params = params13;
                    level = Convert.ToInt64(fields.ItemType);
                    string tableCode = objCache.GetTableName(Convert.ToInt32(fields.ItemType));
                    if (level == 0)
                    {
                        fields.Level = Convert.ToString(level);
                        fields.TableId = string.Empty;
                    }
                    else if (level >= 1005 && level <= 1012)
                    {
                        fields.Level = Convert.ToString(level);
                    }
                    else
                    {
                        fields.TableId = Convert.ToString(level);
                        if (tableCode != "OTHER_PEOPLE")
                        {
                            fields.TableId = tableCode;
                        }
                    }

                    break;
                case 18: // Float
                    fields.Type = "double";
                    break;
                case 21: // attached record
                    fields.Type = "attachedrecord";
                    break;
                case 35: // time
                    fields.Type = "time";
                    break;
                case 31: ////check Box
                    fields.Type = "checkbox";
                    break;
            }
        }

        private void BindDynamicSearchQueryFields(SearchRun objSearchRun, List<Field> lstSearchDisplayFields, dynamic objExp, int caseSen)
        {
            int iseq = 1;
            Dictionary<string, object> dictParams;
            StringBuilder query = new StringBuilder();
            foreach (Field searchfield in objSearchRun.SearchFields)
            {
                searchfield.SeqNum = iseq++;
                if (!string.IsNullOrEmpty(searchfield.FieldLink))
                {
                    string[] sFieldLink = searchfield.FieldLink.Split("|");
                    if (sFieldLink.Length > 0)
                    {
                        searchfield.Table = sFieldLink[1];
                        searchfield.Name = sFieldLink[2];
                    }
                }

                searchfield.IsSupp = searchfield.Table.Contains("_SUPP");

                if (searchfield.IsSupp)
                {
                    continue;
                }

                query.Length = 0;
                dictParams = new Dictionary<string, object>();
                query.Append("SELECT DISTINCT SEARCH_DICTIONARY.FIELD_ID,");
                query.Append(" SEARCH_DICTIONARY.FIELD_DESC,SEARCH_DICTIONARY.FIELD_NAME,SEARCH_DICTIONARY.FIELD_TABLE,SEARCH_DICTIONARY.FIELD_TYPE,");
                query.Append(" SEARCH_DICTIONARY.OPT_MASK, SEARCH_DICTIONARY.CODE_TABLE,");
                query.Append(" SEARCH_DICTIONARY.DISPLAY_CAT FROM SEARCH_DICTIONARY");
                query.Append(" WHERE ");
                query.Append("  SEARCH_DICTIONARY.FIELD_TYPE <> 8");
                query.AppendFormat(" AND  SEARCH_DICTIONARY.CAT_ID = {0} ", "~CATID~");
                if (caseSen == 1)
                {
                    query.AppendFormat(" AND  UPPER(SEARCH_DICTIONARY.FIELD_NAME) = {0} ", "~FNAME~");
                    query.AppendFormat(" AND  UPPER(SEARCH_DICTIONARY.FIELD_TABLE) = {0} ", "~FTABLE~");
                }
                else
                {
                    query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_NAME = {0} ", "~FNAME~");
                    query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_TABLE = {0} ", "~FTABLE~");
                }

                dictParams.Add("CATID", objExp.catId.ToString());
                dictParams.Add("FNAME", searchfield.Name.ToString());
                dictParams.Add("FTABLE", searchfield.Table.ToString());
                using DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams);

                while (objReader.Read())
                {
                    Field field = new Field();
                    field.Text = GetSafeString(objReader, "FIELD_DESC");
                    field.FieldId = GetSafeString(objReader, "FIELD_ID");
                    field.Id = "FLD" + GetSafeString(objReader, "FIELD_ID");
                    field.SeqNum = searchfield.SeqNum;
                    field.Name = GetSafeString(objReader, "FIELD_NAME");
                    field.Table = GetSafeString(objReader, "FIELD_TABLE");
                    field.FieldType = GetSafeString(objReader, "FIELD_TYPE");
                    field.CodeTable = GetSafeString(objReader, "CODE_TABLE");
                    field.Mask = GetSafeString(objReader, "OPT_MASK");
                    field.FieldLink = searchfield.FieldLink;
                    field.ItemType = "0";
                    this.UpdateFieldType(field, objExp.restrictTables, objExp.catId, objExp.arrRestrictTables);
                    this.GetSearchfields(field, searchfield);
                    lstSearchDisplayFields.Add(field);
                }
            }
        }

        private void GetSearchfields(Field objField, Field inputField)
        {
            if (!string.IsNullOrEmpty(inputField.FieldLink))
            {
                string[] sFieldLink = inputField.FieldLink.Split("|");
                if (sFieldLink.Length > 0)
                {
                    inputField.Table = sFieldLink[1];
                    inputField.Name = sFieldLink[2];
                }
            }

            objField.SearchInputValue = inputField.SearchInputValue;
            objField.SearchInputArray = inputField.SearchInputArray;
            objField.FieldLink = inputField.FieldLink;
            objField.Text = string.IsNullOrEmpty(inputField.Text) ? objField.Text : inputField.Text;
            objField.Operation = inputField.Operation;
            objField.StartCurrency = inputField.StartCurrency;
            objField.EndCurrency = inputField.EndCurrency;
            objField.StartDate = inputField.StartDate;
            objField.StartTime = inputField.StartTime;
            objField.EndDate = inputField.EndDate;
            objField.EndTime = inputField.EndTime;
            objField.CodeValues = inputField.CodeValues;
            objField.CodeIDValues = inputField.CodeIDValues;
            this.SetCodeValues(objField);
            objField.ShortCode = inputField.ShortCode;
            objField.TableID = inputField.TableID;
            objField.TableValues = inputField.TableValues;
            objField.FirstName = inputField.FirstName;
        }

        private void BindDynamicSearchDisplayFields(SearchRun objSearchRun, List<Field> lstSearchDisplayFields, dynamic objExp, int caseSen)
        {
            int iseq = 1;
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> dictParams;
            foreach (DisplayField displayfield in objSearchRun.DisplayFields)
            {
                if (!string.IsNullOrEmpty(displayfield.FieldLink))
                {
                    displayfield.SeqNum = iseq++;
                    string[] sFieldLink = displayfield.FieldLink.Split("|");
                    if (sFieldLink.Length > 0)
                    {
                        displayfield.Table = sFieldLink[1];
                        displayfield.Name = sFieldLink[2];
                    }
                }

                displayfield.IsSupp = displayfield.Table.Contains("_SUPP");

                if (displayfield.IsSupp)
                {
                    continue;
                }

                query.Length = 0;
                dictParams = new Dictionary<string, object>();
                query.Append("SELECT DISTINCT SEARCH_DICTIONARY.FIELD_ID,");
                query.Append(" SEARCH_DICTIONARY.FIELD_DESC,SEARCH_DICTIONARY.FIELD_NAME,SEARCH_DICTIONARY.FIELD_TABLE,SEARCH_DICTIONARY.FIELD_TYPE,");
                query.Append(" SEARCH_DICTIONARY.OPT_MASK, SEARCH_DICTIONARY.CODE_TABLE,");
                query.Append(" SEARCH_DICTIONARY.DISPLAY_CAT FROM SEARCH_DICTIONARY");
                query.Append(" WHERE ");
                query.Append("  SEARCH_DICTIONARY.FIELD_TYPE <> 8");
                query.Append(" AND  SEARCH_DICTIONARY.CAT_ID = ~CATID~");

                query = (caseSen == 1) ? query.Append(" AND  UPPER(SEARCH_DICTIONARY.FIELD_NAME)  = ~FNAME~  AND  UPPER(SEARCH_DICTIONARY.FIELD_TABLE) =  ~FTABLE~") : query.Append(" AND  SEARCH_DICTIONARY.FIELD_NAME = ~FNAME~  AND  SEARCH_DICTIONARY.FIELD_TABLE =  ~FTABLE~");

                dictParams.Add("CATID", objExp.catId.ToString());
                dictParams.Add("FNAME", displayfield.Name.ToString());
                dictParams.Add("FTABLE", displayfield.Table.ToString());

                using DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams);
                if (objReader.Read())
                {
                    Field field = new Field();
                    var catName = GetSafeString(objReader, "FIELD_DESC");
                    catName = string.IsNullOrEmpty(displayfield.Text) ? catName : displayfield.Text;
                    field.Text = catName;
                    field.FieldId = GetSafeString(objReader, "FIELD_ID");
                    field.Id = "FLD" + GetSafeString(objReader, "FIELD_ID");
                    field.SeqNum = displayfield.SeqNum;
                    field.Name = GetSafeString(objReader, "FIELD_NAME");
                    field.Table = GetSafeString(objReader, "FIELD_TABLE");
                    field.FieldType = GetSafeString(objReader, "FIELD_TYPE");
                    field.CodeTable = GetSafeString(objReader, "CODE_TABLE");
                    field.Mask = GetSafeString(objReader, "OPT_MASK");
                    field.ItemType = "1";
                    field.FieldLink = displayfield.FieldLink;
                    this.UpdateFieldType(field, objExp.restrictTables, objExp.catId, objExp.arrRestrictTables);
                    lstSearchDisplayFields.Add(field);
                }
            }
        }

        private void BindSearchFields(Dictionary<string, string> strDictResourceValues, dynamic objExp, List<Field> lstSearchDisplayFields, SearchRun objSearchRun)
        {
            StringBuilder query;
            query = this.GetQueryForSearchViewDef(objExp.viewId, out Dictionary<string, object> dictParams);

            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    Field field = new Field();

                    string searchKey = string.Empty;
                    string catName = GetSafeString(objReader, "FIELD_DESC");
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + GetSafeString(objReader, "DISPLAY_CAT") + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    field.Id = "FLD" + GetSafeString(objReader, "FIELD_ID");
                    field.FieldId = GetSafeString(objReader, "FIELD_ID");
                    field.SeqNum = Convert.ToInt32(objReader.GetValue("SEQ_NUM"));
                    field.Text = resourceVal ?? GetSafeString(objReader, "FIELD_DESC");
                    field.Name = GetSafeString(objReader, "FIELD_NAME");
                    field.Table = GetSafeString(objReader, "FIELD_TABLE");
                    if (GetSafeString(objReader, "QUERY_FIELD_TYPE") == "0" || GetSafeString(objReader, "QUERY_FIELD_TYPE") == string.Empty)
                    {
                        field.FieldType = GetSafeString(objReader, "FIELD_TYPE");
                    }
                    else
                    {
                        field.FieldType = GetSafeString(objReader, "QUERY_FIELD_TYPE");
                    }

                    field.Mask = GetSafeString(objReader, "OPT_MASK");
                    field.CodeTable = GetSafeString(objReader, "CODE_TABLE");
                    field.ItemType = GetSafeString(objReader, "ITEM_TYPE");

                    if (!string.IsNullOrEmpty(GetSafeString(objReader, "IS_REQUIRED")) && objReader.GetValue("IS_REQUIRED") != DBNull.Value)
                    {
                        field.Required = Convert.ToBoolean(objReader.GetValue("IS_REQUIRED"));
                    }

                    string fieldLink = GetFormNameOnCatId(objSearchRun) + "|" + field.Table + "|" + field.Name;
                    this.UpdateFieldType(field, objExp.restrictTables, objExp.catId, objExp.arrRestrictTables);
                    Field searchfield = objSearchRun.SearchFields.FirstOrDefault(o => o.FieldLink.ToUpper() == fieldLink.ToUpper());
                    if (searchfield != null)
                    {
                        this.GetSearchfields(field, searchfield);
                    }

                    lstSearchDisplayFields.Add(field);
                }

                // Form Specific Entity List for Entity Role On
                SysSettings objSysSettings = new SysSettings(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
                if ((objSearchRun.FormName.ToUpper().Equals("ADJUSTERS") || objSearchRun.FormName.ToUpper().Equals("CLAIM_ADMIN_TPA") || objSearchRun.FormName.ToUpper().Equals("WC_DEF_CLAIM_ADMIN") || objSearchRun.FormName.ToUpper().Equals("INSURERS") || objSearchRun.FormName.ToUpper().Equals("DEFAULT_PARENT") || objSearchRun.FormName.ToUpper().Equals("TAX_ENTITY")) && objSysSettings.UseEntityRole)
                {
                    this.GetCategoryCodeId(objSearchRun.FormName, objSearchRun, lstSearchDisplayFields, out string shortCode);
                }
            }
        }

        private void CreateCategory(List<Field> lstSearchDisplayFields, string[] systemCodes, Field objEField, string shortCode)
        {
            if (objEField != null)
            {
                objEField.Operation = "=";
                SetCodes(systemCodes, objEField, shortCode);
                objEField.FieldType = "3";
                this.SetCodeValues(objEField);
            }
            else
            {
                lstSearchDisplayFields.Add(this.GetCategoryFieldForEron(systemCodes, shortCode));
            }
        }

        private void GetCategoryCodeId(string tableName, SearchRun objSearchRun, List<Field> lstSearchDisplayFields, out string shortCode)
        {
            StringBuilder codeIds = new StringBuilder();
            string sql = $"SELECT ct.SHORT_CODE FROM CODES_TEXT ct JOIN CODES c ON c.CODE_ID = ct.CODE_ID JOIN GLOSSARY g ON g.TABLE_ID = c.TABLE_ID WHERE ct.CODE_DESC = '{tableName}' AND g.SYSTEM_TABLE_NAME = 'ER_CATEGORY' AND c.DELETED_FLAG = 0";
            shortCode = string.Empty;
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, sql))
            {
                if (objReader.Read())
                {
                    shortCode = Convert.ToString(objReader.GetValue("SHORT_CODE"));
                }
            }

            if (!string.IsNullOrEmpty(shortCode))
            {
                sql = $"SELECT C.CODE_ID FROM CODES C INNER JOIN CODES D ON C.RELATED_CODE_ID = D.CODE_ID INNER JOIN GLOSSARY G ON D.TABLE_ID = G.TABLE_ID WHERE G.SYSTEM_TABLE_NAME = 'ER_CATEGORY' AND D.SHORT_CODE = '{shortCode}' AND c.DELETED_FLAG = 0 ";
                using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, sql))
                {
                    while (objReader.Read())
                    {
                        if (string.IsNullOrEmpty(codeIds.ToString()))
                        {
                            codeIds.Append(Convert.ToString(objReader.GetValue("CODE_ID")));
                        }
                        else
                        {
                            codeIds.Append("," + Convert.ToString(objReader.GetValue("CODE_ID")));
                        }
                    }
                }
            }

            if (codeIds.Length == 0)
            {
                if (!objSearchRun.IsForGridState)
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Claims.CatergoryNotConfigured.Error", this.userlogin.ClientId), tableName));
                }
            }
            else
            {
                string[] systemCodes = codeIds.ToString().Split(',');
                Field objEField = lstSearchDisplayFields.FirstOrDefault(e => e.Table == "ENTITY_X_CATEGORY" && e.Name == "CODE_ID");
                this.CreateCategory(lstSearchDisplayFields, systemCodes, objEField, shortCode);
            }
        }

        private Field GetCategoryFieldForEron(string[] systemCodes, string shortCode)
        {
            Field objField = new Field();
            objField.CodeTable = "ER_USER_CATEGORY";
            objField.ItemType = "0";
            objField.Id = "0";
            objField.CodeValues = new List<CodeValue>();
            SetCodes(systemCodes, objField, shortCode);
            objField.FieldType = "3";
            this.SetCodeValues(objField);
            objField.FieldDescription = "People/Entity Search->ENTTITY CATEGORY->Entity/People Info->Category";
            objField.Name = "CODE_ID";
            objField.Operation = "=";
            objField.Table = "ENTITY_X_CATEGORY";
            objField.Text = "Category";
            objField.Type = "codelookuptext";
            return objField;
        }

        /// <summary>
        /// Gets the best search.
        /// </summary>
        /// <param name="searchCat">The search cat.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="groupId">The group identifier.</param>
        /// <param name="needDefaultEntitySearch">if set to <c>true</c> [need default entity search].</param>
        /// <returns>View Id.</returns>
        private int GetBestSearch(string searchCat, int userId, int groupId, bool needDefaultEntitySearch = true)
        {
            int returnValue = 0;
            int catId;
            StringBuilder query;
            Dictionary<string, object> dictParams;
            switch (searchCat.ToLower())
            {
                case "claimgc": // Claim search
                case "claimwc":
                case "claimva":
                case "claimdi":
                case "claim":
                case "claimlc":
                case "claimhc":
                    catId = 1;
                    break;
                case "event": // Event search
                    catId = 2;
                    break;
                case "piemployee":
                case "employee": // employee search
                case "employee.lastname":
                case "employees":
                    catId = 3;
                    break;
                case "entity":
                case "people":
                case "entitymaint":
                    catId = 4;
                    break;
                case "vehicle": // vehicle search
                    catId = 5;
                    break;
                case "policy": // policy search
                    catId = 6;
                    break;
                case "funds":
                case "payment": // payment search
                    catId = 7;
                    break;
                case "pipatient":
                case "patient": // patient search
                    catId = 8;
                    break;
                case "piphysician":
                case "physician": // physician search
                    catId = 9;
                    break;
                case "pimedstaff":
                case "medstaff": // medstaff search
                case "staff":
                    catId = 10;
                    break;
                case "adm":
                case "at":
                    catId = 20;
                    break;
                case "dp":
                case "plan":
                case "displan": // Adding "displan" to execute "Return to Search" in case of Disability Plan
                    catId = 11;
                    break;
                case "policyenh":
                case "policyenhal":
                case "policyenhgl":
                case "policyenhpc":
                case "policyenhwc":
                case "policybilling":
                    catId = 21;
                    break;
                case "leaveplan":
                    catId = 23;
                    break;
                case "admintracking":
                    catId = 20;
                    break;

                case "propertyunit":
                    catId = 12;
                    break;
                case "diary":
                    catId = 13;
                    break;
                case "catastrophe":
                    catId = 24;
                    break;
                case "driver":
                    catId = 25;
                    break;
                case "address":
                    catId = 26;
                    break;
                case "orghierarchy":
                    catId = 27;
                    break;
                case "customhierarchy":
                    catId = 28;
                    break;
                case "clientprog":
                    catId = Convert.ToInt32(ConstGlobals.CLIENTPROGRAMSEARCH);
                    break;
                case "bankaccount":
                    catId = Convert.ToInt32(ConstGlobals.BANKACCOUNTSEARCH);
                    break;
                default:
                    catId = 4; // Changing the default search from admin tracking to standard entity search
                    break;
            }

            XmlDocument objPrefXml;
            XmlElement objElem;
            objPrefXml = this.GetUserPrefNode(userId);
            if (objPrefXml != null && needDefaultEntitySearch)
            {
                objElem = (XmlElement)objPrefXml.SelectSingleNode("//SearchDefault");
                if (objElem != null && objElem.GetAttribute("Cat_" + catId.ToString()) != string.Empty)
                {
                    returnValue = Convert.ToInt32(objElem.GetAttribute("Cat_" + catId.ToString()));
                    query = new StringBuilder();
                    query.Append("SELECT * FROM SEARCH_VIEW WHERE VIEW_ID = ");
                    query.Append(returnValue);
                    using DbReader objRdr = DbFactory.GetDbReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString());
                    if (objRdr.Read())
                    {
                        return returnValue;
                    }
                }
            }

            query = new StringBuilder();
            dictParams = new Dictionary<string, object>();
            query.Append("SELECT SEARCH_VIEW.VIEW_ID FROM SEARCH_VIEW,SEARCH_VIEW_PERM ");
            query.AppendFormat(" WHERE SEARCH_VIEW.CAT_ID ={0} ", "~CatID~");
            query.Append(" AND SEARCH_VIEW.VIEW_ID = SEARCH_VIEW_PERM.VIEW_ID");
            query.AppendFormat(" AND (SEARCH_VIEW_PERM.USER_ID = {0}", "~UserId~");
            query.AppendFormat(" OR SEARCH_VIEW_PERM.GROUP_ID =  {0}", "~GroupId~");
            query.Append(" OR (SEARCH_VIEW_PERM.USER_ID = 0 AND SEARCH_VIEW_PERM.GROUP_ID = 0))");
            query.Append(" ORDER BY SEARCH_VIEW.VIEW_ID ");
            dictParams.Add("CatID", catId.ToString());
            dictParams.Add("UserId", userId.ToString());
            dictParams.Add("GroupId", groupId.ToString());
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    if (Convert.ToInt32(objReader.GetValue(0).ToString()) >= 1)
                    {
                        returnValue = Convert.ToInt32(objReader.GetValue(0).ToString());
                        break;
                    }
                }
            }

            return returnValue;
        }

        private int GetSearchViewID(string formName, int searchViewId, bool isPayAdvanceSearch, ref bool bestSearchDone)
        {
            int viewId;
            if (formName != string.Empty && searchViewId == -1)
            {
                if (isPayAdvanceSearch)
                {
                    viewId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.userlogin.objRiskmasterDatabase.ConnectionString, "SELECT VIEW_ID FROM SEARCH_VIEW WHERE VIEW_NAME = 'Transaction History Search' AND CAT_ID = 7"), this.userlogin.ClientId);

                    if (viewId <= 0)
                    {
                        viewId = this.GetBestSearch(formName, this.userlogin.UserId, this.userlogin.GroupId);
                        bestSearchDone = true;
                    }
                }
                else
                {
                    viewId = this.GetBestSearch(formName, this.userlogin.UserId, this.userlogin.GroupId);
                    bestSearchDone = true;
                }
            }
            else
            {
                viewId = searchViewId;
            }

            return viewId;
        }

        /// <summary>
        /// Gets the user preference node.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>User ID.</returns>
        private XmlDocument GetUserPrefNode(int userId)
        {
            StringBuilder sql;
            XmlDocument objPrefXml = null;
            string xml;
            Dictionary<string, object> dictParams;
            dictParams = new Dictionary<string, object>();
            sql = new StringBuilder();
            sql.AppendFormat("SELECT PREF_XML FROM USER_PREF_XML WHERE USER_ID = {0}", "~UserId~");
            dictParams.Add("UserId", userId.ToString());
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, sql.ToString(), dictParams))
            {
                if (objReader.Read() && ((Convert.ToString(objReader.GetValue("PREF_XML")) != null) || (Convert.ToString(objReader.GetValue("PREF_XML")) != string.Empty) || objReader.GetValue("PREF_XML") != System.DBNull.Value))
                {
                    objPrefXml = new XmlDocument();
                    xml = Convert.ToString(objReader.GetValue("PREF_XML"));
                    objReader.Close();
                    objPrefXml.LoadXml(xml);
                }
            }

            return objPrefXml;
        }
    }
}