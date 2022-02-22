using Claims.BusinessRule.DataModel;
using Claims.Security;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineForExtractTool : RuleEngineHelper
    {
        private readonly string m_functionalityName = "ExtractTool";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForExtractTool(UserLogin userLogin, int iClientId) : base(userLogin, iClientId)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public double ExtractToolDataManipulation(ExtractToolDataModel model)
        {
            string methodIdentifier = "ExtractToolDataManipulation";
            double retVal = 0.0;
            base.CheckPackageImport = false;
            this.InitializeParameters(model, iRuleEngineId, methodIdentifier, m_functionalityName);
            this.PostRequestToRuleEngine(this.objRuleEngine);
            return retVal;
        }
    }
}
