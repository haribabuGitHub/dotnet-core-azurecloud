using Claims.Db;
using Claims.Security.Encryption;
using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Security.Authentication
{
    public class RiskmasterMembershipProvider : CustomMembershipProvider
    {
        private string m_strMembershipProviderName = "RiskmasterMembershipProvider";
        private string m_strDBUserName = string.Empty, m_strDBPassword = string.Empty;
        private const string RESOURCE_FILE = "AuthenticationCredentials.resx";


        /// <summary>
        /// Overloaded Class constructor
        /// </summary>
        /// <param name="strDbConnString">string containing the
        /// database connection string to the RISKMASTER Security database</param>
        public RiskmasterMembershipProvider(string strDbConnString)
        {
            this.ConnectionString = strDbConnString;
        }


        /// <summary>
        /// Gets and sets the Application Name for the Membership Provider
        /// </summary>
        public override string ApplicationName
        {
            get
            {
                return m_strMembershipProviderName;
            }
            set
            {
                m_strMembershipProviderName = value;
            }
        }

        public override string GetUserNameByEmail(string email)
        {
            string username = string.Empty;

            Dictionary<string, string> dictParams = new Dictionary<string, string>();

            dictParams.Add("EMAIL_ADDRESS", email);

            using (DbReader dbReader = DbFactory.ExecuteReader(this.ConnectionString, AuthenticationRepository.GetUserNameByEmail(), dictParams))
            {
                while (dbReader.Read())
                {
                    username = dbReader["LOGIN_NAME"].ToString();
                }//while
                //Raman: Closing dbReader
                if (dbReader != null)
                {
                    dbReader.Close();
                }
            }//using

            return username;
        }

        /// <summary>
        /// Validates that a user is a member of the Security Database
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public override bool ValidateUser(string username, string password)
        {
            string strResult = string.Empty;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string strEncPassword = RMCryptography.EncryptString(password);
            dictParams.Add("UID1", username);
            dictParams.Add("PWD1", strEncPassword);
            using (DbReader dbReader = DbFactory.ExecuteReader(this.ConnectionString, AuthenticationRepository.VerifyUser(), dictParams))
            {
                if (dbReader.Read())
                {
                    strResult = dbReader.GetInt("USER_ID").ToString();
                }
            }

            bool blnIsValidUser = int.TryParse(strResult, out int intUserID);
            UtilityFunctions.AuditUserLogins(this.ConnectionString, username, strEncPassword, intUserID, blnIsValidUser);

            return blnIsValidUser;
        }

        /// <summary>
        /// Validates that a user is an admin of the Security Database
        /// Created by : Raman Bhatia
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public override bool ValidateSMSUser(string username, string password)
        {
            string strResult = string.Empty;

            Dictionary<string, string> dictParams = new Dictionary<string, string>();

            //Encrypt the password
            string strEncPassword = RMCryptography.EncryptString(password);
            dictParams.Add("UID1", username);
            dictParams.Add("PWD1", strEncPassword);

            //Execute the query to authenticate the user
            using (DbReader dbReader = DbFactory.ExecuteReader(this.ConnectionString, AuthenticationRepository.VerifySMSUser(), dictParams))
            {
                //Verify that the DbReader has rows/records
                if (dbReader.Read())
                {
                    strResult = dbReader.GetInt("USER_ID").ToString();
                } // if 
            }//using

            bool blnIsValidSMSUser = Int32.TryParse(strResult, out int intUserID);
            UtilityFunctions.AuditUserLogins(this.ConnectionString, username, strEncPassword, intUserID, blnIsValidSMSUser);
            return blnIsValidSMSUser;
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

        public override string ResetPassword(string username, string answer)
        {
            throw new NotImplementedException();
        }

        public override bool UnlockUser(string userName)
        {
            throw new NotImplementedException();
        }

        #region IMembershipProviderExtensions Members



        public override string connectionStringName
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public override string connectionUsername
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public override string connectionPassword
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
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

        #endregion

    }//class RiskmasterMembershipProvider
}
