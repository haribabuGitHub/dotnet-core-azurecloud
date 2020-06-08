using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Security.Authentication
{
    interface IMembershipProvider
    {
        string AdminPwd { get; set; }
        string AdminUserName { get; set; }
        string ApplicationName { get; set; }
        bool ChangePassword(string username, string oldPassword, string newPassword);
        bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer);
        string connectionPassword { get; set; }
        string ConnectionString { get; set; }
        string connectionStringName { get; set; }
        string ConnectionType { get; set; }
        string connectionUsername { get; set; }
        bool DeleteUser(string username, bool deleteAllRelatedData);
        bool EnablePasswordReset { get; }
        bool EnablePasswordRetrieval { get; }
        int GetNumberOfUsersOnline();
        string GetPassword(string username, string answer);
        string GetUserNameByEmail(string email);
        string HostName { get; set; }
        bool IsEnabled { get; set; }
        int MaxInvalidPasswordAttempts { get; }
        int MinRequiredNonAlphanumericCharacters { get; }
        int MinRequiredPasswordLength { get; }
        int PasswordAttemptWindow { get; }
        string PasswordStrengthRegularExpression { get; }
        int ProviderID { get; set; }
        bool RequiresQuestionAndAnswer { get; }
        bool RequiresUniqueEmail { get; }
        string ResetPassword(string username, string answer);
        bool UnlockUser(string userName);
        bool ValidateUser(string username, string password);
    }
}