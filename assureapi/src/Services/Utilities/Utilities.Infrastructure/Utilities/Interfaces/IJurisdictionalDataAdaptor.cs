using Utilities.Infrastructure.Common;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;

namespace Claims.BusinessAdaptor.RMUtilities.Intefaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Jurisdictional data.
	/// </summary>
	public interface IJurisdictionalDataAdaptor
	{
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.JurisdictionalData.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.JurisdictionalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
	
	}
}