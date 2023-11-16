namespace Claims.Security.Authentication
{
    using System;
    using System.Collections.Generic;
    using System.DirectoryServices;
    using Claims.Db;
    using System.DirectoryServices.AccountManagement;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security.Encryption;
    using Microsoft.AspNetCore.Authentication;
    using MongoDB.Bson.IO;
    using Riskmaster.Security.Authentication;

    /// <summary>
    /// Membership Provider for Active Directory/Domain Authorization repositories
    /// </summary>
    public class RiskmasterADMembershipProvider : CustomMembershipProvider
    {
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// OVERLOADED: class constructor which initializes Active Directory 
        /// connection string
        /// </summary>
        /// <param name="strADConnString">string containing the connection string to the Active Director repository</param>
        public RiskmasterADMembershipProvider(string strADConnString, ConnectionStrings connectionStrings)
        {
            this.ConnectionString = strADConnString;
            this.connectionStrings = connectionStrings;
        }


        /// <summary>
        /// Gets and sets the Application Name for the Membership Provider
        /// </summary>
        public override string ApplicationName { get; set; } = "RiskmasterADMembershipProvider";

        public override bool EnablePasswordReset => throw new NotImplementedException();

        public override bool EnablePasswordRetrieval => throw new NotImplementedException();

        public override int MaxInvalidPasswordAttempts => throw new NotImplementedException();

        public override int MinRequiredNonAlphanumericCharacters => throw new NotImplementedException();

        public override int MinRequiredPasswordLength => throw new NotImplementedException();

        public override int PasswordAttemptWindow => throw new NotImplementedException();

        public override string PasswordStrengthRegularExpression => throw new NotImplementedException();

        public override bool RequiresQuestionAndAnswer => throw new NotImplementedException();

        public override bool RequiresUniqueEmail => throw new NotImplementedException();

        /// <summary>
        /// Provides the ability to change a user's Active Directory password
        /// </summary>
        /// <param name="username"></param>
        /// <param name="oldPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns>boolean indicating whether or not the user's password was successfully changed</returns>
        public override bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            bool blnPwdChanged = false;

            try
            {
                using DirectoryEntry root = new DirectoryEntry(this.ConnectionString, username, oldPassword, AuthenticationTypes.Secure | AuthenticationTypes.FastBind);
                root.Invoke("ChangePassword", oldPassword, newPassword);
            }
            catch (Exception ex)
            {

                throw new RMAppException("Unable to change user password.", ex.InnerException);
            }


            return blnPwdChanged;
        }

        /// <summary>
        /// Authenticates the user against the Active Directory repository
        /// </summary>
        /// <param name="username">string containing the user name of the Active Directory user</param>
        /// <param name="password">string containing the password of the Active Directory user</param>
        /// <returns>boolean indicating whether or not the user was successfully authenticated</returns>
        public override bool ValidateUser(string username, string password)
        {
            bool blnIsValidUser;

            int intUserID = 0;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string connectionString = this.connectionStrings.RMXSecurity;
            dictParams.Add("USER_NAME", username);
            using DbReader dbReader = DbFactory.ExecuteReader(connectionString, AuthenticationRepository.GetUserID(), dictParams);
            if (dbReader.Read())
            {
                intUserID = Common.Conversion.CastToType<Int32>(dbReader[AuthenticationCredentials.VALID_USER].ToString(), out bool isExist);
            }

            string domain = this.ConnectionString[(this.ConnectionString.IndexOf("://") + 3)..];
            string strEncPassword = RMCryptography.EncryptString(password);
            blnIsValidUser = AuthenticateUsingPrincipalcontext(domain, username, password, this.ConnectionString.IndexOf("LDAPS") > -1);
            UtilityFunctions.AuditUserLogins(connectionString, username, strEncPassword, intUserID, blnIsValidUser);
            return blnIsValidUser;
        }

        /// <summary>
        /// Authenticates the using principalcontext.
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="useSSL">if set to <c>true</c> [use SSL].</param>
        /// <returns></returns>
        private static bool AuthenticateUsingPrincipalcontext(string domain, string userName, string password, bool useSSL)
        {
            bool bValid = default;
            ContextOptions options = default; //rkulavil: RMA-72335
            try
            {
                if (useSSL)
                {
                    domain += ":636";
                }
                else
                {
                    options = ContextOptions.Negotiate;
                }

                using PrincipalContext ctx = new PrincipalContext(System.DirectoryServices.AccountManagement.ContextType.Domain, domain, null, options);
                bValid = ctx.ValidateCredentials(userName, password, options);
            }
            catch (Exception exception)
            {
                if (!string.IsNullOrEmpty(exception.Message))
                {
                    throw new RMAppException(exception.Message);
                }

                if (!string.IsNullOrEmpty(exception.StackTrace))
                {
                    throw new RMAppException(exception.StackTrace);
                }
            }
            return bValid;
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
    }
}