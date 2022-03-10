namespace Claims.Common.RuleEngineHelper
{
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Linq;

    /// <summary>
    /// Rule Engine For Amount Item Account
    /// </summary>
    public class RuleEngineForAmountItemAccount : RuleEngineHelper
    {
        /// <summary>
        /// The rule engine type identifier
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
        private readonly string m_functionalityName = "AIA";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForAmounttItemAccount"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForAmountItemAccount(string userName, string dsnName, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        /// <summary>
        /// Fetches the Account Number.
        /// </summary>
        /// <param name="objAccountNumber">The object account number.</param>
        /// <returns></returns>
        public string ExecuteAIA(AmountItemAccountDataModel objAccountNumber)
        {
            string methodIdentifier = "ExecAIA";

            RuleEngineObject objRuleengine = new RuleEngineObject
            {
                ParameterObject = objAccountNumber,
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
            
            return (string)(((AmountItemAccountDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
        }
    }
}