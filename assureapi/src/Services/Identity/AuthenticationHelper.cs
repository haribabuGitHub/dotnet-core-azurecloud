// <copyright file="AuthenticationHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsAPI
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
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
    using Claims.JwtAuthenticator;
    using Claims.Models;
    using Claims.Security;
    using Claims.Security.Authentication;
    using Claims.Security.Encryption;
    using Claims.Security.RMApp;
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
        private readonly int clientId = default(int);
        private string SessionConnectionString { get => this.connectionStrings.SessionDataSource; }
        private readonly  ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        private const string DefaultZoneName = "Dashboard";

        /// <summary>
        /// AuthenticationHelper class constructor.
        /// </summary>
        /// <param name="clientId">clientId.</param>
        /// <param name="configuration">configuration.</param>
        /// <param name="connectionStrings">connectionStrings.</param>
        public AuthenticationHelper(int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.clientId = clientId;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        /// <summary>
        /// Checks whether SSO is enabled.
        /// </summary>
        /// <param name="authentication">authentication.</param>
        internal void IsSSOEnabled(Authentication authentication)
        {
            try
            {
                string query = "SELECT ENABLED FROM AUTH_PROVIDER WHERE ENABLED=1 AND AUTH_PROVIDER_TYPE_ID=3";
                authentication.IsSAMLSSOEnabled = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(SecurityConnectionString, query), this.clientId);

                if (authentication.IsSAMLSSOEnabled)
                {
                    this.GetExternalSSO(authentication);
                    this.SingleSignOnUser(authentication);
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Gets external SSO.
        /// </summary>
        /// <param name="authentication">authentication.</param>
        /// <param name="AuthProviderId">AuthProviderId.</param>
        /// <param name="IDPIssuer"IDPIssuer.></param>
        /// <exception cref="RMAppException">RMAppException exception.</exception>
        private void GetExternalSSO(Authentication authentication, int AuthProviderId = -5, string IDPIssuer = "")
        {
            try
            {
                SSOConfig objSSOConfig = new SSOConfig
                {
                    SSOConfigFields = new SSOConfigFields(),
                    list = new List<SSOConfigFields>()
                };
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT AUTH_PROVIDER_ID ProviderID,");
                sbSQL.Append("NAME DisplayName,");
                sbSQL.Append("ENABLED IsEnabled,");
                sbSQL.Append("INTERNAL_AUTH_ENABLED,");
                sbSQL.Append("IDP_URL IDPUrl,");
                sbSQL.Append("ap.SSO_PROTOCOL_TYPE_ID, ");
                sbSQL.Append("SSO_BINDING_TYPE_ID IDPUrl,");
                sbSQL.Append("ISSUER ISSUER,");
                sbSQL.Append("SSO_BT.BINDING_URI BINDING_URI, ");
                sbSQL.Append("USER_ATTRIBUTE_MAPPING UserAttribute,");
                sbSQL.Append("SSO_PT.PROTOCOL_TYPE_DESC SSOProtocolType,");
                sbSQL.Append("SSO_BT.BINDING_TYPE_DESC SSOBindingType, ");
                sbSQL.Append("ap.SSO_PROTOCOL_TYPE_ID SSO_PROTOCOL_TYPE_ID,");
                sbSQL.Append("ap.SSO_BINDING_TYPE_ID SSO_BINDING_TYPE_ID, ");
                sbSQL.Append("ap.CERTIFICATE_NAME CERTIFICATE_NAME, ");
                sbSQL.Append("ap.CERTIFICATE_PASSWORD CERTIFICATE_PASSWORD, ");
                sbSQL.Append("ap.ENABLE_SSO_LOGOUT ENABLE_SSO_LOGOUT, ");
                sbSQL.Append("ap.LOGOUT_URL SINGLE_LOGOUT_URL, ");
                sbSQL.Append("ap.SP_ISSUER SP_ISSUER ");
                sbSQL.Append("from auth_provider ap ");
                sbSQL.Append("inner join AUTH_PROVIDER_TYPE apt on ap.AUTH_PROVIDER_TYPE_ID = apt.AUTH_PROVIDER_TYPE_ID ");
                sbSQL.Append("inner join SSO_PROTOCOL_TYPE SSO_PT ");
                sbSQL.Append("on ap.SSO_PROTOCOL_TYPE_ID = SSO_PT.PROTOCOL_TYPE_ID ");
                sbSQL.Append("inner join SSO_BINDING_TYPE SSO_BT ");
                sbSQL.Append("on ap.SSO_BINDING_TYPE_ID = SSO_BT.BINDING_TYPE_ID ");

                sbSQL.Append("where AUTH_PROVIDER_TYPE_DESC = ~AUTH_PROVIDER_TYPE~ ");
                if (AuthProviderId >= 0)
                {
                    sbSQL.Append(" and AUTH_PROVIDER_ID = ~AUTH_PROVIDER_ID~");
                }
                if (!string.IsNullOrEmpty(IDPIssuer))
                {
                    sbSQL.Append(" and ISSUER = ~ISSUER~");
                }
                Dictionary<string, object> dictParams = new Dictionary<string, object>
                {
                    { "AUTH_PROVIDER_TYPE", "SSO" },
                    { "AUTH_PROVIDER_ID", AuthProviderId },
                    { "ISSUER", IDPIssuer }
                };

                using (DbReader reader = DbFactory.ExecuteReader(SecurityConnectionString, sbSQL.ToString(), dictParams))
                {
                    while (reader.Read())
                    {
                        objSSOConfig.SSOConfigFields = new SSOConfigFields();
                        objSSOConfig.IsEnabled = reader.GetBoolean("IsEnabled");
                        objSSOConfig.IsEnabledInternalAuth = reader.GetBoolean("INTERNAL_AUTH_ENABLED");
                        objSSOConfig.SSOConfigFields.EnableSingleLogout = reader.GetBoolean("ENABLE_SSO_LOGOUT");
                        objSSOConfig.SSOConfigFields.IdpDisplayName = reader.GetString("DisplayName");
                        objSSOConfig.SSOConfigFields.SingleLogOutUrl = reader.GetString("SINGLE_LOGOUT_URL");
                        objSSOConfig.SSOConfigFields.SPIssuer = reader.GetString("SP_ISSUER");
                        objSSOConfig.SSOConfigFields.CertificateName = reader.GetString("CERTIFICATE_NAME");
                        objSSOConfig.SSOConfigFields.CertificatePassword = reader.GetString("CERTIFICATE_PASSWORD");
                        objSSOConfig.SSOConfigFields.IdpURL = reader.GetString("IDPUrl");
                        objSSOConfig.SSOConfigFields.SSOProtocolName = reader.GetString("SSOProtocolType");
                        objSSOConfig.SSOConfigFields.SSOBindingName = reader.GetString("SSOBindingType");

                        //Type need to be changed to in in Modle Class.
                        objSSOConfig.SSOConfigFields.SSOProtocolId = reader.GetInt("SSO_PROTOCOL_TYPE_ID").ToString();
                        objSSOConfig.SSOConfigFields.SSOBindingId = reader.GetInt("SSO_BINDING_TYPE_ID").ToString();
                        objSSOConfig.SSOConfigFields.Issuer = reader.GetString("ISSUER");
                        objSSOConfig.SSOConfigFields.AuthProviderID = reader.GetInt("ProviderID");
                        objSSOConfig.SSOConfigFields.UserAttribute = reader.GetString("UserAttribute");
                        objSSOConfig.SSOConfigFields.SSOBindingURI = reader.GetString("BINDING_URI");
                        objSSOConfig.list.Add(objSSOConfig.SSOConfigFields);
                    }
                }

                this.GetSSOProtocolTypes(objSSOConfig);
                this.GetSSOBindingTypes(objSSOConfig);
                authentication.SSOConfig = objSSOConfig;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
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
            try
            {
                List<Zone> zones = new List<Zone>();
                this.Authenticate(authentication, false);
                if(authentication.IsAuthenticated)
                {
                    Zone zone;
                    List<DataSource> dataSources = this.GetDataSourceList(authentication);
                    authentication.DsnName = dataSources.First(x => x.DataSourceId.Equals(authentication.DsnId)).Name;
                    UserLogin userLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, this.configuration, this.connectionStrings);
                    string zoneName = GetUserPreferenceZone(userLogin);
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

        private void GetSSOProtocolTypes(SSOConfig ssoConfig)
        {
            try
            {
                SSOProtocolType objSSOProtocolType = null;
                List<SSOProtocolType> lstSSOProtocolType = new List<SSOProtocolType>();
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                StringBuilder strConnTypeBldr = new StringBuilder();
                strConnTypeBldr.Append("SELECT PROTOCOL_TYPE_ID,");
                strConnTypeBldr.Append("PROTOCOL_TYPE_DESC ");
                strConnTypeBldr.Append("FROM SSO_PROTOCOL_TYPE");
                using (DbReader objReader = DbFactory.ExecuteReader(SecurityConnectionString, strConnTypeBldr.ToString(), dictParams))
                {
                    while (objReader.Read())
                    {
                        objSSOProtocolType = new SSOProtocolType
                        {
                            Id = objReader.GetValue("PROTOCOL_TYPE_ID").ToString(),
                            Value = objReader.GetValue("PROTOCOL_TYPE_DESC").ToString()
                        };
                        lstSSOProtocolType.Add(objSSOProtocolType);
                    }
                }

                ssoConfig.SSOProtocolType = lstSSOProtocolType;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Authenticates the specified authentication.
        /// </summary>
        /// <param name="authentication">The authentication.</param>
        /// <returns></returns>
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

        private void GetSSOBindingTypes(SSOConfig ssoConfig)
        {
            try
            {
                SSOBindingType objSSOBindingType = null;
                List<SSOBindingType> lstSSOBindingType = new List<SSOBindingType>();
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                StringBuilder strConnTypeBldr = new StringBuilder();
                strConnTypeBldr.Append("SELECT BINDING_TYPE_ID,");
                strConnTypeBldr.Append("BINDING_TYPE_DESC ");
                strConnTypeBldr.Append("FROM SSO_BINDING_TYPE");
                using (DbReader objReader = DbFactory.ExecuteReader(SecurityConnectionString, strConnTypeBldr.ToString(), dictParams))
                {
                    while (objReader.Read())
                    {
                        objSSOBindingType = new SSOBindingType
                        {
                            Id = objReader.GetValue("BINDING_TYPE_ID").ToString(),
                            Value = objReader.GetValue("BINDING_TYPE_DESC").ToString()
                        };
                        lstSSOBindingType.Add(objSSOBindingType);
                    }
                }
                ssoConfig.SSOBindingType = lstSSOBindingType;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Get user full name
        /// </summary>
        /// <param name="authentication">The object authentication.</param>
        /// <returns>User name</returns>
        internal void GetUserFullName(Authentication authentication)
        {
            Dictionary<string, object> parms = new Dictionary<string, object>();
            try
            {
                authentication.FullName = string.Empty;
                parms.Add("USERID", authentication.AuthenticationId);
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT FIRST_NAME, LAST_NAME FROM USER_TABLE ")
                    .Append("WHERE USER_ID = ~USERID~");
                using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, sbSQL.ToString(), parms))
                {
                    if (reader.Read())
                    {
                        authentication.FullName = string.Format("{0} {1}", reader.GetString("FIRST_NAME"), reader.GetString("LAST_NAME")).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal void GetUserId(Authentication authentication)
        {
            try
            {
                Dictionary<string, string> parms = new Dictionary<string, string>
                {
                    { "LOGINNAME", authentication.UserName }
                };
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT DISTINCT USER_ID FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~LOGINNAME~");
                using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, sbSQL.ToString(), parms))
                {
                    if (reader.Read())
                    {
                        authentication.AuthenticationId = reader.GetInt("USER_ID");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal void CheckIsPasswordReset(Authentication authentication)
        {
            try
            {
                authentication.IsPasswordReset = false;
                Dictionary<string, string> parms = new Dictionary<string, string>
                {
                    { "LOGINNAME", authentication.UserName }
                };
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT DISTINCT IS_PWD_RESET FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~LOGINNAME~");
                using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, sbSQL.ToString(), parms))
                {
                    if (reader.Read())
                    {
                        authentication.IsPasswordReset = Conversion.ConvertObjToBool(reader["IS_PWD_RESET"].ToString(), authentication.ClientId);
                    }
                }
            }
            catch (Exception ex)
            {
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

        private List<string> GetCurrentUserSessions(Authentication authentication)
        {
            List<string> activeSessions = new List<string>();
            string query = "SELECT SID FROM SESSIONS JOIN JWT ON JWT.CLIENT_ID = SESSIONS.SID WHERE AUDIENCE = 'rmAUX' AND LOGIN_NAME = ~LOGIN_NAME~ AND DSNID = ~DSNID~";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "LOGIN_NAME", authentication.UserName },
                { "DSNID", authentication.DsnId }
            };
            using (DbReader reader = DbFactory.ExecuteReader(this.SessionConnectionString, query, parameters))
            {
                while (reader.Read())
                {
                    activeSessions.Add(reader.GetString("SID"));
                }
            }

            return activeSessions;
        }

        internal bool IsLicenceLimitPassed(Authentication authentication)
        {
            bool isLicenceLimitPassed = default(bool);
            bool isSingleSessionAllowedPerUser = default(bool);
            if (!IsInExtensionPeriod(authentication))
            {
                List<string> currentUserSessions = this.GetCurrentUserSessions(authentication);
                int concurrentUserCount = this.GetConcurrentUserCount(authentication.DsnId, authentication.ClientId, ref isSingleSessionAllowedPerUser);
                int namedUserCount = concurrentUserCount.Equals(-1) ? 0 : this.GetNamedUserCount(authentication.DsnId);
                bool isNameduser = default(bool);

                if(!ValidateNamedUser(namedUserCount, concurrentUserCount, authentication, isSingleSessionAllowedPerUser, currentUserSessions, out isNameduser))
                {
                    return false;
                }

                if (!concurrentUserCount.Equals(-1) && !isNameduser && !authentication.CanRemoveExistingSession)
                {
                    List<string> namedUsers = GetNamedUsers(authentication.DsnId);
                    List<string> activeUsers = this.GetActiveUsers(authentication);
                    int activeConcurrentUserCount = activeUsers.Count(x => !namedUsers.Contains(x));
                    if (activeConcurrentUserCount >= concurrentUserCount)
                    {
                        authentication.AuthenticationError = new ApiMessage
                        {
                            Type = MessageType.INFO,
                            Message = "AuthenticationError.CountExceeds.Error"
                        };
                        return isLicenceLimitPassed;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Validate Named User.
        /// </summary>
        /// <param name="namedUserCount"></param>
        /// <param name="concurrentUserCount"></param>
        /// <param name="authentication"></param>
        /// <param name="isSingleSessionAllowedPerUser"></param>
        /// <param name="currentUserSessions"></param>
        /// <param name="isNameduserb"></param>
        /// <returns></returns>
        private bool ValidateNamedUser(int namedUserCount, int concurrentUserCount, Authentication authentication, bool isSingleSessionAllowedPerUser, 
                                        List<string> currentUserSessions, out bool isNameduserb)
        {
            bool isNameduser = default(bool);
            isNameduserb = isNameduser;
            if (!namedUserCount.Equals(0))
            {
                isNameduser = IsNamedUser(authentication.UserName, authentication.DsnId);
                isNameduserb = isNameduser;
            }

            if ((isNameduser || (isSingleSessionAllowedPerUser && concurrentUserCount != 0)) && currentUserSessions.Count > 0)
            {
                if (authentication.CanRemoveExistingSession)
                {
                    currentUserSessions.ForEach(session =>
                    {
                        this.RemoveSession(this.SessionConnectionString, session, string.Empty);
                    });
                }
                else
                {
                    authentication.AuthenticationError = new ApiMessage
                    {
                        Type = MessageType.IGNORERROR,
                        Message = "AuthenticationError.SessionAlreadyExists"
                    };
                    return false;
                }
            }

            return true;
        }

        private List<string> GetActiveUsers(Authentication authentication)
        {
            List<string> activeUsers = new List<string>();
            string query = "SELECT LOGIN_NAME FROM SESSIONS JOIN JWT ON JWT.CLIENT_ID = SESSIONS.SID WHERE AUDIENCE = 'rmAUX' AND DSNID = ~DSNID~";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "DSNID", authentication.DsnId },
            };
            using (DbReader reader = DbFactory.ExecuteReader(this.SessionConnectionString, query, parameters))
            {
                while (reader.Read())
                {
                    activeUsers.Add(reader.GetString("LOGIN_NAME"));
                }
            }

            return activeUsers;
        }

        private List<string> GetNamedUsers(int dsnId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE DSNID = ~dsnId~ AND IS_NAMED_USER = -1";
            dictparams.Add("dsnId", dsnId);
            List<string> namedUsers = new List<string>();
            using (DbReader objReader = DbFactory.ExecuteReader(this.SecurityConnectionString , query, dictparams))
            {
                while (objReader.Read())
                {
                    namedUsers.Add(objReader.GetString("LOGIN_NAME"));
                }
            }

            return namedUsers;
        }

        private void RemoveSession(string sessionConnectionString, string session, string empty)
        {
            throw new NotImplementedException();
        }

        private bool IsNamedUser(string loginName, int dsnId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT IS_NAMED_USER FROM USER_DETAILS_TABLE where LOGIN_NAME = ~loginName~ AND DSNID = ~dsnId~";
            dictparams.Add("loginName", loginName);
            dictparams.Add("dsnId", dsnId);
            bool isNamedUser = default(bool);
            using (DbReader objReader = DbFactory.ExecuteReader(this.SecurityConnectionString, query, dictparams))
            {
                if (objReader.Read())
                {
                    isNamedUser = objReader.GetBoolean("IS_NAMED_USER");
                }
            }

            return isNamedUser;
        }

        private int GetNamedUserCount(int dsnId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT NAME_LICENSES FROM DATA_SOURCE_TABLE where DSNID = ~dsnId~";
            dictparams.Add("dsnId", dsnId);
            int allowedNamedUserCount = default(int);
            using (DbReader objReader = DbFactory.ExecuteReader(this.SecurityConnectionString, query, dictparams))
            {
                if (objReader.Read())
                {
                    allowedNamedUserCount = objReader.GetValue("NAME_LICENSES") is DBNull ? 0 : objReader.GetInt32("NAME_LICENSES");
                }
            }

            return allowedNamedUserCount;
        }

        private int GetConcurrentUserCount(int dsnId, int clientId, ref bool isSingleUserAllowedPerUser)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT NUM_LICENSES, SINGLE_SESSION_PER_USER FROM DATA_SOURCE_TABLE where DSNID = ~dsnId~";
            dictparams.Add("dsnId", dsnId);
            int allowedConcurrentUserCount = default(int);
            using (DbReader objReader = DbFactory.ExecuteReader(this.SecurityConnectionString, query, dictparams))
            {
                if (objReader.Read())
                {
                    allowedConcurrentUserCount = objReader.GetValue("NUM_LICENSES") is DBNull ? -1 : objReader.GetInt32("NUM_LICENSES");
                    isSingleUserAllowedPerUser = Conversion.ConvertObjToBool(objReader.GetValue("SINGLE_SESSION_PER_USER"), clientId);
                }
            }

            return allowedConcurrentUserCount;
        }

        private bool IsInExtensionPeriod(Authentication authentication)
        {
            string extensionDate = this.GetExtensionDate(authentication.DsnId);
            DateTime extendedDate = DateTime.MinValue;
            if (!string.IsNullOrEmpty(extensionDate))
            {
                DateTime.TryParseExact(RMCryptography.DecryptString(extensionDate), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out extendedDate);
            }

            return extendedDate > DateTime.Now.AddDays(-1);
        }

        private string GetExtensionDate(int dsnId)
        {
            string query = "SELECT EXPIRATION_DATE FROM DATA_SOURCE_TABLE WHERE DSNID = ~DSNID~";
            Dictionary<string, int> queryParameters = new Dictionary<string, int>
            {
                { "DSNID", dsnId }
            };
            string extendedDate = string.Empty;
            using (DbReader reader = DbFactory.ExecuteReader(this.SecurityConnectionString, query, queryParameters))
            {
                if (reader.Read())
                {
                    extendedDate = reader.GetString("EXPIRATION_DATE");
                }
            }

            return extendedDate;
        }

        internal string CreateUserToken(Authentication authentication)
        {
            try
            {
                bool blnIsAuthenticated = false;
                string strMessage = string.Empty;
                string email = string.Empty;
                string srmaconnstr = string.Empty;
                try
                {
                    if (authentication.IsSAMLSSOEnabled)//rupal:code starts for sso
                    {
                        if (VerifySsoGuid(authentication.UserName, authentication.Guid))
                        {
                            blnIsAuthenticated = MembershipProviderFactory.SingleSignOnUser(SecurityConnectionString, authentication.UserName, authentication.ClientId);
                        }
                        else
                        {
                            throw new RMAppException("A user session was not able to be established.");
                        }
                    }
                    else
                    {
                        blnIsAuthenticated = MembershipProviderFactory.AuthenticateUser(SecurityConnectionString, authentication.UserName, authentication.Password, out strMessage, authentication.ClientId);
                    }
                }
                catch
                {
                    throw new RMAppException("A user session was not able to be established.");
                }

                if (!blnIsAuthenticated)
                {
                    throw new RMAppException("A user session was not able to be established.");
                }

                string strSessionID = string.Empty;
                strSessionID = GetSessionDBID(authentication.UserName, authentication.DsnName, authentication.ClientId, ref email, ref srmaconnstr);
                string token = string.Empty;

                JwtRequirement oJwtRequirement = new JwtRequirement
                {
                    Session_Id = strSessionID,
                    Client_Id = authentication.ClientId.ToString(),
                    UserName = authentication.UserName,
                    DSN = authentication.DsnName,
                    Audience = string.IsNullOrEmpty(authentication.Audience) ? "rmAUX" : authentication.Audience
                };

                token = CreateJwt(oJwtRequirement);
                if (oJwtRequirement.Audience.Equals("rmAUX") && !string.IsNullOrEmpty(token))
                {
                    this.SaveUserPreference();
                }

                return token;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        private void SaveUserPreference()
        {
            throw new NotImplementedException();
        }

        private string CreateJwt(JwtRequirement oJwtRequirement)
        {
            try
            {
                Claims.JwtAuthenticator.RMJwtManager objRMJwtManager = new Claims.JwtAuthenticator.RMJwtManager(this.connectionStrings, configuration);
                oJwtRequirement.Audience = string.IsNullOrEmpty(oJwtRequirement.Audience) ? "rmAUX" : oJwtRequirement.Audience;
                return objRMJwtManager.CreateJwt(oJwtRequirement);
            }
            catch (Exception ex)
            {
                throw new RMAppException(Globalization.GetString("Lookup.GetLookUpData.Error"), ex);
            }
        }

        /// <summary>
        /// Gets the session dbid.
        /// </summary>
        /// <param name="strConnString">The string connection string.</param>
        /// <param name="sUserName">Name of the s user.</param>
        /// <param name="sDSN">The s DSN.</param>
        /// <param name="iClientId">The i client identifier.</param>
        /// <returns></returns>
        private string GetSessionDBID( string sUserName, string sDSN, int iClientId, ref string email, ref string srmaconnstr)
        {
            try
            {
                UserLogin objUserLogin = null;
                if (string.IsNullOrEmpty(sDSN))
                {
                    throw new RMAppException(Globalization.GetString("AuthenticationError.DSNNotFound"));
                }
                objUserLogin = new UserLogin(sUserName, sDSN, iClientId, configuration, connectionStrings);
                if ( objUserLogin?.LoginName == string.Empty || objUserLogin?.DatabaseId == 0)
                {
                    throw new RMAppException(Globalization.GetString("AuthenticationError.SessionEstablishedError"));
                }
                if (objUserLogin.objRiskmasterDatabase.Status && (objUserLogin.GroupId == 0 || !objUserLogin.IsAllowedEx(1)))
                {
                    throw new RMAppException(Globalization.GetString("LoginAdaptor.NoPermission", iClientId));
                }
                if (objUserLogin.PrivilegesExpire != DateTime.MinValue && objUserLogin.PrivilegesExpire < DateTime.Now)
                {
                    throw new RMAppException(Globalization.GetString("Login.AuthUser.ForcedPwdExpired", iClientId));
                }

                bool blnIsExpiredLogin = ValidateLoginPermission(objUserLogin);

                if (blnIsExpiredLogin)
                {
                    throw new RMAppException(Globalization.GetString("Login.AuthUser.DateTimeExpired", iClientId));
                }

                email = objUserLogin.objUser.Email;
                srmaconnstr = objUserLogin.objRiskmasterDatabase.ConnectionString;
                List<byte[]> arrSessionBinary = new List<byte[]>();
                //Removed BinaryFormatter serialize.
#pragma warning disable S1481
                UserLoginLimits objLimits = new UserLoginLimits(objUserLogin, iClientId);
#pragma warning restore S1481

                return RMSessionManager.CreateSession(connectionStrings.SessionDataSource, sUserName, arrSessionBinary, iClientId);
            }
            catch (RMAppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        /// <summary>
        /// Validates the login permission.
        /// </summary>
        /// <param name="objUserLogin">The object user login.</param>
        /// <returns></returns>
        private static bool ValidateLoginPermission(UserLogin objUserLogin)
        {
            try
            {
                string strCurrentTime = DateTime.Now.ToString("HHmmss");
                string strBeginTime = string.Empty, strEndTime = string.Empty;
                bool bSuccess = false;
                bool bDateTimeExpired = false;
                const string PERMITTED_TIME = "000000";

                switch (DateTime.Now.DayOfWeek)
                {
                case DayOfWeek.Sunday:
                    strBeginTime = objUserLogin.SunStart;
                    strEndTime = objUserLogin.SunEnd;
                    break;
                case DayOfWeek.Monday:
                    strBeginTime = objUserLogin.MonStart;
                    strEndTime = objUserLogin.MonEnd;
                    break;
                case DayOfWeek.Tuesday:
                    strBeginTime = objUserLogin.TueStart;
                    strEndTime = objUserLogin.TueEnd;
                    break;
                case DayOfWeek.Wednesday:
                    strBeginTime = objUserLogin.WedStart;
                    strEndTime = objUserLogin.WedEnd;
                    break;
                case DayOfWeek.Thursday:
                    strBeginTime = objUserLogin.ThuStart;
                    strEndTime = objUserLogin.ThuEnd;
                    break;
                case DayOfWeek.Friday:
                    strBeginTime = objUserLogin.FriStart;
                    strEndTime = objUserLogin.FriEnd;
                    break;
                case DayOfWeek.Saturday:
                    strBeginTime = objUserLogin.SatStart;
                    strEndTime = objUserLogin.SatEnd;
                    break;
                }

                if (!strBeginTime.Equals(PERMITTED_TIME) || !strEndTime.Equals(PERMITTED_TIME))
                {
                    if (strEndTime.Equals(PERMITTED_TIME))
                    {
                        if (Conversion.CastToType<long>(strCurrentTime, out bSuccess) < Conversion.CastToType<long>(strBeginTime, out bSuccess))
                        {
                            bDateTimeExpired = true;
                        }//if
                    }//if
                    else if ((Conversion.CastToType<long>(strCurrentTime, out bSuccess) < Conversion.CastToType<long>(strBeginTime, out bSuccess)) || (Conversion.CastToType<long>(strCurrentTime, out bSuccess) > Conversion.CastToType<long>(strEndTime, out bSuccess)))
                    {
                        bDateTimeExpired = true;
                    }//else if
                }//if

                return bDateTimeExpired;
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

        internal bool LoadUserFromToken(string token)
        {
             throw new NotImplementedException();
        }

#pragma warning disable CA1416
        internal static Captcha GetCaptchaInformation()
        {
            Captcha captchaObj = new Captcha();
            Bitmap bmap = new Bitmap(95, 50);
            Graphics grfs = Graphics.FromImage(bmap);
            grfs.Clear(Color.White);
            Random rnd = new Random();
            grfs.DrawLine(Pens.Black, rnd.Next(0, 30), rnd.Next(10, 30), rnd.Next(0, 100), rnd.Next(0, 40));
            grfs.DrawRectangle(Pens.Blue, rnd.Next(0, 15), rnd.Next(0, 15), rnd.Next(25, 90), rnd.Next(20, 45));
            grfs.DrawLine(Pens.Red, rnd.Next(0, 30), rnd.Next(10, 30), rnd.Next(0, 100), rnd.Next(0, 25));
            string str = string.Format("{0:X}", rnd.Next(100000, 999999));

            captchaObj.Info = RMCryptography.EncryptString(str);
            captchaObj.ShowCaptcha = true;
            Font fnt = new Font("Arial", 15, FontStyle.Bold);
            grfs.DrawString(str, fnt, Brushes.Black, rnd.Next(0, 20), rnd.Next(0, 20));
            using (MemoryStream msimage = new MemoryStream())
            {
                bmap.Save(msimage, System.Drawing.Imaging.ImageFormat.Gif);
                Byte[] bytes = msimage.ToArray();
                captchaObj.CaptchaImg = "data:image/jpeg;base64," + Convert.ToBase64String(bytes);
            }

            return captchaObj;
        }
#pragma warning restore CA1416
    }
}