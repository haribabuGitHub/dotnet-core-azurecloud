namespace Claims.BusinessAdaptor
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using System.Xml;
    using Utilities.Application.Models;
    using Utilities.Infrastructure;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>	
    ///	This class is used to call the application layer component for AssignLayouts class
    /// </summary>
    public class OshaAvailableReportAdaptor : BusinessAdaptorBase,IOshaAvailableReportAdaptor
    {
        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.OshaReport.GetReportDetails() method.		
        /// </summary>
        /// <param name="objXmlIn">Input XML document
        /// </param>
        /// <param name="oshaAvailableReportList"> Output list of Osha Available Report </param>	
        /// <param name="objErrOut">Collection of Errors/Messages</param>	
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="clientId">Client ID</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool GetOshaAvailableReports(XmlDocument objXmlIn, ref OshaAvailableReportList oshaAvailableReportList, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            OshaAvailableReports objOshaAvailableReports = new OshaAvailableReports(userLogin, clientId, ConnectionStringKeys);
            objOshaAvailableReports.GetReportDetails(objXmlIn, ref oshaAvailableReportList);
            return true;
        }

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.OshaReport.GetXMLByReportID() method.		
        /// </summary>
        /// <param name="p_objXmlIn">Input XML document
        /// </param>
        /// <param name="downloadReportXml">Output Download Report Xml</param>		
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <param name="userLogin">User Login Details</param>	
        /// <param name="clientId">Client ID</param>	
        /// <param name="configJson">Configuration Json</param>	        
        /// <param name="ConnectionStringKeys">Connection String Keys</param>	
        /// <returns>True/False for success or failure of the function</returns>   
        public bool GetXMLByReportID(XmlDocument objXmlIn, ref DownloadReport downloadReportXml, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            OshaAvailableReports objOshaAvailableReports = new OshaAvailableReports(userLogin, clientId, ConnectionStringKeys);
            objOshaAvailableReports.GetXMLByReportID(objXmlIn, ref downloadReportXml);
            return true;

        }
    }
}
