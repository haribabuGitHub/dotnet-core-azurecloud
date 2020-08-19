// <copyright file="ResourceController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using Claims.Common;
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
        /// The configuration keys.
        /// </summary>
        private IConfiguration configKeys;

        /// <summary>
        /// The connection string keys.
        /// </summary>
        private ConnectionStrings connectionStringKeys;

        /// <summary>
        /// The user login.
        /// </summary>
        private UserLogin userLogin = null;

        /// <summary>
        /// The client identifier.
        /// </summary>
        private int? clientId;

        /// <summary>
        /// The page size.
        /// </summary>
        private int pageSize = 10;

        /// <summary>
        /// The user name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// The DSN name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// the httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Gets or sets Request Scheme;
        /// </summary>
        private readonly bool isHttps = false;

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
        /// The resources.
        /// </summary>
        private IResources resource;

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
                    this.clientId = this.configKeys.GetValue<bool>("CloudDeployed") ? (this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int)) : default(int);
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
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = CommonFunctions.GetQueryStrings(this.Request);
            string start = string.Empty;
            start = requestParams.TryGetValue("start", out start) ? start : "0";
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            if (requestParams.Count > 0)
            {
                string queryStringData = CommonFunctions.PagingFromQueryString(requestParams, Convert.ToInt32(start));
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageId", new { pageid = pageid }), this.configKeys, this.isHttps) + queryStringData;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageId", new { pageid = pageid }), this.configKeys, this.isHttps) + "?start=" + start;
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
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = CommonFunctions.GetQueryStrings(this.Request);
            string start = string.Empty;
            start = requestParams.TryGetValue("start", out start) ? start : "0";
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            if (requestParams.Count > 0)
            {
                string queryStringData = CommonFunctions.PagingFromQueryString(requestParams, Convert.ToInt32(start));
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageName", new { pagename = pagename }), this.configKeys, this.isHttps) + queryStringData;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("PageResourcesByPageName", new { pagename = pagename }), this.configKeys, this.isHttps) + "?start=" + start;
            }

            link.Title = "Load Resources data";
            links.Add(link);
            return new OkObjectResult(new { links = links, title = "Resources" });
        }

        /// <summary>
        /// Gets the option global resources.
        /// </summary>
        /// <returns></returns>
        [HttpOptions]
        [Route("resources")]
        public IActionResult GetOptionGlobalResources()
        {
            List<Link> links = new List<Link>();
            Link link = new Link();
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            link.Href = CommonFunctions.FormatHref(this.Url.Link("GetGlobalResources", null), this.configKeys, this.isHttps);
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
        public IActionResult GetResourceByPageId([FromRoute]int pageid)
        {
                int start = this.Request.Query.TryGetValue("start", out StringValues pageStart) ? Convert.ToInt32(pageStart) : 0;
                string format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;

                switch (format)
                {
                    case "ux":
                        {
                            Resources pageResources = new Resources();
                            pageResources.Embedded.PageResources = this.resource.GetResourcesForPage(pageid, string.Empty, this.LanguageCode, this.ClientId, this.configKeys, this.connectionStringKeys);
            pageResources.Links = this.NoNavigationPage(this.configKeys, this.httpContextAccessor);
                            return new OkObjectResult(pageResources);
                        }

                    default:
                        {
                            return new OkObjectResult(this.FormatResonse(pageid, start));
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
        public IActionResult GetResourceByPageName([FromRoute]string pagename)
        {
            Resources pageResources = new Resources();
                string format = this.Request.Query.TryGetValue("format", out StringValues sformat) ? Convert.ToString(sformat) : string.Empty;
            int pageId = CommonFunctions.GetPageId(this.connectionStringKeys.ViewDataSource, pagename, this.ClientId);
                switch (format)
                {
                    case "ux":
                        {
                            Resources pageResources = new Resources();
                            pageResources.Embedded.PageResources = this.resource.GetResourcesForPage(pageId, string.Empty, this.LanguageCode, this.ClientId, this.configKeys, this.connectionStringKeys);
            pageResources.Links = this.NoNavigationPage(this.configKeys, this.httpContextAccessor);
                            return new OkObjectResult(pageResources);
                        }

                    default:
                        {
                            return new OkObjectResult(this.FormatResonse(pageId, start));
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
        public IActionResult GetGridState([FromRoute]string gridid)
        {
            return new OkObjectResult(this.resource.GetGridState(gridid, this.UserLogin, this.configKeys, this.connectionStringKeys));
        }

        /// <summary>
        /// Gets the global resources.
        /// </summary>
        /// <returns>the dictionary value.</returns>
        [HttpGet]
        [Route("resources", Name = "GetGlobalResources")]
        public IActionResult GetGlobalResources()
        {
            GlobalResourcesHalModel globalResourcesHalModel = new GlobalResourcesHalModel();
            globalResourcesHalModel.Embedded.GlobalResources = this.resource.GetGlobalResources(this.configKeys, this.UserLogin, this.connectionStringKeys);
            globalResourcesHalModel.Links = this.NoNavigationPage(this.configKeys, this.httpContextAccessor);
            return new OkObjectResult(globalResourcesHalModel);
        }

        /// <summary>
        /// Deletes the resources.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>bool value.</returns>
        [HttpDelete]
        [Route("resources/{key}", Name = "DeleteResources")]
        public IActionResult DeleteResources(string key)
        {
            bool success = default(bool);
            CommonFunctions.CacheTable cacheObject = new CommonFunctions.CacheTable(this.UserLogin.ClientId, this.configKeys);
            if (cacheObject.ContainsKey(key))
            {
                cacheObject.Remove(key);
                success = true;
            }

            return new OkObjectResult(success);
        }
        
	/// <summary>
        /// Noes the navigation page.
        /// </summary>
        /// <returns></returns>
        private NavigationLinks NoNavigationPage(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            NavigationLinks navigationLinks = new NavigationLinks();
            var request = httpContextAccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(configuration, isHttps);
            string baseRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), request.Request.Path.ToUriComponent());
            navigationLinks.Self = new Self() { Href = baseRequestUrl };
            return navigationLinks;
        }
        
        /// <summary>
        /// Formats the resonse.
        /// </summary>
        /// <param name="pageid">The pageid.</param>
        /// <param name="start">The start.</param>
        /// <returns>the object of HalResources model class.</returns>
        private HalResources FormatResonse(int pageid, int start)
        {
            HalResources halResources = new HalResources();
            if (pageid > 0)
            {
                Dictionary<string, string> requestParams = new Dictionary<string, string>();
                requestParams = CommonFunctions.GetQueryStrings(this.Request);
                Dictionary<string, string> pageResources = this.resource.GetResourcesForPage(pageid, string.Empty, this.LanguageCode, this.ClientId, this.configKeys, this.connectionStringKeys);
                halResources.Total = pageResources.Count;
                halResources.Embedded.PageResources = pageResources.Skip(start * this.pageSize).Take(this.pageSize).ToDictionary(dict => dict.Key, dict => dict.Value);
                halResources.CurrentPageNumber = start + 1;
                halResources.Start = start;
                halResources.Count = halResources.Embedded.PageResources.Count;
                halResources.Links = SqlHelper.GetNavigationLinks(requestParams, start, this.pageSize, this.httpContextAccessor, halResources.Total, this.configKeys);
            }
            else
            {
                halResources.Total = 0;
                halResources.Embedded.PageResources = new Dictionary<string, string>();
                halResources.CurrentPageNumber = 1;
                halResources.Start = start;
                halResources.Count = 0;
                halResources.Links = new NavigationLinks();
            }

            return halResources;
        }
    }
}