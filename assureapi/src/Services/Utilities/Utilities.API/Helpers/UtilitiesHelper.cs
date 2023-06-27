// <copyright file="UtilitiesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Reflection;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Encryption;
    using Claims.Settings;
    using Ganss.Xss;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json.Linq;
    using Utilities.Application.Models;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    /// Constant Id.
    /// </summary>
    internal enum ConstantId
    {
        /// <summary>
        /// MinusThree - -3.
        /// </summary>
        MinusThree = -3,

        /// <summary>
        /// Zero - 0.
        /// </summary>
        MinusOne = -1,

        /// <summary>
        /// Zero - 0.
        /// </summary>
        Zero,

        /// <summary>
        /// One -1.
        /// </summary>
        One,

        /// <summary>
        /// Two -2.
        /// </summary>
        Two,

        /// <summary>
        /// Three -3.
        /// </summary>
        Three,

        /// <summary>
        /// Four -4.
        /// </summary>
        Four,

        /// <summary>
        /// Five -5.
        /// </summary>
        Five,

        /// <summary>
        /// Six -6.
        /// </summary>
        Six,

        /// <summary>
        /// Seven -7.
        /// </summary>
        Seven,

        /// <summary>
        /// Eight -8.
        /// </summary>
        Eight,

        /// <summary>
        /// Nine -9.
        /// </summary>
        Nine,

        /// <summary>
        /// Ten -10.
        /// </summary>
        Ten,

        /// <summary>
        /// Eleven -11.
        /// </summary>
        Eleven,

        /// <summary>
        /// Twelve -12.
        /// </summary>
        Twelve,

        /// <summary>
        /// Thirteen -13.
        /// </summary>
        Thirteen,

        /// <summary>
        /// Fourteen -14.
        /// </summary>
        Fourteen,

        /// <summary>
        /// Fifteen -15.
        /// </summary>
        Fifteen,

        /// <summary>
        /// Twenty -20.
        /// </summary>
        Twenty = 20,

        /// <summary>
        /// Thirty -30.
        /// </summary>
        Thirty = 30,
    }

    /// <summary>
    /// Helper Class for Utilities.
    /// </summary>
    internal class UtilitiesHelper
    {
        private const int RmbPolMgtGLEnh = 23000;
        private const int RmbPolMgtALEnh = 26000;
        private const int RmbPolMgtWCEnh = 25000;
        private const int RmbPolMgtPCEnh = 42000;
        private const int RmbPolicyBilling = 1200500180;

        /// <summary>
        /// Get config setting for history tracking.
        /// </summary>
        /// <param name="userLogin">User login instance.</param>
        /// <returns>History tracking status.</returns>
        public static bool GetHistoryTrackingEnabledConfigSetting(UserLogin userLogin)
        {
            if (!new SmsPermissions().IsHistTrackEnabled(userLogin.Configuration, userLogin.ClientId, userLogin.objRiskmasterDatabase.ConnectionString))
            {
                return false;
            }
            else
            {
                if (!CommonFunctions.IsValidDbServer(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.objRiskmasterDatabase.DbType))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Dictionary To Object.
        /// </summary>
        /// <typeparam name="T">Generic Type.</typeparam>
        /// <param name="dict">dict.</param>
        /// <returns>Object.</returns>
        internal static T DictionaryToObject<T>(IDictionary<string, string> dict)
            where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                {
                    continue;
                }

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;
                object newA = Convert.ChangeType(WebUtility.HtmlDecode(item.Value), newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }

            return t;
        }

        /// <summary>
        /// Get Query Strings.
        /// </summary>
        /// <param name="request">request.</param>
        /// <param name="includeHtmlFragment">includeHtmlFragment.</param>
        /// <returns>Dictionary.</returns>
        internal static Dictionary<string, string> GetQueryStrings(HttpRequest request, bool includeHtmlFragment = false)
        {
            HtmlSanitizer objHtmlSanitizer = new HtmlSanitizer();
            return request.Query.Keys.ToDictionary(k => k, v => includeHtmlFragment ? request.Query[v].ToString() : objHtmlSanitizer.Sanitize(request.Query[v].ToString()), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        internal List<Codes> SetCodeListInfo(string sourceCode, LocalCache objCache)
        {
            Codes code;
            string[] sourceCodeArray = sourceCode.Split(' ');
            List<Codes> lstCodes = new List<Codes>();
            foreach (string codeId in sourceCodeArray)
            {
                if (!string.IsNullOrEmpty(codeId.Trim()))
                {
                    code = new Codes();
                    code.Id = Conversion.ConvertStrToInteger(codeId);
                    code.Desc = objCache.GetCodeDesc(code.Id);
                    code.ShortCode = objCache.GetShortCode(code.Id);
                    lstCodes.Add(code);
                }
            }

            return lstCodes;
        }

        /// <summary>
        /// Loads OrgHierarchy List.
        /// </summary>
        /// <param name="conString">connection String.</param>
        /// <returns>OrgHierarchy List.</returns>
        internal List<IDictionary<string, object>> LoadOrgHierarchy(string conString)
        {
            List<IDictionary<string, object>> lstOrgHierarchy = new List<IDictionary<string, object>>();
            IDictionary<string, object> objItem;
            using (DbReader objRdr = DbFactory.GetDbReader(conString, "select GLOSSARY_TEXT.table_id,table_name from glossary,GLOSSARY_TEXT where glossary_type_code=5 and GLOSSARY_TEXT.table_id=glossary.table_id"))
            {
                while (objRdr.Read())
                {
                    objItem = new Dictionary<string, object>
                    {
                        { "value", objRdr.GetInt16("table_id") },
                        { "label", objRdr.GetString("table_name") },
                    };
                    lstOrgHierarchy.Add(objItem);
                }
            }

            return lstOrgHierarchy;
        }

        /// <summary>
        /// Sets proper codes to the property.
        /// </summary>
        /// <param name="codes">codes instance.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetCodeInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id > 0)
            {
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
            else if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetCodeDesc(codes.Id);
                codes.ShortCode = objCache.GetShortCode(codes.Id);
            }
        }

        /// <summary>
        /// Sets Organisation heirarchy Code.
        /// </summary>
        /// <param name="codes">Organisation heirarchy Code.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetOrghInfo(Codes codes, LocalCache objCache)
        {
            if (codes.Id == 0 && codes.Desc != string.Empty)
            {
                if (codes.Desc == "-1")
                {
                    codes.Desc = "0";
                }

                codes.Id = Convert.ToInt32(codes.Desc);
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
            else if (codes.Id > 0)
            {
                codes.Desc = objCache.GetEntityLastName(codes.Id);
                codes.ShortCode = objCache.GetEntityAbbreviation(codes.Id);
            }
        }

        /// <summary>
        /// Sets UserGroup Details.
        /// </summary>
        /// <param name="sourceCodeList">UserGroup Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <param name="dsnId">DSN Id.</param>
        /// <param name="secConStr">Security Connection String.</param>
        /// <returns>UserGroup List.</returns>
        internal List<UserGroup> SetUserGroupList(List<string> sourceCodeList, LocalCache objCache, int dsnId, string secConStr)
        {
            UserGroup userGroup;
            List<UserGroup> lstUserGroup = new List<UserGroup>();
            foreach (string sId in sourceCodeList)
            {
                if (!string.IsNullOrEmpty(sId))
                {
                    userGroup = new UserGroup();
                    userGroup.Id = Conversion.ConvertStrToInteger(sId.Split("_")[1]);
                    if (sId.ToUpper().StartsWith("G"))
                    {
                        userGroup.Type = "Group";
                        userGroup.Name = objCache.GetGroupName(userGroup.Id, dsnId);
                    }
                    else
                    {
                        userGroup.Type = "User";
                        userGroup.Name = objCache.GetSystemUserFullName(userGroup.Id, secConStr, dsnId);
                    }

                    lstUserGroup.Add(userGroup);
                }
            }

            return lstUserGroup;
        }

        /// <summary>
        /// Sets CodeList Details.
        /// </summary>
        /// <param name="sourceCode">Code Id List.</param>
        /// <param name="objCache">LocalCache Instance.</param>
        /// <returns>CodeList.</returns>
        internal List<Codes> SetCodeListInfo(List<int> sourceCode, LocalCache objCache)
        {
            Codes code;
            List<Codes> lstCodes = new List<Codes>();
            foreach (int codeId in sourceCode)
            {
                if (codeId > 0)
                {
                    code = new Codes();
                    code.Id = codeId;
                    code.Desc = objCache.GetCodeDesc(code.Id);
                    code.ShortCode = objCache.GetShortCode(code.Id);
                    lstCodes.Add(code);
                }
            }

            return lstCodes;
        }

        /// <summary>
        /// Sets User Information.
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter instance.</param>
        /// <param name="stratawareUserId">strataware UserId.</param>
        /// <param name="dsnId">dsn Id.</param>
        /// <param name="secConStr">Security connnection string.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetUserInfo(GeneralSystemParameter objGeneralSystemParameter, int stratawareUserId, int dsnId, string secConStr, LocalCache objCache)
        {
            Claims.Models.Users userCode = new Claims.Models.Users();
            if (stratawareUserId > 0)
            {
                userCode.Id = Convert.ToInt32(stratawareUserId);
                userCode.Name = objCache.GetSystemUserFullName(stratawareUserId, secConStr);
                userCode.LoginName = objCache.GetSystemLoginName(stratawareUserId, dsnId, secConStr);
            }

            objGeneralSystemParameter.StratawareUserName = userCode;
        }

        /// <summary>
        /// Sets Default user to notify information for new document attach..
        /// </summary>
        /// <param name="objGeneralSystemParameter">GeneralSystemParameter instance.</param>
        /// <param name="createDiaryAttachUserId">CreateDiaryAttach UserId.</param>
        /// <param name="dsnId">dsn Id.</param>
        /// <param name="secConStr">Security connnection string.</param>
        /// <param name="objCache">LocalCache instance.</param>
        internal void SetDocAttachmentDeafultUserInfo(GeneralSystemParameter objGeneralSystemParameter, int docAttachNotficationDefaultUser, UserLogin userlogin, string secConStr, LocalCache objCache)
        {
            Claims.Models.Users userCode = new Claims.Models.Users();
            if (docAttachNotficationDefaultUser > 0)
            {
                userCode.Id = Conversion.ConvertObjToInt(docAttachNotficationDefaultUser, userlogin.ClientId);
                userCode.Name = objCache.GetSystemUserFullName(docAttachNotficationDefaultUser, secConStr);
                userCode.LoginName = objCache.GetSystemLoginName(docAttachNotficationDefaultUser, userlogin.DatabaseId, secConStr);
            }

            objGeneralSystemParameter.DocAttachNotficationDefaultUserName = userCode;
        }

        /// <summary>
        /// GetSecurityPrefix.
        /// </summary>
        /// <param name="formName">formName.</param>
        /// <returns>security prefix.</returns>
        internal string GetSecurityPrefix(string formName)
        {
            string securityPrefix = string.Empty;
            switch (formName)
            {
                case "claimgc":
                case "claimwc":
                case "claimpc":
                case "claimva":
                case "claimhc":
                case "claimlc":
                case "claimdi":
                    securityPrefix = formName.Replace("claim", string.Empty);
                    break;
                case "events":
                    securityPrefix = "event";
                    break;
                default:
                    securityPrefix = formName;
                    break;
            }

            return securityPrefix;
        }

        /// <summary>
        /// GetSecurityPrefix.
        /// </summary>
        /// <param name="controllerName">controllerName.</param>
        /// <param name="routeData">routeData.</param>
        /// <param name="userLogin">userLogin.</param>
        /// <returns>security prefix.</returns>
        internal string GetSecurityPrefix(string controllerName, RouteData routeData, UserLogin userLogin)
        {
            string securityPrifix = string.Empty;
            switch (controllerName)
            {
                case "claimgc":
                case "claimva":
                    securityPrifix = controllerName.Replace("claim", string.Empty);
                    break;
                case "piemployee":
                case "piother":
                    string formName = routeData.Values["formName"].ToString();
                    securityPrifix = this.GetSecurityPrefix(formName);
                    securityPrifix += "_personsinvolved";
                    break;
                case "eventdatedtext":
                    securityPrifix = "event_datedtext";
                    break;
                case "grid":
                    securityPrifix = "gridsetting_grid";
                    break;
                case "event":
                    securityPrifix = "event_add";
                    break;
                case "reserves":
                    string form = routeData.Values["parentName"].ToString();
                    int formId = Convert.ToInt32(routeData.Values["parentId"]);
                    if (form.ToUpper() == "CLAIMANT")
                    {
                        securityPrifix = this.ClaimantCode(formId, userLogin) + "_claimant";
                    }
                    else
                    {
                        securityPrifix = this.GetSecurityPrefix(form);
                    }

                    securityPrifix += "_reserve";
                    break;
                default:
                    securityPrifix = controllerName;
                    break;
            }

            return securityPrifix;
        }

        /// <summary>
        /// Get Path.
        /// </summary>
        /// <param name="element">element.</param>
        /// <returns>Path Element.</returns>
        internal string Path(XElement element)
        {
            List<string> nodeName = new List<string>();
            XElement node = element;
            while (!object.ReferenceEquals(node, null) && !object.ReferenceEquals(node.Parent, null))
            {
                nodeName.Add(node.Name.LocalName.Equals("item") ? node.Attribute("id").Value : node.Name.LocalName);
                node = node.Parent;
            }

            return string.Join("_", Enumerable.Reverse(nodeName));
        }

        /// <summary>
        /// Get Function name.
        /// </summary>
        /// <param name="funcId">funcId.</param>
        /// <param name="iClientId">iClientId.</param>
        /// <param name="secConnString">secConnString.</param>
        /// <returns>Function name.</returns>
        internal string GetFunctionName(string funcId, int iClientId, string secConnString)
        {
            string sReturnValue = string.Empty;
            string funcName = string.Empty;
            StringBuilder sSql = null;
            DbConnection objDbConn = null;
            string sSecurityDsn = string.Empty;
            try
            {
                sSecurityDsn = secConnString;
                objDbConn = DbFactory.GetDbConnection(sSecurityDsn);
                objDbConn.Open();
                sSql = new StringBuilder();
                if (objDbConn.DatabaseType != eDatabaseType.DBMS_IS_ORACLE)
                {
                    sSql.Append(" WITH ctefunction_list ");
                    sSql.Append(" AS ( ");
                    sSql.Append(" SELECT FUNCTION_NAME, FUNC_ID, PARENT_ID FROM FUNCTION_LIST ");
                    sSql.AppendFormat(" WHERE FUNC_ID = {0}", funcId);
                    sSql.Append(" UNION ALL");
                    sSql.Append(" SELECT a.FUNCTION_NAME , a.FUNC_ID , a.PARENT_ID from FUNCTION_LIST a ");
                    sSql.Append(" INNER JOIN ctefunction_list c ");
                    sSql.Append(" ON a.FUNC_ID = c.PARENT_ID) ");
                    sSql.Append(" SELECT STUFF(REPLACE((SELECT '#!' + LTRIM(RTRIM(FUNCTION_NAME)) AS 'data()' FROM ctefunction_list t2 ORDER BY t2.FUNC_ID ASC FOR XML PATH('')),' #!','--> '), 1, 2, '')");
                    sSql.Append(" AS FUNCTION_NAME ");
                }
                else
                {
                    sSql.Append(" SELECT LISTAGG(FUNCTION_NAME, '--> ') WITHIN GROUP (ORDER BY FUNC_ID) AS FUNCTION_NAME ");
                    sSql.Append(" FROM ( SELECT FUNCTION_NAME, FUNC_ID, PARENT_ID ");
                    sSql.Append(" FROM FUNCTION_LIST ");
                    sSql.AppendFormat(" START WITH FUNCTION_LIST.FUNC_ID = {0}", funcId);
                    sSql.Append(" CONNECT BY PRIOR PARENT_ID = FUNC_ID ) ");
                }

                using (DbReader objReader = DbFactory.GetDbReader(sSecurityDsn, sSql.ToString()))
                {
                    while (objReader.Read())
                    {
                        funcName = Convert.ToString(objReader["FUNCTION_NAME"]);
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message, e);
            }
            finally
            {
                sSql = null;
                if (objDbConn != null)
                {
                    objDbConn.Dispose();
                }
            }

            return funcName;
        }

        /// <summary>
        /// Get SecuritySettings.
        /// </summary>
        /// <param name="controllerName">controllerName.</param>
        /// <param name="settings">settings.</param>
        /// <returns>Security Settings.</returns>
        internal bool GetSecuritySettings(string controllerName, SysSettings settings)
        {
            bool validFlag = false;
            if (!string.IsNullOrEmpty(controllerName))
            {
                switch (controllerName)
                {
                    case "timeandexpense":
                        if (controllerName.Equals("timeandexpense", StringComparison.InvariantCultureIgnoreCase) && !settings.UseTAndE)
                        {
                            validFlag = true;
                        }

                        break;
                    case "casemanagement":
                        validFlag = CheckSettings(settings.CaseMgmtFlag.Equals(0));
                        break;

                    case "brs":
                        validFlag = CheckSettings(settings.UseBillReview);
                        break;
                    case "fnolreserve":
                        validFlag = CheckSettings(settings.FNOLReserve);
                        break;
                    case "claimdi":
                    case "nonoccparameter":
                        validFlag = CheckSettings(settings.UseDILOB);
                        break;
                    case "claimlc":
                    case "lifeclaimparameter":
                        validFlag = CheckSettings(settings.UseLCLOB);
                        break;
                    case "claimpc":
                    case "propertyclaimparameter":
                        validFlag = CheckSettings(settings.UsePCLOB);
                        break;
                    case "vehicleclaimparameter":
                        validFlag = CheckSettings(settings.UseVALOB);
                        break;
                    case "workercompparameter":
                        validFlag = CheckSettings(settings.UseWCLOB);
                        break;
                    case "generalclaimparameter":
                        validFlag = CheckSettings(settings.UseGCLOB);
                        break;
                    case "healthclaimparameter":
                        validFlag = CheckSettings(settings.UseHCLOB);
                        break;
                    case "policy":
                        validFlag = CheckSettings(settings.UsePolicyInterface);
                        break;
                    case "reserveworksheet":

                        break;
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Get SecuritySettings.
        /// </summary>
        /// <param name="moduleName">ModuleName.</param>
        /// <param name="accessLevel">AccessLevel.</param>
        /// <param name="clientId">clientId.</param>
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SecuritySettings.</returns>
        internal bool GetSecuritySettings(int moduleName, int accessLevel, int clientId, UserLogin objUserLogin)
        {
            bool isAllowed = false;
            try
            {
                if (objUserLogin.IsAllowedEx(moduleName, accessLevel))
                {
                    isAllowed = true;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return isAllowed;
        }

        /// <summary>
        /// Get Org Level List.
        /// </summary>
        /// <param name="resoureItem">Resoure Item.</param>
        /// <returns>OrgLevelList.</returns>
        internal List<IDictionary<string, object>> GetOrgLevelList(IDictionary<string, object> resoureItem)
        {
            var filteredResoureItem = resoureItem.Where(x => x.Key.Contains("orgLevel")).ToDictionary(x => x.Key, x => x.Value);
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem = null;
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "orgLevel:option1":
                        objItem.value = 1012;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option2":
                        objItem.value = 1005;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option3":
                        objItem.value = 1006;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option4":
                        objItem.value = 1007;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option5":
                        objItem.value = 1008;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option6":
                        objItem.value = 1009;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option7":
                        objItem.value = 1010;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option8":
                        objItem.value = 1011;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }

        internal List<IDictionary<string, object>> GetChkEftDateList(IDictionary<string, object> resoureItem)
        {
            var filteredResoureItem = resoureItem.Where(x => x.Key.Contains("eftChkDate")).ToDictionary(x => x.Key, x => x.Value);
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            dynamic objItem = null;
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "eftChkDate_TransDate":
                        objItem.value = 0;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    case "eftChkDate_ActualDate":
                        objItem.value = 1;
                        objItem.label = ((JContainer)((JObject)item.Value).First).First.ToString();
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
        }

        /// <summary>
        ///  ClearSysSettings.
        /// </summary>
        /// <param name="clientId">ClientId.</param>
        /// <param name="configKeys">AccessLevel.</param>
        /// <param name="authToken">clientId.</param>
        /// <param name="uri">Uri.</param>
        internal void ClearSysSettings(int clientId, IConfiguration configKeys, string authToken, string uri)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(configKeys.GetValue<string>("BaseUrl"));
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authToken.Replace("bearer", string.Empty));
                httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(clientId.ToString()));
                var response = httpClient.DeleteAsync(uri).Result;
            }
        }

        /// <summary>
        /// Method will used to check whether Billing Options can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="billingSystemSetup">Billing System Setup Func Id.</param>
        /// <returns>Show Billing Options screen.</returns>
        internal bool CheckBillingOptions(UserLogin userLogin, int billingSystemSetup)
        {
            SmsPermissions smsPermissions = new SmsPermissions();
            smsPermissions.IsEnhPolEnabled(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
            bool isBillingSysEnabled = smsPermissions.IsBillingSysEnabled(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
            int isEnhPolOrPolTrack = smsPermissions.CtrEnhPolEnabled4LOBs;
            bool isPCEnhPolEnabled = smsPermissions.IsPCPolEnhEnabled;
            bool isWCEnhPolEnabled = smsPermissions.IsWCPolEnhEnabled;
            bool isGLEnhPolEnabled = smsPermissions.IsGLPolEnhEnabled;
            bool isALEnhPolEnabled = smsPermissions.IsALPolEnhEnabled;
            bool isGLEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtGLEnh);
            bool isALEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtALEnh);
            bool isPCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtPCEnh);
            bool isWCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtWCEnh);
            if (!userLogin.IsAllowedEx(billingSystemSetup))
            {
                return false;
            }

            if (!isALEnhPolAllowed && !isGLEnhPolAllowed && !isPCEnhPolAllowed && !isWCEnhPolAllowed)
            {
                return false;
            }
            else
            {
                if (isEnhPolOrPolTrack == 0)
                {
                    return false;
                }
                else if (!userLogin.IsAllowedEx(RmbPolicyBilling) || !isBillingSysEnabled)
                {
                    return false;
                }
            }

            if ((!isPCEnhPolAllowed || !isPCEnhPolEnabled) && (!isWCEnhPolAllowed || !isWCEnhPolEnabled) && (!isALEnhPolAllowed || !isALEnhPolEnabled) &&
               (!isGLEnhPolAllowed || !isGLEnhPolEnabled))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check whether access for the temporary Access Links List .
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="rmbTempAccess">RMB Temp Access.</param>
        /// <returns>Temporary.</returns>
        internal bool CheckTemporaryAccessLinksList(SysSettings oSettings, UserLogin userLogin, int rmbTempAccess)
        {
            return oSettings.UseTempAccess != 0 && userLogin.IsAllowedEx(rmbTempAccess);
        }

        /// <summary>
        /// Method will used to check whether Entity Cleanup Tool.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="entityCleanUp">Entity Clean Up funcId.</param>
        /// <param name="userLogin">UserLogin.</param>
        /// <returns>Entity Cleanup Tool.</returns>
        internal bool CheckEntityCleanUpTool(SysSettings oSettings, int entityCleanUp, UserLogin userLogin)
        {
            return oSettings.UseEntityCleanupTool && userLogin.IsAllowedEx(entityCleanUp);
        }

        /// <summary>
        /// Method will used to check whether Rule Engine.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="funcId">Function Id.</param>
        /// <returns>Rule Engine.</returns>
        internal bool CheckRuleEnginePermission(SysSettings oSettings, UserLogin userLogin, int funcId)
        {
            return oSettings.UseRuleEngine && userLogin.IsAllowedEx(funcId);
        }

        /// <summary>
        /// Method will Proceed Calculation option Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">UserLogin.</param>
        /// <param name="proceedCalculationOption">Proceed Calculation Option.</param>
        /// <returns>Permission.</returns>
        internal bool CheckProceedCalculationOptionPermission(SysSettings oSettings, UserLogin userLogin, int proceedCalculationOption)
        {
            return oSettings.UseLCLOB && userLogin.IsAllowedEx(proceedCalculationOption);
        }

        /// <summary>
        /// Method will FraudScore Setup Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">UserLogin.</param>
        /// <param name="fraudScoreSetupFuncId">Fraud Score Setup.</param>
        /// <returns>Permission.</returns>
        internal bool CheckFraudScoreSetupPermission(SysSettings oSettings, UserLogin userLogin, int fraudScoreSetupFuncId)
        {
            return Conversion.ConvertStrToBool(oSettings.EnableFAS.ToString()) && userLogin.IsAllowedEx(fraudScoreSetupFuncId);
        }

        /// <summary>
        /// Method will used to check Incident Report Permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="rmbIncidentReport">Rmb Incident Report.</param>
        /// <returns>Rule Engine.</returns>
        internal bool CheckIncidentReportPermission(UserLogin userLogin, SysSettings oSettings, int rmbIncidentReport)
        {
            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(rmbIncidentReport))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check Incident Config Permission.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="userLogin">User Login.</param>
        /// <param name="rmbIncidentAccess">Rmb Incident Report.</param>
        /// <returns>Rule Engine.</returns>
        internal bool CheckIncidentConfigPermission(SysSettings oSettings, UserLogin userLogin, int rmbIncidentAccess)
        {
            if (oSettings.UseIncidentCollection == 0 || !userLogin.IsAllowedEx(rmbIncidentAccess))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check Error Tracer Permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="rmoErrorTracer">RMO Error Tracer.</param>
        /// <returns>Error Tracer.</returns>
        internal bool CheckErrorTracerPermission(UserLogin userLogin, int rmoErrorTracer)
        {
            if (!userLogin.IsAllowedEx(rmoErrorTracer) || (userLogin.Configuration.GetValue<bool>("CloudDeployed") && RMConfigurationManager.GetAppSetting(userLogin.Configuration, "loggerName", userLogin.ClientId, userLogin.objUser.NlsCode, userLogin.AuthToken)?.ToLower() == "filelog"))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to return whether log file screen permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="functionId">Function ID.</param>
        /// <returns>Log file screen.</returns>
        internal bool CheckLogFile(UserLogin userLogin, int functionId)
        {
            return userLogin.Configuration.GetValue<bool>("CloudDeployed") && RMConfigurationManager.GetAppSetting(userLogin.Configuration, "loggerName", userLogin.ClientId, userLogin.objUser.NlsCode, userLogin.AuthToken)?.ToLower() == "filelog" && userLogin.IsAllowedEx(functionId);
        }

        /// <summary>
        /// Method will used to return Upload Config Setting Permission.
        /// </summary>
        /// <param name="userLogin">User Login.</param>
        /// <param name="uploadConfigFuncId">Upload Config Func Id.</param>
        /// <returns>Log file screen.</returns>
        internal bool CheckUploadConfigSettingPermission(UserLogin userLogin, int uploadConfigFuncId)
        {
            return userLogin.Configuration.GetValue<bool>("CloudDeployed") && userLogin.IsAllowedEx(uploadConfigFuncId);
        }

        /// <summary>
        /// Method will used to check whether Policy Management can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="policyManagementSetup"> Policy Management Setup Func Id.</param>
        /// <returns>Show Policy Management screen.</returns>
        internal bool CheckPolicyManagement(UserLogin userLogin, int policyManagementSetup)
        {
            SmsPermissions smsPermissions = new SmsPermissions();
            smsPermissions.IsEnhPolEnabled(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
            smsPermissions.IsBillingSysEnabled(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);
            int isEnhPolOrPolTrack = smsPermissions.CtrEnhPolEnabled4LOBs;
            bool isPCEnhPolEnabled = smsPermissions.IsPCPolEnhEnabled;
            bool isWCEnhPolEnabled = smsPermissions.IsWCPolEnhEnabled;
            bool isGLEnhPolEnabled = smsPermissions.IsGLPolEnhEnabled;
            bool isALEnhPolEnabled = smsPermissions.IsALPolEnhEnabled;
            bool isGLEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtGLEnh);
            bool isALEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtALEnh);
            bool isPCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtPCEnh);
            bool isWCEnhPolAllowed = userLogin.IsAllowedEx(RmbPolMgtWCEnh);
            if (!userLogin.IsAllowedEx(policyManagementSetup))
            {
                return false;
            }

            if (!isALEnhPolAllowed && !isGLEnhPolAllowed && !isPCEnhPolAllowed && !isWCEnhPolAllowed)
            {
                return false;
            }
            else if (isEnhPolOrPolTrack == 0)
            {
                return false;
            }

            if ((!isPCEnhPolAllowed || !isPCEnhPolEnabled) && (!isWCEnhPolAllowed || !isWCEnhPolEnabled) && (!isALEnhPolAllowed || !isALEnhPolEnabled) &&
                (!isGLEnhPolAllowed || !isGLEnhPolEnabled))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check whether Medical Managment Setup can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="rmbMedicalMgmtSetup"> Medical Managment Setup Func ID.</param>
        /// <returns>Show Medical Managment Setup.</returns>
        internal bool CheckMedicalManagmentSetupPermission(UserLogin userLogin, SysSettings oSettings, int rmbMedicalMgmtSetup)
        {
            if (!userLogin.IsAllowedEx(rmbMedicalMgmtSetup) || !oSettings.UseMedicalManagement)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to check whether Grid Configuration and Grid State Screen can be shown or not.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="globalGrid"> Global Grid.</param>
        /// <param name="funcId">function Id.</param>
        /// <returns>Show Grid Setting and Grid Configuration.</returns>
        internal bool CheckGridSettingPermission(UserLogin userLogin, int globalGrid, int funcId)
        {
            return userLogin.IsAllowedEx(globalGrid) && userLogin.IsAllowedEx(funcId);
        }

        /// <summary>
        /// Method will used to check whether Brs Permission.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="brsFuncId"> BRS Func ID.</param>
        /// <returns>BRS permission.</returns>
        internal bool BRSPermission(UserLogin userLogin, SysSettings oSettings, int brsFuncId)
        {
            return userLogin.IsAllowedEx(brsFuncId) && oSettings.IsBRSInstalled();
        }

        /// <summary>
        /// Method will used to check whether Vss Interface log Permission.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="vssInterfaceFuncId"> Vss Interface Func ID.</param>
        /// <returns>Vss Interface log permission.</returns>
        internal bool VssInterfaceLogPermission(UserLogin userLogin, SysSettings oSettings, int vssInterfaceFuncId)
        {
            return userLogin.IsAllowedEx(vssInterfaceFuncId) && oSettings.EnableVSS == -1;
        }

        /// <summary>
        /// Method will used to check whether Document Mapping and User Data Mapping.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="mappingFuncId"> mapping Func ID.</param>
        /// <returns>Vss Interface log permission.</returns>
        internal bool DocumentAndUserDataMappingPermission(UserLogin userLogin, SysSettings oSettings, int mappingFuncId)
        {
            return userLogin.IsAllowedEx(mappingFuncId) && oSettings.UseImgRight;
        }

        /// <summary>
        /// Method will used to check File Mark Mapping.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="mappingFuncId"> mapping Func ID.</param>
        /// <returns>File Mark Mapping.</returns>
        internal bool FileMarkMappingMappingPermission(UserLogin userLogin, SysSettings oSettings, int mappingFuncId)
        {
            return userLogin.IsAllowedEx(mappingFuncId) && oSettings.UseImgRightWebService;
        }

        /// <summary>
        /// Method will used to check Policy Search Data Mapping Func Id.
        /// </summary>
        /// <param name="userLogin">user login object.</param>
        /// <param name="oSettings">Sys Settings.</param>
        /// <param name="mappingFuncId"> mapping Func ID.</param>
        /// <returns>Policy Search Data Mapping.</returns>
        internal bool PolicySearchDataMappingPermission(UserLogin userLogin, SysSettings oSettings, int mappingFuncId)
        {
            if (!userLogin.IsAllowedEx(mappingFuncId))
            {
                return false;
            }

            if (userLogin.objRiskmasterDatabase.OrgSecFlag)
            {
                if (!oSettings.UsePolicyInterface || !oSettings.EnableTPAAccess)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Method will used to Line Of Business.
        /// </summary>
        /// <param name="oSettings">Sys Settings.</param>
        /// <returns>Line of business Permission.</returns>
        internal bool LineOfBusinessPermission(SysSettings oSettings)
        {
            bool bIsClaimGCEnabled = oSettings.UseGCLOB;
            bool bIsClaimDIEnabled = oSettings.UseDILOB;
            bool bIsClaimPCEnabled = oSettings.UsePCLOB;
            bool bIsClaimVAEnabled = oSettings.UseVALOB;
            bool bIsClaimWCEnabled = oSettings.UseWCLOB;
            bool bIsClaimHCEnabled = oSettings.UseHCLOB;
            bool bIsClaimLCEnabled = oSettings.UseLCLOB;
            return bIsClaimDIEnabled || bIsClaimPCEnabled || bIsClaimVAEnabled || bIsClaimWCEnabled || bIsClaimGCEnabled || bIsClaimHCEnabled || bIsClaimLCEnabled;
        }

        private static bool CheckSettings(bool settingEnabled)
        {
            if (!settingEnabled)
            {
                return true;
            }

            return false;
        }

        private string ClaimantCode(int formId, UserLogin userLogin)
        {
            string sql = string.Empty;
            Dictionary<string, int> objParms = new Dictionary<string, int>();
            string lob = string.Empty;
            try
            {
                objParms.Add("claimantRowId", formId);
                sql = "SELECT SHORT_CODE FROM CODES_TEXT WHERE CODE_ID IN (SELECT LINE_OF_BUS_CODE FROM CLAIM WHERE CLAIM_ID in (SELECT CLAIM_ID FROM CLAIMANT WHERE CLAIMANT_ROW_ID = ~claimantRowId~))";
                object o = DbFactory.ExecuteScalar(userLogin.objRiskmasterDatabase.ConnectionString, sql, objParms);
                lob = Convert.ToString(o);

                if (!string.IsNullOrEmpty(lob))
                {
                    return lob.ToLower();
                }
                else
                {
                    return lob;
                }
            }
            catch (Exception)
            {
                return lob;
            }
        }
    }
}