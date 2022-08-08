using Claims.Security;
using System.Xml;
using Utilities.Application.Models;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.PolicySystemSetup
{
    /// <summary>
    /// ISetUpPolicySystemAdaptor
    /// </summary>
    public interface ISetUpPolicySystemAdaptor
    {
        /// <param name="policySystemId">policySystemId</param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>	
        /// <param name="objUserLogin">User Login Details</param>	
        /// <param name="pageSize">pageSize/Messages</param>  	
        /// <param name="pageNumber">pageNumber/Messages</param>  	
        /// <param name="lookupSearchFilter">lookup Search Filter</param>  	
        /// <returns>True/False for success or failure of the function</returns>   
        public PolicySystemList GetPolicySystemList(int policySystemId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin, int pageSize, int pageNumber, string lookupSearchFilter);

        /// <summary>
        /// RefreshPolicySystems
        /// </summary>
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="objUserLogin">userLogin.</param>
        /// <returns>bool.</returns>
        public bool RefreshPolicySystems(ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        /// Delete Policy System Setup
        /// </summary>
        /// <param name="policySysId">policySysId.</param>    
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="objUserLogin">userLogin.</param>
        /// <returns>bool.</returns>
        public bool Delete(int policySysId, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        /// Save Policy System Setup
        /// </summary>
        /// <param name="policySystemId">policySysId.</param>  
        /// <param name="p_objInputXMLDoc">p_objInputXMLDoc.</param>    
        /// <param name="p_objErrOut">p_objErrOut.</param>
        /// <param name="objUserLogin">userLogin.</param>
        /// <returns>bool.</returns>
        public bool Save( ref int policySystemId,  XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool ScheduleTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool DeleteTask(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool UpdatePassword(XmlDocument p_objInputXMLDoc, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool ValidatePolicyDSN(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool GetDsnDetailById(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        public bool GetVersionInfo(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);
    }
}
