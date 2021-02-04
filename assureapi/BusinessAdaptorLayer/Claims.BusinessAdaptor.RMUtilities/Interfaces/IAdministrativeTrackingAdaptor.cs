using Claims.BusinessAdaptor.Common;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;

namespace Claims.BusinessAdaptor.RMUtilities.Intefaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Administrative Tracking.
	/// </summary>
	public interface IAdministrativeTrackingAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Claims.Application.RMUtilities.AdministrativeTracking.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.AdministrativeTracking.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
	}
}