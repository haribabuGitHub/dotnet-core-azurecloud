namespace Claims.Common.RuleEngineHelper
{
    using System.Collections.Generic;
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class RuleEngineForPolUnitNumber : RuleEngineHelper
    {

        private readonly string m_functionalityName = "POLUNITNUMBER";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForPolUnitNumber(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
           : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public IDictionary<string, string> GetPolicyUnitList(PolUnitDataModel objPolUnitNum)
        {
            string methodIdentifier = "PolUnitText";
            IDictionary<string, string> retVal = null;
            this.InitializeParameters(objPolUnitNum, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPolUnitTextReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPolUnitTextReturn != null)
            {
                retVal = (IDictionary<string, string>)((PolUnitDataModel)oPolUnitTextReturn).BusinessRuleModelOut;
            }
          
            return retVal;
        }
    }
}