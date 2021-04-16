using Claims.Db;
using Claims.Security.Encryption;
using System;
using System.Collections.Generic;

namespace Claims.Security.Authentication
{
    public static class MembershipProviderFactory
    {
        private const string strRMADProvider = "Active Directory", strRMLDAPProvider = "LDAP", strRMDBProvider = "Riskmaster";

        public static bool SingleSignOnUser(string strSecurityConnString, string strUserName, int p_iClientId)
        {
            return RiskmasterMembershipUser.IsValidRiskmasterUser(strSecurityConnString, strUserName, out string strMessage, p_iClientId);
        }

        internal static CustomMembershipProvider CreateMembershipProvider(string strMembershipProviderName, string strProviderConnString,
            Dictionary<string, string> dictMembershipProviderAttributes, int p_iClientId)
        {
            CustomMembershipProvider objMembProvider = null;

            switch (strMembershipProviderName)
            {
                //case strRMADProvider:
                //    objMembProvider = new RiskmasterADMembershipProvider(strProviderConnString);
                //    break;
                //case strRMLDAPProvider:
                //    objMembProvider = new RiskmasterLDAPMembershipProvider(strProviderConnString, dictMembershipProviderAttributes["USER_ATTRIBUTE_MAPPING"], dictMembershipProviderAttributes["ADMIN_UID"], dictMembershipProviderAttributes["ADMIN_PWD"], p_iClientId);
                //    break;
                case strRMDBProvider:
                    objMembProvider = new RiskmasterMembershipProvider(strProviderConnString);
                    break;
                default:
                    objMembProvider = new RiskmasterMembershipProvider(strProviderConnString);
                    break;
            } // switch

            return objMembProvider;
        }

        public static bool AuthenticateUser(string strSecurityConnString, string strUserName, string strPassword, out string strMessage, int p_iClientId)
        {
            strMessage = string.Empty;

            bool blnIsAuthenticated = false;
            const string RISKMASTER_MEMBERSHIP_PROVIDER = "RiskmasterMembershipProvider";

            CustomMembershipProvider membProvider = CreateMembershipProvider(strSecurityConnString, p_iClientId);

            if (string.IsNullOrEmpty(strUserName) || string.IsNullOrEmpty(strPassword))
            {
                throw new ArgumentNullException("Username or password credentials were not provided.");
            } // if
            else
            {
                blnIsAuthenticated = membProvider.ValidateUser(strUserName, strPassword);
            } // else

            if (blnIsAuthenticated)
            {
                blnIsAuthenticated = RiskmasterMembershipUser.IsValidRiskmasterUser(strSecurityConnString, strUserName, out strMessage, p_iClientId);
            }
            else if (string.Compare(membProvider.ApplicationName, RISKMASTER_MEMBERSHIP_PROVIDER, true) == 0)
            {
                RiskmasterMembershipUser.CheckPasswordPolicy(strSecurityConnString, strUserName, ref blnIsAuthenticated, out strMessage, p_iClientId);
            }

            return blnIsAuthenticated;
        }

        public static CustomMembershipProvider CreateMembershipProvider(string strSecurityConnString, int p_iClientId)
        {
            string strMembershipProviderName = string.Empty;
            Dictionary<string, string> dictMembershipProviderAttributes = new Dictionary<string, string>();

            string strProviderConnString = GetMembershipProvider(strSecurityConnString, out strMembershipProviderName);

            dictMembershipProviderAttributes = PopulateMembershipProviderAttributes(strSecurityConnString, strMembershipProviderName);

            CustomMembershipProvider membProvider = CreateMembershipProvider(strMembershipProviderName, strProviderConnString, dictMembershipProviderAttributes, p_iClientId);

            return membProvider;
        }

        internal static string GetMembershipProvider(string strSecurityConnString, out string strMembershipProviderName)
        {
            string strProviderConnString = string.Empty;

            //Specify the default connection string and membership provider as RISKMASTEr
            strMembershipProviderName = strRMDBProvider;
            strProviderConnString = strSecurityConnString;

            //Get any enabled SSO authentication provider from the Security database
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
