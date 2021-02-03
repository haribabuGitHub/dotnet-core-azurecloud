using Claims.Cache;
using Claims.Db;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Collections;
using Microsoft.Extensions.Configuration;
using Claims.Models;

namespace Claims.Common
{
    public class RMConfigurationSettings
    {
        public static DataTable GetSMTPServerSettings(int iClientId, ConnectionStrings ConnectionStringKeys)
        {
            string strSecConnString = ConnectionStringKeys.RMXSecurity;
            DataSet dstSMTPSettings = DbFactory.ExecuteDataSet(strSecConnString, "SELECT SMTP_SERVER, ADMIN_EMAIL_ADDR,ALTERNATE_DOMAIN,REPLYTO_DOMAIN,SMTP_USER_NAME,SMTP_PASSWORD,EMAIL_PROVIDER_PROTOCOL,API_PROVIDER,API_PROVIDER_URL,ADMIN_EMAIL_ADDRESS,API_PROVIDER_KEY,API_PROVIDER_DOMAIN FROM SETTINGS", new Dictionary<string, string>(), iClientId);
            return dstSMTPSettings.Tables[0];
        }

        public static int SetSMTPServer(string strSMTPServer, string strAdminEmailAddr, string p_sSenderAlternateDomain, string p_sSenderReplytoDomain, int p_iClientId, ConnectionStrings ConnectionStringKeys)
        {
            int intRecordsUpdated = 0;
            string strSQLStmt = string.Empty;
            string strSecConnString = ConnectionStringKeys.RMXSecurity;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();

            dictParams.Add("SMTP_SERVER", strSMTPServer);
            dictParams.Add("ADMIN_EMAIL", strAdminEmailAddr);
            dictParams.Add("ALTERNATE_DOMAIN", p_sSenderAlternateDomain);
            dictParams.Add("REPLYTO_DOMAIN", p_sSenderReplytoDomain);
            strSQLStmt = string.Format("UPDATE SETTINGS SET SMTP_SERVER={0}, ADMIN_EMAIL_ADDR={1}, ALTERNATE_DOMAIN={2}, REPLYTO_DOMAIN={3}", "~SMTP_SERVER~", "~ADMIN_EMAIL~", "~ALTERNATE_DOMAIN~", "~REPLYTO_DOMAIN~");
            intRecordsUpdated = DbFactory.ExecuteNonQuery(strSecConnString, strSQLStmt, dictParams);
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
