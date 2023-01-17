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
    using System.Runtime.Serialization.Json;
    using System.Text;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.ResourceAPI.Helpers;
    using Claims.ResourceAPI.Models;
    using Claims.Security;
    using Claims.Security.RMApp;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Search.API.Helpers;
    using Search.Application.Models;

    /// <summary>
    /// Class to generate search results.
    /// </summary>
    public class SearchResults
    {
        private readonly UserLogin userLogin;
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;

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
            this.Tablelist = new List<string>();
            this.Tablelsadded = new List<string>();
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
            this.Tablelist = new List<string>();
            this.Tablelsadded = new List<string>();
        }

        /// <summary>
        ///  Gets or sets the Db Connection.
        /// </summary>
        public DbConnection DbConnection { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is org sec.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is org sec; otherwise, <c>false</c>.
        /// </value>
        public bool IsOrgSec { get; set; } = false;

        /// <summary>
        /// Gets or sets the name of the table.
        /// </summary>
        /// <value>
        /// The name of the table.
        /// </value>
        public string TableName { get; set; } = string.Empty;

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
        /// Gets or sets the system settings global.
        /// </summary>
        /// <value>
        /// The system settings global.
        /// </value>
        public SysSettings SysSettingsGlobal { get; set; }

        /// <summary>
        /// Gets or sets fromClause.
        /// </summary>
        internal string FromClause { get; set; }

        /// <summary>
        /// Gets or sets whereClause.
        /// </summary>
        internal string WhereClause { get; set; }

        /// <summary>
        /// Gets or sets tablelist.
        /// </summary>
        internal List<string> Tablelist { get; set; }

        /// <summary>
        /// Gets or sets tablelsadded.
        /// </summary>
        internal List<string> Tablelsadded { get; set; }

        /// <summary>
        /// The  client identifier.
        /// </summary>
        private int clientId = 0;

        /// <summary>
        /// Represents the User Id.
        /// </summary>
        private long userId = 0;

        /// <summary>
        /// Call from Mobile Adjuster.
        /// </summary>
        private bool fromMobileAdj = false;

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public long UserId
        {
            get
            {
                return this.userId;
            }

            set
            {
                this.userId = value;
            }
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
            List<ClaimsGridColumns> lstColDef = null;
            int currField = 0;
            bool first = false;
            string columnHeader = string.Empty;
            string tmp = string.Empty;
            string strColumnField = string.Empty;
            string constWidth = string.Empty;
            string state = string.Empty;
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
                first = true;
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
            lstColDef = new List<ClaimsGridColumns>();
            gridID = "search_" + searchViewId.ToString();
            constWidth = "*";
            state = SqlHelper.GetGridState(gridID, this.userLogin, this.userLogin.Configuration, this.userLogin.ConnectionStrings, false);
            if (state != string.Empty)
            {
                state = this.ModifyGridState(state, arrlstColumnHeaders, this.userLogin.UserId, this.clientId, this.userLogin.DatabaseId, gridID, constWidth);
            }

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
                objParm.DoNotFormatCurrencyAmount = objSearchRun.DoNotFormatCurrencyAmount;
                objParm.UserDateFormat = objSearchRun.UserDateFormat;
                this.BindResponseJsonColumnHeader(objParm, arrlstFieldTypes, ref arrClaimSpecificData, ref fieldCount, objResponseJson);

                for (currField = 1; currField < fieldCount; ++currField)
                {
                    if (currField > arrlstFieldTypes.Count)
                    {
                        break;
                    }

                    ////Save column info - if on first pass
                    if (state == string.Empty)
                    {
                        if (first)
                        {
                            var lst = lstColDef.FindAll(x => x.HeaderName == arrlstColumnHeaders[currField - 1].ToString());
                            if (lst.Count == 0)
                            {
                                strColumnField = ConstGlobals.ReplaceSpecialCharacterToWords(arrlstColumnHeaders[currField - 1].ToString());
                                Sort objsort = new Sort();

                                // objsort.direction = "";
                                //  objsort.priority = "";
                                if (arrlstFieldTypes[currField - 1].ToString() == GlobalConstants.TEXTML || arrlstFieldTypes[currField - 1].ToString() == GlobalConstants.FREECODE)
                                {
                                    lstColDef.Add(new ClaimsGridColumns { ColId = strColumnField, Field = strColumnField, HeaderName = arrlstColumnHeaders[currField - 1].ToString(), Visible = true, Width = constWidth, MinWidth = 90, EnableHiding = true, EnableColumnMoving = true, EnableColumnResizing = true, EnableFiltering = true, EnableSorting = false, Filter = string.Empty, Type = string.Empty, CellTooltip = string.Empty, FilterHeaderTemplate = string.Empty, Sort = objsort });
                                }
                                else
                                {
                                    lstColDef.Add(new ClaimsGridColumns { ColId = strColumnField, Field = strColumnField, HeaderName = arrlstColumnHeaders[currField - 1].ToString(), Visible = true, Width = constWidth, MinWidth = 90, EnableHiding = true, EnableColumnMoving = true, EnableColumnResizing = true, EnableFiltering = true, EnableSorting = true, Filter = string.Empty, Type = string.Empty, CellTooltip = string.Empty, FilterHeaderTemplate = string.Empty, Sort = objsort });
                                }
                            }
                        }
                    }
                }

                first = false;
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

            if (objSearchResultList.List.Count > 0)
            {
                if (state == string.Empty)
                {
                    if (lstColDef.FirstOrDefault() != null)
                    {
                        if (lstColDef.FirstOrDefault().EnableHiding == true)
                        {
                            lstColDef.FirstOrDefault().EnableHiding = null;
                        }

                        lstColDef.FirstOrDefault().EnableHiding = false;
                        lstColDef.FirstOrDefault().Width = "*";
                        lstColDef.FirstOrDefault().CellEditor = "simplecellClickRenderer";
                        lstColDef.FirstOrDefault().CellRenderer = "simpleCellRenderer";
                    }
                }
            }

            ClaimsGridState objGridState = new ClaimsGridState();
            objSearchResultList.State = new ClaimsGridState();
            if (state == string.Empty)
            {
                objSearchResultList.State.Columns = lstColDef;
            }
            else
            {
                ClaimsGridState model = JsonConvert.DeserializeObject<ClaimsGridState>(state);
                model.Columns.FirstOrDefault(x => ConstGlobals.ReplaceWordsToSpecialCharacter(x.Field) == arrlstColumnHeaders[0].ToString()).CellRenderer = "simpleCellRenderer";
                model.Columns.FirstOrDefault(x => ConstGlobals.ReplaceWordsToSpecialCharacter(x.Field) == arrlstColumnHeaders[0].ToString()).CellEditor = "simplecellClickRenderer";
                objSearchResultList.State = model;
            }

            return ((this.TotalRecords - 1) / pageSize) + 1;
        }

        /// <summary>
        /// AppendWhereClause.
        /// </summary>
        /// <param name="condition">condition.</param>
        public void AppendWhereClause(string condition)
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

        /// <summary>
        /// CreateSqlJoin.
        /// </summary>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="arrLstQueryTables">arrLstQueryTables.</param>
        /// <param name="joinleftclause">joinleftclause.</param>
        /// <param name="joinrightclause">joinrightclause.</param>
        /// <param name="jointable">jointable.</param>
        /// <param name="additionalCondition">additionalCondition.</param>
        /// <param name="bclearlist">bclearlist.</param>
        /// <returns>breturn.</returns>
        public bool CreateSqlJoin(List<string> arrLstDisplayTables, List<string> arrLstQueryTables, string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "", bool bclearlist = true)
        {
            bool breturn = false;
            if (arrLstQueryTables.Count > 0 && this.Tablelist.Count > 0 && arrLstQueryTables.Where(x => this.Tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateInnerJoin(joinleftclause, joinrightclause, jointable, additionalCondition);
                breturn = true;
            }
            else if (arrLstDisplayTables.Count > 0 && this.Tablelist.Count > 0 && arrLstDisplayTables.Where(x => this.Tablelist.Contains(x)).ToList().Count > 0)
            {
                this.CreateOuterJoin(joinleftclause, joinrightclause, jointable, additionalCondition);
                breturn = true;
            }

            if (bclearlist && this.Tablelist.Count > 0)
            {
                this.Tablelist.Clear();
            }

            return breturn;
        }

        /// <summary>
        /// CreateInnerJoin.
        /// </summary>
        /// <param name="joinleftclause">joinleftclause.</param>
        /// <param name="joinrightclause">joinrightclause.</param>
        /// <param name="jointable">jointable.</param>
        /// <param name="additionalCondition">additionalCondition.</param>
        public void CreateInnerJoin(string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "")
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

            if (!this.Tablelsadded.Contains(jointable))
            {
                this.Tablelsadded.Add(jointable);
                this.FromClause += stemp;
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
        /// <param name="dictParamsQuery">dictParamsQuery.</param>
        public string GetResultString(SearchRun objSearchRun, string fieldNames, List<Tuple<string, string>> orderByList, string hipaaColumn, Dictionary<string, object> dictParamsQuery)
        {
            int countExtra = 0;
            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            long rowStart = Convert.ToInt32(objSearchRun.RowStart);
            SearchResultsHelper objSearchResultsHelper = new SearchResultsHelper(this.configuration, this.connectionStrings, this.userLogin);

            rowStart = rowStart == 0 ? 1 : rowStart;

            long rowEnd = (rowStart - 1) + pageSize;
            string orderBy = orderByList != null ? this.FormatOrderBy(orderByList) : string.Empty;
            orderBy = this.UpdateOrderBy(orderBy, objSearchRun.CatId);
            orderBy = this.UpdateOrderByPrimaryColumn(orderBy, hipaaColumn);
            string sqlQuery1 = objSearchResultsHelper.PrepareOtherTempSQL(fieldNames, orderBy, rowStart, rowEnd, this.FromClause, this.WhereClause, objSearchRun.SendAllResults);

            StringBuilder objSB = new StringBuilder();
            string sepatrator = "~*~";
            using (LocalCache objCache = new LocalCache(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings))
            {
                using DbReader objReader = this.DbConnection.ExecuteReader(sqlQuery1, dictParamsQuery);
                while (objReader.Read())
                {
                    for (int j = 0; j < objReader.FieldCount - countExtra; j++)
                    {
                        if (objSearchRun.MultiCurrencyCodeFields.Count > 0 && objSearchRun.MultiCurrencyCodeFields.Where(x => x.Equals(objReader.GetName(j))).ToList().Count > 0)
                        {
                            int index = objSB.ToString().LastIndexOf(sepatrator);
                            objSB.Remove(index, sepatrator.Length);
                            objSB.Append("_");
                            objSB.Append(Conversion.ConvertObjToStr(objReader.GetValue(j)));
                            objSB.Append(sepatrator);
                        }
                        else
                        {
                            objSB.Append(Conversion.ConvertObjToStr(objReader.GetValue(j)));
                            objSB.Append(sepatrator);
                        }
                    }

                    objSB.Append("|^|");
                }
            }

            if (rowStart >= 1)
            {
                string sqlCount = "SELECT COUNT(1) FROM " + this.FromClause;
                if (!string.IsNullOrEmpty(this.WhereClause))
                {
                    sqlCount = "SELECT COUNT(1) FROM " + this.FromClause + " WHERE " + this.WhereClause;
                }

                DbCommand objCommand = this.DbConnection.CreateCommand();
                objCommand.CommandType = System.Data.CommandType.Text;
                objCommand.CommandText = sqlCount;
                this.TotalRecords = Conversion.ConvertStrToLong(Conversion.ConvertObjToStr(DbFactory.ExecuteScalar(objCommand, dictParamsQuery)));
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
        public void CreateSMVAlias(List<string> arrlstArray, string field)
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
        /// AddSuppMultiValueinSearch.
        /// </summary>
        /// <param name="arrLstDisplayTables">arrLstDisplayTables.</param>
        /// <param name="searchcatname">searchcatname.</param>
        internal void AddSuppMultiValueinSearch(List<string> arrLstDisplayTables, string searchcatname)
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
                        case "FUNDS":
                            this.CreateOuterJoin("FUNDS.TRANS_ID", multiCodeTableAlias + ".RECORD_ID", "SUPP_MULTI_VALUE" + " " + multiCodeTableAlias, multiCodeTableAlias + ".FIELD_ID = " + fieldId);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// FetchClaimLobs.
        /// </summary>
        /// <param name="objLocalCache">objLocalCache.</param>
        /// <param name="dictParams">dictParams.</param>
        /// <returns>sql.</returns>
        internal string FetchClaimLobs(LocalCache objLocalCache, Dictionary<string, object> dictParams)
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

                int count = 1;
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

                        sql.Append("CLAIM.LINE_OF_BUS_CODE = " + "~lineOfBussiness" + count + "~");
                        dictParams.Add("lineOfBussiness" + count, Convert.ToInt32(lineOfBussiness));
                        count++;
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
                            sql.Append(" OR CLAIM.LINE_OF_BUS_CODE= ~lineOfBussiness" + count + "~");
                        }

                        dictParams.Add("lineOfBussiness" + count, Convert.ToInt32(lineOfBussiness));
                        count = count + 1;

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

        /// <summary>
        /// CreateOuterJoin.
        /// </summary>
        /// <param name="joinleftclause">joinleftclause.</param>
        /// <param name="joinrightclause">joinrightclause.</param>
        /// <param name="jointable">.jointable.</param>
        /// <param name="additionalCondition">additionalCondition.</param>
        internal void CreateOuterJoin(string joinleftclause, string joinrightclause, string jointable, string additionalCondition = "")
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

            if (!this.Tablelsadded.Contains(jointable.Trim()))
            {
                this.Tablelsadded.Add(jointable.Trim());
                this.FromClause += stemp;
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
                string[] sortDetails = orderby.Item1.Split(" ");
                string sortCol = sortDetails[0];
                string sortOrder = sortDetails[1];
                switch (orderby.Item2)
                {
                    case "codelookuptext":
                        tablealias = ("CD_" + sortCol).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".SHORT_CODE " + sortOrder + " ");
                        this.CreateOuterJoin(tablealias + ".CODE_ID", sortCol, " CODES " + tablealias);
                        break;
                    case "state":
                        tablealias = ("ST_" + sortCol).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".STATE_ID " + sortOrder + " ");
                        this.CreateOuterJoin(tablealias + ".STATE_ROW_ID", sortCol, " STATES " + tablealias);
                        break;
                    case "orghlookuptext":
                        tablealias = ("ORG_" + sortCol).Replace(".", "_");
                        tablealias = tablealias.Length > 30 ? tablealias.Substring(0, 30) : tablealias;
                        searchOrderBy.Append(" ").Append(tablealias).Append(".ABBREVIATION " + sortOrder + " ");
                        this.CreateOuterJoin(tablealias + ".ENTITY_ID", sortCol, " ENTITY " + tablealias);
                        break;
                    case "Tablelist":
                        tablealias = ("TBL_" + sortCol).Replace(".", "_").Substring(0, 30);
                        searchOrderBy.Append(" ").Append(tablealias).Append(".TABLE_NAME " + sortOrder + " ");
                        this.CreateOuterJoin(tablealias + ".TABLE_ID", sortCol, " GLOSSARY_TEXT " + tablealias);
                        break;
                    default:
                        searchOrderBy.Append(" ").Append(orderby.Item1).Append(" ");
                        break;
                }
            }

            return searchOrderBy.ToString();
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

                if (arrlstFieldTypes[currField - 1].ToString() == GlobalConstants.CURRENCY && !Convert.ToBoolean(objParm.DoNotFormatCurrencyAmount))
                {
                    objResponseJson[columnHeader] = tmp.Substring(0, 1) == "-" || tmp.Substring(0, 1) == "(" ? "(" + tmp.Substring(1).Replace(")", string.Empty) + ")" : tmp;
                }
                else
                {
                    objResponseJson[columnHeader] = tmp;
                }
            }
        }

        private string UpdateOrderBy(string orderby, int catId)
        {
            if (catId == ConstGlobals.CLAIMSEARCH)
            {
                orderby = orderby.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
                orderby = orderby.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");

                orderby = orderby.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");

                orderby = orderby.Replace("ADJUSTER_ENTITY.CURRENT_ADJ_FLAG", "CLAIM_ADJUSTER.CURRENT_ADJ_FLAG");
                orderby = orderby.Replace("ADJUSTER_ENTITY.ADJUSTER_TYPE", "CLAIM_ADJUSTER.ADJUSTER_TYPE");
                orderby = orderby.Replace("ADJUSTER_ENTITY.ADJUSTER_STATUS_CODE", "CLAIM_ADJUSTER.ADJUSTER_STATUS_CODE");
            }

            return orderby;
        }

        private string UpdateOrderByPrimaryColumn(string orderBy, string hipaaColumn)
        {
            if (orderBy.Length > 0)
            {
                orderBy = orderBy.ToUpper().Contains(hipaaColumn.ToUpper()) ? orderBy : orderBy + ", " + hipaaColumn.ToUpper() + " ASC ";
            }
            else
            {
                orderBy = hipaaColumn.ToUpper() + " ASC ";
            }

            return orderBy;
        }

        /// <summary>
        /// Gets the object.
        /// </summary>
        /// <param name="json">The string.</param>
        /// <returns>Class Object.</returns>
        private object GetObjectFromJSON(string json)
        {
            ClaimsGridState obj1 = Activator.CreateInstance<ClaimsGridState>();
            MemoryStream ms = new MemoryStream(Encoding.Unicode.GetBytes(json));
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj1.GetType());
            if (json.Length > 0 && json.Substring(0, 1) == "{")
            {
                obj1 = (ClaimsGridState)serializer.ReadObject(ms);
            }

            ms.Close();

            return obj1;
        }

        private string ModifyGridState(string userGridStateJson, ArrayList newColumnHeaders, int userId, int clientId, int dsnId, string gridId, string constWidth)
        {
            ClaimsGridState userGridState = null;
            userGridState = (ClaimsGridState)this.GetObjectFromJSON(userGridStateJson);
            List<string> results = newColumnHeaders.Cast<string>().ToList();
            List<string> existingColumnsNames = new List<string>();

            userGridState.Columns.ForEach(x => { existingColumnsNames.Add(x.HeaderName); });

            // Columns present in  display view and not present in user grid state
            List<string> missingColumns = results.FindAll(x => !existingColumnsNames.Contains(x));

            List<ClaimsGridColumns> updatedColumnName = userGridState.Columns.FindAll(x => !results.Contains(x.HeaderName));
            List<int> columnIndexes = new List<int>();
            updatedColumnName.ForEach(x =>
            {
                columnIndexes.Add(userGridState.Columns.IndexOf(x));
            });

            int index = 0;

            // Columns present in  display view and removed from grid state.
            List<string> obsleteColumns = existingColumnsNames.FindAll(x => !results.Select(y => y).Contains(x));

            // Remove columns from user grid which have been removed from display view.
            userGridState.Columns.RemoveAll(x => obsleteColumns.Contains(x.HeaderName));

            // Add new columns to user grid which are already not present.
            missingColumns.ForEach(x =>
            {
                Sort objsort = new Sort();

                // objsort.direction = string.Empty;
                // objsort.priority = string.Empty;
                userGridState.Columns.Insert(columnIndexes[index], new ClaimsGridColumns { DisplayName = ConstGlobals.ReplaceSpecialCharacterToWords(x), HeaderName = updatedColumnName[index].HeaderName, Visible = true, Width = constWidth, EnableHiding = true, EnableColumnMoving = true, EnableColumnResizing = true, EnableFiltering = true, EnableSorting = false, Filter = string.Empty, Type = string.Empty, CellTooltip = string.Empty, FilterHeaderTemplate = string.Empty, Sort = objsort });
                index++;
            });
            userGridStateJson = JsonConvert.SerializeObject(userGridState);

            // bool automationTesting = Conversion.ConvertStrToBool(System.Configuration.ConfigurationManager.AppSettings["AutomationTesting"]);
            // bool automationTesting = Conversion.ConvertStrToBool(RMConfigurationManager.GetAppSetting("AutomationTesting", this.userLogin.objRiskmasterDatabase.ConnectionString, this.clientId));

            // if (automationTesting)
            // {
            //    GridState model = JsonConvert.DeserializeObject<GridState>(userGridStateJson);

            // for (int i = 0; i < model.Columns.Count; i++)
            //    {
            //        dynamic objPlaceHolder = new ExpandoObject();
            //        objPlaceHolder.placeholder = model.Columns[i].DisplayName.ToString();
            //        model.Columns[i].Filter = objPlaceHolder;
            //    }

            // userGridStateJson = JsonConvert.SerializeObject(model);
            // }
            SqlHelper.SaveGridState(gridId, userGridStateJson, this.userLogin, this.connectionStrings, this.userLogin.ClientId);

            // SqlHelper.SaveGridState(userGridStateJson, userId, clientId, dsnId, gridId);
            return userGridStateJson;
        }
    }
}