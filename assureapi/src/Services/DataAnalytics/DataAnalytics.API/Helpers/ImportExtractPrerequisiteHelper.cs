using Claims.Common;
using Claims.Db;
using Claims.Security;
using DataAnalytics.Application.Models;
using DataAnalytics.Infrastructure.Interface;
using System;

namespace DataAnalytics.API.Helpers
{
    /// <summary>
    /// ImportExtractPrerequisiteHelper class
    /// </summary>
    public class ImportExtractPrerequisiteHelper : IImportExtractPrerequisiteHelper
    {
        /// <summary>
        /// Get Import Extract Prerequisite.
        /// </summary>
        /// <param name="moduleName">moduleName.</param>
        /// <param name="UserLogin">UserLogin.</param>
        /// <returns></returns>
        public ImportExtractPrerequisite GetImportExtractPrerequisite(string moduleName, UserLogin UserLogin)
        {
            ImportExtractPrerequisite prerequisite = CheckImportExtractPrerequisite(moduleName, UserLogin);

            return prerequisite;
        }

        /// <summary>
        /// Check Import Extract Prerequisite.
        /// </summary>
        /// <param name="moduleName">moduleName.</param>
        /// <param name="UserLogin">UserLogin.</param>
        /// <returns></returns>
        public ImportExtractPrerequisite CheckImportExtractPrerequisite(string moduleName, UserLogin UserLogin)
        {
            ImportExtractPrerequisite prerequisite = new ImportExtractPrerequisite();
            string sql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE ";
            if (moduleName.ToUpper() == "IMPORTTOOL")
            {
                sql += "PARM_NAME = 'ENABLE_IMPORT_TOOL'";
            }
            else
            {
                sql += "PARM_NAME = 'ENABLE_EXTRACT_TOOL'";
            }

            int data = Convert.ToInt32(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));
            if (data != 0)
            {
                sql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'IT_FILE_LOCATION'";
                string selectedLocation = Convert.ToString(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));
                sql = "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME = 'IT_SHARED_LOCATION'";
                string locationValue = Convert.ToString(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));

                if (!string.IsNullOrEmpty(selectedLocation) && !string.IsNullOrEmpty(locationValue))
                {

                    prerequisite = CheckRuleEnginePrerequisite(moduleName, UserLogin, prerequisite);
                }
                else
                {
                    prerequisite.Message = Globalization.GetString("Automation.ImportExtractPrerequisite.GSPCheckFailed", UserLogin.ClientId).Replace("{0}", moduleName);
                }

            }
            else
            {
                prerequisite.Message = Globalization.GetString("Automation.ImportExtractPrerequisite.GSPCheckFailed", UserLogin.ClientId).Replace("{0}", moduleName);
            }
            return prerequisite;
        }

        /// <summary>
        /// Check Check RuleEngine Prerequisite.
        /// </summary>
        /// <param name="moduleName">moduleName.</param>
        /// <param name="UserLogin">UserLogin.</param>
        /// <param name="prerequisite">prerequisite.</param>
        /// <returns></returns>
        public ImportExtractPrerequisite CheckRuleEnginePrerequisite(string moduleName, UserLogin UserLogin, ImportExtractPrerequisite prerequisite)
        {
            string sql = "SELECT RULE_ENGINE_NAME FROM RULE_ENGINE_SETUP WHERE RULE_ENGINE_TYPE!=(SELECT CODE_ID FROM CODES,GLOSSARY WHERE GLOSSARY.SYSTEM_TABLE_NAME='RULE_ENGINE_TYPE' AND GLOSSARY.TABLE_ID=CODES.TABLE_ID AND UPPER(CODES.SHORT_CODE)='RMA')";
            string ruleEngineName = Convert.ToString(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));

            if (!string.IsNullOrEmpty(ruleEngineName))
            {
                sql = "SELECT FUNCTIONALITY_ID  FROM FUNC_RULE_ENGINE_MAPPING INNER JOIN RULE_ENGINE_SETUP ON RULE_ENGINE_SETUP.ROW_ID=FUNC_RULE_ENGINE_MAPPING.RULE_ENGINE_ID WHERE FUNCTIONALITY_ID IN (SELECT CODE_ID FROM CODES WHERE SHORT_CODE = '" + moduleName.ToUpper() + "')";
                int functionalityID = Convert.ToInt32(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));

                if (functionalityID != 0)
                {
                    sql = "SELECT SCRIPT FROM VBS_BUSINESS_RULE_SCRIPTS WHERE FUNCTIONALITY_ID IN (SELECT CODE_ID FROM CODES WHERE SHORT_CODE = '" + moduleName.ToUpper() + "')";
                    string script = Convert.ToString(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));
                    if (!string.IsNullOrEmpty(script))
                    {
                        prerequisite.Result = true;
                    }
                    else
                    {
                        prerequisite.Message = Globalization.GetString("Automation.ImportExtractPrerequisite.RuleEngineScriptCheckFailed", UserLogin.ClientId).Replace("{0}", moduleName);
                    }
                }
                else
                {
                    prerequisite.Message = Globalization.GetString("Automation.ImportExtractPrerequisite.RuleEngineMappingCheckFailed", UserLogin.ClientId).Replace("{0}", moduleName);
                }
            }
            else
            {
                prerequisite.Message = Globalization.GetString("Automation.ImportExtractPrerequisite.RuleEngineConfigCheckFailed", UserLogin.ClientId).Replace("{0}", moduleName);
            }
            return prerequisite;
        }
    }
}
