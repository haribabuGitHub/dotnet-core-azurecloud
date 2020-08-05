using Amazon;
using Amazon.S3;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Security.Encryption;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Text;

namespace Claims.Security
{
    [Serializable]
    public class RiskmasterDatabase
    {
        // Fields
        private string m_DataSourceName; //  DSN[51];
        private int m_DataSourceId; //DSN_ID;
        private int m_ClientTypeID; //mkaur24 RMA-59696 ThirdPartyAPI end
        private short m_Status; //STATUS;
        private string m_RMUserId = ""; //RM_USERID[51];
        private string m_RMPassword = ""; //RM_PASSWORD[51];
        private eDatabaseType m_DbType; //DBTYPE;
        private string m_Checksum = "";//CHECKSUM[51];
        private int m_OrgSecFlag;//ORGSEC_FLAG;
        private string m_ConnectionString = ""; //CONNECTION_STRING[1024];
        private int m_NumLicenses; //NUM_LICENSES;
        private DateTime m_LicUpdDate; //LIC_UPD_DATE[9];
        private string m_CRC2 = ""; //CRC2[129];
        private int m_DocPathType; //DOC_PATH_TYPE;
        private string m_GlobalDocPath = ""; //GLOBAL_DOC_PATH[512];
        private int m_ConfFlag;//CONF_FLAG
                               //Implementation Storage
        internal bool m_DataChanged = false;
        //mkaur24 RMA-59696 ThirdPartyAPI start
        private string m_TPUserId = "";
        private string m_TPPassword = "";
        private int m_TPClientType = 0;
        private string m_TPConnectionString = "";
        private int m_TPRowID = 0;
        //mkaur24 RMA-59696 ThirdPartyAPI end
        /*Addded by Tanuj on 2-Sep-2005,
         * variable to flag whether to connect to Database for finding the its type or not.
        */
        private bool m_bFindDBType = true;
        private bool m_bEnforceCheckSum = true;
        private string m_sUserName = "";    //gagnihotri MITS 11995 Changes made for Audit table						
        // TODO: Commented for .Net Core Conversion
        //private string sRegion = ConfigurationManager.AppSettings["Region"];

        /// <summary>
        /// Private Variable for Client Id
        /// </summary>
        private int m_iClientId = 0;
        private IConfiguration configuration;
        private ConnectionStrings connectionStrings;
        private string securityConnectionString => this.connectionStrings.RMXSecurity;

        /// <summary>
        /// Riskmaster.Security.RiskmasterDatabase is internal constructor without any parameter.
        /// </summary>
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int p_iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            m_iClientId = p_iClientId;
            this.configuration = configuration;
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
        public RiskmasterDatabase(int DsnId, int p_iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
            :this(p_iClientId, configuration, connectionStrings)
        {
            this.Load(DsnId);
        }
        /*Added by Tanuj on 2-Sep-2005
         * This constructor is added to initialize  'FindDBType' field and mainly added for Security mgt system(SMS) for loading all the datasources present in security Db.
         * Now the instance of this class will check this flag('FindDBType') to connect to the database for finding its type.
         * By default, value of this flag will be set to 'True' so will/should not change/break the existing functionality.
         */
        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, int p_iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        :this(DsnId, p_iClientId, configuration, connectionStrings)
        {
            m_bFindDBType = p_bFindDBType;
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
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, int p_iClientId, bool thirdPartyDB, int clientType, IConfiguration configuration, ConnectionStrings connectionStrings) //mkaur24
        : this(p_iClientId, configuration, connectionStrings)
        {
            m_bFindDBType = p_bFindDBType;
            this.LoadTPA(DsnId, clientType);
        }
        //mkaur24 end

        [System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public RiskmasterDatabase(int DsnId, bool p_bFindDBType, bool p_bEnforceCheckSum, int p_iClientId, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            m_bEnforceCheckSum = p_bEnforceCheckSum;
            m_bFindDBType = p_bFindDBType;
            m_iClientId = p_iClientId;
            this.Load(DsnId);
        }

        ////gagnihotri MITS 11995 Changes made for Audit table Start
        //public RiskmasterDatabase(string p_sUserName, int p_iClientId, string securityConnectionString)
        //{
        //    m_sUserName = p_sUserName;
        //    m_iClientId = p_iClientId;
        //    this.securityConnectionString = securityConnectionString;
        //}

        //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        //public RiskmasterDatabase(int DsnId, bool p_bFindDBType, string p_sUserName, int p_iClientId, string securityConnectionString)
        //{
        //    m_sUserName = p_sUserName;
        //    m_bFindDBType = p_bFindDBType;
        //    m_iClientId = p_iClientId;
        //    this.securityConnectionString = securityConnectionString;
        //    this.Load(DsnId);
        //}
        //mkaur24 RMA-59696 ThirdPartyAPI start
        /// <summary>
        /// Third party Database Constructor
        /// </summary>
        /// <param name="DsnId"></param>
        /// <param name="p_bFindDBType"></param>
        /// <param name="p_sUserName"></param>
        /// <param name="p_iClientId"></param>
        /// <param name="thirdPartyDB"></param>
        /// <param name="clientType"></param>        
        //[System.Security.Permissions.StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        //public RiskmasterDatabase(int DsnId, bool p_bFindDBType, string p_sUserName, int p_iClientId, bool thirdPartyDB, int clientType, string securityConnectionString)
        //{
        //    m_sUserName = p_sUserName;
        //    m_bFindDBType = p_bFindDBType;
        //    m_iClientId = p_iClientId;
        //    this.securityConnectionString = securityConnectionString;
        //    this.LoadTPA(DsnId, clientType);
        //}

        //mkaur24 RMA-59696 ThirdPartyAPI end
        /// <summary>
        /// Gets the list of DSNs along with their corresponding database connection strings
        /// </summary>
        /// <returns>DataTable containing all the rows from the DATA_SOURCE_TABLE</returns>
        //public static DataTable GetRiskmasterDatabases(int p_iClientId)
        //{
        //    DataTable dtDSNs = new DataTable();
        //    dtDSNs.Columns.Add("DSN");
        //    dtDSNs.Columns.Add("DSNID");
        //    dtDSNs.Columns.Add("CONNECTION_STRING");

        //    using (DbReader reader = DbFactory.ExecuteReader(SecurityDatabase.GetSecurityDsn(p_iClientId), "SELECT DSN, DSNID, RM_USERID, RM_PASSWORD, CONNECTION_STRING FROM DATA_SOURCE_TABLE ORDER BY DSN"))
        //    {
        //        while (reader.Read())
        //        {
        //            DataRow dtRow = dtDSNs.NewRow();
        //            dtRow["DSN"] = reader["DSN"].ToString();
        //            dtRow["DSNID"] = reader["DSNID"].ToString();
        //            dtRow["CONNECTION_STRING"] = UtilityFunctions.BuildConnectionString(reader["CONNECTION_STRING"].ToString(), reader["RM_USERID"].ToString(), reader["RM_PASSWORD"].ToString());


        //            dtDSNs.Rows.Add(dtRow);
        //        }//while
        //    }//using

        //    return dtDSNs;
        //}//method: GetRiskmasterDatabases()

        /// <summary>
        /// Gets the list of DSNs along with their corresponding database connection strings
        /// </summary>
        /// <param name="strUserName">string containing the name of the user authorized to access the specific DSNs</param>
        /// <returns>DataTable containing all the rows from the DATA_SOURCE_TABLE filtered by authorized user</returns>
        //public static DataTable GetRiskmasterUserDatabases(string strUserName, int p_iClientId)//rkaur27 : Cloud change
        //{
        //    DataTable dtDSNs = new DataTable();
        //    dtDSNs.Columns.Add("DSN");
        //    dtDSNs.Columns.Add("DSNID");
        //    dtDSNs.Columns.Add("CONNECTION_STRING");

        //    using (DbReader reader = DbFactory.ExecuteReader(SecurityDatabase.GetSecurityDsn(p_iClientId), String.Format("SELECT DATA_SOURCE_TABLE.DSN FROM USER_DETAILS_TABLE, DATA_SOURCE_TABLE WHERE USER_DETAILS_TABLE.DSNID=DATA_SOURCE_TABLE.DSNID AND USER_DETAILS_TABLE.LOGIN_NAME='{0}'  ORDER BY DATA_SOURCE_TABLE.DSN", strUserName)))
        //    {
        //        while (reader.Read())
        //        {
        //            DataRow dtRow = dtDSNs.NewRow();
        //            dtRow["DSN"] = reader["DSN"].ToString();
        //            dtRow["DSNID"] = reader["DSNID"].ToString();
        //            dtRow["CONNECTION_STRING"] = UtilityFunctions.BuildConnectionString(reader["CONNECTION_STRING"].ToString(), reader["RM_USERID"].ToString(), reader["RM_PASSWORD"].ToString());


        //            dtDSNs.Rows.Add(dtRow);
        //        }//while
        //    }//using

        //    return dtDSNs;
        //}//method: GetRiskmasterUserDatabases()

        /// <summary>
        /// Gets the list of DSNs along with their corresponding database connection strings
        /// </summary>
        /// <param name="strUserName">string containing the name of the user authorized to access the specific DSNs</param>
        /// <param name="strPassword">string containing the user's password</param>
        /// <returns>DataTable containing all the rows from the DATA_SOURCE_TABLE filtered by authorized user</returns>
        //public static DataTable GetRiskmasterUserDatabases(string strUserName, string strPassword, int p_iClientId)//rkaur27 : Cloud change
        //{
        //    DataTable dtDSNs = new DataTable();
        //    dtDSNs.Columns.Add("DSN");
        //    dtDSNs.Columns.Add("DSNID");
        //    dtDSNs.Columns.Add("CONNECTION_STRING");
        //    string strEncPassword = RMCryptography.EncryptString(strPassword);

        //    using (DbReader reader = DbFactory.ExecuteReader(SecurityDatabase.GetSecurityDsn(p_iClientId), String.Format("SELECT * FROM USER_DETAILS_TABLE, DATA_SOURCE_TABLE WHERE USER_DETAILS_TABLE.DSNID=DATA_SOURCE_TABLE.DSNID AND USER_DETAILS_TABLE.LOGIN_NAME='{0}' AND USER_DETAILS_TABLE.PASSWORD='{1}' ORDER BY DATA_SOURCE_TABLE.DSN", strUserName, strEncPassword)))
        //    {
        //        while (reader.Read())
        //        {
        //            DataRow dtRow = dtDSNs.NewRow();
        //            dtRow["DSN"] = reader["DSN"].ToString();
        //            dtRow["DSNID"] = reader["DSNID"].ToString();
        //            dtRow["CONNECTION_STRING"] = UtilityFunctions.BuildConnectionString(reader["CONNECTION_STRING"].ToString(), reader["RM_USERID"].ToString(), reader["RM_PASSWORD"].ToString());


        //            dtDSNs.Rows.Add(dtRow);
        //        }//while
        //    }//using

        //    return dtDSNs;
        //}//method: GetRiskmasterUserDatabases()

        /// <summary>
        /// Gets the list of DSNs along with their corresponding DSN IDs
        /// </summary>
        /// <returns>Generic String Dictionary collection containing DSN names as well as their corresponding
        /// DSN IDs</returns>
        //public static Dictionary<string, string> GetRiskmasterDSNIDs(int p_iClientId)//rkaur27 : Cloud change
        //{
        //    Dictionary<string, string> dictDSNs = new Dictionary<string, string>();

        //    using (DbReader reader = DbFactory.ExecuteReader(SecurityDatabase.GetSecurityDsn(p_iClientId), "SELECT DSN, DSNID FROM DATA_SOURCE_TABLE ORDER BY DSN"))
        //    {
        //        while (reader.Read())
        //        {
        //            dictDSNs.Add(reader["DSN"].ToString(), reader["DSNID"].ToString());

        //        }//while
        //    }//using

        //    return dictDSNs;
        //}//method: GetRiskmasterDSNIDs()

        //gagnihotri MITS 11995 Changes made for Audit table End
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

            using (DbReader reader = DbFactory.ExecuteReader(securityConnectionString, String.Format("SELECT DATA_SOURCE_TABLE.* FROM DATA_SOURCE_TABLE WHERE DATA_SOURCE_TABLE.DSNID={0}", DsnId)))
            {
                while (reader.Read())
                {
                    LoadData(reader);
                }//while
            }//using
        }//method: Load
        //mkaur24 RMA-59696 ThirdPartyAPI start 

        /// <summary>
        /// Gets the information of third party databases if exists.
        /// </summary>
        /// <param name="DsnId"></param>
        [StrongNameIdentityPermission(System.Security.Permissions.SecurityAction.LinkDemand, PublicKey = UtilityFunctions.CODE_ACCESS_PUBLICKEY)]
        public void LoadTPA(int DsnId, int clientType)
        {
            // clientType = 1; 
            if (DsnId == 0)
            {
                throw new InvalidOperationException(Globalization.GetString("RiskmasterDatabase.Load.DBNotFound", m_iClientId));
            }

            string sThirdPartyDataSource = string.Empty;
            string sSql = String.Format("SELECT TP_CLIENT_DETAIL.* FROM TP_CLIENT_DETAIL WHERE Client_Type_ID = {0} AND DSNID = {1} and Client_ID = {2}", clientType, DsnId, m_iClientId);

            using (DbReader reader = DbFactory.ExecuteReader(sThirdPartyDataSource, sSql))
            {
                while (reader.Read())
                {
                    LoadDataTPA(reader);
                }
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

            string[] TPConnectionString = m_TPConnectionString.Split(';');
            m_TPUserId = TPConnectionString[3].Substring(TPConnectionString[3].IndexOf("=") + 1);
            m_TPPassword = TPConnectionString[4].Substring(TPConnectionString[4].IndexOf("=") + 1);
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

        /// <summary>Riskmaster.Db.DbConnection.ParseDocPathCredentials supports the Document Database
        /// by decrypting the uid and pwd sections of the connection string and 
        /// returning the fully modified connection string.</summary>
        /// <param name="docPath">The connection string in which to effect the change.</param>
        /// <returns>An updated version of the connection string from docPath.</returns>
        /// <remarks>There may be ODBC niceties like {} or escape sequences that are not handled properly here yet.</remarks>
        private string ParseDocPathCredentials(string docPath)
        {
            //If it's not a Document Database Connection String - Just Leave.
            if (this.DocPathType != 1)
                return docPath;

            string[] sPairs = docPath.Split(';');
            string[] sPair = null;
            for (int i = 0; i < sPairs.Length; i++)
            {
                sPair = sPairs[i].Split('=');
                if (sPair[0].Trim().ToUpper() == "UID" || sPair[0].Trim().ToUpper() == "PWD")
                    sPairs[i] = String.Format("{0}={1}", sPair[0], RMCryptography.DecryptString(sPair[1]));
            }
            return String.Join(";", sPairs);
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
            m_DataSourceId = reader.GetInt("DSNID"); //DSNID;
            m_Status = reader.GetInt16("STATUS"); //STATUS;
            m_RMUserId = RMCryptography.DecryptString(reader.GetString("RM_USERID")); //RM_USERID[51];
            m_RMPassword = RMCryptography.DecryptString(reader.GetString("RM_PASSWORD")); //RM_PASSWORD[51];
            m_DbType = (eDatabaseType)reader.GetInt("DBTYPE"); //DBTYPE; --No longer maintained in DB -used only for checksum - get real type later from function.
            m_Checksum = reader.GetString("CHECKSUM");//CHECKSUM[51];
            m_OrgSecFlag = reader.GetInt("ORGSEC_FLAG");//ORGSEC_FLAG;
            m_ConnectionString = reader.GetString("CONNECTION_STRING"); //CONNECTION_STRING[1024];
            m_NumLicenses = reader.GetInt("NUM_LICENSES"); //NUM_LICENSES;
            m_LicUpdDate = Conversion.ToDate(reader.GetString("LIC_UPD_DATE")); //LIC_UPD_DATE[9];
            m_CRC2 = reader.GetString("CRC2"); //CRC2[129];
            m_DocPathType = reader.GetInt("DOC_PATH_TYPE"); //DOC_PATH_TYPE;
            m_GlobalDocPath = Utilities.ParseDocPathCredentials(reader.GetString("GLOBAL_DOC_PATH"), m_DocPathType); //GLOBAL_DOC_PATH[512];
            m_ConfFlag = reader.GetInt16("CONF_FLAG");//CONF_FLAG;

            //Set up a DSN-based connection string if the string is empty
            if (string.IsNullOrEmpty(m_ConnectionString))
            {
                m_ConnectionString = UtilityFunctions.BuildDSNConnectionString(m_DataSourceName, m_RMUserId, m_RMPassword);
            }//if
             //create a DSN-less based connection string if the string only currently contains server & database information
            else
            {
                List<string> arrConnStrParams = new List<string>();

                arrConnStrParams.Add(m_ConnectionString);
                arrConnStrParams.Add(String.Format("{0}{1};", "UID=", m_RMUserId));
                arrConnStrParams.Add(String.Format("{0}{1};", "PWD=", m_RMPassword));

                //Use a standardized function to build the connection string
                //TODO: Create a standard helper function for these common connection string builder operations using the .Net ConnectionStringBuilder library
                m_ConnectionString = UtilityFunctions.BuildConnectionString(arrConnStrParams);
            }//else

            if (m_bEnforceCheckSum)
            {
                if (!ChecksumMatches())
                    //// To retrieve message from language specific resource file,Modified by Abhimanyu Gupta on 20/5/2004 
                    throw new InvalidChecksumException(Globalization.GetString("RiskmasterDatabase.LoadData.InvalidDataSourceInfo", m_iClientId));
            }
            if (!CRCMatches())
                //// To retrieve message from language specific resource file,Modified by Abhimanyu Gupta on 20/5/2004 
                throw new InvalidChecksumException(Globalization.GetString("RiskmasterDatabase.LoadData.InvalidLicenceInfo", m_iClientId));

            m_DbType = (eDatabaseType)2;   // JP Force this to 2 (ODBC). We don't support access any longer.
            m_DataChanged = false;

            //Set up Database Type
            //This is now a RiskMaster.Db.Connection property.
            /*Added by Tanuj on 2-Sep-2005
             * The following 'if' loop checks the 'FindDBType' flag and accordingly executes. 
             * */
            if (m_bFindDBType)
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

            DbWriter writer = DbFactory.GetDbWriter(securityConnectionString);
            writer.Connection = DbFactory.GetDbConnection(securityConnectionString);
            writer.Connection.Open();
            SaveData(writer);
            writer.Connection.Close();
            // TODO: Commented for .Net Core. 
            //if (m_iClientId > 0)
            //{
            //    IAmazonS3 client;
            //    if (!string.IsNullOrEmpty(sRegion))
            //    {
            //        using (client = AWSClientFactory.CreateAmazonS3Client(RegionEndpoint.GetBySystemName(sRegion)))
            //        {

            //            try
            //            {
            //                PutBucketRequest request = new PutBucketRequest();
            //                request.BucketName = this.GlobalDocPath.ToLower();
            //                client.PutBucket(request);
            //            }
            //            catch (AmazonS3Exception)
            //            {
            //            }
            //        }
            //    }
            //}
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
            //DbWriter writer = DbFactory.GetDbWriter(RMConfigurationManager.GetConfigConnectionString("ThirdPartyDataSource", m_iClientId));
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
            DbConnection db = DbFactory.GetDbConnection(securityConnectionString);
            DbReader rdr = null;
            DbWriter wr = null;
            bool ret = false;
            int numLicensesUsed = 0;

            if (this.NumLicenses == -1 || bSuppressLicense)
                return true;
            else
            {
                try
                {
                    db.Open();
                    rdr = db.ExecuteReader(String.Format("SELECT * FROM MACHINE_LOGIN WHERE MACHINE_NAME='{0}'", Environment.MachineName));
                    if (rdr.Read())
                    {
                        wr = DbFactory.GetDbWriter(rdr, true);  //Note: Do not execute writer until reader is closed?
                        wr.Fields["USER_NAME"].Value = sUserName;
                        wr.Fields["DTTM_LOGIN"].Value = Conversion.ToDbDateTime(DateTime.Now);
                        //wr.Where.Add("MACHINE_NAME='" + Environment.MachineName + "'");
                        ret = true;
                    }
                    else
                    {
                        rdr.Close(); rdr = null;
                        // Problems on Oracle   numLicensesUsed = (int) db.ExecuteScalar("SELECT COUNT(*) FROM MACHINE_LOGIN");
                        numLicensesUsed = db.ExecuteInt("SELECT COUNT(*) FROM MACHINE_LOGIN");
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
        public bool FindDBType
        {
            get
            {
                return m_bFindDBType;
            }
            set
            {
                m_bFindDBType = value;
            }
        }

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
        public bool EnforceCheckSum
        {
            get
            {
                return m_bEnforceCheckSum;
            }
            set
            {
                m_bEnforceCheckSum = value;
            }
        }
     
        /// <summary>
        /// Riskmaster.Security.GetHash computes the hash code for the user information using Encryption.DTGCrypt32 object.
        /// </summary>
        private string GetHash()
        {
            byte[] dest = new byte[1 + m_RMUserId.Length + m_RMPassword.Length + 10];
            int cBytes = 0;

            dest[0] = Conversion.GetAscii(m_DataSourceName);
            cBytes = 1;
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
            string sHash = "";
            sHash = GetHash();
            return (sHash == m_Checksum);
        }

        /// <summary>
        /// Riskmaster.Security.GetCRC
        /// </summary>
        private string GetCRC()
        {
            byte[] buff = null;
            string sLicUpdDate = Conversion.ToDbDateTime(m_LicUpdDate).Substring(0, 8);
            string sDataSourceId = Convert.ToString(m_DataSourceId, 10);
            string sNumLicenses = Convert.ToString(m_NumLicenses, 10);

            buff = Conversion.GetByteArr(sDataSourceId + sNumLicenses + sLicUpdDate);
            return RMCryptography.ComputeHashAsString(buff);
        }

        /// <summary>
        /// Riskmaster.Security.CRCMatches matches the Crc code in the database  with the computed CRC code.
        /// </summary>
        /// <returns>Returns true if both matches else returns false.</returns>
        internal bool CRCMatches()
        {
            return true;
            //return (m_CRC2 == GetCRC());
        }
    }
}
