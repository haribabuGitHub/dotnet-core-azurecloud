using Claims.Security;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.Interfaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of LssInterfaceLog.
	/// </summary>
	public interface ILssInterfaceLogAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.LssInterfaceLogAdaptor.Search() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.LssInterfaceLogAdaptor.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Search(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.LssInterfaceLogAdaptor.Resend() method.		
		/// </summary>
		/// <param name="xmlInput">Input XML document
		/// </param>
		/// <param name="xmlOutput">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.LssInterfaceLogAdaptor.xml
		/// <param name="errorOutput">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Resend(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin);

	}
}
