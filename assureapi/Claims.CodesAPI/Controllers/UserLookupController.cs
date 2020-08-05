// <copyright file="UserLookupController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.CodesAPI.Helpers;
    using Claims.CodesAPI.Models;
    using Claims.CodesAPI.UserGroupList;
    using Claims.Model;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// The UserLookupController.
    /// </summary>
    [Authorize]
    [ApiController]
    public class UserLookupController : ControllerBase
    {
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;
        private IUsersGroups userGroups;
        private IConfiguration configKeys;
        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;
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
                    this.clientId = this.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default(int);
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
        }

        /// <summary>
        /// Customize User List.
        /// </summary>
        /// <returns>users list. </returns>
        [Route("users")]
        [HttpGet]
        public async Task<IActionResult> CustomizeUserList()
        {
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            try
            {
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys);
                    this.userGroups = userHelper;
                    var objReturn = await this.userGroups.GetUserList(p_objRequest, requestParams, this.UserLogin);

                    SystemUsers<ListUsers> systemUsers = new SystemUsers<ListUsers>()
                    {
                        Embedded = Helper.FormatUsersResponse(objReturn.List),
                        Links = Helper.GetNavigationLinks(requestParams, 1, objReturn.Total, this.httpContextAccessor, objReturn.Total),
                        Total = objReturn.Total,
                        Count = objReturn.Total,
                    };
                    return await Task.Run(() => this.Ok(systemUsers));
                }

                return await Task.Run(() => this.Ok(new SystemUsers<ListUsers>() { Links = Helper.NoNavigationPage(), Embedded = new ListUsers() { Users = new List<UserList>() } }));
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(objAPIException);
            }
        }

        /// <summary>
        /// The CustomizeGroupList.
        /// </summary>
        /// <returns>Groups.</returns>
        [Route("groups")]
        [HttpGet]
        public async Task<IActionResult> CustomizeGroupList()
        {
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            try
            {
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys);
                    this.userGroups = userHelper;
                    var objReturn = await this.userGroups.GetGroupList(p_objRequest, requestParams, this.UserLogin);

                    SystemUsers<GroupsList> systemUsers = new SystemUsers<GroupsList>()
                    {
                        Embedded = Helper.FormatGroupResponse(objReturn.List),
                        Links = Helper.GetNavigationLinks(requestParams, 1, objReturn.Total, this.httpContextAccessor, objReturn.Total),
                        Total = objReturn.Total,
                        Count = objReturn.Total,
                    };
                    return await Task.Run(() => this.Ok(systemUsers));
                }

                return await Task.Run(() => this.Ok(new SystemUsers<GroupsList>(){ Links = Helper.NoNavigationPage(), Embedded = new GroupsList() { Groups = new List<Group>() } }));
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(objAPIException);
            }
        }
    }
}