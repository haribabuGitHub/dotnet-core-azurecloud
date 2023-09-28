using Claims.Security;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
    /// <summary>
    /// IBrsModifierValueAdaptor.
    /// </summary>
    public interface IBrsModifierValueAdaptor
    {

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.BRSModifierValue.Save() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document.</param>
        /// <param name="p_objXmlOut">XML containing the result The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.BRSModifierValue.xml.</param>
        /// <param name="p_objErrOut">Collection of Errors/Messages.</param>		
        /// <returns>True/False for success or failure of the function.</returns>
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.BRSModifierValue.Delete() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document.</param>
        /// <param name="p_objXmlOut">XML containing the results The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.BRSModifierValue.xml. </param>
        /// <param name="p_objErrOut">Collection of Errors/Messages.
        /// <param name="objUserLogin">objUserLogin.</param>
        /// <returns>True/False for success or failure of the function.</returns>
        public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin objUserLogin);

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.BRSModifierValue.Get() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document.</param>
        /// <param name="p_objXmlOut">XML containing the results The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.BRSModifierValue.xml.</param>
        /// <param name="p_objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut);


	}
}
