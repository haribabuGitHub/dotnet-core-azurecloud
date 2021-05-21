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
        /// <param name="clientId">clientId.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="oracleCaseIns">oracleCaseIns.</param>
        /// <param name="isStateTable">isStateTable.</param>
        /// <returns>string.</returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, int searchCodeDesc, int clientId, UserLogin userLogin, int oracleCaseIns, bool isStateTable = false)
        {
            string sFieldName = string.Empty;
            string filters = string.Empty;
            string sColumnName = string.Empty;
            bool m_bIsOracle = userLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE);
            bool bOracleCaseInSensitive = m_bIsOracle && ((oracleCaseIns == 1 || oracleCaseIns == -1) ? true : false);
            string filterString = "shortcode,desc";
            List<string> filterColumns = new List<string>();
            filterColumns = filterString.Split(",").ToList();
            string sShortCode = "CODES.SHORT_CODE";
            string sDesc = "CODES_TEXT.CODE_DESC";
            string sParentDesc = "C2.SHORT_CODE";
            string escapeSequence = string.Empty;
            sFieldName = requestParams.ContainsKey("sFieldName") ? requestParams.Where(x => x.Key.Contains("sFieldName")).FirstOrDefault().Value : "";
            if (string.Equals(sFieldName, "DesignatedRecipient"))
            {
                sShortCode = "G.SYSTEM_TABLE_NAME";
                sDesc = "GT.TABLE_NAME";
            }

            if (isStateTable)
            {
                sShortCode = "STATE_ID";
                sDesc = " STATE_NAME ";
                sParentDesc = "COUNTRY_ID";
            }

            sShortCode = bOracleCaseInSensitive ? " UPPER(" + sShortCode + ") " : " " + sShortCode + " ";
            sDesc = bOracleCaseInSensitive ? " UPPER(" + sDesc + ") " : " " + sDesc + " ";
            sParentDesc = bOracleCaseInSensitive ? " UPPER(" + sParentDesc + ") " : " " + sParentDesc + " ";
            string sQuickLookupValue = requestParams.ContainsKey("qklookupvalue") ? requestParams.Where(x => x.Key.Contains("qklookupvalue")).FirstOrDefault().Value : string.Empty;
            if (!string.IsNullOrEmpty(sQuickLookupValue))
            {
                sQuickLookupValue = bOracleCaseInSensitive ? WebUtility.HtmlDecode(sQuickLookupValue).ToUpper() : WebUtility.HtmlDecode(sQuickLookupValue);

                if (sQuickLookupValue.StartsWith("*"))
                {
                    sQuickLookupValue = sQuickLookupValue.Remove(0, 1);
                }

                if (sQuickLookupValue.Contains("_"))
                {
                    escapeSequence = " ESCAPE '/'";
                    sQuickLookupValue = sQuickLookupValue.Insert(sQuickLookupValue.IndexOf("_"), "/");
                }

                if (Conversion.ConvertStrToBool(searchCodeDesc.ToString()))
                {
                    filters = sShortCode + " LIKE '%" + sQuickLookupValue.ToUpper() + "%'" + escapeSequence;
                    filters += " OR " + sDesc + " LIKE '%" + sQuickLookupValue + "%'" + escapeSequence;
                }
                else
                {
                    filters = sShortCode + " LIKE '" + sQuickLookupValue + "%'" + escapeSequence;
                }
            }
            else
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
                            string columnName = key.ToLower() == "shortcode" ? sShortCode : key.ToLower() == "desc" ? sDesc : key.ToLower() == "parentcode" ? sParentDesc : string.Empty;
                            filters = " " + filters + columnName + " LIKE '%" + filtervalue + "%' ";
                        }

                        count = count + 1;
                    }
                }
            }

            if (!string.IsNullOrEmpty(filters))
            {
                filters = "(" + filters + ")";
            }

            return filters;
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
                    else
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

                    codeTypeRequestParam.SortOrder = "Desc";
                }
                else
                {
                    string sortColumn = codeTypeRequestParam.Sort;
                    if (!isStateTable)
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
                    else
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

                    codeTypeRequestParam.SortOrder = "Asc";
                }
            }
            else
            {
                codeTypeRequestParam.SortOrder = "Asc";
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
