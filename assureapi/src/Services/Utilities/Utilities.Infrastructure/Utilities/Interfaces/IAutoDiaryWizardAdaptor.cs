using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure.Interfaces
{
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Administrative Tracking.
	/// </summary>
	public interface IAutoDiaryWizardAdaptor
	{
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.Get() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.Save() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.LoadInfoDef() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool LoadInfoDef(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.GetAutoDiaryWorkActivities() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.WPAAutoDiarySetup.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool GetAutoDiaryWorkActivities(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
	}
}