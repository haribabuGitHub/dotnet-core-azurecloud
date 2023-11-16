namespace Claims.Security.Authentication
{
    public abstract class CustomMembershipProvider : IMembershipProvider, IMembershipProviderExtensions, ISsoProvider
    {
        public virtual string ConnectionStringName
        {
            get;
            set;
        }

        public virtual string ConnectionUsername
        {
            get;
            set;
        }

        public virtual string ConnectionPassword
        {
            get;
            set;
        }

        public string AdminPwd
        {
            get;
            set;
        }

        public string AdminUserName
        {
            get;
            set;
        }

        public string ConnectionString
        {
            get;
            set;
        }

        public string ConnectionType
        {
            get;
            set;
        }

        public string HostName
        {
            get;
            set;
        }

        public bool IsEnabled
        {
            get;
            set;
        }

        public int ProviderID
        {
            get;
            set;
        }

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
    }
}