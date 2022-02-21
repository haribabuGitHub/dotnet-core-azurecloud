using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Claims.BusinessRule.DataModel;
using Claims.Models;
using Microsoft.Extensions.Configuration;

namespace Claims.Common.RuleEngineHelper
{
  public  class RuleEngineForPayG : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "PAYG";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;

        public RuleEngineForPayG(string sUserName, string sDSNName, string sConnstr, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings) 
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }


        public double CalculatePayG(PaygDataModel oPaygDataModel)
        {

            string methodIdentifier = "CalcPayG";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                base.CheckPackageImport = true;
                this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public double CalculateTSL(PaygDataModel oPaygDataModel)
        {

            string methodIdentifier = "CalcTSL";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                base.CheckPackageImport = true;
                this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
                }
                return retVal;

            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public double CalculateSFSS(PaygDataModel oPaygDataModel)
        {

            string methodIdentifier = "CalcSFSS";
            double retVal = 0.0;
            try
            {
                bool bOut = false;
                base.CheckPackageImport = true;
                this.InitializeParameters(oPaygDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPaygmodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPaygmodelReturn != null)
                {
                    retVal = Conversion.CastToType<double>(Conversion.ConvertObjToStr(((PaygDataModel)oPaygmodelReturn).BusinessRuleModelOut), out bOut);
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
