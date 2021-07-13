using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.Interfaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Query Designer.
	/// </summary>
	public interface IQueryDesignerAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.QueryDesigner.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="xmlOutput">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.QueryDesigner.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>	
		/// <param name="errorOutput">Collection of Errors/Messages</param>
		/// <param name="userLogin">The Userlogin Object.</param>
		/// <param name="clientId">The Client Identifier.</param>
		/// <param name="configJson">The Configuration Object.</param>
		/// <param name="ConnectionStringKeys">The Connectionstring keys Object.</param>
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		/// This method is a wrapper to Riskmaster.Application.RMUtilities.QueryDesigner.Delete() method.	
		/// </summary>
		/// <param name="xmlOutput">Output XML object.</param>
		/// <param name="errorOutput">Collection of Errors/Messages</param>
		/// <param name="userLogin">The Userlogin Object.</param>
		/// <param name="clientId">The Client Identifier.</param>
		/// <param name="configJson">The Configuration Object.</param>
		/// <param name="ConnectionStringKeys">The Connectionstring keys Object.</param>
		/// <param name="viewId">The View Identifier.</param>
		/// <returns></returns>
		public bool Delete(ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, string viewId);

	}
}