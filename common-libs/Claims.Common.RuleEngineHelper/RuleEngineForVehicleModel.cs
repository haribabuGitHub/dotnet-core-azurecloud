using Claims.BusinessRule.DataModel;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;

namespace Claims.Common.RuleEngineHelper
{
   public class RuleEngineForVehicleModel : RuleEngineHelper
    {
        private int m_ClientId = 0;
        private string m_sConnStr = string.Empty;
        private string m_functionalityName = "VEHICLEUNIT";
        private int iRuleEngineType = 0;
        private int iRuleEngineId = 0;
        private int iFunctionalityId = 0;

        public RuleEngineForVehicleModel(string sUserName, string sDSNName, string sConnstr, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            m_ClientId = iClientId;
            m_sConnStr = sConnstr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);

        }
        
        public string GetVehicleModel(VehicleUnitDataModel objVehicleUnitModelDataModel)
        {
            string methodIdentifier = "VehicleModelText";
            string retVal = "";
            try
            {
                this.InitializeParameters(objVehicleUnitModelDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oVehicleModelDataModel = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oVehicleModelDataModel != null)
                {
                    retVal = Conversion.ConvertObjToStr(((VehicleUnitDataModel)oVehicleModelDataModel).BusinessRuleModelOut);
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
