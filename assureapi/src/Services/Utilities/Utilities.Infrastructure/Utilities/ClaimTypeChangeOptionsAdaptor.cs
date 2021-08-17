namespace Utilities.Infrastructure
{
	using System;
	using System.Xml;
	using Utilities.Infrastructure.Common;
	using Utilities.Infrastructure.UtilitiesAdaptor;
	using Claims.Common;
	using Claims.ExceptionTypes;
	using Claims.Security;
	using Microsoft.Extensions.Configuration;
	using Claims.Models;


	/// <summary>	
	///	This class is used to call the application layer component for RM Utilities
	///	which implements the functionality of Claim Type Change Options List.
	/// </summary>
	public class ClaimTypeChangeOptionsAdaptor : BusinessAdaptorBase, IClaimTypeChangeOptionsAdaptor
	{
		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public ClaimTypeChangeOptionsAdaptor() { }

		#endregion

		#region Public Methods

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.ClaimTypeChangeOptions.Get() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.ClaimTypeChangeOptions.xml
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			try
			{
				ClaimTypeChangeOptions objClmTyp = new ClaimTypeChangeOptions(userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, userLogin, configJson, ConnectionStringKeys);
				p_objXmlOut = objClmTyp.Get(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("ClaimTypeChangeOptionsAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}
		#endregion
	}
}