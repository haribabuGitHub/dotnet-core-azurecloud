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
    public class RuleEngineForPMI : RuleEngineHelper
    {
        /// <summary>
        /// The rule engine type
        /// </summary>
        private int iRuleEngineType = default(int);
        /// <summary>
        /// The rule engine identifier
        /// </summary>
        private int iRuleEngineId = default(int);
        /// <summary>
        /// The functionality identifier
        /// </summary>
        private int iFunctionalityId = default(int);
        /// <summary>
        /// The client identifier
        /// </summary>
        private int m_ClientId = default(int);
        /// <summary>
        /// The connection string
        /// </summary>
        private string m_sConnStr = string.Empty;
        /// <summary>
        /// The functionality name
        /// </summary>
        private string m_functionalityName = "PMI";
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
        /// Initializes a new instance of the <see cref="RuleEngineForPMI"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPMI(string userName, string dsnName, string connStr, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            m_ClientId = clientId;
            m_sConnStr = connStr;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        public string CalculatePMI(PostMortemInterestDataModel objPostMortemInterestDataModel)
        {
            string methodIdentifier = "CalcPMI";

            try
            {
                RuleEngineObject objRuleengine = new RuleEngineObject();
                objRuleengine.ParameterObject = objPostMortemInterestDataModel;
                objRuleengine.RuleEngineId = iRuleEngineId;
                objRuleengine.FunctionName = methodIdentifier;
                objRuleengine.FunctionalityName = m_functionalityName;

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
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
