// <copyright file="CodesController.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.CodesAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Claims.Application.CodeList.CodesManager;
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
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using Newtonsoft.Json.Schema;

    /// <summary>
    /// The Codes Controller.
    /// </summary>
    [Authorize]
    [Route("codestable/{codetablename}/codes")]
    [ApiController]
    public class CodesController : ControllerBase
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private ICodesListManager codesListManager;
        private IConfiguration configKeys;

        /// <summary>
        /// Gets or sets Request Scheme.
        /// </summary>
        private readonly bool isHttps = false;

        /// <summary>
        /// Connection String Keys.
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;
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
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.httpContextAccessor = httpContextAccessor;
            this.isHttps = this.httpContextAccessor.HttpContext.Request.IsHttps;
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
                this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.ConnectionStringKeys);

                lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, this.sysSettings.SearchCodeDescription, this.ClientId, this.UserLogin, this.sysSettings.OracleCaseIns, !string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));

                int res = 0;
                if (!int.TryParse(p_objRequest.Filter, out res))
                {
                    p_objRequest.Filter = lookupSearchFilter;
                }

                int pageSize = Conversion.ConvertObjToInt(this.sysSettings.CodeUserLimit, this.ClientId);
                int start = (FilterHelper.GetQueryString(this.Request, "start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "start")) : 0) + 1;

                objLookupCodeList = new LookupCodeList();

                objCodeList = new CodesListManager(this.ClientId, this.UserLogin, this.configKeys, this.ConnectionStringKeys)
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
                FilterHelper.SortingParam(p_objRequest);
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
            CodeTypeRequestParam p_objRequest = new CodeTypeRequestParam();
            p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequestParam>(requestParams);
            string tableName = (string)this.Request.RouteValues["codetablename"];
            this.sysSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.ConnectionStringKeys);
            lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, this.sysSettings.SearchCodeDescription, this.ClientId, this.UserLogin, this.sysSettings.OracleCaseIns, !string.IsNullOrEmpty(tableName) && tableName.Equals("states", StringComparison.InvariantCultureIgnoreCase));
            int res = 0;
            if (!int.TryParse(p_objRequest.Filter, out res))
            {
                p_objRequest.Filter = lookupSearchFilter;
            }

            Link link = new Link();
            List<Link> links = new List<Link>();
            JsonSchemaGenerator jsonSchemaGenerator = new JsonSchemaGenerator();
            var schema = jsonSchemaGenerator.Generate(typeof(CodeTypeRequest));
            link.Schema = jsonSchemaGenerator.Generate(typeof(CodeTypeRequest));
            object routeValues = null;
            routeValues = new { codetablename = tableName };
            int start = FilterHelper.GetQueryString(this.Request, "start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "start")) : 0;
            PageLinkBuilder paging = new PageLinkBuilder();
            string qs = string.Empty;
            if (requestParams.Count >= 1)
            {
                qs = paging.PagingFromQueryString(requestParams, start);
                link.Href = CommonFunctions.FormatHref(this.Url.Link("ClaimsCodes", routeValues), this.configKeys, this.isHttps) + qs;
            }
            else
            {
                link.Href = CommonFunctions.FormatHref(this.Url.Link("ClaimsCodes", routeValues), this.configKeys, this.isHttps) + "?start=" + start;
            }

            link.Method = HttpMethod.Get.Method;
            link.Rel = "fetch";
            links.Add(link);

            var myAnonymousType = new { links = links, properties = schema.Type.Value, title = "ClaimsCodes" };
            return this.Ok(myAnonymousType);
        }
    }
}