namespace Claims.Common.RuleEngineHelper
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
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
        private int iRuleEngineType = default(int);
        /// <summary>
        /// The i rule engine identifier
        /// </summary>
        private int iRuleEngineId = default(int);
        /// <summary>
        /// The i functionality identifier
        /// </summary>
        private int iFunctionalityId = default(int);
        /// <summary>
        /// The m client identifier
        /// </summary>
        private int m_ClientId = default(int);
        /// <summary>
        /// The m s connection string
        /// </summary>
        private string m_sConnStr = string.Empty;
        /// <summary>
        /// The m functionality name
        /// </summary>
        private string m_functionalityName = "POLICYVALIDATE";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForPD"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPolicyValidation(string userName, string dsnName, string connStr, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings) 
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            m_ClientId = clientId;
            m_sConnStr = connStr;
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
            bool retVal = default(bool);
            try
            {
                bool bOut = false;
                this.InitializeParameters(objPolicyValidationModel, iRuleEngineId, methodIdentifier, m_functionalityName);
                object oPolicymodelReturn = this.PostRequestToRuleEngine(this.objRuleEngine);
                if (oPolicymodelReturn != null)
                {
                    retVal = Conversion.CastToType<bool>(Conversion.ConvertObjToStr(((PolicyValidationModel)oPolicymodelReturn).BusinessRuleModelOut), out bOut);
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

