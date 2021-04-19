using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Claims.Security.Authentication
{
    [DataContract]
    public abstract class CustomMembershipProvider : IMembershipProvider, IMembershipProviderExtensions, ISSOProvider
    {


        #region IMembershipProviderExtensions Members


        public virtual string connectionStringName
        {
            get;
            set;
        }

        public virtual string connectionUsername
        {
            get;
            set;
        }

        public virtual string connectionPassword
        {
            get;
            set;
        }

        #endregion

        #region ISSOProvider Members

        [DataMember]
        public string AdminPwd
        {
            get;
            set;
        }

        [DataMember]
        public string AdminUserName
        {
            get;
            set;
        }

        [DataMember]
        public string ConnectionString
        {
            get;
            set;
        }

        [DataMember]
        public string ConnectionType
        {
            get;
            set;
        }

        [DataMember]
        public string HostName
        {
            get;
            set;
        }

        [DataMember]
        public bool IsEnabled
        {
            get;
            set;
        }

        [DataMember]
        public int ProviderID
        {
            get;
            set;
        }

        #endregion

        #region IMembershipProvider Members


        public abstract string ApplicationName
        {
            get;
            set;
        }

        public abstract bool ChangePassword(string username, string oldPassword, string newPassword);


        public abstract bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer);

        public abstract bool DeleteUser(string username, bool deleteAllRelatedData);


        public abstract bool EnablePasswordReset
        {
            get;
        }

        public abstract bool EnablePasswordRetrieval
        {
            get;
        }

        public abstract int GetNumberOfUsersOnline();


        public abstract string GetPassword(string username, string answer);

        public abstract string GetUserNameByEmail(string email);

        public abstract int MaxInvalidPasswordAttempts
        {
            get;
        }

        public abstract int MinRequiredNonAlphanumericCharacters
        {
            get;
        }

        public abstract int MinRequiredPasswordLength
        {
            get;
        }

        public abstract int PasswordAttemptWindow
        {
            get;
        }

        public abstract string PasswordStrengthRegularExpression
        {
            get;
        }

        public abstract bool RequiresQuestionAndAnswer
        {
            get;
        }

        public abstract bool RequiresUniqueEmail
        {
            get;
        }

        public abstract string ResetPassword(string username, string answer);


        public abstract bool UnlockUser(string userName);

        public abstract bool ValidateUser(string username, string password);

        public abstract bool ValidateSMSUser(string username, string password);

        #endregion
    }
}