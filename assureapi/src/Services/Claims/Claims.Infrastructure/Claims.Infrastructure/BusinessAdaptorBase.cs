using Claims.Models;
using Claims.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Claims.Infrastructure
{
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
        protected UserLogin userLogin = null;
        protected int m_userID = 0;
        protected int m_DSNID = 0;
        protected int m_groupID = 0;
        protected string m_connectionString = "";
        protected string m_securityConnectionString = "";
        protected string m_loginName = "";
        protected int m_LangCode = 0;
        private int m_ClientId = 0;

        /// <summary>
		/// IConfiguration Service
		/// </summary>
		private IConfiguration configuration;

        /// <summary>
        /// Connection String List property
        /// </summary>
        private ConnectionStrings connectionStrings;
        private IWebHostEnvironment hostEnvironment;

        /// <summary>
        /// Default class constructor
        /// </summary>
#pragma warning disable S3442 // "abstract" classes should not have "public" constructors
        public BusinessAdaptorBase()
#pragma warning restore S3442 // "abstract" classes should not have "public" constructors
        {

        }

        /// <summary>
        /// Returns the Riskmaster.Security.UserLogin object for the logged in user.
        /// This is information about the user login including login name, doc path, and permission set.
        /// </summary>
        /// <returns>Riskmaster.Security.UserLogin object for logged in user.</returns>
        public UserLogin UserLogin
        {
            get { return userLogin; }
        }

        // Public properties - these are shortcuts to common information.
        // All are read-only and all are accessible through userLogin object as well.
        // These are broken out to simply coding.

        /// <summary>
        /// Returns the database connection string to the "data" database.
        /// </summary>
        public string ConnectionString => m_connectionString;

        /// <summary>
        /// Returns the database connection string to the "security" database.
        /// </summary>
        public string SecurityConnectionString => m_securityConnectionString;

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
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        public int ClientId
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get { return m_ClientId; }
            set { m_ClientId = value; }
        }

        public IConfiguration Configuration
        {
            get { return configuration; }
        }

        public ConnectionStrings ConnectionStrings=> connectionStrings;
        public IWebHostEnvironment HostEnvironment=> hostEnvironment;

        /// <summary>
        /// Sets security context (i.e. user and login) into the business adaptor.
        /// </summary>
        /// <param name="userLogin">Authenticated Riskmaster.Security.userLogin object for use by the business adaptor.</param>
        public void SetSecurityInfo(UserLogin userLogin)
        {
            this.userLogin = userLogin;
            if (this.userLogin != null)
            {
                m_ClientId = userLogin.ClientId;
                m_userID = userLogin.UserId;
                m_DSNID = userLogin.DatabaseId;
                m_groupID = userLogin.GroupId;
                m_connectionString = userLogin.objRiskmasterDatabase.ConnectionString;
                m_securityConnectionString = userLogin.ConnectionStrings.RMXSecurity;
                m_loginName = userLogin.LoginName;
                m_LangCode = userLogin.objUser.NlsCode;
                configuration = userLogin.Configuration;
                connectionStrings = userLogin.ConnectionStrings;
                hostEnvironment = userLogin.HostEnvironment;
            }
        }
    }
}