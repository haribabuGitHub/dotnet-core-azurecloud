// <copyright file="SearchAdaptor.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Adaptors
{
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