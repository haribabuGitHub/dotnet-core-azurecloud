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
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;
    using Conversion = Claims.Common.Conversion;

    /// <summary>
    /// LoggedInUserListHelper.
    /// </summary>
    public static class LoggedInUserListHelper
    {
        /// <summary>
        /// Get the Logged In Users List.
        /// </summary>
        /// <param name="objUserLogin">The Userlogin.</param>
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="searchUser">The Search Logged user.</param>
        /// <param name="authToken">Authorization Token.</param>
        /// <returns>The Logged In Users List.</returns>
        internal static LoggedInUserResponseList GetLoggedInUsersList(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILoggedInUserListAdaptor loggedInUserListAdaptor, LoggedInUser searchUser, string authToken)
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
            loggedInUserListAdaptor.Get(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);
            if (!string.IsNullOrEmpty(xmlDocumentOut.OuterXml))
            {
                XmlNodeList xmlSessionList = xmlDocumentOut.SelectNodes("//option");
                if (xmlSessionList.Count > 0)
                {
                    foreach (XmlElement objElement in xmlSessionList)
                    {
                        loggedUser = new LoggedInUser()
                        {
                            UserName = objElement.Attributes["name"].Value,
                            LastAccess = objElement.Attributes["datetime"].Value,
                            PhoneNumber = objElement.Attributes["phone"].Value,
                            Database = objElement.Attributes["database"].Value,
                            Email = objElement.Attributes["email"].Value,
                            CurrentUser = authToken != null && authToken.Equals(objElement.Attributes["protectedToken"].Value),
                            SessionID = objElement.InnerText,
                        };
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
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <param name="sessionID">Session ID.</param>
        /// <returns>Delete Logged In User.</returns>
        internal static bool DeleteSession(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILoggedInUserListAdaptor loggedInUserListAdaptor, string sessionID)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(sessionID);
            bool success = loggedInUserListAdaptor.DeleteSession(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);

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
        /// <param name="configKeys">The Configuration Keys.</param>
        /// <param name="connectionStringKeys">The Connectionsstring Keys.</param>
        /// <param name="loggedInUserListAdaptor">The LoggedInUserListAdaptor.</param>
        /// <returns>External Logout detauls.</returns>
        internal static LoggedInUserResponseList ExternalLogoutDetails(UserLogin objUserLogin, IConfiguration configKeys, ConnectionStrings connectionStringKeys, ILoggedInUserListAdaptor loggedInUserListAdaptor)
        {
            BusinessAdaptorErrors businessAdaptorErrors = new BusinessAdaptorErrors(objUserLogin.ClientId);
            LoggedInUserResponseList loggedInUserResponseList = new LoggedInUserResponseList();
            loggedInUserResponseList.Embedded = new LoggedInUserList();
            loggedInUserResponseList.Embedded.ExternalLogoutList = new List<ExternalLogout>();
            ExternalLogout externalLogout;
            XmlDocument xmlDocumentOut = new XmlDocument();
            XmlDocument xmlTemplate = GetMessageTemplateForDelete(string.Empty);
            loggedInUserListAdaptor.ExternalLogOutDetails(xmlTemplate, ref xmlDocumentOut, ref businessAdaptorErrors, objUserLogin, configKeys, connectionStringKeys);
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
            sXml.Append("</txtPhoneNumber></LoggedInUserList><Sessions/></Document></Message>");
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
        /// <param name="sessionID">Session ID.</param>
        /// <returns>Delete session Data.</returns>
        private static XmlDocument GetMessageTemplateForDelete(string sessionID)
        {
            XmlDocument xmlNodeDoc = new XmlDocument();
            StringBuilder sXml = new StringBuilder();
            sXml.Append("<Sessions>");
            if (!string.IsNullOrEmpty(sessionID))
            {
                sXml.Append(sessionID);
            }

            sXml.Append("</Sessions>");
            XElement oTemplate = XElement.Parse(sXml.ToString());
            using (XmlReader reader = oTemplate.CreateReader())
            {
                xmlNodeDoc.Load(reader);
            }

            return xmlNodeDoc;
        }
    }
}
