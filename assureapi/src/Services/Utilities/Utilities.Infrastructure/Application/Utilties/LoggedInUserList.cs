using System;
using System.Data;
using System.Xml;
using Claims.Common;
using Claims.ExceptionTypes;
using System.Collections.Generic;
using Claims.Security;
using System.Text;
using Claims.Db;
using Utilities.Application.Models;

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
        private string m_sDSN = "";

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

        public UserLogin UserLogin
        {
            get; set;
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Default Constructor
        /// </summary>
        public LoggedInUserList() { }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_sDSN">Connection string</param>
        /// <param name="p_iClientId">Client ID</param>
        /// <param name="userLogin"> UserLogin</param>
        public LoggedInUserList(string p_sDSN, int p_iClientId, UserLogin userLogin)
        {
            m_sDSN = p_sDSN;
            m_iClientId = p_iClientId;
            this.UserLogin = userLogin;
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
                    RMSessionManager.RemoveSession(m_sDSN, sSession);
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
        /// Deletes Session information
        /// </summary>
        /// <param name="p_objDOC">Xml containing sessionid to be deleted</param>
        /// <returns>True/False</returns>
        public bool DeleteMultipleSessions(XmlDocument p_objDOC)
        {
            bool bReturn = false;
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode("//Sessions");
                if (objNode?.InnerText != null)
                {
                    IList<string> sessionLits = objNode.InnerText.Split(", ");
                    foreach (var sSession in sessionLits)
                    {                        
                        RMSessionManager.RemoveSession(m_sDSN, sSession);
                        bReturn = true;
                    }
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
        /// Deletes Session information
        /// </summary>
        /// <param name="p_objDOC">Xml containing sessionid to be deleted</param>
        /// <returns>True/False</returns>
        public bool DeleteSessionManagerLogs(XmlDocument p_objDOC)
        {
            bool bReturn = false;
            try
            {
                XmlNode objNode = p_objDOC.SelectSingleNode("//SessionsManagersDay");
                if (objNode?.InnerText != null)
                {
                    string days = objNode.InnerText;
                    DateTime deleteLogsBeforedate = DateTime.UtcNow.AddDays(-Conversion.ConvertStrToInteger(days));
                    string dateStringFormat = deleteLogsBeforedate.ToString("yyyyMMdd");
                    RMSessionManager.RemoveSessionManager(m_sDSN, dateStringFormat);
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
        /// <param name="p_objXmlIn">Xml containing the Parameters for the function</param>
        /// <returns>Xml containing the data to be populated on screen</returns>
        public XmlDocument Get(XmlDocument p_objXmlIn)
        {
            try
            {
                XmlDocument objDOM = new XmlDocument();
                List<UserSession> arrUserSessions = RMSessionManager.GetAllSessions(m_sDSN);


                bool bSearch = false;
                LoggedInUser searchLoggedInUser = new LoggedInUser();
                XmlNodeList xnl2 = p_objXmlIn.SelectNodes("//LoggedInUserList");
                foreach (XmlNode node2 in xnl2)
                {
                    searchLoggedInUser.UserName = node2["txtUserName"].InnerText;
                    searchLoggedInUser.Email = node2["txtEmail"].InnerText;
                    searchLoggedInUser.Database = node2["txtDatabase"].InnerText;
                    searchLoggedInUser.LastAccess = node2["txtLastAccess"].InnerText;
                    searchLoggedInUser.PhoneNumber = node2["txtPhoneNumber"].InnerText;
                }
                bSearch = !string.IsNullOrEmpty(searchLoggedInUser.UserName) || !string.IsNullOrEmpty(searchLoggedInUser.Email) || !string.IsNullOrEmpty(searchLoggedInUser.Database) ||
                    !string.IsNullOrEmpty(searchLoggedInUser.LastAccess) || !string.IsNullOrEmpty(searchLoggedInUser.PhoneNumber);

                XmlElement objElemParent = objDOM.CreateElement("Sessions");
                objDOM.AppendChild(objElemParent);

                foreach (UserSession objSession in arrUserSessions)
                {
                    Dictionary<string, string> sqlParameters = new Dictionary<string, string>();
                    sqlParameters.Add("strDsnID", objSession.DsnId);
                    sqlParameters.Add("strUserName", objSession.LoginName);                    
                    GetUserData(sqlParameters, bSearch, objSession, ref objElemParent, ref objDOM, searchLoggedInUser);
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

        /// <summary>
        /// External Logout Details
        /// </summary>
        /// <returns></returns>
        public XmlDocument ExternalLogOutDetails(XmlDocument p_objXmlIn)
        {
            try
            {
                XmlDocument objDOM = new XmlDocument();
                XmlElement objElemParent = objDOM.CreateElement("Sessions");
                objDOM.AppendChild(objElemParent);
                XmlNode objNode = p_objXmlIn.SelectSingleNode("//SessionsManagersDay");
                if (objNode?.InnerText != null)
                {
                    string days = objNode.InnerText;
                    DateTime deleteLogsBeforedate = DateTime.UtcNow.AddDays(-Conversion.ConvertStrToInteger(days));
                    string dateStringFormat = deleteLogsBeforedate.ToString("yyyyMMdd");
                    DataTable dtResult = RMSessionManager.ExternalLogOutDetails(m_sDSN, dateStringFormat);
                    foreach (DataRow dataRow in dtResult.Rows)
                    {
                        XmlElement objElemTemp = objDOM.CreateElement("option");
                        objElemTemp.SetAttribute("DateExecuted", dataRow["DATE_EXECUTED"].ToString());
                        objElemTemp.SetAttribute("DateExecutedFormated", Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(dataRow["DATE_EXECUTED"].ToString()).ToShortDateString()), this.UserLogin.objUser.NlsCode.ToString(), this.UserLogin.ClientId, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings));
                        objElemTemp.SetAttribute("FirstExecuted", dataRow["FIRST_EXECUTED"].ToString());
                        objElemTemp.SetAttribute("FirstExecutedFormated", Conversion.GetTimeAMPM(dataRow["FIRST_EXECUTED"].ToString()));
                        objElemTemp.SetAttribute("LastExecuted", dataRow["LAST_EXECUTED"].ToString());
                        objElemTemp.SetAttribute("LastExecutedFormated", Conversion.GetTimeAMPM(dataRow["LAST_EXECUTED"].ToString()));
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
        #endregion

        #region Private Function
        /// <summary>
        /// Gets the ui date.
        /// </summary>
        /// <param name="date">The database date.</param>   
        /// <returns>Returns UI Date</returns>
        private string GetUIDateTime(string date)
        {
            if (date != null)
            {
                return string.Format("{0} {1}", Conversion.GetUIDate(Conversion.GetDate(Conversion.ToDate(date).ToShortDateString()), this.UserLogin.objUser.NlsCode.ToString(), this.UserLogin.ClientId, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings), Conversion.GetUITime(Conversion.GetTime(Conversion.ToDate(date).ToShortTimeString()), this.UserLogin.objUser.NlsCode.ToString(), this.UserLogin.ClientId, this.UserLogin.Configuration, this.UserLogin.ConnectionStrings));
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the userData.
        /// </summary>
        /// <param name="sqlParameters">Sql Parameters.</param>
        /// <param name="bSearch">Search Data.</param>
        /// <param name="objDOM">XML Object DOM.</param>
        /// <param name="objElemParent">XML Element.</param>
        /// <param name="objSession">Session Object.</param>
        /// <param name="searchLoggedInUser">Search Logged In User.</param>
        /// <returns></returns>
        private void GetUserData(Dictionary<string, string> sqlParameters, bool bSearch, UserSession objSession, ref XmlElement objElemParent, ref XmlDocument objDOM, LoggedInUser searchLoggedInUser)
        {
            bool bSearchMatch;
            StringBuilder strSQL = new StringBuilder();
            strSQL.Append("SELECT DATA_SOURCE_TABLE.DSN, USER_DETAILS_TABLE.*, USER_TABLE.* ");
            strSQL.Append("FROM USER_DETAILS_TABLE, DATA_SOURCE_TABLE, USER_TABLE ");
            strSQL.Append("WHERE DATA_SOURCE_TABLE.DSNID=~strDsnID~ ");
            strSQL.Append("AND USER_DETAILS_TABLE.DSNID=DATA_SOURCE_TABLE.DSNID ");
            strSQL.Append("AND USER_DETAILS_TABLE.LOGIN_NAME=~strUserName~ ");
            strSQL.Append("AND USER_TABLE.USER_ID=USER_DETAILS_TABLE.USER_ID");
            try
            {
                using (DbReader objReader = DbFactory.ExecuteReader(this.UserLogin.ConnectionStrings.RMXSecurity, strSQL.ToString(), sqlParameters))
                {
                    while (objReader.Read())
                    {
                        if (bSearch)
                        {
                            bSearchMatch = (!string.IsNullOrEmpty(searchLoggedInUser.UserName) && (Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME")).Contains(searchLoggedInUser.UserName)
                                || Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME")).Contains(searchLoggedInUser.UserName) || Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME")).Contains(searchLoggedInUser.UserName)))
                                || (!string.IsNullOrEmpty(searchLoggedInUser.Email) && Conversion.ConvertObjToStr(objReader.GetValue("EMAIL_ADDR")).Contains(searchLoggedInUser.Email))
                                || (!string.IsNullOrEmpty(searchLoggedInUser.Database) && Conversion.ConvertObjToStr(objReader.GetValue("DSN")).Contains(searchLoggedInUser.Database))
                                || (!string.IsNullOrEmpty(searchLoggedInUser.LastAccess) && GetUIDateTime(objSession.LastChanged).Contains(searchLoggedInUser.LastAccess))
                                || (!string.IsNullOrEmpty(searchLoggedInUser.PhoneNumber) && Conversion.ConvertObjToStr(objReader.GetValue("OFFICE_PHONE")).Contains(searchLoggedInUser.PhoneNumber));

                            if (bSearchMatch)
                            {
                                XmlElement objElemTemp = objDOM.CreateElement("option");
                                objElemTemp.SetAttribute("name", $"{Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME"))} {Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME"))} ({Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME"))})");
                                objElemTemp.SetAttribute("database", Conversion.ConvertObjToStr(objReader.GetValue("DSN")));
                                objElemTemp.SetAttribute("email", Conversion.ConvertObjToStr(objReader.GetValue("EMAIL_ADDR")));
                                objElemTemp.SetAttribute("phone", Conversion.ConvertObjToStr(objReader.GetValue("OFFICE_PHONE")));
                                objElemTemp.SetAttribute("protectedToken", objSession.ProtectedToken);
                                objElemTemp.SetAttribute("datetime", GetUIDateTime(objSession.LastChanged));
                                objElemTemp.InnerText = objSession.SessionID;
                                objElemParent.AppendChild(objElemTemp);
                            }
                        }
                        else
                        {
                            XmlElement objElemTemp = objDOM.CreateElement("option");
                            objElemTemp.SetAttribute("email", Conversion.ConvertObjToStr(objReader.GetValue("EMAIL_ADDR")));
                            objElemTemp.SetAttribute("name", $"{Conversion.ConvertObjToStr(objReader.GetValue("FIRST_NAME"))} {Conversion.ConvertObjToStr(objReader.GetValue("LAST_NAME"))} ({Conversion.ConvertObjToStr(objReader.GetValue("LOGIN_NAME"))})");
                            objElemTemp.SetAttribute("database", Conversion.ConvertObjToStr(objReader.GetValue("DSN")));
                            objElemTemp.SetAttribute("phone", Conversion.ConvertObjToStr(objReader.GetValue("OFFICE_PHONE")));
                            objElemTemp.SetAttribute("protectedToken", objSession.ProtectedToken);
                            objElemTemp.SetAttribute("datetime", GetUIDateTime(objSession.LastChanged));
                            objElemTemp.InnerText = objSession.SessionID;
                            objElemParent.AppendChild(objElemTemp);
                        }
                    }
                }
            }
            catch (Exception p_objEx)
            {
                throw new RMAppException(Globalization.GetString("LoggedInUserList.Get.Error", m_iClientId), p_objEx);
            }
        }

        #endregion
    }
}
