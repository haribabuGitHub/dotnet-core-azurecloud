namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Claims.BusinessAdaptor.RMUtilities.Intefaces;


    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Jurisdictional data.
    /// </summary>
    public class JurisdictionalDataAdaptor:BusinessAdaptorBase , IJurisdictionalDataAdaptor
	{
		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public JurisdictionalDataAdaptor(){}

		#endregion

		#region Public Methods

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.JurisdictionalData.Get() method.		
		/// </summary>
		/// <param name="objXmlIn">Input XML document
		/// </param>
		/// <param name="objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.JurisdictionalData.xml
		/// <param name="objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument objXmlIn, ref XmlDocument objXmlOut, ref BusinessAdaptorErrors objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			JurisdictionalData objJurisdictionalData=null; 			
			try
			{
                objJurisdictionalData = new JurisdictionalData(userLogin.objRiskmasterDatabase.ConnectionString, clientId, userLogin, configJson, ConnectionStringKeys);
				objXmlOut=objJurisdictionalData.Get(objXmlIn);
				return true;
			}
			catch(RMAppException objException)
			{
				objErrOut.Add(objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception objException)
			{
                objErrOut.Add(objException, Globalization.GetString("JurisdictionalDataAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
			finally
			{
				objJurisdictionalData = null;
			}
		}
		#endregion
	}
}