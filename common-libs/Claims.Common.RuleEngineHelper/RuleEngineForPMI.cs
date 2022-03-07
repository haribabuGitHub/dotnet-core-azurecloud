namespace Claims.Common.RuleEngineHelper
{
    using System;
    using System.Linq;
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Rule Engine for Post Mortem Interest
    /// </summary>
    /// <seealso cref="Riskmaster.Common.RuleEngineHelper.RuleEngineHelper" />
    public class RuleEngineForPmi : RuleEngineHelper
    {
        /// <summary>
        /// The rule engine type
        /// </summary>
        private readonly int iRuleEngineType = default;

        /// <summary>
        /// The rule engine identifier
        /// </summary>
        private readonly int iRuleEngineId = default;

        /// <summary>
        /// The functionality identifier
        /// </summary>
        private readonly int iFunctionalityId = default;

        /// <summary>
        /// The functionality name
        /// </summary>
        private readonly string m_functionalityName = "PMI";

        /// <summary>
        /// The rule engine type for PMI
        /// </summary>
        public int RuleEngineTypeForPMI
        {
            get
            {
                return iRuleEngineType;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForPmi"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPmi(string userName, string dsnName, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public string CalculatePMI(PostMortemInterestDataModel objPostMortemInterestDataModel)
        {
            string methodIdentifier = "CalcPMI";
            RuleEngineObject objRuleengine = new RuleEngineObject
            {
                ParameterObject = objPostMortemInterestDataModel,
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

            return (string)(((PostMortemInterestDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
        }
    }
}