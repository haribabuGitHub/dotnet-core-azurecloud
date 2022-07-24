namespace Utilities.Infrastructure
{
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    public interface IPolicyConfiguration
    {
        /// <summary>
        /// Get the Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>

        public PolicyConfigurationModel GetPolicyConfig(UserLogin userLogin,  ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        /// Save the Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>

        public bool SavePolicyConfig(PolicyConfigurationModel policyConfigurationModel, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);
    }
}
