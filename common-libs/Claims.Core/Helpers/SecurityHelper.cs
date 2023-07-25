// <copyright file="SecurityHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Helpers
{
    using System;
    using System.Collections.Generic;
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
        internal static string GetSecurityPrefix(string formName)
        {
            string securityPrefix;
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
            string securityPrifix;
            switch (controllerName)
            {
                case "claimgc":
                case "claimva":
                    securityPrifix = controllerName.Replace("claim", string.Empty);
                    break;
                case "piemployee":
                case "piother":
                    string formName = routeData.Values["formName"].ToString();
                    securityPrifix = GetSecurityPrefix(formName);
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
                        securityPrifix = ClaimantCode(formId, userLogin) + "_claimant";
                    }
                    else
                    {
                        securityPrifix = GetSecurityPrefix(form);
                    }

                    securityPrifix += "_reserve";
                    break;
                default:
                    securityPrifix = controllerName;
                    break;
            }

            return securityPrifix;
        }

        private static string ClaimantCode(int formId, UserLogin userLogin)
        {
            string sql;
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
        /// <param name="controllerName">controllerName.</param>
        /// <param name="settings">settings.</param>
        /// <returns>Security Settings.</returns>
        internal static bool GetSecuritySettings(string controllerName, SysSettings settings)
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
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>SecuritySettings.</returns>
        internal static bool GetSecuritySettings(int moduleName, int accessLevel, UserLogin objUserLogin)
        {
            return objUserLogin.IsAllowedEx(moduleName, accessLevel);
        }

        internal static string SearchFormName(string formname)
        {
            switch (formname.ToLower())
            {
                case "claims":
                case "claim":
                    return "claim";
                case "events":
                case "event":
                    return "event";
                case "entity":
                    return "entity";
                case "funds":
                    return "payment";
                default:
                    return string.Empty;
            }
        }

    }
}