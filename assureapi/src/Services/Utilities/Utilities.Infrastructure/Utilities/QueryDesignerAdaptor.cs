namespace Utilities.Infrastructure
{
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using NetCore.AutoRegisterDi;
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Utilities.Infrastructure.UtilitiesAdaptor;

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Query Designer Form.
    /// </summary>
    [RegisterAsTransient]
    public class QueryDesignerAdaptor : BusinessAdaptorBase, IQueryDesignerAdaptor
	{
		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public QueryDesignerAdaptor(){}

		#endregion

		#region Public Methods

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.QueryDesigner.Get() method.		
		/// </summary>
		/// <param name="xmlInput">Input XML document
		/// </param>
		/// <param name="xmlOutput">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.QueryDesigner.xml
		/// <param name="errorOutput">C, ollection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Get(XmlDocument xmlInput, ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput,  UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
		{
			QueryDesigner queryObject; 			
			try
			{//dvatsa
				queryObject = new QueryDesigner(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
				xmlOutput = queryObject.Get(xmlInput);
				return true;
			}
			catch(RMAppException exceptionObject)
			{
				errorOutput.Add(exceptionObject,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception exceptionObject)
			{
				errorOutput.Add(exceptionObject, Globalization.GetString("QueryDesignerAdaptor.Get.Error",clientId),
					BusinessAdaptorErrorType.Error);
				return false;
			}
			
		}

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.QueryDesigner.Delete() method.		
		/// </summary>
		/// <param name="xmlInput">Input XML document
		/// </param>
		/// <param name="xmlOutput">XML containing the results
		///		The structure of the output XML document would be as in  in Riskmaster.Application.RMUtilities.QueryDesigner.xml
		/// <param name="errorOutput">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool Delete(ref XmlDocument xmlOutput, ref BusinessAdaptorErrors errorOutput, UserLogin userLogin, int clientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys,  string viewId)
		{
			QueryDesigner queryObject; 	
			try
			{
              
				queryObject = new QueryDesigner(userLogin.objRiskmasterDatabase.ConnectionString, clientId, configJson, ConnectionStringKeys);
				queryObject.Delete(viewId);
				return true;
			}
			catch(RMAppException exceptionObject)
			{
				errorOutput.Add(exceptionObject,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception exceptionObject)
			{
				errorOutput.Add(exceptionObject, Globalization.GetString("QueryDesignerAdaptor.Delete.Error",clientId),
					BusinessAdaptorErrorType.Error);
				return false;
			}
			
		}
		#endregion
	}
}