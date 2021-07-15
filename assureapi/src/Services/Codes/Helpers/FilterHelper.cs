// <copyright file="FilterHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Reflection;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Codes.API.Models;
    using Ganss.XSS;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Filter Helper.
    /// </summary>
    public static class FilterHelper
    {
        /// <summary>
        /// Dictionary To Object.
        /// </summary>
        /// <typeparam name="T">Generic Type.</typeparam>
        /// <param name="dict">dict.</param>
        /// <returns>Object.</returns>
        public static T DictionaryToObject<T>(IDictionary<string, string> dict)
            where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    continue;
                }

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(WebUtility.HtmlDecode(item.Value), newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }

            return t;
        }

        /// <summary>
        /// Get Query Strings.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="includeHtmlFragment">includeHtmlFragment.</param>
        /// <returns>Dictionary.</returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.Cast<string>().ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() : objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="searchCodeDesc">SearchCodeDesc.</param>
        /// <param name="userLogin">user Login.</param>
        /// <param name="oracleCaseIns">oracle CaseIns.</param>
        /// <param name="isStateTable">isState Table.</param>
        /// <returns>string.</returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, int searchCodeDesc, UserLogin userLogin, int oracleCaseIns, bool isStateTable = false)
        {
            string sFieldName = string.Empty;
            string filters = string.Empty;
            string sColumnName = string.Empty;
            bool m_bIsOracle = userLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE);
            bool bOracleCaseInSensitive = m_bIsOracle && ((oracleCaseIns == 1 || oracleCaseIns == -1) ? true : false);
            string filterString = "shortcode,desc";
            List<string> filterColumns = new List<string>();
            filterColumns = filterString.Split(",").ToList();
            FilterParams filterParams = new FilterParams();

            filterParams.ShortCode = "CODES.SHORT_CODE";
            filterParams.Desc = "CODES_TEXT.CODE_DESC";
            filterParams.ParentDesc = "C2.SHORT_CODE";
            string escapeSequence = string.Empty;
            sFieldName = requestParams.ContainsKey("sFieldName") ? requestParams.Where(x => x.Key.Contains("sFieldName")).FirstOrDefault().Value : "";
            FilterParam(sFieldName, isStateTable, ref filterParams);

            filterParams.ShortCode = bOracleCaseInSensitive ? " UPPER(" + filterParams.ShortCode + ") " : " " + filterParams.ShortCode + " ";
            filterParams.Desc = bOracleCaseInSensitive ? " UPPER(" + filterParams.Desc + ") " : " " + filterParams.Desc + " ";
            filterParams.ParentDesc = bOracleCaseInSensitive ? " UPPER(" + filterParams.ParentDesc + ") " : " " + filterParams.ParentDesc + " ";
            string sQuickLookupValue = requestParams.ContainsKey("qklookupvalue") ? requestParams.Where(x => x.Key.Contains("qklookupvalue")).FirstOrDefault().Value : string.Empty;
            if (!string.IsNullOrEmpty(sQuickLookupValue))
            {
                sQuickLookupValue = QuickLookupValueFilter(sQuickLookupValue, bOracleCaseInSensitive, escapeSequence, filterParams.ShortCode, searchCodeDesc, filterParams.Desc, out filters);
            }
            else
            {
                filters = SetFilter(filters, filterColumns, requestParams, bOracleCaseInSensitive, filterParams);
            }

            if (!string.IsNullOrEmpty(filters))
            {
                filters = "(" + filters + ")";
            }

            return filters;
        }

        private static string SetFilter(string filters, List<string> filterColumns, Dictionary<string, string> requestParams, bool bOracleCaseInSensitive, FilterParams filterParams)
        {
            int count = 0;
            string filtervalue = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                if (requestParams.Any(x => x.Key.ToLower() == filterPair))
                {
                    string key = requestParams.Where(x => x.Key.ToLower() == filterPair).FirstOrDefault().Key;
                    string value = requestParams.Where(x => x.Key.ToLower() == filterPair).FirstOrDefault().Value;
                    if (count > 0 && !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                    {
                        filters += "AND ";
                    }

                    if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                    {
                        filtervalue = bOracleCaseInSensitive ? WebUtility.HtmlDecode(value).ToUpper() : WebUtility.HtmlDecode(value);
                        string columnName = GetColumnName(key, filterParams);
                        filters = " " + filters + columnName + " LIKE '%" + filtervalue + "%' ";
                    }
                }

                count = count + 1;
            }
            return filters;
        }

        /// <summary>
        /// Get Column Name.
        /// </summary>
        /// <param name="key">key.</param>
        /// <param name="filterParams">Param.</param>
        /// <returns>string.</returns>
        private static string GetColumnName(string key, FilterParams filterParams)
        {
            switch (key.ToLower())
            {
                case "shortcode":
                    return filterParams.ShortCode;
                case "desc":
                    return filterParams.Desc;
                case "parentcode":
                    return filterParams.ParentDesc;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// FilterParam.
        /// </summary>
        /// <param name="sFieldName">Field Name.</param>
        /// <param name="isStateTable">is State Table.</param>
        /// <param name="filterParams">filter Params.</param>
        private static void FilterParam(string sFieldName, bool isStateTable, ref FilterParams filterParams)
        {
            if (string.Equals(sFieldName, "DesignatedRecipient"))
            {
                filterParams.ShortCode = "G.SYSTEM_TABLE_NAME";
                filterParams.Desc = "GT.TABLE_NAME";
            }

            if (isStateTable)
            {
                filterParams.ShortCode = "STATE_ID";
                filterParams.Desc = " STATE_NAME ";
                filterParams.ParentDesc = "COUNTRY_ID";
            }
        }

        /// <summary>
        /// QuickLookupValueFilter.
        /// </summary>
        /// <param name="quickLookupTxt">quick LookupTxt.</param>
        /// <param name="bOracleCaseInSensitive">Oracle Case InSensitive.</param>
        /// <param name="escapeSequence">escape Sequence.</param>
        /// <param name="sShortCode">Short Code.</param>
        /// <param name="searchCodeDesc">search CodeDesc.</param>
        /// <param name="sDesc"></param>
        /// <param name="filters">the filters.</param>
        /// <returns>string.</returns>
        private static string QuickLookupValueFilter(string quickLookupTxt, bool bOracleCaseInSensitive, string escapeSequence, string sShortCode, int searchCodeDesc, string sDesc, out string filters)
        {
            string quickLookupValue = bOracleCaseInSensitive ? WebUtility.HtmlDecode(quickLookupTxt).ToUpper() : WebUtility.HtmlDecode(quickLookupTxt);

            if (quickLookupValue.StartsWith("*"))
            {
                quickLookupValue = quickLookupValue.Remove(0, 1);
            }

            if (quickLookupValue.Contains("_"))
            {
                escapeSequence = " ESCAPE '/'";
                quickLookupValue = quickLookupValue.Insert(quickLookupValue.IndexOf("_"), "/");
            }

            if (Conversion.ConvertStrToBool(searchCodeDesc.ToString()))
            {
                filters = sShortCode + " LIKE '%" + quickLookupValue.ToUpper() + "%'" + escapeSequence;
                filters += " OR " + sDesc + " LIKE '%" + quickLookupValue + "%'" + escapeSequence;
            }
            else
            {
                filters = sShortCode + " LIKE '" + quickLookupValue + "%'" + escapeSequence;
            }

            return quickLookupValue;
        }

        /// <summary>
        /// Get Query String.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="key">key.</param>
        /// <returns>string.</returns>
        internal static string GetQueryString(HttpRequest request, string key)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            var queryStrings = request.Query;
            if (queryStrings == null)
            {
                return string.Empty;
            }

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
            {
                return string.Empty;
            }

            return objHtmlSanitizer.Sanitize(match.Value);
        }

        /// <summary>
        /// SortingParam.
        /// </summary>
        /// <param name="codeTypeRequestParam">codeTypeRequestParam.</param>
        /// <param name="tableName">tableName.</param>
        /// <param name="isStateTable">isStateTable.</param>
        internal static void SortingParam(CodeTypeRequestParam codeTypeRequestParam, string tableName, bool isStateTable)
        {
            if (!string.IsNullOrWhiteSpace(codeTypeRequestParam.Sort))
            {
                //// sort=Name [asc] ==> sort=-Name   [desc];
                if (codeTypeRequestParam.Sort.StartsWith('-'))
                {
                    string sortColumn = codeTypeRequestParam.Sort.Substring(1);
                    if (!isStateTable)
                    {
                        SetColumnOrder(tableName, sortColumn, ref codeTypeRequestParam);
                    }
                    else
                    {
                        SetStateColumnOrder(sortColumn, ref codeTypeRequestParam);
                    }

                    codeTypeRequestParam.SortOrder = "Desc";
                }
                else
                {
                    string sortColumn = codeTypeRequestParam.Sort;
                    if (!isStateTable)
                    {
                        SetColumnOrder(tableName, sortColumn, ref codeTypeRequestParam);
                    }
                    else
                    {
                        SetStateColumnOrder(sortColumn, ref codeTypeRequestParam);
                    }

                    codeTypeRequestParam.SortOrder = "Asc";
                }
            }
            else
            {
                codeTypeRequestParam.SortOrder = "Asc";
            }
        }

        /// <summary>
        /// SetColumnOrder.
        /// </summary>
        /// <param name="tableName">tableName.</param>
        /// <param name="sortColumn">sortColumn.</param>
        /// <param name="codeTypeRequestParam">codeTypeRequestParam.</param>
        private static void SetColumnOrder(string tableName, string sortColumn, ref CodeTypeRequestParam codeTypeRequestParam)
        {
            switch (tableName.ToLower())
            {
                case "ssn_format_list":
                    switch (sortColumn.ToLower())
                    {
                        case "shortcode":
                            codeTypeRequestParam.SortColumn = "SHORT_CODE";
                            break;
                        case "desc":
                            codeTypeRequestParam.SortColumn = "Description";
                            break;
                    }

                    break;
                default:
                    switch (sortColumn.ToLower())
                    {
                        case "shortcode":
                            codeTypeRequestParam.SortColumn = "SHORT_CODE";
                            break;
                        case "desc":
                            codeTypeRequestParam.SortColumn = "CODE_DESC";
                            break;
                        case "parentcode":
                            codeTypeRequestParam.SortColumn = "SHORT_CODE1";
                            break;
                    }

                    break;
            }
        }

        /// <summary>
        /// SetStateColumnOrder.
        /// </summary>
        /// <param name="sortColumn">sortColumn.</param>
        /// <param name="codeTypeRequestParam">codeTypeRequestParam.</param>
        private static void SetStateColumnOrder(string sortColumn, ref CodeTypeRequestParam codeTypeRequestParam)
        {
            switch (sortColumn.ToLower())
            {
                case "shortcode":
                    codeTypeRequestParam.SortColumn = "STATE_ID";
                    break;
                case "desc":
                    codeTypeRequestParam.SortColumn = "STATENAME";
                    break;
                case "parentcode":
                    codeTypeRequestParam.SortColumn = "COUNTRY_ID";
                    break;
            }
        }

        /// <summary>
        /// OracleCaseInsensitive.
        /// </summary>
        /// <param name="codeTypeRequestParam">codeTypeRequestParam.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="oracleCaseIns">oracleCaseIns.</param>
        internal static void OracleCaseInsensitiveString(CodeTypeRequestParam codeTypeRequestParam, UserLogin userLogin, int oracleCaseIns)
        {
            bool isOracle = userLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE);
            bool bOracleCaseInSensitive = isOracle && ((oracleCaseIns == 1 || oracleCaseIns == -1) ? true : false);
            codeTypeRequestParam.LookupString = bOracleCaseInSensitive ? WebUtility.HtmlDecode(codeTypeRequestParam.LookupString).ToUpper() : WebUtility.HtmlDecode(codeTypeRequestParam.LookupString);
        }

        /// <summary>
        /// GetSorting.
        /// </summary>
        /// <param name="sortString">sortString.</param>
        /// <param name="p_objRequest">p_objRequest.</param>
        internal static void GetSortingOrder(string sortString, SystemUserRequest p_objRequest)
        {
            p_objRequest.AscSortOrder = true;
            bool isOrderByAsc = sortString.StartsWith("-") ? false : true;
            if (!isOrderByAsc)
            {
                p_objRequest.Sort = sortString.Substring(1);
                p_objRequest.AscSortOrder = false;
            }
            else
            {
                p_objRequest.Sort = sortString;
            }

            switch (p_objRequest.Sort.ToLower())
            {
                case "groupname":
                    p_objRequest.Sort = "name";
                    break;
                case "usertype":
                    p_objRequest.Sort = "groupname";
                    break;
            }
        }
    }
}
