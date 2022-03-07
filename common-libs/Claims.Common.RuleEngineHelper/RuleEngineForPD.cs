namespace Claims.Common.RuleEngineHelper
{
    using System;
    using System.Linq;
    using Claims.BusinessRule.DataModel;
    using Claims.Models;
    using Microsoft.Extensions.Configuration;
    
    /// <summary>
    /// Rule Engine for Proceed Detail
    /// </summary>
    /// <seealso cref="Riskmaster.Common.RuleEngineHelper.RuleEngineHelper" />
    public class RuleEngineForPD : RuleEngineHelper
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
        /// The m client identifier
        /// </summary>
        private readonly int m_ClientId;

        /// <summary>
        /// The m functionality name
        /// </summary>
        private readonly string m_functionalityName = "PD";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForPD"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPD(string userName, string dsnName, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            m_ClientId = clientId;
            LstBusinessRuleMethodModelMap = GetBusinessRuleMethodModelMap(m_functionalityName);
            this.RuleEngineforFunctionality(m_functionalityName, ref iRuleEngineType, ref iRuleEngineId, ref iFunctionalityId);
        }

        /// <summary>
        /// Calculates the proceed detail.
        /// </summary>
        /// <param name="objProceedDetail">The object proceed detail.</param>
        /// <returns></returns>
        public double CalculateProceedDetail(ProceedDetailDataModel objProceedDetail)
        {
            string methodIdentifier = "CalcPD";
            RuleEngineObject objRuleengine = new RuleEngineObject
            {
                ParameterObject = objProceedDetail,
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

            return Conversion.ConvertObjToDouble((((ProceedDetailDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut), this.m_ClientId);
        }
    }
}
