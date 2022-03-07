namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class RuleEngineForPayG : RuleEngineHelper
    {
        private readonly string m_functionalityName = "PAYG";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForPayG(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public double CalculatePayG(PaygDataModel oPaygDataModel)
        {
            string methodIdentifier = "CalcPayG";
            double retVal = 0.0;
            base.CheckPackageImport = true;
            this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }
        public double CalculateTSL(PaygDataModel oPaygDataModel)
        {

            string methodIdentifier = "CalcTSL";
            double retVal = 0.0;
            base.CheckPackageImport = true;
            this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }
        public double CalculateSFSS(PaygDataModel oPaygDataModel)
        {

            string methodIdentifier = "CalcSFSS";
            double retVal = 0.0;
            base.CheckPackageImport = true;
            this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }
    }
}