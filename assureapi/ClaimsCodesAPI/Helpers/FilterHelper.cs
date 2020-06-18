using Claims.Common;
using Claims.Db;
using Claims.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;

namespace ClaimsCodesAPI.Helpers
{
    public static class FilterHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="includeHtmlFragment"></param>
        /// <returns></returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            return request.Query.Keys.Cast<string>().ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() :
                Sanitizer.GetSafeHtmlFragment(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);

        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dict"></param>
        /// <returns></returns>
        public static T DictionaryToObject<T>(IDictionary<string, string> dict) where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                    continue;
                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(item.Value, newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }
            return t;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestParams"></param>
        /// <param name="SearchCodeDesc"></param>
        /// <param name="clientId"></param>
        /// <param name="userLogin"></param>
        /// <param name="isStateTable"></param>
        /// <returns></returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, int SearchCodeDesc, int clientId, UserLogin userLogin, int oracleCaseIns, bool isStateTable = false)
        {
            string sFieldName = string.Empty;
            string filters = string.Empty;
            string sColumnName = string.Empty;
            bool m_bIsOracle = userLogin.objRiskmasterDatabase.DbType.Equals(eDatabaseType.DBMS_IS_ORACLE);
            // if bOracleCaseInSensitive is true will work with both case lower and upper
            bool bOracleCaseInSensitive = m_bIsOracle && ((oracleCaseIns == 1 || oracleCaseIns == -1) ? true : false);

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

            string sQuickLookupValue = requestParams.ContainsKey("qklookupvalue") ? requestParams.Where(x => x.Key.Contains("qklookupvalue")).FirstOrDefault().Value : "";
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

                if (Conversion.ConvertStrToBool(SearchCodeDesc.ToString()))
                {
                    filters = sShortCode + " LIKE '%" + sQuickLookupValue.ToUpper() + "%'" + escapeSequence;
                    filters += " OR " + sDesc + " LIKE '%" + sQuickLookupValue + "%'" + escapeSequence;
                }
                else
                    filters = sShortCode + " LIKE '" + sQuickLookupValue + "%'" + escapeSequence;

            }
            else
            {
                int count = 0;
                string filtervalue = string.Empty;
                foreach (var filterPair in requestParams.Where(x => x.Key.Contains("filter")))
                {
                    string filterKey = filterPair.Key.Split(new string[] { "|^|" }, StringSplitOptions.RemoveEmptyEntries).First();
                    if (count > 0 && !string.IsNullOrEmpty(filterKey) && !string.IsNullOrEmpty(filterPair.Value))
                    {
                        filters += "AND ";
                    }
                    if (!string.IsNullOrEmpty(filterKey) && !string.IsNullOrEmpty(filterPair.Value))
                    {
                        //filtervalue = WebUtility.HtmlDecode(filterPair.Value);                        
                        filtervalue = bOracleCaseInSensitive ? WebUtility.HtmlDecode(filterPair.Value).ToUpper() : WebUtility.HtmlDecode(filterPair.Value);
                        string ColumnName = filterKey.ToLower() == "shortcode" ? sShortCode : filterKey.ToLower() == "desc" ? sDesc : filterKey.ToLower() == "parentdesc" ? sParentDesc : "";
                        //filters = " " + filters + ColumnName + " LIKE '%" + filtervalue.ToUpper() + "%' ";
                        filters = " " + filters + ColumnName + " LIKE '%" + filtervalue + "%' ";
                    }
                    count = count + 1;
                }
            }

            if (!string.IsNullOrEmpty(filters))
            {
                filters = "(" + filters + ")";
            }

            return filters;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        internal static string GetQueryString(HttpRequest request, string key)
        {
            var queryStrings = request.Query;
            if (queryStrings == null)
                return string.Empty;

            var match = queryStrings.FirstOrDefault(kv => string.Compare(kv.Key, key, true) == 0);
            if (string.IsNullOrEmpty(match.Value))
                return string.Empty;

            return Sanitizer.GetSafeHtmlFragment(match.Value);
        }

 
    }
      
}
