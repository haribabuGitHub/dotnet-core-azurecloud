using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Security.Encryption;
using System;
using System.Collections.Generic;

namespace Claims.Security.Authentication
{
    public static class MembershipProviderFactory
    {
        private const string strRMDBProvider = "Riskmaster";

        public static bool SingleSignOnUser(string strSecurityConnString, string strUserName, int p_iClientId)
        {
            return RiskmasterMembershipUser.IsValidRiskmasterUser(strSecurityConnString, strUserName, out _);
        }

        internal static CustomMembershipProvider CreateMembershipProvider(string strProviderConnString)
        {
            return new RiskmasterMembershipProvider(strProviderConnString);
        }

        public static bool AuthenticateUser(string strSecurityConnString, string strUserName, string strPassword, out string strMessage, int p_iClientId)
        {
            strMessage = string.Empty;
            const string RISKMASTER_MEMBERSHIP_PROVIDER = "RiskmasterMembershipProvider";

            CustomMembershipProvider membProvider = CreateMembershipProvider(strSecurityConnString);


            bool blnIsAuthenticated;
            if (string.IsNullOrEmpty(strUserName) || string.IsNullOrEmpty(strPassword))
            {
                throw new RMAppException("Username or password credentials were not provided.");
            } // if
            else
            {
                blnIsAuthenticated = membProvider.ValidateUser(strUserName, strPassword);
            } // else

            if (blnIsAuthenticated)
            {
                blnIsAuthenticated = RiskmasterMembershipUser.IsValidRiskmasterUser(strSecurityConnString, strUserName, out strMessage);
            }
            else if (string.Compare(membProvider.ApplicationName, RISKMASTER_MEMBERSHIP_PROVIDER, true) == 0)
            {
                RiskmasterMembershipUser.CheckPasswordPolicy(strSecurityConnString, strUserName, ref blnIsAuthenticated, out strMessage, p_iClientId);
            }

            return blnIsAuthenticated;
        }

        internal static string GetMembershipProvider(string strSecurityConnString, out string strMembershipProviderName)
        {
            strMembershipProviderName = strRMDBProvider;
            string strProviderConnString = strSecurityConnString;

            using (DbReader dbReader = DbFactory.ExecuteReader(strSecurityConnString, AuthenticationRepository.GetEnabledAuthenticationProvider()))
            {
                while (dbReader.Read())
                {
                    object objProviderConnectionString = dbReader["CONN_STRING"];

                    //Verify that the return value is not null for alternative SSO authentication providers
                    if (objProviderConnectionString != null)
                    {
                        strProviderConnString = objProviderConnectionString.ToString();
                        strMembershipProviderName = dbReader["AUTH_PROVIDER_TYPE_DESC"].ToString();
                    } // if
                }//while
            }//using

            //return the connection string for the specified SSO authentication provider
            return strProviderConnString;
        }

        internal static Dictionary<string, string> PopulateMembershipProviderAttributes(string strSecurityConnString, string strMembProviderName)
        {
            Dictionary<string, string> dictMembProviderAttributes = new Dictionary<string, string>();


            //Populate the required attributes for the MembershipProvider
            using (DbReader dbReader = DbFactory.ExecuteReader(strSecurityConnString, AuthenticationRepository.GetSSOProviderAttributes(strMembProviderName)))
            {
                while (dbReader.Read())
                {
                    dictMembProviderAttributes.Add("USER_ATTRIBUTE_MAPPING", dbReader["USER_ATTRIBUTE_MAPPING"].ToString());
                    dictMembProviderAttributes.Add("ADMIN_UID", dbReader["ADMIN_UID"].ToString());
                    dictMembProviderAttributes.Add("ADMIN_PWD", RMCryptography.DecryptString(dbReader["ADMIN_PWD"].ToString()));//rsushilaggar MITS 23841
                }//while
            }//using

            //return the populated attributes
            return dictMembProviderAttributes;
        }
    }
}
