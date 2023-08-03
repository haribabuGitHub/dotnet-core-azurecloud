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
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.JwtAuthenticator;
using Claims.Models;
using Claims.Security;
using Claims.Security.Authentication;
using Claims.Security.Encryption;
using Claims.Security.RMApp;
using ClaimsAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;

namespace ClaimsAPI
{
    internal class AuthenticationHelper
    {
        private string securityConnectionString { get => this.connectionStrings.RMXSecurity; }
        private string viewConnectionString { get => this.connectionStrings.ViewDataSource; }
        private int clientId = default(int);
        private string sessionConnectionString { get => this.connectionStrings.SessionDataSource; }
        private string rsaKeyConnection = string.Empty;
        private readonly  ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        private const string DefaultZoneName = "Dashboard";
        public AuthenticationHelper(int clientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.clientId = clientId;
            this.connectionStrings = connectionStrings;
            this.configuration = configuration;
        }

        internal void IsSSOEnabled(Authentication authentication)
        {
            try
            {
                string query = "SELECT ENABLED FROM AUTH_PROVIDER WHERE ENABLED=1 AND AUTH_PROVIDER_TYPE_ID=3";
                authentication.IsSAMLSSOEnabled = Conversion.ConvertObjToBool(DbFactory.ExecuteScalar(securityConnectionString, query), this.clientId);

                if (authentication.IsSAMLSSOEnabled)
                {
                    this.GetExternalSSO(authentication);
                    this.SingleSignOnUser(authentication);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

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

        private void GetExternalSSO(Authentication authentication, int AuthProviderId = -5, string IDPIssuer = "")
        {
            try
            {
                SSOConfig objSSOConfig = new SSOConfig();
                objSSOConfig.SSOConfigFields = new SSOConfigFields();
                objSSOConfig.list = new List<SSOConfigFields>();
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
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                dictParams.Add("AUTH_PROVIDER_TYPE", "SSO");
                dictParams.Add("AUTH_PROVIDER_ID", AuthProviderId);
                dictParams.Add("ISSUER", IDPIssuer);

                using (DbReader reader = DbFactory.ExecuteReader(securityConnectionString, sbSQL.ToString(), dictParams))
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

                        // TODO: Type need to be changed to in in Modle Class.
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
        private static bool CheckZone(XDocument mdiMenu, string zoneName, string attributeValue)
        {
            try
            {
                string appendQuery = string.Empty;
                XElement XEObjParent, XEObjChild;

                IEnumerable<XElement> query = from c in mdiMenu.Descendants()
                                              where c.Attribute("zone") != null && c.Attribute("zone").Value.ToLower() == zoneName
                                              select c;
                XEObjParent = query.FirstOrDefault();

                if (XEObjParent != null)
                {
                    query = from d in XEObjParent.Descendants()
                            where d.Attribute("zone") != null && d.Attribute("visible").Value.ToLower() != attributeValue
                            select d;
                    XEObjChild = query.FirstOrDefault();
                    return XEObjChild != null;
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

        private static bool PolicyReportPermission(UserLogin userLogin)
        {
            //try
            //{
            //    Helper.Persmission.IsEnhPolEnabled(userLogin);
            //    bool isPCEnhPolEnabled = Helper.Persmission.isPCPolEnhEnabled;
            //    bool isWCEnhPolEnabled = Helper.Persmission.isWCPolEnhEnabled;
            //    bool isGLEnhPolEnabled = Helper.Persmission.isGLPolEnhEnabled;
            //    bool isALEnhPolEnabled = Helper.Persmission.isALPolEnhEnabled;
            //    bool isGLEnhPolAllowed = userLogin.IsAllowedEx(23000);
            //    bool isALEnhPolAllowed = userLogin.IsAllowedEx(26000);
            //    bool isPCEnhPolAllowed = userLogin.IsAllowedEx(42000);
            //    bool isWCEnhPolAllowed = userLogin.IsAllowedEx(25000);
            //    bool isSortMasterEnabled = userLogin.IsAllowedEx(25000);
            //    bool isStandardReportEnabled = userLogin.IsAllowedEx(300000);

            //    if ((isPCEnhPolEnabled && isPCEnhPolAllowed)
            //        || (isWCEnhPolEnabled && isWCEnhPolAllowed)
            //        || (isALEnhPolAllowed && isALEnhPolEnabled)
            //        || (isGLEnhPolAllowed && isGLEnhPolEnabled)
            //        || isSortMasterEnabled || isStandardReportEnabled)
            //    {
            //        return true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw new RMAppException(ex.Message);
            //}

            return false;
        }
        internal string GetUserPreferenceZone(UserLogin userLogin)
        {
            XmlDocument userPrefXML = null;
            string zoneName = DefaultZoneName;
            string sql = string.Empty;
            string xml = string.Empty;
            XmlElement xmlElem = null;
            XmlDocument prefXml = null;
            XmlElement xmlNewElem = null;
            DbConnection dbConn = null;
            DbCommand dbCommand = null;
            int tempUserId = 0;
            try
            {
                prefXml = new XmlDocument();
                dbConn = DbFactory.GetDbConnection(userLogin.objRiskmasterDatabase.ConnectionString);
                dbConn.Open();
                dbCommand = dbConn.CreateCommand();
                xml = GetUserPrefXml(userLogin.objRiskmasterDatabase.ConnectionString, userLogin.UserId, out tempUserId);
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

                if (xml != string.Empty)
                {
                    xmlElem = (XmlElement)prefXml.SelectSingleNode("//UserPrefZone");
                    if (xmlElem != null)
                    {
                        zoneName = xmlElem.GetAttribute("value");
                        xmlElem.SetAttribute("value", zoneName);
                    }
                    else
                    {
                        xmlElem = (XmlElement)prefXml.SelectSingleNode("setting");
                        xmlNewElem = (XmlElement)prefXml.ImportNode(GetNewElement("UserPrefZone"), true);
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
                throw ex;
            }

            return zoneName;
        }
        private void CreateUserPreferXML(XmlDocument userPrefXML)
        {
            XmlElement tempNode = null;
            XmlElement parentNode = null;
            try
            {
                // Create setting node if Not present.
                tempNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                if (tempNode == null)
                {
                    tempNode = userPrefXML.CreateElement("setting");
                    userPrefXML.AppendChild(tempNode);
                }

                tempNode = (XmlElement)userPrefXML.SelectSingleNode("//UserPrefZone");
                if (tempNode == null)
                {
                    parentNode = (XmlElement)userPrefXML.SelectSingleNode("/setting");
                    tempNode = userPrefXML.CreateElement("UserPrefZone");
                    tempNode.SetAttribute("value", DefaultZoneName);
                    parentNode.AppendChild(tempNode);
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                tempNode = null;
                parentNode = null;
            }
        }
        private XmlElement GetNewElement(string nodeName)
        {
            XmlDocument xmlDoc = new XmlDocument();
            return xmlDoc.CreateElement(nodeName);
        }
        private void UpdateUserPrefXML(string connstring, long userID, string xml)
        {
            try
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
            catch
            {
                throw;
            }
        }
        private void InsertUserPrefXML(string connstring, string xml, long userID)
        {
            try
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
            catch
            {
                throw;
            }
        }
        private string GetUserPrefXml(string connectionstring, long userID, out int tempUserId)
        {
            string xml = string.Empty;
            int userId = 0;
            try
            {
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
            catch
            {
                throw;
            }
        }
        internal  List<Zone> GetZones(Authentication authentication)
        {
            try
            {
                StringBuilder strSQL = new StringBuilder();
                List<Zone> zones = new List<Zone>();
                Zone zone = new Zone();
                List<DataSource> dataSources = this.GetDataSourceList(authentication);
                authentication.DsnName = dataSources.First(x => x.DataSourceId.Equals(authentication.DsnId)).Name;
                UserLogin userLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, this.configuration, this.connectionStrings);
                string zoneName = GetUserPreferenceZone(userLogin);
                //if (true)
                {
                    zone = new Zone();
                    zone.Name = "Dashboard";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
                }

                //if (!CheckZone(menu, "document", "false"))
                {
                    zone = new Zone();
                    zone.Name = "Claims";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
                }

                //if (!CheckZone(menu, "maintenance", "false"))
                {
                    zone = new Zone();
                    zone.Name = "Maintenance";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
                }

                //if (userLogin.IsAllowedEx(100000) || PolicyReportPermission(userLogin))
                {
                    zone = new Zone();
                    zone.Name = "Utilities";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
                }

                //if (userLogin.IsAllowedEx(400000))
                {
                    zone = new Zone();
                    zone.Name = "Configuration Manager";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
                }

                //if (!CheckZone(menu, "security", "false"))
                {
                    zone = new Zone();
                    zone.Name = "Security";
                    zone.IsSelected = zone.Name.Equals(zoneName, StringComparison.InvariantCultureIgnoreCase);
                    zones.Add(zone);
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
        internal List<View> GetUserViews(Authentication authentication)
        {
            try
            {
                StringBuilder strSQL = new StringBuilder();
                int userId = 0;
                int groupId = 0;

                UserLogin objUserLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, this.configuration, this.connectionStrings);
                List<DataSource> dataSources = this.GetDataSourceList(authentication);
                authentication.DsnName = dataSources.First(x => x.DataSourceId.Equals(authentication.DsnId)).Name; // if can pass DB name in param, as we have on UX side, why extra call. 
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

                Dictionary<string, int> userViews = new Dictionary<string, int>();
                Dictionary<string, object> paramenters = new Dictionary<string, object>();
                paramenters.Add("USERID", userId);
                paramenters.Add("GROUPID", groupId);
                paramenters.Add("DSNID", authentication.DsnId);
                List<View> views = new List<View>();
                View view = new View();
                using (DbReader reader = DbFactory.ExecuteReader(this.viewConnectionString, strSQL.ToString(), paramenters))
                {
                    while (reader.Read())
                    {
                        view = new View();
                        view.Name = reader.GetString("VIEW_NAME");
                        view.ViewId = reader.GetInt("VIEW_ID");
                        views.Add(view);
                    }
                }

                if (!views.Count.Equals(default(int)))
                {
                    view = views.FirstOrDefault(x => x.ViewId.Equals(GetSelectedView(authentication.AuthenticationId, authentication.DsnId, authentication.ClientId)));
                    if (!object.ReferenceEquals(view, null))
                    {
                        view.IsSelected = true;
                    }
                }

                objUserLogin = null;
                return views;
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }
        
        private int? GetSelectedView(int userId, int dsnId, int clientId)
        {
            int? selectedViewId = default(int?);
            bool isSuccess = default(bool);
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
            query.Append("SELECT CONFIG_VALUE FROM USER_PREFERENCES JOIN CONFIGURATION ON CONFIGURATION.CONFIG_ID = USER_PREFERENCES.CONFIG_ID")
                .Append(" WHERE USER_ID = ~USERID~ AND CONFIG_KEY = 'VIEWID' AND DSN_ID = ~DSNID~");
            queryParamenters.Add("USERID", userId);
            queryParamenters.Add("DSNID", dsnId);

            using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString , query.ToString(), queryParamenters))
            {
                if (reader.Read())
                {
                    selectedViewId = Conversion.CastToType<int>(reader.GetString("CONFIG_VALUE"), out isSuccess);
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
                using (DbReader objReader = DbFactory.ExecuteReader(securityConnectionString, strConnTypeBldr.ToString(), dictParams))
                {
                    while (objReader.Read())
                    {
                        objSSOProtocolType = new SSOProtocolType();
                        objSSOProtocolType.Id = objReader.GetValue("PROTOCOL_TYPE_ID").ToString();
                        objSSOProtocolType.Value = objReader.GetValue("PROTOCOL_TYPE_DESC").ToString();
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
                    if (VerifySsoGuid(authentication.UserName, authentication.Guid, authentication.ClientId))
                    {
                        authentication.IsAuthenticated = MembershipProviderFactory.SingleSignOnUser(this.securityConnectionString, authentication.UserName, authentication.ClientId);
                    }
                    else
                    {
                        strMessage = "Incorrect user name and password.";
                        authentication.IsAuthenticated = false;
                    }
                }
                else
                {
                    authentication.IsAuthenticated = MembershipProviderFactory.AuthenticateUser(this.securityConnectionString, authentication.UserName, authentication.Password, out strMessage, authentication.ClientId);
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
                using (DbReader objReader = DbFactory.ExecuteReader(securityConnectionString, strConnTypeBldr.ToString(), dictParams))
                {
                    while (objReader.Read())
                    {
                        objSSOBindingType = new SSOBindingType();
                        objSSOBindingType.Id = objReader.GetValue("BINDING_TYPE_ID").ToString();
                        objSSOBindingType.Value = objReader.GetValue("BINDING_TYPE_DESC").ToString();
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
                using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, sbSQL.ToString(), parms))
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
                Dictionary<string, string> parms = new Dictionary<string, string>();
                parms.Add("LOGINNAME", authentication.UserName);
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT DISTINCT USER_ID FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~LOGINNAME~");
                using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, sbSQL.ToString(), parms))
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
                Dictionary<string, string> parms = new Dictionary<string, string>();
                parms.Add("LOGINNAME", authentication.UserName);
                StringBuilder sbSQL = new StringBuilder();
                sbSQL.Append("SELECT DISTINCT IS_PWD_RESET FROM USER_DETAILS_TABLE WHERE LOGIN_NAME=~LOGINNAME~");
                using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, sbSQL.ToString(), parms))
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

                //this.Authenticate(authentication, false); //deb
                //if (authentication.IsAuthenticated)//deb
                {
                    DataSource dataSource = new DataSource();
                    Dictionary<string, object> dictParams = new Dictionary<string, object>();
                    StringBuilder strSQL = new StringBuilder();

                    strSQL.Append("SELECT DATA_SOURCE_TABLE.DSN, DATA_SOURCE_TABLE.DSNID ");
                    strSQL.Append("FROM USER_DETAILS_TABLE, DATA_SOURCE_TABLE ");
                    strSQL.Append("WHERE USER_DETAILS_TABLE.DSNID=DATA_SOURCE_TABLE.DSNID ");
                    strSQL.AppendFormat("AND USER_DETAILS_TABLE.LOGIN_NAME={0} ", "~USERNAME~");
                    strSQL.Append("ORDER BY DATA_SOURCE_TABLE.DSN");

                    dictParams.Add("USERNAME", authentication.UserName);

                    using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, strSQL.ToString(), dictParams))
                    {
                        while (reader.Read())
                        {
                            dataSource = new DataSource();
                            dataSource.Name = reader["DSN"].ToString();
                            dataSource.DataSourceId = reader.GetInt32("DSNID");
                            dataSources.Add(dataSource);
                        }
                    }

                    if (!dataSources.Count.Equals(default(int)))
                    {
                        dataSource = dataSources.FirstOrDefault(x => x.DataSourceId.Equals(GetSelectedDsn(authentication.AuthenticationId)));
                        if (!object.ReferenceEquals(dataSource, null))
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
            bool isSuccess = default(bool);
            StringBuilder query = new StringBuilder();
            Dictionary<string, object> queryParamenters = new Dictionary<string, object>();
            query.Append("SELECT CONFIG_VALUE FROM USER_PREFERENCES JOIN CONFIGURATION ON CONFIGURATION.CONFIG_ID = USER_PREFERENCES.CONFIG_ID")
                .Append(" WHERE USER_ID = ~USERID~ AND CONFIG_KEY = 'DSNID' AND (DSN_ID <> 0 AND DSN_ID IS NOT NULL)");
            queryParamenters.Add("USERID", userId);

            using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, query.ToString(), queryParamenters))
            {
                if (reader.Read())
                {
                    selectedDSNId = Conversion.CastToType<int>(reader.GetString("CONFIG_VALUE"), out isSuccess);
                }
            }

            return selectedDSNId;
        }

        internal void EncryptAuthentication(Authentication authentication)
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
                authentication.IsAuthenticated = MembershipProviderFactory.SingleSignOnUser(this.securityConnectionString, strDecodedUserName, authentication.ClientId);
            }
            catch (Exception ex)
            {
                throw new RMAppException(ex.Message);
            }
        }

        internal void GetPasswordAndGUID(Authentication authentication, HttpRequest Request)
        {
            if (string.IsNullOrEmpty(authentication.Password))
            {
                string userName = string.Empty;
                string password = string.Empty;
                GetDecryptedCredentialsFromHeader(Request, out userName, out password);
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

        private void GetDecryptedCredentialsFromHeader(HttpRequest request, out string userName, out string password)
        {
            string authorization = string.Empty;
            string decryptedAuthorization = string.Empty;
            GetHeaderValue(request, "Authorization", out authorization);
            authorization = authorization.Replace("basic ", "");
            decryptedAuthorization = ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(authorization));
            userName = RMCryptography.DecryptString(decryptedAuthorization.Split(':')[0]);
            password = RMCryptography.DecryptString(decryptedAuthorization.Split(':')[1]);
        }

        public static bool GetHeaderValue(HttpRequest request, string sHeaderName, out string headerValue)
        {
            var keyfound = request.Headers.TryGetValue(sHeaderName, out StringValues headerValues);
            if (keyfound) headerValue = headerValues.FirstOrDefault(); else headerValue = string.Empty;
            return keyfound;
        }

        private bool VerifySsoGuid(string UserName, string Guid, int ClientId)
        {
            try
            {
                Dictionary<string, object> dictParams = new Dictionary<string, object>();
                string strSQL = "SELECT USER_NAME FROM SSO_GUID WHERE USER_NAME=~USERNAME~ AND GUID = ~GUID~";
                dictParams.Add("USERNAME", UserName);
                dictParams.Add("GUID", Guid);
                using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, strSQL.ToString(), dictParams))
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
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("LOGIN_NAME", authentication.UserName);
            parameters.Add("DSNID", authentication.DsnId);
            using (DbReader reader = DbFactory.ExecuteReader(this.sessionConnectionString, query, parameters))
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
                int namedUserCount = concurrentUserCount.Equals(-1) ? 0 : this.GetNamedUserCount(authentication.DsnId, authentication.ClientId);
                bool isNameduser = default(bool);

                if(!ValidateNamedUser(namedUserCount, concurrentUserCount, authentication, isSingleSessionAllowedPerUser, currentUserSessions, out isNameduser))
                {
                    return false;
                }

                if (!concurrentUserCount.Equals(-1) && !isNameduser && !authentication.CanRemoveExistingSession)
                {
                    List<string> namedUsers = GetNamedUsers(authentication.DsnId, authentication.ClientId);
                    List<string> activeUsers = this.GetActiveUsers(authentication);
                    int activeConcurrentUserCount = activeUsers.Where(x => !namedUsers.Contains(x)).Count();
                    if (activeConcurrentUserCount >= concurrentUserCount)
                    {
                        authentication.AuthenticationError = new ApiMessage();
                        authentication.AuthenticationError.Type = MessageType.INFO;
                        authentication.AuthenticationError.Message = "AuthenticationError.CountExceeds.Error";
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
                isNameduser = IsNamedUser(authentication.UserName, authentication.DsnId, authentication.ClientId);
                isNameduserb = isNameduser;
            }

            if (isNameduser || (isSingleSessionAllowedPerUser && concurrentUserCount != 0))
            {
                if (currentUserSessions.Count > 0)
                {
                    if (authentication.CanRemoveExistingSession)
                    {
                        currentUserSessions.ForEach(session =>
                        {
                            this.RemoveSession(this.sessionConnectionString, session, string.Empty);
                        });
                    }
                    else
                    {
                        authentication.AuthenticationError = new ApiMessage();
                        authentication.AuthenticationError.Type = MessageType.IGNORERROR;
                        authentication.AuthenticationError.Message = "AuthenticationError.SessionAlreadyExists";
                        return false;
                    }
                }
            }

            return true;
        }

        private List<string> GetActiveUsers(Authentication authentication)
        {
            List<string> activeUsers = new List<string>();
            string query = "SELECT LOGIN_NAME FROM SESSIONS JOIN JWT ON JWT.CLIENT_ID = SESSIONS.SID WHERE AUDIENCE = 'rmAUX' AND DSNID = ~DSNID~";
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("DSNID", authentication.DsnId);
            using (DbReader reader = DbFactory.ExecuteReader(this.sessionConnectionString, query, parameters))
            {
                while (reader.Read())
                {
                    activeUsers.Add(reader.GetString("LOGIN_NAME"));
                }
            }

            return activeUsers;
        }

        private List<string> GetNamedUsers(int dsnId, int clientId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE DSNID = ~dsnId~ AND IS_NAMED_USER = -1";
            dictparams.Add("dsnId", dsnId);
            List<string> namedUsers = new List<string>();
            using (DbReader objReader = DbFactory.ExecuteReader(this.securityConnectionString , query, dictparams))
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
            //Dictionary<string, object> dictparams = new Dictionary<string, object>();
            //string query = "SELECT IS_NAMED_USER FROM USER_DETAILS_TABLE where LOGIN_NAME = ~loginName~ AND DSNID = ~dsnId~";
            //dictparams.Add("loginName", loginName);
            //dictparams.Add("dsnId", dsnId);
            //bool isNamedUser = default(bool);
            //using (DbReader objReader = DbFactory.ExecuteReader(this.securityConnectionString, query, dictparams))
            //{
            //    if (objReader.Read())
            //    {
            //        isNamedUser = objReader.GetBoolean("IS_NAMED_USER");
            //    }
            //}
        }

        private bool IsNamedUser(string loginName, int dsnId, int clientId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT IS_NAMED_USER FROM USER_DETAILS_TABLE where LOGIN_NAME = ~loginName~ AND DSNID = ~dsnId~";
            dictparams.Add("loginName", loginName);
            dictparams.Add("dsnId", dsnId);
            bool isNamedUser = default(bool);
            using (DbReader objReader = DbFactory.ExecuteReader(this.securityConnectionString, query, dictparams))
            {
                if (objReader.Read())
                {
                    isNamedUser = objReader.GetBoolean("IS_NAMED_USER");
                }
            }

            return isNamedUser;
        }

        private int GetNamedUserCount(int dsnId, int clientId)
        {
            Dictionary<string, object> dictparams = new Dictionary<string, object>();
            string query = "SELECT NAME_LICENSES FROM DATA_SOURCE_TABLE where DSNID = ~dsnId~";
            dictparams.Add("dsnId", dsnId);
            int allowedNamedUserCount = default(int);
            using (DbReader objReader = DbFactory.ExecuteReader(this.securityConnectionString, query, dictparams))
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
            using (DbReader objReader = DbFactory.ExecuteReader(this.securityConnectionString, query, dictparams))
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
            string extensionDate = this.GetExtensionDate(authentication.ClientId, authentication.DsnId);
            DateTime extendedDate = DateTime.MinValue;
            if (!string.IsNullOrEmpty(extensionDate))
            {
                DateTime.TryParseExact(RMCryptography.DecryptString(extensionDate), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out extendedDate);
            }

            return extendedDate > DateTime.Now.AddDays(-1);
        }

        private string GetExtensionDate(int clientId, int dsnId)
        {
            string query = "SELECT EXPIRATION_DATE FROM DATA_SOURCE_TABLE WHERE DSNID = ~DSNID~";
            Dictionary<string, int> queryParameters = new Dictionary<string, int>();
            queryParameters.Add("DSNID", dsnId);
            string extendedDate = string.Empty;
            using (DbReader reader = DbFactory.ExecuteReader(this.securityConnectionString, query, queryParameters))
            {
                if (reader.Read())
                {
                    extendedDate = reader.GetString("EXPIRATION_DATE");
                }
            }

            return extendedDate;
        }

        // TODO: Need to be done once settings lib is converted.
        //internal bool ValidateAccessMaintMode(Authentication authentication, string unAuthUserMsg)
        //{
        //    int iUserId = 0;
        //    int iGroupId = 0;
        //    SysSettings objSettings = null;
        //    UserLogin objUserLogin = null;
        //    try
        //    {
        //        objUserLogin = new UserLogin(authentication.UserName, authentication.DsnName, authentication.ClientId, );
        //        objSettings = new SysSettings(objUserLogin.objRiskmasterDatabase.ConnectionString, authentication.ClientId, true);
        //        if (objUserLogin.objRiskmasterDatabase.Status)
        //        {
        //            if (objUserLogin.GroupId == 0 || !objUserLogin.IsAllowedEx(1))
        //            {
        //                throw new RMAppException(Globalization.GetString("LoginAdaptor.NoPermission", authentication.ClientId));
        //            }
        //        }
        //        if (objSettings.MaintainanceMode)
        //        {
        //            iUserId = objUserLogin.GetUserIdAndGroupId(authentication.UserName, authentication.DsnName, out iGroupId);
        //            bool isValidUser = objSettings.ValidateAccessOnMaintMode(iUserId, iGroupId);
        //            unAuthUserMsg = !isValidUser ? objSettings.UnAuthUserMsg : string.Empty;
        //            return isValidUser;
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new RMAppException(ex.Message);
        //    }
        //}

        internal string CreateUserToken(Authentication authentication)
        {
            try
            {
                bool blnIsAuthenticated = false;
                string strMessage = string.Empty;
                try
                {
                    if (authentication.IsSAMLSSOEnabled)//rupal:code starts for sso
                    {
                        if (VerifySsoGuid(authentication.UserName, authentication.Guid, authentication.ClientId))
                        {
                            blnIsAuthenticated = MembershipProviderFactory.SingleSignOnUser(securityConnectionString, authentication.UserName, authentication.ClientId);
                        }
                        else
                        {
                            throw new RMAppException("A user session was not able to be established.");
                        }
                    }
                    else
                    {
                        blnIsAuthenticated = MembershipProviderFactory.AuthenticateUser(securityConnectionString, authentication.UserName, authentication.Password, out strMessage, authentication.ClientId);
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
                //strSessionID = GetSessionDBID(authentication.UserName, authentication.DsnName, authentication.ClientId);
                string token = string.Empty;

                if (blnIsAuthenticated)
                {
                    JwtRequirement oJwtRequirement = new JwtRequirement();
                    oJwtRequirement.Session_Id = strSessionID;
                    oJwtRequirement.Client_Id = authentication.ClientId.ToString();
                    oJwtRequirement.UserName = authentication.UserName;
                    oJwtRequirement.DSN = authentication.DsnName;
                    oJwtRequirement.Audience = string.IsNullOrEmpty(authentication.Audience) ? "rmAUX" : authentication.Audience;
                    token = CreateJwt(oJwtRequirement);
                    if (oJwtRequirement.Audience.Equals("rmAUX") && !string.IsNullOrEmpty(token))
                    {
                        //this.SaveUserPreference();
                    }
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

        //private string GetSessionDBID(string sUserName, string sDSN, int iClientId)
        //{
        //    try
        //    {
        //        UserLogin objUserLogin = null;
        //        if (string.IsNullOrEmpty(sDSN))
        //        {
        //            throw new Exception("An existing DSN was not found for the specified user");
        //        }

        //        objUserLogin = new UserLogin(sUserName, sDSN, iClientId, this.securityConnectionString);
        //        if (objUserLogin == null || objUserLogin.LoginName == string.Empty || objUserLogin.DatabaseId == 0)
        //        {
        //            throw new Exception("A user session was not able to be established.");
        //        }

        //        if (objUserLogin.objRiskmasterDatabase.Status)
        //        {
        //            if (objUserLogin.GroupId == 0 || !objUserLogin.IsAllowedEx(1))
        //            {
        //                throw new RMAppException(Globalization.GetString("LoginAdaptor.NoPermission", iClientId));
        //            }
        //        }

        //        if (objUserLogin.PrivilegesExpire != DateTime.MinValue && objUserLogin.PrivilegesExpire < DateTime.Now)
        //        {
        //            //RMException theFault = new RMException();
        //            //theFault.Errors = formatOutputXML(null, false, systemErrors, iClientId);
        //            //throw new FaultException<RMException>(theFault, new FaultReason(Globalization.GetString("Login.AuthUser.ForcedPwdExpired", iClientId)), new FaultCode("Sender"));
        //        }

        //        bool blnIsExpiredLogin = ValidateLoginPermission(objUserLogin);

        //        if (blnIsExpiredLogin)
        //        {
        //            throw new RMAppException(Globalization.GetString("Login.AuthUser.DateTimeExpired", iClientId));
        //        }

        //        List<byte[]> arrSessionBinary = new List<byte[]>();

        //        arrSessionBinary.Add(Utilities.BinarySerialize(objUserLogin));

        //        UserLoginLimits objLimits = new UserLoginLimits(objUserLogin, iClientId);

        //        arrSessionBinary.Add(Utilities.BinarySerialize(objLimits));

        //        return RMSessionManager.CreateSession(this.sessionConnectionString, sUserName, arrSessionBinary, iClientId);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new RMAppException(ex.Message);
        //    }
        //}

        private bool ValidateLoginPermission(UserLogin objUserLogin)
        {
            return true;
        }

        internal bool LoadUserFromToken(string token)
        {
            Claims.JwtAuthenticator.RMJwtManager objRMJwtManager = new Claims.JwtAuthenticator.RMJwtManager(this.connectionStrings, configuration);
            if (objRMJwtManager.TryGetUserDataFromJwt(token, this.clientId, out string userName, out string dsnName))
            {
                UserLogin userLogin = new UserLogin(userName, dsnName, this.clientId, this.configuration, this.connectionStrings);
                return true;
            }

            return false;
        }

    }
}