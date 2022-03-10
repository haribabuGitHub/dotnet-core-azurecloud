namespace Claims.Schduler.DaLegacyCommon
{
    using Amazon;
    using Amazon.S3;
    using Amazon.S3.Model;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security.Encryption;
    using DocumentFormat.OpenXml;
    using DocumentFormat.OpenXml.Packaging;
    using DocumentFormat.OpenXml.Spreadsheet;
    using Ionic.Zip;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;


    /// <summary>
    /// This class controls all the file and database operations to be used in conjunction with the execution of a job.
    /// </summary>
    public class DIMaintenance : DIBase
    {
        private readonly IDIJob m_job;
        private readonly string m_sPassword;

        //ipuri End
        int iMainFtpFunction = 0;

        public int NewJobId { get; set; } = 0;
        public int OldJobId { get; set; } = 0;

        // mpandey24 FTP functionlity 
        enum FTPfunction
        {
            NONE,
            PULL,
            PUSH,
            DELETE,
            RENAME,
            MAKEDIR,
            FILESIZE,
            FILELIST,
            DETAILEDLIST,
            CONNECT,
            LESS,
            PASSWORD,
            MISSING,
            ERROR,
            UNZIP,
            ZIP,
            DIS,
            TEST
        };

        enum TenNinetyNineFiles
        {
            None,
            TenNinetyNineData,
            TenNinetyNineOrg,
            TenNinetyNinePayees,
            TenNinetyNineNec
        }

        // mpandey24 FTP functionality
        //akumar523 added this function because cyclic calling is created if we call the refrences 
        //1099 NEC Changes
        public void GenerateTaxportFile()
        {
            string DataHeader = "PTIN,TIN,Medical(Box 6),Special(Box 13),Special(Box 10)";
            string OrgHeader = "TIN,TIN Type,Last Name,Also Known As,Address,City,State,Zip Code,Phone Number";
            string PayeesHeader = "TIN,TIN Type,Name,Address Line1,Address Line2,City,State,Zip Code";
            string NecHeader = "PTIN,TIN,Other(Box 1)";
            int imergeifNodeCount = 8;
            List<string> RM1099Files = new List<string> { };

            if (IPayeeEIDInFile == 1)
            {
                PayeesHeader = PayeesHeader + ",Entity ID";
                imergeifNodeCount = 9;
            }
            RM1099Files.AddRange(System.IO.Directory.GetFiles(this.GetCompletePath(), "1099*", SearchOption.TopDirectoryOnly).Where((s => (s.ToLower().LastIndexOf("log") <= -1))));

            if (RM1099Files.Count > 0)
            {
                string sTaxportAPDir = this.GetCompletePath() + "TaxPortAPFiles";
                try
                {
                    CreateDirectory(sTaxportAPDir);
                }
                catch (IOException ioex)
                {
                    InfoMessage = string.Format("Failed to create Directory : {0}, Error: {1} ", sTaxportAPDir, ioex);
                }

                if (!Directory.Exists(sTaxportAPDir))
                {
                    InfoMessage = string.Format("Location {0} does not exists Taxport file writing aborted.", sTaxportAPDir);
                    return;
                }

                foreach (string filename in RM1099Files)
                {
                    string CSVFileWithPath = filename;
                    string excelfilename = System.IO.Path.GetFileName(CSVFileWithPath);
                    string TargetTaxPortFileWithPath = $"{sTaxportAPDir}\\{excelfilename.Substring(0, excelfilename.LastIndexOf('.'))}.xlsx";
                    string fileHeader = string.Empty;
                    string sdelimit = string.Empty;
                    int imergeCellIndex = 0;
                    sdelimit = this.SUseDoubleQuotes1099.Equals("1") ? "\",\"" : "\',\'";
                    TenNinetyNineFiles tenNinetyNineFiles = GetTenNinetyNineFileType(excelfilename);

                    switch (tenNinetyNineFiles)
                    {
                        case TenNinetyNineFiles.TenNinetyNineData:
                            fileHeader = DataHeader;
                            imergeCellIndex = 0;
                            sdelimit = ",";
                            break;
                        case TenNinetyNineFiles.TenNinetyNineOrg:
                            fileHeader = OrgHeader;
                            imergeCellIndex = 3;
                            imergeifNodeCount = 9;
                            break;
                        case TenNinetyNineFiles.TenNinetyNinePayees:
                            fileHeader = PayeesHeader;
                            imergeCellIndex = 3;
                            break;
                        case TenNinetyNineFiles.TenNinetyNineNec:
                            fileHeader = NecHeader;
                            imergeCellIndex = 0;
                            sdelimit = ",";
                            break;
                    }

                    DIMaintenance.ConvertToExcelFromDelimitedFile(CSVFileWithPath, TargetTaxPortFileWithPath, fileHeader, sdelimit, imergeCellIndex, imergeifNodeCount);
                }
            }
        }

        private TenNinetyNineFiles GetTenNinetyNineFileType(string excelfilename)
        {
            TenNinetyNineFiles tenNinetyNineFiles = TenNinetyNineFiles.None;
            if (excelfilename.ToLower().Contains("1099data"))
            {
                tenNinetyNineFiles = TenNinetyNineFiles.TenNinetyNineData;
            }
            else if (excelfilename.ToLower().Contains("1099org"))
            {
                tenNinetyNineFiles = TenNinetyNineFiles.TenNinetyNineOrg;
            }
            else if (excelfilename.ToLower().Contains("1099payees"))
            {
                tenNinetyNineFiles = TenNinetyNineFiles.TenNinetyNinePayees;
            }
            else if (excelfilename.ToLower().Contains("1099nec"))
            {
                tenNinetyNineFiles = TenNinetyNineFiles.TenNinetyNineNec;
            }

            return tenNinetyNineFiles;
        }

        public delegate AttachDetails DocumentValidation(string DocumentFileName, string AttachSeprtr, string fname);

        /// <summary>
        /// Instantiate a maintenance class for a job.
        /// </summary>
        /// <param name="job">The job to attach the maintenance class to.</param>
        public DIMaintenance(IDIJob job, string moduleName, IConfiguration configuration, ConnectionStrings connectionStrings, Microsoft.Extensions.Logging.ILogger jobLogger)
        : base(configuration, connectionStrings, jobLogger)
        {
            this.ModuleName = moduleName;
            m_job = job;
            m_sPassword = "";
            CreateOutputDirectory();
        }

        /// <summary>
        /// Create the directory for output files.
        /// </summary>
        public void CreateOutputDirectory()
        {
            if (CriticalError)
            {
                InfoMessage = "Creation of temporary directory skipped due to critical errors.";
                return;
            }
            try
            {
                if (DocumentManagementEnabled)
                {
                    if (Doc_path_type == 2 || (!string.IsNullOrEmpty(S3BucketOnCloud) && S3BucketOnCloud != "%s3bucketname%"))
                    {
                        CreateDirectoryOnS3();
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(DocumentPoolPath) || (ClientId == 0 && !Directory.Exists(DocumentPoolPath)) || ClientId != 0 && !Directory.Exists(DocumentPoolPath.Replace(string.Format("{0:D6}", ClientId), "")))
                        {
                            ErrorMessage = "No valid document path found for attachments.";
                            return;
                        }

                        string completedPath = Path.Combine(DocumentPoolPath, "SuccessfulImports");
                        CreateDirectory(completedPath);
                        completedPath = Path.Combine(DocumentPoolPath, "RejectedImports");
                        CreateDirectory(completedPath);
                    }
                }
                InfoMessage = "Creating directory " + GetCompletePath();
                Directory.CreateDirectory(GetCompletePath());
            }
            catch (Exception)
            {
                m_CriticalError = true;
            }
        }

        private void CreateDirectoryOnS3()
        {
            string accessKey = Configuration.GetValue<string>("AWSAccessKey");
            string secretKey = Configuration.GetValue<string>("AWSSecretKey");
            using IAmazonS3 client = new AmazonS3Client(accessKey, secretKey, RegionEndpoint.GetBySystemName(SRegion));
            S3Bucket objS3bk = new S3Bucket();
            objS3bk.BucketName = Doc_path_type == 2 ? a_FilePath : S3BucketOnCloud;
            ListBucketsResponse responsebucket = client.ListBucketsAsync().Result;
            if (responsebucket.Buckets.Contains(objS3bk))
            {
                PutBucketRequest request = new PutBucketRequest();
                request.BucketName = S3BucketOnCloud;
                _ = client.PutBucketAsync(request).Result;
            }

            try
            {
                string ckey = string.Empty;
                ckey = DocumentPoolPath + "/" + "SuccessfulImports/";
                PutObjectRequest request = new PutObjectRequest()
                {
                    BucketName = S3BucketOnCloud,
                    Key = ckey
                };

                _ = client.PutObjectAsync(request).Result;

                ckey = DocumentPoolPath + "/" + "RejectedImports/";
                request = new PutObjectRequest()
                {
                    BucketName = this.S3BucketOnCloud,
                    Key = ckey
                };
                _ = client.PutObjectAsync(request).Result;
            }

            catch (AmazonS3Exception amazonS3Exception)
            {
                LogS3Error(amazonS3Exception);
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        private static void CreateDirectory(string completedPath)
        {
            if (!Directory.Exists(completedPath))
            {
                Directory.CreateDirectory(completedPath);
            }
        }

        private void LogS3Error(AmazonS3Exception amazonS3Exception)
        {
            if (amazonS3Exception.Message.ToString().Contains("specified bucket"))
            {
                ErrorMessage = Doc_path_type == 2
                    ? amazonS3Exception.Message + " at line " + GetLineNumber(amazonS3Exception) + " i.e. BucketName: " + a_FilePath + "' in Filepath column of DA_CONFIG table."
                    : amazonS3Exception.Message + " at line " + GetLineNumber(amazonS3Exception) + " i.e. BucketName: " + this.S3BucketOnCloud + "' in S3BucketOnCloud column of DA_CONFIG table."; //akumar523 adding strack trce
            }
            else
            {
                ErrorMessage = amazonS3Exception.Message + " i.e. BucketName: " + this.S3BucketOnCloud;
            }
        }

        /// <summary>
        /// Clear the files in and remove the temporary directory for files.
        /// </summary>
        public void PurgeFolder()
        {
            if (CriticalError)
            {
                InfoMessage = "Temporary file storage not removed due to critical errors.";
                return;
            }

            if (KeepJobFiles)
            {
                return;
            }

            if ((ExitCode == JobStatus.SUCCESS || ExitCode == JobStatus.VALIDATION_FAILED)
                && ErrorMessage.Length == 0 && m_UseTaskMan)
            {
                try
                {
                    List<string> directories = new List<string>();
                    List<string> files = new List<string>();

                    directories.AddRange(Directory.GetDirectories(GetCompletePath(), "*", SearchOption.AllDirectories));
                    files.AddRange(Directory.GetFiles(GetCompletePath()));
                    foreach (string dirPath in directories)
                    {
                        files.AddRange(Directory.GetFiles(dirPath));
                    }

                    foreach (string filePath in files)
                    {
                        InfoMessage = "Deleting " + filePath;
                        File.Delete(filePath);
                    }
                    InfoMessage = "Removing directory " + GetCompletePath();
                    Directory.Delete(GetCompletePath(), true);
                }
                catch (Exception e)
                {
                    ErrorMessage = "Failed to completely remove temporary file storage. ( " + e.Message + " )" + " at line " + GetLineNumber(e);
                    ExitCode = JobStatus.JOB_FAILED;
                }
            }
            else
            {
                if (m_UseTaskMan)
                {
                    ErrorMessage = "Temporary file storage was not removed due to job errors.";
                }
            }
        }

        /// <summary>
        /// Check if the validation error log table contains errors
        /// bschroeder - this is no longer checking the file size of the error-log file.
        /// </summary>
        public void CheckValidation()
        {
            int errorcount;
            errorcount = QueryStagingInt("SELECT COUNT(1) FROM ERROR_LOG WHERE JOBID = " + int.Parse(JobId) + " AND IS_VALIDATION = 0");
            if (errorcount > 0)
            {
                ExitCode = JobStatus.JOB_FAILED;
            }
            else
            {
                errorcount = QueryStagingInt("SELECT COUNT(1) FROM ERROR_LOG WHERE JOBID = " + int.Parse(JobId) + " AND IS_VALIDATION = 1");
                if (errorcount > 0)
                {
                    ExitCode = JobStatus.VALIDATION_FAILED;
                }
                else
                {
                    errorcount = QueryStagingInt("SELECT COUNT(1) FROM ERROR_LOG WHERE JOBID = " + int.Parse(JobId));
                    if (errorcount > 0)
                    {
                        ExitCode = JobStatus.VALIDATION_FAILED;
                    }
                }
            }
        }

        /// <summary>
        /// Get the generated name for the task's zipfile.
        /// </summary>
        /// <returns>String containing name of the zipfile.</returns>
        public string GetZipName()
        {
            return ModuleName + JobId.ToString().PadLeft(8, '0') + ".zip";
        }

        /// <summary>
        /// Return the complete path of the task's zipfile.
        /// </summary>
        /// <returns>String containing the complete path.</returns>
        public string GetZipPath()
        {
            return GetCompletePath() + GetZipName();
        }

        /// <summary>
        /// Create the zipfile with default name.  
        /// </summary>
        public void CreateZip()
        {
            CreateZip(GetZipName());
        }

        /// <summary>
        /// Create the zipfile with name dictated by caller.  Zipfiles created in this way will not be added to the database.
        /// </summary>
        /// <param name="filename">Name (only) of the zipfile to create</param>
        public void CreateZip(string filename)
        {
            try
            {
                int fileCount = 0;

                using var zip = new ZipFile(GetCompletePath() + filename);
                foreach (string file in Directory.GetFiles(GetCompletePath()))
                {
                    if (!file.EndsWith(".zip"))
                    {
                        fileCount++;
                        zip.AddFile(file);

                        InfoMessage = "Added file " + file + " to archive " + filename;
                    }
                }

                if (ModuleName == "RM1099")          //modified to add taxport file in subfolder within Zip file
                {
                    foreach (string folder in Directory.GetDirectories(GetCompletePath()))
                    {
                        foreach (string file in Directory.GetFiles(folder))
                        {
                            if (!folder.EndsWith(".zip"))
                            {
                                zip.AddFile(file);
                            }
                        }
                    }
                }

                InfoMessage = "Added " + fileCount + " files to archive in total";
                if (m_sPassword.Length > 0)
                {
                    zip.Password = m_sPassword;
                    InfoMessage = "Archive protected with password";
                }
            }
            catch (System.Exception e)
            {
                ErrorMessage = "Failed to create zipped file archive. (" + e.Message + ")" + " at line " + GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        /// <summary>
        /// Add a file to the task manager database TM_JOBS_DOCUMENT table.
        /// </summary>
        /// <param name="filePath">The full path of the file to insert into the DB.</param>
        public void FileToDatabase(string filePath)
        {
            if (m_UseTaskMan && m_TaskManDBIsGood)
            {
                FileStream stream;
                byte[] fileData;

                InfoMessage = "Preparing to write " + filePath + " to the Task Manager Database.";
                try
                {
                    stream = new FileStream(filePath, FileMode.Open);
                    fileData = new byte[stream.Length];

                    stream.Read(fileData, 0, (int)stream.Length);

                    stream.Close(); //MITS 16007 - this was missing.
                }
                catch (Exception e)
                {
                    //akumar523
                    ErrorMessage = "Failed to open " + filePath + " for inserting into task database (" + e.Message + ")" + " " + "at line " + DIBase.GetLineNumber(e);
                    ExitCode = JobStatus.JOB_FAILED;
                    return;
                }
                try
                {
                    using DbConnection dbConnection = DbFactory.GetDbConnection(TaskDatabase);
                    dbConnection.Open();
                    DbCommand cmdInsert = dbConnection.CreateCommand();
                    DbParameter paramFileId = cmdInsert.CreateParameter();
                    DbParameter paramJobId = cmdInsert.CreateParameter();
                    DbParameter paramFileName = cmdInsert.CreateParameter();
                    DbParameter paramFileData = cmdInsert.CreateParameter();
                    DbParameter paramContentType = cmdInsert.CreateParameter();
                    DbParameter paramLength = cmdInsert.CreateParameter();

                    cmdInsert.CommandText = "INSERT INTO TM_JOBS_DOCUMENT " +
                        "(TM_FILE_ID, JOB_ID, FILE_NAME, FILE_DATA, CONTENT_TYPE, CONTENT_LENGTH) VALUES " +
                        "(~FileId~, ~JobId~, ~FileName~, ~FileData~, ~ContentType~, ~ContentLength~)";

                    paramFileId.Direction = ParameterDirection.Input;
                    paramFileId.Value = int.Parse(JobId);
                    paramFileId.ParameterName = "FileId";
                    paramFileId.SourceColumn = "TM_FILE_ID";
                    cmdInsert.Parameters.Add(paramFileId);

                    paramJobId.Direction = ParameterDirection.Input;
                    paramJobId.Value = int.Parse(JobId);
                    paramJobId.ParameterName = "JobId";
                    paramJobId.SourceColumn = "JOB_ID";
                    cmdInsert.Parameters.Add(paramJobId);

                    paramFileName.Direction = ParameterDirection.Input;
                    paramFileName.Value = GetZipName();
                    paramFileName.ParameterName = "FileName";
                    paramFileName.SourceColumn = "FILE_NAME";
                    cmdInsert.Parameters.Add(paramFileName);

                    paramFileData.Direction = ParameterDirection.Input;
                    paramFileData.Value = fileData;
                    paramFileData.ParameterName = "FileData";
                    paramFileData.SourceColumn = "FILE_DATA";
                    cmdInsert.Parameters.Add(paramFileData);

                    paramContentType.Direction = ParameterDirection.Input;
                    paramContentType.Value = "";
                    paramContentType.ParameterName = "ContentType";
                    paramContentType.SourceColumn = "CONTENT_TYPE";
                    cmdInsert.Parameters.Add(paramContentType);

                    paramLength.Direction = ParameterDirection.Input;
                    paramLength.Value = fileData.Length;
                    paramLength.ParameterName = "ContentLength";
                    paramLength.SourceColumn = "CONTENT_LENGTH";
                    cmdInsert.Parameters.Add(paramLength);

                    cmdInsert.ExecuteNonQuery();

                    InfoMessage = "File successfully written to Task Manager database";
                }
                catch (System.Exception e)
                {
                    //akumar523
                    m_TaskManDBIsGood = false;
                    ErrorMessage = "Failed to write " + filePath + " to database due to DB error (" + e.Message + ")" + " " + "at line " + DIBase.GetLineNumber(e);
                    ExitCode = JobStatus.JOB_FAILED;
                }
            }
        }

        /// <summary>
        /// Fried the default zipfile to the task manager database.
        /// </summary>
        public void LogToDatabase()
        {
            FileToDatabase(GetZipPath());
        }

        /// <summary>
        /// Remove all rows from the staging tables listed in the configuration which pertaining to the current Job Id.
        /// </summary>
        public void CleanStagingTables()
        {
            if (!m_StagingDBIsGood)
            {
                return;
            }

            try
            {
                if (ClearedTables != null)
                {
                    using DbConnection dbConnection = DbFactory.GetDbConnection(StagingDatabase);
                    dbConnection.Open();
                    foreach (string s in ClearedTables)
                    {
                        bool bTableexists = CheckExistenseTable(s, StagingDatabase);
                        if (bTableexists)
                        {
                            try
                            {
                                using DbCommand cmdDelete = dbConnection.CreateCommand();
                                DbParameter paramJobId = cmdDelete.CreateParameter();
                                InfoMessage = "Clearing staging table " + s + " for JobId " + JobId;
                                cmdDelete.CommandText = "DELETE FROM " + s + " WHERE JOBID = ~JobId~";
                                paramJobId.Direction = ParameterDirection.Input;
                                paramJobId.Value = int.Parse(this.JobId);
                                paramJobId.ParameterName = "JobId";
                                paramJobId.SourceColumn = "JOBID";
                                cmdDelete.Parameters.Add(paramJobId);
                                cmdDelete.ExecuteNonQuery();
                            }
                            catch (System.Exception e)
                            {
                                ErrorMessage = "Unable to clear table Staging Database " + s + " (" + e.Message + ")" + " " + "at line " + DIBase.GetLineNumber(e);
                            }
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                m_StagingDBIsGood = false;
                ErrorMessage = "Failed to clean staging tables (" + e.Message + ")" + " " + "at line " + DIBase.GetLineNumber(e);
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        public void WriteLocalLogs()
        {
            WriteLogFile();
            WriteWarningFile();
            if (Logging || DocumentManagementEnabled)
                WriteProcessFile();
        }
        
        public void WriteExeLog()
        {
            StreamWriter outFile;
            if (ErrorMessage.Length > 0)
            {
                try
                {
                    outFile = File.CreateText(GetCompletePath() + JobId + "_" + ModuleName + "_EXE_ERROR.txt");
                    outFile.Write(ErrorMessage);
                    outFile.Close();
                    ExitCode = JobStatus.JOB_FAILED;
                }
                catch (System.Exception e)
                {
                    Console.WriteLine("Error encountered while writing error file ( " + e.Message + " )");
                    this.ErrorMessage = "Error encountered while writing error file." + e.Message + " at line " + DIBase.GetLineNumber(e);//akumar523
                }
            }
        }

        public void WriteLogFile()
        {
            StreamWriter outFile;

            // npadhy Intentionaly not taken to DB as we have already taken the log file to DB in a previous step
            if (ErrorMessage.Length > 0)
            {
                try
                {
                    outFile = File.CreateText(FilePath1 + JobId + "_" + ModuleName + "_EXE_ERROR.txt");
                    outFile.Write(ErrorMessage);
                    outFile.Write(m_InfoMsg);
                    outFile.Close();
                }
                catch (System.Exception e)
                {
                    Console.WriteLine("Error encountered while writing error file ( " + e.Message + " )");
                    this.ErrorMessage = "Error encountered while writing error file." + e.Message + " at line " + DIBase.GetLineNumber(e);//akumar523
                }
            }
        }

        public void WriteLogFile(string sFilePath, string sMsg)
        {
            StreamWriter outFile;

            if (sMsg.Length > 0)
            {
                try
                {
                    outFile = File.CreateText(sFilePath);
                    outFile.Write(sMsg);
                    outFile.Close();
                }
                catch (System.Exception e)
                {
                    Console.WriteLine("Error encountered while writing error file ( " + e.Message + " )");
                    this.ErrorMessage = "Error encountered while writing error file." + e.Message + " at line " + DIBase.GetLineNumber(e);//akumar523
                }
            }
        }
        public void WriteWarningFile()
        {
            StreamWriter outFile;

            if (WarningMessage.Length > 0)
            {
                try
                {
                    outFile = File.CreateText(FilePath1 + JobId + "_" + ModuleName + "_EXE_WARNING.txt");
                    outFile.Write(WarningMessage);
                    outFile.Close();
                }
                catch (System.Exception e)
                {
                    Console.WriteLine("Error encountered while writing warning file. ( " + e.Message + " )");
                    this.ErrorMessage = "Error encountered while writing error filee." + e.Message + " at line " + DIBase.GetLineNumber(e);//akumar523
                }
            }
        }

        public void WriteProcessFile()
        {
            StreamWriter outFile;

            try
            {
                outFile = File.CreateText(FilePath1 + JobId + "_" + ModuleName + "_EXE_PROCESS.txt");
                outFile.Write(InfoMessage);
                outFile.Close();
            }
            catch (System.Exception e)
            {
                Console.WriteLine("Error encountered while writing process file. ( " + e.Message + " )");
                this.ErrorMessage = "Error encountered while writing error file." + e.Message + " at line " + DIBase.GetLineNumber(e);//akumar523
            }
        }
        public int QueryStagingInt(string query)
        {
            DbCommand cmdSelect;
            DbParameter paramJobId;
            int result = 0;
            if (m_StagingDBIsGood)
            {
                try
                {
                    using DbConnection dbConnection = DbFactory.GetDbConnection(StagingDatabase);
                    dbConnection.Open();
                    cmdSelect = dbConnection.CreateCommand();
                    paramJobId = cmdSelect.CreateParameter();

                    cmdSelect.CommandText = query;

                    if (cmdSelect.ExecuteScalar().GetType() != DBNull.Value.GetType())
                    {
                        result = Convert.ToInt32(cmdSelect.ExecuteScalar());
                    }
                }
                catch (System.Exception e)
                {
                    this.ErrorMessage = "Query (" + query + ") failed. (" + e.Message + ") Int" + " " + "at line " + DIBase.GetLineNumber(e);//akumar523
                }
            }
            else
            {
                this.ErrorMessage = "Unable to process query due to bad staging database connection.";
            }
            return result;
        }

        //avats2 ends

        /// <summary>
        /// Function to handle FTP Push,Pull,Test functionlity
        /// </summary>
        /// <param name="command"></param>
        /// <param name="stateId"></param>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public void FTPCall(string command, string stateId = "0", bool isAttachment = false)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            GetFTPConfig(stateId);

            if (isAttachment)
            {
                ftpconfig.Ftppath = ftpconfig.Ftppath + "//" + "RMADocumentPoolPath" + "//";
            }

            string clientProcess = this.ModuleName;

            if (Ftpconfigexist)
            {
                string decryptedPass = string.Empty;
                Ftp objFTP = new Ftp();
                objFTP.FtpSite = Regex.Replace(ftpconfig.Ftpserver, @"^[hf]t+ps?://", String.Empty);
                objFTP.FtpLogin = ftpconfig.Ftplogin;
                if (clientProcess != "EDI" && command != "TEST")
                {
                    InfoMessage = "FTP/SFTP configuration exist.";
                }
                try
                {
                    decryptedPass = RMCryptography.DecryptString(ftpconfig.Ftppass);
                }
                catch
                {
                    InfoMessage = "The FTP/SFTP password was NOT decrypted properly!";
                }
                if (!string.IsNullOrEmpty(decryptedPass))
                {
                    objFTP.FtpPass = decryptedPass;
                }

                objFTP.FtpPath = ftpconfig.Ftppath;
                objFTP.Sftpval = ftpconfig.Sftp;
                objFTP.Sftpkeys = ftpconfig.Sftpkey;

                FTPfunction ftpfunction;

                ftpfunction = FTPfunction.NONE;
                if (command == "TEST")
                {
                    ftpfunction = FTPfunction.TEST;
                }
                if (command == "PULL")
                {
                    ftpfunction = FTPfunction.PULL;
                    iMainFtpFunction = (int)FTPfunction.PULL;
                }

                if (command == "PUSH")
                {
                    ftpfunction = FTPfunction.PUSH;
                    iMainFtpFunction = (int)FTPfunction.PUSH;
                }
                switch (ftpfunction)
                {
                    case FTPfunction.TEST:
                        {
                            int cntFiles = 0;
                            string[] Files = null;
                            if (this.ftpconfig.Sftp == "False")
                            {
                                Files = objFTP.ExecuteFtpFunction(FTPfunction.FILELIST, bWildCard: false);
                            }
                            else if (this.ftpconfig.Sftp == "True")
                            {
                                Files = objFTP.ExecuteSFtpFunctionGet(FTPfunction.FILELIST, bWildCard: false);
                            }

                            if (Files != null)
                                cntFiles = Files.Length;

                            string[] sep = { "," };
                            string[] importMultipleFiles = SImportFileNameConcatCSV.Split(sep, StringSplitOptions.RemoveEmptyEntries);

                            if (Files != null && importMultipleFiles.All(x => Files.Contains(this.ModuleName != "DDS" ? x : x.Substring(x.IndexOf('_') + 1))))
                            {
                                BFileExistsAtFTP = true;
                            }

                            if (BFtpConnTest)
                            {
                                if (clientProcess != "EDI" && command != "TEST")
                                {
                                    if (this.ftpconfig.Sftp == "False")
                                    {
                                        InfoMessage = (String.Format("Connection to 'ftp://{0}/' was successful.", objFTP.FtpSite));
                                        InfoMessage = (String.Format("Authentication with user '{0}' was successful.", objFTP.FtpLogin));
                                        InfoMessage = (String.Format("FTP folder '/{0}/' exists and contains {1} file/folder(s).", objFTP.FtpPath, cntFiles));
                                    }
                                    if (this.ftpconfig.Sftp == "True")
                                    {
                                        InfoMessage = (String.Format("Connection to 'sftp://{0}/' was successful.", objFTP.FtpSite));
                                        InfoMessage = (String.Format("Authentication with user '{0}' was successful.", objFTP.FtpLogin));
                                        InfoMessage = (String.Format("SFTP folder '/{0}/' exists and contains {1} file/folder(s).", objFTP.FtpPath, cntFiles));
                                    }
                                }

                            }
                            else
                            {
                                if (ModuleName != "EDI")
                                {
                                    if (this.ftpconfig.Sftp == "False")
                                    {
                                        ValMessage = (String.Format("Connection to 'ftp://{0}/' failed. Job Execution stopped.", objFTP.FtpSite));
                                        ErrorMessage = ValMessage;
                                    }
                                    else if (this.ftpconfig.Sftp == "True")
                                    {
                                        ValMessage = (String.Format("Connection to 'sftp://{0}/' failed. Job Execution stopped.", objFTP.FtpSite));
                                        ErrorMessage = ValMessage;
                                    }
                                }
                                else
                                {
                                    if (this.ftpconfig.Sftp == "False")
                                    {
                                        ValMessage = (String.Format("Connection to 'ftp://{0}/' failed.", objFTP.FtpSite));
                                        ErrorMessage = ValMessage;
                                    }
                                    if (this.ftpconfig.Sftp == "True")
                                    {
                                        ValMessage = (String.Format("Connection to 'sftp://{0}/' failed.", objFTP.FtpSite));
                                        ErrorMessage = ValMessage;
                                    }
                                }
                                ExitCode = JobStatus.VALIDATION_FAILED;
                                WriteLogFile(GetCompletePath() + "FTP/SFTP_Error_Log.txt", ValMessage);
                            }
                        }
                        break;
                    case FTPfunction.PUSH:
                        {
                            bool bDebug = false;
                            bool bSingleSuccess = false;
                            bool bWildCardSuccess = false;
                            int cntFiles = 0;
                            int iFileQty = 0;
                            int iPathQty = 0;
                            int currentFileCount = 0;
                            string exportLocalPath = $"{a_FilePath}\\";
                            Match exportMatch = null;
                            bool bExportArchive = true;
                            string exportPath = String.Empty;
                            string exportFilename = String.Empty;
                            string exportRenameTo = String.Empty;
                            string fileInQuestion = String.Empty;
                            string ftpPath = ftpconfig.Ftppath;
                            List<string> failedPaths = new List<string>();
                            string[] sDelim = { "," };
                            string[] exportMultiplePaths = exportLocalPath.Split(sDelim, StringSplitOptions.RemoveEmptyEntries);
                            iPathQty = exportMultiplePaths.Length;

                            if (bDebug)
                                Console.WriteLine();

                            if (iPathQty == 0)
                            {
                                break;
                            }

                            foreach (string emp in exportMultiplePaths)
                            {
                                exportPath = emp;

                                if (!Directory.Exists(exportPath))
                                {
                                    failedPaths.Add(exportPath);
                                    ftpfunction = FTPfunction.MISSING;
                                    InfoMessage = String.Format("exportPath does NOT exist at: {0}", exportPath);
                                }
                                else
                                {
                                    if (bDebug)
                                        Console.WriteLine(String.Format("Export path exists at: {0}", exportPath));
                                }
                            }
                            iFileQty = ftpconfig.PushFileList.Count;

                            if (iFileQty == 0)
                            {
                                InfoMessage = "Export file not found. Files not uploaded to FTP/SFTP ";
                                break;
                            }

                            int iFileNum = -1;
                            foreach (string f in ftpconfig.PushFileList)
                            {
                                string exportFile = System.IO.Path.GetFileName(f);
                                iFileNum = iPathQty > 1 ? iFileNum + 1 : 0;

                                exportFilename = exportFile.Trim();
                                exportMatch = Regex.Match(exportFilename, @"\*", RegexOptions.IgnoreCase);

                                if (iFileNum < iPathQty)
                                    exportLocalPath = exportMultiplePaths[iFileNum].Trim();

                                if (exportMatch.Success)
                                {
                                    string[] Files = Directory.GetFiles(exportLocalPath, exportFilename);

                                    if (Files == null)
                                    {
                                        bWildCardSuccess = false;
                                        InfoMessage = String.Format("No files exist in: {0}", exportLocalPath);
                                        continue;
                                    }

                                    cntFiles = Files.Length;

                                    if (cntFiles == 0)
                                    {
                                        bWildCardSuccess = false;
                                        InfoMessage = String.Format("No files like {0} were found in local folder: {1}", exportFilename, exportLocalPath);
                                        continue;
                                    }

                                    if (bDebug)
                                    {
                                        InfoMessage = String.Format("{0} local file(s) found using wildcard search: {1}", cntFiles, exportFilename);
                                    }


                                    int i = 0;
                                    foreach (string file in Files)
                                    {
                                        i++;
                                        string sFile = file;
                                        string logStatus = String.Empty;

                                        if (File.Exists(sFile))
                                        {
                                            //Rename local file to the filename indicated by exportRenameTo value
                                            if (!String.IsNullOrEmpty(exportRenameTo))
                                            {
                                                string sCopyExportRenameTo = exportRenameTo;
                                                sFile = exportRenameTo;
                                                exportRenameTo = sCopyExportRenameTo;
                                                sFile = String.Format(@"{0}{1}", exportLocalPath, sFile);
                                                fileInQuestion = sFile;
                                            }

                                            InfoMessage = String.Format("Uploading {0} of {1}: {2} into /{3}/ ... ", i, cntFiles, sFile, ftpPath);

                                            if (this.ftpconfig.Sftp == "False")
                                            {
                                                bWildCardSuccess = objFTP.ExecuteFtpFunction(ftpfunction, this,sFile, exportLocalPath);
                                            }
                                            else if (this.ftpconfig.Sftp == "True")
                                            {
                                                bWildCardSuccess = objFTP.ExecuteSFtpFunction(ftpfunction, sFile, exportLocalPath);
                                            }


                                            if (bWildCardSuccess)
                                            {
                                                currentFileCount++;

                                                this.InfoMessage = "After upload, rename file back to the original filename.";
                                                if (!String.IsNullOrEmpty(exportRenameTo))
                                                {
                                                    string sOrigExportRenameTo = exportRenameTo;
                                                    exportRenameTo = Path.GetFileName(file);
                                                    int iFtpFunction = (int)FTPfunction.RENAME;
                                                    ArchiveFile(ref iFtpFunction, sOrigExportRenameTo);
                                                    sFile = exportRenameTo;
                                                    sFile = String.Format(@"{0}{1}", exportLocalPath, sFile);
                                                    fileInQuestion = sFile;
                                                    exportRenameTo = sOrigExportRenameTo;
                                                }
                                            }

                                            logStatus = (bWildCardSuccess) ? "SUCCESS!          " : "FAILED!          ";
                                        }
                                        else
                                        {
                                            bWildCardSuccess = false;
                                            InfoMessage = String.Format("{0} doesn't exist in the local folder: {1}", Path.GetFileName(fileInQuestion), exportLocalPath);
                                        }
                                    }
                                }
                                else
                                {
                                    string logStatus = String.Empty;
                                    string filename = String.Format(@"{0}{1}", exportLocalPath, exportFilename);
                                    fileInQuestion = filename;
                                    if (File.Exists(filename))
                                    {
                                        if (!String.IsNullOrEmpty(exportRenameTo))
                                        {
                                            string sCopyExportRenameTo = exportRenameTo;
                                            int iFtpFunction = (int)FTPfunction.RENAME;
                                            ArchiveFile(ref iFtpFunction, exportFilename);
                                            exportFilename = exportRenameTo;
                                            exportRenameTo = sCopyExportRenameTo;
                                            filename = String.Format(@"{0}{1}", exportLocalPath, exportFilename);
                                            fileInQuestion = filename;
                                        }

                                        InfoMessage = String.Format("Uploading {0} into /{1}/ ... ", exportFilename, ftpPath);
                                        if (this.ftpconfig.Sftp == "False")
                                        {
                                            bSingleSuccess = objFTP.ExecuteFtpFunction(ftpfunction, this ,filename, exportLocalPath);
                                        }
                                        else if (this.ftpconfig.Sftp == "True")
                                        {
                                            bSingleSuccess = objFTP.ExecuteSFtpFunction(ftpfunction, filename, exportLocalPath);
                                        }

                                        if (bSingleSuccess)
                                        {
                                            currentFileCount++;
                                        }

                                        logStatus = (bSingleSuccess) ? "SUCCESS!" : "FAILED!";

                                    }
                                    else
                                    {
                                        bSingleSuccess = false;
                                        InfoMessage = String.Format("{0} doesn't exist in the local folder: {1}", Path.GetFileName(fileInQuestion), exportLocalPath);
                                    }
                                }

                                if ((bSingleSuccess) || (bWildCardSuccess))
                                {
                                    Console.WriteLine();

                                    if (bExportArchive)
                                    {
                                        int iFtpFunction = (int)FTPfunction.PUSH;

                                        if (exportMatch.Success)
                                        {
                                            DirectoryInfo diFolder = new DirectoryInfo(exportLocalPath);
                                            FileInfo[] fiFiles = diFolder.GetFiles(exportFilename);                     //Archive multiple files
                                            foreach (FileInfo fi in fiFiles)
                                            {
                                                ArchiveFile(ref iFtpFunction, fi.Name);
                                            }
                                        }
                                        else
                                        {
                                            ArchiveFile(ref iFtpFunction, exportFilename);       //Archive single file
                                        }
                                    }
                                }
                            }


                            break;
                        }
                    case FTPfunction.PULL:
                        {
                            bool bSuccess = true;
                            int impQty = 0;
                            int cntFiles = 0;
                            int currentFileCount = 0;
                            Match importMatch = null;
                            string importFilename = string.Empty;
                            string importLocalPath = $"{(!isAttachment ? a_FilePath : DocumentPoolPath)}\\";
                            bool bDebug = false;

                            string imPath = String.Empty;
                            List<string> impFailedPaths = new List<string>();
                            string[] sDelimiter = { "," };
                            string[] importMultiplePaths = importLocalPath.Split(sDelimiter, StringSplitOptions.RemoveEmptyEntries);
                            impQty = importMultiplePaths.Length;

                            //true if no paths exist at all for the import paths value
                            if (impQty == 0)
                            {
                                InfoMessage = "The value of the 'FilePath' configuration is not valid.";
                                break;
                            }

                            //verify if all local paths exist
                            foreach (string imp in importMultiplePaths)
                            {
                                imPath = imp;

                                if (!Directory.Exists(imPath))
                                {
                                    impFailedPaths.Add(imPath);
                                    bSuccess = false;
                                    ftpfunction = FTPfunction.MISSING;
                                    InfoMessage = String.Format("Import path does NOT exist at: {0}", imPath);

                                }
                                else
                                {
                                    if (bDebug)
                                        Console.WriteLine(String.Format("Import path exists at: {0}", imPath));
                                }
                            }
                            importLocalPath = importMultiplePaths[0];                                   //for now, only accept the first path given

                            string[] sep = { "," };

                            string[] importMultipleFiles = SImportFileNameConcatCSV.Split(sep, StringSplitOptions.RemoveEmptyEntries);

                            if (importMultipleFiles.Length == 0)
                            {
                                InfoMessage = "The value of the 'importFilename' is not valid.";
                                break;
                            }

                            foreach (string importFile in importMultipleFiles)
                            {
                                importFilename = importFile.Trim();
                                importMatch = Regex.Match(importFilename, @"\*", RegexOptions.IgnoreCase);
                                ftpconfig.ImportRenameTo = importFilename + "." + Optionset;
                                Console.WriteLine();

                                if (importMatch.Success)
                                {
                                    //archive existing files prior to downloading new files from FTP
                                    if (ftpconfig.BImportArchive && !isAttachment)  //ddhupar automation archive change
                                    {
                                        int iFtpFunction = (int)ftpfunction;

                                        DirectoryInfo diFolder = new DirectoryInfo(importLocalPath);
                                        FileInfo[] fiFiles = diFolder.GetFiles(importFilename);

                                        foreach (FileInfo fi in fiFiles)
                                        {
                                            ArchiveFile(ref iFtpFunction, fi.Name);
                                        }
                                    }

                                    //archive custom file as indicated by importRenameTo value
                                    if (!string.IsNullOrEmpty(ftpconfig.ImportRenameTo) && !isAttachment) //ddhupar automation rename change
                                    {
                                        int iFtpFunction = (int)ftpfunction;

                                        DirectoryInfo diFolder = new DirectoryInfo(importLocalPath);
                                        FileInfo[] fiFiles = diFolder.GetFiles(ftpconfig.ImportRenameTo);

                                        foreach (FileInfo fi in fiFiles)
                                        {
                                            ArchiveFile(ref iFtpFunction, fi.Name);
                                        }

                                    }
                                    string[] Files = null;
                                    if (ftpconfig.Sftp == "False")
                                    {
                                        Files = objFTP.ExecuteFtpFunction(FTPfunction.FILELIST, bWildCard: true, importFilename);
                                    }
                                    else if (ftpconfig.Sftp == "True")
                                    {
                                        Files = objFTP.ExecuteSFtpFunctionGet(FTPfunction.FILELIST, importFilename, bWildCard: true);
                                    }

                                    if (Files == null)
                                    {
                                        bSuccess = false;
                                        continue;
                                    }

                                    cntFiles = Files.Length;

                                    if (cntFiles == 0)
                                    {
                                        bSuccess = false;
                                        ftpfunction = FTPfunction.FILELIST;
                                        InfoMessage = String.Format("{0} was not found within the FTP/SFTP folder: {1}/", importFilename, ftpconfig.Ftppath);
                                        continue;
                                    }

                                    int i = 0;
                                    foreach (string file in Files)
                                    {
                                        string logStatus = String.Empty;
                                        i++;
                                        InfoMessage = String.Format("Downloading {0} of {1}: /{2}/{3} into {4} ... ",
                                            i, cntFiles, ftpconfig.Ftppath, file, importLocalPath);
                                        if (ftpconfig.Sftp == "False")
                                        {
                                            bSuccess = objFTP.ExecuteFtpFunction(ftpfunction, this,file, importLocalPath);
                                        }
                                        else if (ftpconfig.Sftp == "True")
                                        {
                                            bSuccess = objFTP.ExecuteSFtpFunction(ftpfunction, file, importLocalPath);
                                        }

                                        if (bSuccess)
                                            currentFileCount++;

                                        logStatus = bSuccess ? "SUCCESS!" : "FAILED!";
                                        InfoMessage = String.Format("Downloading {0} of {1}: /{2}/{3} into {4} ...Completed successfully ", i, cntFiles, ftpconfig.Ftppath, file, importLocalPath);
                                        if (bSuccess && !String.IsNullOrEmpty(ftpconfig.ImportRenameTo) && !isAttachment)
                                        {
                                            int iFtpFunction = (int)FTPfunction.RENAME;
                                            ArchiveFile(ref iFtpFunction, file);
                                        }
                                    }
                                }
                                else
                                {
                                    if (ftpconfig.BImportArchive)
                                    {
                                        int iFtpFunction = (int)ftpfunction;
                                        ArchiveFile(ref iFtpFunction, importFilename);
                                    }

                                    //archive custom file as indicated by importRenameTo value
                                    if (!String.IsNullOrEmpty(ftpconfig.ImportRenameTo))
                                    {
                                        int iFtpFunction = (int)ftpfunction;
                                        ArchiveFile(ref iFtpFunction, ftpconfig.ImportRenameTo);
                                    }

                                    string logStatus = String.Empty;
                                    InfoMessage = String.Format("Downloading /{0}/{1} into {2} ... ", ftpconfig.Ftppath, importFilename, importLocalPath);

                                    if (ftpconfig.Sftp == "False")
                                    {
                                        bSuccess = objFTP.ExecuteFtpFunction(ftpfunction, this, importFilename, importLocalPath);
                                    }
                                    else if (ftpconfig.Sftp == "True")
                                    {
                                        bSuccess = objFTP.ExecuteSFtpFunction(ftpfunction, importFilename, importLocalPath);
                                    }
                                    if (bSuccess)
                                    {
                                        currentFileCount++;
                                    }

                                    logStatus = (bSuccess) ? "SUCCESS!" : "FAILED!";

                                    if (bSuccess)
                                    {
                                        InfoMessage = String.Format("Downloading /{0}/{1} into {2} ...Completed successfully. ", ftpconfig.Ftppath, importFilename, importLocalPath);
                                        if (!String.IsNullOrEmpty(ftpconfig.ImportRenameTo))
                                        {
                                            int iFtpFunction = (int)FTPfunction.RENAME;
                                            ArchiveFile(ref iFtpFunction, importFilename);
                                        }
                                    }
                                    else
                                    {
                                        InfoMessage = String.Format("Downloading /{0}/{1} into {2} ...Failed. Verify files exists on FTP/SFTP and is accesible ", ftpconfig.Ftppath, importFilename, importLocalPath);
                                    }
                                }
                            }

                            if (bSuccess)
                            {
                                this.InfoMessage = $"The '{clientProcess}' process downloaded {currentFileCount} files from the FTP/SFTP server.";
                            }

                            break;
                        }
                }
            }
            else
            {
                InfoMessage = "FTP/SFTP configuration does not exist.Skipping FTP/SFTP Upload/Download functionality."; //asharma590
            }
        }

        /// <summary>
        ///  Function to archive files
        /// </summary>
        /// Function to Archive File while FTP Download/Upload
        /// <param name="iFtpFunction"></param>
        /// <param name="FileToArchiveWithoutPath"></param>
        /// <returns></returns>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        internal bool ArchiveFile(ref int iFtpFunction, string FileToArchiveWithoutPath)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            FTPfunction ftpFunction = (FTPfunction)iFtpFunction;
            FTPfunction ftpMainFunction = (FTPfunction)iMainFtpFunction;
            DateTime dtTime = DateTime.Now;
            string dtStamp = dtTime.ToString("yyyyMMddHHmmss");
            string importArchivePath = $"{a_FilePath}\\ArchivedImportFiles\\";
            string exportArchivePath = $"{a_FilePath}\\ArchivedExportFiles\\";
            string exportLocalPath = $"{a_FilePath}\\";
            string importLocalPath = $"{a_FilePath}\\";
            string importRenameTo = ftpconfig.ImportRenameTo;
            string exportRenameTo = String.Empty;

            string fileInQuestion= string.Empty;
            string FileToArchiveTarget;
            string FileToArchiveWithPath;
            switch (ftpFunction)
            {
                case FTPfunction.PULL:
                    {
                        FileToArchiveTarget = String.Format(@"{0}{1}_Archived_{2}", importArchivePath, dtStamp, FileToArchiveWithoutPath);
                        
                        if (!CreateDirectory(ref iFtpFunction, importArchivePath, ref fileInQuestion))
                        {
                            return false;
                        }

                        FileToArchiveWithPath = String.Format(@"{0}{1}", importLocalPath, FileToArchiveWithoutPath);

                        if (File.Exists(FileToArchiveWithPath))
                        {
                            try
                            {
                                File.Move(FileToArchiveWithPath, FileToArchiveTarget);
                                File.Delete(FileToArchiveWithPath);
                                InfoMessage = String.Format("The file: {0} archived as {1}.", FileToArchiveWithPath, FileToArchiveTarget);
                            }
                            catch (IOException ioex)
                            {
                                iFtpFunction = (int)FTPfunction.RENAME;
                                fileInQuestion = String.Format("FileToArchiveWithPath: {0} FileToArchiveTarget: {1}",
                                    FileToArchiveWithPath, FileToArchiveTarget);

                                InfoMessage = String.Format("IOException: {0}", ioex.Message);
                                ErrorMessage = ioex.Message + " at line " + DIBase.GetLineNumber(ioex);//akumar523
                                return false;
                            }
                        }

                        break;
                    }
                case FTPfunction.PUSH:
                    {
                        #region PUSH
                        //After sending we should archive the file
                        FileToArchiveTarget = String.Format(@"{0}{1}_Archived_{2}", exportArchivePath, dtStamp, FileToArchiveWithoutPath);

                        if (!Directory.Exists(exportArchivePath))
                        {
                            InfoMessage = String.Format("Creating new Archive folder at: {0}", exportArchivePath);
                            try
                            {
                                Directory.CreateDirectory(exportArchivePath);
                            }
                            catch (IOException ioex)
                            {
                                iFtpFunction = (int)FTPfunction.MAKEDIR;
                                fileInQuestion = String.Format("exportArchivePath: {0}", exportArchivePath);
                                InfoMessage = String.Format("IOException: {0}", ioex.Message);
                                return false;
                            }
                            catch (Exception ex)
                            {
                                iFtpFunction = (int)FTPfunction.MAKEDIR;
                                fileInQuestion = String.Format("exportArchivePath: {0}", exportArchivePath);
                                InfoMessage = String.Format("Exception: {0}", ex.Message);
                                return false;
                            }
                        }

                        FileToArchiveWithPath = String.Format(@"{0}{1}", exportLocalPath, FileToArchiveWithoutPath);

                        if (File.Exists(FileToArchiveWithPath))
                        {
                            try
                            {
                                File.Move(FileToArchiveWithPath, FileToArchiveTarget);
                                InfoMessage = String.Format("The file: {0} archived as {1}.", FileToArchiveWithPath, FileToArchiveTarget);
                            }
                            catch (IOException ioex)
                            {
                                iFtpFunction = (int)FTPfunction.RENAME;
                                fileInQuestion = String.Format("FileToArchiveWithPath: {0} FileToArchiveTarget: {1}", FileToArchiveWithPath, FileToArchiveTarget);
                                InfoMessage = String.Format("IOException: {0}", ioex.Message);
                                return false;
                            }

                            InfoMessage = String.Format("{0} was moved to the archive folder.", FileToArchiveWithoutPath);
                        }
                        else
                        {
                            InfoMessage = String.Format("The file: {0} to be archived doesn't exist.", FileToArchiveWithPath);
                        }

                        break;
                        #endregion
                    }
                case FTPfunction.DELETE:
                    {
                        #region DELETE
                        //After sending we should delete the file
                        FileToArchiveWithPath = String.Format(@"{0}{1}", exportLocalPath, FileToArchiveWithoutPath);

                        if (File.Exists(FileToArchiveWithPath))
                        {
                            try
                            {
                                File.Delete(FileToArchiveWithPath);
                            }
                            catch (IOException ioex)
                            {
                                iFtpFunction = (int)FTPfunction.DELETE;
                                fileInQuestion = String.Format("Failed to delete FileToArchiveWithPath: {0}", FileToArchiveWithPath);
                                InfoMessage = String.Format("IOException: {0}", ioex.Message);
                                return false;
                            }

                            InfoMessage = $"The file: {FileToArchiveWithPath} was deleted.";
                        }
                        else
                        {
                            InfoMessage = $"The file: {FileToArchiveWithPath} to be deleted doesn't exist.";
                        }

                        break;
                        #endregion
                    }
                case FTPfunction.RENAME:
                    {
                        string FileFromRenameWithPath;
                        string FileToRenameWithPath;
                        if (ftpMainFunction == FTPfunction.PULL)
                        {
                            #region RENAME (IMPORT)
                            FileToArchiveTarget = $"{importArchivePath}{FileToArchiveWithoutPath}";
                            FileFromRenameWithPath = $"{importLocalPath}{FileToArchiveWithoutPath}";

                            if ((File.Exists(FileFromRenameWithPath)) && (!String.IsNullOrEmpty(importRenameTo)))
                            {
                                FileToRenameWithPath = $"{importLocalPath}{importRenameTo}";

                                try
                                {
                                    if (File.Exists(FileToArchiveTarget))
                                    {
                                        FileToArchiveTarget = String.Format(@"{0}{1}_Archived_{2}", importArchivePath, dtStamp, FileToArchiveWithoutPath);
                                    }

                                    File.Move(FileFromRenameWithPath, FileToRenameWithPath);
                                }
                                catch (IOException ioex)
                                {
                                    iFtpFunction = (int)FTPfunction.RENAME;
                                    fileInQuestion = $"Failed to rename FileFromRenameWithPath: {FileFromRenameWithPath}";
                                    InfoMessage = $"IOException: {ioex.Message}";
                                    ErrorMessage = "Failed to rename FileFromRenameWithPath" + " at line " + DIBase.GetLineNumber(ioex);
                                    return false;
                                }

                                InfoMessage = $"{FileToArchiveWithoutPath} was renamed to {importRenameTo}";
                            }
                            #endregion
                        }
                        else
                        {
                            #region RENAME (EXPORT)
                            DateTime nowDateTime = DateTime.Now;
                            string sConvertedExportRenameTo = String.Empty;

                            if (!String.IsNullOrEmpty(exportRenameTo))
                            {
                                sConvertedExportRenameTo = Regex.Replace(exportRenameTo, @"([Dd]{2})",
                                    nowDateTime.Day.ToString().PadLeft(2, '0'));
                                sConvertedExportRenameTo = Regex.Replace(sConvertedExportRenameTo, @"([Mm]{2})",
                                    nowDateTime.Month.ToString().PadLeft(2, '0'));
                                sConvertedExportRenameTo = Regex.Replace(sConvertedExportRenameTo, @"([Yy]{4})",
                                    nowDateTime.Year.ToString());
                            }

                            FileFromRenameWithPath = String.Format(@"{0}{1}", exportLocalPath, FileToArchiveWithoutPath);
                            FileToRenameWithPath = String.Format(@"{0}{1}", exportLocalPath, sConvertedExportRenameTo);

                            if (File.Exists(FileFromRenameWithPath))
                            {
                                try
                                {
                                    File.Move(FileFromRenameWithPath, FileToRenameWithPath);
                                }
                                catch (IOException ioex)
                                {
                                    iFtpFunction = (int)FTPfunction.RENAME;
                                    fileInQuestion = $"Failed to rename FileFromRenameWithPath: {FileFromRenameWithPath}";
                                    InfoMessage = $"IOException: {ioex.Message}";
                                    ErrorMessage = $"Failed to rename FileFromRenameWithPath at line {DIBase.GetLineNumber(ioex)}";
                                    exportRenameTo = FileToArchiveWithoutPath;
                                    return false;
                                }

                                InfoMessage = String.Format("{0} was renamed to {1}", FileToArchiveWithoutPath, sConvertedExportRenameTo);
                                exportRenameTo = sConvertedExportRenameTo;
                            }
                            else
                            {
                                exportRenameTo = FileToArchiveWithoutPath;
                                InfoMessage = String.Format("The file: {0} to be renamed doesn't exist.", FileFromRenameWithPath);
                            }
                            #endregion
                        }
                        break;
                    }
                default:
                    break;
            }

            return true;
        }

        private bool CreateDirectory(ref int iFtpFunction, string importArchivePath, ref string fileInQuestion)
        {
            if (!Directory.Exists(importArchivePath))
            {
                InfoMessage = String.Format("Creating new Archive folder at: {0}", importArchivePath);

                try
                {
                    Directory.CreateDirectory(importArchivePath);
                }
                catch (IOException ioex)
                {
                    iFtpFunction = (int)FTPfunction.MAKEDIR;
                    fileInQuestion = String.Format("importArchivePath: {0}", importArchivePath);
                    InfoMessage = String.Format("IOException: {0}", ioex.Message);
                    this.ErrorMessage = ioex.Message + " at line " + DIBase.GetLineNumber(ioex);//akumar523
                    return false;
                }
                catch (Exception ex)
                {
                    iFtpFunction = (int)FTPfunction.MAKEDIR;
                    InfoMessage = String.Format("Exception: {0}", ex.Message);
                    this.ErrorMessage = ex.Message + " at line " + DIBase.GetLineNumber(ex);//akumar523
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Function to convert Delimited file to Excel Document
        /// </summary>
        /// <param name="SourceFileNameWithPath"> Source Delimited File with path</param>
        /// <param name="TargetExcelFileWithPath">target xlsx file with Path</param>
        /// <param name="HeaderCSV">Excel Sheet column Header</param>
        /// <param name="delimiter">Delimiter</param>
        /// <param name="IgonoreDelimeterAtIndex">Delimiter occurance to ignore</param>
        public static void ConvertToExcelFromDelimitedFile(string SourceFileNameWithPath, string TargetExcelFileWithPath, string HeaderCSV, string delimiter, int IgonoreDelimeterAtIndex = 0, int imergeifNodeCount = 0)
        {
            bool printHeader = true;
            SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(TargetExcelFileWithPath, SpreadsheetDocumentType.Workbook);
            WorkbookPart workbookpart = spreadsheetDocument.AddWorkbookPart();
            workbookpart.Workbook = new Workbook();
            WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
            var sheetData = new DocumentFormat.OpenXml.Spreadsheet.SheetData();
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
            worksheetPart.Worksheet = new Worksheet(sheetData);
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"

            Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.
                AppendChild<Sheets>(new Sheets());

            Sheet sheet = new Sheet()
            {
                Id = spreadsheetDocument.WorkbookPart.
                    GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Sheet1"
            };
#pragma warning disable S3220 // Method calls should not resolve ambiguously to overloads with "params"
            sheets.Append(sheet);
#pragma warning restore S3220 // Method calls should not resolve ambiguously to overloads with "params"

            using (var reader = new StreamReader(SourceFileNameWithPath))
            {
                while (!reader.EndOfStream)
                {

                    if (printHeader)
                    {
                        var headervalues = HeaderCSV.Split(',');
                        DocumentFormat.OpenXml.Spreadsheet.Row HeaderRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                        foreach (var headval in headervalues)
                        {
                            string val = headval.ToString();
                            Cell cell = new Cell();
                            cell.DataType = CellValues.String;
                            cell.CellValue = new CellValue(val);
                            HeaderRow.AppendChild(cell);
                        }
                        sheetData.AppendChild(HeaderRow);
                        printHeader = false;

                    }

                    var line = reader.ReadLine();
                    char cdelimiterinternal = '~';
                    line = line.Replace('~', ' ').Replace(delimiter, "~");
                    var values = line.Split(cdelimiterinternal);
                    DocumentFormat.OpenXml.Spreadsheet.Row newRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                    foreach (var it in values)
                    {
                        if (it.ToString() != ",")
                        {
                            string val = it.ToString().TrimStart('\"').TrimStart('\'').TrimEnd('\"').TrimEnd('\'');
                            Cell cell = new Cell();
                            cell.DataType = CellValues.String;
                            cell.CellValue = new CellValue(val);
                            newRow.AppendChild(cell);
                        }
                    }
                    sheetData.AppendChild(newRow);
                    worksheetPart.Worksheet.Save();
                }
            }
            spreadsheetDocument.Close();
        }

        public void GenerateLogs()
        {
            GenerateLogs(true, true, true);
        }

        /// <summary>
        /// Generated selected log files.
        /// </summary>
        /// <param name="bTrace">Generate the Trace log?</param>
        /// <param name="bMonitor">Generate the Monitor log?</param>
        /// <param name="bError">Generate the Error log?</param>
        public void GenerateLogs(bool bTrace, bool bMonitor, bool bError)
        {
            try
            {
                List<string> originalFiles = new List<string>();
                List<string> ftpuploadfilelist = new List<string>();
                if (Doc_path_type == 2 || (!string.IsNullOrEmpty(this.S3BucketOnCloud) && this.S3BucketOnCloud != "%s3bucketname%"))
                {
                    string error_log = m_job.QueryJobError();
                    if (!string.IsNullOrEmpty(error_log))
                    {
                        StreamWriter ErrorLog = File.CreateText(GetCompletePath() + ModuleName + "_Process_Error.log");
                        ErrorLog.Write(error_log);
                        ErrorLog.Close();
                    }
                    PushLogsOnS3();
                }
                else
                {
                    if (bError)
                    {
                        WriteErrorLogs();
                    }

                    AddFiles(originalFiles);

                    GenerateTaxportFile();
                    CopyFiles(originalFiles, ftpuploadfilelist);
                    PushOnFTP(ftpuploadfilelist);
                    WriteLogs();
                }
            }
            catch (System.Exception e)
            {
                ErrorMessage = e.Message + " at line " + GetLineNumber(e) + ". Method Name: " + System.Reflection.MethodInfo.GetCurrentMethod().Name;
                ExitCode = JobStatus.JOB_FAILED;
            }
        }

        private void WriteErrorLogs()
        {
            string error_log = m_job.QueryJobError();
            if (!string.IsNullOrEmpty(error_log))
            {
                StreamWriter ErrorLog = File.CreateText(GetCompletePath() + ModuleName + "_" + (JobId.Length > 0 ? JobId : DateTime.Now.ToString("yyyyMMddHHmmss")) + "_Process_Error.log");
                ErrorLog.Write(error_log);
                ErrorLog.Close();
            }
        }

        private void AddFiles(List<string> originalFiles)
        {
            if (Directory.Exists(GetCompletePath()))
            {
                originalFiles.AddRange(System.IO.Directory.GetFiles(GetCompletePath(), "1099*", SearchOption.AllDirectories).Where((s => (s.ToLower().LastIndexOf("log") <= -1))));
            }
        }

        private void PushLogsOnS3()
        {
            using (IAmazonS3 client = new AmazonS3Client(this.Configuration.GetValue<string>("AWSAccessKey"), this.Configuration.GetValue<string>("AWSSecretKey"), RegionEndpoint.GetBySystemName(SRegion)))
            {
                S3Bucket objS3bk = new S3Bucket();
                objS3bk.BucketName = Doc_path_type == 2 ? a_FilePath : this.S3BucketOnCloud;
                ListBucketsResponse responsebucket = client.ListBucketsAsync().Result;
                if (responsebucket.Buckets.Contains(objS3bk))
                {
                    PutBucketRequest request = new PutBucketRequest();
                    request.BucketName = a_FilePath;
                    client.PutBucketAsync(request);
                }
                try
                {
                    ListObjectsRequest requests = new ListObjectsRequest();
                    requests.BucketName = objS3bk.BucketName;
                    ListObjectsResponse responses = null;
                    int countf = 0;
                    do
                    {
                        responses = client.ListObjectsAsync(requests).Result;
                        foreach (S3Object o in responses.S3Objects)
                        {
                            string FileName = o.Key.ToString();
                            countf = GetDaFiles(client, objS3bk, FileName);
                        }

                        GenerateTaxportFile();
                        requests = SetNextMarker(requests, responses);

                    } while (requests != null);

                    if (countf == 0)
                    {
                        ErrorMessage = "No output files found for this job on Amazon S3 under DA FILES folder in bucket:" + objS3bk.BucketName;
                    }

                    WriteLogs();

                    try
                    {
                        PutObject(client, objS3bk);
                    }
                    catch (AmazonS3Exception amazonS3Exception)
                    {
                        ErrorMessage = amazonS3Exception.Message + " at line " + GetLineNumber(amazonS3Exception);
                    }

                    try
                    {
                        ListObjectsRequest requestrem = new ListObjectsRequest();
                        requestrem.BucketName = objS3bk.BucketName;
                        ListObjectsResponse responsesrem = null;
                        do
                        {
                            responsesrem = client.ListObjectsAsync(requestrem).Result;
                            DeleteDaFilesFromS3(client, objS3bk, responsesrem);

                            requestrem = SetNextMarker(requestrem, responsesrem);
                        } while (requestrem != null);
                    }

                    catch (AmazonS3Exception amazonS3Exception)
                    {
                        ErrorMessage = amazonS3Exception.Message + " at line " + GetLineNumber(amazonS3Exception) + " i.e. BucketName: " + a_FilePath;  //adding strack trace 
                        ExitCode = JobStatus.JOB_FAILED;
                    }
                }
                catch (AmazonS3Exception amazonS3Exception)
                {
                    ErrorMessage = amazonS3Exception.Message + " at line " + GetLineNumber(amazonS3Exception);  //akumar523 adding strack trace
                }
            }
        }

        private void DeleteDaFilesFromS3(IAmazonS3 client, S3Bucket objS3bk, ListObjectsResponse responsesrem)
        {
            foreach (S3Object o in responsesrem.S3Objects)
            {
                string FileName = o.Key.ToString();
                DeleteDaFilesFromS3(client, objS3bk, FileName);
            }
        }

        private void DeleteDaFilesFromS3(IAmazonS3 client, S3Bucket objS3bk, string FileName)
        {
            if (FileName.Contains("DA FILES"))
            {
                int dchekc = FileName.LastIndexOf("/");
                string checkfile = FileName.Substring(0, dchekc);
                if (checkfile == "DA FILES")
                {
                    if (FileName.Contains("_"))
                    {
                        string filn = string.Empty;
                        int lio = FileName.LastIndexOf("_");
                        filn = FileName.Substring(lio);
                        if (filn.Contains("_" + JobId))
                        {
                            DeleteObjectRequest delreq1 = new DeleteObjectRequest();
                            delreq1.BucketName = objS3bk.BucketName;
                            delreq1.Key = FileName;
                            _ = client.DeleteObjectAsync(delreq1).Result;
                        }
                    }
                    if (FileName.Contains("." + Optionset))
                    {
                        DeleteObjectRequest delreq1 = new DeleteObjectRequest();
                        delreq1.BucketName = objS3bk.BucketName;
                        delreq1.Key = FileName;
                        _ = client.DeleteObjectAsync(delreq1).Result;
                    }
                }
            }
        }

        private int GetDaFiles(IAmazonS3 client, S3Bucket objS3bk, string FileName)
        {
            int countf = default;
            if (FileName.Contains("DA FILES"))
            {
                int dchekc = FileName.LastIndexOf("/");
                string checkfile = FileName.Substring(0, dchekc);
                if (checkfile == "DA FILES" && FileName.Contains("_"))
                {
                    string filn = string.Empty;
                    int lio = FileName.LastIndexOf("_");
                    filn = FileName.Substring(lio);
                    if (filn.Contains("_" + JobId))
                    {
                        countf++;
                        GetObjectRequest request1 = new GetObjectRequest();
                        request1.BucketName = objS3bk.BucketName;
                        request1.Key = FileName;
                        GetObjectResponse response1 = client.GetObjectAsync(request1).Result;
                        string[] Log = FileName.Split('/');
                        string fname = Log[^1];
                        int length = fname.LastIndexOf("_");
                        string nfname = fname.Substring(0, length);
                        string targetFilenames = GetCompletePath() + nfname;
                        response1.WriteResponseStreamToFileAsync(targetFilenames, false, default).Wait();
                    }
                }
            }

            return countf;
        }

        private static ListObjectsRequest SetNextMarker(ListObjectsRequest requests, ListObjectsResponse responses)
        {
            if (responses.IsTruncated)
            {
                requests.Marker = responses.NextMarker;
            }
            else
            {
                requests = null;
            }

            return requests;
        }

        private void PushOnFTP(List<string> ftpuploadfilelist)
        {
            if (IntEDIExtractStatesSeparateFiles == 0)
            {
                FTPCall("TEST");
                if (BFtpConnTest)
                {
                    ftpconfig.PushFileList = ftpuploadfilelist;
                    FTPCall("PUSH");
                }
            }
            else
            {
                foreach (string f in ftpuploadfilelist)
                {
                    string exportFile = System.IO.Path.GetFileName(f);
                    PushStateFilesOnFtp(exportFile);
                }
            }
        }

        private void PushStateFilesOnFtp(string exportFile)
        {
            if (IntEDIExtractStatesSeparateFiles == 1)
            {
                string sStateID = exportFile.Substring(exportFile.LastIndexOf('_') - 2, 2);
                FTPCall("TEST", sStateID);
                if (!Ftpconfigexist)
                {
                    FTPCall("TEST");
                    sStateID = string.Empty;
                }

                if (BFtpConnTest)
                {
                    ftpconfig.PushFileList = new List<string>() { exportFile };
                    FTPCall("PUSH", sStateID);
                }
            }
        }

        private void CopyFiles(List<string> originalFiles, List<string> ftpuploadfilelist)
        {
            foreach (string s in originalFiles)
            {
                DateTime dtTime = DateTime.Now;
                string newfilename = string.Empty;
                string dtStamp = dtTime.ToString("yyyyMMddHHmmss");
                newfilename = s;
                newfilename = s.LastIndexOf(".") > -1
                    ? s.Substring(0, s.LastIndexOf(".")) + "_" + dtStamp + "." + s.Substring(s.LastIndexOf(".") + 1)
                    : s + "_" + dtStamp;

                File.Move(s, newfilename);
                File.Delete(s);
                string cfileName = Path.GetFileName(newfilename);
                ftpuploadfilelist.Add(newfilename);
                string destFile = Path.Combine(a_FilePath, cfileName);
                File.Copy(newfilename, destFile, true);
            }
        }

        private void WriteLogs()
        {
            if (DocumentManagementEnabled)
            {
                WriteLogFile(GetCompletePath() + ModuleName + "_" + (JobId.Length > 0 ? JobId : DateTime.Now.ToString("yyyyMMddHHmmss")) + "_EXE_PROCESS.txt", InfoMessage);
                WriteLogFile(GetCompletePath() + ModuleName + "_" + (JobId.Length > 0 ? JobId : DateTime.Now.ToString("yyyyMMddHHmmss")) + "_EXE_ERROR.txt", ErrorMessage);
                WriteLogFile(GetCompletePath() + ModuleName + "_" + (JobId.Length > 0 ? JobId : DateTime.Now.ToString("yyyyMMddHHmmss")) + "_EXE_WARNING.txt", WarningMessage);
            }
            else if (string.Compare(ErrorMessage, null) != 0)
            {
                WriteLogFile(GetCompletePath() + ModuleName + "_" + (JobId.Length > 0 ? JobId : DateTime.Now.ToString("yyyyMMddHHmmss")) + "_EXE_ERROR.txt", ErrorMessage);
            }
        }

        private void PutObject(IAmazonS3 client, S3Bucket objS3bk)
        {
            string ckey = "DA FILES/" + ModuleName + "/" + "OP-" + Optionset + "_" + DateTime.Now.ToString("MM-dd-yy_HH:mm:ss") + "/";
            List<string> MyMusicFiles = Directory.GetFiles(GetCompletePath(), "*.*", SearchOption.AllDirectories).ToList();
            foreach (string s in MyMusicFiles)
            {
                string path = string.Empty;
                string taxportawspath = string.Empty;
                string cfileName = System.IO.Path.GetFileName(s);
                if (cfileName.ToLower().Contains(".xlsx"))
                {
                    path = GetCompletePath() + "TaxPortAPFiles" + "\\" + cfileName;
                    taxportawspath = ckey + "TaxPortAPFiles/";
                    byte[] FileContents = System.IO.File.ReadAllBytes(path);
                    PutObjectRequest request = new PutObjectRequest()
                    {
                        BucketName = objS3bk.BucketName,
                        Key = taxportawspath + cfileName
                    };
                    request.InputStream = new MemoryStream(FileContents);
                    _ = client.PutObjectAsync(request).Result;
                }
                else
                {
                    path = GetCompletePath() + "\\" + cfileName;
                    byte[] FileContents = System.IO.File.ReadAllBytes(path);
                    if (!cfileName.Contains(".zip"))
                    {
                        PutObjectRequest request = new PutObjectRequest()
                        {
                            BucketName = objS3bk.BucketName,
                            Key = ckey + cfileName
                        };
                        request.InputStream = new MemoryStream(FileContents);
                        _ = client.PutObjectAsync(request).Result;
                    }
                }
            }
        }
    }

    public class AttachDetails
    {
        public string Subject { get; set; }
        public string FolderId { get; set; }
        public string Title { get; set; }
        public bool Valid { get; set; }
        public string FileName { get; set; }
        public string ClassCode { get; set; }
        public string AttachTable { get; set; }
        public string TypeCode { get; set; }
        public int RecordId { get; set; }
        public string ClaimNumber { get; set; }
        public string CategoryCode { get; set; }

        public AttachDetails()
        {
            Valid = false;
            FileName = string.Empty;
            Title = string.Empty;
            FolderId = string.Empty;
            Subject = string.Empty;
            AttachTable = string.Empty;
            CategoryCode = string.Empty;
            ClassCode = string.Empty;
            TypeCode = string.Empty;
            RecordId = 0;
            ClaimNumber = string.Empty;
        }

        public static byte[] StreamToByte(Stream input)
        {
            BinaryReader br = new BinaryReader(input);
            return br.ReadBytes((int)input.Length);
        }
    }
}