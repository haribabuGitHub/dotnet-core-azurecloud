namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Security;

    public class RuleEngineForImportTool : RuleEngineHelper
    {
        private readonly string m_functionalityName = "IMPORTTOOL";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForImportTool(UserLogin userLogin, int iClientId) : base(userLogin, iClientId)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public double ImportToolValidation(ImportToolDataModel oImpTpoolDataModel)
        {

            string methodIdentifier = "ImportToolValidation";
            double retVal = 0.0;
            base.CheckPackageImport = false;
            this.InitializeParameters(oImpTpoolDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            this.PostRequestToRuleEngine(this.objRuleEngine);
            return retVal;
        }

        public double ImportToolImportData(ImportToolDataModel oImpTpoolDataModel)
        {
            string methodIdentifier = "ImportToolImportData";
            double retVal = 0.0;
            base.CheckPackageImport = false;
            this.InitializeParameters(oImpTpoolDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            this.PostRequestToRuleEngine(this.objRuleEngine);
            return retVal;
        }
    }
}
