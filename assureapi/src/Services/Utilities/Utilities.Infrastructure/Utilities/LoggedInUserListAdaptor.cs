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
    
    /// <summary>	
    ///	This class is used to call the application layer component for LoggedInUserList class
    /// </summary>
    public class LoggedInUserListAdaptor:BusinessAdaptorBase, ILoggedInUserListAdaptor
	{
		#region Constructor
		public LoggedInUserListAdaptor(){}
		#endregion

		#region Public Function
		/// <summary>
		/// This function xml containing data to be shown on screen
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Output structure is as follows-:
		/*
			<Sessions>
				<option email="" name="c sc (csc)" database="BROADSPIRE" phone="(   )    -    " datetime="5/5/2005 5:21 PM">11e3bba7-f659-4660-8fb4-e4f9a369e26c</option>
			</Sessions>
		*/
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
	    /// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool Get(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			LoggedInUserList objList;
            try
			{
				objList = new LoggedInUserList(userLogin.ConnectionStrings.SessionDataSource, userLogin.ClientId, userLogin);			
				p_objXmlOut=objList.Get(p_objXmlIn);
				return true;
			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("LoggedInUserListAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function Saves Report Access data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		/*
			<Sessions>
				<option email="" name="c sc (csc)" database="BROADSPIRE" phone="(   )    -    " datetime="5/5/2005 5:21 PM">11e3bba7-f659-4660-8fb4-e4f9a369e26c</option>
			</Sessions>
		*/
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteSession(XmlDocument p_objXmlIn,ref XmlDocument p_objXmlOut,ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			LoggedInUserList objList;
            try
			{
				objList = new LoggedInUserList(userLogin.ConnectionStrings.SessionDataSource, userLogin.ClientId, userLogin);
				objList.DeleteSession(p_objXmlIn);				
				return true;
			}
			catch( RMAppException p_objException )
			{
				p_objErrOut.Add(p_objException,BusinessAdaptorErrorType.Error);
				return false;
			}
			catch(Exception p_objException)
			{
                p_objErrOut.Add(p_objException, Globalization.GetString("LoggedInUserListAdaptor.DeleteSession.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// This function Delete Multiple Session
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml</param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <param name="userLogin">user Login.</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteMultipleSession(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			LoggedInUserList objList;
			try
			{
				objList = new LoggedInUserList(userLogin.ConnectionStrings.SessionDataSource, userLogin.ClientId, userLogin);
				objList.DeleteMultipleSessions(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("LoggedInUserListAdaptor.DeleteSession.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="p_objXmlIn"></param>
		/// <param name="p_objXmlOut"></param>
		/// <param name="p_objErrOut"></param>
		/// <returns></returns>
		public bool ExternalLogOutDetails(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
        {
            LoggedInUserList objList;
            try
            {
				objList = new LoggedInUserList(userLogin.ConnectionStrings.SessionDataSource, userLogin.ClientId,  userLogin);
				p_objXmlOut = objList.ExternalLogOutDetails(p_objXmlIn);
                return true;
            }
            catch (RMAppException p_objException)
            {
                p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
                return false;
            }
            catch (Exception p_objException)
            {
                p_objErrOut.Add(p_objException, Globalization.GetString("LoggedInUserListAdaptor.Get.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
                return false;
            }
        }

		/// <summary>
		/// This function Saves Report Access data
		/// </summary>
		/// <param name="p_objXmlIn">Input parameters as xml</param>
		/// <param name="p_objXmlOut">Result as Output xml
		///	Input structure is as follows-:
		/*
			<Sessions>
				<option email="" name="c sc (csc)" database="BROADSPIRE" phone="(   )    -    " datetime="5/5/2005 5:21 PM">11e3bba7-f659-4660-8fb4-e4f9a369e26c</option>
			</Sessions>
		*/
		/// </param>
		/// <param name="p_objErrOut">Error(s) encountered while executing the function</param>
		/// <param name="userLogin">UserLogin.</param>
		/// <returns>Success -True or Failure -false in execution of the function</returns>
		public bool DeleteSessionManagerLogs(XmlDocument p_objXmlIn, ref XmlDocument p_objXmlOut, ref BusinessAdaptorErrors p_objErrOut, UserLogin userLogin)
		{
			LoggedInUserList objList;
			try
			{
				objList = new LoggedInUserList(userLogin.ConnectionStrings.SessionDataSource, userLogin.ClientId, userLogin);
				objList.DeleteSessionManagerLogs(p_objXmlIn);
				return true;
			}
			catch (RMAppException p_objException)
			{
				p_objErrOut.Add(p_objException, BusinessAdaptorErrorType.Error);
				return false;
			}
			catch (Exception p_objException)
			{
				p_objErrOut.Add(p_objException, Globalization.GetString("LoggedInUserListAdaptor.DeleteSession.Error", userLogin.ClientId), BusinessAdaptorErrorType.Error);
				return false;
			}
		}
		#endregion
	}
}
