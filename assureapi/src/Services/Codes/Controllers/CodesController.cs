// <copyright file="CodesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.CodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.CodesAPI.Helpers;
    using Claims.CodesAPI.Helpers.CodesManager;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// The Codes Controller.
    /// </summary>
    //[Authorize]
    [Route("codestable/{codetablename}/codes")]
    [ApiController]
    public class CodesController : ControllerBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodesController"/> class.
        /// The Codes Controller.
        /// </summary>
        /// <param name="codesListManager">codesListManager.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public CodesController(ICodesListManager codesListManager, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor, IFileProvider fileProvider)
        {
            this.codesListManager = codesListManager;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
            this.fileProvider = fileProvider;
        }

        /// <summary>
        /// Gets the userlogin.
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
        /// Gets clientid.
        /// </summary>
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
        /// Gets username.
        /// </summary>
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
        /// Gets dsnname.
        /// </summary>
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
        /// The file provider.
        /// </summary>
        private readonly IFileProvider fileProvider;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        private readonly IHttpContextAccessor httpContextAccessor;
        private ICodesListManager codesListManager;
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private ConnectionStrings connectionStringKeys;
        private int? clientId;
        private SysSettings sysSettings = null;
        private UserLogin userLogin = null;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        /// <summary>
        /// Authentication Token.
        /// </summary>
        private string authToken = string.Empty;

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
        /// The Codes Action.
        /// </summary>
        /// <returns>Codes.</returns>
        [Route("", Name = "ClaimsCodes")]
        [HttpGet]
        public async Task<IActionResult> Codes()
        {
            CodesListManager objCodeList = null;
            LookupCodeList objLookupCodeList = null;
            CodeListType codeListType = null;
            string sRecordsPerPage = string.Empty;
            string allCodes = string.Empty;
            string lookupSearchFilter = string.Empty;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            try
            {
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                CodeTypeRequestParam p_objRequest = new CodeTypeRequestParam();

                p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequestParam>(requestParams);

                p_objRequest.TableName = (string)this.Request.RouteValues["codetablename"];
                this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);

                lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, this.sysSettings.SearchCodeDescription, this.ClientId, this.UserLogin, this.sysSettings.OracleCaseIns, !string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));

                int res = 0;
                if (!int.TryParse(p_objRequest.Filter, out res))
                {
                    p_objRequest.Filter = string.IsNullOrEmpty(p_objRequest.Filter) ? lookupSearchFilter : "(" + p_objRequest.Filter + ") " + ((!string.IsNullOrEmpty(lookupSearchFilter)) ? " AND " + lookupSearchFilter : ""); ;
                }

                int pageSize = Conversion.ConvertObjToInt(this.sysSettings.CodeUserLimit, this.ClientId);
                if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_num")))
                {
                    pageSize = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_num"));
                }

                int start = 0;
                if (FilterHelper.GetQueryString(this.Request, "_start") == string.Empty)
                {
                    start = (FilterHelper.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) : 0) + 1;
                }
                else
                {
                    if (pageSize == 1)
                    {
                        int startPage = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start"));
                        start = startPage - 1;
                    }
                    else
                    {
                        start = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) / pageSize == 0 ? 1 : (Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) / pageSize) + 1;
                    }
                }

                objLookupCodeList = new LookupCodeList();

                objCodeList = new CodesListManager(this.ClientId, this.UserLogin, this.configKeys, this.connectionStringKeys, pageSize, this.AuthenticationToken)
                {
                    userid = this.UserLogin.UserId,
                    OrgSec = this.UserLogin.objRiskmasterDatabase.OrgSecFlag,
                    bIsMobileAdjuster = (p_objRequest.bIsMobileAdjuster == true) ? true : false,
                    DBID = this.UserLogin.objRiskmasterDatabase.DataSourceId.ToString(),
                };
                string tempTableName = !string.IsNullOrEmpty(p_objRequest.TableName) ? p_objRequest.TableName.Replace("'", "''") : string.Empty;
                allCodes = FilterHelper.GetQueryString(this.Request, "allcodes");

                if (Conversion.ConvertObjToBool(allCodes, this.ClientId))
                {
                    p_objRequest.ShowCodesInMultiplePages = false;
                    pageSize = int.MaxValue;
                    objCodeList.AllCodes = true;
                }
                else
                {
                    objCodeList.AllCodes = false;
                }

                this.codesListManager = objCodeList;
                if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_sort")))
                {
                    string sortColumn = FilterHelper.GetQueryString(this.Request, "_sort");
                    p_objRequest.Sort = sortColumn;
                    FilterHelper.SortingParam(p_objRequest, p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));
                }

                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    FilterHelper.OracleCaseInsensitiveString(p_objRequest, this.UserLogin, this.sysSettings.OracleCaseIns);
                }

                codeListType = this.codesListManager.GetCodes(p_objRequest, tempTableName, this.UserLogin.objRiskmasterDatabase.DataSourceId.ToString(), start, this.UserLogin.objUser.NlsCode, p_objRequest.ShowCodesInMultiplePages);

                if (codeListType != null)
                {
                    start--;
                    Helper.CreateResponse(objLookupCodeList, codeListType, allCodes, this.ClientId, start, pageSize, requestParams, this.httpContextAccessor, this.configKeys);
                }
                else
                {
                    Helper.NoRecord(objLookupCodeList, start, pageSize);
                }

                return await Task.Run(() => this.Ok(objLookupCodeList));
            }
            finally
            {
                objLookupCodeList = null;
                objCodeList = null;
                codeListType = null;
            }
        }

        /// <summary>
        /// CodesOptions.
        /// </summary>
        /// <returns>AnonymousType.</returns>
        [Route("", Name = "ClaimsCodesOptions")]
        [HttpOptions]
        public IActionResult CodesOptions()
        {
            string lookupSearchFilter = string.Empty;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            bool isCount = requestParams.ContainsKey("_count");
            if (isCount)
            {
                requestParams.Remove("_count");
            }
            CodeTypeRequestParam p_objRequest = new CodeTypeRequestParam();
            p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequestParam>(requestParams);
            string tableName = (string)this.Request.RouteValues["codetablename"];
            this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, this.sysSettings.SearchCodeDescription, this.ClientId, this.UserLogin, this.sysSettings.OracleCaseIns, !string.IsNullOrEmpty(tableName) && tableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));
            int res = 0;
            if (!int.TryParse(p_objRequest.Filter, out res))
            {
                p_objRequest.Filter = lookupSearchFilter;
            }

            Link link = new Link();
            List<Link> links = new List<Link>();
            var schema = NJsonSchema.JsonSchema.FromType<CodeTypeRequest>();
            object routeValues = null;
            routeValues = new { codetablename = tableName };
            int start = FilterHelper.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) : 0;
            PageLinkBuilder paging = new PageLinkBuilder();
            string qs = string.Empty;
            int pageSize = Conversion.ConvertObjToInt(this.sysSettings.CodeUserLimit, this.ClientId);
            if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_num")))
            {
                pageSize = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_num"));
            }

            start = start == 0 ? 0 : start / pageSize;
            qs = paging.PagingFromQueryStringNoCount(requestParams, start, pageSize);
            link.Href = CommonFunctions.FormatHref(this.Url.Link("ClaimsCodes", routeValues), this.configKeys, this.isHttps) + qs;

            link.Schema = schema;
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links = links, properties = schema.ActualProperties, title = "ClaimsCodes" };
            return this.Ok(myAnonymousType);
        }
    }
}