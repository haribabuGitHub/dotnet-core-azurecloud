namespace Claims.Security.Authentication
{
    using Claims.ExceptionTypes;
    using System;
    using System.Collections.Generic;
    using System.DirectoryServices;

    /// <summary>
    /// Membership Provider implementation for LDAP Authorization repositories
    /// </summary>
    public class RiskmasterLdapMembershipProvider : CustomMembershipProvider
    {
        /// <summary>
        /// Overloaded Class constructor
        /// </summary>
        /// <param name="strLDAPConnString">string containing the connection string to LDAP</param>
        /// <param name="strUserAttribMapping">string containing the user attribute mapping</param>
        /// <param name="strAdminUID">string containing the admin user id to connect to LDAP repository</param>
        /// <param name="strAdminPwd">string containing the admin pwd to connect to LDAP repository</param>
        public RiskmasterLdapMembershipProvider(string strLDAPConnString, string strUserAttribMapping, string strAdminUID, string strAdminPwd)
        {
            this.ConnectionString = strLDAPConnString;
            this.UserAttribute = strUserAttribMapping;
            this.AdminUserName = strAdminUID;
            this.AdminPwd = strAdminPwd;
        }


        /// <summary>
        /// Gets and sets the Application Name for the Membership Provider
        /// </summary>
        public override string ApplicationName { get; set; } = "RiskmasterLDAPMembershipProvider";

        /// <summary>
        /// Validates a user in the LDAP repository/store
        /// </summary>
        /// <param name="username">string containing the LDAP username</param>
        /// <param name="password">string containing the LDAP user's password</param>
        /// <returns>boolean indicating whether or not the user was successfully authenticated</returns>
        public override bool ValidateUser(string username, string password)
        {
            bool blnIsAuthenticated = false;

            try
            {
                using DirectoryEntry dirEntryAdminLDAP = new DirectoryEntry(this.ConnectionString, this.AdminUserName, this.AdminPwd, AuthenticationTypes.None);
                using DirectorySearcher dirEntrySearcher = new DirectorySearcher(dirEntryAdminLDAP);
                dirEntrySearcher.Filter = string.Format("(&(objectClass=person)({0}={1}))", this.UserAttribute, username);
                SearchResult srUserFound = dirEntrySearcher.FindOne();

                if (srUserFound != null)
                {
                    string sPath = srUserFound.Path;
                    string sDN = sPath[(sPath.LastIndexOf("/") + 1)..];
                    using DirectoryEntry dirEntryLDAP = new DirectoryEntry(this.ConnectionString, sDN, password, AuthenticationTypes.None);
                    if (!string.IsNullOrEmpty(dirEntryLDAP.Name))
                    {
                        blnIsAuthenticated = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new RMAppException($"LDAP authentication error: {ex.Message}. Strack trace: {ex.StackTrace}", ex.InnerException);
            }

            return blnIsAuthenticated;

        }

        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
        {
            throw new NotImplementedException();
        }

        public override bool DeleteUser(string username, bool deleteAllRelatedData)
        {
            throw new NotImplementedException();
        }

        public override int GetNumberOfUsersOnline()
        {
            throw new NotImplementedException();
        }

        public override string GetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override string GetUserNameByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public override string ResetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override bool UnlockUser(string userName)
        {
            throw new NotImplementedException();
        }

        public override bool ValidateSMSUser(string username, string password)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets and sets the LDAP Server types
        /// </summary>
        public Dictionary<string, string> LDAPServerType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets and sets the Base DN/Host Name
        /// for the LDAP Server
        /// </summary>
        public string BaseDN
        {
            get;
            set;
        }

        /// <summary>
        /// Gets and sets the user attribute mapping
        /// for the LDAP repository
        /// </summary>
        public string UserAttribute
        {
            get;
            set;
        }

        public override bool EnablePasswordReset => throw new NotImplementedException();

        public override bool EnablePasswordRetrieval => throw new NotImplementedException();

        public override int MaxInvalidPasswordAttempts => throw new NotImplementedException();

        public override int MinRequiredNonAlphanumericCharacters => throw new NotImplementedException();

        public override int MinRequiredPasswordLength => throw new NotImplementedException();

        public override int PasswordAttemptWindow => throw new NotImplementedException();

        public override string PasswordStrengthRegularExpression => throw new NotImplementedException();

        public override bool RequiresQuestionAndAnswer => throw new NotImplementedException();

        public override bool RequiresUniqueEmail => throw new NotImplementedException();
    }

}