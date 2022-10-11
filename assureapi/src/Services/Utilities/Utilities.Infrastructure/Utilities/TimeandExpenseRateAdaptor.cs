namespace Utilities.Infrastructure
{
	using System;
	using System.Xml;
	using Utilities.Infrastructure.Common;
	using Claims.Common;
	using Claims.ExceptionTypes;
	using Utilities.Infrastructure.Application.Utilties;
	using Claims.Security;
	using Utilities.Infrastructure.Interfaces;


	/// <summary>	
	///	This class is used to call the application layer component for FLMaxRate class  
	/// </summary>
	public class TimeandExpenseRateAdaptor : BusinessAdaptorBase, ITimeandExpenseRate
	{
		#region Constructor
		public TimeandExpenseRateAdaptor() { }
		#endregion

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named TimeandExpenseRate.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool GetTimeandExpenseXmlData(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				p_objXmlOut = objtimeexpense.GetTimeandExpenseXmlData(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		///	See Xml file named TimeandExpenseRate.xml in Xml folder
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool GetRateDetailsXml(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				p_objXmlOut = objtimeexpense.GetRateXml(p_objXmlIn, base.userLogin);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml</param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool SaveTimeandExpenseXml(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				objtimeexpense.SaveTimeandExpenseXml(p_objXmlIn, base.userLogin);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml</param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool SaveRatedetailXml(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				objtimeexpense.SaveRatedetailXml(p_objXmlIn, base.userLogin);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml</param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteTimeandExpense(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				objtimeexpense.DeleteTimeandExpense(p_objXmlIn, base.userLogin);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml</param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteRate(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			try
			{
				TimeandExpenseRate objtimeexpense = new TimeandExpenseRate(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.ClientId, userLogin, userLogin.Configuration, userLogin.ConnectionStrings);
				objtimeexpense.DeleteRate(p_objXmlIn, base.userLogin);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("TimeandExpenseRateAdapror.Get.Error", base.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}
	}
}