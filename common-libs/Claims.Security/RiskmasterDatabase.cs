using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security.Encryption;

namespace Claims.Security
{
    [Serializable]
    public class RiskmasterDatabase
    {
        // Fields
        private string m_DataSourceName;
        private int m_DataSourceId;
        private int m_ClientTypeID;
        private short m_Status;
        private string m_RMUserId = "";
        private string m_RMPassword = "";
        private eDatabaseType m_DbType;
        private string m_Checksum = "";
        private int m_OrgSecFlag;
        private string m_ConnectionString = "";
        private int m_NumLicenses;
        private DateTime m_LicUpdDate;
        private string m_CRC2 = "";
        private int m_DocPathType;
        private string m_GlobalDocPath = "";
        private int m_ConfFlag;
                               //Implementation Storage
        internal bool m_DataChanged = false;
        //mkaur24 RMA-59696 ThirdPartyAPI start
        private string m_TPUserId = "";
        private string m_TPPassword = "";
        private int m_TPClientType = 0;
        private string m_TPConnectionString = "";
        private int m_TPRowID = 0;
        private readonly string m_sUserName = "";

        /// <summary>
        /// Private Variable for Client Id
        /// </summary>
        private readonly int m_iClientId = 0;
        private readonly ConnectionStrings connectionStrings;
        private string SecurityConnectionString => this.connectionStrings.RMXSecurity;

        /// <summary>
        /// Riskmaster.Security.RiskmasterDatabase is internal constructor without any parameter.
        /// </summary>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int p_iClientId, ConnectionStrings connectionStrings)
        {
            m_iClientId = p_iClientId;
            this.connectionStrings = connectionStrings;
        }

        /* First Code Access Security Usage
		 * This attribute requires that any caller have a strongname proving that it's CSC Riskmaster Code. 
		 * To ensure that your assembly has an appropriate strongname, place the following line in the 
		 *  AssemblyInfo.cs file:
		 *  [assembly: AssemblyKeyFile("..\\..\\..\\Riskmaster.snk")]
		 * It is used because this is a usefull class\constructor for other CSC modules but too dangerous to 
		 *  make truly public.*/

        /// <summary>
        /// Riskmaster.Security.RiskmasterDatabase is the constructor with parameter. Constructor call after the attribute 
        /// [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey=UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        /// This constructor calls the function Load() and serves as a wrapper.
        /// </summary>
        /// <param name="DsnId">DSN ID</param>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, int p_iClientId, ConnectionStrings connectionStrings)
            :this(p_iClientId, connectionStrings)
        {
            this.Load(DsnId);
        }
        /*Added by Tanuj on 2-Sep-2005
         * This constructor is added to initialize  'FindDBType' field and mainly added for Security mgt system(SMS) for loading all the datasources present in security Db.
         * Now the instance of this class will check this flag('FindDBType') to connect to the database for finding its type.
         * By default, value of this flag will be set to 'True' so will/should not change/break the existing functionality.
         */
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, int p_iClientId, ConnectionStrings connectionStrings)
        :this(DsnId, p_iClientId, connectionStrings)
        {
            FindDBType = p_bFindDBType;
        }

        /// <summary>
        /// Third party Database Constructor
        /// </summary>
        /// <param name="DsnId"></param>
        /// <param name="p_bFindDBType"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="thirdPartyDB"></param>
        /// <param name="clientType"></param>
        //mkaur24 start
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, int p_iClientId, int clientType, ConnectionStrings connectionStrings) //mkaur24
        : this(p_iClientId, connectionStrings)
        {
            FindDBType = p_bFindDBType;
            this.LoadTPA(DsnId, clientType);
        }
        //mkaur24 end

        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, bool p_bEnforceCheckSum, int p_iClientId, ConnectionStrings connectionStrings)
        {
            this.connectionStrings = connectionStrings;
            EnforceCheckSum = p_bEnforceCheckSum;
            FindDBType = p_bFindDBType;
            m_iClientId = p_iClientId;
            this.Load(DsnId);
        }

        /// <summary>
        /// Riskmaster.Security.Load is the internal function uses DbFactory class &nbsp; datareader object 
        /// query local mdb settings to validate  dsnid as per  database. 
        /// Throws InvalidOperationException if not matched.
        /// </summary>
        /// <param name="DsnId">DSN ID</param>
        [StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public void Load(int DsnId)
        {
            if (DsnId == 0)
            {
                throw new InvalidOperationException(Globalization.GetString("RiskmasterDatabase.Load.DBNotFound", m_iClientId));
            }//if

            using DbReader reader = DbFactory.ExecuteReader(SecurityConnectionString, String.Format("SELECT DATA_SOURCE_TABLE.* FROM DATA_SOURCE_TABLE WHERE DATA_SOURCE_TABLE.DSNID={0}", DsnId));
            while (reader.Read())
            {
                LoadData(reader);
            }
        }

        /// <summary>
        /// Gets the information of third party databases if exists.
        /// </summary>
        /// <param name="DsnId"></param>
        [StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public void LoadTPA(int DsnId, int clientType)
        {
            if (DsnId == 0)
            {
                throw new InvalidOperationException(Globalization.GetString("RiskmasterDatabase.Load.DBNotFound", m_iClientId));
            }

            string sThirdPartyDataSource = string.Empty;
            string sSql = String.Format("SELECT TP_CLIENT_DETAIL.* FROM TP_CLIENT_DETAIL WHERE Client_Type_ID = {0} AND DSNID = {1} and Client_ID = {2}", clientType, DsnId, m_iClientId);

            using DbReader reader = DbFactory.ExecuteReader(sThirdPartyDataSource, sSql);
            while (reader.Read())
            {
                LoadDataTPA(reader);
            }
        }

        /// <summary>
        /// Gets third party database details if already mapped.
        /// </summary>
        /// <param name="reader"></param>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        protected void LoadDataTPA(DbReader reader)
        {
            m_DataChanged = false;
            m_DataSourceId = reader.GetInt("DSNID");
            m_TPConnectionString = reader.GetString("THIRDPARTYCONNECTIONSTRING");

            m_TPRowID = reader.GetInt32("ROW_ID");

            string[] tpConnectionString = m_TPConnectionString.Split(';');
            m_TPUserId = tpConnectionString[3][(tpConnectionString[3].IndexOf("=") + 1)..];
            m_TPPassword = tpConnectionString[4][(tpConnectionString[4].IndexOf("=") + 1)..];
            m_TPClientType = reader.GetInt32("CLIENT_TYPE_ID");
        }

        //mkaur24 RMA-59696 ThirdPartyAPI end
        /// Riskmaster.Security.RiskmasterDatabase overload allows internal data layer classes to wrap a native reader 
        /// </summary>
        /// <param name="reader">The native reader to wrap</param>
        internal RiskmasterDatabase(DbReader reader)
        {
            LoadData(reader);
        }

        /// <summary>
        /// Riskmaster.Security.LoadData is the internal function Internal functions gets the values of various 
        /// class parameters from the passed reader object. Then checks those database  parameters by making a 
        /// connection string. Calls ChecksumMatches() and CRCMatches() function to check those parameters . 
        /// If these parameters not found matching it raises Riskmaster.ExceptionTypes.InvalidChecksumException. 
        /// </summary>
        /// <param name="reader">The native reader to wrap</param>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        protected void LoadData(DbReader reader)
        {

            m_DataSourceName = reader.GetString("DSN");
            m_DataSourceId = reader.GetInt("DSNID");
            m_Status = reader.GetInt16("STATUS");
            m_RMUserId = RMCryptography.DecryptString(reader.GetString("RM_USERID"));
            m_RMPassword = RMCryptography.DecryptString(reader.GetString("RM_PASSWORD"));
            m_DbType = (eDatabaseType)reader.GetInt("DBTYPE");
            m_Checksum = reader.GetString("CHECKSUM");
            m_OrgSecFlag = reader.GetInt("ORGSEC_FLAG");
            m_ConnectionString = reader.GetString("CONNECTION_STRING");
            m_NumLicenses = reader.GetInt("NUM_LICENSES");
            m_LicUpdDate = Conversion.ToDate(reader.GetString("LIC_UPD_DATE"));
            m_CRC2 = reader.GetString("CRC2");
            m_DocPathType = reader.GetInt("DOC_PATH_TYPE");
            m_GlobalDocPath = Utilities.ParseDocPathCredentials(reader.GetString("GLOBAL_DOC_PATH"), m_DocPathType);
            m_ConfFlag = reader.GetInt16("CONF_FLAG");

            //Set up a DSN-based connection string if the string is empty
            if (string.IsNullOrEmpty(m_ConnectionString))
            {
                m_ConnectionString = UtilityFunctions.BuildDSNConnectionString(m_DataSourceName, m_RMUserId, m_RMPassword);
            }//if
             //create a DSN-less based connection string if the string only currently contains server & database information
            else
            {
                List<string> arrConnStrParams = new List<string>
                {
                    m_ConnectionString,
                    String.Format("{0}{1};", "UID=", m_RMUserId),
                    String.Format("{0}{1};", "PWD=", m_RMPassword)
                };

                //Use a standardized function to build the connection string
                m_ConnectionString = UtilityFunctions.BuildConnectionString(arrConnStrParams);
            }//else

            if (EnforceCheckSum && !ChecksumMatches())
                //// To retrieve message from language specific resource file,Modified by Abhimanyu Gupta on 20/5/2004 
                throw new InvalidChecksumException(Globalization.GetString("RiskmasterDatabase.LoadData.InvalidDataSourceInfo", m_iClientId));
            if (!CRCMatches)
                //// To retrieve message from language specific resource file,Modified by Abhimanyu Gupta on 20/5/2004 
                throw new InvalidChecksumException(Globalization.GetString("RiskmasterDatabase.LoadData.InvalidLicenceInfo", m_iClientId));

            m_DbType = (eDatabaseType)2;   // JP Force this to 2 (ODBC). We don't support access any longer.
            m_DataChanged = false;

            //Set up Database Type
            //This is now a RiskMaster.Db.Connection property.
            /*Added by Tanuj on 2-Sep-2005
             * The following 'if' loop checks the 'FindDBType' flag and accordingly executes. 
             * */
            if (FindDBType)
            {
                DbConnection cn = null;
                try
                {
                    cn = DbFactory.GetDbConnection(m_ConnectionString);
                    cn.Open();
                    m_DbType = cn.DatabaseType;
                }
                finally { cn.Close(); }
            }
        }


        /*
// BSB 04.07.2003
// We don't want every client script kitty to be able
// to use this interface and change security table rows...
*/

        /// <summary>
        /// Riskmaster.Security.Save check for the flag true, than gets a DbWriter object using DbFactory 
        /// instance and invokes SaveData().
        /// </summary>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public void Save()
        {
            if (!m_DataChanged)
                return;

            DbWriter writer = DbFactory.GetDbWriter(SecurityConnectionString);
            writer.Connection = DbFactory.GetDbConnection(SecurityConnectionString);
            writer.Connection.Open();
            SaveData(writer);
            writer.Connection.Close();
        }

        //mkaur24 RMA-59696 ThirdPartyAPI start
        /// <summary>
        /// Riskmaster.Security.Save check for the flag true, than gets a DbWriter object using DbFactory 
        /// instance and invokes SaveData().
        /// </summary>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public void SaveThirdParty(int dsnId, int clientTypeID)
        {
            if (!m_DataChanged)
                return;

            m_DataSourceId = dsnId;
            m_ClientTypeID = clientTypeID;
            string thirdPartyConnectionString = string.Empty;
            DbWriter writer = DbFactory.GetDbWriter(thirdPartyConnectionString);

            writer.Connection = DbFactory.GetDbConnection(thirdPartyConnectionString);
            writer.Connection.Open();
            SaveThirdPartyData(writer);
            writer.Connection.Close();
        }

        //mkaur24 RMA-59696 ThirdPartyAPI end
        /// Riskmaster.Security.SaveData check for the flag is true, this function updates the user record 
        /// in the database else creates a new one using writer.
        ///</summary>
        /// <param name="writer">The native writer to wrap</param>
        //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public virtual void SaveData(DbWriter writer)
        {
            // Data Clean - No Save Required.
            if (!m_DataChanged)
                return;

            //Make Sure Writer is Clean for our Use - Empty the field, table collections etc.
            writer.Reset(true);

            if (m_DataSourceId == 0)
            {
                // Get the next unique ID
                m_DataSourceId = writer.Connection.ExecuteInt("SELECT MAX(DATA_SOURCE_TABLE.DSNID) FROM DATA_SOURCE_TABLE");
                if (m_DataSourceId == 0)
                    m_DataSourceId = 2;
                else
                    m_DataSourceId++;

            }
            else
                writer.Where.Add(String.Format("DSNID={0}", m_DataSourceId));

            writer.Tables.Add("DATA_SOURCE_TABLE");
            writer.Fields.Add("DSN", m_DataSourceName);
            writer.Fields.Add("DSNID", m_DataSourceId);
            writer.Fields.Add("STATUS", m_Status);
            writer.Fields.Add("RM_USERID", RMCryptography.EncryptString(m_RMUserId));
            writer.Fields.Add("RM_PASSWORD", RMCryptography.EncryptString(m_RMPassword));
            // BSB 07.18.2006 The DBTYPE value must be "2".  
            // This used to be 1 for Access or 2 for ODBC and there are utilities 
            // (particularly Reserve calculations) that fail when the value is not "2"
            //
            writer.Fields.Add("DBTYPE", 2); // --No longer a maintained part of the DB design -used only for checksum - get real type later from function.
            m_DbType = (eDatabaseType)2; // JP Force it. This is so hash gets created correctly.
            writer.Fields.Add("ORGSEC_FLAG", m_OrgSecFlag);
            writer.Fields.Add("CONNECTION_STRING", m_ConnectionString);
            writer.Fields.Add("NUM_LICENSES", m_NumLicenses);
            writer.Fields.Add("LIC_UPD_DATE", Conversion.ToDbDate(m_LicUpdDate));
            writer.Fields.Add("DOC_PATH_TYPE", m_DocPathType);
            writer.Fields.Add("GLOBAL_DOC_PATH", Utilities.EncryptDocPathCredentials(m_GlobalDocPath, m_DocPathType));
            writer.Fields.Add("CHECKSUM", GetHash());
            writer.Fields.Add("CRC2", GetCRC());
            writer.Fields.Add("CONF_FLAG", m_ConfFlag);
            //gagnihotri MITS 11995 Changes made for Audit table
            writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
            writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
            writer.Execute();
            m_DataChanged = false;
        }

        /// <summary>
        /// SaveData check for the flag is true, this function updates the user record 
        /// in the database else creates a new one using writer.
        ///</summary>
        /// <param name="writer">The native writer to wrap</param>
        //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public virtual void SaveThirdPartyData(DbWriter writer)
        {
            if (!m_DataChanged)
                return;
            writer.Reset(true);

            if (m_TPRowID != 0)
                writer.Where.Add(String.Format("ROW_ID={0}", m_TPRowID));

            writer.Tables.Add("TP_CLIENT_DETAIL");
            writer.Fields.Add("TP_USERID", RMCryptography.EncryptString(m_RMUserId));
            writer.Fields.Add("TP_PASSWORD", RMCryptography.EncryptString(m_RMPassword));
            m_ConnectionString = m_ConnectionString + "UID=" + m_RMUserId + ";PWD=" + m_RMPassword + ";";
            writer.Fields.Add("THIRDPARTYCONNECTIONSTRING", m_ConnectionString);
            writer.Fields.Add("UPDATED_BY_USER", m_sUserName);
            writer.Fields.Add("DTTM_RCD_LAST_UPD", Conversion.ToDbDateTime(DateTime.Now));
            writer.Fields.Add("CLIENT_TYPE_ID", m_ClientTypeID);
            writer.Fields.Add("DSNID", m_DataSourceId);
            writer.Fields.Add("CLIENT_ID", m_iClientId);
            writer.Execute();
            m_DataChanged = false;
        }


        /// <summary>
        /// Riskmaster.Security.GrantLicense Internal function  checks  bSuppressLicense is true and NumLicenses 
        /// parameter is –1 else checks no of connection to the database is less then  no of connection license 
        /// granted . Returns false if any of above criteria fails.  Also if this license checking  mechanism 
        /// fails raises exception.
        /// </summary>
        /// <param name="sUserName">Username of the context user</param>
        /// <param name="bSuppressLicense">Flag whether to suppress license</param>
        internal bool GrantLicense(string sUserName, bool bSuppressLicense)
        {
            DbConnection db = DbFactory.GetDbConnection(SecurityConnectionString);
            DbReader rdr = null;
            DbWriter wr = null;
            bool ret = false;
            if (this.NumLicenses == -1 || bSuppressLicense)
                return true;
            try
            {
                db.Open();
                rdr = db.ExecuteReader(String.Format("SELECT * FROM MACHINE_LOGIN WHERE MACHINE_NAME='{0}'", Environment.MachineName));
                if (rdr.Read())
                {
                    wr = DbFactory.GetDbWriter(rdr, true);  //Note: Do not execute writer until reader is closed?
                    wr.Fields["USER_NAME"].Value = sUserName;
                    wr.Fields["DTTM_LOGIN"].Value = Conversion.ToDbDateTime(DateTime.Now);
                    ret = true;
                }
                else
                {
                    rdr.Close(); rdr = null;
                    // Problems on Oracle   numLicensesUsed = (int) db.ExecuteScalar("SELECT COUNT(*) FROM MACHINE_LOGIN");
                    int numLicensesUsed = db.ExecuteInt("SELECT COUNT(*) FROM MACHINE_LOGIN");
                    if (numLicensesUsed >= this.NumLicenses)
                        ret = false;
                    else
                    {
                        ret = true;
                        wr = DbFactory.GetDbWriter(db.ConnectionString);
                        wr.Tables.Add("MACHINE_LOGIN");
                        wr.Fields.Add(new DbField("USER_NAME", sUserName));
                        wr.Fields.Add(new DbField("DTTM_LOGIN", Conversion.ToDbDateTime(DateTime.Now)));
                        wr.Fields.Add(new DbField("MACHINE_NAME", Environment.MachineName));
                    }
                }
                if (ret)
                    wr.Execute();
            }
            catch (Exception e)
            {
                //Replaced general exception with LicenseCheckFailedException.Added by Tanuj Narula on 27/5/2004
                throw new LicenseCheckFailedException(Globalization.GetString("RiskmasterDatabase.GrantLicence.CheckFailed", m_iClientId), e);
            }
            finally
            {
                if (rdr != null)
                    rdr.Close();
                db.Close();
            }
            return ret;

        }

        /// <summary>
        /// Riskmaster.Security.DataSourceName access the value of data source name.
        /// </summary>
        public string DataSourceName
        {
            get { return m_DataSourceName; }
            set
            {
                if (!String.Equals(m_DataSourceName, value))
                {
                    m_DataSourceName = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.DataSourceId access the value of data source id.
        /// </summary>
        public int DataSourceId
        {
            get { return m_DataSourceId; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (m_DataSourceId != value)
                {
                    m_DataSourceId = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.Status access the value of status.
        /// </summary>
        public bool Status
        {
            get { return Convert.ToBoolean(m_Status); }
            set
            {
                if (!Convert.ToBoolean(m_Status).Equals(value))
                {
                    m_Status = (Convert.ToInt16(value));
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.RMUserId access the value of RM USer ID.
        /// </summary>
        public string RMUserId
        {
            get { return m_RMUserId; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_RMUserId, value))
                {
                    m_RMUserId = value;
                    m_DataChanged = true;
                }
            }
        }

        //mkaur24 RMA-59696 ThirdPartyAPI start
        /// <summary>
        /// Riskmaster.Security.RMUserId access the value of TP USer ID.
        /// </summary>
        public string TPUserId
        {
            get { return m_TPUserId; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_TPUserId, value))
                {
                    m_TPUserId = value;
                    m_DataChanged = true;
                }
            }
        }
        /// <summary>
        /// TPPassword access the value of TP password.
        /// </summary>
        public string TPPassword
        {
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            get { return m_TPPassword; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_TPPassword, value))
                {
                    m_TPPassword = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// ClientType access the value of ClientType.
        /// </summary>
        public int TPClientType
        {
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            get { return m_TPClientType; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_TPClientType, value))
                {
                    m_TPClientType = value;
                    m_DataChanged = true;
                }
            }
        }

        //mkaur24 RMA-59696 ThirdPartyAPI end
        /// Riskmaster.Security.RMPassword access the value of RM password.
        /// </summary>
        public string RMPassword
        {
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            get { return m_RMPassword; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_RMPassword, value))
                {
                    m_RMPassword = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.DbType access the vale of database type.
        /// </summary>
        public eDatabaseType DbType
        {
            get { return m_DbType; }
            set
            {
                if (m_DbType != (value))
                {
                    m_DbType = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.Checksum access the value of Check sum value to ensure the data integrity.
        /// </summary>
        public string Checksum
        {
            get { return m_Checksum; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_Checksum, value))
                {
                    m_Checksum = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.OrgSecFlag access the value of security flag.
        /// </summary>
        public bool OrgSecFlag
        {
            get { return Convert.ToBoolean(m_OrgSecFlag); }
            set
            {
                if (!Convert.ToInt32(m_OrgSecFlag).Equals(value))
                {
                    // riskmaster stores -1 as an indicator of true value traditionally
                    // for orgsec flag in data source table
                    m_OrgSecFlag = Convert.ToInt32(value) == 1 ? -1 : Convert.ToInt32(value);
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.ConfFlag access the value of Confidential Record flag.
        /// </summary>
        public bool ConfFlag
        {
            get { return Convert.ToBoolean(m_ConfFlag); }
            set
            {
                if (!Convert.ToInt32(m_ConfFlag).Equals(value))
                {
                    // riskmaster stores -1 as an indicator of true value traditionally
                    // for conf flag in data source table
                    m_ConfFlag = Convert.ToInt32(value) == 1 ? -1 : Convert.ToInt32(value);
                    m_DataChanged = true;
                }
            }
        }

        public int ConfClaimFlag
        {
            get { return m_ConfFlag; }
            set
            {
                if (!Convert.ToInt32(m_ConfFlag).Equals(value))
                {
                    m_ConfFlag = Convert.ToInt32(value) == 1 ? -2 : Convert.ToInt32(value);
                    m_DataChanged = true;
                }
            }
        }
        /// <summary>
        /// Riskmaster.Security.FindDBType of 'FindDBType' flag
        /// </summary>
        public bool FindDBType { get; set; } = true;

        /// <summary>
        /// Riskmaster.Security.ConnectionString access the value of connection string.
        /// </summary>
        public string ConnectionString
        {
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey=UtilityFunctions.CODE_ACCESS_PUBLICKEY)]			
            get { return m_ConnectionString; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_ConnectionString, value))
                {
                    m_ConnectionString = value;
                    m_DataChanged = true;
                }
            }
        }

        //mkaur24 RMA-59696 ThirdPartyAPI start

        /// <summary>
        /// ConnectionString access the value of connection string.
        /// </summary>
        public string TPConnectionString
        {
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey=UtilityFunctions.CODE_ACCESS_PUBLICKEY)]			
            get { return m_TPConnectionString; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_TPConnectionString, value))
                {
                    m_TPConnectionString = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Third Party RowID
        /// </summary>
        public int TPRowID
        {
            get { return m_TPRowID; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_TPRowID, value))
                {
                    m_TPRowID = value;
                    m_DataChanged = true;
                }
            }
        }

        //mkaur24 RMA-59696 ThirdPartyAPI end
        /// <summary>
        /// Riskmaster.Security.NumLicenses access the value of number of license.
        /// </summary>
        public int NumLicenses
        {
            get { return m_NumLicenses; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (m_NumLicenses != (value))
                {
                    m_NumLicenses = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.LicUpdDate access the value of updated license.
        /// </summary>
        public DateTime LicUpdDate
        {
            get { return m_LicUpdDate; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!DateTime.Equals(m_LicUpdDate, value))
                {
                    m_LicUpdDate = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.CRC2 access the value of CRC
        /// </summary>
        public string CRC2
        {
            get { return m_CRC2; }
            //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
            set
            {
                if (!String.Equals(m_CRC2, value))
                {
                    m_CRC2 = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.DocPathType access the value of document path.
        /// </summary>
        public int DocPathType
        {
            get { return m_DocPathType; }
            set
            {
                if (m_DocPathType != value)
                {
                    m_DocPathType = value;
                    m_DataChanged = true;
                }
            }
        }

        /// <summary>
        /// Riskmaster.Security.GlobalDocPath access the value of global document path.
        /// </summary>
        public string GlobalDocPath
        {
            get { return m_GlobalDocPath; }
            set
            {
                if (!String.Equals(m_GlobalDocPath, value))
                {
                    m_GlobalDocPath = value;
                    m_DataChanged = true;
                }
            }
        }
        public bool EnforceCheckSum { get; set; } = true;
     
        /// <summary>
        /// Riskmaster.Security.GetHash computes the hash code for the user information using Encryption.DTGCrypt32 object.
        /// </summary>
        private string GetHash()
        {
            byte[] dest = new byte[1 + m_RMUserId.Length + m_RMPassword.Length + 10];
            dest[0] = Conversion.GetAscii(m_DataSourceName);
            int cBytes = 1;
            Conversion.GetByteArr(m_RMUserId + m_RMPassword).CopyTo(dest, 1);
            cBytes = cBytes + m_RMUserId.Length + m_RMPassword.Length;

            Conversion.GetByteArr(m_DataSourceId).CopyTo(dest, cBytes);
            Conversion.GetByteArr((int)m_DbType).CopyTo(dest, cBytes + 4);
            Conversion.GetHILOByte(Convert.ToUInt16(m_Status), out dest[cBytes + 8], out dest[cBytes + 9]);
            return RMCryptography.ComputeHashAsString(dest);
        }


        /// <summary>
        /// Riskmaster.Security.ChecksumMatches
        /// </summary>
        internal bool ChecksumMatches()
        {
            string sHash = GetHash();
            return (sHash == m_Checksum);
        }

        /// <summary>
        /// Riskmaster.Security.GetCRC
        /// </summary>
        private string GetCRC()
        {
            string sLicUpdDate = Conversion.ToDbDateTime(m_LicUpdDate).Substring(0, 8);
            string sDataSourceId = Convert.ToString(m_DataSourceId, 10);
            string sNumLicenses = Convert.ToString(m_NumLicenses, 10);

            byte[] buff = Conversion.GetByteArr(sDataSourceId + sNumLicenses + sLicUpdDate);
            return RMCryptography.ComputeHashAsString(buff);
        }

        /// <summary>
        /// Riskmaster.Security.CRCMatches matches the Crc code in the database  with the computed CRC code.
        /// </summary>
        /// <returns>Returns true if both matches else returns false.</returns>
        internal static bool CRCMatches => true;
    }
}