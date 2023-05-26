// <copyright file="SearchHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Xml;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;
    using Search.Infrastructure.Adaptors;
    using Search.Infrastructure.Helpers;
    using Search.Infrastructure.Interface;
    using Results = Search.Application.Models.Results;

    /// <summary>
    /// SearchHelper class.
    /// </summary>
    public class SearchHelper : ISearchHelper
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly LinkGenerator linkGenerator;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchHelper"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">conext accessor.</param>
        /// <param name="generator">link generator.</param>
        public SearchHelper(IHttpContextAccessor httpContextAccessor, LinkGenerator generator)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.linkGenerator = generator;
        }

        /// <summary>
        /// GetSearchResults.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>Seach Results.</returns>
        public ApiResponse<Results> GetSearchResults(SearchRun objSearchRun, HttpRequest httpRequest, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname)
        {
            this.DecryptFieldLink(objSearchRun);
            int start = 0;
            string sortColumn = string.Empty;
            SearchResult result = new SearchResult();
            ResultList resultList = new ResultList(userLogin, configuration, connectionStrings);
            SearchAdaptor objSearchAdaptor = new SearchAdaptor(userLogin, configuration, connectionStrings);
            string pageStart = CommonFunctions.GetQueryString(httpRequest, "_start") != string.Empty ? CommonFunctions.GetQueryString(httpRequest, "_start") : "0";
            string sortOrder = CommonFunctions.GetQueryString(httpRequest, "_sortorder");
            if (!string.IsNullOrEmpty(NavigationLinkHelper.GetQueryString(httpRequest, "_sort")))
            {
                sortColumn = NavigationLinkHelper.GetQueryString(httpRequest, "_sort");
            }

            objSearchRun.SortFields = sortColumn;
            string parentSysFormName = CommonFunctions.GetQueryString(httpRequest, "parentSysFormName");
            bool isPayAdvanceSearch = Conversion.ConvertStrToBool(CommonFunctions.GetQueryString(httpRequest, "isPayAdvanceSearch"));
            objSearchRun.CatId = this.SearchFormName(ref formname);
            objSearchRun.FormName = formname;
            if (Convert.ToUInt64(objSearchRun.PageSize) < 1)
            {
                objSearchRun.PageSize = Convert.ToString(resultList.GetRecordsPerPage());
            }

            int pageSize = Convert.ToInt32(objSearchRun.PageSize);
            Dictionary<string, string> requestParams = NavigationLinkHelper.GetQueryStrings(httpRequest);
            if (!string.IsNullOrEmpty(NavigationLinkHelper.GetQueryString(httpRequest, "_num")) && Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_num")) != 0)
            {
                pageSize = Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_num"));
            }

            if (NavigationLinkHelper.GetQueryString(httpRequest, "_start") == string.Empty)
            {
                start = (NavigationLinkHelper.GetQueryString(httpRequest, "_start") != string.Empty ? Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_start")) : 0) + 1;
            }
            else
            {
                this.CalculateStart(ref start, pageSize, httpRequest);
            }

            start--;
            Results objResult = objSearchAdaptor.SearchRun(objSearchRun, pageStart, parentSysFormName, isPayAdvanceSearch, this.httpContextAccessor, pageSize, sortOrder);
            result.SearchResults = objResult;

            if (objSearchRun.SendAllResults)
            {
                pageSize = Convert.ToInt32(objResult.AdditionalParams.TotalCount);
            }

            ApiResponse<Results> objSearchResponse = new ApiResponse<Results>()
            {
                Embedded = objResult,
                Links = NavigationLinkHelper.GetNavigationLinks(requestParams, start, pageSize, this.httpContextAccessor, Convert.ToInt32(objResult.AdditionalParams.TotalCount), configuration),
            };
            return objSearchResponse;
        }

        /// <summary>
        /// search form options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>dynamic.</returns>
        public dynamic SearchFormOptions(UserLogin userLogin, HttpRequest httpRequest, IConfiguration configuration, ConnectionStrings connectionStrings, string formname)
        {
            SearchOptions objSearchOptions = new SearchOptions(configuration, connectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator);
            int catID = this.SearchFormName(ref formname);
            return objSearchOptions.SearchFormOptions(formname, httpRequest, catID);
        }

        /// <summary>
        /// search view options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <param name="viewId">view id.</param>
        /// <returns>dynamic.</returns>
        public dynamic SearchViewOptions(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname, int viewId)
        {
            SearchOptions objSearchOptions = new SearchOptions(configuration, connectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator);
            int catID = this.SearchFormName(ref formname);
            return objSearchOptions.SearchFormViewOptions(formname, viewId, catID);
        }

        /// <summary>
        /// flexible search options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>dynamic.</returns>
        public dynamic FlexibleSearchOptions(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname)
        {
            SearchOptions objSearchOptions = new SearchOptions(configuration, connectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator);
            return objSearchOptions.FlexibleSearchOptions(formname);
        }

        /// <summary>
        /// search views.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">form name.</param>
        /// <returns>list of serach views based on search categories.</returns>
        public ApiResponse<ViewList> GetSearchFormViews(HttpRequest request, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname)
        {
            int catId = this.SearchFormName(ref formname);
            SearchOptions objSearchOptions = new SearchOptions(configuration, connectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator, request);
            return objSearchOptions.GetSearchFormViews(catId, formname);
        }

        /// <summary>
        /// Get Search View Definition based on search view name.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">form name.</param>
        /// <param name="viewId">viewId.</param>
        /// <returns>search view definition.</returns>
        public SearchRun GetSearchViewDefinition(HttpRequest request, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname, int viewId)
        {
            int catId = this.SearchFormName(ref formname);
            SearchOptions objSearchOptions = new SearchOptions(configuration, connectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator, request);
            return objSearchOptions.GetSearchRunObject(catId, viewId, formname);
        }

        /// <summary>
        /// Update UserPrefXml for Search Field.
        /// </summary>
        /// <param name="formName">formName.</param>
        /// <param name="viewId">View Id.</param>
        /// <param name="removedField">Remove Field.</param>
        /// <param name="userLogin"> User Login.</param>
        /// <param name="actionType"> Add/Edit.</param>
        /// <returns>search view definition.</returns>
        public bool UpdateUserPrefXmlForSearchField(string formName, int viewId, Field removedField, UserLogin userLogin, int actionType)
        {
            SearchOptions objSearchOptions = new SearchOptions(userLogin.Configuration, userLogin.ConnectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator);
            XmlDocument userPrefXml = objSearchOptions.GetUserPrefNode(userLogin.UserId);
            bool isNewRecord = true;
            if (userPrefXml != null)
            {
                isNewRecord = false;
            }
            else
            {
                userPrefXml = new XmlDocument();
            }

            objSearchOptions.CreateUserPrefXML(userPrefXml);
            objSearchOptions.InsertNodeInUserPrefXML(userPrefXml, removedField, formName, viewId, actionType);
            objSearchOptions.SaveUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, userPrefXml.InnerXml, isNewRecord);
            return true;
        }

        /// <summary>
        /// Update UserPrefXml for Search Field.
        /// </summary>
        /// <param name="objSearchRun">view object.</param>
        /// <param name="userLogin">User Login Object.</param>
        /// <param name="formName">Form Name.</param>
        /// <returns>search view definition.</returns>
        public bool UpdateUserPrefXmlForDefaultField(SearchRun objSearchRun, UserLogin userLogin, string formName)
        {
            SearchOptions objSearchOptions = new SearchOptions(userLogin.Configuration, userLogin.ConnectionStrings, userLogin, this.httpContextAccessor, this.linkGenerator);
            XmlDocument userPrefXml = objSearchOptions.GetUserPrefNode(userLogin.UserId);
            bool isNewRecord = true;
            if (userPrefXml != null)
            {
                isNewRecord = false;
            }
            else
            {
                userPrefXml = new XmlDocument();
            }

            objSearchOptions.CreateUserPrefXML(userPrefXml);
            objSearchOptions.SetDefaultUserPrefXML(userPrefXml, formName, objSearchRun);
            objSearchOptions.SaveUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, userPrefXml.InnerXml, isNewRecord);
            return true;
        }

        private void CalculateStart(ref int start, int pageSize, HttpRequest httpRequest)
        {
            if (pageSize == 1)
            {
                int startPage = Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_start"));
                start = startPage - 1;
            }
            else
            {
                start = Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_start")) / pageSize == 0 ? 1 : (Convert.ToInt32(NavigationLinkHelper.GetQueryString(httpRequest, "_start")) / pageSize) + 1;
            }
        }

        private int SearchFormName(ref string formname)
        {
            int catID = 0;
            switch (formname.ToUpper())
            {
                case "CLAIMS":
                case "CLAIM":
                    catID = ConstGlobals.CLAIMSEARCH;
                    formname = "CLAIM";
                    break;
                case "ENTITY":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "ENTITY";
                    break;
                case "FUNDS":
                    catID = ConstGlobals.PAYMENTSEARCH;
                    formname = "FUNDS";
                    break;
                case "ADJUSTERS":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "ADJUSTERS";
                    break;
                case "WC_DEF_CLAIM_ADMIN":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "WC_DEF_CLAIM_ADMIN";
                    break;
                case "CLAIM_ADMIN_TPA":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "CLAIM_ADMIN_TPA";
                    break;
                case "INSURERS":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "INSURERS";
                    break;
                case "DEFAULT_PARENT":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "DEFAULT_PARENT";
                    break;
                case "TAX_ENTITY":
                    catID = ConstGlobals.ENTITYSEARCH;
                    formname = "TAX_ENTITY";
                    break;
                default:
                    catID = ConstGlobals.ENTITYSEARCH;
                    break;
            }

            return catID;
        }

        /// <summary>
        /// Decrypt FieldLink.
        /// </summary>
        /// <param name="objSearchRun">SearchRun.</param>
        private void DecryptFieldLink(SearchRun objSearchRun)
        {
            if (objSearchRun.SearchFields != null)
            {
                objSearchRun.SearchFields.ForEach(searchproperty =>
                {
                    searchproperty.FieldLink = RMCryptography.DecryptString(searchproperty.FieldLink);
                });
            }

            if (objSearchRun.DisplayFields != null)
            {
                objSearchRun.DisplayFields.ForEach(displayproperty =>
                {
                    displayproperty.FieldLink = RMCryptography.DecryptString(displayproperty.FieldLink);
                });
            }
        }
    }
}