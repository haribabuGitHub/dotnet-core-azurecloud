namespace Utilities.Infrastructure
{
    using System;
    using System.Xml;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.UtilitiesAdaptor;
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Utilities.Infrastructure.Interfaces;
    using Claims.Security;
    using System.Collections.Generic;
    using Utilities.Application.Models;

    /// <summary>	
    ///	This class is used to call the application layer component for RM Utilities
    ///	which implements the functionality of Techician.
    /// </summary>
    public class RmUtilAdaptor : BusinessAdaptorBase, IRebuildGlossaryValues, IRebuildOrghLookupValues
	{
		#region Constructor
		/// <summary>
		/// Default Constructor
		/// </summary>
		public RmUtilAdaptor(){}

		#endregion

		#region Public Methods

		/// <summary>
		///		This method is a wrapper to Riskmaster.Application.RMUtilities.RMUTIL.FixSoundexValues() method.		
		/// </summary>
		/// <param name="p_objXmlIn">Input XML document
		/// </param>
		/// <param name="p_objXmlOut">There is no xml to be returned.
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>		
		/// <returns>True/False for success or failure of the function</returns>
		public bool FixSoundexValues(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, 
			ref BusinessAdaptorErrors p_objErrOut)
		{
			try
			{
                RMUTIL.FixSoundexValues(connectionString, base.ClientId);  
				return true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("RMUTILAdaptor.FixSoundexValues.Error", base.ClientId), BusinessAdaptorErrorType.Error); 
				return false;
			}
		}

		/// <summary>
		///	This method is a wrapper to Riskmaster.Application.RMUtilities.RMUTIL.RebuildOrgHierarchy() method.		
		/// </summary>		
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>
		/// <param name="userLogin">User Login.</param>
		/// <returns>True/False for success or failure of the function</returns>
		public bool RebuildOrgHierarchy(ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
                RMUTIL.RebuildOrgHierarchy(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId);  
				return true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("RMUTILAdaptor.RebuildOrgHierarchy.Error", base.ClientId), BusinessAdaptorErrorType.Error); 
				return false;
			}
		}

		/// <summary>
		/// This method is a wrapper to Riskmaster.Application.RMUtilities.RMUTIL.RebuildGlossValues() method.		
		/// </summary>		
		/// <param name="p_objErrOut">Collection of Errors/Messages</param>	
		/// <param name="userLogin">User Login.</param>
		/// <returns>True/False for success or failure of the function</returns>
		public RebuildGlossaryValues RebuildGrossValues(ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			RebuildGlossaryValues rebuild = new RebuildGlossaryValues();
			rebuild.CorrectedTables = new List<string>();
			try
			{
               RMUTIL.RebuildGlossValues(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, rebuild.CorrectedTables);
			   rebuild.RebuildGlossaryValuesFlag = true;
			}
			catch(RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("RMUTILAdaptor.RebuildGlossValues.Error", base.ClientId), BusinessAdaptorErrorType.Error);
			}
			return rebuild;
		}
		#endregion
	}
}