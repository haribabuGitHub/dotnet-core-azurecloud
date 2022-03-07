namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class RuleEngineForSuperFunds : RuleEngineHelper
    {
        private readonly string m_functionalityName = "SUPERFUNDS";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForSuperFunds(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public double CalculateSuperFund(SuperFundModel oSupFundDataModel)
        {
            string methodIdentifier = "CalcSuperFund";
            double retVal = 0.0;
            this.InitializeParameters(oSupFundDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((SuperFundModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }
            
            return retVal;
        }
    }
}