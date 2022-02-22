using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Net.Mail;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Microsoft.Extensions.Configuration;

namespace Claims.Common
{
    public static class RMConfigurationSettings
    {
        public static string GetSMTPServer(ConnectionStrings connectionStrings)
        {
            if (CommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetSMTPServer(0, connectionStrings);
            }
            else
                throw new RMAppException("GetSMTPServer" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
        }
        public static string GetSMTPServer(int p_iClientId, ConnectionStrings connectionStrings)
        {
            object objSmtpServer = null;
            string strSmtpServer = string.Empty;

            string strSecConnString = connectionStrings.RMXSecurity;

            objSmtpServer = DbFactory.ExecuteScalar(strSecConnString, "SELECT SMTP_SERVER FROM SETTINGS");

            //Throw an exception if an Smtp Server has not been configured in the system
            if (objSmtpServer == DBNull.Value)
            {
                throw new SmtpException("The Smtp Server is not currently configured.  Please verify that your Administrator has properly configured the Smtp Server prior to sending e-mails.");
            } // if
            else
            {
                strSmtpServer = objSmtpServer.ToString();
            } // else


            return strSmtpServer;
        }

        public static DataTable GetSMTPServerSettings(int iClientId, ConnectionStrings ConnectionStringKeys)
        {
            string strSecConnString = ConnectionStringKeys.RMXSecurity;
            DataSet dstSMTPSettings = DbFactory.ExecuteDataSet(strSecConnString, "SELECT SMTP_SERVER, ADMIN_EMAIL_ADDR,ALTERNATE_DOMAIN,REPLYTO_DOMAIN,SMTP_USER_NAME,SMTP_PASSWORD,EMAIL_PROVIDER_PROTOCOL,API_PROVIDER,API_PROVIDER_URL,ADMIN_EMAIL_ADDRESS,API_PROVIDER_KEY,API_PROVIDER_DOMAIN FROM SETTINGS", new Dictionary<string, string>(), iClientId);
            return dstSMTPSettings.Tables[0];
        }

        /// <summary>
        /// Gets the currently configured SMTP Server from the RISKMASTER Security database
        /// </summary>
        /// <returns>string containing the value for the SMTP Server</returns>
        /// <exception cref="SmtpException">Throws an SmtpException if the Smtp Server has not yet been configured.</exception>
        /// //mbahl3 jira RMA-8486
        /// <summary>
        /// Scripting assembly overload for GetSMTPServer
        /// </summary>     
        public static string GetSMTPServer()
        {
            if (CommonFunctions.CheckCallingStack("Riskmaster.Scripting"))
            {
                return GetSMTPServer(0, string.Empty);
            }
            else
                throw new Exception("GetSMTPServer" + " - " + Globalization.GetString("CommonFunctions.ScriptingError", 0));
            // this function overload is available to Scripting assembly (or RMXCustomScripts) only
        }
        //mbahl3 jira RMA-8486
        public static string GetSMTPServer(int p_iClientId, string connectionString)
        {
            object objSmtpServer = null;
            string strSmtpServer = string.Empty;

            string strSecConnString = connectionString;

            objSmtpServer = DbFactory.ExecuteScalar(strSecConnString, "SELECT SMTP_SERVER FROM SETTINGS");

            //Throw an exception if an Smtp Server has not been configured in the system
            if (objSmtpServer == DBNull.Value)
            {
                throw new SmtpException("The Smtp Server is not currently configured.  Please verify that your Administrator has properly configured the Smtp Server prior to sending e-mails.");
            } // if
            else
            {
                strSmtpServer = objSmtpServer.ToString();
            } // else


            return strSmtpServer;
        } // method: GetSMTPServer

        public static int SetSMTPServer(string strSMTPServer, string strAdminEmailAddr, string p_sSenderAlternateDomain, string p_sSenderReplytoDomain, ConnectionStrings ConnectionStringKeys)
        {
            string strSecConnString = ConnectionStringKeys.RMXSecurity;
            Dictionary<string, string> dictParams = new Dictionary<string, string>
            {
                { "SMTP_SERVER", strSMTPServer },
                { "ADMIN_EMAIL", strAdminEmailAddr },
                { "ALTERNATE_DOMAIN", p_sSenderAlternateDomain },
                { "REPLYTO_DOMAIN", p_sSenderReplytoDomain },
            };
            string strSQLStmt = string.Format("UPDATE SETTINGS SET SMTP_SERVER={0}, ADMIN_EMAIL_ADDR={1}, ALTERNATE_DOMAIN={2}, REPLYTO_DOMAIN={3}", "~SMTP_SERVER~", "~ADMIN_EMAIL~", "~ALTERNATE_DOMAIN~", "~REPLYTO_DOMAIN~");
            int intRecordsUpdated = DbFactory.ExecuteNonQuery(strSecConnString, strSQLStmt, dictParams);
            return intRecordsUpdated;
        }
      
        /// <summary>
        /// Gets all of the configurable RISKMASTER Messages from
        /// a configuration file
        /// </summary>
        /// <returns>Hashtable containing all of the configurable RISKMASTER Messages</returns>
        public static Hashtable GetRMMessages(string sConnString, int iClientId, IConfiguration configJson)
        {
            return RMConfigurationManager.GetDictionarySectionSettings("Messages", sConnString, iClientId, configJson);
        }
    }
}