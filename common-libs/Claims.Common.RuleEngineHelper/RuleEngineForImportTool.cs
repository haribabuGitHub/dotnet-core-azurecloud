using Claims.BusinessRule.DataModel;
using System;
using Claims.Security;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineForImportTool : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "IMPORTTOOL";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;

        public RuleEngineForImportTool(UserLogin userLogin, string sConnstr, int iClientId) : base(userLogin, iClientId)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }


        public double ImportToolValidation(ImportToolDataModel oImpTpoolDataModel)
        {

            string methodIdentifier = "ImportToolValidation";
            double retVal = 0.0;
            try
            {
                
                base.CheckPackageImport = false;
                this.InitializeParameters(oImpTpoolDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oImpToolReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
               
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public double ImportToolImportData(ImportToolDataModel oImpTpoolDataModel)
        {

            string methodIdentifier = "ImportToolImportData";
            double retVal = 0.0;
            try
            {

                base.CheckPackageImport = false;
                this.InitializeParameters(oImpTpoolDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oImpToolReturn = this.PostRequestToRuleEngine(this.objRuleEngine);

                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

    }
}
