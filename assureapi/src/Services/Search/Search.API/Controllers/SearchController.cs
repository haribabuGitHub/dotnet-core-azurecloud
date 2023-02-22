// <copyright file="SearchController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Search.API.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Claims.Core.Handlers.AccessHandler;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json;
    using Search.Application.Models;
    using Search.Infrastructure.Adaptors;
    using Search.Infrastructure.Interface;

    /// <summary>
    /// SearchController.
    /// </summary>
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISearchHelper searchHelper;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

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
        /// <param name="httpContextAccessor">Http Conext Accessor.</param>
        public SearchController(ISearchHelper searchHelper, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.searchHelper = searchHelper;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Gets AuthenticationToken.
        /// </summary>
        private string AuthenticationToken
        {
            get
            {
                if (string.IsNullOrEmpty(this.authToken))
                {
                    this.Request.Headers.TryGetValue("Authorization", out StringValues value);
                    this.authToken = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.authToken;
            }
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
        /// Returns the search grid results.
        /// </summary>
        /// <param name="searchRun">searchRun.</param>
        /// <returns>Search Results.</returns>
        [Route("grid/{formname}", Name = "searchformgridstate")]
        [HttpPost]
        [ModuleAuthorize(tableName: "")]
        public IActionResult GetSearchGridState([FromBody] SearchRun searchRun)
        {
            string formname = this.Request.RouteValues["formname"].ToString();
            ApiResponse<Results> objSearchResponse;
            objSearchResponse = this.searchHelper.GetSearchResults(searchRun, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname);
            return new OkObjectResult(JsonConvert.SerializeObject(objSearchResponse.Embedded.State));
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

        /// <summary>
        /// Prints the search results.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <returns>Search Result Pdf.</returns>
        [Route("print/{formname}")]
        [HttpPost]
        public async Task<IActionResult> PrintSearchResultsAsync([FromBody] SearchRun objSearchRun)
        {
            SearchAdaptor objSearchAdaptor = null;
            ApiMessage objAPIMessage = null;
            try
            {
                objSearchRun.SendAllResults = true;
                objSearchAdaptor = new SearchAdaptor(this.UserLogin, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings);
                string formname = this.Request.RouteValues["formname"].ToString();
                var authTokenData = this.AuthenticationToken.Replace("bearer", string.Empty);
                var data = this.searchHelper.GetSearchResults(objSearchRun, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname);
                string printDataBase64 = objSearchAdaptor.PrintSearch(this.UserLogin, objSearchRun, data.Embedded.List, authTokenData, data.Embedded.State);
                return await Task.Run(() => this.Ok(printDataBase64));
            }
            catch (Exception ex)
            {
                objAPIMessage = new ApiMessage();
                objAPIMessage.Message = ex.Message;
                objAPIMessage.Type = MessageType.ERROR;
                return this.Ok(objAPIMessage);
            }
        }

        /// <summary>
        /// Exports the search results.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <returns>Excel Data.</returns>
        [Route("export/{formname}")]
        [HttpPost]
        public async Task<IActionResult> ExportSearchResults([FromBody] SearchRun objSearchRun)
        {
            SearchAdaptor objSearchAdaptor = null;
            ApiMessage objAPIMessage = null;
            string sortData = string.Empty;
            try
            {
                objSearchRun.SendAllResults = true;
                objSearchAdaptor = new SearchAdaptor(this.UserLogin, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings);
                string formname = this.Request.RouteValues["formname"].ToString();
                var authTokenData = this.AuthenticationToken.Replace("bearer", string.Empty);
                var data = this.searchHelper.GetSearchResults(objSearchRun, this.Request, this.UserLogin, this.configKeys, this.connectionStringKeys, formname);
                string printDataBase64 = objSearchAdaptor.ExportSearch(this.UserLogin, objSearchRun, data.Embedded.List, sortData, this.httpContextAccessor, authTokenData, data.Embedded.State);
                return await Task.Run(() => this.Ok(printDataBase64));
            }
            catch (Exception ex)
            {
                objAPIMessage = new ApiMessage();
                objAPIMessage.Message = ex.Message;
                objAPIMessage.Type = MessageType.ERROR;
                return this.Ok(objAPIMessage);
            }
        }

        /// <summary>
        /// SaveSearchField For User .
        /// </summary>
        /// <param name="field"> Field.</param>
        /// <param name="viewId">ViewId.</param>
        /// <param name="formName">Form Name.</param>
        /// <param name="type">Action Type.</param>
        /// <returns>Excel Data.</returns>
        [Route("updateSearchForUser/{viewId}/{formname}/{type}")]
        [HttpPost]
        public async Task<IActionResult> SaveFieldsForUser([FromBody] Field field, [FromRoute] int viewId, [FromRoute] string formName, [FromRoute] int type)
        {
            this.searchHelper.UpdateUserPrefXmlForSearchField(formName, viewId, field, this.UserLogin, type);
            return await Task.Run(() => this.Ok());
        }

        /// <summary>
        /// Set view as Default.
        /// </summary>
        /// <param name="objSearchRun">The object search run.</param>
        /// <returns>Updates View.</returns>
        [Route("{formname}/setDefaultView")]
        [HttpPost]
        public async Task<IActionResult> SetAsDefaultView([FromBody] SearchRun objSearchRun)
        {
            SearchAdaptor objSearchAdaptor = null;
            ApiMessage objAPIMessage = null;
            try
            {
                objSearchRun.SendAllResults = true;
                objSearchAdaptor = new SearchAdaptor(this.UserLogin, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings);
                string formname = this.Request.RouteValues["formname"].ToString();
                var data = this.searchHelper.UpdateUserPrefXmlForDefaultField(objSearchRun, this.userLogin, formname);
                return await Task.Run(() => this.Ok(data));
            }
            catch (Exception ex)
            {
                objAPIMessage = new ApiMessage();
                objAPIMessage.Message = ex.Message;
                objAPIMessage.Type = MessageType.ERROR;
                return this.Ok(objAPIMessage);
            }
        }
    }
}