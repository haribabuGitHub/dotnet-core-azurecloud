using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
	/// <summary>	
	///	This class is used to call the application layer component of remove report access rights
	///	which implements the functionality of report access rights.
	/// </summary>
	public interface IRemoveReportAccessRightsAdaptor
	{
        /// <summary>
        ///		This method is a wrapper to Get() method.		
        /// </summary>		
        /// <param name="objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in GrantReportAccess.cs
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>		
        public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);

        /// <summary>
        ///		This method is a wrapper to Riskmaster.Application.LeavePlan.UpdateLeaveHistory() method.		
        /// </summary>
        /// <param name="p_objXmlIn">p_objXmlIn.
        /// </param>
        /// <param name="objXmlOut">XML containing the results
        ///		The structure of the output XML document would be as in  in Riskmaster.Application.SupportScreens.MaintenanceMode.xml
        /// <param name="objErrOut">Collection of Errors/Messages</param>		
        /// <returns>True/False for success or failure of the function</returns>		
        public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
    }
}