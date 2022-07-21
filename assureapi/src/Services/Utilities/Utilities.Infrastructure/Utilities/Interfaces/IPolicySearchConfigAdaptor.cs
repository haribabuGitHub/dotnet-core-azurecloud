namespace Utilities.Infrastructure
{
    using Claims.Security;
    using System.Xml;
    using Utilities.Infrastructure.Common;

    /// <summary>	
    ///	This class is used to call the application layer component of OSHA Reports
    ///	which implements the functionality of OSHA Reports related operations.
    /// </summary>
    public interface IPolicySearchConfigAdaptor
    {
        /// <summary>
        /// Get the Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// <param name="p_objXmlOut">Result as Output xml
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>

        public bool GetSavedPolicySrchConfig(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

        /// <summary>
        /// Save the Policy Search Configuration settings
        /// </summary>
        /// <param name="p_objXmlIn">Input parameters as xml</param>
        /// </param>
        /// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
        /// <returns>Success -True or Failure -false in execution of the function</returns>

        public bool SavePolicySrchConfig(XmlDocument p_objXmlIn, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

    }
}