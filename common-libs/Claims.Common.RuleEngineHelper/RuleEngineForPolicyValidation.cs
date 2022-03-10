namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Rule Engine for Proceed Detail
    /// </summary>
    /// <seealso cref="Riskmaster.Common.RuleEngineHelper.RuleEngineHelper" />
    public class RuleEngineForPolicyValidation : RuleEngineHelper
    {
        /// <summary>
        /// The i rule engine type
        /// </summary>
        private readonly int iRuleEngineType = default;

        /// <summary>
        /// The i rule engine identifier
        /// </summary>
        private readonly int iRuleEngineId = default;

        /// <summary>
        /// The i functionality identifier
        /// </summary>
        private readonly int iFunctionalityId = default;

        /// <summary>
        /// The m functionality name
        /// </summary>
        private readonly string m_functionalityName = "POLICYVALIDATE";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForPD"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPolicyValidation(string userName, string dsnName, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        /// <summary>
        /// Validates the Policy before downloading it.
        /// </summary>
        /// <param name="objPolicyValidationModel">The object policy validation</param>
        /// <returns></returns>
        public bool PolicyValidation(PolicyValidationModel objPolicyValidationModel)
        {
            string methodIdentifier = "PolicyValidate";
            bool retVal = default;
            this.InitializeParameters(objPolicyValidationModel, iRuleEngineId, methodIdentifier, m_functionalityName);
            object oPolicymodelReturn = this.PostRequestToRuleEngine(this.ObjRuleEngine);
            if (oPolicymodelReturn != null)
            {
                retVal = Conversion.CastToType<bool>(Conversion.ConvertObjToStr(((PolicyValidationModel)oPolicymodelReturn).BusinessRuleModelOut), out _);
            }

            return retVal;
        }
    }
}