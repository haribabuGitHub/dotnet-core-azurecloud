// <copyright file="TaskRequestParamHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers.TaskManager
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Claims.Common;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// TaskRequestParamHelper.
    /// </summary>
    public static class TaskRequestParamHelper
    {
        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <returns>string filterExpression.</returns>
        internal static string GetLookupFilter(Dictionary<string, string> requestParams, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionstring)
        {
            string filterString = "name,startDateTime,endDateTime,taskName,description,status,nextRunDateTime,cronDescription";
            List<string> filterColumns;
            filterColumns = filterString.Split(",").ToList();
            int count = 0;
            string filterExpression = string.Empty;
            foreach (var filterPair in filterColumns)
            {
                ProcessFilter(requestParams, userLogin, configJson, connectionstring, ref count, ref filterExpression, filterPair);
            }

            return filterExpression;
        }

        /// <summary>
        /// Sorting Expression.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <returns>SortingExpression string.</returns>
        internal static string SortingExpression(Application.Models.TaskManager.JobsRequestParam requestParams)
        {
            string sortColumn = requestParams.Sort;
            if (requestParams.Sort.StartsWith('-'))
            {
                sortColumn = requestParams.Sort[1..];
                requestParams.SortOrder = "DESC";
            }
            else
            {
                requestParams.SortOrder = "ASC";
            }

            requestParams.SortColumn = sortColumn.ToLower() switch
            {
                "name" => "TASK_NAME",
                "nextrundatetime" => "NEXT_RUN_DTTM",
                "crondescription" => "CRON_DESCRIPTION",
                "status" => "JOB_STATE",
                "taskname" => "JOB_NAME",
                "description" => "DESCRIPTION",
                "startdate" => "START_DTTM",
                "enddate" => "END_DTTM",
                _ => string.Empty,
            };
            if ((!string.IsNullOrWhiteSpace(requestParams.SortOrder)) && (!string.Equals(requestParams.SortOrder, "none")) && !string.IsNullOrEmpty(requestParams.SortColumn))
            {
                return requestParams.SortColumn + " " + requestParams.SortOrder.ToUpper();
            }

            string sortExpression = requestParams.SortColumn;
            return sortExpression;
        }

        /// <summary>
        /// ProcessFilter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configJson">configJson.</param>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="count">count.</param>
        /// <param name="filterExpression">filterExpression.</param>
        /// <param name="filterPair">filterPair.</param>
        private static void ProcessFilter(Dictionary<string, string> requestParams, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionstring, ref int count, ref string filterExpression, string filterPair)
        {
            if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
            {
                string key = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Key;
                string value = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Value;
                if (count > 0 && !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    filterExpression = filterExpression.ToUpper() + " AND ";
                }

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    switch (key.ToLower())
                    {
                        case "name":
                            key = "TASK_NAME";
                            break;
                        case "nextrundatetime":
                            key = "NEXT_RUN_DTTM";
                            break;
                        case "crondescription":
                            key = "CRON_DESCRIPTION";
                            break;
                        case "status":
                            key = "JOB_STATE";
                            break;
                        case "taskname":
                            key = "JOB_NAME";
                            break;
                        case "description":
                            key = "DESCRIPTION";
                            break;
                        case "startdatetime":
                            key = "START_DTTM";
                            break;
                        case "enddatetime":
                            key = "END_DTTM";
                            break;
                    }

                    if (key.Equals("START_DTTM", StringComparison.InvariantCultureIgnoreCase) || key.Equals("END_DTTM", StringComparison.InvariantCultureIgnoreCase) || key.Equals("NEXT_RUN_DTTM", StringComparison.InvariantCultureIgnoreCase))
                    {
                        ProcessDateFilter(value, userLogin, configJson, connectionstring);
                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), Conversion.GetDate(Conversion.GetDateInServerFormat(value, userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionstring)).ToUpper());
                    }
                    else
                    {
                        key = SetKeyForOracle(connectionstring, key);

                        filterExpression = string.Format("{0} {1} LIKE '%{2}%'", filterExpression.ToUpper(), key.ToUpper(), value.ToUpper());
                    }
                }

                count++;
            }
        }

        private static string SetKeyForOracle(ConnectionStrings connectionstring, string key)
        {
            if (DbFactory.IsOracleDatabase(connectionstring.TaskManagerDataSource))
            {
                key = $"UPPER({key})";
            }

            return key;
        }

        private static void ProcessDateFilter(string value, UserLogin userLogin, IConfiguration configJson, ConnectionStrings connectionstring)
        {
            if (!DateTime.TryParseExact(value, Conversion.GetDateFormatForLanguageCode(userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionstring), null, DateTimeStyles.None, out _))
            {
                throw new RMAppException(string.Format(Globalization.GetString("TM.InvalidFilterDate", userLogin.ClientId, userLogin.objUser.NlsCode.ToString()), Conversion.GetDateFormatForLanguageCode(userLogin.objUser.NlsCode.ToString(), userLogin.ClientId, configJson, connectionstring)));
            }
        }
    }
}
