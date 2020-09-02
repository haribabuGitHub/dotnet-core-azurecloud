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
    using Claims.CodesAPI.UserGroupList;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json.Schema;
    using NJsonSchema;

    /// <summary>
    /// The UserLookupController.
    /// </summary>
    [Authorize]
    [ApiController]
    public class UserLookupController : ControllerBase
    {
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;
        private IUsersGroups userGroups;
        private IConfiguration configKeys;
        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;
        private SysSettings sysSettings = null;
        private int? clientId;
        private UserLogin userLogin = null;

        /// <summary>
        /// User Name.
        /// </summary>
        private string userName = string.Empty;

        /// <summary>
        /// Data source Name.
        /// </summary>
        private string dsnName = string.Empty;

        private string SecurityConnectionString
        {
            get => this.ConnectionStringKeys.RMXSecurity;
        }

        private string ViewConnectionString
        {
            get => this.ConnectionStringKeys.ViewDataSource;
        }

        private string SessionConnectionString
        {
            get
            {
                return this.ConnectionStringKeys.SessionDataSource;
            }
        }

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

        protected virtual string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(userName))
                {
                    this.Request.Headers.TryGetValue("userName", out StringValues value);
                    this.userName = string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Get ClientId
        /// </summary>
        protected virtual string DSNName
        {
            get
            {
                if (string.IsNullOrEmpty(dsnName))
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
                    this.userLogin = this.Request.HttpContext.Items["UserLogin"] as UserLogin ?? new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.ConnectionStringKeys);
                }

                return this.userLogin;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserLookupController"/> class.
        /// The User Lookup Controller.
        /// </summary>
        /// <param name="userGroups">userGroups.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="generator">generator.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public UserLookupController(IUsersGroups userGroups, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, LinkGenerator generator, IHttpContextAccessor httpContextAccessor)
        {
            this.userGroups = userGroups;
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.linkGenerator = generator;
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
        }

        /// <summary>
        /// Customize User List.
        /// </summary>
        /// <returns>users list. </returns>
        [Route("users", Name = "SystemUsers")]
        [HttpGet]
        public async Task<IActionResult> CustomizeUserList()
        {
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
            callerNode = p_objRequest.Caller;
            if (callerNode == null)
            {
                UsersGroups userHelper = new UsersGroups(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys);
                this.userGroups = userHelper;
                var objReturn = this.userGroups.GetUserList(p_objRequest, requestParams, this.UserLogin);
                List<HrefLink> itmHref = new List<HrefLink>();
                SystemUsers<ListUsers> systemUsers = new SystemUsers<ListUsers>()
                {
                    Embedded = Helper.FormatUsersResponse(objReturn.List, this.httpContextAccessor, this.configKeys, ref itmHref),
                    Links = Helper.GetNavigationLinks(requestParams, 0, objReturn.Total, this.httpContextAccessor, objReturn.Total, this.configKeys, itmHref),
                    Total = objReturn.Total,
                    Count = objReturn.Total,
                    Start = 0,
                    CurrentPageNumber = 1,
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
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
            callerNode = p_objRequest.Caller;
            if (callerNode == null)
            {
                UsersGroups userHelper = new UsersGroups(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys);
                this.userGroups = userHelper;
                var objReturn = this.userGroups.GetGroupList(p_objRequest, requestParams, this.UserLogin);

                SystemUsers<GroupsList> systemUsers = new SystemUsers<GroupsList>()
                {
                    Embedded = Helper.FormatGroupResponse(objReturn.List),
                    Links = Helper.GetNavigationLinks(requestParams, 0, objReturn.Total, this.httpContextAccessor, objReturn.Total, this.configKeys),
                    Total = objReturn.Total,
                    Count = objReturn.Total,
                    Start = 0,
                    CurrentPageNumber = 1,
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
            SystemUserRequest p_objRequest = new SystemUserRequest()
            {
                UserId = Conversion.ConvertStrToInteger(this.Request.RouteValues["userId"].ToString()),
                IsFavorite = userFavoriteRequest.IsFavorite == true ? "true" : "false",
            };
            UsersGroups userHelper = new UsersGroups(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys);
            this.userGroups = userHelper;
            this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.ConnectionStringKeys);
            bool isSuccess = this.userGroups.SetUserFavoriteFlag(this.UserLogin, this.sysSettings, p_objRequest, this.ClientId);
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            p_objRequest.IsFavorite = string.Empty;
            var request = this.httpContextAccessor.HttpContext;
            bool isHttps = request.Request.IsHttps;
            int pageSize = Conversion.ConvertObjToInt(this.sysSettings.CodeUserLimit, this.ClientId);
            var scheme = CommonFunctions.GetServerRequestScheme(this.configKeys, isHttps);
            string baseUserRequestUrl = string.Concat(scheme, "://", request.Request.Host.ToUriComponent(), request.Request.PathBase.ToUriComponent(), "/users?_num=" + pageSize);
            var objReturn = this.userGroups.GetUserList(p_objRequest, requestParams, this.UserLogin);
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
            string lookupSearchFilter = string.Empty;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            SystemUserRequest p_objRequest = new SystemUserRequest();
            p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);

            Link link = new Link();
            List<Link> links = new List<Link>();
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            var schema = jsonSchemaGenerator.Generate(typeof(SystemUserRequestParams));
            link.Schema = jsonSchemaGenerator.Generate(typeof(SystemUserRequestParams));
            PageLinkBuilder paging = new PageLinkBuilder();
            string qs = string.Empty;
            if (requestParams.Count >= 1)
            {
                qs = paging.PagingFromQueryString(requestParams, 0);
                link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemUsers", null), this.configKeys, this.isHttps) + qs;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemUsers", null), this.configKeys, this.isHttps);
            }

            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links = links, properties = schema.Type.Value, title = "System Users" };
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
            string lookupSearchFilter = string.Empty;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            requestParams = FilterHelper.GetQueryStrings(this.Request);
            SystemUserRequest p_objRequest = new SystemUserRequest();
            p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);

            Link link = new Link();
            List<Link> links = new List<Link>();
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            var schema = jsonSchemaGenerator.Generate(typeof(SystemGroupsRequestParams));
            link.Schema = jsonSchemaGenerator.Generate(typeof(SystemGroupsRequestParams));
            PageLinkBuilder paging = new PageLinkBuilder();
            string qs = string.Empty;
            if (requestParams.Count >= 1)
            {
                qs = paging.PagingFromQueryString(requestParams, 0);
                link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemGroups", null), this.configKeys, isHttps) + qs;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("SystemGroups", null), this.configKeys, isHttps);
            }

            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links = links, properties = schema.Type.Value, title = "System Groups" };
            return this.Ok(myAnonymousType);
        }

        /// <summary>
        /// MarkUserFavoriteOptions.
        /// </summary>
        /// <returns></returns>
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
            var myAnonymousType = new { links = links, properties = schema1.ActualProperties, title = "System Users" };
            return this.Ok(myAnonymousType);
        }
    }
}