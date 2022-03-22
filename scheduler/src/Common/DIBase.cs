using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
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
        protected string m_ValMsg = string.Empty;
        private readonly ConnectionStrings connectionStrings;
        private readonly IConfiguration configuration;
        protected ILogger jobLogger;
        protected ConnectionStrings ConnectionStrings => this.connectionStrings;
        protected IConfiguration Configuration => this.configuration;

        protected const string TEMP_SUBDIR_PARENT = "DataAnalytics\\";
        protected string VALIDATION_OUTPUT_FILE_NAME = "ErrorLog.txt";
        protected string m_ConnectionString = string.Empty;
        protected string m_OptionsetId = string.Empty;
        protected string m_NewJobId = string.Empty;     //ipuri User Verification
        protected string m_OptionSet = string.Empty;
        protected string m_FromDate = string.Empty;
        protected string m_FilePathUNC = string.Empty;
        protected bool m_StagingDBIsGood = false;
        protected string sGUser = string.Empty;
        protected string sGDSN = string.Empty;
        protected string m_AccessStagingDBSourceName = "AccessStagingDataSource";
        protected string m_AccessStagingDBCon = string.Empty;
        protected bool m_AccessStagingDBIsGood = false;
        protected string m_TaskManDBCon = string.Empty;
        protected bool m_TaskManDBIsGood = false;
        protected bool m_UseTaskMan = false;
        protected string m_RMXSecurityDBSourceName = "RMXSecurity";//sdesai31 for s3
        protected string m_RMXSecurityDBCon = string.Empty;
        protected bool m_RMXSecurityDBIsGood = false;
        protected string[] m_ClearedTables;
        protected string[] m_ClearedTablesAccess; // makur24 30/06/2015 Clean Access stgaging MITS 38234 
        protected string m_ErrMsg = string.Empty;
        protected string m_ProcessMsg = string.Empty;  //nkhetan -PUS - 21 Nov 2017
        protected bool m_CriticalError;
        protected string m_InfoMsg = string.Empty;
        protected bool m_Logging;
        protected string m_WarnMsg = string.Empty;
        protected string m_RMXDataSourceName = string.Empty;
        protected string m_rmADocumentPoolPath = string.Empty;
        protected bool m_UseUnsecureSSL = false;
        protected JobStatus m_ExitCode = JobStatus.NO_STATUS_SET;
        protected string ediormedi = string.Empty;
        private int iDSNID = 0;
        protected string a_FilePath = string.Empty;
        protected string S3BucketOnCloud = string.Empty;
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
        protected string sTableList = "";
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
        protected string languageCode = "1033";
        protected readonly int clientId = 0;

        protected struct StructFtpConfig
        {
            public string Ftpserver { get; set; }
            public string Ftppath { get; set; }
            public string Ftplogin { get; set; }
            public string Ftppass { get; set; }
            public string Sftp { get; set; }
            public string Sftpkey { get; set; }
            public bool BImportArchive { get; set; }
            public string ImportRenameTo { get; set; }
            public List<string> PushFileList { get; set; }
        }
        protected DIBase(IConfiguration configuration, ConnectionStrings connectionStrings, ILogger jobLogger, int clientId, string languageCode)
        {
            this.jobLogger = jobLogger;
            this.configuration = configuration;
            this.connectionStrings = connectionStrings;
            this.ClientId = clientId;
            this.languageCode = languageCode;
        }

        protected DIBase()
        {

        }

        protected StructFtpConfig ftpconfig;

        public static int GetLineNumber(Exception e)
        {
            var lineNumber = 0;
            const string lineSearch = ":line ";
            var index = e.StackTrace.LastIndexOf(lineSearch);
            if (index != -1)
            {
                var lineNumberText = e.StackTrace[(index + lineSearch.Length)..];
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
                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.ReadConfig", ClientId, languageCode);
                return;
            }

            char[] delimiters = { '|', ',', '\t' };
            try
            {
                if (string.IsNullOrEmpty(TaskDatabase))
                {
                    m_UseTaskMan = false;
                    m_TaskManDBIsGood = false;
                    WarningMessage = Globalization.GetString("Claims.Scheduler.1099.Connection", ClientId, languageCode);
                    return;
                }
                m_UseTaskMan = true;
                m_TaskManDBIsGood = true;
                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.ConnectionFound", ClientId, languageCode);
                object[] oArr = new object[] { iDSNID, TaskId, SDSN, SUser };
                QueryFetchmuldata(string.Format("SELECT TM_DSNID,TASK_TYPE_ID, TM_DSN, TM_USER,OPTIONSET_ID from TM_JOBS where JOB_ID = {0}", JobId), ref oArr, TaskDatabase);
                iDSNID = Convert.ToInt32(oArr[0]);
                TaskId = Convert.ToInt32(oArr[1]);
                SDSN = oArr[2].ToString();
                SUser = oArr[3].ToString();
                sGDSN = SDSN;
                sGUser = SUser;

                using DbConnection objConn = DbFactory.GetDbConnection(TaskDatabase);
                objConn.Open();
                string sSQL = string.Empty;
                IScheduleType = Optionset != string.Empty
                    ? Convert.ToInt32(objConn.ExecuteScalar(string.Format("SELECT SCHEDULE_TYPE_ID from TM_SCHEDULE where OPTIONSET_ID = {0}", Optionset)))
                    : 1;
                this.CheckConfigTable(objConn);

                if (count > 0)
                {
                    boolRMExress = true;
                    sSQL = "SELECT * FROM DA_CONFIG WHERE DSNID = " + iDSNID;
                    DataSet objResult = DbFactory.GetDataSet(TaskDatabase, sSQL, ClientId);
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.StagingConnection", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
                    StagingDatabase = objResult.Tables[0].Rows[0]["StagingDataSource"].ToString();
                    if (string.IsNullOrEmpty(StagingDatabase))
                    {
                        m_StagingDBIsGood = false;
                        ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.NoStagingConnection", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
                    }
                    else
                    {
                        m_StagingDBIsGood = true;
                        InfoMessage = Globalization.GetString("Claims.Scheduler.1099.StagingConnectionFound", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
                    }

                    object[] oArr2 = new object[] { Jobname, DocumentManagementEnabled, DocumentPoolPath, KeepJobFiles };
                    QueryFetchmuldata(string.Format("SELECT JOB_NAME,DocumentManagementEnabled,rmADocumentPoolPath,KeepJobFilesOnSuccess from DA_JOB_NAMES where DSNID = {0} AND TASK_TYPE_ID = {1}", iDSNID, TaskId), ref oArr2, TaskDatabase);
                    Jobname = oArr2[0].ToString();
                    bool.TryParse(oArr2[1].ToString(), out bool documentManagementEnabled);
                    DocumentManagementEnabled = documentManagementEnabled;
                    DocumentPoolPath = oArr2[2].ToString();
                    bool.TryParse(oArr2[3].ToString(), out bool keepJobFiles);
                    KeepJobFiles = keepJobFiles;
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.RetFileStorage", ClientId, languageCode);
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.ClaimsTempFolder", ClientId, languageCode);
                    FilePath = rMConfigurator.TempPath;
                    a_FilePath = objResult.Tables[0].Rows[0]["FilePath"].ToString().ToLower();
                    AttachSeprtr = objResult.Tables[0].Rows[0]["DocAttachNameDelimeter"].ToString();
                    S3BucketOnCloud = objResult.Tables[0].Rows[0]["S3BucketOnCloud"].ToString().ToLower();
                    FilePathUNC = configuration.GetValue<string>("TempPathUNC");
                    CheckFilePath();
                }
                else
                {
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.StagingConnection", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
                    StagingDatabase = connectionStrings.StagingDataSource;
                    CheckStagingConnectionString();

                    Jobname = "J_1099";
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.RetFileStorage", ClientId, languageCode);
                    FilePath = rMConfigurator.TempPath;
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.ClaimsTempFolder", ClientId, languageCode);
                    a_FilePath = configuration.GetValue<string>("FilePath");
                    S3BucketOnCloud = configuration.GetValue<string>("S3BucketOnCloud");
                    AttachSeprtr = configuration.GetValue<string>("DocAttachNameDelimeter");
                    FilePathUNC = configuration.GetValue<string>("TempPathUNC");
                    if (string.IsNullOrEmpty(FilePath))
                    {
                        ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.FilePathNotFound", ClientId, languageCode);
                    }
                    bool.TryParse(configuration.GetValue<string>("KeepJobFilesOnSuccess"), out bool keepJobFiles);
                    KeepJobFiles = keepJobFiles;
                    InfoMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.TempFileRetain", ClientId, languageCode), KeepJobFiles ? "" : Globalization.GetString("Claims.Scheduler.1099.Not", ClientId, languageCode));
                }

                sTableList = configuration.GetValue<string>("ClearedTables");
                ImportStagingTables(delimiters);
                bool.TryParse(configuration.GetValue<string>("UseUnsecureSSL"), out m_UseUnsecureSSL);
                Fileinfo(SDSN, SUser);
                SRegion = configuration.GetValue<string>("Region");
                Doc_path_type = this.DocPathType();
                FileLocation = !string.IsNullOrEmpty(S3BucketOnCloud) && S3BucketOnCloud != "%s3bucketname%" ? "1" : "0";
                CheckAWS();
            }
            catch (System.Exception e)
            {
                ErrorMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.FailedRetrieveConfiguration", ClientId, languageCode), e.Message, DIBase.GetLineNumber(e));
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        private void CheckConfigTable(DbConnection objConn)
        {
            string sSQL;
            if (objConn.DatabaseType.ToString() == "DBMS_IS_ORACLE")
            {
                sSQL = "select count(*) from user_tables where upper(table_name) = 'DA_CONFIG'";
            }
            else
            {
                sSQL = "select count (*) from information_schema.tables where table_name = 'DA_CONFIG'";
            }

            count = Convert.ToInt32(objConn.ExecuteScalar(sSQL));
        }

        private void CheckFilePath()
        {
            if (string.IsNullOrEmpty(FilePath))
            {
                ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.FilePathNotDaConfig", ClientId, languageCode);
            }
        }

        private void CheckStagingConnectionString()
        {
            if (string.IsNullOrEmpty(StagingDatabase))
            {
                m_StagingDBIsGood = false;
                ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.NoStagingConnection", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
            }
            else
            {
                m_StagingDBIsGood = true;
                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.StagingConnectionFound", ClientId, languageCode) + "\"" + StagingDBSourceName + "\".";
            }
        }

        private void ImportStagingTables(char[] delimiters)
        {
            if (string.IsNullOrEmpty(sTableList))
            {
                WarningMessage = Globalization.GetString("Claims.Scheduler.1099.StagingClear", ClientId, languageCode);
            }
            else
            {
                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.ImportedStagingTables", ClientId, languageCode);
                m_ClearedTables = sTableList.Split(delimiters);
            }
        }

        public JobStatus ExitCode
        {
            get { return m_ExitCode; }
            set
            {
                m_ExitCode = value; Environment.ExitCode = (int)value;
                InfoMessage = Globalization.GetString("Claims.Scheduler.1099.NewExitStatus", ClientId, languageCode) + Environment.ExitCode;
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
        public bool DocumentManagementEnabled { get; set; }

        /// <summary>
        /// Path of working directory for unprocessed documents.
        /// </summary>
        public string DocumentPoolPath { get; set; }

        public bool KeepJobFiles { get; set; }

        /// <summary>
        /// Client Id for the Application. 0 for base deployment
        /// </summary>
        public int ClientId { get; set; }

        public string SAPImportPathFile { get; set; } = string.Empty;
        public string SEmployeeInputFilePathName { get; set; } = string.Empty;
        public string FilePath1 { get; set; } = string.Empty;
        public int Ind_ISO { get; set; } = 0;
        public string Jobname { get; set; } = string.Empty;
        public string FileLocation { get; set; } = string.Empty;
        protected string StagingDBSourceName { get; set; } = "StagingDataSource";
        protected string StagingDBCon { get; set; } = string.Empty;
        public int Doc_path_type { get; set; } = 0;
        public string SRegion { get; set; } = string.Empty;
        public string Sdbtype { get; set; } = string.Empty;
        public string STwoGb { get; set; } = string.Empty;
        public string SImportArea { get; set; } = string.Empty;
        public bool BSuppflag { get; set; } = false;
        public string ATrack { get; set; } = string.Empty;
        public string SDSN { get; set; } = string.Empty;
        public string SUser { get; set; } = string.Empty;
        public string SVersion { get; set; } = "Version:CMD.2021.09";
        public string SingleClaimNumber { get; set; } = string.Empty;
        public string Ui_Release { get; set; } = string.Empty;
        public int I_StatusID { get; set; } = 0;
        public bool HexitNA { get; set; } = true;
        public int Batch_id { get; set; } = 0;
        public int IRun { get; set; } = 0;
        public string Isexportimport { get; set; } = string.Empty;
        public string ExportType { get; set; } = string.Empty;
        public string AttachSeprtr { get; set; } = string.Empty;
        public string Typeoffile { get; set; } = string.Empty;
        public bool BFtpConnTest { get; set; } = true;
        public int IScheduleType { get; set; } = 1;
        public string SImportFileNameConcatCSV { get; set; } = string.Empty;
        public string SImportFileNameConcatCSVToArchive { get; set; } = string.Empty;
        public bool Ftpconfigexist { get; set; }
        public int IntEDIExtractStatesSeparateFiles { get; set; } = 0;
        public bool BFileExistsAtFTP { get; set; } = false;
        public bool BFileExistsAtFilePath { get; set; } = false;
        public string STprod { get; set; } = string.Empty;
        public int IRecCountEDI { get; set; } = 0;
        public int IRunCount { get; set; } = 0;
        public int IPayeeEIDInFile { get; set; } = 0;
        public string SUseDoubleQuotes1099 { get; set; } = string.Empty;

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
        public void AssignExitCode(JobStatus jobStatus) => m_ExitCode = jobStatus;

        public void AssignExitCode(JobStatus jobStatus) => m_ExitCode = jobStatus;

        public void AssignUNCPath(string path) => m_FilePathUNC = path;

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
                ErrorMessage = Globalization.GetString("Claims.Scheduler.1099.BadDbConnection", clientId, languageCode);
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
                    IPayeeEIDInFile = Convert.ToInt32(XmlDoc.SelectSingleNode("//Include_EID_In_Payee_File").InnerText.ToString());
                    SUseDoubleQuotes1099 = XmlDoc.SelectSingleNode("//Use_Double_Quotes").InnerText.ToString();
                }

                if (xmlFilename != string.Empty)
                {
                    SImportFileNameConcatCSV = xmlFilename;
                }

                if (xmlTinfilename != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + xmlTinfilename;
                }

                if (claimfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + claimfile;
                }

                if (stdplfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + stdplfile;
                }

                if (stdclfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + stdclfile;
                }
                if (adjfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + adjfile;
                }
                if (payfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + payfile;
                }
                if (SEmployeeInputFilePathName != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + SEmployeeInputFilePathName;
                }
                if (SAPImportPathFile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + SAPImportPathFile;
                }
                if (enhfile != string.Empty)
                {
                    SImportFileNameConcatCSV = SImportFileNameConcatCSV + ',' + enhfile;
                }                                                                           //mpandey24 Automation end.

                SImportFileNameConcatCSVToArchive = SImportFileNameConcatCSV;   //mpandey24 sImportFileNameConcatCSVToArchive will be used to archive import file at end of JOB execution 
            }
            catch (Exception e)
            {
                ErrorMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.Fileinfo", clientId, languageCode), e.Message, DIBase.GetLineNumber(e));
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
                if (Doc_path_type == 2 || (!string.IsNullOrEmpty(S3BucketOnCloud) && S3BucketOnCloud != "%s3bucketname%"))
                {
                    string accessKey = configuration.GetValue<string>("AWSAccessKey");
                    string secretKey = configuration.GetValue<string>("AWSSecretKey");
                    using IAmazonS3 client = new AmazonS3Client(accessKey, secretKey, RegionEndpoint.GetBySystemName(SRegion));
                    ListBucketsResponse responsebucket = client.ListBucketsAsync().Result;
                    if (!responsebucket.Buckets.Any(x => x.BucketName.Equals(this.S3BucketOnCloud)))
                    {
                        throw new RMAppException("Bucket name not found.");
                    }
                }
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                ErrorMessage = $"{amazonS3Exception.Message} {Globalization.GetString("Claims.Scheduler.1099.AtLine", clientId, languageCode)} {DIBase.GetLineNumber(amazonS3Exception)}";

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
                    ErrorMessage = string.Format(Globalization.GetString("Claims.Scheduler.1099.CheckAws", clientId, languageCode), e.Message);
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
                ErrorMessage = $"{e.Message} {Globalization.GetString("Claims.Scheduler.1099.MethodName", clientId, languageCode)} {System.Reflection.MethodInfo.GetCurrentMethod().Name} at line {DIBase.GetLineNumber(e)}";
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
                ErrorMessage = $"{e.Message}. {Globalization.GetString("Claims.Scheduler.1099.MethodName", clientId, languageCode)} {System.Reflection.MethodInfo.GetCurrentMethod().Name} {Globalization.GetString("Claims.Scheduler.1099.AtLine", clientId, languageCode)} {DIBase.GetLineNumber(e)}";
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
            Ftpconfigexist = true;
            int iStateRowID = GetStateRowID(state);
            ftpconfig.Ftpserver = string.Empty;
            ftpconfig.Ftppath = string.Empty;
            ftpconfig.Ftplogin = string.Empty;
            ftpconfig.Ftppass = string.Empty;
            ftpconfig.Sftp = string.Empty; //asharma590
            ftpconfig.Sftpkey = string.Empty; //asharma590
            string sTestProdInd = string.Empty;

            object[] oArr = new object[] { ftpconfig.Ftpserver, ftpconfig.Ftppath, ftpconfig.Ftplogin, ftpconfig.Ftppass, ftpconfig.Sftp, ftpconfig.Sftpkey };  //asharma590

            switch (STprod)
            {
                case "1":
                    sTestProdInd = "Test";
                    break;
                case "0":
                    sTestProdInd = "Production";
                    break;
            }

            bool bSftpTableExists = CheckExistenseTable("DA_SFTP_INFO");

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

            if (Ftpconfigexist)
            {
                ValidateServer();
                ValidatePath();
                ValidateLogin();
                ValidatePassword();

                if (string.IsNullOrEmpty(ftpconfig.Sftpkey) && string.IsNullOrEmpty(ftpconfig.Ftppass) && ftpconfig.Sftp == "True")
                {
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.SSHKeyNotProvided", clientId, languageCode);
                }
            }
        }

        private void ValidatePassword()
        {
            if (string.IsNullOrEmpty(ftpconfig.Ftppass))
            {
                if (ftpconfig.Sftp == "False")
                {
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.FtpPasswordNotProvided", clientId, languageCode);
                }
                else if (string.IsNullOrEmpty(ftpconfig.Sftpkey) && ftpconfig.Sftp == "True")
                {
                    InfoMessage = Globalization.GetString("Claims.Scheduler.1099.SFtpPasswordNotProvided", clientId, languageCode);
                }
            }
        }

        private void ValidateLogin()
        {
            if (string.IsNullOrEmpty(ftpconfig.Ftplogin))
            {
                InfoMessage = ftpconfig.Sftp == "True" ? Globalization.GetString("Claims.Scheduler.1099.SFtpLoginNotProvided", clientId, languageCode) : Globalization.GetString("Claims.Scheduler.1099.FtpLoginNotProvided", clientId, languageCode);
            }
        }

        private void ValidatePath()
        {
            if (string.IsNullOrEmpty(ftpconfig.Ftppath))
            {
                InfoMessage = ftpconfig.Sftp == "True" ? Globalization.GetString("Claims.Scheduler.1099.SFtpPathNotProvided", clientId, languageCode) : Globalization.GetString("Claims.Scheduler.1099.FtpPathNotProvided", clientId, languageCode);
            }
        }

        private void ValidateServer()
        {
            if (string.IsNullOrEmpty(ftpconfig.Ftpserver))
            {
                InfoMessage = ftpconfig.Sftp == "True" ? Globalization.GetString("Claims.Scheduler.1099.SFtpServerNotProvided", clientId, languageCode) : Globalization.GetString("Claims.Scheduler.1099.FtpServerNotProvided", clientId, languageCode);
            }
        }

        private void GetFtpConfiguration(object[] oArr)
        {
            if (oArr != null && oArr.Any(x => x.ToString() != string.Empty))
            {
                ftpconfig.Ftpserver = oArr[0].ToString();
                ftpconfig.Ftppath = oArr[1].ToString();
                ftpconfig.Ftplogin = oArr[2].ToString();
                ftpconfig.Ftppass = oArr[3].ToString();
                ftpconfig.Sftp = oArr[4].ToString();
                ftpconfig.Sftpkey = oArr[5].ToString();
                ftpconfig.BImportArchive = true;
            }
            else if (oArr.All(x => x.ToString() == string.Empty))
            {
                Ftpconfigexist = false;
                BFtpConnTest = false;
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