// <copyright file="UserLookupController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.CodesAPI.Helpers;
    using Claims.CodesAPI.Models;
    using Claims.Common;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// The UserLookupController.
    /// </summary>
    [Authorize]
    [ApiController]
    public class UserLookupController : ControllerBase
    {
        /// <summary>
        /// The httpContextAccessor.
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IConfiguration configKeys;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;
        private IUsersGroups userGroups;
        private int? clientId;

        /// <summary>
        /// The user login object.
        /// </summary>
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
        /// Initializes a new instance of the <see cref="UserLookupController"/> class.
        /// The User Lookup Controller.
        /// </summary>
        /// <param name="userGroups">userGroups.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="generator">generator.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public UserLookupController(IUsersGroups userGroups, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.userGroups = userGroups;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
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
                if (this.userLogin is null)
                {
                    this.userLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys, this.AuthenticationToken);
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
        /// Gets userName.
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
        /// Gets dSNName.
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
        /// Customize User List.
        /// </summary>
        /// <returns>users list. </returns>
        [Route("users", Name = "SystemUsers")]
        [HttpGet]
        public async Task<IActionResult> CustomizeUserList()
        {
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            SystemUserRequest p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
            callerNode = p_objRequest.Caller;
            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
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

            if (callerNode == null)
            {
                if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_sort")))
                {
                    string sortColumn = FilterHelper.GetQueryString(this.Request, "_sort");
                    FilterHelper.GetSortingOrder(sortColumn, p_objRequest);
                }

                UsersGroups userHelper = new UsersGroups(this.ClientId, this.configKeys, this.connectionStringKeys, pageSize);
                this.userGroups = userHelper;
                var objReturn = this.userGroups.GetUserList(p_objRequest, requestParams, this.UserLogin, start);
                List<HrefLink> itmHref = new List<HrefLink>();
                start--;
                SystemUsers<ListUsers> systemUsers = new SystemUsers<ListUsers>()
                {
                    Embedded = Helper.FormatUsersResponse(objReturn.List, this.httpContextAccessor, this.configKeys, ref itmHref),
                    Links = Helper.GetNavigationLinks(requestParams, start, pageSize, this.httpContextAccessor, objReturn.Total, this.configKeys, itmHref),
                };
                return await Task.Run(() => this.Ok(systemUsers));
            }

            return await Task.Run(() => this.Ok(new SystemUsers<ListUsers>() { Links = Helper.NoNavigationPage(requestParams, this.httpContextAccessor, this.configKeys, 0), Embedded = new ListUsers() { Users = new List<UserList>() } }));
        }

        /// <summary>
        /// The CustomizeGroupList.
        /// </summary>
        /// <returns>Groups.</returns>
        [Route("groups", Name = "SystemGroups")]
        [HttpGet]
        public async Task<IActionResult> CustomizeGroupList()
        {
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            SystemUserRequest p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
            callerNode = p_objRequest.Caller;
            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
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

            if (callerNode == null)
            {
                if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_sort")))
                {
                    string sortColumn = FilterHelper.GetQueryString(this.Request, "_sort");
                    FilterHelper.GetSortingOrder(sortColumn, p_objRequest);
                }

                UsersGroups userHelper = new UsersGroups(this.ClientId, this.configKeys, this.connectionStringKeys, pageSize);
                this.userGroups = userHelper;
                var objReturn = this.userGroups.GetGroupList(p_objRequest, requestParams, this.UserLogin, start);
                start--;
                SystemUsers<GroupsList> systemUsers = new SystemUsers<GroupsList>()
                {
                    Embedded = Helper.FormatGroupResponse(objReturn.List),
                    Links = Helper.GetNavigationLinks(requestParams, start, pageSize, this.httpContextAccessor, objReturn.Total, this.configKeys),
                };
                return await Task.Run(() => this.Ok(systemUsers));
            }

            return await Task.Run(() => this.Ok(new SystemUsers<GroupsList>() { Links = Helper.NoNavigationPage(requestParams, this.httpContextAccessor, this.configKeys, 0), Embedded = new GroupsList() { Groups = new List<Group>() } }));
        }

        /// <summary>
        /// The MarkUserFavorite.
        /// </summary>
        /// <param name="userFavoriteRequest">userFavoriteRequest.</param>
        /// <returns>Boolean.</returns>
        [Route("users/{userId}", Name = "UpdateUser")]
        [HttpPatch]
        public IActionResult MarkUserFavorite([FromBody] UserFavoriteRequest userFavoriteRequest)
        {
            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
            SystemUserRequest p_objRequest = new SystemUserRequest()
            {
                UserId = Conversion.ConvertStrToInteger(this.Request.RouteValues["userId"].ToString()),
                IsFavorite = userFavoriteRequest.IsFavorite ? "true" : "false",
            };
            UsersGroups userHelper = new UsersGroups(this.ClientId, this.configKeys, this.connectionStringKeys, pageSize);
            this.userGroups = userHelper;
            this.userGroups.SetUserFavoriteFlag(this.UserLogin, sysSettings, p_objRequest, this.ClientId);
            Dictionary<string, string> requestParams = FilterHelper.GetQueryStrings(this.Request);
            p_objRequest.IsFavorite = string.Empty;
            var request = this.httpContextAccessor.HttpContext;
            bool isHttpsRequest = request.Request.IsHttps;
            var scheme = CommonFunctions.GetServerRequestScheme(this.configKeys, isHttpsRequest);
            string baseUserRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), "/users?_num=" + pageSize);
            var objReturn = this.userGroups.GetUserList(p_objRequest, requestParams, this.UserLogin, 0);
            List<HrefLink> itmHref = new List<HrefLink>();
            SystemUser<ListUsers> systemUsers = new SystemUser<ListUsers>()
            {
                Embedded = Helper.FormatUsersResponse(objReturn.List, this.httpContextAccessor, this.configKeys, ref itmHref, true),
                Links = Helper.SpecificNavigationPage(requestParams, this.httpContextAccessor, this.configKeys, 0, baseUserRequestUrl, 1),
            };
            return this.Ok(systemUsers);
        }

        /// <summary>
        /// UsersOptions.
        /// </summary>
        /// <returns>AnonymousType.</returns>
        [Route("users", Name = "UsersOptions")]
        [HttpOptions]
        public IActionResult UsersOptions()
        {
            Dictionary<string, string> requestParams = FilterHelper.GetQueryStrings(this.Request);
            bool isCount = requestParams.ContainsKey("_count");
            if (isCount)
            {
                requestParams.Remove("_count");
            }

            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            Link link = new Link();
            List<Link> links = new List<Link>();
            var schema = NJsonSchema.JsonSchema.FromType<SystemUserRequestParams>();
            int start = FilterHelper.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) : 0;
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
            if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_num")))
            {
                pageSize = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_num"));
            }

            start = start == 0 ? 0 : start / pageSize;
            string qs = PageLinkBuilder.PagingFromQueryStringNoCount(requestParams, start, pageSize);
            link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemUsers", null), this.configKeys, this.isHttps) + qs;

            link.Schema = schema;
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links, properties = schema.ActualProperties, title = "System Users" };
            return this.Ok(myAnonymousType);
        }

        /// <summary>
        /// UsersOptions.
        /// </summary>
        /// <returns>AnonymousType.</returns>
        [Route("groups", Name = "GroupsOptions")]
        [HttpOptions]
        public IActionResult GroupsOptions()
        {
            Dictionary<string, string> requestParams = FilterHelper.GetQueryStrings(this.Request);
            bool isCount = requestParams.ContainsKey("_count");
            if (isCount)
            {
                requestParams.Remove("_count");
            }

            requestParams = FilterHelper.GetQueryStrings(this.Request);
            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            Link link = new Link();
            List<Link> links = new List<Link>();
            var schema = NJsonSchema.JsonSchema.FromType<SystemGroupsRequestParams>();
            int start = FilterHelper.GetQueryString(this.Request, "_start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_start")) : 0;
            int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
            if (!string.IsNullOrEmpty(FilterHelper.GetQueryString(this.Request, "_num")))
            {
                pageSize = Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "_num"));
            }

            start = start == 0 ? 0 : start / pageSize;
            string qs = PageLinkBuilder.PagingFromQueryStringNoCount(requestParams, start, pageSize);
            link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemGroups", null), this.configKeys, this.isHttps) + qs;
            link.Schema = schema;
            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links, properties = schema.ActualProperties, title = "System Groups" };
            return this.Ok(myAnonymousType);
        }

        /// <summary>
        /// MarkUserFavoriteOptions.
        /// </summary>
        /// <returns>IActionResult.</returns>
        [Route("users/{userId}", Name = "UpdateUserOptions")]
        [HttpOptions]
        public IActionResult MarkUserFavoriteOptions()
        {
            var schema1 = NJsonSchema.JsonSchema.FromType<UserFavoriteRequest>();
            Link link = new Link();
            List<Link> links = new List<Link>();
            string[] requiredProp = { "IsFavorite" };
            link.Href = CommonFunctions.FormatHref(this.Url.Link("UpdateUserOptions", null), this.configKeys, this.isHttps);
            link.Method = HttpMethod.Patch.Method;
            link.Rel = "patch";
            var schemaPro = new { properties = schema1.ActualProperties, required = requiredProp };
            link.Schema = schemaPro;
            links.Add(link);
            var myAnonymousType = new { links, properties = schema1.ActualProperties, title = "System Users" };
            return this.Ok(myAnonymousType);
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>test roUte for platform.</returns>
        [HttpGet]
        [Route("codestest")]
        [AllowAnonymous]
        public IActionResult CodesTest()
        {
            string success = "Connected With Codes Services master";
            return new OkObjectResult(success);
        }

        /// <summary>
        /// The Codes Action.
        /// </summary>
        /// <returns>Codes.</returns>
        [Route("entities/{codetablename}/{formname}", Name = "QuickLookUpUser")]
        [HttpGet]
        public async Task<IActionResult> GetQuickUserLookupList()
        {
            CodesListManager objCodeList = null;
            LookupCodeList objLookupCodeList;
            CodeListType codeListType;
            string allCodes = string.Empty;
            string lookupSearchFilter = string.Empty;
            Dictionary<string, string> requestParams;
            try
            {
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                CodeTypeRequestParam p_objRequest;

                p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequestParam>(requestParams);

                p_objRequest.TableName = (string)this.Request.RouteValues["codetablename"];
                p_objRequest.FormName = (string)this.Request.RouteValues["formname"];
                SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, sysSettings.SearchCodeDescription, this.UserLogin, sysSettings.OracleCaseIns, !string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));
                int pageSize = Helper.GetPageSize(this.Request, sysSettings.CodeUserLimit, this.ClientId, p_objRequest, lookupSearchFilter, out int start);
                objLookupCodeList = new LookupCodeList();
                objCodeList = new CodesListManager(this.ClientId, this.UserLogin, this.configKeys, this.connectionStringKeys, pageSize)
                {
                    userid = this.UserLogin.UserId,
                    OrgSec = this.UserLogin.objRiskmasterDatabase.OrgSecFlag,
                    bIsMobileAdjuster = p_objRequest.IsMobileAdjuster,
                    DBID = this.UserLogin.objRiskmasterDatabase.DataSourceId.ToString(),
                };
                string tempTableName = !string.IsNullOrEmpty(p_objRequest.TableName) ? p_objRequest.TableName.Replace("'", "''") : string.Empty;

                if (!string.IsNullOrEmpty(p_objRequest.LookupString))
                {
                    FilterHelper.OracleCaseInsensitiveString(p_objRequest, this.UserLogin, sysSettings.OracleCaseIns);
                }

                codeListType = objCodeList.QuickLookupData(p_objRequest, tempTableName, this.UserLogin.objRiskmasterDatabase.DataSourceId.ToString(), start, this.UserLogin.objUser.NlsCode, p_objRequest.ShowCodesInMultiplePages);

                if (codeListType != null)
                {
                    start--;
                    Helper.CreateResponse(objLookupCodeList, codeListType, start, pageSize, requestParams, this.httpContextAccessor, this.configKeys);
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
            }
        }

        /// <summary>
        /// Test route for platform.
        /// </summary>
        /// <returns>test roUte for platform.</returns>
        [Route("{formname}/payments", Name = "QuickLookupPayments")]
        [HttpGet]
        public IActionResult GetPaymentsQuickLookup()
        {
            CodesListManager objCodeList;
            LookupCodeList objLookupCodeList;
            CodeListType codeListType;
            string lookupSearchFilter;
            Dictionary<string, string> requestParams;
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            CodeTypeRequestParam p_objRequest;
            p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequestParam>(requestParams);
            p_objRequest.FormName = (string)this.Request.RouteValues["formname"];
            SysSettings sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
            lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, sysSettings.SearchCodeDescription, this.UserLogin, sysSettings.OracleCaseIns, !string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));
            int pageSize = Helper.GetPageSize(this.Request, sysSettings.CodeUserLimit, this.ClientId, p_objRequest, lookupSearchFilter, out int start);
            objLookupCodeList = new LookupCodeList();
            objCodeList = new CodesListManager(this.ClientId, this.UserLogin, this.configKeys, this.connectionStringKeys, pageSize)
            {
                userid = this.UserLogin.UserId,
                OrgSec = this.UserLogin.objRiskmasterDatabase.OrgSecFlag,
                bIsMobileAdjuster = p_objRequest.IsMobileAdjuster,
                DBID = this.UserLogin.objRiskmasterDatabase.DataSourceId.ToString(),
            };

            if (!string.IsNullOrEmpty(p_objRequest.LookupString))
            {
                FilterHelper.OracleCaseInsensitiveString(p_objRequest, this.UserLogin, sysSettings.OracleCaseIns);
            }

            codeListType = objCodeList.QuickPaymentLookupData(p_objRequest, start);

            if (codeListType != null)
            {
                start--;
                Helper.CreateResponse(objLookupCodeList, codeListType, start, pageSize, requestParams, this.httpContextAccessor, this.configKeys);
            }
            else
            {
                Helper.NoRecord(objLookupCodeList, start, pageSize);
            }

            return this.Ok(objLookupCodeList);
        }
    }
}