// <copyright file="SearchController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.API.Controllers
{
    using System;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using global::Search.Application.Models;
    using global::Search.Infrastructure.Interface;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// SearchController.
    /// </summary>
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchHelper searchHelper;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;
        private int? clientId;
        private UserLogin userLogin = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchController"/> class.
        /// </summary>
        /// <param name="searchHelper">searchHelper.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        public SearchController(ISearchHelper searchHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            this.searchHelper = searchHelper;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Gets the userlogin.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        private UserLogin UserLogin
        {
            get
            {
                if (this.userLogin is null)
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets userName.
        /// </summary>
        private string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets dSNName.
        /// </summary>
        private string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(this.dsnName))
                {
                    this.Request.Headers.TryGetValue("dsnName", out StringValues value);
                    this.dsnName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.dsnName;
            }
        }

        /// <summary>
        /// Gets clientId.
        /// </summary>
        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    if (this.configKeys.GetValue<bool>("CloudDeployed"))
                    {
                        this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ?
                        Convert.ToInt32(RMCryptography.DecryptString(value)) : 0;
                    }
                    else
                    {
                        this.clientId = default(int);
                    }
                }

                return this.clientId.Value;
            }
        }

        /// <summary>
        /// Returns the search results.
        /// </summary>
        /// <param name="searchRun">searchRun.</param>
        /// <returns>Search Results.</returns>
        [Route("{formname}", Name = "searchformresults")]
        [HttpPost]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchResults([FromBody] SearchRun searchRun)
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.GetSearchResults(searchRun, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname));
        }

        /// <summary>
        /// Returns the form options.
        /// </summary>
        /// <param name="searchRun">searchRun.</param>
        /// <returns>Search Results.</returns>
        [Route("{formname}", Name = "searchformoptions")]
        [HttpOptions]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchFormOptions()
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.SearchFormOptions(this.UserLogin, this.Request, this.configKeys, this.connectionStringKeys, formname));
        }

        /// <summary>
        /// Returns the list of search views.
        /// </summary>
        /// <param name="searchRun">searchRun.</param>
        /// <returns>Search Results.</returns>
        [Route("{formname}/searchviews", Name = "searchformviews")]
        [HttpGet]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchFormViews()
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.GetSearchFormViews(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname));
        }

        /// <summary>
        /// Returns the search view definition.
        /// </summary>
        /// <param name="viewId">search view id.</param>
        /// <returns>Search View Difinition.</returns>
        [Route("{formname}/searchview/{viewId}", Name = "searchformviewdefinition")]
        [HttpGet]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchViewDefinition(int viewId)
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.GetSearchViewDefinition(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname, viewId));
        }

        /// <summary>
        /// Returns the search views options.
        /// </summary>
        /// <param name="viewId">serach view id.</param>
        /// <returns>Search Results.</returns>
        [Route("{formname}/searchview/{viewId}", Name = "searchformviewoptions")]
        [HttpOptions]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchViewsOptions(int viewId)
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.SearchViewOptions(this.UserLogin, this.configKeys, this.connectionStringKeys, formname, viewId));
        }

        /// <summary>
        /// Returns the search request template to perform flexible search.
        /// </summary>
        /// <param name="searchCategoryId">searchCategoryId.</param>
        /// <returns>Complete Search Dictionary.</returns>
        [Route("{formname}/flexiblesearchtemplate", Name = "flexiblesearchrequestremplate")]
        [HttpGet]
        [ModuleAuthorize(tableName: "", smsFunctionName: "flexiblesearch")]
        public IActionResult GetFlexibleSearchRequestTemplate()
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.GetSearchViewDefinition(this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname, 0));
        }

        /// <summary>
        /// Returns the options for flexible search.
        /// </summary>
        /// <param name="searchCategoryId">searchCategoryId.</param>
        /// <returns>Complete Search Dictionary.</returns>
        [Route("{formname}/flexiblesearchtemplate", Name = "flexiblesearchoptions")]
        [HttpOptions]
        [ModuleAuthorize(tableName: "", smsFunctionName: "flexiblesearch")]
        public IActionResult FlexibleSearchOptions()
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            return new OkObjectResult(this.searchHelper.FlexibleSearchOptions(this.UserLogin, this.configKeys, this.connectionStringKeys, formname));
        }
    }
}
