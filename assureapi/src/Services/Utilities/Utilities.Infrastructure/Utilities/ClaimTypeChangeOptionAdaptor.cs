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
	///	This class is used to call the application layer component for ClaimTypeChangeOption class  
	/// </summary>
	public class ClaimTypeChangeOptionAdaptor : BusinessAdaptorBase, IClaimTypeChangeOptionAdaptor
	{
		public ClaimTypeChangeOptionAdaptor()
		{
		}
		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	<ClaimTypeChangeOption><RowId></RowId></ClaimTypeChangeOption>
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Get(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut)
		{
			try
			{
				ClaimTypeChangeOption objOption = new ClaimTypeChangeOption(connectionString, base.ClientId, configKeys, connectionStringKeys);
				p_objXmlOut = objOption.Get(p_objXmlIn);
				return true;

			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("ClaimTypeChangeOptionAdaptor.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}
		/// <summary>
		/// Deletes the Claim type options information
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named ClaimTypeChangeOption.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Delete(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			try
			{
				ClaimTypeChangeOption objOption = new ClaimTypeChangeOption(userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, configJson, ConnectionStringKeys);
				objOption.Delete(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("ClaimTypeChangeOptionAdaptor.Delete.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// Saves the claim type information
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		///	See Xml file named ClaimTypeChangeOption.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Save(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			try
			{
				ClaimTypeChangeOption objOption = new ClaimTypeChangeOption(userLogin.objRiskmasterDatabase.ConnectionString, base.ClientId, configJson, ConnectionStringKeys);
				objOption.Save(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("ClaimTypeChangeOptionAdaptor.Save.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}
	}
}