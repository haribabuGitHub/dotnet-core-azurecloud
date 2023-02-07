// <copyright file="LoggedInUserListHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.ExceptionTypes;
    using Claims.Security;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// LoggedInUserListHelper.
    /// </summary>
    public static class LoggedInUserListHelper
    {
        /// <summary>
        /// Get the Logged In Users List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="searchUser">The Search Logged user.</param>
        /// <param name="authToken">Authorization Token.</param>
        /// <returns>The Logged In Users List.</returns>
        internal static LoggedInUserResponseList GetLoggedInUsersList(UserLogin objUserLogin, ILoggedInUserListAdaptor loggedInUserListAdaptor, LoggedInUser searchUser, string authToken)
        {
            LoggedInUserResponseList loggedInUserResponseList = new LoggedInUserResponseList();
            loggedInUserResponseList.Embedded = new LoggedInUserList();
            loggedInUserResponseList.Embedded.LoggedInUsersList = new List<LoggedInUser>();
            LoggedInUser loggedUser;
            if (!string.IsNullOrEmpty(authToken))
            {
                authToken = authToken.Replace("Bearer", string.Empty, System.StringComparison.InvariantCultureIgnoreCase);
                authToken = authToken.Trim();
            }

            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplate(searchUser);
            loggedInUserListAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlNodeList xmlSessionList = xmlDocumentOut.SelectNodes("//option");
                if (xmlSessionList.Count > 0)
                {
                    foreach (XmlElement objElement in xmlSessionList)
                    {
                        loggedUser = new LoggedInUser()
                        {
                            LastAccess = objElement.Attributes["datetime"].Value,
                            PhoneNumber = objElement.Attributes["phone"].Value,
                            Database = objElement.Attributes["database"].Value,
                            Email = objElement.Attributes["email"].Value,
                            SessionID = objElement.InnerText,
                        };

                        if (authToken != null && authToken.Equals(objElement.Attributes["protectedToken"].Value))
                        {
                            loggedUser.UserName = objElement.Attributes["name"].Value + " [Current User]";
                        }
                        else
                        {
                            loggedUser.UserName = objElement.Attributes["name"].Value;
                        }

                        loggedInUserResponseList.Embedded.LoggedInUsersList.Add(loggedUser);
                    }
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return loggedInUserResponseList;
        }

        /// <summary>
        /// Delete the Logged In User.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="sessionID">Session ID.</param>
        /// <returns>Delete Logged In User.</returns>
        internal static bool DeleteSession(UserLogin objUserLogin, ILoggedInUserListAdaptor loggedInUserListAdaptor, string sessionID)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(sessionID, "deleteSession");
            bool success = loggedInUserListAdaptor.DeleteSession(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Delete Session Manager Logs.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="days">Days.</param>
        /// <returns>Delete Session manager log.</returns>
        internal static bool DeleteSessionManagerLogs(UserLogin objUserLogin, ILoggedInUserListAdaptor loggedInUserListAdaptor, string days)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(days, "deleteManagerLog");
            bool success = loggedInUserListAdaptor.DeleteSessionManagerLogs(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return success;
        }

        /// <summary>
        /// Get External Log out details.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="days">Days.</param>
        /// <returns>External Logout detauls.</returns>
        internal static LoggedInUserResponseList ExternalLogoutDetails(UserLogin objUserLogin, ILoggedInUserListAdaptor loggedInUserListAdaptor, string days)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            LoggedInUserResponseList loggedInUserResponseList = new LoggedInUserResponseList();
            loggedInUserResponseList.Embedded = new LoggedInUserList();
            loggedInUserResponseList.Embedded.ExternalLogoutList = new List<ExternalLogout>();
            ExternalLogout externalLogout;
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(days, "managerLog");
            loggedInUserListAdaptor.ExternalLogOutDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlNodeList xmlSessionList = xmlDocumentOut.SelectNodes("//option");
                if (xmlSessionList.Count > 0)
                {
                    foreach (XmlElement objElement in xmlSessionList)
                    {
                        externalLogout = new ExternalLogout()
                        {
                            DateExecuted = objElement.Attributes["DateExecuted"].Value,
                            DateExecutedFormated = objElement.Attributes["DateExecutedFormated"].Value,
                            FirstExecuted = objElement.Attributes["FirstExecuted"].Value,
                            FirstExecutedFormated = objElement.Attributes["FirstExecutedFormated"].Value,
                            LastExecuted = objElement.Attributes["LastExecuted"].Value,
                            LastExecutedFormated = objElement.Attributes["LastExecutedFormated"].Value,
                        };
                        loggedInUserResponseList.Embedded.ExternalLogoutList.Add(externalLogout);
                    }
                }
            }

            if (businessAdaptorErrors.Count > 0)
            {
                throw new RMAppException(businessAdaptorErrors[0].oException.InnerException.Message);
            }

            return loggedInUserResponseList;
        }

        /// <summary>
        /// Get Lookup Filter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="loggedInUserRequest">LoggedInUserRequest.</param>
        internal static void GetLookupFilter(Dictionary<string, string> requestParams, LoggedInUser loggedInUserRequest)
        {
            string filterString = "username,email,database,lastaccess,phonenumber";
            List<string> filterColumns;
            filterColumns = filterString.Split(",").ToList();
            foreach (var filterPair in filterColumns)
            {
                ProcessFilter(requestParams, filterPair, loggedInUserRequest);
            }
        }

        /// <summary>
        /// Create the xml for Fetching the datas.
        /// </summary>
        /// <param name="searchUser">Search Logged In Users.</param>
        /// <returns>xml template.</returns>
        private static XmlDocument GetMessageTemplate(LoggedInUser searchUser)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append("<Message><Document><LoggedInUserList>");
            sXml.Append("<txtUserName>");
            sXml.Append(searchUser.UserName);
            sXml.Append("</txtUserName><txtEmail>");
            sXml.Append(searchUser.Email);
            sXml.Append("</txtEmail><txtDatabase>");
            sXml.Append(searchUser.Database);
            sXml.Append("</txtDatabase><txtLastAccess>");
            sXml.Append(searchUser.LastAccess);
            sXml.Append("</txtLastAccess><txtPhoneNumber>");
            sXml.Append(searchUser.PhoneNumber);
            sXml.Append("</txtPhoneNumber></LoggedInUserList><PageInfo></PageInfo><Sessions/></Document></Message>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// Delete the session data.
        /// </summary>
        /// <param name="value">value.</param>
        /// <param name="method">method name.</param>
        /// <returns>Delete session Data.</returns>
        private static XmlDocument GetMessageTemplateForDelete(string value, string method)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            if (method.Equals("deleteSession"))
            {
                sXml.Append("<Sessions>");
                if (!string.IsNullOrEmpty(value))
                {
                    sXml.Append(value);
                }

                sXml.Append("</Sessions>");
            }
            else
            {
                sXml.Append("<SessionsManagersDay>");
                if (!string.IsNullOrEmpty(value))
                {
                    sXml.Append(value);
                }

                sXml.Append("</SessionsManagersDay>");
            }

            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }

        /// <summary>
        /// ProcessFilter.
        /// </summary>
        /// <param name="requestParams">requestParams.</param>
        /// <param name="filterPair">filterPair.</param>
        /// <param name="loggedInUserRequest">LOggedInUserRequest.</param>
        private static void ProcessFilter(Dictionary<string, string> requestParams, string filterPair, LoggedInUser loggedInUserRequest)
        {
            if (requestParams.Any(x => x.Key.ToLower() == filterPair.ToLower()))
            {
                string key = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Key;
                string value = requestParams.FirstOrDefault(x => x.Key.ToLower() == filterPair.ToLower()).Value;

                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    switch (key.ToLower())
                    {
                        case "username":
                            loggedInUserRequest.UserName = value;
                            break;
                        case "email":
                            loggedInUserRequest.Email = value;
                            break;
                        case "database":
                            loggedInUserRequest.Database = value;
                            break;
                        case "lastaccess":
                            loggedInUserRequest.LastAccess = value;
                            break;
                        case "phonenumber":
                            loggedInUserRequest.PhoneNumber = value;
                            break;
                    }
                }
            }
        }
    }
}
