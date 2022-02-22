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
    public class RuleEngineForFWT : RuleEngineHelper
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
        private string m_functionalityName = "FWT";

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleEngineForFWT"/> class.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="dsnName">Name of the DSN.</param>
        /// <param name="connStr">The connection string.</param>
        /// <param name="clientId">The client identifier.</param>
        public RuleEngineForFWT(string userName, string dsnName, string connStr, int clientId, IConfiguration configuration, ConnectionStrings connectionStrings) : base(userName, dsnName, clientId, configuration, connectionStrings)
        {
            m_ClientId = clientId;
            m_sConnStr = connStr;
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

            try
            {
                RuleEngineObject objRuleengine = new RuleEngineObject();
                objRuleengine.ParameterObject = objFederalTax;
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

                return (string)(((FederalTaxDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Calculates the state tax.
        /// </summary>
        /// <param name="objStateTax">The object state tax.</param>
        /// <returns></returns>
        public string ExecuteState(FederalTaxDataModel objStateTax)
        {
            string methodIdentifier = "ExecState";

            try
            {
                RuleEngineObject objRuleengine = new RuleEngineObject();
                objRuleengine.ParameterObject = objStateTax;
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

                return (string)(((FederalTaxDataModel)this.PostRequestToRuleEngine(objRuleengine)).BusinessRuleModelOut);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
