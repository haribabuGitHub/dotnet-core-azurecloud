// <copyright file="SecurityHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Claims.Db;
    using Claims.Security;
    using Claims.Settings;
    using Microsoft.AspNetCore.Routing;


    /// <summary>
    /// Helper Class for Utilities.
    /// </summary>
    internal class SecurityHelper
    {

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

        private static bool CheckSettings(bool settingEnabled)
        {
            if (!settingEnabled)
            {
                return true;
            }

            return false;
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

        internal string SearchFormName(string formname)
        {
            switch (formname.ToLower())
            {
                case "claims":
                case "claim":
                    return "claim";
                case "events":
                case "event":
                    return "event";
                default:
                    return string.Empty;
            }
        }

    }
}