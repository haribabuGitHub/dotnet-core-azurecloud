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
                string strParmValue = Convert.ToString(DbFactory.ExecuteScalar(UserLogin.objRiskmasterDatabase.ConnectionString, sql));

                if (!string.IsNullOrEmpty(strParmValue))
                {

                    prerequisite = CheckRuleEnginePrerequisite(moduleName, UserLogin, prerequisite);
                }
                else
                {
                    prerequisite.Message = "Please check the location setting for " + moduleName + " in General System Parameter";
                }

            }
            else
            {
                prerequisite.Message = "Please check the setting for " + moduleName + " in General System Parameter";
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
                        prerequisite.Message = "Please add the script for " + moduleName + " in Riskmaster Business Rule Engine Screen";
                    }
                }
                else
                {
                    prerequisite.Message = "Please check the mapping for " + moduleName + " in Rule Engine Mapping Screen";
                }
            }
            else
            {
                prerequisite.Message = "Please check the setting for " + moduleName + " in Rule Engine Configuration Screen";
            }
            return prerequisite;
        }
    }
}
