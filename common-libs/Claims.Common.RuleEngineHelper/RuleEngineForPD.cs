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
    public class RuleEngineForPD : RuleEngineHelper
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
        private string m_functionalityName = "PD";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForPD"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForPD(string userName, string dsnName, string connStr, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings) 
            : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            m_ClientId = clientId;
            m_sConnStr = connStr;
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

            try
            {
                RuleEngineObject objRuleengine = new RuleEngineObject();
                objRuleengine.ParameterObject = objProceedDetail;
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

                return Conversion.ConvertObjToDouble((((ProceedDetailDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut), this.m_ClientId);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
