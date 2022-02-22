using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Claims.Common;
using Claims.Scripting;
using Claims.Security;
using Claims.Settings;

namespace Claims.Common.RuleEngineHelper
{
    public class BusinessRuleScriptEngine
    {
        private ScriptEngine m_objScriptEngine = null;
        readonly string strConnectionString = string.Empty;
        readonly int iClientid = 0;
        
        private Hashtable m_objScriptValidationErrors = null;
        public Hashtable ScriptValidationErrors
        {
            get
            {
                if (m_objScriptValidationErrors != null)
                    return m_objScriptValidationErrors;
                else
                {
                    m_objScriptValidationErrors = new Hashtable();
                    return m_objScriptValidationErrors;
                }
            }
        }
        
        private Hashtable m_objScriptWarningErrors = null;
        public Hashtable ScriptWarningErrors
        {
            get
            {
                if (m_objScriptWarningErrors != null)
                    return m_objScriptWarningErrors;
                else
                {
                    m_objScriptWarningErrors = new Hashtable();
                    return m_objScriptWarningErrors;
                }
            }
        }

        public UserLogin m_objUserLogin { get; set; }

        public BusinessRuleScriptEngine(UserLogin objUserLogin, string m_connectionString, int m_iClientid)
        {
            strConnectionString = m_connectionString;
            iClientid = m_iClientid;
            m_objUserLogin = objUserLogin;
        }

        public ScriptEngine InitilizeBusinessRuleScriptEngine(string ruleEngineTableName, string dllName)
        {
            m_objScriptValidationErrors = new Hashtable();
            m_objScriptWarningErrors = new Hashtable();
            m_objScriptEngine = this.GetScriptEngine(ruleEngineTableName, dllName);
            return m_objScriptEngine;
        }

        //Should be called AFTER all other context initialization is done.
        //Prepares a runnable script engine and sets flags from the Registry.
        private ScriptEngine GetScriptEngine(string ruleEngineTableName, string dllName)
        {
            ScriptEngine objEngine = new ScriptEngine(strConnectionString, iClientid, ruleEngineTableName, m_objUserLogin);
            objEngine.SetGlobal(ScriptEngine.SCR_VAL_OBJ, m_objScriptValidationErrors);
            objEngine.SetGlobal(ScriptEngine.SCR_WAR_OBJ, m_objScriptWarningErrors);
            objEngine.StartEngine(false, ruleEngineTableName, dllName);
            return objEngine;
        }
    }
}