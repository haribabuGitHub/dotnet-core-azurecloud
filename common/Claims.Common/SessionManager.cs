using Claims.Db;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common
{
    /// <summary>
    /// SessionManager class contains the properties and methods to manipulate the
    /// Custom Session Object.
    /// </summary>
    public class SessionManager : IDisposable
    {
        private bool isDisposed = false;
        private Hashtable m_BinaryItems = null;
        private string m_sConnectionString = string.Empty, m_sSID = string.Empty;

        /// <summary>
        /// Returns the connection string.
        /// </summary>
        public string ConnectionString
        {
            get
            {
                return m_sConnectionString;
            }
        }

        /// <summary>
        /// Used to get/set the UserData.
        /// </summary>
        public int UserData1
        {
            get;
            set;
        }

        public Hashtable BinaryItems
        {
            get
            {
                return m_BinaryItems;
            }//get
        }//property: BinaryITems

        /// <summary>
        /// Used to get the SessionId.
        /// </summary>
        public string SessionId
        {
            get;
            set;
        }

        public int SessionRowId
        {
            get;
            set;
        }//

        /// <summary>
        /// Used to get/set the time when the Session was last changed.
        /// </summary>
        public string LastChanged
        {
            get;
            set;
        }

        /// <summary>
        /// Constructor for SessionManager class.
        /// </summary>
        /// <param name="strSessionConnString">connection string to the RMXSession database</param>
        public SessionManager(string strSessionConnString)
        {
            m_sConnectionString = strSessionConnString;
        }

        /// <summary>
        /// Dispose method to destroy all open
        /// managed and unmanaged resources in the class
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Protected method following IDisposable pattern
        /// for destroying managed and unmanaged resources
        /// </summary>
        /// <param name="disposing">boolean indicating whether or not the Dispose method was explicitly
        /// called on the class/object</param>
        protected virtual void Dispose(bool disposing)
        {

            if (!isDisposed)
            {
                if (disposing)
                {
                    m_BinaryItems = null;
                    m_sConnectionString = null;
                    m_sSID = null;
                }
            }
            isDisposed = true;
        }

        /// <summary>
        /// Class destructor in the event that the Dispose method
        /// is not called on the class
        /// </summary>
        ~SessionManager()
        {
            Dispose(false);
        }

        /// <summary>
        /// Used to get individual Binary items by name.
        /// </summary>
        public byte[] GetBinaryItem(string name)
        {
            if (m_BinaryItems.ContainsKey(name))
                return (m_BinaryItems[name] as BinaryItem).Bytes;

            return null;
        }

        /// <summary>
        /// Used to get individual Binary items by name.
        /// </summary>
        public void SetBinaryItem(string name, byte[] bytes, int p_iClientId)
        {
            if (m_BinaryItems.ContainsKey(name)) //Existing Item
            {
                BinaryItem tmp = (m_BinaryItems[name] as BinaryItem);
                tmp.BinaryName = name;
                tmp.IsDirty = true;
                tmp.Bytes = (byte[])bytes.Clone();
                tmp.SessionRowId = this.SessionRowId;
                m_BinaryItems[name] = tmp;

                SaveSessionBinary(false, tmp, p_iClientId);
            }
            else //New Item
            {
                BinaryItem tmp = new BinaryItem();
                tmp.BinaryName = name;
                tmp.IsDirty = true;
                tmp.IsNew = true;
                tmp.Bytes = (byte[])bytes.Clone();
                //  tmp.SessionXBinaryRowId = this.GetNextUID("SESSIONS_X_BINARY");//skhare7 Perf violation of binary key
                tmp.SessionRowId = this.SessionRowId;
                m_BinaryItems.Add(name, tmp);

                SaveSessionBinary(true, tmp, p_iClientId);
            }
        }

        /// <summary>
        /// Used to remove individual Binary items by name.
        /// </summary>
        public void RemoveBinaryItem(string name)
        {
            if (m_BinaryItems.ContainsKey(name))
            {
                DbFactory.ExecuteNonQuery(m_sConnectionString, String.Format("DELETE FROM SESSIONS_X_BINARY WHERE SESSION_X_BIN_ROW_ID = {0}", (m_BinaryItems[name] as BinaryItem).SessionXBinaryRowId), new Dictionary<string, string>());

                m_BinaryItems.Remove(name);
            }
        }

        /// <summary>
        /// Saves a Session Binary back into the Sessions_X_Binary table
        /// </summary>
        /// <param name="blnIsNewRecord"></param>
        /// <param name="item"></param>
        private void SaveSessionBinary(bool blnIsNewRecord, BinaryItem item, int p_iClientId)
        {
            StringBuilder strSessionBinarySQL = new StringBuilder();
            Dictionary<string, object> dictParams = new Dictionary<string, object>();

            if (blnIsNewRecord)
            {
                if (DbFactory.GetDatabaseType(m_sConnectionString) == eDatabaseType.DBMS_IS_ORACLE)
                {
                    int intBinRowID = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(m_sConnectionString, "SELECT SEQ_SESSION_BINARY_ROW_ID.NEXTVAL FROM DUAL"), p_iClientId);
                    strSessionBinarySQL.Append("INSERT INTO SESSIONS_X_BINARY (SESSION_X_BIN_ROW_ID, SESSION_ROW_ID, BINARY_NAME, BINARY_VALUE)");
                    strSessionBinarySQL.Append(string.Format("VALUES ({0}, {1}, {2}, {3})", "~SESSION_BINARY_ID~", "~SESSION_ROW_ID~", "~BINARY_NAME~", "~BINARY_VALUE~"));
                    dictParams.Add("SESSION_BINARY_ID", intBinRowID);
                    dictParams.Add("SESSION_ROW_ID", item.SessionRowId);
                    dictParams.Add("BINARY_NAME", item.BinaryName);
                    dictParams.Add("BINARY_VALUE", item.Bytes);

                    DbFactory.ExecuteNonQuery(m_sConnectionString, strSessionBinarySQL.ToString(), dictParams);

                    strSessionBinarySQL.Length = 0;
                    dictParams.Clear();
                }
                else
                {
                    strSessionBinarySQL.Append("INSERT INTO SESSIONS_X_BINARY (SESSION_ROW_ID, BINARY_NAME, BINARY_VALUE)");
                    strSessionBinarySQL.Append(string.Format("VALUES ({0}, {1}, {2})", "~SESSION_ROW_ID~", "~BINARY_NAME~", "~BINARY_VALUE~"));
                    dictParams.Add("SESSION_ROW_ID", item.SessionRowId);
                    dictParams.Add("BINARY_NAME", item.BinaryName);
                    dictParams.Add("BINARY_VALUE", item.Bytes);
                    DbFactory.ExecuteNonQuery(m_sConnectionString, strSessionBinarySQL.ToString(), dictParams);

                    strSessionBinarySQL.Length = 0;
                    dictParams.Clear();
                }
            }
            else
            {
                strSessionBinarySQL.Append("UPDATE SESSIONS_X_BINARY ");
                strSessionBinarySQL.Append(string.Format("SET BINARY_VALUE = {0} ", "~BINARY_VALUE~"));
                strSessionBinarySQL.Append(string.Format("WHERE SESSION_ROW_ID = {0} ", "~SESSION_ROW_ID~"));
                strSessionBinarySQL.Append(string.Format("AND BINARY_NAME = {0} ", "~BINARY_NAME~"));
                dictParams.Add("BINARY_VALUE", item.Bytes);
                dictParams.Add("SESSION_ROW_ID", item.SessionRowId);
                dictParams.Add("BINARY_NAME", item.BinaryName);

                DbFactory.ExecuteNonQuery(m_sConnectionString, strSessionBinarySQL.ToString(), dictParams);
            }
        }

        public static SessionManager LoadSession(string strSessionID, int iClientId, ConnectionStrings ConnectionStringKeys)
        {
            if (string.IsNullOrEmpty(strSessionID))
            {
                throw new Exception("User's session was not successfully established.  Please verify your settings and try again.");
            }

            SessionManager objSessionMgr = new SessionManager(ConnectionStringKeys.SessionDataSource);
            if (!objSessionMgr.LoadSessoinData(strSessionID, iClientId, ConnectionStringKeys.SessionDataSource))
            {
                objSessionMgr = null;
            }

            if (objSessionMgr != null)
            {
                string sLastChanged = Conversion.ToDbDateTime(DateTime.Now);
                DbFactory.ExecuteNonQuery(ConnectionStringKeys.SessionDataSource, String.Format("UPDATE SESSIONS SET LASTCHANGE = '{0}' WHERE SESSION_ROW_ID={1}", sLastChanged, objSessionMgr.SessionRowId));
            }
            
            return objSessionMgr;
        }

        /// <summary>
        /// Method used to load actul sessoin data
        /// </summary>
        /// <param name="strSessionID"></param>
        /// <returns></returns>
        private bool LoadSessoinData(string strSessionID, int p_iClientId, string sessionConStr)
        {
            bool bLoad = false;
            m_BinaryItems = new Hashtable();
            StringBuilder strSessionSQL = new StringBuilder();
            strSessionSQL.Append("SELECT * FROM SESSIONS s ");
            strSessionSQL.Append("INNER JOIN SESSIONS_X_BINARY sxb ON ");
            strSessionSQL.Append("s.SESSION_ROW_ID = sxb.SESSION_ROW_ID ");
            strSessionSQL.Append(string.Format("WHERE SID = {0}", "~SESSION_ID~"));
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            dictParams.Add("SESSION_ID", strSessionID);

            using (DbReader objReader = DbFactory.ExecuteReader(sessionConStr, strSessionSQL.ToString(), dictParams))
            {
                while (objReader.Read())
                {
                    if (!bLoad)
                    {
                        this.UserData1 = Conversion.ConvertObjToInt(objReader["USERDATA1"], p_iClientId);
                        this.SessionId = strSessionID;
                        this.LastChanged = Conversion.ConvertObjToStr(objReader["LASTCHANGE"]);
                        this.SessionRowId = Conversion.ConvertObjToInt(objReader["SESSION_ROW_ID"], p_iClientId);
                    }

                    bLoad = true;
                    BinaryItem objItem = new BinaryItem();
                    objItem.IsDirty = false;
                    objItem.IsNew = false;
                    objItem.SessionRowId = this.SessionRowId;
                    objItem.SessionXBinaryRowId = objReader.GetInt("SESSION_X_BIN_ROW_ID");
                    objItem.Bytes = objReader.GetAllBytes("BINARY_VALUE");
                    objItem.BinaryName = objReader.GetString("BINARY_NAME");
                    if (!m_BinaryItems.Contains(objItem.BinaryName))
                    {
                        m_BinaryItems.Add(objItem.BinaryName, objItem);
                    }
                }
            }

            return bLoad;
        }

        /// <summary>
        /// BinaryItem Storage class
        /// </summary>
        private class BinaryItem
        {
            public byte[] Bytes;
            //public string BinaryType;
            public string BinaryName;
            public int SessionRowId;
            public int SessionXBinaryRowId;
            public bool IsDirty;
            public bool IsNew;
        }
    }
}
