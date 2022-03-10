namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    public class RuleEngineForVehicleModel : RuleEngineHelper
    {
        private readonly string m_functionalityName = "VEHICLEUNIT";
        private readonly int iRuleEngineType = 0;
        private readonly int iRuleEngineId = 0;
        private readonly int iFunctionalityId = 0;

        public RuleEngineForVehicleModel(string sUserName, string sDSNName, int iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(sUserName, sDSNName, iClientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public string GetVehicleModel(VehicleUnitDataModel objVehicleUnitModelDataModel)
        {
            string methodIdentifier = "VehicleModelText";
            string retVal = "";
            this.InitializeParameters(objVehicleUnitModelDataModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oVehicleModelDataModel = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oVehicleModelDataModel != null)
            {
                retVal = Conversion.ConvertObjToStr(((VehicleUnitDataModel)oVehicleModelDataModel).BusinessRuleModelOut);
            }

            return retVal;
        }
    }
}