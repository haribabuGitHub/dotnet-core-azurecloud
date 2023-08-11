// <copyright file="AuthenticationHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsAPI
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Xml;
    using System.Xml.Linq;
    using Claims.Cache;
    using Claims.Common;
    using Claims.Core;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Authentication;
    using Claims.Security.Encryption;
    using ClaimsAPI.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Primitives;

    /// <summary>
    /// AuthenticationHelper Helper.
    /// </summary>
    internal class AuthenticationHelper
    {
        private string SecurityConnectionString { get => this.connectionStrings.RMXSecurity; }
        private string ViewConnectionString { get => this.connectionStrings.ViewDataSource; }
        private readonly  ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        private const string DefaultZoneName = "Dashboard";

        /// <summary>
        /// AuthenticationHelper class constructor.
        /// </summary>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public AuthenticationHelper(IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Gets User Prefered Zone.
        /// </summary>
        /// <param name="userLogin">userLogin.</param>
        /// <returns></returns>
        internal static string GetUserPreferenceZone(UserLogin userLogin)
        {
            string zoneName = DefaultZoneName;
            try
            {
                XmlDocument prefXml = new XmlDocument();
                DbConnection dbConn = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
                dbConn.Open();
                string xml = GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, out int tempUserId);
                if (string.Compare(xml, string.Empty, true) != 0)
                {
                    try
                    {
                        prefXml.LoadXml(xml);
                    }
                    catch
                    {
                        xml = string.Empty;
                    }
                }

                XmlDocument userPrefXML;
                if (xml != string.Empty)
                {
                    XmlElement xmlElem = (XmlElement)prefXml.SelectSingleNode("//UserPrefZone");
                    if (xmlElem != null)
                    {
                        zoneName = xmlElem.GetAttribute("value");
                        xmlElem.SetAttribute("value", zoneName);
                    }
                    else
                    {
                        xmlElem = (XmlElement)prefXml.SelectSingleNode("setting");
                        XmlElement xmlNewElem = (XmlElement)prefXml.ImportNode(GetNewElement("UserPrefZone"), true);
                        xmlNewElem.SetAttribute("value", zoneName);
                        xmlElem.AppendChild(xmlNewElem);
                    }
                    xml = prefXml.InnerXml;
                    UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, xml);
                }
                else if (string.IsNullOrEmpty(xml) && tempUserId > 0)
                {
                    //entry present for particular userid but PREF_XML is null.
                    userPrefXML = new XmlDocument();
                    CreateUserPreferXML(userPrefXML);
                    xml = userPrefXML.InnerXml.ToString();
                    UpdateUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, xml);
                }
                else
                {
                    //create default value for zone.
                    userPrefXML = new XmlDocument();
                    CreateUserPreferXML(userPrefXML);
                    xml = userPrefXML.InnerXml.ToString();
                    InsertUserPrefXML(userLogin.objRiskmasterDatabase.ConnectionString, xml, userLogin.UserId);
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }

            return zoneName;
        }

        /// <summary>
        /// Creates user preference xml.
        /// </summary>
        /// <param name="userPrefXML">userPrefXML.</param>
        private static void CreateUserPreferXML(XmlDocument userPrefXML)
        {
            try
            {
                // Create setting node if Not present.
                XmlElement tempNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                if (tempNode == null)
                {
                    tempNode = userPrefXML.CreateElement("setting");
                    userPrefXML.AppendChild(tempNode);
                }

                tempNode = (XmlElement)userPrefXML.SelectSingleNode("//UserPrefZone");
                if (tempNode == null)
                {
                    XmlElement parentNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                    tempNode = userPrefXML.CreateElement("UserPrefZone");
                    tempNode.SetAttribute("value", DefaultZoneName);
                    parentNode.AppendChild(tempNode);
                }
            }
            catch( Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Gets new element.
        /// </summary>
        /// <param name="nodeName">nodeName.</param>
        /// <returns></returns>
        private static XmlElement GetNewElement(string nodeName)
        {
            XmlDocument xmlDoc = new XmlDocument();
            return xmlDoc.CreateElement(nodeName);
        }

        /// <summary>
        /// Updates user preference xml.
        /// </summary>
        /// <param name="connstring">connstring.</param>
        /// <param name="userID">userID.</param>
        /// <param name="xml">xml.</param>
        private static void UpdateUserPrefXML(string connstring, long userID, string xml)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(connstring))
            {
                objConn.Open();
                using (DbCommand objCommand = objConn.CreateCommand())
                {
                    string sQL = "UPDATE USER_PREF_XML SET PREF_XML=~PXML~ WHERE USER_ID=" + userID;
                    objCommand.Parameters.Clear();
                    DbParameter objParam = objCommand.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = xml;
                    objParam.ParameterName = "PXML";
                    objParam.SourceColumn = "PREF_XML";
                    objCommand.Parameters.Add(objParam);
                    objCommand.CommandText = sQL;
                    objCommand.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Inserts into user preference xml.
        /// </summary>
        /// <param name="connstring">connstring.</param>
        /// <param name="xml">xml.</param>
        /// <param name="userID">userID.</param>
        private static void InsertUserPrefXML(string connstring, string xml, long userID)
        {
            using (DbConnection objConn = DbFactory.GetDbConnection(connstring))
            {
                objConn.Open();
                using (DbCommand objCommand = objConn.CreateCommand())
                {
                    string sQL = "INSERT INTO USER_PREF_XML(USER_ID,PREF_XML) VALUES(" + userID + ", ~PXML~)";
                    objCommand.Parameters.Clear();
                    DbParameter objParam = objCommand.CreateParameter();
                    objParam.Direction = ParameterDirection.Input;
                    objParam.Value = xml;
                    objParam.ParameterName = "PXML";
                    objParam.SourceColumn = "PREF_XML";
                    objCommand.Parameters.Add(objParam);
                    objCommand.CommandText = sQL;
                    objCommand.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Gets User Pref Xml.
        /// </summary>
        /// <param name="connectionstring">connectionstring.</param>
        /// <param name="userID">userID.</param>
        /// <param name="tempUserId">tempUserId.</param>
        /// <returns></returns>
        private static string GetUserPrefXml(string connectionstring, long userID, out int tempUserId)
        {
            string xml = string.Empty;
            int userId = 0;
            string sql = "SELECT USER_ID, PREF_XML FROM USER_PREF_XML WHERE USER_ID=" + userID;
            using (DbReader reader = DbFactory.ExecuteReader(connectionstring, sql))
            {
                while (reader.Read())
                {
                    userId = reader.GetInt32("USER_ID");
                    xml = reader.GetString("PREF_XML");
                }
            }
            tempUserId = userId;
            return xml;
        }

        /// <summary>
        /// Gets zones.
        /// </summary>
        /// <param name="authentication">authentication.</param>
        /// <returns></returns>
        /// <exception cref="RMAppException">RMAppException.</exception>
        internal List<Zone> GetZones(Authentication authentication, ISharedServices sharedServices)
        {
            string zoneName=string.Empty;
            try
            {
                List<Zone> zones = new List<Zone>();
                Zone zone;
                this.Authenticate(authentication, false);
                if(authentication.IsAuthenticated)
                {                   
                    List<DataSource> dataSources = this.GetDataSourceList(authentication);
                    authentication.DsnName = dataSources.First(x => x.DataSourceId.Equals(authentication.DsnId)).Name;
                    UserLogin userLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, this.configuration, this.connectionStrings);
                    zoneName = GetUserPreferenceZone(userLogin);
                    LocalCache localCache = new LocalCache(userLogin.objRiskmasterDatabase.ConnectionString, authentication.ClientId, configuration, connectionStrings);
                    XDocument menu = GetSetCachingData(userLogin.objUser.NlsCode.ToString(), authentication.ClientId, localCache, sharedServices.WebHostEnvironment);
                    if (true)
                    {
                        zone = new Zone
                        {
                            Name = "Dashboard"
                        };
                        zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                        zones.Add(zone);
                    }

                    if (!CheckZone(menu, "document", "false"))
                    {
                        zone = new Zone
                        {
                            Name = "Claims"
                        };
                        zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                        zones.Add(zone);
                    }

                    if (!CheckZone(menu, "maintenance", "false"))
                    {
                        zone = new Zone { Name = "Maintenance" };
                        zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                        zones.Add(zone);
                    }

                    if (userLogin.IsAllowedEx(400000))
                    {
                        zone = new Zone { Name = "Configuration Manager" };
                        zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                        zones.Add(zone);
                    }

                    if (!CheckZone(menu, "security", "false"))
                    {
                        zone = new Zone { Name = "Security" };
                        zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                        zones.Add(zone);
                    }

                }

                zone = new Zone();
                zone.Name = "Assure Claims UX";
                zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                zones.Add(zone);
                return zones;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Method will be used to check particular zone is present in MDIMenu xml or not.
        /// </summary>
        /// <param name="zoneName">The zone name.</param>
        /// <param name="attributeValue">The Attribute Value.</param>
        /// <returns>true or false.</returns>
        private static bool CheckZone(XDocument menu, string zoneName, string attributeValue)
        {
            try
            {
                XElement parent, child;

                IEnumerable<XElement> query = from c in menu.Descendants()
                                              where c.Attribute("zone") != null && c.Attribute("zone").Value.ToLower() == zoneName
                                              select c;
                parent = query.FirstOrDefault();
                if (parent != null)
                {
                    query = from d in parent.Descendants()
                            where d.Attribute("zone") != null && d.Attribute("visible").Value.ToLower() != attributeValue
                            select d;
                    child = query.FirstOrDefault();
                    return child != null;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal List<View> GetUserViews(Authentication authentication)
        {
            try
            {
                List<View> views = new List<View>();
                this.Authenticate(authentication, false);
                if (authentication.IsAuthenticated)
                {
                    StringBuilder strSQL = new StringBuilder();
                    int userId = 0;
                    int groupId = 0;

                    UserLogin objUserLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, this.configuration, this.connectionStrings);
                    userId = objUserLogin.GetUserIdAndGroupId(authentication.UserName, authentication.DsnName, out groupId);

                    strSQL.Append("SELECT NET_VIEWS.VIEW_NAME,NET_VIEWS.VIEW_ID ");
                    strSQL.Append("FROM NET_VIEWS_MEMBERS,NET_VIEWS ");
                    strSQL.AppendFormat("WHERE ((MEMBER_ID={0} ", "~USERID~");
                    strSQL.AppendFormat("AND ISGROUP=0) OR (MEMBER_ID={0} ", "~GROUPID~");
                    strSQL.Append("AND ISGROUP<>0)) ");
                    strSQL.Append("AND NET_VIEWS_MEMBERS.VIEW_ID=NET_VIEWS.VIEW_ID ");
                    strSQL.AppendFormat("AND NET_VIEWS_MEMBERS.DATA_SOURCE_ID={0} ", "~DSNID~");
                    strSQL.AppendFormat("AND NET_VIEWS.DATA_SOURCE_ID={0} ", "~DSNID~");
                    strSQL.Append("ORDER BY ISGROUP");

                    Dictionary<string, object> paramenters = new Dictionary<string, object>
                {
                    { "USERID", userId },
                    { "GROUPID", groupId },
                    { "DSNID", authentication.DsnId }
                };
                    View view;
                    using (DbReader reader = DbFactory.ExecuteReader(this.ViewConnectionString, strSQL.ToString(), paramenters))
                    {
                        while (reader.Read())
                        {
                            view = new View
                            {
                                Name = reader.GetString("VIEW_NAME"),
                                ViewId = reader.GetInt("VIEW_ID")
                            };
                            views.Add(view);
                        }
                    }

                    if (!views.Count.Equals(default(int)))
                    {
                        view = views.Find(x => x.ViewId.Equals(GetSelectedView(authentication.AuthenticationId, authentication.DsnId)));
                        if (view is not null)
                        {
                            view.IsSelected = true;
                        }
                    }
                }
                return views;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }
        
        private int? GetSelectedView(int userId, int dsnId)
        {
            int? selectedViewId = default(int?);
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
            query.Append("SELECT CONFIG_VALUE FROM USER_PREFERENCES JOIN CONFIGURATION ON CONFIGURATION.CONFIG_ID = USER_PREFERENCES.CONFIG_ID")
                .Append(" WHERE USER_ID = ~USERID~ AND CONFIG_KEY = 'VIEWID' AND DSN_ID = ~DSNID~");
            queryParamenters.Add("USERID", userId);
            queryParamenters.Add("DSNID", dsnId);

            using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString , query.ToString(), queryParamenters))
            {
                if (reader.Read())
                {
                    selectedViewId = Conversion.CastToType<int>(reader.GetString("CONFIG_VALUE"), out bool isSuccess);
                }
            }

            return selectedViewId;
        }

        internal void Authenticate(Authentication authentication, bool useCaptcha)
        {
            try
            {
                authentication.AuthenticationError = new ApiMessage();
                string strMessage = string.Empty;

                if (!authentication.SkipCaptch && useCaptcha && !RMCryptography.DecryptString(authentication.CaptchaInformation.Info).Equals(authentication.CaptchaText))
                {
                    authentication.IsAuthenticated = false;
                    authentication.AuthenticationError.Message = "Invalid Captcha";
                    return;
                }

                if (authentication.IsSAMLSSOEnabled)
                {
                    if (VerifySsoGuid(authentication.UserName, authentication.Guid))
                    {
                        authentication.IsAuthenticated = MembershipProviderFactory.SingleSignOnUser(this.SecurityConnectionString, authentication.UserName, authentication.ClientId);
                    }
                    else
                    {
                        strMessage = "Incorrect user name and password.";
                        authentication.IsAuthenticated = false;
                    }
                }
                else
                {
                    authentication.IsAuthenticated = MembershipProviderFactory.AuthenticateUser(this.SecurityConnectionString, authentication.UserName, authentication.Password, out strMessage, authentication.ClientId);
                }


                if (!string.IsNullOrEmpty(strMessage))
                {
                    authentication.AuthenticationError.Message = strMessage;
                }
            }
            catch (Exception ex)
            {
                authentication.UserName = string.Empty;
                authentication.Password = string.Empty;
                authentication.Guid = string.Empty;
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Gets the data source list.
        /// </summary>
        /// <param name="authentication">The authentication.</param>
        /// <returns>The data source list.</returns>
        internal List<DataSource> GetDataSourceList(Authentication authentication)
        {
            try
            {
                authentication.SkipCaptch = true;
                List<DataSource> dataSources = new List<DataSource>();

                this.Authenticate(authentication, false);
                if (authentication.IsAuthenticated)
                {
                    DataSource dataSource;
                    Dictionary<string, object> dictParams = new Dictionary<string, object>();
                    StringBuilder strSQL = new StringBuilder();

                    strSQL.Append("SELECT DATA_SOURCE_TABLE.DSN, DATA_SOURCE_TABLE.DSNID ");
                    strSQL.Append("FROM USER_DETAILS_TABLE, DATA_SOURCE_TABLE ");
                    strSQL.Append("WHERE USER_DETAILS_TABLE.DSNID=DATA_SOURCE_TABLE.DSNID ");
                    strSQL.AppendFormat("AND USER_DETAILS_TABLE.LOGIN_NAME={0} ", "~USERNAME~");
                    strSQL.Append("ORDER BY DATA_SOURCE_TABLE.DSN");

                    dictParams.Add("USERNAME", authentication.UserName);

                    using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, strSQL.ToString(), dictParams))
                    {
                        while (reader.Read())
                        {
                            dataSource = new DataSource
                            {
                                Name = reader["DSN"].ToString(),
                                DataSourceId = reader.GetInt32("DSNID")
                            };
                            dataSources.Add(dataSource);
                        }
                    }

                    if (!dataSources.Count.Equals(default(int)))
                    {
                        dataSource = dataSources.Find(x => x.DataSourceId.Equals(GetSelectedDsn(authentication.AuthenticationId)));
                        if (dataSource is not null)
                        {
                            dataSource.IsSelected = true;
                        }
                    }
                }

                return dataSources;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        private int GetSelectedDsn(int userId)
        {
            int selectedDSNId = default(int);
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
            query.Append("SELECT CONFIG_VALUE FROM USER_PREFERENCES JOIN CONFIGURATION ON CONFIGURATION.CONFIG_ID = USER_PREFERENCES.CONFIG_ID")
                .Append(" WHERE USER_ID = ~USERID~ AND CONFIG_KEY = 'DSNID' AND (DSN_ID <> 0 AND DSN_ID IS NOT NULL)");
            queryParamenters.Add("USERID", userId);

            using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, query.ToString(), queryParamenters))
            {
                if (reader.Read())
                {
                    selectedDSNId = Conversion.CastToType<int>(reader.GetString("CONFIG_VALUE"), out bool isSuccess);
                }
            }

            return selectedDSNId;
        }

        internal static void EncryptAuthentication(Authentication authentication)
        {
            try
            {
                authentication.UserName = RMCryptography.EncryptString(authentication.UserName);
                authentication.Password = RMCryptography.EncryptString(authentication.Password);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal void SingleSignOnUser(Authentication authentication)
        {
            try
            {
                string strDecodedUserName = string.Empty;
                strDecodedUserName = WebUtility.HtmlDecode(authentication.UserName);
                authentication.IsAuthenticated = MembershipProviderFactory.SingleSignOnUser(this.SecurityConnectionString, strDecodedUserName, authentication.ClientId);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal static void GetPasswordAndGUID(Authentication authentication, HttpRequest Request)
        {
            if (string.IsNullOrEmpty(authentication.Password))
            {
                GetDecryptedCredentialsFromHeader(Request, out string userName, out string password);
                authentication.UserName = userName;
                if (authentication.IsSAMLSSOEnabled)
                {
                    authentication.Guid = password;
                }
                else
                {
                    authentication.Password = password;
                }

                authentication.SkipCaptch = true;
            }
        }

        private static void GetDecryptedCredentialsFromHeader(HttpRequest request, out string userName, out string password)
        {
            string decryptedAuthorization;
            string authorization;
            GetHeaderValue(request, "Authorization", out authorization);
            authorization = authorization.Replace("basic ", "");
            var test1 = Convert.FromBase64String(authorization);
            var test2 = ASCIIEncoding.ASCII.GetString(test1);
            decryptedAuthorization = test2;
            userName = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(decryptedAuthorization.Split(':')[0]));
            password = RMCryptography.DecryptString(decryptedAuthorization.Split(':')[1]);
        }

        public static bool GetHeaderValue(HttpRequest request, string sHeaderName, out string headerValue)
        {
            var keyfound = request.Headers.TryGetValue(sHeaderName, out StringValues headerValues);
            if (keyfound) headerValue = headerValues.FirstOrDefault(); else headerValue = string.Empty;
            return keyfound;
        }

        private bool VerifySsoGuid(string UserName, string Guid)
        {
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                string strSQL = "SELECT USER_NAME FROM SSO_GUID WHERE USER_NAME=~USERNAME~ AND GUID = ~GUID~";
                dictParams.Add("USERNAME", UserName);
                dictParams.Add("GUID", Guid);
                using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, strSQL.ToString(), dictParams))
                {
                    return reader.Read();
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }


        /// <summary>
        /// Gets the lob list.
        /// </summary>
        /// <param name="sLangCode">Language Code.</param>
        /// <param name="clientId">Client Id.</param>
        /// <param name="hostEnvironment">host Environment.</param>
        private static XDocument GetSetCachingData(string sLangCode, int clientId, LocalCache localCache, IWebHostEnvironment hostEnvironment)
        {
            if (string.IsNullOrEmpty(sLangCode))
            {
                sLangCode = "1033";
            }

            string cacheKey = "MDIMenu_" + sLangCode + "_" + clientId;

            XDocument mdiMenu = localCache.GetMDIMenu(cacheKey, hostEnvironment.ContentRootPath);
            return mdiMenu;
        }
    }
}