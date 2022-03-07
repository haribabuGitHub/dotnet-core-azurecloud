namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Rule Engine for Person Involved Gadget Detail
    /// </summary>
    /// <seealso cref="Riskmaster.Common.RuleEngineHelper.RuleEngineHelper" />
    public class RuleEngineForPIGadget : RuleEngineHelper
    {
        private readonly string m_functionalityName = "PIGADGET";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;
        public RuleEngineForPIGadget(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }
        public string GetPIGadgetText(PIGadgetModel objPIGadgetModel)
        {
            string methodIdentifier = "PIGadtText";
            string retVal = "";
            this.InitializeParameters(objPIGadgetModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPIGadgetTextReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPIGadgetTextReturn != null)
            {
                retVal = Conversion.ConvertObjToStr(((PIGadgetModel)oPIGadgetTextReturn).BusinessRuleModelOut);
            }
            return retVal;
        }
    }
}
