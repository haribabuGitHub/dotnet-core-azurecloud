using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security.Encryption;
using System;
using System.Collections.Generic;

namespace Claims.Security.Authentication
{
    public static class MembershipProviderFactory
    {
        private const string strRMADProvider = "Active Directory", strRMLDAPProvider = "LDAP", strRMDBProvider = "Riskmaster";

        public static bool SingleSignOnUser(string strSecurityConnString, string strUserName)
        {
            return RiskmasterMembershipUser.IsValidRiskmasterUser(strSecurityConnString, strUserName, out _);
        }

        public static CustomMembershipProvider CreateMembershipProvider(string strSecurityConnString, ConnectionStrings connectinStrings)
        {
            string strProviderConnString = GetMembershipProvider(strSecurityConnString, out string strMembershipProviderName);

            Dictionary<string, string> dictMembershipProviderAttributes = PopulateMembershipProviderAttributes(strSecurityConnString, strMembershipProviderName);

            CustomMembershipProvider membProvider = CreateMembershipProvider(strMembershipProviderName, strProviderConnString, dictMembershipProviderAttributes, connectinStrings);

            return membProvider;
        }

        public static bool AuthenticateUser(string strSecurityConnString, string strUserName, string strPassword, out string strMessage, int p_iClientId, ConnectionStrings connectinStrings)
        {
            strMessage = string.Empty;
            const string RISKMASTER_MEMBERSHIP_PROVIDER = "RiskmasterMembershipProvider";

            CustomMembershipProvider membProvider = CreateMembershipProvider(strSecurityConnString, connectinStrings);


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

        /// <summary>
        /// Factory method implementation to obtain a handle
        /// to the specified Membership Provider required for authentication
        /// </summary>
        /// <param name="strMembershipProviderName">string containing the name of the MembershipProvider to be instantiated</param>
        /// <param name="strProviderConnString">string containing the connection string for the specified Membership Provider</param>
        /// <param name="dictMembershipProviderAttributes">generic string dictionary collection containing all of the relevant 
        /// user attribute mappings required for a particular membership authentication provider</param>
        /// <returns>CustomMembershipProvider</returns>
        internal static CustomMembershipProvider CreateMembershipProvider(string strMembershipProviderName, string strProviderConnString,
            Dictionary<string, string> dictMembershipProviderAttributes, ConnectionStrings connectinStrings)
        {
            CustomMembershipProvider objMembProvider = strMembershipProviderName switch
            {
                strRMADProvider => new RiskmasterADMembershipProvider(strProviderConnString, connectinStrings),
                strRMLDAPProvider => new RiskmasterLdapMembershipProvider(strProviderConnString, dictMembershipProviderAttributes["USER_ATTRIBUTE_MAPPING"], dictMembershipProviderAttributes["ADMIN_UID"], dictMembershipProviderAttributes["ADMIN_PWD"]),
                strRMDBProvider => new RiskmasterMembershipProvider(strProviderConnString),
                _ => new RiskmasterMembershipProvider(strProviderConnString),
            };
            return objMembProvider;
        } // method: CreateMembershipProvider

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