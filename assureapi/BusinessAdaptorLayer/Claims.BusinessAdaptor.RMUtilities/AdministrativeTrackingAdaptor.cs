using System;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using Claims.BusinessAdaptor.Common;
using Claims.Application.RMUtilities;
using Claims.BusinessAdaptor.RMUtilities.Intefaces;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Claims.Models;

namespace Claims.BusinessAdaptor.RMUtilities
{
	
	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Administrative Tracking.
	/// </summary>
	public class AdministrativeTrackingAdaptor :  BusinessAdaptorBase, IAdministrativeTrackingAdaptor
	{
		/// <summary>
		/// Default Constructor
		/// </summary>
		public AdministrativeTrackingAdaptor(){}

		#region Public Methods

		/// <summary>
		///		This method is a wrapper to Claims.Application.RMUtilities.AdministrativeTracking.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Claims.Application.RMUtilities.AdministrativeTracking.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			AdministrativeTracking objAdminTrackingData=null; 		
			try
			{
                objAdminTrackingData = new AdministrativeTracking(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
				objXmlOut=objAdminTrackingData.Get(objXmlIn);
				return true;
			}
			catch(RMAppException objException)
			{
				objErrOut.Add(objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception objException)
			{
				objErrOut.Add(objException, Globalization.GetString("AdministrativeTrackingAdaptor.Get.Error",base.ClientId),BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objAdminTrackingData = null;
			}
		}
		#endregion
	}
}