// <copyright file="ResourceController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using Claims.Cache;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.ResourceAPI.Helpers;
    using Claims.ResourceAPI.Models;
    using Claims.ResourceAPI.Resources;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// ResourceController class.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.ControllerBase" />
    [Authorize]
    [ApiController]
    public class ResourceController : ControllerBase
    {
        /// <summary>
        /// the httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// The configuration keys.
        /// </summary>
        private readonly IConfiguration configKeys;

        /// <summary>
        /// The connection string keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The page size.
        /// </summary>
        private readonly int pageSize = 10;

        /// <summary>
        /// The resources.
        /// </summary>
        private readonly IResources resource;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceController"/> class.
        /// </summary>
        /// <param name="resources">the resources.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="httpContextAccessor">the httpContextAccessor.</param>
        public ResourceController(IResources resources, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.resource = resources;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
        }

        /// <summary>
        /// Gets the user login.
        /// </summary>
        /// <value>
        /// The user login.
        /// </value>
        public UserLogin UserLogin
        {
            get
            {
                if (object.ReferenceEquals(this.userLogin, null))
                {
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        protected virtual int ClientId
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
        /// Gets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        protected virtual string UserName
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
        /// Gets the name of the DSN.
        /// </summary>
        /// <value>
        /// The name of the DSN.
        /// </value>
        protected virtual string DSNName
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
        /// Gets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        private string LanguageCode
        {
            get
            {
                return this.UserLogin.objUser.NlsCode.ToString();
            }
        }

        /// <summary>
        /// Gets the options resource by page identifier.
        /// </summary>
        /// <param name="pageid">The pageid.</param>
        /// <returns>the dictionary value.</returns>
        [HttpOptions]
        [Route("pages/{pageid:int}/resources")]
        public IActionResult GetOptionsResourceByPageId(int pageid)
        {
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            int start = CommonFunctions.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(CommonFunctions.GetQueryString(this.Request, "_start")) : 0;
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            int sizeOfPage = this.Request.Query.TryGetValue("_num", out StringValues numIdentifier) ? Convert.ToInt32(numIdentifier) : this.pageSize;
            start = start == 0 ? 0 : start / sizeOfPage;
            if (requestParams.Count > 0)
            {
                string queryStringData = pageLinkBuilder.PagingFromQueryStringNoCount(requestParams, Convert.ToInt32(start), sizeOfPage);
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageId", new { pageid = pageid }), this.configKeys, this.isHttps) + queryStringData;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageId", new { pageid = pageid }), this.configKeys, this.isHttps);
            }

            link.Title = "Load Resources data";
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "Resources" });
        }

        /// <summary>
        /// Gets the name of the options resource by page.
        /// </summary>
        /// <param name="pagename">The pagename.</param>
        /// <returns>the dictionary value.</returns>
        [HttpOptions]
        [Route("pages/{pagename}/resources")]
        public IActionResult GetOptionsResourceByPageName(string pagename)
        {
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            int start = CommonFunctions.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(CommonFunctions.GetQueryString(this.Request, "_start")) : 0;
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            int sizeOfPage = this.Request.Query.TryGetValue("_num", out StringValues numIdentifier) ? Convert.ToInt32(numIdentifier) : this.pageSize;
            start = start == 0 ? 0 : start / sizeOfPage;
            if (requestParams.Count > 0)
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageName", new { pagename = pagename }), this.configKeys, this.isHttps) + pageLinkBuilder.PagingFromQueryStringNoCount(requestParams, Convert.ToInt32(start), sizeOfPage);
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageName", new { pagename = pagename }), this.configKeys, this.isHttps);
            }

            link.Title = "Load Resources data";
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "Resources" });
        }

        /// <summary>
        /// Gets the option global resources.
        /// </summary>
        /// <returns>Resources.</returns>
        [HttpOptions]
        [Route("resources")]
        public IActionResult GetOptionGlobalResources()
        {
            PageLinkBuilder pageLinkBuilder = new PageLinkBuilder();
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            int start = CommonFunctions.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(CommonFunctions.GetQueryString(this.Request, "_start")) : 0;
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            int sizeOfPage = this.Request.Query.TryGetValue("_num", out StringValues numIdentifier) ? Convert.ToInt32(numIdentifier) : this.pageSize;
            start = start == 0 ? 0 : start / sizeOfPage;
            if (requestParams.Count > 0)
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("GetGlobalResources", null), this.configKeys, this.isHttps) + pageLinkBuilder.PagingFromQueryStringNoCount(requestParams, Convert.ToInt32(start), sizeOfPage);
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("GetGlobalResources", null), this.configKeys, this.isHttps);
            }

            link.Title = "Load Global Resources data";
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "Global Resources" });
        }

        /// <summary>
        /// Gets the resource by page identifier.
        /// </summary>
        /// <param name="pageid">The page identifier.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("pages/{pageid:int}/resources", Name = "PageResourcesByPageId")]
        public IActionResult GetResourceByPageId([FromRoute] int pageid)
        {
            string format;
            int sizeOfPage, start;
            this.ProcessQueryData(out format, out sizeOfPage, out start);

            ResourceHelper helper = new ResourceHelper();
            Dictionary<string, object> resources = this.resource.GetLocalResourcesForPage(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys, pageid, string.Empty, this.LanguageCode);
            switch (format)
            {
                case "all":
                    {
                        Resources pageResources = new Resources();
                        pageResources.Embedded.PageResources = resources;
                        pageResources.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, resources.Count, this.httpContextAccessor, resources.Count, this.configKeys, format);
                        return new OkObjectResult(pageResources);
                    }

                default:
                    {
                        start--;
                        return new OkObjectResult(helper.FormatResourceResonse(resources, start, sizeOfPage, this.Request, this.configKeys, this.httpContextAccessor));
                    }
            }
        }

        /// <summary>
        /// Gets the resource by page name.
        /// </summary>
        /// <param name="pagename">Name of the page.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("pages/{pagename}/resources", Name = "PageResourcesByPageName")]
        public IActionResult GetResourceByPageName([FromRoute] string pagename)
        {
            string format;
            int sizeOfPage, start;
            this.ProcessQueryData(out format, out sizeOfPage, out start);
            ResourceHelper helper = new ResourceHelper();
            int pageId = CommonFunctions.GetPageId(this.connectionStringKeys.ViewDataSource, pagename);
            if (pageId.Equals(0))
            {
                throw new RMAppException(Globalization.GetString("InValidPage", this.ClientId));
            }

            Dictionary<string, object> resources = this.resource.GetLocalResourcesForPage(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys, pageId, string.Empty, this.LanguageCode);
            switch (format)
            {
                case "all":
                    {
                        Resources pageResources = new Resources();
                        pageResources.Embedded.PageResources = resources;
                        pageResources.Links = CommonFunctions.GetNavigationLinks(CommonFunctions.GetQueryStrings(this.Request), start, resources.Count, this.httpContextAccessor, resources.Count, this.configKeys, format);
                        return new OkObjectResult(pageResources);
                    }

                default:
                    {
                        start--;
                        return new OkObjectResult(helper.FormatResourceResonse(resources, start, sizeOfPage, this.Request, this.configKeys, this.httpContextAccessor));
                    }
            }
        }

        /// <summary>
        /// Gets the state of the grid.
        /// </summary>
        /// <param name="gridid">The grid identifier.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("grids/{gridid}/state", Name = "GridState")]
        public IActionResult GetGridState([FromRoute] string gridid)
        {
            return new OkObjectResult(this.resource.GetGridState(gridid, this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Saves the state of the grid.
        /// </summary>
        /// <param name="gridid">The grid identifier.</param>
        /// <param name="gridState">Grid State.</param>
        /// <returns>the dictionary value.</returns>
        [HttpPost]
        [Route("grids/{gridid}/state", Name = "GridState")]
        public IActionResult SaveGridState([FromRoute] string gridid, [FromBody] string gridState)
        {
            return new OkObjectResult(this.resource.SaveGridState(gridid, gridState, this.UserLogin));
        }

        /// <summary>
        /// Gets the view of the grid.
        /// </summary>
        /// <param name="gridid">The grid identifier.</param>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("grids/{gridid}/view", Name = "GridView")]
        public IActionResult GetGridView([FromRoute] string gridid)
        {
            return this.Ok(this.resource.GetGridView(gridid, this.connectionStringKeys));
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("resources", Name = "GetGlobalResources")]
        public IActionResult GetGlobalResources()
        {
            string format;
            int sizeOfPage, start;
            this.ProcessQueryData(out format, out sizeOfPage, out start);
            ResourceHelper helper = new ResourceHelper();
            return new OkObjectResult(this.resource.GetGlobalResources(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.configKeys, format, start, sizeOfPage, this.Request, this.httpContextAccessor, this.UserLogin, this.connectionStringKeys));
        }

        /// <summary>
        /// Delete the resources.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>bool value.</returns>
        [HttpDelete]
        [Route("resources/{key}", Name = "DeleteResources")]
        public IActionResult DeleteResources(string key)
        {
            LocalCache localCache = new LocalCache(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.UserLogin.ClientId, this.configKeys, this.connectionStringKeys);
            localCache.RemoveAnyKeyFromCache(key);
            bool success = true;
            return new OkObjectResult(success);
        }

        /// <summary>
        /// Gets the LastUpdated.
        /// </summary>
        /// <returns>LastUpdate.</returns>
        [HttpGet]
        [Route("resources/lastupdated", Name = "GetLastUpdated")]
        public IActionResult GetLastUpdated()
        {
            LastUpdated resourceLastUpdatedResponse = this.resource.GetLastUpdated(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.configKeys, this.Request, this.httpContextAccessor, this.UserLogin, this.connectionStringKeys);
            return this.Ok(resourceLastUpdatedResponse);
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>this is a test route.</returns>
        [HttpGet]
        [Route("resourcetest")]
        [AllowAnonymous]
        public IActionResult ResourceTest()
        {
            string success = "Connected With Resource Services";
            return new OkObjectResult(success);
        }

        private void ProcessQueryData(out string format, out int sizeOfPage, out int start)
        {
            Dictionary<string, string> requestParams = CommonFunctions.GetQueryStrings(this.Request);
            format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
            sizeOfPage = requestParams.ContainsKey("_num") ? Convert.ToInt32(requestParams["_num"]) : this.pageSize;
            start = 0;
            string startNumber = CommonFunctions.GetQueryString(this.Request, "_start");
            if (startNumber == string.Empty)
            {
                start = (startNumber != string.Empty ? Convert.ToInt32(startNumber) : 0) + 1;
            }
            else
            {
                if (sizeOfPage == 1)
                {
                    int startPage = Convert.ToInt32(startNumber);
                    start = startPage - 1;
                }
                else
                {
                    start = Convert.ToInt32(startNumber) / sizeOfPage == 0 ? 1 : (Convert.ToInt32(startNumber) / sizeOfPage) + 1;
                }
            }
        }
    }
}