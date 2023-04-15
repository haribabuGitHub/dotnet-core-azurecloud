// <copyright file="ISearchHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Infrastructure.Interface
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Search.Application.Models;

    /// <summary>
    /// ISearchHelper.
    /// </summary>
    public interface ISearchHelper
    {
        /// <summary>
        /// GetSearchResults.
        /// </summary>
        /// <param name="objSearchRun">objSearchRun.</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>search results.</returns>
        public ApiResponse<Application.Models.Results> GetSearchResults(SearchRun objSearchRun, HttpRequest httpRequest, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname);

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
        public SearchRun GetSearchViewDefinition(HttpRequest request, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname, int viewId);

        /// <summary>
        /// search form options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="httpRequest">httpRequest.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>dynamic.</returns>
        public dynamic SearchFormOptions(UserLogin userLogin, HttpRequest httpRequest, IConfiguration configuration, ConnectionStrings connectionStrings, string formname);

        /// <summary>
        /// search views.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">form name.</param>
        /// <returns>list of serach views based on search categories.</returns>
        public ApiResponse<ViewList> GetSearchFormViews(HttpRequest request, UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname);

        /// <summary>
        /// search view options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <param name="viewId">view id.</param>
        /// <returns>dynamic.</returns>
        public dynamic SearchViewOptions(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname, int viewId);

        /// <summary>
        /// flexible search options.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        /// <param name="formname">formname.</param>
        /// <returns>dynamic.</returns>
        public dynamic FlexibleSearchOptions(UserLogin userLogin, IConfiguration configuration, ConnectionStrings connectionStrings, string formname);

        /// <summary>
        /// Update UserPrefXml for Search Field.
        /// </summary>
        /// <param name="formName">formName.</param>
        /// <param name="viewId">View Id.</param>
        /// <param name="removedField">Remove Field.</param>
        /// <param name="userLogin"> User Login.</param>
        /// <param name="actionType"> Add/Edit.</param>
        /// <returns>search view definition.</returns>
        public bool UpdateUserPrefXmlForSearchField(string formName, int viewId, Field removedField, UserLogin userLogin, int actionType);

        /// <summary>
        /// Update UserPrefXml for default.
        /// </summary>
        /// <param name="objSearchRun">view object.</param>
        /// <param name="userLogin">login User object.</param>
        /// <returns>search view definition.</returns>
        public bool UpdateUserPrefXmlForDefaultField(SearchRun objSearchRun, UserLogin userLogin, string formName);
    }
}