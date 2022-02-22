using Claims.BusinessRule.DataModel;
using Claims.CoreLib;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;

namespace Claims.Common.RuleEngineHelper
{
    public class RuleEngineForGST : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "Gst";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;

        public RuleEngineForGST(string sUserName, string sDSNName, string sConnstr, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }

        public double CalculateInsurerITC(CalculateGSTModel objCalculateInsurerItcModel)
        {
            //gst included flag
            //funds amt
            //gst rate
            //itc payor


            string methodIdentifier = "InsurerITC";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                //CalculateGSTModel objCalculateGstModel = new CalculateGSTModel()
                //{
                //    FundsAmt = objCalculateInsurerItcModel.FundsAmt,
                //    GSTRate = objCalculateInsurerItcModel.GSTRate,
                //    GSTIncluded = objCalculateInsurerItcModel.GSTIncluded
                //};

                objCalculateInsurerItcModel.GSTAmt = CalculateGSTAmount(objCalculateInsurerItcModel);

                this.InitializeParameters(objCalculateInsurerItcModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double CalculateDecreasingAdj(CalculateGSTModel objCalculateDecreasingAdjModel)
        {
            //gst included
            //funds amt
            //gst rate
            //excess insurance
            //itc payee

            string methodIdentifier = "DecreasingAdj";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                this.InitializeParameters(objCalculateDecreasingAdjModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double CalculateGSTAmount(CalculateGSTModel objCalculateGstModel)
        {
            string methodIdentifier = "GSTAmount";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                this.InitializeParameters(objCalculateGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double CalculateFundAmtExcGST(CalculateGSTModel objCalculateFundAmtExcGstModel)
        {
            //funds amt
            //gst included
            //gst rate

            string methodIdentifier = "FundAmtExcGST";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                objCalculateFundAmtExcGstModel.GSTAmt = CalculateGSTAmount(objCalculateFundAmtExcGstModel);
                this.InitializeParameters(objCalculateFundAmtExcGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double CalculateFundsAmtIncGST(CalculateGSTModel objCalculateFundsAmtIncGstModel)
        {
            //fundamt
            //gst included flag
            //gst rate

            string methodIdentifier = "FundsAmtIncGST";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                objCalculateFundsAmtIncGstModel.GSTAmt = CalculateGSTAmount(objCalculateFundsAmtIncGstModel);
                this.InitializeParameters(objCalculateFundsAmtIncGstModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public double CalculatePayeeITC(CalculateGSTModel objCalculatePayeeItcModel)
        {

            // gst included
            //funds amt
            //gst rate
            //itc payee
            string methodIdentifier = "PayeeITC";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                objCalculatePayeeItcModel.GSTAmt = CalculateGSTAmount(objCalculatePayeeItcModel);

                this.InitializeParameters(objCalculatePayeeItcModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((CalculateGSTModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

    }
}