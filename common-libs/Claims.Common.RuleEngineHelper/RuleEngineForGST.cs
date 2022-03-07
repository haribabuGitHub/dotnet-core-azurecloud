namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class RuleEngineForGst : RuleEngineHelper
    {
        private readonly string m_functionalityName = "Gst";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForGst(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public double CalculateInsurerITC(CalculateGstModel objCalculateInsurerItcModel)
        {
            string methodIdentifier = "InsurerITC";
            double retVal = 0.0;
            objCalculateInsurerItcModel.GSTAmt = CalculateGSTAmount(objCalculateInsurerItcModel);
            this.InitializeParameters(objCalculateInsurerItcModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }
            return retVal;
        }

        public double CalculateDecreasingAdj(CalculateGstModel objCalculateDecreasingAdjModel)
        {
            //gst included
            //funds amt
            //gst rate
            //excess insurance
            //itc payee

            string methodIdentifier = "DecreasingAdj";
            double retVal = 0.0;
            this.InitializeParameters(objCalculateDecreasingAdjModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }
            return retVal;
        }

        public double CalculateGSTAmount(CalculateGstModel objCalculateGstModel)
        {
            string methodIdentifier = "GSTAmount";
            double retVal = 0.0;
            this.InitializeParameters(objCalculateGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }

        public double CalculateFundAmtExcGST(CalculateGstModel objCalculateFundAmtExcGstModel)
        {
            //funds amt
            //gst included
            //gst rate

            string methodIdentifier = "FundAmtExcGST";
            double retVal = 0.0;
            objCalculateFundAmtExcGstModel.GSTAmt = CalculateGSTAmount(objCalculateFundAmtExcGstModel);
            this.InitializeParameters(objCalculateFundAmtExcGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }
            return retVal;
        }

        public double CalculateFundsAmtIncGST(CalculateGstModel objCalculateFundsAmtIncGstModel)
        {
            string methodIdentifier = "FundsAmtIncGST";
            double retVal = 0.0;
            objCalculateFundsAmtIncGstModel.GSTAmt = CalculateGSTAmount(objCalculateFundsAmtIncGstModel);
            this.InitializeParameters(objCalculateFundsAmtIncGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }

        public double CalculatePayeeITC(CalculateGstModel objCalculatePayeeItcModel)
        {
            string methodIdentifier = "PayeeITC";
            double retVal = 0.0;
            objCalculatePayeeItcModel.GSTAmt = CalculateGSTAmount(objCalculatePayeeItcModel);

            this.InitializeParameters(objCalculatePayeeItcModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
            if (oPaygmodelReturn != null)
            {
                retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGstModel)oPaygmodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }
    }
}