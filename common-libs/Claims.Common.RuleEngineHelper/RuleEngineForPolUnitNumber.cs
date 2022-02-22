using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Claims.BusinessRule.DataModel;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineForPolUnitNumber : RuleEngineHelper
    {

        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty; 
        private string m_functionalityName = "POLUNITNUMBER";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;


        public RuleEngineForPolUnitNumber(string sUserName, string sDSNName, string sConnstr, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
           : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }

        public IDictionary<string, string> GetPolicyUnitList(PolUnitDataModel objPolUnitNum)
        {
            string methodIdentifier = "PolUnitText";


             IDictionary<string, string>  retVal = null;
            try
            {
                this.InitializeParameters(objPolUnitNum, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPolUnitTextReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPolUnitTextReturn != null)
                {
                    retVal = (IDictionary<string, string>)((PolUnitDataModel)oPolUnitTextReturn).BusinessRuleModelOut;
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e; 
            }
        }

        
    }

}




