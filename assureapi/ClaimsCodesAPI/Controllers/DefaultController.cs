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

namespace ClaimsCodesAPI.Controllers
{
    [Route("riskmasterapi/lookup")]
    [ApiController]
    public class DefaultController : ControllerBase
    {
        ICodesListManager codesListManager;
        private IConfiguration configKeys;

        /// <summary>
        /// Connection String List
        /// </summary>
        private ConnectionStrings ConnectionStringKeys;
        private int? clientId;
        private string userName;
        private string userDsn;
        private SysSettings sysSettings = null;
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

        public DefaultController(ICodesListManager codesListManager, IConfiguration configuration, IConnectionStringProvider connectionStringProvider,
                    LinkGenerator generator, IHttpContextAccessor httpContextAccessor)
        {
            this.codesListManager = codesListManager;
            this.configKeys = configuration;
            this.ConnectionStringKeys = connectionStringProvider.GetConnectionStrings();
            _linkGenerator = generator;
            _httpContextAccessor = httpContextAccessor;

        }

        [Route("/")]
        [Route("")]
        public IActionResult Welcome()
        {
            return Ok("Lookup service is up and runnnig.");
        }

        [Route("table/{tablename}", Name = "ClaimsCodes")]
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
                UserLogin objUserLogin = new UserLogin(this.UserName, this.UserDsn, this.ClientId, this.configKeys, this.ConnectionStringKeys);
                requestParams = FilterHelper.GetQueryStrings(this.Request);
                CodeTypeRequest p_objRequest = new CodeTypeRequest();

                p_objRequest = FilterHelper.DictionaryToObject<CodeTypeRequest>(requestParams);

                p_objRequest.TableName = (string)this.Request.RouteValues["tablename"];
                sysSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.ConnectionStringKeys);

                lookupSearchFilter = FilterHelper.GetLookupFilter(requestParams, sysSettings.SearchCodeDescription, this.ClientId, objUserLogin, sysSettings.OracleCaseIns, (!string.IsNullOrEmpty(p_objRequest.TableName) && p_objRequest.TableName.Equals("states", StringComparison.InvariantCultureIgnoreCase)));

                int res = 0;
                if (!int.TryParse(p_objRequest.Filter, out res))
                    p_objRequest.Filter = string.IsNullOrEmpty(p_objRequest.Filter) ? lookupSearchFilter : "(" + p_objRequest.Filter + ") " + ((!string.IsNullOrEmpty(lookupSearchFilter)) ? " AND " + lookupSearchFilter : "");

                int pageSize = Conversion.ConvertObjToInt(sysSettings.CodeUserLimit, this.ClientId);
                int start = (FilterHelper.GetQueryString(this.Request, "start") != string.Empty ? Convert.ToInt32(FilterHelper.GetQueryString(this.Request, "start")) : 0) + 1;

                objLookupCodeList = new LookupCodeList();

                objCodeList = new CodesListManager(this.ClientId, objUserLogin, this.configKeys, this.ConnectionStringKeys)
                {
                    userid = objUserLogin.UserId,
                    OrgSec = objUserLogin.objRiskmasterDatabase.OrgSecFlag,
                    bIsMobileAdjuster = (p_objRequest.bIsMobileAdjuster == true) ? true : false,
                    DBID = objUserLogin.objRiskmasterDatabase.DataSourceId.ToString()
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

                codeListType = this.codesListManager.GetCodes(p_objRequest, tempTableName, objUserLogin.objRiskmasterDatabase.DataSourceId.ToString(), start,
                                                            objUserLogin.objUser.NlsCode, p_objRequest.ShowCodesInMultiplePages);

                if (codeListType != null)
                {
                    Helper.CreateResponse(objLookupCodeList, codeListType, allCodes, this.ClientId,
                                           start, pageSize, requestParams, _linkGenerator,
                                           _httpContextAccessor, "ClaimsCodes");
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
                return Ok(ex.InnerException);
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