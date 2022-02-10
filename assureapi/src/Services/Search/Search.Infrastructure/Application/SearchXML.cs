// <copyright file="SearchXML.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Dynamic;
    using System.Globalization;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Xml;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.Extensions.Configuration;
    using Search.API.Helpers;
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
        /// <param name="isPayAdvanceSearch">The is from payment advance search.</param>
        public void GetSearchJson(SearchRender outSearchJson, SearchRun objSearchRun, bool isPayAdvanceSearch = false)
        {
            bool bestSearchDone = false;
            int viewId = 0;
            int catId = 0;
            int count = 0;
            int countDict = 0;
            int countSupp = 0;
            int finalCount = 0;
            string soundex = string.Empty;
            string viewName;
            string admTable;
            string defaultChkboxValue;
            string query;
            string searchDict = string.Empty;
            string searchSupp = string.Empty;
            string[] arrTableDict = null;
            string[] arrTableSupp = null;
            string[] arrRestrictTables = null;
            string restrictTables;
            List<object> lstviews = new List<object>();
            StringBuilder objDictBuild;
            DataTable objDataTable;
            Dictionary<string, object> dictParams;
            Dictionary<string, string> strDictParams = new Dictionary<string, string>();
            Dictionary<string, string> strDictResourceValues = new Dictionary<string, string>();
            int languageCode;
            bool bisDynamicSearch = false;
            string[] arrTableDictVal = null;
            string[] arrTableSuppVal = null;
            outSearchJson.PageId = "255";
            outSearchJson.Id = viewId.ToString();
            outSearchJson.DsnId = this.DsnId.ToString();
            outSearchJson.SearchName = this.GetSearchName(objSearchRun.FormName);

            restrictTables = this.GetRestrictTableData(objSearchRun.TableRestrict, ref arrRestrictTables);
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

            objDictBuild = new StringBuilder();
            this.SetDictBuild(bisDynamicSearch, objSearchRun, ref objDictBuild, viewId, catId, strDictResourceValues);
            if (objDictBuild.Length > 0)
            {
                objDictBuild.Remove(objDictBuild.Length - 1, 1);
                searchDict = objDictBuild.ToString();
            }

            objDictBuild = this.GetSuppleCollection(bisDynamicSearch, objSearchRun, strDictResourceValues, viewId);

            if (objDictBuild.Length > 0)
            {
                objDictBuild.Remove(objDictBuild.Length - 1, 1);
                searchSupp = objDictBuild.ToString();
            }

            objDictBuild.Remove(0, objDictBuild.Length);
            if (searchDict != string.Empty)
            {
                arrTableDict = searchDict.Split('^');
                countDict = arrTableDict.Length;
            }

            if (searchSupp != string.Empty)
            {
                arrTableSupp = searchSupp.Split('^');
                countSupp = arrTableSupp.Length;
            }

            this.SetfinalCount(countDict, ref finalCount, countSupp);
            objDataTable = new DataTable();
            objDataTable.Columns.Add("Content");

            dynamic objExp = new ExpandoObject();
            objExp.arrTableDictVal = arrTableDictVal;
            objExp.dictionarySearch = 0;
            objExp.arrTableDictVal = arrTableDictVal;
            objExp.finalCount = finalCount;
            objExp.arrTableSupp = arrTableSupp;
            objExp.supplementalSearch = 0;
            objExp.arrTableSuppVal = arrTableSuppVal;
            objExp.arrTableDict = arrTableDict;

            for (int cnt = 0; cnt < finalCount; cnt++)
            {
                this.GetTableDictSuppleData(objExp);

                this.BindDataRow(ref cnt, objExp, objDataTable);
            }

            objExp.isPayAdvanceSearch = isPayAdvanceSearch;
            objExp.restrictTables = restrictTables;
            objExp.arrRestrictTables = arrRestrictTables;
            this.GetSearchDisplayFieldsData(objDataTable, objExp, catId, outSearchJson, objSearchRun);
            outSearchJson.Soundex = "0";
            outSearchJson.Views = lstviews;
            outSearchJson.Soundex = soundex;
        }

        private void SetDictBuild(bool bisDynamicSearch, SearchRun objSearchRun, ref StringBuilder objDictBuild, int viewId, int catId, Dictionary<string, string> strDictResourceValues)
        {
            if (bisDynamicSearch)
            {
                objDictBuild.Append(this.BindDynamicSearchQueryFields(objSearchRun.SearchFields, strDictResourceValues, catId, viewId).ToString());
                objDictBuild.Append(this.BindDynamicSearchDisplayFields(objSearchRun.DisplayFields, strDictResourceValues, catId, viewId).ToString());
            }
            else
            {
                objDictBuild.Append(this.BindSearchFields(viewId, strDictResourceValues).ToString());
            }
        }

        private void SetfinalCount(int countDict, ref int finalCount, int countSupp)
        {
            if (countDict >= 1)
            {
                finalCount = countDict;
            }

            if (countSupp >= 1)
            {
                finalCount += countSupp;
            }
        }

        private string GetRestrictTableData(string tableRestrict, ref string[] arrRestrictTables)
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

        private void GetTableDictSuppleData(dynamic objExp)
        {
            if (objExp.arrTableDict != null)
            {
                if (objExp.dictionarySearch <= objExp.arrTableDict.Length - 1)
                {
                    objExp.arrTableDictVal = objExp.arrTableDict[objExp.dictionarySearch].Split('~');
                }
                else
                {
                    objExp.arrTableDictVal[1] = objExp.finalCount.ToString();
                }
            }

            if (objExp.arrTableSupp != null)
            {
                if (objExp.supplementalSearch <= objExp.arrTableSupp.Length - 1)
                {
                    objExp.arrTableSuppVal = objExp.arrTableSupp[objExp.supplementalSearch].Split('~');
                }
                else
                {
                    objExp.arrTableSuppVal[1] = objExp.finalCount.ToString();
                }
            }
        }

        private void BindDataRow(ref int cnt, dynamic objExp, DataTable objDataTable)
        {
            DataRow objDRSearchCombi;
            if (objExp.arrTableDictVal != null && objExp.arrTableSuppVal != null)
            {
                if (Convert.ToInt32(objExp.arrTableDictVal[1]) == Convert.ToInt32(objExp.arrTableSuppVal[1]))
                {
                    objDRSearchCombi = objDataTable.NewRow();
                    objDRSearchCombi["Content"] = objExp.arrTableDict[objExp.dictionarySearch];
                    objDataTable.Rows.Add(objDRSearchCombi);
                    objDRSearchCombi = objDataTable.NewRow();
                    objDRSearchCombi["Content"] = objExp.arrTableSupp[objExp.supplementalSearch];
                    objDataTable.Rows.Add(objDRSearchCombi);
                    objExp.dictionarySearch++;
                    objExp.supplementalSearch++;
                    cnt++;
                }
                else if (Convert.ToInt32(objExp.arrTableDictVal[1]) < Convert.ToInt32(objExp.arrTableSuppVal[1]))
                {
                    objDRSearchCombi = objDataTable.NewRow();
                    objDRSearchCombi["Content"] = objExp.arrTableDict[objExp.dictionarySearch];
                    objDataTable.Rows.Add(objDRSearchCombi);
                    objExp.dictionarySearch++;
                }
                else if (Convert.ToInt32(objExp.arrTableDictVal[1]) > Convert.ToInt32(objExp.arrTableSuppVal[1]))
                {
                    objDRSearchCombi = objDataTable.NewRow();
                    objDRSearchCombi["Content"] = objExp.arrTableSupp[objExp.supplementalSearch];
                    objDataTable.Rows.Add(objDRSearchCombi);
                    objExp.supplementalSearch++;
                }
            }
            else if (objExp.arrTableDictVal != null)
            {
                objDRSearchCombi = objDataTable.NewRow();
                objDRSearchCombi["Content"] = objExp.arrTableDict[objExp.dictionarySearch];
                objDataTable.Rows.Add(objDRSearchCombi);
                objExp.dictionarySearch++;
            }
            else if (objExp.arrTableSuppVal != null)
            {
                objDRSearchCombi = objDataTable.NewRow();
                objDRSearchCombi["Content"] = objExp.arrTableSupp[objExp.supplementalSearch];
                objDataTable.Rows.Add(objDRSearchCombi);
                objExp.supplementalSearch++;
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

        private StringBuilder GetSuppleCollection(bool bisSystemSearch, SearchRun objSearchRun, Dictionary<string, string> strDictResourceValues, int viewId)
        {
            StringBuilder objDictBuild = new StringBuilder();
            string query;
            Dictionary<string, object> dictParams;

            if (bisSystemSearch)
            {
                objDictBuild = this.BindSuppFiledsForDynamicSearch(objSearchRun, strDictResourceValues, bisSystemSearch);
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

                dictParams.Add("ViewID", viewId.ToString());
                dictParams.Add("UserID", this.userlogin.UserId.ToString());
                dictParams.Add("GroupID", this.userlogin.GroupId.ToString());

                objDictBuild = this.BindSuppleBuilderResult(query, strDictResourceValues, dictParams, objDictBuild);
            }

            return objDictBuild;
        }

        private StringBuilder BindSuppleBuilderResult(string query, Dictionary<string, string> strDictResourceValues, Dictionary<string, object> dictParams, StringBuilder objDictBuild)
        {
            string catName;
            const string searchKey = "srh";
            using (DbReader objReaderSupp = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReaderSupp.Read())
                {
                    catName = Convert.ToString(objReaderSupp.GetValue(3));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReaderSupp.GetValue(4)) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    objDictBuild.Append(Convert.ToString(objReaderSupp.GetValue(0)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(1)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(2)) + "~" +
                            (resourceVal ?? catName) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(4)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(5)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(6)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(7)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(8)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(9)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(10)) + "~" +
                            Convert.ToString(objReaderSupp.GetValue(11)) + "~");
                    if (Convert.ToString(objReaderSupp.GetValue(12)) != null && objReaderSupp.GetValue(12) != DBNull.Value)
                    {
                        objDictBuild.Append(Convert.ToString(objReaderSupp.GetValue(12)) + "~" + "^");
                    }
                    else
                    {
                        objDictBuild.Append("^");
                    }
                }
            }

            return objDictBuild;
        }

        private StringBuilder BindSuppFiledsForDynamicSearch(SearchRun objSearchRun, Dictionary<string, string> strDictResourceValues, bool isDynamicSearch)
        {
            string query;
            StringBuilder objDictBuild = new StringBuilder();
            Dictionary<string, object> dictParams;
            List<Field> searchfields = objSearchRun.SearchFields;
            query = "SELECT DISTINCT SUPP_DICTIONARY.FIELD_ID," +
                " SUPP_DICTIONARY.USER_PROMPT,SUPP_DICTIONARY.SUPP_TABLE_NAME,SUPP_DICTIONARY.SYS_FIELD_NAME,SUPP_DICTIONARY.FIELD_TYPE, SUPP_DICTIONARY.IS_PATTERNED, SUPP_DICTIONARY.PATTERN," +
                " SUPP_DICTIONARY.CODE_FILE_ID,SUPP_DICTIONARY.MULTISELECT FROM SUPP_DICTIONARY WHERE " +
                " SUPP_DICTIONARY.DELETE_FLAG <> -1 " +
                " AND  SUPP_DICTIONARY.SUPP_TABLE_NAME = ~FTABLE~" +
                " AND  SUPP_DICTIONARY.SYS_FIELD_NAME =~FNAME~";
            if (objSearchRun.ViewId == 0 || isDynamicSearch)
            {
                foreach (Field searchfield in searchfields)
                {
                    if (!searchfield.IsSupp)
                    {
                        continue;
                    }

                    dictParams = new Dictionary<string, object>
                {
                    { "FTABLE", searchfield.Table.ToString() },
                    { "FNAME", searchfield.Name.ToString() },
                };

                    objDictBuild.Append(this.GetSuppleResource(query, strDictResourceValues, dictParams, 0, searchfield.Text, searchfield.SeqNum));
                }

                foreach (DisplayField displayfield in objSearchRun.DisplayFields)
                {
                    if (!displayfield.IsSupp)
                    {
                        continue;
                    }

                    dictParams = new Dictionary<string, object>
                {
                    { "FNAME", displayfield.Name.ToString() },
                    { "FTABLE", displayfield.Table.ToString() },
                };
                    objDictBuild.Append(this.GetSuppleResource(query, strDictResourceValues, dictParams, 1, displayfield.Text, displayfield.SeqNum));
                }
            }

            return objDictBuild;
        }

        private string GetSuppleResource(string query, Dictionary<string, string> strDictResourceValues, Dictionary<string, object> dictParams, int searchOrDisplayFieldFlag, string headerText, int seqNum)
        {
            string catName;
            StringBuilder objDictBuild = new StringBuilder();
            const string searchKey = "srh";
            string displayheader = string.Empty;
            using (DbReader objReaderSupp = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                while (objReaderSupp.Read())
                {
                    catName = Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME"));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE")) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    displayheader = resourceVal ?? catName;
                    displayheader = headerText ?? displayheader;
                    objDictBuild.Append(Convert.ToString(objReaderSupp.GetValue("FIELD_ID")) + "~" +
                            seqNum.ToString() + "~0~" +
                            displayheader + "~" +
                            Convert.ToString(objReaderSupp.GetValue("SUPP_TABLE_NAME")) + "~" +
                            Convert.ToString(objReaderSupp.GetValue("SYS_FIELD_NAME")) + "~" +
                            Convert.ToString(objReaderSupp.GetValue("FIELD_TYPE")) + "~" +
                            Convert.ToString(objReaderSupp.GetValue("IS_PATTERNED")) + "~" +
                            Convert.ToString(objReaderSupp.GetValue("PATTERN")) + "~" +
                            Convert.ToString(objReaderSupp.GetValue("CODE_FILE_ID")) + "~" +
                            searchOrDisplayFieldFlag.ToString() + "~" +
                            Convert.ToString(objReaderSupp.GetValue("MULTISELECT")) + "~" +
                            "0~^");
                }
            }

            return objDictBuild.ToString();
        }

        private void GetSearchDisplayFieldsData(DataTable objDataTable, dynamic objExp, int catId, SearchRender outSearchJson, SearchRun objSearchRun)
        {
            string[] arrTableDictVal;
            string[] arrCurrentData;
            int dispNum = 0;
            int tabIndex = 1;
            int seqNum = 0;
            Field fields;
            outSearchJson.DisplayFields = new List<Field>();
            outSearchJson.SearchFields = new List<Field>();
            SysSettings objSysSettings = new SysSettings(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);

            for (int cnt = 0; cnt < objDataTable.Rows.Count; cnt++)
            {
                bool displayOnly = false;
                fields = new Field();
                arrTableDictVal = objDataTable.Rows[cnt]["Content"].ToString().Split('~');
                arrCurrentData = this.ReturnArrCurrentData(arrTableDictVal, ref displayOnly, ref seqNum, ref dispNum);
                if (objExp.arrRestrictTables != null && ((objExp.isPayAdvanceSearch && arrCurrentData[4] == "CLAIM_NUMBER") || ((!displayOnly) && (objSearchRun.TableRestrict != string.Empty && objSearchRun.TableRestrict != "-1" && objSearchRun.TableRestrict != "-4" && objSearchRun.TableRestrict != "otherpeople") && (arrCurrentData == arrTableDictVal) && ((string.Compare(objSearchRun.FormName, "orghierarchy", true) != 0 || string.Compare(objExp.formName, "customhierarchy", true) != 0) && ((arrCurrentData[4] == "ENTITY_TABLE_ID" && objExp.arrRestrictTables.Length < 2) || arrCurrentData[4] == "PRIMARY_POLICY_FLG"))) || (arrCurrentData[0] == string.Empty) || (arrCurrentData[6] == "41")))
                {
                    continue;
                }

                if (!objSysSettings.UseEntityRole && arrCurrentData[5] == "ENTITY_X_CATEGORY")
                {
                    continue;
                }

                this.FillFiledOnSearch(arrTableDictVal, arrCurrentData, fields, catId, objExp);
                this.SetSearchJson(displayOnly, fields, outSearchJson, ref tabIndex);
            }
        }

        private void SetSearchJson(bool displayOnly, Field fields, SearchRender outSearchJson, ref int tabIndex)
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

        private string[] ReturnArrCurrentData(string[] arrTableDictVal, ref bool displayOnly, ref int seqNum, ref int dispNum)
        {
            string[] arrCurrentData = null;
            int suppl = 13;
            int search = 11;

            if (arrTableDictVal.Length == search || arrTableDictVal.Length == search + 1)
            {
                arrCurrentData = this.BindArrCurrent(arrTableDictVal, ref seqNum, ref dispNum, ref displayOnly);
            }
            else if ((arrTableDictVal.Length == suppl || arrTableDictVal.Length == suppl + 1) && arrTableDictVal[0] != string.Empty)
            {
                if (arrTableDictVal[10] == Convert.ToString(0))
                {
                    seqNum += 1;
                    arrCurrentData = arrTableDictVal;
                }
                else
                {
                    dispNum += 1;
                    arrCurrentData = arrTableDictVal;
                    displayOnly = true;
                }
            }

            return arrCurrentData;
        }

        private string[] BindArrCurrent(string[] arrTableDictVal, ref int seqNum, ref int dispNum, ref bool displayOnly)
        {
            string[] arrCurrentData = null;
            if (arrTableDictVal[0] != string.Empty)
            {
                if (arrTableDictVal[9] == Convert.ToString(0) && (arrTableDictVal[1] == Convert.ToString(seqNum + 1)))
                {
                    if (arrTableDictVal[1] == Convert.ToString(seqNum + 1))
                    {
                        seqNum += 1;
                        arrCurrentData = arrTableDictVal;
                    }
                }
                else if (arrTableDictVal[9] == Convert.ToString(1))
                {
                    dispNum += 1;
                    arrCurrentData = arrTableDictVal;
                    displayOnly = true;
                }
            }

            return arrCurrentData;
        }

        private void FillFiledOnSearch(string[] arrTableDictVal, string[] arrCurrentData, Field fields, int catId, dynamic objExp)
        {
            int search = 11;
            int suppl = 13;
            if (arrTableDictVal.Length == search || arrTableDictVal.Length == search + 1)
            {
                fields.FieldType = arrCurrentData[6];
                fields.Id = "FLD" + arrCurrentData[0];
                fields.IsSupp = Convert.ToBoolean(0);
                fields.Table = arrCurrentData[5];
                fields.Name = arrCurrentData[4];
                fields.Text = arrCurrentData[3];
                fields.Required = false;
                if (arrTableDictVal.Length == search + 1)
                {
                    this.FieldRequiredOnIndex(fields, 10, arrCurrentData);
                }

                this.GetFieldsOnCurr(arrCurrentData, fields, objExp.restrictTables, catId, objExp.arrRestrictTables);
            }
            else if (arrTableDictVal.Length == suppl || arrTableDictVal.Length == suppl + 1)
            {
                long fieldType = Convert.ToInt64(arrCurrentData[6]);
                fields.FieldType = fieldType.ToString();
                fields.Id = "FLDSP" + arrCurrentData[0];
                fields.IsSupp = Convert.ToBoolean(-1);
                fields.Table = arrCurrentData[4];
                fields.Name = arrCurrentData[5];
                fields.Text = arrCurrentData[3];
                fields.Required = false;
                if (arrTableDictVal.Length == suppl + 1)
                {
                    this.FieldRequiredOnIndex(fields, 12, arrCurrentData);
                }

                this.GetFieldsDataOnFieldType(arrCurrentData, fields, fieldType);
            }
        }

        private void FieldRequiredOnIndex(Field fields, int index, string[] arrCurrentData)
        {
            if (arrCurrentData[index] == null && arrCurrentData[index] == "0" && arrCurrentData[index] == string.Empty)
            {
                fields.Required = false;
            }
            else if (arrCurrentData[index] == "-1")
            {
                fields.Required = true;
            }
        }

        private void GetFieldsDataOnFieldType(string[] arrCurrentData, Field fields, long fieldType)
        {
            LocalCache objCache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
            long level;
            switch (fieldType)
            {
                case 0: //// Text
                case 10:
                case 12:
                case 13:
                case 18:
                case 19:
                case 42:
                    if (arrCurrentData[8] != string.Empty)
                    {
                        fields.Mask = arrCurrentData[8];
                    }

                    fields.Type = "text";
                    break;
                case 1:
                    fields.Type = "numeric";
                    break;
                case 2:
                    fields.Type = "currency";
                    fields.CurrencySymbol = CultureInfo.CreateSpecificCulture(CommonFunctions.GetCulture(0, CommonFunctions.NavFormType.None, this.userlogin.objRiskmasterDatabase.ConnectionString)).NumberFormat.CurrencySymbol;
                    break;
                case 3:
                    fields.Type = "date";
                    break;
                case 4:
                    fields.Type = "time";
                    break;
                case 5:

                    fields.Type = "freecode";
                    fields.CodeTable = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
                    fields.Cols = "30";
                    fields.Rows = "5";
                    fields.Label = arrCurrentData[3];
                    dynamic params15 = new ExpandoObject();
                    params15.tableName = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
                    params15.sFieldName = arrCurrentData[5];
                    params15.fieldTitle = string.Empty;
                    params15.desSearch = string.Empty;
                    params15.sFilter = string.Empty;
                    params15.key = "codes";
                    fields.Params = params15;
                    break;
                case 6:
                    string tableCodeTable = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
                    fields.CodeTable = tableCodeTable;
                    fields.Type = "codelookuptext";
                    fields.Label = arrCurrentData[3];
                    dynamic params4 = new ExpandoObject();
                    params4.tableName = tableCodeTable;
                    params4.sFieldName = arrCurrentData[5];
                    params4.fieldTitle = string.Empty;
                    params4.desSearch = string.Empty;
                    params4.sFilter = string.Empty;
                    params4.key = "codes";
                    fields.Params = params4;
                    break;
                case 8:
                    this.GetFieldsOnLevel(arrCurrentData, fields, objCache);
                    break;
                case 9:
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookuptext";
                    fields.Label = arrCurrentData[3];
                    dynamic params7 = new ExpandoObject();
                    params7.tableName = "STATES";
                    params7.sFieldName = arrCurrentData[5];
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
                    string tableMulti = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
                    fields.CodeTable = tableMulti;
                    fields.Type = "codelookupmultitext";
                    fields.Label = arrCurrentData[3];
                    dynamic params11 = new ExpandoObject();
                    params11.tableName = tableMulti;
                    params11.sFieldName = arrCurrentData[5];
                    params11.fieldTitle = string.Empty;
                    params11.desSearch = string.Empty;
                    params11.sFilter = string.Empty;
                    params11.key = "codes";
                    fields.Params = params11;
                    break;
                case 15: ////multistate
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookupmultitext";
                    fields.Label = arrCurrentData[3];
                    dynamic params12 = new ExpandoObject();
                    params12.tableName = "STATES";
                    params12.sFieldName = arrCurrentData[5];
                    params12.fieldTitle = string.Empty;
                    params12.desSearch = string.Empty;
                    params12.sFilter = string.Empty;
                    params12.key = "codes";
                    fields.Params = params12;
                    break;
                case 16: ////multientity
                    fields.Type = "entitylist";
                    fields.Label = arrCurrentData[3];
                    dynamic params13 = new ExpandoObject();
                    params13.tableName = arrCurrentData[4];
                    params13.sFieldName = arrCurrentData[5];
                    params13.fieldTitle = string.Empty;
                    params13.desSearch = string.Empty;
                    params13.sFilter = string.Empty;
                    params13.key = "codes";
                    fields.Params = params13;
                    level = Convert.ToInt64(arrCurrentData[9]);
                    string tableCode = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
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
                    fields.MultiSelect = Convert.ToString(arrCurrentData[11]);
                    fields.Type = fields.MultiSelect != "-1" ? "userlookuptext" : "userlookupmultitext";
                    this.GetFiledsOnGroups(fields, arrCurrentData);
                    break;
                case 31:
                    fields.Type = "checkbox";
                    break;
                default:
                    fields.Type = string.Empty;
                    break;
            }
        }

        private void GetFiledsOnGroups(Field fields, string[] arrCurrentData)
        {
            string query;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();
            query = string.Format("SELECT USER_GROUP_IND FROM SUPP_USERGROUP_DICT WHERE FIELD_ID = {0}", "~FieldID~");
            dictParams.Add("FieldID", arrCurrentData[0]);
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

            fields.Label = arrCurrentData[3];
            dynamic params8 = new ExpandoObject();
            params8.tableName = Convert.ToString(arrCurrentData[11]);
            params8.sFieldName = arrCurrentData[5];
            params8.fieldTitle = string.Empty;
            params8.desSearch = string.Empty;
            params8.sFilter = string.Empty;
            params8.key = "users";
            fields.Params = params8;
        }

        private void GetFieldsOnLevel(string[] arrCurrentData, Field fields, LocalCache objCache)
        {
            long level = Convert.ToInt64(arrCurrentData[9]);

            if (level == 0)
            {
                fields.Level = Convert.ToString(level);
                fields.TableId = string.Empty;
                fields.Type = "orghlookuptext";
                fields.Label = arrCurrentData[3];
                dynamic params5 = new ExpandoObject();
                params5.tableName = "orgh";
                params5.sFieldName = arrCurrentData[5];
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
                fields.Label = arrCurrentData[3];
                dynamic params6 = new ExpandoObject();
                params6.tableName = "orgh";
                params6.sFieldName = arrCurrentData[5];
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
                fields.Label = arrCurrentData[3];
                dynamic params10 = new ExpandoObject();
                params10.tableName = arrCurrentData[4];
                params10.sFieldName = arrCurrentData[5];
                params10.fieldTitle = string.Empty;
                params10.desSearch = string.Empty;
                params10.sFilter = string.Empty;
                params10.key = "codes";
                fields.Params = params10;
            }
        }

        private void GetFieldsOnCurr(string[] arrCurrentData, Field fields, string restrictTables, int catId, string[] arrRestrictTables)
        {
            LocalCache objCache = new LocalCache(this.userlogin.objRiskmasterDatabase.ConnectionString, this.userlogin.ClientId, this.configuration, this.connectionStrings);
            long level;
            long curr = Convert.ToInt64(arrCurrentData[6]);
            string query;
            switch (curr)
            {
                case 1:
                    if (arrCurrentData[7] != string.Empty)
                    {
                        fields.Mask = arrCurrentData[7];
                    }

                    fields.Type = (fields.Name == "TAX_ID") ? "ssn" : "text";
                    break;
                case 2:
                    fields.Type = "currency";
                    fields.CurrencySymbol = CultureInfo.CreateSpecificCulture(CommonFunctions.GetCulture(0, CommonFunctions.NavFormType.None, this.userlogin.objRiskmasterDatabase.ConnectionString)).NumberFormat.CurrencySymbol;
                    break;
                case 3:
                    fields.CodeTable = arrCurrentData[8];
                    fields.Type = "codelookuptext";
                    fields.Label = arrCurrentData[3];
                    dynamic params1 = new ExpandoObject();
                    params1.tableName = arrCurrentData[8];
                    params1.sFieldName = arrCurrentData[4];
                    params1.fieldTitle = string.Empty;
                    params1.desSearch = string.Empty;
                    params1.sFilter = string.Empty;
                    params1.key = "codes";
                    fields.Params = params1;
                    break;
                case 4:
                    fields.Level = "0";
                    fields.Type = "orghlookuptext";
                    fields.Label = arrCurrentData[3];
                    dynamic params2 = new ExpandoObject();
                    params2.tableName = "orgh";
                    params2.sFieldName = arrCurrentData[4];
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
                    fields.Label = arrCurrentData[3];
                    dynamic params3 = new ExpandoObject();
                    params3.tableName = "STATES";
                    params3.sFieldName = arrCurrentData[4];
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
                    fields.CodeTable = arrCurrentData[8];
                    fields.Type = "tablelist";
                    List<TableValue> lstTableValues = new List<TableValue>();
                    query = this.GetQueryOnRestrictTables(restrictTables, arrRestrictTables, catId, arrCurrentData);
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
                    fields.SubTable = arrCurrentData[8];
                    break;
                case 11: // Number
                    fields.Type = "numeric";
                    break;
                case 14:
                    fields.CodeTable = arrCurrentData[8];
                    fields.Type = "codelookupmultitext";
                    fields.Label = arrCurrentData[3];
                    dynamic params5 = new ExpandoObject();
                    params5.tableName = arrCurrentData[8];
                    params5.sFieldName = arrCurrentData[4];
                    params5.fieldTitle = string.Empty;
                    params5.desSearch = string.Empty;
                    params5.sFilter = string.Empty;
                    params5.key = "codes";
                    fields.Params = params5;
                    break;
                case 15: // multistate
                    fields.CodeTable = "STATES";
                    fields.Type = "codelookupmultitext";
                    fields.Label = arrCurrentData[3];
                    dynamic params6 = new ExpandoObject();
                    params6.tableName = "STATES";
                    params6.sFieldName = arrCurrentData[4];
                    params6.fieldTitle = string.Empty;
                    params6.desSearch = string.Empty;
                    params6.sFilter = string.Empty;
                    params6.key = "codes";
                    fields.Params = params6;
                    break;
                case 16: ////multientity
                    fields.Type = "entitylist";
                    fields.Label = arrCurrentData[3];
                    dynamic params13 = new ExpandoObject();
                    params13.tableName = arrCurrentData[4];
                    params13.sFieldName = arrCurrentData[5];
                    params13.fieldTitle = string.Empty;
                    params13.desSearch = string.Empty;
                    params13.sFilter = string.Empty;
                    params13.key = "codes";
                    fields.Params = params13;
                    level = Convert.ToInt64(arrCurrentData[9]);
                    string tableCode = objCache.GetTableName(Convert.ToInt32(arrCurrentData[9]));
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

        private string GetQueryOnRestrictTables(string restrictTables, string[] arrRestrictTables, int catId, string[] arrCurrentData)
        {
            string query = "SELECT GLOSSARY.TABLE_ID,GLOSSARY_TEXT.TABLE_NAME FROM GLOSSARY,GLOSSARY_TEXT";
            if (restrictTables != "'otherpeople'")
            {
                query += string.Format(" WHERE GLOSSARY.TABLE_ID = GLOSSARY_TEXT.TABLE_ID AND GLOSSARY.GLOSSARY_TYPE_CODE IN ( {0} ) ", arrCurrentData[8].Replace("|", ","));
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

        private StringBuilder BindDynamicSearchQueryFields(List<Field> searchfields, Dictionary<string, string> strDictResourceValues, int catId, int viewId)
        {
            int iseq = 1;
            Dictionary<string, object> dictParams;
            StringBuilder query = new StringBuilder();
            StringBuilder objDictBuild = new StringBuilder();
            foreach (Field searchfield in searchfields)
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
                query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_NAME = {0} ", "~FNAME~");
                query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_TABLE = {0} ", "~FTABLE~");
                dictParams.Add("CATID", catId.ToString());
                dictParams.Add("FNAME", searchfield.Name.ToString());
                dictParams.Add("FTABLE", searchfield.Table.ToString());

                using DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams);
                while (objReader.Read())
                {
                    string searchKey = string.Empty;
                    string resourceVal = string.Empty;
                    string catName = Convert.ToString(objReader.GetValue("FIELD_DESC"));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReader.GetValue("DISPLAY_CAT")) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out resourceVal);
                    objDictBuild.Append(Convert.ToString(objReader.GetValue("FIELD_ID")) + "~" +
                            Convert.ToString(searchfield.SeqNum) + "~" +
                            viewId.ToString() + "~" +
                            (resourceVal ?? catName) + "~" +
                            Convert.ToString(objReader.GetValue("FIELD_NAME")) + "~" +
                            Convert.ToString(objReader.GetValue("FIELD_TABLE")) + "~");

                    objDictBuild.Append(Convert.ToString(objReader.GetValue("FIELD_TYPE")) + "~");

                    objDictBuild.Append(Convert.ToString(objReader.GetValue("OPT_MASK")) + "~" +
                                        Convert.ToString(objReader.GetValue("CODE_TABLE")) + "~" +
                                        "0" + "~");
                    objDictBuild.Append("^");
                }
            }

            return objDictBuild;
        }

        private StringBuilder BindDynamicSearchDisplayFields(List<DisplayField> displayfields, Dictionary<string, string> strDictResourceValues, int catId, int viewId)
        {
            int iseq = 1;
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> dictParams;
            StringBuilder objDictBuild = new StringBuilder();
            foreach (DisplayField displayfield in displayfields)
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
                query.AppendFormat(" AND  SEARCH_DICTIONARY.CAT_ID = {0} ", "~CATID~");
                query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_NAME = {0} ", "~FNAME~");
                query.AppendFormat(" AND  SEARCH_DICTIONARY.FIELD_TABLE = {0} ", "~FTABLE~");
                dictParams.Add("CATID", catId.ToString());
                dictParams.Add("FNAME", displayfield.Name.ToString());
                dictParams.Add("FTABLE", displayfield.Table.ToString());

                using DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams);
                if (objReader.Read())
                {
                    string searchKey = string.Empty;
                    var catName = Convert.ToString(objReader.GetValue("FIELD_DESC"));
                    string resourceVal = string.Empty;
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReader.GetValue("DISPLAY_CAT")) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out resourceVal);
                    catName = string.IsNullOrEmpty(displayfield.Text) ? catName : displayfield.Text;
                    objDictBuild.Append(Convert.ToString(objReader.GetValue("FIELD_ID")) + "~" +
                            Convert.ToString(displayfield.SeqNum) + "~" +
                            viewId.ToString() + "~" +
                            (catName ?? resourceVal) + "~" +
                            Convert.ToString(objReader.GetValue("FIELD_NAME")) + "~" +
                            Convert.ToString(objReader.GetValue("FIELD_TABLE")) + "~");
                    objDictBuild.Append(Convert.ToString(objReader.GetValue("FIELD_TYPE")) + "~");
                    objDictBuild.Append(Convert.ToString(objReader.GetValue("OPT_MASK")) + "~" +
                                        Convert.ToString(objReader.GetValue("CODE_TABLE")) + "~" +
                                        "1" + "~");
                    objDictBuild.Append("^");
                }
            }

            return objDictBuild;
        }

        private StringBuilder BindSearchFields(int viewId, Dictionary<string, string> strDictResourceValues)
        {
            StringBuilder query;
            StringBuilder objDictBuild;
            query = this.GetQueryForSearchViewDef(viewId, out Dictionary<string, object> dictParams);
            using (DbReader objReader = DbFactory.ExecuteReader(this.userlogin.objRiskmasterDatabase.ConnectionString, query.ToString(), dictParams))
            {
                objDictBuild = new StringBuilder();
                while (objReader.Read())
                {
                    string searchKey = string.Empty;
                    string catName = Convert.ToString(objReader.GetValue(3));
                    strDictResourceValues.TryGetValue(Regex.Replace(searchKey + Convert.ToString(objReader.GetValue(11)) + catName, "[^a-zA-Z0-9]+", " ").Replace(" ", string.Empty), out string resourceVal);
                    objDictBuild.Append(Convert.ToString(objReader.GetValue(0)) + "~" +
                            Convert.ToString(objReader.GetValue(1)) + "~" +
                            Convert.ToString(objReader.GetValue(2)) + "~" +
                            (resourceVal ?? catName) + "~" +
                            Convert.ToString(objReader.GetValue(4)) + "~" +
                            Convert.ToString(objReader.GetValue(5)) + "~");

                    if (Convert.ToString(objReader.GetValue(10)) == "0" || Convert.ToString(objReader.GetValue(10)) == string.Empty)
                    {
                        objDictBuild.Append(Convert.ToString(objReader.GetValue(6)) + "~");
                    }
                    else
                    {
                        objDictBuild.Append(Convert.ToString(objReader.GetValue(10)) + "~");
                    }

                    objDictBuild.Append(Convert.ToString(objReader.GetValue(7)) + "~" +
                                        Convert.ToString(objReader.GetValue(8)) + "~" +
                                        Convert.ToString(objReader.GetValue(9)) + "~");
                    if (Convert.ToString(objReader.GetValue(12)) != null && objReader.GetValue(12) != DBNull.Value)
                    {
                        objDictBuild.Append(Convert.ToString(objReader.GetValue(12)) + "~" + "^");
                    }
                    else
                    {
                        objDictBuild.Append("^");
                    }
                }
            }

            return objDictBuild;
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
        /// Gets the name of the search.
        /// </summary>
        /// <param name="searchCat">The search cat.</param>
        /// <returns>Search Name.</returns>
        private string GetSearchName(string searchCat)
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