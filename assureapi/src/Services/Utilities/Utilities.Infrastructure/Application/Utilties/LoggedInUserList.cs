using System;
using System.Data;
using System.Xml;
using Claims.Common; 
using Claims.ExceptionTypes;
using System.Collections.Generic;
using Claims.Security;
namespace Utilities.Infrastructure.UtilitiesAdaptor
{
	/// <summary>
	///Author  :   Parag Sarin
	///Dated   :   02 May 2005
	///Purpose :   This class Edits, Fetches Logged in user session information.
	/// </summary>
	public class LoggedInUserList
	{
		#region Input/Output Xml
		/*
			<Sessions>
				<option email="" name="c sc (csc)" database="BROADSPIRE" phone="(   )    -    " datetime="5/5/2005 5:21 PM">11e3bba7-f659-4660-8fb4-e4f9a369e26c</option>
			</Sessions>
		*/
		#endregion

		#region Private variables
		/// <summary>
		/// Connection string
		/// </summary>
		private string m_sDSN="";

        private readonly int m_iClientId = 0;

        #endregion

        #region Properties
        /// <summary>
        /// Connection string
        /// </summary>
        public void SetDSN(string value)
        {
            m_sDSN = value;
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public LoggedInUserList(){}
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="p_sDSN">Connection string</param>
		/// <param name="p_sSecureDSN">Security Connection string</param>
		public LoggedInUserList(string p_sDSN,string p_sSecureDSN, int p_iClientId)
		{
			m_sDSN=p_sDSN;
            m_iClientId = p_iClientId;
		}
		#endregion
		
		#region Public Function

		/// <summary>
		/// Deletes Session information
		/// </summary>
		/// <param name="p_objDOC">Xml containing sessionid to be deleted</param>
		/// <returns>True/False</returns>
		public bool DeleteSession(XmlDocument p_objDOC)
		{
			bool bReturn = false;
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode("//Sessions");
                if (objNode?.InnerText != null)
                {
                    string sSession = objNode.InnerText;
                    RMSessionManager.RemoveSession(m_sDSN, sSession, string.Empty);
                    bReturn = true;
                }
            }
			catch (RMAppException)
			{
				throw;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LoggedInUserList.DeleteSession.Error", m_iClientId), p_objEx);
			}
			return bReturn;
		}

		
		/// <summary>
		/// Function Gets data to populate Screen
		/// </summary>
		/// <param name="p_objXmlDocument">Xml containing the Parameters for the function</param>
		/// <returns>Xml containing the data to be populated on screen</returns>
		public XmlDocument Get(string p_sSessionObjUser, XmlDocument p_objXmlIn)
		{
            UserLogin objLogin;
            try
            {
                XmlDocument objDOM = new XmlDocument();
                List<UserSession> arrUserSessions = RMSessionManager.GetAllSessions(m_sDSN);

                bool bSearch = false;
                bool bSearchMatch = false;
                string userName = "";
                string email = "";
                string database = "";
                string lastAccess = "";
                string phoneNumber = "";
                XmlNodeList xnl2 = p_objXmlIn.SelectNodes("/LoggedInUserList");
                foreach (XmlNode node2 in xnl2)
                {
                    userName = node2["txtUserName"].InnerText;
                    email = node2["txtEmail"].InnerText;
                    database = node2["txtDatabase"].InnerText;
                    lastAccess = node2["txtLastAccess"].InnerText;
                    phoneNumber = node2["txtPhoneNumber"].InnerText;
                }
				bSearch = !string.IsNullOrEmpty(userName) || !string.IsNullOrEmpty(email) || !string.IsNullOrEmpty(database) ||
					!string.IsNullOrEmpty(lastAccess) || !string.IsNullOrEmpty(phoneNumber);

                XmlElement objElemParent = objDOM.CreateElement("Sessions");
                objDOM.AppendChild(objElemParent);

                foreach (UserSession objSession in arrUserSessions)
                {
                    objLogin = (UserLogin)Claims.Common.Utilities.BinaryDeserialize(objSession.BinaryItems["OBJ_USER"].BinaryValue);

                    if (bSearch)
                    {
                        bSearchMatch = (!string.IsNullOrEmpty(userName) && (objLogin.objUser.FirstName.Contains(userName) 
                            || objLogin.objUser.LastName.Contains(userName) || objLogin.LoginName.Contains(userName)))
                            || (!string.IsNullOrEmpty(email) && objLogin.objUser.Email.Contains(email))
                            || (!string.IsNullOrEmpty(database) && objLogin.objRiskmasterDatabase.DataSourceName.Contains(database))
                            || (!string.IsNullOrEmpty(lastAccess) && Conversion.GetDBDTTMFormat(objSession.LastChanged, "d", "t").Contains(lastAccess))
                            || (!string.IsNullOrEmpty(phoneNumber) && objLogin.objUser.OfficePhone.Contains(phoneNumber));

                            CreateElementIfFound(objElemParent, objDOM, objLogin, objSession, bSearchMatch);
                    }
                    else
                    {
                        XmlElement objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("email", objLogin.objUser.Email);
                        objElemTemp.SetAttribute("name", $"{objLogin.objUser.FirstName} {objLogin.objUser.LastName} ({objLogin.LoginName})");
                        objElemTemp.SetAttribute("database", objLogin.objRiskmasterDatabase.DataSourceName);
                        objElemTemp.SetAttribute("phone", objLogin.objUser.OfficePhone);
                        objElemTemp.SetAttribute("datetime", Conversion.GetDBDTTMFormat(objSession.LastChanged, "d", "t"));
                        objElemTemp.SetAttribute("unformatteddatetime", objSession.LastChanged);
                        objElemTemp.InnerText = objSession.SessionID;
                        objElemParent.AppendChild(objElemTemp);
                    }
                }

                return objDOM;
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LoggedInUserList.Get.Error", m_iClientId), p_objEx);
            }
        }

		private void CreateElementIfFound(XmlElement objElemParent, XmlDocument objDOM, UserLogin objLogin, UserSession objSession, bool bSearchMatch)
		{
			if (bSearchMatch)
			{
				XmlElement objElemTemp = objDOM.CreateElement("option");
				objElemTemp.SetAttribute("email", objLogin.objUser.Email);
				objElemTemp.SetAttribute("name", $"{objLogin.objUser.FirstName} {objLogin.objUser.LastName} ({objLogin.LoginName})");
				objElemTemp.SetAttribute("database", objLogin.objRiskmasterDatabase.DataSourceName);
				objElemTemp.SetAttribute("phone", objLogin.objUser.OfficePhone);
				objElemTemp.SetAttribute("datetime", Conversion.GetDBDTTMFormat(objSession.LastChanged, "d", "t"));
				objElemTemp.SetAttribute("unformatteddatetime", objSession.LastChanged);
				objElemTemp.InnerText = objSession.SessionID;
				objElemParent.AppendChild(objElemTemp);
			}
		}

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public XmlDocument ExternalLogOutDetails()
		{
            try
            {
                XmlDocument objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("Sessions");
                objDOM.AppendChild(objElemParent);
				DataTable dtResult = RMSessionManager.ExternalLogOutDetails(m_sDSN);
				foreach (DataRow dataRow in dtResult.Rows)
				{
                    XmlElement objElemTemp = objDOM.CreateElement("option");
                    objElemTemp.SetAttribute("DateExecuted", dataRow["DATE_EXECUTED"].ToString());
					objElemTemp.SetAttribute("DateExecutedFormated", Conversion.GetDBDateFormat(dataRow["DATE_EXECUTED"].ToString(), "d"));
					objElemTemp.SetAttribute("FirstExecuted", dataRow["FIRST_EXECUTED"].ToString());
					objElemTemp.SetAttribute("FirstExecutedFormated", Conversion.GetDBTimeFormat(dataRow["FIRST_EXECUTED"].ToString(), "t"));
					objElemTemp.SetAttribute("LastExecuted", dataRow["LAST_EXECUTED"].ToString());
					objElemTemp.SetAttribute("LastExecutedFormated", Conversion.GetDBTimeFormat(dataRow["LAST_EXECUTED"].ToString(), "t"));
					objElemParent.AppendChild(objElemTemp);
				}
				return objDOM;
			}
			catch (RMAppException)
			{
				throw;
			}
			catch (Exception p_objEx)
			{
				throw new RMAppException(Globalization.GetString("LoggedInUserList.Get.Error", m_iClientId), p_objEx);
			}
		}
		#endregion
	}
}
