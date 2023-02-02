// <copyright file="SearchAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Adaptors
{
    using System;
    using System.IO;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;
    using Search.Infrastructure.Helpers;

    /// <summary>
    /// The Adaptor Class.
    /// </summary>
    public class SearchAdaptor
    {
        private readonly IConfiguration configuration;
        private readonly ConnectionStrings connectionStrings;
        private readonly UserLogin userLogin;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchAdaptor"/> class.
        /// SearchAdaptor.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public SearchAdaptor(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.userLogin = userLogin;
        }

        /// <summary>
        /// Gets results data information.
        /// </summary>
        /// <param name="outSearchRun">SearchRun.</param>
        /// <param name="start">row start.</param>
        /// <param name="parentSysFormName">Parent SysFormName.</param>
        /// <param name="isPayAdvanceSearch">Pay Advance Search.</param>
        /// <param name="httpContextAccessor">HttpContextAccessor.</param>
        /// <param name="pageSize">pageSize.</param>
        /// <param name="sortOrder">sortOrder.</param>
        /// <returns>Out Results.</returns>
        public Results SearchRun(SearchRun outSearchRun, string start, string parentSysFormName, bool isPayAdvanceSearch, IHttpContextAccessor httpContextAccessor, int pageSize, string sortOrder)
        {
            Results outResult;
            ResultList outResultList;

            if (string.IsNullOrEmpty(outSearchRun.MaxResults))
            {
                outSearchRun.MaxResults = "0";
            }

            if (string.IsNullOrEmpty(outSearchRun.TotalRecords))
            {
                outSearchRun.TotalRecords = "0";
            }

            outSearchRun.RowStart = start;
            SysSettings objSettings = new SysSettings(this.userLogin.objRiskmasterDatabase.ConnectionString, this.userLogin.ClientId, this.configuration, this.connectionStrings);
            if (!objSettings.UseEntityRole && outSearchRun.CatId == 4)
            {
                this.SetTableRestrict(parentSysFormName, outSearchRun);
            }

            outResultList = new ResultList(this.userLogin, this.configuration, this.connectionStrings);
            outResult = outResultList.SearchRun(outSearchRun, isPayAdvanceSearch, httpContextAccessor, pageSize, sortOrder);
            return outResult;
        }

        /// <summary>
        /// Prints the search.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="outSearchRun">The out search run.</param>
        /// <param name="listData">The list data.</param>
        /// <param name="authToken">The Authentication Token.</param>
        /// <param name="state">The Grid state.</param>
        /// <returns>Print Results.</returns>
        public string PrintSearch(UserLogin userLogin, SearchRun outSearchRun, dynamic listData, string authToken, ClaimsGridState state)
        {
            ResultList outResultList;
            Results objSearchResultList = null;
            outResultList = new ResultList(userLogin, userLogin.Configuration, userLogin.ConnectionStrings, authToken);
            outResultList.IsOrgSec = userLogin.objRiskmasterDatabase.OrgSecFlag;
            MemoryStream printResult = outResultList.PrintSearchList(listData, objSearchResultList, outSearchRun, state);
            var printResultBase64 = Convert.ToBase64String(printResult.ToArray());
            return printResultBase64;
        }

        /// <summary>
        /// Exports the search.
        /// </summary>
        /// <param name="userLogin">The user login.</param>
        /// <param name="outSearchRun">The out search run.</param>
        /// <param name="listData">The list data.</param>
        /// <param name="sortData">The sort data.</param>
        /// <param name="httpContextAccessor">The httpContextAccessor.</param>
        /// <param name="authToken">The Authentication Token.</param>
        /// <param name="state">The Claims grid state.</param>
        /// <returns>Export Results.</returns>
        public string ExportSearch(UserLogin userLogin, SearchRun outSearchRun, dynamic listData, string sortData, IHttpContextAccessor httpContextAccessor, string authToken, ClaimsGridState state)
        {
            int pageSize = 0;
            ResultList outResultList;
            string printResultBase64 = string.Empty;
            bool returnValue = false;
            string pdfDocPath = string.Empty;
            Results objSearchResultList = null;
            Tuple<int, string> paramTuple = new Tuple<int, string>(pageSize, sortData);
            try
            {
                if (listData.Count > 0)
                {
                    outResultList = new ResultList(userLogin, userLogin.Configuration, userLogin.ConnectionStrings, authToken)
                    {
                        IsOrgSec = userLogin.objRiskmasterDatabase.OrgSecFlag,
                    };
                    MemoryStream exportResult = outResultList.ExportSearch(listData, ref objSearchResultList, outSearchRun, state, ref pdfDocPath, httpContextAccessor, paramTuple);

                    if (returnValue)
                    {
                        objSearchResultList.AdditionalParams.ExportToExcel = pdfDocPath;
                    }

                    printResultBase64 = Convert.ToBase64String(exportResult.ToArray());
                }

                return printResultBase64;
            }
            catch (RMAppException p_objException)
            {
                throw new RMAppException(Globalization.GetString("ResultList.SearchRun.Search", userLogin.ClientId), p_objException);
            }
        }

        private void SetTableRestrict(string parentSysFormName, SearchRun outSearchRun)
        {
            if (!string.IsNullOrEmpty(parentSysFormName) && parentSysFormName.ToLower() == "admintracking")
            {
                outSearchRun.TableRestrict = outSearchRun.FormName.ToLower() == "employee" ? "EMPLOYEES" : outSearchRun.FormName;
            }
            else
            {
                if (string.IsNullOrEmpty(outSearchRun.FormName))
                {
                    outSearchRun.TableRestrict = string.Empty;
                }
                else if (outSearchRun.FormName.ToLower() == "entity" || outSearchRun.FormName.ToLower() == "orghierarchy" || outSearchRun.FormName.ToLower() == "entitymaint")
                {
                    outSearchRun.TableRestrict = string.Empty;
                }
                else
                {
                    outSearchRun.TableRestrict = outSearchRun.FormName;
                }

                if (!string.IsNullOrEmpty(outSearchRun.FormName) && outSearchRun.FormName.ToLower() == "employee")
                {
                    outSearchRun.TableRestrict = "EMPLOYEES";
                }
            }
        }
    }
}