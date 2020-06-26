//-----------------------------------------------------------------------
// <Copyright file="CodesController.cs" company="CSC">
// Copyright (c) Computer Science Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace ClaimsCodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Claims.Application.CodeList.CodesManager;
    using Claims.Common;
    using Claims.Model;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using ClaimsCodesAPI.Helpers;
    using ClaimsCodesAPI.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// The Codes Controller.
    /// </summary>
    [Route("codestable/{codetablename}/codes")]
    [ApiController]
    public class CodesController : ControllerBase
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private ICodesListManager codesListManager;
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings connectionStringKeys;
        private int? clientId;
        private string userName;
        private string userDsn;
        private SysSettings sysSettings = null;
        private Helper helper { get => new Helper(this.ClientId, this.configKeys, this.connectionStringKeys); }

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

        /// <summary>
        /// Initializes a new instance of the <see cref="CodesController"/> class.
        /// The Codes Controller.
        /// </summary>
        /// <param name="codesListManager">codesListManager.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        public CodesController(ICodesListManager codesListManager, IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.codesListManager = codesListManager;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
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
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.connectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                CodeTypeRequest p_objRequest = new CodeTypeRequest();

                p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequest>(requestParams);

                p_objRequest.TableName = (string)this.Request.RouteValues["codetablename"];
                this.sysSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);

                lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, this.sysSettings.SearchCodeDescription, this.ClientId, objUserLogin, this.sysSettings.OracleCaseIns, (!string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase)));

                int res = 0;
                if (!int.TryParse(p_objRequest.Filter, out res))
                {
                    p_objRequest.Filter = string.IsNullOrEmpty(p_objRequest.Filter) ? lookupSearchFilter : "(" + p_objRequest.Filter + ") " + ((!string.IsNullOrEmpty(lookupSearchFilter)) ? " AND " + lookupSearchFilter : string.Empty);
                }
                int pageSize = Conversion.ConvertObjToInt(this.sysSettings.CodeUserLimit, this.ClientId);
                int start = (FilterHelper.GetQueryString(this.Request, "start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "start")) : 0) + 1;

                objLookupCodeList = new LookupCodeList();

                objCodeList = new CodesListManager(this.ClientId, objUserLogin, this.configKeys, this.connectionStringKeys)
                {
                    userid = objUserLogin.UserId,
                    OrgSec = objUserLogin.objRiskmasterDatabase.OrgSecFlag,
                    bIsMobileAdjuster = (p_objRequest.bIsMobileAdjuster == true) ? true : false,
                    DBID = objUserLogin.objRiskmasterDatabase.DataSourceId.ToString(),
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

                codeListType = this.codesListManager.GetCodes(p_objRequest, tempTableName, objUserLogin.objRiskmasterDatabase.DataSourceId.ToString(), start, objUserLogin.objUser.NlsCode, p_objRequest.ShowCodesInMultiplePages);

                if (codeListType != null)
                {
                    Helper.CreateResponse(objLookupCodeList, codeListType, allCodes, this.ClientId, start, pageSize, requestParams, this.httpContextAccessor);
                }
                else
                {
                    Helper.NoRecord(objLookupCodeList, start, pageSize);
                }

                return await Task.Run(() => Ok(objLookupCodeList));
            }
            catch (Exception ex)
            {
                APIMessage objAPIException = new APIMessage();
                objAPIException.Message = "Error : " + ex.Message;
                objAPIException.Type = MessageType.ERROR;
                return this.Ok(ex.InnerException);
            }
            finally
            {
                objLookupCodeList = null;
                objCodeList = null;
                codeListType = null;
            }
        }
    }
}