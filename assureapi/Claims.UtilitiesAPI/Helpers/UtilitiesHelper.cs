// <copyright file="UtilitiesHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Xml.Linq;
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.Settings;
    using Claims.UtilitiesAPI.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Constant Id.
    /// </summary>
    internal enum ConstantId
    {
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
    /// LOB Code Values.
    /// </summary>
    internal enum LOBCode : int
    {
        /// <summary>
        /// General Claim.
        /// </summary>
        GC = 241,

        /// <summary>
        /// Health Claim.
        /// </summary>
        HC = 847,

        /// <summary>
        /// Life Claim
        /// </summary>
        LC = 846,

        /// <summary>
        /// Non-Occ claim.
        /// </summary>
        DI = 844,

        /// <summary>
        /// Property Claim.
        /// </summary>
        PC = 845,

        /// <summary>
        /// Vechile Accident Claim.
        /// </summary>
        VA = 242,

        /// <summary>
        /// Worker's Compenstation Cliam
        /// </summary>
        WC = 243,
    }

    /// <summary>
    /// Helper Class for Utilities.
    /// </summary>
    internal class UtilitiesHelper
    {

        /// <summary>
        /// General Claim Func Id.
        /// </summary>
        private const int GCFuncId = 430000;
        /// <summary>
        /// Health Claim Function Id.
        /// </summary>
        private const int HCFuncId = 440000;

        /// <summary>
        /// Life Claim Function Id.
        /// </summary>
        private const int LCFuncId = 450000;

        /// <summary>
        /// Non Occ Claim Function Id.
        /// </summary>
        private const int DIFuncId = 460000;

        /// <summary>
        /// Property Claim Function Id.
        /// </summary>
        private const int PCFuncId = 470000;

        /// <summary>
        /// Vichle Accident Function Id.
        /// </summary>
        private const int VAFuncId = 480000;

        /// <summary>
        /// Worker's Comp Function Id.
        /// </summary>
        private const int WCFuncId = 490000;

        /// <summary>
        /// Payment Parameter Func Id.
        /// </summary>
        private const int PaymentFuncId = 420000;

        /// <summary>
        /// General System Parameter Func Id.
        /// </summary>
        private const int GSPFuncId = 410000;

        /// <summary>
        /// Funds Function Id.
        /// </summary>
        private const int FUNDSFuncId = 420000;

        /// <summary>
        /// Lock Object.
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>
        /// xDoc.
        /// </summary>
        private XDocument xDoc = null;

        /// <summary>
        /// Hosting Env.
        /// </summary>
        private IWebHostEnvironment hostingEnv;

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
            Users userCode = new Users();
            if (stratawareUserId > 0)
            {
                userCode.Id = Convert.ToInt32(stratawareUserId);
                userCode.Name = objCache.GetSystemUserFullName(stratawareUserId, secConStr);
                userCode.LoginName = objCache.GetSystemLoginName(stratawareUserId, dsnId, secConStr);
            }

            objGeneralSystemParameter.StratawareUserName = userCode;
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
                        if (settings.CaseMgmtFlag.Equals(0))
                        {
                            validFlag = true;
                        }

                        break;

                    case "brs":
                        if (!settings.UseBillReview)
                        {
                            validFlag = true;
                        }

                        break;
                    case "fnolreserve":
                        if (!settings.FNOLReserve)
                        {
                            validFlag = true;
                        }

                        break;
                    case "claimdi":
                    case "nonoccparameter":
                        if (!settings.UseDILOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "claimlc":
                    case "lifeclaimparameter":
                        if (!settings.UseLCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "claimpc":
                    case "propertyclaimparameter":
                        if (!settings.UsePCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "vehicleclaimparameter":
                        if (!settings.UsePCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "workercompparameter":
                        if (!settings.UseWCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "generalclaimparameter":
                        if (!settings.UseGCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "healthclaimparameter":
                        if (!settings.UseHCLOB)
                        {
                            validFlag = true;
                        }

                        break;
                    case "policy":
                        if (!settings.UsePolicyInterface)
                        {
                            validFlag = true;
                        }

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
        /// Get SecuritySettings.
        /// </summary>
        /// <param name="resoureItem">Resoure Item.</param>
        /// <returns>OrgLevelList.</returns>
        internal List<IDictionary<string, object>> GetOrgLevelList(Resources resoureItem)
        {
            List<IDictionary<string, object>> lstItem = new List<IDictionary<string, object>>();
            Dictionary<string, string> filteredResoureItem = resoureItem._embedded.PageResources.Where(x => x.Key.Contains("orgLevel")).ToDictionary(x => x.Key, x => x.Value);
            dynamic objItem = null;
            foreach (var item in filteredResoureItem)
            {
                objItem = new ExpandoObject() as IDictionary<string, object>;
                switch (item.Key)
                {
                    case "orgLevel:option1":
                        objItem.value = 0;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option2":
                        objItem.value = 1005;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option3":
                        objItem.value = 1006;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option4":
                        objItem.value = 1007;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option5":
                        objItem.value = 1008;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option6":
                        objItem.value = 1009;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option7":
                        objItem.value = 1010;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option8":
                        objItem.value = 1011;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    case "orgLevel:option9":
                        objItem.value = 1012;
                        objItem.label = item.Value;
                        lstItem.Add(objItem);
                        break;
                    default:
                        break;
                }
            }

            return lstItem;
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

        internal MenuList GetMenu(IWebHostEnvironment hosting, UserLogin userLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys)
        {
            MenuList menuList = new MenuList();
            Menu menu = new Menu();
            List<MenuItem> menuItemList = new List<MenuItem>();
            try
            {
                SysSettings objSettings = new SysSettings(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, configKeys, connectionStringKeys);
                this.hostingEnv = hosting;
                List<XNode> element = this.UtilitiesMenuDoc.Descendants("item").Where(e => e.Attribute("zone") != null &&
                string.Equals(e.Attribute("zone").Value, "utilities", StringComparison.InvariantCultureIgnoreCase)).DescendantNodes().Distinct().ToList();

                if (element != null)
                {
                    foreach (XNode x in element)
                    {
                        MenuItem item = new MenuItem();
                        XElement xItem = (XElement)x;
                        item.Title = xItem.Attribute("title").Value;
                        item.Visible = xItem.Attribute("visible").Value;
                        item.SystemName = xItem.Attribute("sysName").Value;
                        item.SystemModuleName = xItem.Attribute("sysModuleName").Value;
                        item.Href = xItem.Attribute("href").Value;
                        if (this.IsAllowed(item.SystemModuleName, objSettings, userLogin))
                        {
                            menuItemList.Add(item);
                        }
                    }

                    menu.MenuList = menuItemList;
                }

                menuList.Embedded = menu;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return menuList;
        }

        /// <summary>
        /// Is Allowed Permission.
        /// </summary>
        /// <param name="systemModuleName"></param>
        /// <param name="objSettings"></param>
        /// <returns></returns>
        private bool IsAllowed(string systemModuleName, SysSettings objSettings, UserLogin userLogin)
        {
            bool isAllowed = default(bool);

            switch (systemModuleName)
            {
                case "claimgc":
                    isAllowed = objSettings.UseGCLOB && this.GetSecuritySettings(GCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimhc":
                    isAllowed = objSettings.UseHCLOB && this.GetSecuritySettings(HCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimlc":
                    isAllowed = objSettings.UseLCLOB && this.GetSecuritySettings(LCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimdi":
                    isAllowed = objSettings.UseDILOB && this.GetSecuritySettings(DIFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimpc":
                    isAllowed = objSettings.UsePCLOB && this.GetSecuritySettings(PCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimva":
                    isAllowed = objSettings.UseVALOB && this.GetSecuritySettings(VAFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "claimwc":
                    isAllowed = objSettings.UseWCLOB && this.GetSecuritySettings(PCFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "paymentparametersetup":
                    isAllowed = this.GetSecuritySettings(PaymentFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                case "generalsystemparametersetup":
                    isAllowed = this.GetSecuritySettings(GSPFuncId, 1, userLogin.ClientId, userLogin);
                    break;
                default:
                    isAllowed = true;
                    break;
            }

            return isAllowed;
        }

        /// <summary>
        /// Gets Utility Menu.
        /// </summary>
        private XDocument UtilitiesMenuDoc
        {
            get
            {
                lock (LockObject)
                {
                    if (object.ReferenceEquals(this.xDoc, null))
                    {
                        this.xDoc = XDocument.Load(System.IO.Path.Combine(this.hostingEnv.ContentRootPath, "App_Data\\UXMDIMenu.xml"));
                    }

                    return this.xDoc;
                }
            }
        }
    }
}