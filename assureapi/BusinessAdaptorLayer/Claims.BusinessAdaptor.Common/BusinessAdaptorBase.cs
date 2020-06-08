using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Security;
using Claims.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Xml;

namespace Claims.BusinessAdaptor.Common
{
    /// <summary>
    /// Delegate defines the method signature that business service entry-point methods are expected to follow.
    /// </summary>
    public delegate bool BusinessAdaptorMethod(XmlDocument xmlIn, ref XmlDocument xmlOut, ref BusinessAdaptorErrors errOut);

    /// <summary>
    /// Base class implementation for all business service adaptors. 
    /// Method signature for adaptor entry point methods (i.e. methods
    /// called from common web service) must be (note that individual parameter names are not important):
    ///		bool MethodName(XmlDocument xmlIn, ref XmlDocument xmlOut, ref BusinessAdaptorErrors errOut)
    ///	Method is supplied xmlIn and must provide xmlOut as an XmlDocument containing its output message.
    ///	errOut must be a collection of errors or null if no errors occurred.
    ///	The method must return true for success or false for failure (note that error messages may still be returned
    ///	even if the result of the call is true).
    /// </summary>
    abstract public class BusinessAdaptorBase : IBusinessAdaptor
    {
        protected UserLogin m_userLogin = null;
        protected int m_userID = 0;
        protected int m_DSNID = 0;
        protected int m_groupID = 0;
        protected string m_connectionString = "";
        protected string m_securityConnectionString = "";
        protected string m_loginName = "";
        private SessionManager m_oSession = null;
        private UserSession m_objUserSession = null;
        protected int m_LangCode = 0;
        private int m_ClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration m_ConfigKeys;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings m_ConnectionStringKeys;

        /// <summary>
        /// Default class constructor
        /// </summary>
        public BusinessAdaptorBase()
        {

        }

        /// <summary>
        /// Returns the Riskmaster.Security.UserLogin object for the logged in user.
        /// This is information about the user login including login name, doc path, and permission set.
        /// </summary>
        /// <returns>Riskmaster.Security.UserLogin object for logged in user.</returns>
        public UserLogin userLogin
        {
            get { return m_userLogin; }
        }

        // Public properties - these are shortcuts to common information.
        // All are read-only and all are accessible through userLogin object as well.
        // These are broken out to simply coding.

        /// <summary>
        /// Returns the database connection string to the "data" database.
        /// </summary>
        public string connectionString
        {
            get { return m_connectionString; }
        }

        /// <summary>
        /// Returns the database connection string to the "security" database.
        /// </summary>
        public string securityConnectionString
        {
            get { return m_securityConnectionString; }
        }

        /// <summary>
        /// Returns the login name of the currently logged in user.
        /// </summary>
        public string loginName
        {
            get { return m_loginName; }
        }

        /// <summary>
        /// Returns the user id number for the logged in user.
        /// </summary>
        public int userID
        {
            get { return m_userID; }
        }

        /// <summary>
        /// Returns the DSN id number for the data source that web service is connected to.
        /// </summary>
        public int DSNID
        {
            get { return m_DSNID; }
        }

        /// <summary>
        /// Returns the group id number for the logged in user.
        /// </summary>
        public int groupID
        {
            get { return m_groupID; }
        }
        /// <summary>
        /// Returns the language code number for the logged in user.
        /// </summary>
        public int LangCode
        {
            get { return m_LangCode; }
        }
        /// <summary>
        /// Returns the Client Id number for the logged in user.
        /// </summary>
        public int ClientId
        {
            get { return m_ClientId; }
            set { m_ClientId = value; }
        }

        public IConfiguration configKeys
        {
            get { return m_ConfigKeys; }
        }

        public ConnectionStrings connectionStringKeys
        {
            get { return m_ConnectionStringKeys; }
        }

        /// <summary>
        /// Sets security context (i.e. user and login) into the business adaptor.
        /// </summary>
        /// <param name="userLogin">Authenticated Riskmaster.Security.userLogin object for use by the business adaptor.</param>
        public void SetSecurityInfo(UserLogin userLogin, int p_iClientId, IConfiguration configJson, ConnectionStrings ConnectionStringKeys)
        {
            m_userLogin = userLogin;
            m_ClientId = p_iClientId;
            if (m_userLogin != null)
            {
                m_userID = userLogin.UserId;
                m_DSNID = userLogin.DatabaseId;
                m_groupID = userLogin.GroupId;
                m_connectionString = userLogin.objRiskmasterDatabase.ConnectionString;
                m_securityConnectionString = ConnectionStringKeys.RMXSecurity;
                m_loginName = userLogin.LoginName;
                m_LangCode = userLogin.objUser.NlsCode;
                m_ConfigKeys = configJson;
                m_ConnectionStringKeys = ConnectionStringKeys;
                //RMConfigurationManager.GetPaperVisionSettings(m_connectionString, m_ClientId); To Do .NET Core Implementation //To do - >Net Core implementaion
            }
        }

        #region Legacy Session Management
        public void SetSessionObject(SessionManager oSession)
        {
            m_oSession = oSession;
        }

        public SessionManager GetSessionObject()
        {
            if (m_oSession == null)
            {
                throw new RMAppException(Globalization.GetString("CacheNoSessionFailure", m_ClientId));
            }

            return m_oSession;
        }
        #endregion

        #region RMX New Session Management
        /// <summary>
        /// Instantiates the BusinessAdaptor layer with UserSession 
        /// rather than the legacy SessionManager class
        /// </summary>
        /// <param name="objUserSession"></param>
        public void SetSessionObject(UserSession objUserSession)
        {
            m_objUserSession = objUserSession;
        }


        /// <summary>
        /// Retrieves the UserSession instance 
        /// rather than the legacy SessionManager class
        /// </summary>
        /// <returns></returns>
        public UserSession GetUserSession()
        {
            return m_objUserSession;
        }
        #endregion

        /// <summary>
        /// Retrieves a named object from session, deserializes it and returns it.
        /// Note that exceptions may be thrown directly from this function if any failure occurs.
        /// It is imperative that it be called within a try/catch block.
        /// </summary>
        /// <param name="sObjectName">Name of object to return. Usually defined as a constant in the class that is being requested.</param>
        /// <returns>Deserialized object. Must be cast to expected time.</returns>
        public Object getCachedObject(string sObjectName)
        {
            m_oSession = GetSessionObject();
            return Utilities.BinaryDeserialize(m_oSession.GetBinaryItem(sObjectName));
        }
        /// <summary>
        /// Stores a named object into session. Handles serialization automatically..
        /// Note that exceptions may be thrown directly from this function if any failure occurs.
        /// It is imperative that it be called within a try/catch block.
        /// </summary>
        /// <param name="sObjectName">Name of object to return. Usually defined as a constant in the class that is being requested.</param>
        public void setCachedObject(string sObjectName, Object obj)
        {
            m_oSession = GetSessionObject();
            m_oSession.SetBinaryItem(sObjectName, Utilities.BinarySerialize(obj), ClientId);

            return;
        }

        /// <summary>
        /// Removes a named binary object from session.
        /// </summary>
        /// <param name="sObjectName">Name of object to return. Usually defined as a constant in the class that is being requested.</param>
        public void removeCachedObject(string sObjectName)
        {
            m_oSession = GetSessionObject();
            m_oSession.RemoveBinaryItem(sObjectName);

            return;
        }


        /// <summary>
        /// Returns true if cached named object exists.
        /// </summary>
        /// <param name="sObjectName">Name of cached object.</param>
        /// <returns>true if object exists.</returns>
        public bool cachedObjectExists(string sObjectName)
        {
            m_oSession = GetSessionObject();
            return m_oSession.BinaryItems.ContainsKey(sObjectName);
        } 
    }
}
