using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.Interfaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Auto Diary.
	/// </summary>
	public interface IAutoDiaryAdaptor
	{
		/// <summary>
		///	This method is a wrapper to Utilities.Infrastructure.UtilitiesAdaptor.AutoDiary.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Utilities.Infrastructure.UtilitiesAdaptor.AutoDiary.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiary.Delete() method.		
		/// </summary>
		/// <param name="xmlInput">Input XML document
		/// </param>
		/// <param name="xmlOutput">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiary.xml
		/// <param name="errorOutput">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Delete(ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys, int AutoDiaryId);

	}
}