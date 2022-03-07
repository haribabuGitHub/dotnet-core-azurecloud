namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Linq;

    /// <summary>
    /// Rule Engine For Federal Withholding Tax
    /// </summary>
    public class RuleEngineForFwt : RuleEngineHelper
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
        private readonly string m_functionalityName = "FWT";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForFwt"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForFwt(string userName, string dsnName, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings) : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        /// <summary>
        /// Calculates the federal tax.
        /// </summary>
        /// <param name="objFederalTax">The object federal tax.</param>
        /// <returns></returns>
        public string ExecuteFed(FederalTaxDataModel objFederalTax)
        {
            string methodIdentifier = "ExecFed";
            RuleEngineObject objRuleengine = new RuleEngineObject
            {
                ParameterObject = objFederalTax,
                RuleEngineId = iRuleEngineId,
                FunctionName = methodIdentifier,
                FunctionalityName = m_functionalityName,
            };

            if (LstBusinessRuleMethodModelMap == null)
            {
                LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            }

            var objBusinessRuleMethodModelMap = LstBusinessRuleMethodModelMap.FirstOrDefault(x => String.Equals(x.MethodIdentifier.ToUpper(), methodIdentifier.ToUpper(), StringComparison.InvariantCultureIgnoreCase));

            if (objBusinessRuleMethodModelMap != null)
            {
                objRuleengine.BusinessRuleMethodModelMapObject = new BusinessRuleMethodModelMap()
                {
                    FunctionalityId = objBusinessRuleMethodModelMap.FunctionalityId,
                    MethodClassName = objBusinessRuleMethodModelMap.MethodClassName,
                    MethodName = objBusinessRuleMethodModelMap.MethodName,
                    ModelClassName = objBusinessRuleMethodModelMap.ModelClassName
                };
            }

            return (string)(((FederalTaxDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
        }

        /// <summary>
        /// Calculates the state tax.
        /// </summary>
        /// <param name="objStateTax">The object state tax.</param>
        /// <returns></returns>
        public string ExecuteState(FederalTaxDataModel objStateTax)
        {
            string methodIdentifier = "ExecState";

            RuleEngineObject objRuleengine = new RuleEngineObject
            {
                ParameterObject = objStateTax,
                RuleEngineId = iRuleEngineId,
                FunctionName = methodIdentifier,
                FunctionalityName = m_functionalityName,
            };

            if (LstBusinessRuleMethodModelMap == null)
            {
                LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            }

            var objBusinessRuleMethodModelMap = LstBusinessRuleMethodModelMap.FirstOrDefault(x => String.Equals(x.MethodIdentifier.ToUpper(), methodIdentifier.ToUpper(), StringComparison.InvariantCultureIgnoreCase));

            if (objBusinessRuleMethodModelMap != null)
            {
                objRuleengine.BusinessRuleMethodModelMapObject = new BusinessRuleMethodModelMap()
                {
                    FunctionalityId = objBusinessRuleMethodModelMap.FunctionalityId,
                    MethodClassName = objBusinessRuleMethodModelMap.MethodClassName,
                    MethodName = objBusinessRuleMethodModelMap.MethodName,
                    ModelClassName = objBusinessRuleMethodModelMap.ModelClassName
                };
            }

            return (string)(((FederalTaxDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
        }
    }
}