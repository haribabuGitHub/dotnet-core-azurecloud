using Claims.BusinessRule.DataModel;
using System;
using Claims.Security;
using Claims.ExceptionTypes;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineForDigital360 : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "GLOBALNET";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;

        public RuleEngineForDigital360(UserLogin userLogin, string sConnstr, int iClientId) : base(userLogin, iClientId)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }

        public double Digital360ObjectManipulation(Digital360RulEngine digital360model)
        {
            string methodIdentifier = "Digital360ObjectManipulation";
            double retVal = 0.0;
            try
            {
                base.CheckPackageImport = false;
                this.InitializeParameters(digital360model, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oImpToolReturn = this.PostRequestToRuleEngine(this.objRuleEngine);

                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public double Digital360PostSave(Digital360RulEngine digital360model)
        {
            string methodIdentifier = "Digital360PostSave";
            double retVal = 0.0;
            try
            {
                base.CheckPackageImport = false;
                this.InitializeParameters(digital360model, iRuleEngineId, methodIdentifier, m_functionalityName);
                this.PostRequestToRuleEngine(this.objRuleEngine);

                return retVal;

            }
            catch (Exception e)
            {
                throw new RMAppException(e.Message, e);
            }
        }
    }
}
