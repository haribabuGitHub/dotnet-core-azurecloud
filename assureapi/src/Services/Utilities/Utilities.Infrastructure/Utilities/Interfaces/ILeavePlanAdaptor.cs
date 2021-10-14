using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using System.Xml;
using Utilities.Infrastructure.Common;

namespace Utilities.Infrastructure
{
	/// <summary>	
	///	This class is used to call the application layer component of leaveplan
	///	which implements the functionality of leave plan.
	/// </summary>
	public interface ILeavePlanAdaptor
	{
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.SupportScreens.MaintenanceMode.GetMaintenanceStatus() method.		
		/// </summary>		
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.SupportScreens.MaintenanceMode.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>		
		public bool LoadLeavePlans(ref XmlDocument objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.LeavePlan.UpdateLeaveHistory() method.		
		/// </summary>
		/// <param name="planId">Plan identifier.
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.SupportScreens.MaintenanceMode.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>		
		public bool UpdateLeaveHistory(int planId, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
		
		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.LeavePlan.UpdateLeaveRecords() method.		
		/// </summary>
		/// <param name="planId">Plan identifier.
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.SupportScreens.MaintenanceMode.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>		
		public bool UpdateLeaveRecords(int planId, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys);
	}
}