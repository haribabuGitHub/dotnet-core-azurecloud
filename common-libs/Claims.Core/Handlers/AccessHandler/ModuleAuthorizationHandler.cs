// <copyright file="ModuleAuthorizationHandler.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Handlers.AccessHandler
{
    using Claims.Core.Helpers;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Ganss.Xss;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;
    using System.Xml.Linq;

    // This class contains logic for determining whether MinimumAgeRequirements in authorization
    // policies are satisfied or not

    /// <summary>
    /// AcessType Authorization Handler.
    /// </summary>
    public class ModuleAuthorizationHandler : AuthorizationHandler<ModulePolicyRequirement>
    {
        /// <summary>
        /// Dont Have Authority Message
        /// </summary>
        private const string DONT_HAVE_AUTHORITY_MSG = "You don't have authority to perform the requested operation. Please contact your system Administrator to enable the permission in Security Management System.";
        private static readonly object LockObject = new object();
        private readonly IConfiguration configKeys;
        private readonly ConnectionStrings connectionStringKeys;
        private readonly IWebHostEnvironment env;
        private readonly IHttpContextAccessor httpContextAccessor;
        private string accessLevel = string.Empty;
        private ModuleAuthorizeHelper authorizeHelper = null;
        private Dictionary<string, string> dict = null;
        private HttpContext httpContext;
        private SysSettings oSettings = null;
        private Dictionary<string, string> requestParams = null;
        private UserLogin userLogin = default;
        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleAuthorizationHandler"/> class.
        /// MinimumAgeAuthorizationHandler.
        /// </summary>
        /// <param name="httpContextAccessor">httpContextAccessor.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStringProvider">connectionStringProvider.</param>
        /// <param name="env">env.</param>
        public ModuleAuthorizationHandler(
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IWebHostEnvironment env)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.configKeys = configuration;
            this.connectionStringKeys = connectionStringProvider.GetConnectionStrings();
            this.env = env;
        }

        /// <summary>
        /// Gets or sets accessLevel.
        /// </summary>
        private string AccessLevel
        {
            get
            {
                return this.accessLevel.ToLower();
            }

            set
            {
                this.accessLevel = value;
            }
        }

        /// <summary>
        /// Gets ClientId.
        /// </summary>
        private int ClientId
        {
            get
            {
                if (this.configKeys.GetValue<bool>("CloudDeployed"))
                {
                    return this.httpContext.Request.Headers.TryGetValue("clientId", out StringValues value) ? Convert.ToInt32(RMCryptography.DecryptString(value)) : default;
                }

                return default;
            }
        }

        /// <summary>
        /// Gets DSN Name.
        /// </summary>
        private string DSNName
        {
            get
            {
                this.httpContext.Request.Headers.TryGetValue("dsnName", out StringValues value);
                return string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
            }
        }

        /// <summary>
        /// Gets securityPermissions.
        /// </summary>
        private Dictionary<string, string> SecurityPermissions
        {
            get
            {
                lock (LockObject)
                {
                    if (this.dict is null)
                    {
                        this.dict = this.LoadSecurityPermissions();
                    }

                    return this.dict;
                }
            }
        }

        /// <summary>
        /// Gets userLogin.
        /// </summary>
        private UserLogin UserLogin
        {
            get
            {
                if (this.userLogin == null)
                {
                    this.userLogin = new UserLogin(this.UserName, this.DSNName, this.ClientId, this.configKeys, this.connectionStringKeys);
                }
                return this.userLogin;
            }
        }
        /// <summary>
        /// Gets User Name.
        /// </summary>
        private string UserName
        {
            get
            {
                this.httpContext.Request.Headers.TryGetValue("userName", out StringValues value);
                return string.IsNullOrEmpty(value) ? string.Empty : value.ToString();
            }
        }

        /// <summary>
        /// HandleRequirementAsync.
        /// </summary>
        /// <param name="context">context.</param>
        /// <param name="requirement">requirement.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ModulePolicyRequirement requirement)
        {
            this.httpContext = this.httpContextAccessor.HttpContext;

            if (this.httpContext.User.Identity.IsAuthenticated)
            {
                RouteEndpoint endpoint = this.httpContext.GetEndpoint() as RouteEndpoint;
                var accessTypeAttribute = endpoint?.Metadata?
                    .FirstOrDefault(md => md is ModuleAuthorizeAttribute) as ModuleAuthorizeAttribute;

                if (!(endpoint?.Metadata?
                    .SingleOrDefault(md => md is ControllerActionDescriptor) is ControllerActionDescriptor descriptor))
                {
                    throw new InvalidOperationException("Unable to retrieve current action descriptor.");
                }

                if (this.IsAuthorized(requirement.PermissionType, descriptor, accessTypeAttribute).Result)
                {
                    context.Succeed(requirement);
                }
            }

            return Task.CompletedTask;
        }

        private void AdminTrackingPermisson(string smsFuncName, string nonMCMFormName, string tableName, UserLogin userLogin, ref string sFuncId)
        {
            if (string.IsNullOrEmpty(sFuncId) && smsFuncName == "attachment" && nonMCMFormName == "admintracking")
            {
                string sql = "SELECT TABLE_ID FROM GLOSSARY WHERE SYSTEM_TABLE_NAME = ~TABLENAME~";
                Dictionary<string, string> objDictParms = new Dictionary<string, string>();

                if (tableName.Contains('|'))
                {
                    tableName = tableName.Split('|').Last();
                }

                objDictParms.Add("TABLENAME", tableName.ToUpper());
                object objTableId = DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, objDictParms);
                sFuncId = (5000000 + (Convert.ToInt32(objTableId) * 20) + 6).ToString();
            }
        }

        private async Task<Tuple<bool, bool>> CheckAuthority(string smsFuncName, UserLogin userLogin, SecurityHelper securityHelper, string sFuncId)
        {
            if (smsFuncName.Equals("securitymgmt", StringComparison.InvariantCultureIgnoreCase) && !userLogin.objUser.SMSAccess)
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = DONT_HAVE_AUTHORITY_MSG, Type = MessageType.ERROR }));
                return Tuple.Create(false, false);
            }

            if (securityHelper.GetSecuritySettings(smsFuncName, this.oSettings))
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = "You don't have authority to perform the requested operation. Please contact your system Administrator to enable the permission in General System Parameter Settings.", Type = MessageType.ERROR }));
                return Tuple.Create(false, false);
            }

            if (smsFuncName.Equals("userprivilegessetup", StringComparison.InvariantCultureIgnoreCase) && !userLogin.objUser.UPSAccess)
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = DONT_HAVE_AUTHORITY_MSG, Type = MessageType.ERROR }));
                return Tuple.Create(false, false);
            }

            if (securityHelper.GetSecuritySettings(Convert.ToInt32(sFuncId), 0, this.UserLogin))
            {
                return Tuple.Create(false, true);
            }
            else
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = DONT_HAVE_AUTHORITY_MSG, Type = MessageType.ERROR }));
                return Tuple.Create(false, false);
            }
        }

        private string GetAccessLevel(string recordId, UserLogin userLogin, string sql, string formName, string smsFuncName)
        {
            Dictionary<string, object> objDictParms = new Dictionary<string, object>
            {
                { "RECORDID", recordId },
            };
            string module = formName;
            List<string> excludeTables = new List<string>() { "claim", "event", "policy", "entity", "funds" };

            if (formName != "event" && formName != "policy" && !string.IsNullOrEmpty(sql))
            {
                object lobCode = DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, objDictParms);
                switch (Convert.ToString(lobCode))
                {
                    case "241":
                        module = "gc";
                        break;

                    case "242":
                        module = "va";
                        break;

                    case "243":
                        module = "wc";
                        break;

                    case "844":
                        module = "di";
                        break;

                    case "845":
                        module = "pc";
                        break;

                    case "846":
                        module = "lc";
                        break;

                    case "847":
                        module = "hc";
                        break;
                }
            }

            string level;
            if (!string.IsNullOrEmpty(formName) && !excludeTables.Contains(formName) && module != formName && (smsFuncName != "notes" || (smsFuncName == "notes" && formName == "claimant")))
            {
                level = module + "_" + formName + "_" + smsFuncName;
            }
            else if (!string.IsNullOrEmpty(module))
            {
                level = module + "_" + smsFuncName;
            }
            else
            {
                level = smsFuncName;
            }

            return level;
        }

        private void GetNonMCMFormName(ref string nonMCMFormName, ref string screenFlag)
        {
            if (this.requestParams != null)
            {
                nonMCMFormName = this.requestParams.TryGetValue("NonMCMFormName", out nonMCMFormName) ? nonMCMFormName.ToLower() : string.Empty;
                screenFlag = this.requestParams.TryGetValue("ScreenFlag", out screenFlag) ? screenFlag.ToLower() : string.Empty;
            }
        }

        private string GetProperTableName(string tableName)
        {
            string returnValue = tableName;
            string formName = string.Empty;
            if (this.requestParams != null)
            {
                formName = this.requestParams.TryGetValue("FormName", out formName) ? formName.ToLower() : string.Empty;
            }

            switch (tableName)
            {
                case "eventdatedtext":
                    returnValue = "event_datedtext";
                    break;

                case "plan":
                    returnValue = "disabilityplan";
                    break;

                case "orghierarchyentities":
                    returnValue = "organization";
                    break;
            }

            switch (formName)
            {
                case "people":
                    returnValue = "people";
                    break;

                case "employees":
                    returnValue = "employee";
                    break;

                case "entities":
                    returnValue = "entity";
                    break;

                case "physicians":
                    returnValue = "physician";
                    break;

                case "patients":
                    returnValue = "patient";
                    break;

                case "staffs":
                    returnValue = "staff";
                    break;

                case "vehicles":
                    returnValue = "vehicle";
                    break;

                case "propertyunits":
                    returnValue = "propertyunit";
                    break;
            }

            return returnValue;
        }

        private Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            return request.Query.ToDictionary(kv => kv.Key, kv => includeHtmlFragment ? Convert.ToString(kv.Value) : new HtmlSanitizer().Sanitize(kv.Value));
        }

        private string GetRecordId(object objRequest, ModuleAuthorizeAttribute accessTypeAttribute)
        {
            return Convert.ToString(objRequest.GetType().GetProperty(accessTypeAttribute.RecordId).GetValue(objRequest)) != "0" ? Convert.ToString(objRequest.GetType().GetProperty(accessTypeAttribute.RecordId).GetValue(objRequest)) : string.Empty;
        }

        private void GetRecordTable(ref string tableName, ref string recordId, ModuleAuthorizeAttribute accessTypeAttribute)
        {
            tableName = this.requestParams.TryGetValue(accessTypeAttribute.TableName, out tableName) ? tableName.ToLower() : string.Empty;
            recordId = this.requestParams.TryGetValue(accessTypeAttribute.RecordId, out recordId) ? recordId : string.Empty;
        }

        private string GetReturnValue(string returnvalue, string securityPrefix)
        {
            if (string.IsNullOrEmpty(returnvalue))
            {
                return securityPrefix;
            }
            else
            {
                return returnvalue;
            }
        }

        private string GetSearchAccessLevel(ref string smsFuncName, ControllerActionDescriptor controllerActionDescriptor, SecurityHelper securityHelper, string bodyData)
        {
            string viewId = string.Empty;
            string viewName = string.Empty;
            if (!string.IsNullOrEmpty(bodyData))
            {
                if (controllerActionDescriptor.Parameters.Count > 0)
                {
                    object currentObj = Activator.CreateInstance(controllerActionDescriptor.Parameters[0].ParameterType);
                    object objRequest = Newtonsoft.Json.JsonConvert.DeserializeObject(bodyData, currentObj.GetType());
                    viewId = Convert.ToString(objRequest.GetType().GetProperty("ViewId") is object ? objRequest.GetType().GetProperty("ViewId").GetValue(objRequest) : "0");
                    viewName = Convert.ToString(objRequest.GetType().GetProperty("ViewName") is object ? objRequest.GetType().GetProperty("ViewName").GetValue(objRequest) : string.Empty);
                }
                if (viewId == "0" && string.IsNullOrEmpty(viewName))
                {
                    smsFuncName = "flexiblesearch";
                }
            }
            this.AccessLevel = securityHelper.SearchFormName(this.httpContext.GetRouteData().Values["formName"].ToString());
            return this.GetValidAccessLevel(smsFuncName);
        }

        private void GetSecurityParameter(ref string sSecParam, ref string recordId, ref string tableName, string smsFuncName, UserLogin userLogin, ref string sql, ModuleAuthorizeAttribute accessTypeAttribute)
        {
            sSecParam = this.authorizeHelper.GetImplicitSecurityPermissions(tableName);
            if (!string.IsNullOrEmpty(sSecParam))
            {
                sSecParam = this.GetValidAccessLevel(sSecParam);
                return;
            }

            if (!string.IsNullOrEmpty(tableName) && !string.IsNullOrEmpty(recordId))
            {
                tableName = this.GetProperTableName(tableName);
                sql = this.authorizeHelper.GetQuery(ref tableName, recordId, smsFuncName, userLogin.objRiskmasterDatabase.ConnectionString);
                sSecParam = this.GetValidAccessLevel(this.GetAccessLevel(recordId, userLogin, sql, tableName, smsFuncName));
            }
            else if (!string.IsNullOrEmpty(recordId))
            {
                // get the default tableName from controller
                string sqlTableName = accessTypeAttribute.DefautlTableName;
                switch (smsFuncName)
                {
                    case "attachment":
                        sql = "SELECT RECORD_ID,TABLE_NAME FROM " + sqlTableName + " WHERE DOCUMENT_ID=~DOCID~";
                        break;

                    case "notes":
                        sql = "SELECT ATTACH_RECORD_ID,ATTACH_TABLE FROM " + sqlTableName + " WHERE CL_PROG_NOTE_ID=~DOCID~";
                        break;
                }

                if (!string.IsNullOrEmpty(sql))
                {
                    Dictionary<string, object> objDictParms = new Dictionary<string, object>
                    {
                        { "DOCID", recordId },
                    };

                    using (var objRdr = DbFactory.ExecuteReader(userLogin.objRiskmasterDatabase.ConnectionString, sql, objDictParms))
                    {
                        while (objRdr.Read())
                        {
                            recordId = objRdr[0].ToString();
                            tableName = objRdr[1].ToString().ToLower();
                        }
                    }

                    tableName = this.GetProperTableName(tableName);
                    sql = this.authorizeHelper.GetQuery(ref tableName, recordId, smsFuncName, userLogin.objRiskmasterDatabase.ConnectionString);
                    sSecParam = this.GetValidAccessLevel(this.GetAccessLevel(recordId, userLogin, sql, tableName, smsFuncName));
                }
                else
                {
                    sSecParam = this.GetValidAccessLevel(smsFuncName);
                }
            }
            else
            {
                sSecParam = this.GetValidAccessLevel(smsFuncName);
            }
        }

        private string GetSecurityParameterValue(string smsFuncName, ControllerActionDescriptor controllerActionDescriptor, string actionName, UserLogin userLogin, SecurityHelper securityHelper, string bodyData)
        {
            if (smsFuncName.Equals("mdi", StringComparison.InvariantCultureIgnoreCase))
            {
                return this.httpContext.GetRouteData().Values.ContainsKey("zoneName") ?
                    this.GetValidAccessLevel(securityHelper.GetSecurityPrefix(controllerActionDescriptor.RouteValues["zoneName"].ToString(), this.httpContext.GetRouteData(), userLogin))
                    : this.GetValidAccessLevel(securityHelper.GetSecurityPrefix(smsFuncName, this.httpContext.GetRouteData(), userLogin));
            }
            else if (smsFuncName.Equals("common", StringComparison.InvariantCultureIgnoreCase) && actionName.Equals("getrestriction", StringComparison.InvariantCultureIgnoreCase))
            {
                return this.GetValidAccessLevel(securityHelper.GetSecurityPrefix("usesupervisory", this.httpContext.GetRouteData(), userLogin));
            }
            else if (smsFuncName.Equals("search", StringComparison.InvariantCultureIgnoreCase) || smsFuncName.Equals("flexiblesearch", StringComparison.InvariantCultureIgnoreCase))
            {
                return GetSearchAccessLevel(ref smsFuncName, controllerActionDescriptor, securityHelper, bodyData);
            }

            return this.GetValidAccessLevel(securityHelper.GetSecurityPrefix(smsFuncName, this.httpContext.GetRouteData(), this.UserLogin));
        }

        private string GetTableName(object objRequest, ModuleAuthorizeAttribute accessTypeAttribute)
        {
            return Convert.ToString(objRequest.GetType().GetProperty(accessTypeAttribute.TableName) is object ? objRequest.GetType().GetProperty(accessTypeAttribute.TableName).GetValue(objRequest) : string.Empty);
        }

        private string GetValidAccessLevel(string securityPrefix)
        {
            string returnvalue = string.Empty;

            if (!string.IsNullOrEmpty(this.AccessLevel))
            {
                List<string> levels = new List<string>();
                foreach (string level in this.AccessLevel.Split('|'))
                {
                    levels.Add(securityPrefix + (!string.IsNullOrEmpty(level) ? "_" + level : string.Empty));
                }

                returnvalue = levels.FindAll(x => this.SecurityPermissions.ContainsKey(x)).OrderByDescending(x => x.Length).FirstOrDefault();
            }
            else
            {
                if (this.httpContext.Request.Method == "GET")
                {
                    securityPrefix += "_view";
                }
                else if (this.httpContext.Request.Method == "POST")
                {
                    securityPrefix += "_add";
                }
                else if (this.httpContext.Request.Method == "PUT" || this.httpContext.Request.Method == "PATCH")
                {
                    securityPrefix += "_update";
                }
                else if (this.httpContext.Request.Method == "DELETE")
                {
                    securityPrefix += "_delete";
                }

                if (this.SecurityPermissions.Any(p => p.Key == securityPrefix))
                {
                    returnvalue = securityPrefix;
                }
            }
            returnvalue = GetReturnValue(returnvalue, securityPrefix);
            return returnvalue;
        }

        private async Task<bool> IsAuthorized(string accessLevel, ControllerActionDescriptor controllerActionDescriptor, ModuleAuthorizeAttribute accessTypeAttribute)
        {
            var sSecParam = string.Empty;
            string recordId = string.Empty;
            string tableName = string.Empty;
            string sql = string.Empty;
            this.AccessLevel = accessLevel;
            try
            {
                SecurityHelper securityHelper = new SecurityHelper();
                this.authorizeHelper = new ModuleAuthorizeHelper();
                string smsFuncName = string.IsNullOrEmpty(accessTypeAttribute.SMSFunctionName) ? controllerActionDescriptor.ControllerName.ToLower() : accessTypeAttribute.SMSFunctionName.ToLower();
                string actionName = controllerActionDescriptor.ActionName.ToLower();
                this.oSettings = new SysSettings(this.UserLogin.objRiskmasterDatabase.ConnectionString, this.ClientId, this.configKeys, this.connectionStringKeys);
                string bodyData = await this.ReadBodyAsString(this.httpContext.Request);
                string sFuncId;

                if (string.IsNullOrEmpty(accessTypeAttribute.TableName))
                {
                    sSecParam = this.GetSecurityParameterValue(smsFuncName, controllerActionDescriptor, actionName, this.UserLogin, securityHelper, bodyData);

                    this.SecurityPermissions.TryGetValue(sSecParam.ToLower(), out sFuncId);

                    Tuple<bool, bool> isAuthorizise = await this.CheckAuthority(smsFuncName, this.UserLogin, securityHelper, sFuncId);

                    if (!isAuthorizise.Item1)
                    {
                        return isAuthorizise.Item2;
                    }
                }

                this.requestParams = this.GetQueryStrings(this.httpContext.Request);
                string nonMCMFormName = string.Empty;
                string screenFlag = string.Empty;
                GetNonMCMFormName(ref nonMCMFormName, ref screenFlag);

                if (IsFileAndAttachment(screenFlag, smsFuncName))
                {
                    GetRecordTable(ref tableName, ref recordId, accessTypeAttribute);
                    if (IsGetOrDelete(tableName, controllerActionDescriptor.Parameters.Count))
                    {
                        object currentObj = Activator.CreateInstance(controllerActionDescriptor.Parameters[0].ParameterType);
                        object objRequest = Newtonsoft.Json.JsonConvert.DeserializeObject(bodyData, currentObj.GetType());
                        tableName = this.GetTableName(objRequest, accessTypeAttribute);
                        recordId = string.Empty;
                        if (objRequest.GetType().GetProperty(accessTypeAttribute.RecordId) is object)
                        {
                            recordId = this.GetRecordId(objRequest, accessTypeAttribute);
                        }

                        this.IsSearchFunction(smsFuncName, ref accessLevel, ref sSecParam, ref recordId, objRequest);
                    }

                    this.SetRecordId(accessTypeAttribute, ref recordId);
                }

                this.GetSecurityParameter(ref sSecParam, ref recordId, ref tableName, smsFuncName, this.UserLogin, ref sql, accessTypeAttribute);

                this.SecurityPermissions.TryGetValue(sSecParam.ToLower(), out sFuncId);

                // search for admin tracking tables permission
                this.AdminTrackingPermisson(smsFuncName, nonMCMFormName, tableName, this.UserLogin, ref sFuncId);

                Tuple<bool, bool> auth = await this.ValidatePermisson(sFuncId, smsFuncName, securityHelper);

                if (auth.Item1)
                {
                    return auth.Item2;
                }

                return true;
            }
            catch (Exception)
            {
                return true;
            }
            finally
            {
                this.authorizeHelper = null;
                this.requestParams = null;
            }
        }

        private bool IsFileAndAttachment(string screenFlag, string smsFuncName)
        {
            return !(!string.IsNullOrEmpty(screenFlag) && screenFlag == "files" && smsFuncName == "attachment");
        }

        private bool IsGetOrDelete(string tableName, int parametersCount)
        {
            return string.IsNullOrEmpty(tableName) && parametersCount > 0 && this.httpContext.Request.Method != "GET" && this.httpContext.Request.Method != "DELETE";
        }

        private void IsSearchFunction(string smsFuncName, ref string accessLevel, ref string sSecParam, ref string recordId, object objRequest)
        {
            if (smsFuncName == "search")
            {
                accessLevel = Convert.ToString(objRequest.GetType().GetProperty(this.AccessLevel) is object ? objRequest.GetType().GetProperty(this.AccessLevel).GetValue(objRequest) : string.Empty);
                if (!string.IsNullOrEmpty(accessLevel))
                {
                    this.AccessLevel = accessLevel;
                }

                sSecParam = this.GetValidAccessLevel(smsFuncName);
            }

            if (recordId.Contains(","))
            {
                recordId = recordId.Split(',')[0];
            }
        }

        private Dictionary<string, string> LoadSecurityPermissions()
        {
            XDocument document = XDocument.Load(Path.Combine(this.env.ContentRootPath, Path.Combine("App_Data", "SecurityPermissions.xml")));
            var leaves = document.Descendants().Where(e => e.Attribute("funcid") != null).Select(e => e);
            return leaves.ToDictionary(e => this.authorizeHelper.Path(e), e => e.Attribute("funcid").Value);
        }

        private async Task<string> ReadBodyAsString(HttpRequest request)
        {
            string strRequestBody = string.Empty;

            // IMPORTANT: Ensure the requestBody can be read multiple times.
            HttpRequestRewindExtensions.EnableBuffering(request);

            // IMPORTANT: Leave the body open so the next middleware can read it.
            using (StreamReader reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true))
            {
                strRequestBody = await reader.ReadToEndAsync();

                // IMPORTANT: Reset the request body stream position so the next middleware can read it
                request.Body.Position = 0;
            }

            return strRequestBody;
        }
        private void SetRecordId(ModuleAuthorizeAttribute accessTypeAttribute, ref string recordId)
        {
            if (string.IsNullOrEmpty(recordId) && this.httpContext.GetRouteData().Values.Count > 0 && !string.Equals(accessTypeAttribute.TableName, "claim_adjuster"))
            {
                recordId = Convert.ToString(this.httpContext.GetRouteData().Values[accessTypeAttribute.RecordId]) != "0" ? Convert.ToString(this.httpContext.GetRouteData().Values[accessTypeAttribute.RecordId]) : string.Empty;
            }
        }

        private async Task<Tuple<bool, bool>> ValidatePermisson(string sFuncId, string smsFuncName, SecurityHelper securityHelper)
        {
            if (string.IsNullOrEmpty(sFuncId))
            {
                return Tuple.Create(true, true);
            }

            if (securityHelper.GetSecuritySettings(smsFuncName, this.oSettings))
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = "You don't have authority to perform the requested operation. Please contact your system Administrator to enable the permission in General System Parameter Settings.", Type = MessageType.ERROR }));
                return Tuple.Create(true, false);
            }

            if (securityHelper.GetSecuritySettings(Convert.ToInt32(sFuncId), 0, this.UserLogin))
            {
                return Tuple.Create(true, true);
            }
            else
            {
                await this.httpContext.Response.WriteAsync(JsonSerializer.Serialize(new ApiMessage { Message = DONT_HAVE_AUTHORITY_MSG, Type = MessageType.ERROR }));
                return Tuple.Create(true, false);
            }
        }
    }
}