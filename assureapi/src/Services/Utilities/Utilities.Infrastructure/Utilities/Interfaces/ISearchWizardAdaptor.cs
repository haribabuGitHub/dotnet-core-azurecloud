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
	public interface ISearchWizardAdaptor
	{
        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep1() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep1(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);


        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep2n3() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep2n3(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetStep4() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetStep4(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.GetAdmTrckStep() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool GetAdmTrckStep(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
       

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.RMUtilities.SearchWizard.Save() method.		
        /// </summary>
        /// <param name="xmlInput">Input XML document
        /// </param>
        /// <param name="xmlOutput">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.SearchWizard.xml
        /// <param name="errorOutput">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>
        public bool Save(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
       


    }
}