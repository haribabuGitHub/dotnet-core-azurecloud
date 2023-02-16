using Claims.Db;
using Claims.Cache;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Claims.Models;
using System.Data;

namespace Claims.Common
{
    public static class RMSessionManager
    {
        const string USER_OBJECT = "OBJ_USER";
        const string USER_LIMITS_OBJECT = "OBJ_RMUSERLIMITS";

        /// <summary>
        /// Creates a User Session
        /// </summary>
        /// <param name="strConnString">string containing the session database connection string</param>
        /// <param name="strUserName">string containing the user name</param>
        /// <param name="arrBinaryItems">generic List array containing the binary items to be committed to the database</param>
        /// <returns>string containing the User Session ID</returns>
        public static string CreateSession(string strConnString, string strUserName, List<byte[]> arrBinaryItems, int p_iClientId)
        {
            UserSession objUserSession = CreateUserSession(strConnString, strUserName, p_iClientId);
            objUserSession.BinaryItems = CreateSessionBinaryItemCollection(objUserSession, arrBinaryItems);
            SaveUserSession(strConnString, objUserSession, p_iClientId);
            return objUserSession.SessionID;
        }

        /// <summary>
        /// Gets customized content from the Session database
        /// </summary>
        /// <returns>string containing the customized content</returns>
        public static string GetCustomContent(int iClientId, IConfiguration jsonConfig, ConnectionStrings connnectionStrings)
        {
            return GetCustomString("customize_custom", iClientId, jsonConfig, connnectionStrings);
        }


        /// <summary>
        /// Gets the string of customized content from the database
        /// </summary>
        /// <param name="strContentField">string containing the customization file
        /// to query</param>
        /// <returns>string containing the customized content</returns>
        public static string GetCustomString(string strContentField, int iClientId, IConfiguration configuration, ConnectionStrings connnectionStrings)
        {
            string strCustomContent = string.Empty;
            CacheCommonFunctions objCacheCommonFunctions = new CacheCommonFunctions(configuration);
            if (objCacheCommonFunctions.CheckIfKeyExists(strContentField, iClientId))
            {
                strCustomContent = objCacheCommonFunctions.RetreiveValueFromCache<string>(strContentField, iClientId);
            }
            else
            {
                using DbReader dbCustomContentRdr = GetCustomizedContent(strContentField, iClientId, configuration, connnectionStrings);
                while (dbCustomContentRdr.Read())
                {
                    strCustomContent = dbCustomContentRdr.GetString("CONTENT");
                    objCacheCommonFunctions.AddValue2Cache<object>(strContentField, iClientId, strCustomContent);
                }
            }

            return strCustomContent;
        }

        /// <summary>
        /// Gets a DbReader containing the specified customized content
        /// stored in the Session Database
        /// </summary>
        /// <param name="strContentField">string containing the customization file
        /// to query</param>
        /// <returns>DbReader containing the results of the customize query</returns>
        public static DbReader GetCustomizedContent(string strContentField, int iClientId, IConfiguration configuration, ConnectionStrings connnectionStrings)
        {
            ConfigurationInfo objConfigurationInfo = new ConfigurationInfo(configuration, connnectionStrings);
            string strSessionConnStr = objConfigurationInfo.GetSessionConnectionString(iClientId);
            StringBuilder strBldSQL = new StringBuilder();
            strBldSQL.Append(string.Format("SELECT CONTENT FROM CUSTOMIZE WHERE FILENAME='{0}'", strContentField));
            return DbFactory.ExecuteReader(strSessionConnStr, strBldSQL.ToString());
        }

        /// <summary>
        /// Gets custom settings from the Session database
        /// </summary>
        /// <returns>string containing the custom settings</returns>
        public static string GetCustomSettings(int iClientId, IConfiguration jsonConfig, ConnectionStrings connnectionStrings)
        {
            return GetCustomString("customize_settings", iClientId, jsonConfig, connnectionStrings);
        }

        private static Dictionary<string, UserSessionBinaryItem> CreateSessionBinaryItemCollection(UserSession objUserSession, List<byte[]> arrBinaryItems)
        {
            UserSessionBinaryItem objUserBinaryItem = CreateSessionBinaryItem(USER_OBJECT, arrBinaryItems[0], objUserSession.SessionRowID, "-1", objUserSession.LastChanged);
            UserSessionBinaryItem objUserBinaryItem2 = CreateSessionBinaryItem(USER_LIMITS_OBJECT, arrBinaryItems[1], objUserSession.SessionRowID, "-2", objUserSession.LastChanged);
            Dictionary<string, UserSessionBinaryItem> dictUserBinarySessions = new Dictionary<string, UserSessionBinaryItem>
            {
                { USER_OBJECT, objUserBinaryItem },
                { USER_LIMITS_OBJECT, objUserBinaryItem2 }
            };
            return dictUserBinarySessions;
        }

        private static UserSessionBinaryItem CreateSessionBinaryItem(string strBinaryName, byte[] arrBinaryValue, string strSessionRowID, string strBinaryRowID,
            string strLastChanged)
        {
            UserSessionBinaryItem objUserBinaryItem = new UserSessionBinaryItem() { SessionRowID = strSessionRowID, BinaryName = strBinaryName, BinaryValue = arrBinaryValue, SessionBinaryID = strBinaryRowID, LastChanged = strLastChanged };
            return objUserBinaryItem;
        }

        private static UserSession CreateUserSession(string strConnString, string strUserName, int p_iClientId)
        {
            UserSession objUserSession = new UserSession();
            StringBuilder strSessionIDSQL = new StringBuilder();

            objUserSession.SessionID = Utilities.GenerateGuid();

            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_ORACLE)
            {
                objUserSession.SessionRowID = DbFactory.ExecuteScalar(strConnString, "SELECT SEQ_SESSION_ROW_ID.NEXTVAL FROM DUAL").ToString();
            }
            else
            {
                objUserSession.SessionRowID = DbFactory.ExecuteScalar(strConnString, "SELECT MAX(NEXT_UNIQUE_ID) FROM SESSION_IDS si WHERE SYSTEM_TABLE_NAME='SESSIONS'").ToString();
            }

            objUserSession.LoginName = strUserName;
            objUserSession.LastChanged = Conversion.ToDbDateTime(DateTime.Now);

            // Update the Session ID in the Lookup table
            strSessionIDSQL.Append(string.Format("UPDATE SESSION_IDS SET NEXT_UNIQUE_ID = {0} WHERE SYSTEM_TABLE_NAME = 'SESSIONS'", Conversion.ConvertObjToInt(objUserSession.SessionRowID, p_iClientId) + 1));

            DbFactory.ExecuteNonQuery(strConnString, strSessionIDSQL.ToString(), new Dictionary<string, string>());

            return objUserSession;
        }

        /// <summary>
        /// Saves a User Session to the database
        /// </summary>
        /// <param name="strConnString">string containing the session database connection string</param>
        /// <param name="objUserSession">object instance to the UserSession object</param>
        private static void SaveUserSession(string strConnString, UserSession objUserSession, int p_iClientId)
        {
            StringBuilder strSessionSQL = new StringBuilder();
            StringBuilder strSessionBinarySQL = new StringBuilder();
            string strSessionBinaryKey = string.Empty;
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            strSessionSQL.Append("INSERT INTO SESSIONS (SID, SESSION_ROW_ID, LASTCHANGE)");
            strSessionSQL.Append(string.Format("VALUES ('{0}', {1}, '{2}')", objUserSession.SessionID, objUserSession.SessionRowID, objUserSession.LastChanged));

            DbFactory.ExecuteNonQuery(strConnString, strSessionSQL.ToString(), new Dictionary<string, string>());
            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_ORACLE)
            {
                foreach (KeyValuePair<string, UserSessionBinaryItem> kvp in objUserSession.BinaryItems)
                {
                    int intBinRowID = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(strConnString, "SELECT SEQ_SESSION_BINARY_ROW_ID.NEXTVAL FROM DUAL"), p_iClientId);
                    strSessionBinarySQL.Append("INSERT INTO SESSIONS_X_BINARY (SESSION_X_BIN_ROW_ID, SESSION_ROW_ID, BINARY_NAME, BINARY_VALUE)");
                    strSessionBinarySQL.Append(string.Format("VALUES ({0}, {1}, {2}, {3})", "~SESSION_BINARY_ID~", "~SESSION_ROW_ID~", "~BINARY_NAME~", "~BINARY_VALUE~"));

                    //Set the Session Binary Key that is in the Dictionary collection
                    strSessionBinaryKey = kvp.Key;
                    //PSARIN2: FIX Session violation issues 
                    dictParams.Add("SESSION_BINARY_ID", intBinRowID);
                    dictParams.Add("SESSION_ROW_ID", objUserSession.SessionRowID);
                    dictParams.Add("BINARY_NAME", objUserSession.BinaryItems[strSessionBinaryKey].BinaryName);
                    dictParams.Add("BINARY_VALUE", objUserSession.BinaryItems[strSessionBinaryKey].BinaryValue);
                    DbFactory.ExecuteNonQuery(strConnString, strSessionBinarySQL.ToString(), dictParams);

                    strSessionBinarySQL.Length = 0;
                    dictParams.Clear();
                }
            }
            else
            {
                foreach (KeyValuePair<string, UserSessionBinaryItem> kvp in objUserSession.BinaryItems)
                {
                    strSessionBinarySQL.Append("INSERT INTO SESSIONS_X_BINARY (SESSION_ROW_ID, BINARY_NAME, BINARY_VALUE)");
                    strSessionBinarySQL.Append(string.Format("VALUES ({0}, {1}, {2})", "~SESSION_ROW_ID~", "~BINARY_NAME~", "~BINARY_VALUE~"));

                    strSessionBinaryKey = kvp.Key;
                    //PSARIN2: FIX Session violation issues 
                    dictParams.Add("SESSION_ROW_ID", objUserSession.SessionRowID);
                    dictParams.Add("BINARY_NAME", objUserSession.BinaryItems[strSessionBinaryKey].BinaryName);
                    dictParams.Add("BINARY_VALUE", objUserSession.BinaryItems[strSessionBinaryKey].BinaryValue);

                    DbFactory.ExecuteNonQuery(strConnString, strSessionBinarySQL.ToString(), dictParams);

                    strSessionBinarySQL.Length = 0;
                    dictParams.Clear();
                }//foreach
            }
        }

        /// <summary>
        /// Removes the user's session information from the database
        /// </summary>
        /// <param name="strConnString">string containing the session database connection string</param>
        /// <param name="strSessionID">string containing the current session ID</param>
        /// <param name="strUserName">string containing the user's login name</param>
        public static void RemoveSession(string strConnString, string strSessionID)
        {
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM SESSIONS_X_BINARY WHERE SESSION_ROW_ID =(SELECT SESSION_ROW_ID FROM SESSIONS WHERE SID='{0}')", strSessionID));
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM SESSIONS WHERE SID='{0}'", strSessionID));
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM SM_USER_DATA WHERE SID='{0}'", strSessionID));
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM JWT WHERE CLIENT_ID='{0}'", strSessionID));
        }

        /// <summary>
        /// Returns all the Sessions with their related information.Used by the 
        /// administrator to get the information for all the users that are logged in.
        /// </summary>
        /// <returns>a generic List collection that contains the information about all the sessions.
        /// </returns>
        public static List<UserSession> GetAllSessions(string strConnString)
        {

            List<UserSession> arrUserSessions = new List<UserSession>();
            string sSQL = "SELECT DISTINCT(S.SID) FROM SESSIONS S , SESSIONS_X_BINARY SXB WHERE S.SESSION_ROW_ID = SXB.SESSION_ROW_ID";
            using (DbReader objReader = DbFactory.ExecuteReader(strConnString, sSQL))   // added by csingh7  MITS 18646 : End
            {
                while (objReader.Read())
                {
                    UserSession objUserSession = GetSessionNoTimestampUpdate(strConnString, objReader["SID"].ToString());

                    if (objUserSession != null)
                    {
                        arrUserSessions.Add(objUserSession);
                    }
                }
            }

            return arrUserSessions;
        }

        /// <summary>
        /// Gets the existing User Session and populates the UserSession object
        /// </summary>
        /// <param name="strConnString">string containing the session database connection string</param>
        /// <param name="strSessionID">string containing the current user session ID</param>
        /// <param name="strUserName">string containing the user's login name</param>
        /// <returns>UserSession object containing all of the populated properties</returns>
        public static UserSession GetSessionNoTimestampUpdate(string strConnString, string strSessionID)
        {
            StringBuilder strSessionSQL = new StringBuilder();

            strSessionSQL.Append("SELECT * FROM SESSIONS s ");
            strSessionSQL.Append("INNER JOIN SESSIONS_X_BINARY sxb ON ");
            strSessionSQL.Append("s.SESSION_ROW_ID = sxb.SESSION_ROW_ID ");
            strSessionSQL.Append("INNER JOIN JWT jwt ON ");
            strSessionSQL.Append("jwt.CLIENT_ID = s.SID ");
            strSessionSQL.Append(string.Format("WHERE SID = '{0}'", "~SESSION_ID~"));
            strSessionSQL.Append(" AND jwt.AUDIENCE =  'rmAUX'");

            Dictionary<string, string> dictParams = new Dictionary<string, string>
            {
                { "SESSION_ID", strSessionID }
            };

            UserSession objUserSession = null;
            Dictionary<string, UserSessionBinaryItem> dictSessionBinaryItems = new Dictionary<string, UserSessionBinaryItem>();
            using (DbReader dbReader = DbFactory.ExecuteReader(strConnString, strSessionSQL.ToString(), dictParams))
            {
                while (dbReader.Read())
                {
                    if (objUserSession == null)
                    {
                        objUserSession = new UserSession();
                    }

                    UserSessionBinaryItem objUserBinaryItem = new UserSessionBinaryItem();
                    objUserSession.SessionID = dbReader["SID"].ToString();
                    objUserSession.LastChanged = dbReader["LASTCHANGE"].ToString();
                    objUserSession.SessionRowID = dbReader["SESSION_ROW_ID"].ToString();
                    objUserSession.LoginName = dbReader["LOGIN_NAME"].ToString();
                    objUserSession.DsnId = dbReader["DSNID"].ToString();
                    objUserSession.ProtectedToken = dbReader["PROTECTED_TICKET"].ToString();
                    objUserBinaryItem.BinaryName = dbReader["BINARY_NAME"].ToString();
                    objUserBinaryItem.BinaryValue = dbReader.GetAllBytes("BINARY_VALUE");
                    objUserBinaryItem.SessionBinaryID = dbReader["SESSION_X_BIN_ROW_ID"].ToString();
                    objUserBinaryItem.SessionRowID = dbReader["SESSION_ROW_ID"].ToString();
                    AddBinaryItemsToDictionary(ref dictSessionBinaryItems, objUserBinaryItem.BinaryName, objUserBinaryItem);
                }
            }
            if (objUserSession != null)
            {
                objUserSession.BinaryItems = dictSessionBinaryItems;
            } 

           return objUserSession;
        }

        /// <summary>
        /// Adds selected Binary Items to the Dictionary collection
        /// </summary>
        /// <param name="dictUserBinaryItems"></param>
        /// <param name="objUserSessionBin"></param>
        private static void AddBinaryItemsToDictionary(ref Dictionary<string, UserSessionBinaryItem> dictUserBinaryItems, string strBinaryNameKey, UserSessionBinaryItem objUserSessionBin)
        {
            if (!dictUserBinaryItems.ContainsKey(strBinaryNameKey))
            {
                dictUserBinaryItems.Add(strBinaryNameKey, objUserSessionBin);
            }
        }

        /// <summary>
        /// Gets Session Manager Logs
        /// </summary>
        /// <param name="strConnString">Connection String</param>
        /// <returns></returns>
        public static DataTable ExternalLogOutDetails(string strConnString)
        {
            string sSQL = string.Empty;
            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_SQLSRVR)
                sSQL = "SELECT TOP(7) * FROM SESSION_MANAGER_LOGS ORDER BY DATE_EXECUTED DESC";
            DataTable dataTable = new DataTable();
            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_ORACLE)
                sSQL = "SELECT DATE_EXECUTED, FIRST_EXECUTED, LAST_EXECUTED FROM SESSION_MANAGER_LOGS ORDER BY DATE_EXECUTED DESC WHERE ROWNUM <= 7";

            using (DbReader objReader = DbFactory.ExecuteReader(strConnString, sSQL))
            {
                dataTable.Load(objReader);
            }
            return dataTable;
        }

        /// <summary>
        /// Gets Session Manager Logs
        /// </summary>
        /// <param name="strConnString">Connection String</param>
        /// <param name="date">Logs after date</param>
        /// <returns></returns>
        public static DataTable ExternalLogOutDetails(string strConnString, string date)
        {
            string sSQL = string.Empty;
            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_SQLSRVR)
                sSQL = String.Format("SELECT * FROM SESSION_MANAGER_LOGS WHERE DATE_EXECUTED >= {0} ORDER BY DATE_EXECUTED DESC", date);
            DataTable dataTable = new DataTable();
            if (DbFactory.GetDatabaseType(strConnString) == eDatabaseType.DBMS_IS_ORACLE)
                sSQL = String.Format("SELECT DATE_EXECUTED, FIRST_EXECUTED, LAST_EXECUTED FROM SESSION_MANAGER_LOGS WHERE DATE_EXECUTED >= '{0}' ORDER BY DATE_EXECUTED DESC ", date);

            using (DbReader objReader = DbFactory.ExecuteReader(strConnString, sSQL))
            {
                dataTable.Load(objReader);
            }
            return dataTable;
        }

        /// <summary>
        /// Removes the user's session Manager's information from the database
        /// </summary>
        /// <param name="strConnString">string containing the session database connection string</param>
        /// <param name="dateExecuted">Date Executed.</param>
        public static void RemoveSessionManager(string strConnString, string dateExecuted)
        {
            DbFactory.ExecuteNonQuery(strConnString, String.Format("DELETE FROM SESSION_MANAGER_LOGS WHERE DATE_EXECUTED < '{0}'", dateExecuted));
        }

    }
}