//-----------------------------------------------------------------------
// <Copyright file="UserLookupController.cs" company="CSC">
// Copyright (c) Computer Science Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace ClaimsCodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Model;
    using Claims.Security;
    using Claims.Security.Encryption;
    using ClaimsCodesAPI.Helpers;
    using ClaimsCodesAPI.Models;
    using ClaimsCodesAPI.UserGroupList;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// The UserLookupController.
    /// </summary>
    [ApiController]
    public class UserLookupController : ControllerBase
    {
        private readonly LinkGenerator linkGenerator;
        private readonly IHttpContextAccessor httpContextAccessor;
        private IUsersGroups userGroups;
        private IConfiguration configKeys;
        private ConnectionStrings connectionStringKeys;
        private int? clientId;
        private string userName;
        private string userDsn;

        //private Helper helper { get => new Helper(this.ClientId, this.configKeys, this.connectionStringKeys); }

        private string SecurityConnectionString
        {
            get => this.connectionStringKeys.RMXSecurity;
        }

        private string ViewConnectionString
        {
            get => this.connectionStringKeys.ViewDataSource;
        }

        private string SessionConnectionString
        {
            get
            {
                return this.connectionStringKeys.SessionDataSource;
            }
        }

        private int ClientId
        {
            get
            {
                if (!this.clientId.HasValue)
                {
                    this.clientId = this.Request.Headers["clientId"].ToString() != "0" ? Convert.ToInt32(RMCryptography.DecryptString(this.Request.Headers["clientId"])) : default(int);
                }

                return this.clientId.Value;
            }
        }

        private string UserName
        {
            get
            {
                if (string.IsNullOrEmpty(this.userName))
                {
                    this.userName = this.Request.Headers["username"].ToString();
                }

                return this.userName;
            }
        }

        /// <summary>
        /// Gets User DSN.
        /// </summary>
        private string UserDsn
        {
            get
            {
                if (string.IsNullOrEmpty(this.userDsn))
                {
                    this.userDsn = this.Request.Headers["dsnname"].ToString();
                }
                return this.userDsn;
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
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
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
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, objUserLogin, this.configKeys, this.connectionStringKeys);
                    this.userGroups = userHelper;
                    var objReturn = await this.userGroups.GetUserList(p_objRequest, requestParams, objUserLogin);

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
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, objUserLogin, this.configKeys, this.connectionStringKeys);
                    this.userGroups = userHelper;
                    var objReturn = await this.userGroups.GetGroupList(p_objRequest, requestParams, objUserLogin);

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