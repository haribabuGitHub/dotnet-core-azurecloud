using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Claims.Common;
using Claims.Db;
using Claims.Models;
using Claims.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Xml;

namespace Claims.Schduler.DaLegacyCommon
{
    /// <summary>
    /// Represents variables shared throughout module.  Declared as static to exist without a program
    /// needing instantiation.
    /// </summary>
    public abstract class DIBase
    {
        private string sAPImportPathFile = string.Empty;
        private string sEmployeeInputFilePathName = string.Empty;
        protected string m_ValMsg = string.Empty;
        private readonly ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        private readonly ILogger jobLogger;
        protected ConnectionStrings ConnectionStrings => this.connectionStrings;
        protected IConfiguration Configuration => this.configuration;

        protected const string TEMP_SUBDIR_PARENT = "DataAnalytics\\";
        protected string VALIDATION_OUTPUT_FILE_NAME = "ErrorLog.txt";
        protected string m_ConnectionString = string.Empty;
        protected string m_OptionsetId = string.Empty;
        protected string m_NewJobId = string.Empty;		//ipuri User Verification
        private string filePath1 = string.Empty;
        protected string m_OptionSet = string.Empty;
        protected string m_FromDate = string.Empty;
        private int ind_ISO = 0;
        protected string m_FilePathUNC = string.Empty;
        private string jobname = string.Empty;
        private string fileLocation = string.Empty;
        private string stagingDBSourceName = "StagingDataSource";
        private string stagingDBCon = string.Empty;
        protected bool m_StagingDBIsGood = false;
        protected string sGUser = string.Empty;
        protected string sGDSN = string.Empty;
        protected string m_AccessStagingDBSourceName = "AccessStagingDataSource";
        protected string m_AccessStagingDBCon = string.Empty;
        protected bool m_AccessStagingDBIsGood = false;
        protected string m_TaskManDBCon = string.Empty;
        protected bool m_TaskManDBIsGood = false;
        protected bool m_UseTaskMan = false;
        public int doc_path_type = 0;
        protected string m_RMXSecurityDBSourceName = "RMXSecurity";//sdesai31 for s3
        protected string m_RMXSecurityDBCon = string.Empty;
        protected bool m_RMXSecurityDBIsGood = false;
        protected bool m_KeepJobFiles = false;
        protected string[] m_ClearedTables;
        protected string[] m_ClearedTablesAccess; // makur24 30/06/2015 Clean Access staging MITS 38234 
        public string sRegion = string.Empty;
        protected string m_ErrMsg = string.Empty;
        protected string m_ProcessMsg = string.Empty;  //nkhetan -PUS - 21 Nov 2017
        protected bool m_CriticalError;
        protected string m_InfoMsg = string.Empty;
        protected bool m_Logging;
        protected string m_WarnMsg = string.Empty;
        protected bool m_DocumentManagementEnabled = false;
        protected string m_RMXDataSourceName = string.Empty;
        protected string m_rmADocumentPoolPath = string.Empty;
        protected bool m_UseUnsecureSSL = false;
        protected JobStatus m_ExitCode = JobStatus.NO_STATUS_SET;
        public string sdbtype = string.Empty;  //avats2 JIRA 41296
        public string s_2gb = string.Empty;
        public string sImportArea = string.Empty;
        public bool bSuppflag = false;
        public string aTrack = string.Empty;
        public string sDSN = string.Empty;
        public string sUser = string.Empty;
        public string sVersion = "Version:CMD.2021.09";
        public string Ui_Release = string.Empty;
        public int i_StatusID = 0;
        public string singleClaimNumber = string.Empty;
        public bool hexitNA = true;
        protected string ediormedi = string.Empty;
        public int batch_id = 0;
        private int iDSNID = 0;
        protected string a_FilePath = string.Empty;
        protected string S3BucketOnCloud = string.Empty;
        public int iRun = 0;
        protected string xmlFilename = string.Empty;
        protected string xmlTinfilename = string.Empty;
        protected string claimfile = string.Empty;
        protected string stdplfile = string.Empty;
        protected string stdclfile = string.Empty;
        protected string adjfile = string.Empty;
        protected string payfile = string.Empty;
        protected string enhfile = string.Empty;
        protected int count = 0;
        protected string type = string.Empty;
        public string Isexportimport = string.Empty;
        public string ExportType = string.Empty;
        protected string sTableList = "";
        public string AttachSeprtr = string.Empty;
        public string typeoffile = string.Empty;
        protected bool boolRMExress = false;
        protected bool m_SendDiaryToAdjusters = false;
        protected bool m_SendDiaryToOtherUsers = false;
        protected string m_DiaryToUserID = string.Empty;
        protected string m_DiaryToGroupID = string.Empty;
        protected string m_DiaryToUserName = string.Empty;
        protected string m_DiaryToGroupName = string.Empty;
        protected string m_InitialDiaryEntryID = string.Empty;
        protected string m_InitialDiaryActivityID = string.Empty;
        protected string m_AllDiaryEntryIDs = string.Empty;
        public bool bFtpConnTest = true;
        public int iScheduleType = 1;
        public string sImportFileNameConcatCSV = string.Empty;
        public string sImportFileNameConcatCSVToArchive = string.Empty;
        public bool ftpconfigexist;
        public int intEDIExtractStatesSeparateFiles = 0;
        public bool bFileExistsAtFTP = false;
        public bool bFileExistsAtFilePath = false;
        public string sTprod = string.Empty;
        public int iRunCount = 0;
        public int iRecCountEDI = 0;
        public int iPayeeEIDInFile = 0;
        public string sUseDoubleQuotes1099 = string.Empty;

        protected struct structFTPConfig
        {
            public string ftpserver;
            public string ftppath;
            public string ftplogin;
            public string ftppass;
            public string sftp;
            public string sftpkey;
            public bool bImportArchive;
            public string importRenameTo;
            public List<string> PushFileList;
        };

        protected DIBase(IConfiguration configuration, ConnectionStrings connectionStrings, ILogger jobLogger)
        {
            this.jobLogger = jobLogger;
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
        }

        protected DIBase()
        {

        }

        protected structFTPConfig ftpconfig;

        public static int GetLineNumber(Exception e)
        {
            var lineNumber = 0;
            const string lineSearch = ":line ";
            var index = e.StackTrace.LastIndexOf(lineSearch);
            if (index != -1)
            {
                var lineNumberText = e.StackTrace.Substring(index + lineSearch.Length);
                int.TryParse(lineNumberText, out lineNumber);
            }
            return lineNumber;
        }

        /// <summary>
        ///Instruct the program to extract required elements from the configuration files.
        /// </summary>
        public void ReadConfig()
        {
            RMConfigurator rMConfigurator = new RMConfigurator(configuration);
            int TaskId = 0;
            if (CriticalError)
            {
                InfoMessage = "Configuration processing skipped due to critical errors.";
                return;
            }

            char[] delimiters = { '|', ',', '\t' };
            try
            {
                if (string.IsNullOrEmpty(TaskDatabase))
                {
                    m_UseTaskMan = false;
                    m_TaskManDBIsGood = false;
                    WarningMessage = "Warning: No Task Manager connection found, proceeding in World-mode.";
                    return;
                }
                m_UseTaskMan = true;
                m_TaskManDBIsGood = true;
                InfoMessage = "Task Manager connection string found.";
                object[] oArr = new object[] { iDSNID, TaskId, sDSN, sUser };
                QueryFetchmuldata(string.Format("SELECT TM_DSNID,TASK_TYPE_ID, TM_DSN, TM_USER,OPTIONSET_ID from TM_JOBS where JOB_ID = {0}", JobId), ref oArr, TaskDatabase);
                iDSNID = Convert.ToInt32(oArr[0]);
                TaskId = Convert.ToInt32(oArr[1]);
                sDSN = oArr[2].ToString();
                sUser = oArr[3].ToString();
                sGDSN = sDSN;
                sGUser = sUser;

                using DbConnection objConn = DbFactory.GetDbConnection(TaskDatabase);
                objConn.Open();
                string sSQL = string.Empty;
                iScheduleType = Optionset != string.Empty
                    ? Convert.ToInt32(objConn.ExecuteScalar(string.Format("SELECT SCHEDULE_TYPE_ID from TM_SCHEDULE where OPTIONSET_ID = {0}", Optionset)))
                    : 1;

                if (this.ClientId > 0)
                {
                    boolRMExress = true;
                    sSQL = "SELECT * FROM DA_CONFIG WHERE DSNID = " + iDSNID;
                    DataSet objResult = DbFactory.GetDataSet(TaskDatabase, sSQL, ClientId);
                    InfoMessage = "Retreiving staging connection string under key \"" + StagingDBSourceName + "\".";
                    StagingDatabase = objResult.Tables[0].Rows[0]["StagingDataSource"].ToString();
                    if (string.IsNullOrEmpty(StagingDatabase))
                    {
                        m_StagingDBIsGood = false;
                        ErrorMessage = "No staging database connection string found under key \"" + StagingDBSourceName + "\".";
                    }
                    else
                    {
                        m_StagingDBIsGood = true;
                        InfoMessage = "Staging database connection string found under key \"" + StagingDBSourceName + "\".";
                    }

                    object[] oArr2 = new object[] { Jobname, m_DocumentManagementEnabled, DocumentPoolPath, m_KeepJobFiles };
                    QueryFetchmuldata(string.Format("SELECT JOB_NAME,DocumentManagementEnabled,rmADocumentPoolPath,KeepJobFilesOnSuccess from DA_JOB_NAMES where DSNID = {0} AND TASK_TYPE_ID = {1}", iDSNID, TaskId), ref oArr2, TaskDatabase);
                    Jobname = oArr2[0].ToString();
                    bool.TryParse(oArr2[1].ToString(), out m_DocumentManagementEnabled);
                    DocumentPoolPath = oArr2[2].ToString();

                    bool.TryParse(oArr2[3].ToString(), out m_KeepJobFiles);
                    InfoMessage = "Retrieving file storage path...";
                    InfoMessage = "Using Riskmaster X temp folder.";
                    FilePath = rMConfigurator.TempPath;
                    a_FilePath = objResult.Tables[0].Rows[0]["FilePath"].ToString().ToLower();
                    AttachSeprtr = objResult.Tables[0].Rows[0]["DocAttachNameDelimeter"].ToString();
                    S3BucketOnCloud = objResult.Tables[0].Rows[0]["S3BucketOnCloud"].ToString().ToLower();
                    FilePathUNC = configuration.GetValue<string>("TempPathUNC");
                    CheckFilePath();
                }
                else
                {
                    InfoMessage = "Retreiving staging connection string under key \"" + StagingDBSourceName + "\".";
                    StagingDatabase = connectionStrings.StagingDataSource;
                    CheckStagingConnectionString();

                    Jobname = "J_1099";
                    InfoMessage = "Retrieving file storage path...";
                    FilePath = rMConfigurator.TempPath;
                    InfoMessage = "Using Riskmaster X temp folder.";
                    a_FilePath = configuration.GetValue<string>("FilePath");
                    S3BucketOnCloud = configuration.GetValue<string>("S3BucketOnCloud");
                    AttachSeprtr = configuration.GetValue<string>("DocAttachNameDelimeter");
                    FilePathUNC = configuration.GetValue<string>("TempPathUNC");
                    if (string.IsNullOrEmpty(FilePath))
                    {
                        ErrorMessage = "FilePath not found in DataIntegrator.config file.";
                    }
                    bool.TryParse(configuration.GetValue<string>("KeepJobFilesOnSuccess"), out m_KeepJobFiles); // Kapil- Modifying the addition of keepjobfilesonsuccess as it is appeneding the module name and keepjobfilesonsuccess functionality is not working fine.
                    InfoMessage = "Temporary files will " + (m_KeepJobFiles ? "" : "not ") + "be retained on job success.";
                }

                sTableList = configuration.GetValue<string>("ClearedTables");
                ImportStagingTables(delimiters);
                bool.TryParse(configuration.GetValue<string>("UseUnsecureSSL"), out m_UseUnsecureSSL);
                Fileinfo(sDSN, sUser);
                sRegion = configuration.GetValue<string>("Region");
                doc_path_type = this.DocPathType();
                FileLocation = !string.IsNullOrEmpty(S3BucketOnCloud) && S3BucketOnCloud != "%s3bucketname%" ? "1" : "0";
                CheckAWS();
            }
            catch (System.Exception e)
            {
                ErrorMessage = "Failed to retrieve configuration. (" + e.Message + ")" + " " + "at line" + " " + DIBase.GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        private void CheckFilePath()
        {
            if (string.IsNullOrEmpty(FilePath))
            {
                ErrorMessage = "FilePath Not Found in DA_CONFIG table for this user";
            }
        }

        private void CheckStagingConnectionString()
        {
            if (string.IsNullOrEmpty(StagingDatabase))
            {
                m_StagingDBIsGood = false;
                ErrorMessage = "No staging database connection string found under key \"" + StagingDBSourceName + "\".";
            }
        }

        private void ImportStagingTables(char[] delimiters)
        {
            if (string.IsNullOrEmpty(sTableList))
            {
                WarningMessage = "Warning: No staging tables marked for clearing.";
            }
            else
            {
                InfoMessage = "Imported staging tables.";
                m_ClearedTables = sTableList.Split(delimiters);
            }
        }

        public JobStatus ExitCode
        {
            get { return m_ExitCode; }
            set
            {
                m_ExitCode = value; Environment.ExitCode = (int)value;
                InfoMessage = "New exit status: " + Environment.ExitCode;
            }
        }

        /// <summary>
        /// Has a critical (job execution blocking) error taken place?
        /// </summary>
        public bool CriticalError
        {
            get { return m_CriticalError; }
        }

        /// <summary>
        /// Should programs track their status?
        /// </summary>
        public bool Logging
        {
            get { return m_Logging; }
        }

        /// <summary>
        /// The connection string for the DI Staging database.
        /// </summary>
        public string StagingDatabase { get; set; }

        /// <summary>
        /// The connection string for the DI Access Staging database.
        /// </summary>
        public string AccessStagingDatabase { get; set; }

        /// <summary>
        /// The connection string for the task manager database.
        /// </summary>
        public string TaskDatabase => this.connectionStrings.TaskManagerDataSource;

        /// <summary>
        /// The list of 'temporary' tables to be cleared at the end of job execution.  Populated via config file.
        /// </summary>
        public string[] ClearedTables
        {
            get { return m_ClearedTables; }
        }

        /// <summary>
        /// Get: Retreive the current error message.
        /// <para>Set: Adds to the current error message. Does not replace it.</para>
        /// </summary>
        public string ErrorMessage
        {
            get { return m_ErrMsg; }
            set 
            {
                this.jobLogger.LogError(value);
                m_ErrMsg += value + "\r\n"; 
            }
        }

        /// <summary>
        /// Get: Retreive the current error message.
        /// <para>Set: Adds to the current error message. Does not replace it.</para>
        /// </summary>
        public string WarningMessage
        {
            get { return m_WarnMsg; }
            set
            {
                this.jobLogger.LogWarning(value);
                m_WarnMsg += value + "\r\n"; 
            }
        }

        /// <summary>
        /// Get: Retreive the current validation message.
        /// Added by nkhetan - 17 Nov 2017 -start
        /// </summary>
        public string ValMessage
        {
            get { return m_ValMsg; }
            set { m_ValMsg += value + "\r\n"; }
        }

        public string ProcessMessage
        {
            get { return m_ProcessMsg; }
            set { m_ProcessMsg += value + "\r\n"; }
        }

        /// <summary>
        /// Get: Retreive the current information message.
        /// <para>Set: Adds to the current information message. Does not replace it.</para>
        /// </summary>
        public string InfoMessage
        {
            get { return m_InfoMsg; }
            set
            {
                this.jobLogger.LogInformation(value);
                m_InfoMsg += value + "\r\n"; 
            }
        }

        /// <summary>
        /// Get/Set Job Id.  Should be passed in via implementing executables command line.
        /// </summary>
        public string JobId { get; set; }

        /// <summary>
        /// Get/Set Job Id.  Should be passed in via implementing executables command line.
        /// </summary>
        public string OptionsetId { get; set; }

        /// <summary>
        /// Gets or sets the target module name.
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        /// Gets or sets the working directory for input/output files.  
        /// <para>Set forces path to end in '\'</para>
        /// </summary>
        public string FilePath
        {
            get { return FilePath1; }
            set
            {
                string s = value;
                s = (s.EndsWith("\\") ? s : s + "\\");
                FilePath1 = s + TEMP_SUBDIR_PARENT;
                if (ClientId != 0)
                {
                    FilePath1 = string.Format("{0}{1:D6}\\", FilePath1, ClientId);
                }
            }
        }

        /// <summary>
        /// Gets or sets the working directory for input/output files.  
        /// <para>Set forces path to end in '\'</para>
        /// </summary>
        public string FilePathUNC
        {
            get { return m_FilePathUNC; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    string s = value;
                    s = (s.EndsWith("\\") ? s : s + "\\");
                    m_FilePathUNC = s + TEMP_SUBDIR_PARENT;

                    if (ClientId != 0)
                    {
                        m_FilePathUNC = string.Format("{0}{1:D6}\\", m_FilePathUNC, ClientId);
                    }
                }
                else
                {
                    m_FilePathUNC = "";
                }
            }
        }

        /// <summary>
        /// Gets or sets the optionset id.
        /// </summary>
        public string Optionset { get; set; }

        /// <summary>
        /// Status of RMX Document management operations.
        /// </summary>
        public bool DocumentManagementEnabled
        {
            get { return m_DocumentManagementEnabled; }
            set { m_DocumentManagementEnabled = value; }
        }

        /// <summary>
        /// Path of working directory for unprocessed documents.
        /// </summary>
        public string DocumentPoolPath { get; set; }

        public bool KeepJobFiles
        {
            get { return m_KeepJobFiles; }
            set { m_KeepJobFiles = value; }
        }

        /// <summary>
        /// Client Id for the Application. 0 for base deployment
        /// </summary>
        public int ClientId { get; set; }

        public string SAPImportPathFile { get => sAPImportPathFile; set => sAPImportPathFile = value; }
        public string SEmployeeInputFilePathName { get => sEmployeeInputFilePathName; set => sEmployeeInputFilePathName = value; }
        public string FilePath1 { get => filePath1; set => filePath1 = value; }
        public int Ind_ISO { get => ind_ISO; set => ind_ISO = value; }
        public string Jobname { get => jobname; set => jobname = value; }
        public string FileLocation { get => fileLocation; set => fileLocation = value; }
        protected string StagingDBSourceName { get => stagingDBSourceName; set => stagingDBSourceName = value; }
        protected string StagingDBCon { get => stagingDBCon; set => stagingDBCon = value; }

        /// <summary>
        /// Gets the complete working directory for the job's execution.
        /// </summary>
        public string GetCompletePath()
        {
            return FilePath1 + JobId + "\\";
        }

        /// <summary>
        /// Gets the complete working directory for the job's execution.
        /// </summary>
        public string GetCompletePathUNC()
        {
            return m_FilePathUNC + JobId + "\\";
        }

        /// <summary>
        /// Get the path needed by the jobserver to write its output files.
        /// </summary>
        /// <returns></returns>
        public string GetPathForJobServer()
        {
            if (m_FilePathUNC.Length > 0)
            {
                return GetCompletePathUNC();
            }
            return GetCompletePath();
        }

        public void QueryFetchmuldata(string query, ref object[] parms, string conn)
        {
            if (!string.IsNullOrEmpty(conn))
            {
                try
                {
                    using DbReader oDbReader = DbFactory.GetDbReader(conn, query);
                    if (oDbReader.Read())
                    {
                        for (int i = 0; i < parms.Length; i++)
                        {
                            parms[i] = oDbReader.GetValue(i);
                        }
                    }

                }
                catch (System.Exception e)
                {
                    ErrorMessage = "Query (" + query + ") failed. (" + e.Message + ") Int" + " " + "at line" + " " + DIBase.GetLineNumber(e);
                }
            }
            else
            {
                ErrorMessage = "Unable to process query due to bad  database connection.";
            }
        }

        public void Fileinfo(string dsn, string user)//, string optionset, string fpath, int iRun, int icount, int dsnid, int taskid)
        {
            XmlDocument XmlDoc = new XmlDocument();
            try
            {
                UserLogin userlog = new UserLogin(user, dsn, ClientId, configuration, connectionStrings);
                m_ConnectionString = userlog.objRiskmasterDatabase.ConnectionString;
                string sql = "SELECT XML_STRING"
                    + " FROM DATA_INTEGRATOR"
                    + " WHERE OPTIONSET_ID = " + "'" + Optionset + "'";
                DbReader objReader = DbFactory.GetDbReader(m_ConnectionString, sql);
                objReader.Read();
                string xml = objReader.GetString("XML_STRING");
                XmlDoc.LoadXml(xml);
                if (ModuleName == "RM1099")
                {
                    Isexportimport = "Export";
                    iPayeeEIDInFile = Convert.ToInt32(XmlDoc.SelectSingleNode("//Include_EID_In_Payee_File").InnerText.ToString());
                    sUseDoubleQuotes1099 = XmlDoc.SelectSingleNode("//Use_Double_Quotes").InnerText.ToString();
                }

                if (xmlFilename != string.Empty)
                {
                    sImportFileNameConcatCSV = xmlFilename;
                }

                if (xmlTinfilename != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + xmlTinfilename;
                }

                if (claimfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + claimfile;
                }

                if (stdplfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + stdplfile;
                }

                if (stdclfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + stdclfile;
                }
                if (adjfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + adjfile;
                }
                if (payfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + payfile;
                }
                if (SEmployeeInputFilePathName != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + SEmployeeInputFilePathName;
                }
                if (SAPImportPathFile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + SAPImportPathFile;
                }
                if (enhfile != string.Empty)
                {
                    sImportFileNameConcatCSV = sImportFileNameConcatCSV + ',' + enhfile;
                }                                                                           //mpandey24 Automation end.

                sImportFileNameConcatCSVToArchive = sImportFileNameConcatCSV;   //mpandey24 sImportFileNameConcatCSVToArchive will be used to archive import file at end of JOB execution 
            }
            catch (Exception e)
            {
                ErrorMessage = "Function Name : Fileinfo ,Error Msg : " + e.Message + " " + "at line" + " " + DIBase.GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        public int DocPathType()
        {
            string RMXSecurity = connectionStrings.RMXSecurity;
            DbConnection objConn = DbFactory.GetDbConnection(RMXSecurity);
            objConn.Open();
            string tcheck = "select doc_path_type from data_source_table where dsnid =" + iDSNID;
            return Convert.ToChar(objConn.ExecuteScalar(tcheck));
        }

        public void CheckAWS()
        {
            try
            {
                if (doc_path_type == 2 || (!string.IsNullOrEmpty(S3BucketOnCloud) && S3BucketOnCloud != "%s3bucketname%"))
                {
                    string accessKey = configuration.GetValue<string>("AWSAccessKey");
                    string secretKey = configuration.GetValue<string>("AWSSecretKey");
                    using IAmazonS3 client = new AmazonS3Client(accessKey, secretKey, RegionEndpoint.GetBySystemName(sRegion));
                    S3Bucket objS3bk = new S3Bucket();
                    objS3bk.BucketName = this.doc_path_type == 2 ? a_FilePath : this.S3BucketOnCloud;
                    ListBucketsResponse responsebucket = client.ListBucketsAsync().Result;
                    if (!responsebucket.Buckets.Any(x => x.BucketName.Equals(this.S3BucketOnCloud)))
                    {
                        // ErrorMessage = "Bucket name not found";
                    }
                }
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                ErrorMessage = amazonS3Exception.Message + " " + "at line" + " " + DIBase.GetLineNumber(amazonS3Exception);

                try
                {
                    StreamWriter outFile;
                    Directory.CreateDirectory(GetCompletePath());
                    outFile = File.CreateText(GetCompletePath() + JobId + "_" + ModuleName + "_EXE_ERROR.txt");
                    outFile.Write(ErrorMessage);
                    outFile.Close();
                    ExitCode = JobStatus.JOB_FAILED;
                }
                catch (System.Exception e)
                {
                    Console.WriteLine("Error encountered while writing error file ( " + e.Message + " )");
                }
            }
        }

        public string GetRMDBValues(string SQL)
        {
            string sOutput = string.Empty;
            try
            {
                sOutput = Convert.ToString(DbFactory.ExecuteScalar(m_ConnectionString, SQL));
            }
            catch (Exception e)
            {
                ErrorMessage = e.Message + " Method Name: " + System.Reflection.MethodInfo.GetCurrentMethod().Name + " " + "at line" + " " + DIBase.GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }

            return sOutput;
        }

        public int GetStateRowID(string sStatePostalCode)
        {
            string SQL = string.Empty;
            int iTmpStateID = 0;
            SQL = string.Format("SELECT STATE_ROW_ID FROM STATES WHERE STATE_ID = '{0}'", sStatePostalCode);

            try
            {
                string temp = GetRMDBValues(SQL);
                iTmpStateID = temp.All(Char.IsDigit) && !string.IsNullOrEmpty(temp) ? Convert.ToInt32(temp) : 0;
            }
            catch (Exception e)
            {
                ErrorMessage = e.Message + ". Method Name: " + System.Reflection.MethodInfo.GetCurrentMethod().Name + " " + "at line" + " " + DIBase.GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }

            return iTmpStateID;
        }


        /// <summary>
        /// mpandey24: To get ftp configuration
        /// </summary>
        /// <param name="state"></param>
        public void GetFTPConfig(string state = "0")
        {
            ftpconfigexist = true;
            bool bSftpTableExists = false;
            int iStateRowID = GetStateRowID(state);
            ftpconfig.ftpserver = string.Empty;
            ftpconfig.ftppath = string.Empty;
            ftpconfig.ftplogin = string.Empty;
            ftpconfig.ftppass = string.Empty;
            ftpconfig.sftp = string.Empty; //asharma590
            ftpconfig.sftpkey = string.Empty; //asharma590
            string sTestProdInd = string.Empty;

            object[] oArr = new object[] { ftpconfig.ftpserver, ftpconfig.ftppath, ftpconfig.ftplogin, ftpconfig.ftppass, ftpconfig.sftp, ftpconfig.sftpkey };  //asharma590

            switch (sTprod)
            {
                case "1":
                    sTestProdInd = "Test";
                    break;
                case "0":
                    sTestProdInd = "Production";
                    break;
            }

            bSftpTableExists = CheckExistenseTable("DA_SFTP_INFO");

            if (bSftpTableExists)
            {
                if (sTestProdInd != string.Empty && sTestProdInd != null && Isexportimport.ToUpper() == "EXPORT")
                {
                    QueryFetchmuldata(string.Format("select SFTP_URL,SFTP_PATH,SFTP_UID,SFTP_PWD,SFTP,SSH_Key,EXTRACT_TYPE,IMPORT_EXPORT FROM DA_SFTP_INFO WHERE STATE_ROW_ID = {0} AND DSN = '{1}' AND MODULE_NAME = '{2}' AND EXTRACT_TYPE = '{3}' AND UPPER(IMPORT_EXPORT) = '{4}'", iStateRowID, sGDSN, ModuleName, sTestProdInd, Isexportimport.ToUpper()), ref oArr, m_ConnectionString);
                }
                else
                {
                    QueryFetchmuldata(string.Format("select SFTP_URL,SFTP_PATH,SFTP_UID,SFTP_PWD,SFTP,SSH_Key,EXTRACT_TYPE,IMPORT_EXPORT FROM DA_SFTP_INFO WHERE STATE_ROW_ID = {0} AND DSN = '{1}' AND MODULE_NAME = '{2}' AND UPPER(IMPORT_EXPORT) = '{3}' ", iStateRowID, sGDSN, ModuleName, Isexportimport.ToUpper()), ref oArr, m_ConnectionString);
                }
            }

            ValidateFtpConfigurations(oArr);
        }

        private void ValidateFtpConfigurations(object[] oArr)
        {
            GetFtpConfiguration(oArr);

            if (ftpconfigexist)
            {
                ValidateServer();
                ValidatePath();
                ValidateLogin();
                ValidatePassword();

                if (string.IsNullOrEmpty(ftpconfig.sftpkey) && string.IsNullOrEmpty(ftpconfig.ftppass) && ftpconfig.sftp == "True")
                {
                    InfoMessage = "SSH Key not provided";
                }
            }
        }

        private void ValidatePassword()
        {
            if (string.IsNullOrEmpty(ftpconfig.ftppass))
            {
                if (ftpconfig.sftp == "False")
                {
                    InfoMessage = "FTP password not provided";
                }
                else if (string.IsNullOrEmpty(ftpconfig.sftpkey) && ftpconfig.sftp == "True")
                {
                    InfoMessage = "SFTP password not provided";
                }
            }
        }

        private void ValidateLogin()
        {
            if (string.IsNullOrEmpty(ftpconfig.ftplogin))
            {
                InfoMessage = ftpconfig.sftp == "True" ? "SFTP login info not provided" : "FTP login info not provided";
            }
        }

        private void ValidatePath()
        {
            if (string.IsNullOrEmpty(ftpconfig.ftppath))
            {
                InfoMessage = ftpconfig.sftp == "True" ? "SFTP path info not provided" : "FTP path info not provided";
            }
        }

        private void ValidateServer()
        {
            if (string.IsNullOrEmpty(ftpconfig.ftpserver))
            {
                InfoMessage = ftpconfig.sftp == "True" ? "SFTP Server info not provided" : "FTP Server info not provided";
            }
        }

        private void GetFtpConfiguration(object[] oArr)
        {
            if (oArr != null && oArr.Any(x => x.ToString() != string.Empty))
            {
                ftpconfig.ftpserver = oArr[0].ToString();
                ftpconfig.ftppath = oArr[1].ToString();
                ftpconfig.ftplogin = oArr[2].ToString();
                ftpconfig.ftppass = oArr[3].ToString();
                ftpconfig.sftp = oArr[4].ToString();
                ftpconfig.sftpkey = oArr[5].ToString();
                ftpconfig.bImportArchive = true;
            }
            else if (oArr.All(x => x.ToString() == string.Empty))
            {
                ftpconfigexist = false;
                bFtpConnTest = false;
            }
        }

        /// <summary>
        /// mpandey24 : Added to check existence of table
        /// </summary>
        /// <param name="sTableName"></param>
        /// <returns></returns>
        public bool CheckExistenseTable(string sTableName, string conn = "")
        {
            if (!string.IsNullOrEmpty(conn))
            {
                m_ConnectionString = conn;
            }
            else
            {
                UserLogin userlog = new UserLogin(sGUser, sGDSN, ClientId, configuration, connectionStrings);
                m_ConnectionString = userlog.objRiskmasterDatabase.ConnectionString;
            }
            string sql1 = string.Empty;
            using (DbConnection objConn1 = DbFactory.GetDbConnection(m_ConnectionString))
            {
                objConn1.Open();
                sql1 = objConn1.DatabaseType.ToString() == "DBMS_IS_SQLSRVR"
                    ? string.Format("SELECT COUNT(*) CNT FROM INFORMATION_SCHEMA.COLUMNS WHERE UPPER(TABLE_NAME)= '{0}' ", sTableName)
                    : string.Format("SELECT COUNT(*) CNT FROM USER_TAB_COLS WHERE UPPER(TABLE_NAME) = '{0}'", sTableName);
            }
            bool btableExist = default;
            using (DbReader objReader1 = DbFactory.GetDbReader(m_ConnectionString, sql1))
            {
                if (objReader1.Read())
                {
                    btableExist = objReader1.GetInt("CNT") > 0;
                }
            }
            return btableExist;
        }
    }
}