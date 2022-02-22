using Claims.BusinessRule.DataModel;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;

namespace Claims.Common.RuleEngineHelper
{
    /// <summary>
    /// Rule Engine for Person Involved Gadget Detail
    /// </summary>
    /// <seealso cref="Riskmaster.Common.RuleEngineHelper.RuleEngineHelper" />
    public class RuleEngineForPIGadget : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "PIGADGET";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;
        public RuleEngineForPIGadget(string sUserName, string sDSNName, string sConnstr, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }
        public string GetPIGadgetText(PIGadgetModel objPIGadgetModel)
        {
            string methodIdentifier = "PIGadtText";
            string retVal = "";
            try
            {
                this.InitializeParameters(objPIGadgetModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPIGadgetTextReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPIGadgetTextReturn != null)
                {
                    retVal = Conversion.ConvertObjToStr(((PIGadgetModel)oPIGadgetTextReturn).BusinessRuleModelOut);
                }
                return retVal;

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
