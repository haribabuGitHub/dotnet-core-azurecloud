using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Claims.Model;
using Claims.Security;
using Claims.Security.Encryption;
using Claims.Settings;
using ClaimsCodesAPI.Helpers;
using ClaimsCodesAPI.Models;
using ClaimsCodesAPI.UserGroupList;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;

namespace ClaimsCodesAPI.Controllers
{
    [Route("")]
    [ApiController]
    public class GroupUsersController : ControllerBase
    {
        IUsersGroups userGroups;
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;
        private int? clientId;
        private string userName;
        private string userDsn;
        private readonly LinkGenerator _linkGenerator;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Helper helper { get => new Helper(this.ClientId, this.configKeys, this.ConnectionStringKeys); }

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
                if (string.IsNullOrEmpty(userName))
                {
                    this.userName = this.Request.Headers["username"].ToString();
                }
                return this.userName;
            }
        }
        private string UserDsn
        {
            get
            {
                if (string.IsNullOrEmpty(userDsn))
                {
                    this.userDsn = this.Request.Headers["dsnname"].ToString();
                }
                return this.userDsn;
            }
        }

        public GroupUsersController(IUsersGroups userGroups, IConfiguration configuration, IConnectionStringProvider connectionStringProvider,
                    LinkGenerator generator, IHttpContextAccessor httpContextAccessor)
        {
            this.userGroups = userGroups;
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
            _linkGenerator = generator;
            _httpContextAccessor = httpContextAccessor;
        }

        [Route("users")]
        [HttpGet]
        public async Task<IActionResult> CustomizeUserList()
        {
            SystemUserList objReturn = null;
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.ConnectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, objUserLogin, configKeys, ConnectionStringKeys);
                    objReturn = new SystemUserList();
                    this.userGroups = userHelper;
                    objReturn = await this.userGroups.GetUserList(p_objRequest, requestParams, objUserLogin);

                    SystemUsers<ListUsers> systemUsers = new SystemUsers<ListUsers>()
                    {
                        Embedded = Helper.FormatUsersResponse(objReturn.List),
                        Links = Helper.GetNavigationLinks(requestParams, 1, objReturn.Total, this._httpContextAccessor, objReturn.Total),
                        Total = objReturn.Total,
                        Count = objReturn.Total
                    };
                    return await Task.Run(() => Ok(systemUsers));

                }

                return await Task.Run(() => Ok(new SystemUsers<ListUsers>() { Links = Helper.NoNavigationPage(), Embedded = new ListUsers() { Users = new List<UserList>() } }));
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(objAPIException);
            }
            finally
            {
                objReturn = null;
            }
        }

        [Route("groups")]
        [HttpGet]
        public async Task<IActionResult> CustomizeGroupList()
        {
            SystemUserList objReturn = null;
            SystemUserRequest p_objRequest = new SystemUserRequest();
            string callerNode;
            Dictionary<string, string> requestParams = new Dictionary<string, string>();
            try
            {
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.ConnectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                p_objRequest = FilterHelper.DictionaryToObject<SystemUserRequest>(requestParams);
                callerNode = p_objRequest.Caller;
                if (callerNode == null)
                {
                    UsersGroups userHelper = new UsersGroups(this.ClientId, objUserLogin, configKeys, ConnectionStringKeys);
                    objReturn = new SystemUserList();
                    this.userGroups = userHelper;
                    objReturn = await this.userGroups.GetGroupList(p_objRequest, requestParams, objUserLogin);

                    SystemUsers<GroupsList> systemUsers = new SystemUsers<GroupsList>()
                    {
                        Embedded = Helper.FormatGroupResponse(objReturn.List),
                        Links = Helper.GetNavigationLinks(requestParams, 1, objReturn.Total, this._httpContextAccessor, objReturn.Total),
                        Total = objReturn.Total,
                        Count = objReturn.Total
                    };
                    return await Task.Run(() => Ok(systemUsers));
                }

                return await Task.Run(() => Ok(new SystemUsers<GroupsList>(){ Links = Helper.NoNavigationPage(), Embedded = new GroupsList() { Groups = new List<Group>() } }));
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(objAPIException);
            }
            finally
            {
                objReturn = null;
            }
        }

    }
}