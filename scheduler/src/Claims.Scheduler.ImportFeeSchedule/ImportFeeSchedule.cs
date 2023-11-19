namespace Claims.Scheduler.ImportFeeSchedule
{
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading;

    public class ImportFeeSchedule
    {
        private int clientId = 0;
        private string tempUploadId= string.Empty;
        private string feeScheduleName = string.Empty;
        private int feeScheduleType = 0;
        private int provider = 0;
        private int feeSchtableId = 0;
        private string gpci = string.Empty;
        private string cptRvu = string.Empty;
        private string mods = string.Empty;
        private string uploadStatus = string.Empty;
        private bool isValidToken = false;
        private string filePath = string.Empty;
        private string mdbToXlsxUrl = string.Empty;
        private int currentJobId = 0;

        private readonly ILogger logger;
        private UserLogin userlogin;
        private readonly ConnectionStrings connectionStrings;

        public ImportFeeSchedule(Dictionary<string, string> parms, IConfiguration configuration, ConnectionStrings connectionStrings, ILogger logger)
        {
            this.logger = logger;
            this.userlogin = new UserLogin(this.clientId, configuration, connectionStrings);
            InputData(parms, configuration, connectionStrings);
            this.connectionStrings = connectionStrings;
        }

        private void InputData(Dictionary<string, string> args, IConfiguration configuration, ConnectionStrings connectionStrings)
        {
            if (args != null && args.Count > 0)
            {
                this.clientId = Common.Conversion.ConvertStrToInteger(args["clientid"]);
                this.userlogin = new UserLogin(args["loginname"], args["datasource"], this.clientId, configuration, connectionStrings);
                this.tempUploadId = (args["uploadid"]);
                this.feeScheduleName = args["feeschedulename"];
                this.feeScheduleType = Common.Conversion.ConvertStrToInteger(args["feescheduletype"]);
                this.provider = Common.Conversion.ConvertStrToInteger(args["provider"]);
                this.gpci = args["gpci"];
                this.cptRvu = args["cptrvu"];
                this.mods = args["mods"];
                this.uploadStatus = args["uploadstatus"];
                this.isValidToken = Common.Conversion.ConvertStrToBool(args["isvalidtoken"]);
                this.filePath = args["targetdir"];
                this.mdbToXlsxUrl = args["mdbtoxlsxurl"];
                this.feeSchtableId = Common.Conversion.ConvertStrToInteger(args["feeschtableid"]);
                

            }
        }

        public string Execute()
        {
            logger.LogInformation("Claims.Scheduler.ImportFeeSchedule.ProcessStart");
            ImportFeeScheduleModel importFeeScheduleModel = new()
            {
                FeeScheduleName = this.feeScheduleName,
                FeeScheduleType = this.feeScheduleType,
                Provider = this.provider,
                Gpci = this.gpci,
                CptRvu = this.cptRvu,
                Mods = this.mods,
                UploadStatus = this.uploadStatus,
                TargetDir= this.filePath,
                FeeScheduleTableId =this.feeSchtableId,

            };

            string sSQL = "SELECT NEXT_ID FROM TM_IDS WHERE TABLE_NAME = 'TM_JOBS'";
            int tmNextJobId = Common.Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.connectionStrings.TaskManagerDataSource, sSQL), this.clientId);

            this.currentJobId = tmNextJobId - 1;

            UpdateUploadStatus(this.feeSchtableId ,2, this.currentJobId);


            RMConfigurator objRMConfig = new (this.userlogin.Configuration);

            string m_strBRSSourcePath = Path.Combine(Path.Combine(objRMConfig.BasePath, "userdata"), "BRSSourceFolder");
            string brsClaimScheduleFolder = Path.Combine(Path.Combine(objRMConfig.BasePath, "userdata"), "BRSClaimScheduleFolder");

            if (this.isValidToken && !string.IsNullOrEmpty(mdbToXlsxUrl))
            {
                foreach (var fileReturned in Directory.GetFiles(m_strBRSSourcePath).Where(fileReturned => File.Exists(fileReturned)))
                {
                    File.Delete(fileReturned);
                }

                ImportFileModel importFileModel = new ()
                {
                    FeeScheduleName = this.feeScheduleName,
                    Path = this.filePath,
                };
                ConvertMdbToExcelAsync(importFileModel, this.userlogin, importFeeScheduleModel, m_strBRSSourcePath, brsClaimScheduleFolder);
            }
            else
            {
                GetZipFileFromDatabase(this.tempUploadId, importFeeScheduleModel, brsClaimScheduleFolder);
            }
           
            logger.LogInformation("Claims.Scheduler.ImportFeeSchedule.ProcessEnd");

            UpdateUploadStatus(this.feeSchtableId, 3, this.currentJobId);

            return "Success";
        }

        private void GetZipFileFromDatabase(string tempUploadId, ImportFeeScheduleModel importFeeScheduleModel, string brsClaimScheduleFolder)
        {
            try
            {
                TempFileUploadConfig tempFileConfig = new ()
                {
                    ConnectionString = this.userlogin.objRiskmasterDatabase.ConnectionString,
                    ClientId = this.clientId
                };

                FileDetail fileDetail = GetFileByUploadId(tempUploadId, tempFileConfig);
                using DbReader objDbReader = DbFactory.GetDbReader(this.userlogin.objRiskmasterDatabase.ConnectionString, "SELECT ROW_ID, FILE_CONTENT, FILENAME FROM TEMP_DOCUMENT_STORAGE WHERE UPLOAD_ID= '" + tempUploadId + "'");

                if (objDbReader != null && fileDetail.FileContent != null)
                {
                    while (objDbReader.Read())
                    {
                        string dbFileName = objDbReader.GetString("FILENAME");

                        string fileName = $"{dbFileName.Split("$^$").FirstOrDefault()}{Path.GetExtension(dbFileName)}";
                        string folderName = $"{fileName.Split(".").FirstOrDefault()}_{tempUploadId}";

                        bool isXlsx = CheckXlsxFile(fileName);

                        if (!Directory.Exists(brsClaimScheduleFolder))
                            Directory.CreateDirectory(brsClaimScheduleFolder);

                        if (Directory.Exists(brsClaimScheduleFolder))
                        {
                            string subDir = Path.Combine(brsClaimScheduleFolder, folderName);

                            if (!Directory.Exists(subDir))
                            {
                                CreateDirectoryAndExtactFile(subDir, fileName, isXlsx, fileDetail);
                                BrsImportSchedule brsImportSchedule = new (this.userlogin, folderName, this.logger);
                                brsImportSchedule.ImportSchedule(importFeeScheduleModel);
                                DeleteTempTableData(tempUploadId);
                                logger.LogInformation("Temp Data Deleted Successfully");
                                DeleteDirectory(subDir);
                                logger.LogInformation("Directory Deleted Successfully");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateUploadStatus(this.feeSchtableId, 4, this.currentJobId);
                logger.LogError("Exception Details {Message}", ex.Message);
                throw;
            }
        }

        private void ExtractFiles(ZipArchive archive, string subDir)
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.Name != null)
                {
                    entry.ExtractToFile(Path.Combine(subDir, entry.Name));
                    logger.LogInformation("file", entry.Name);
                }
            }
        }

        private void DeleteTempTableData(string tempUploadId)
        {
            string sSQL = "DELETE FROM TEMP_DOCUMENT_STORAGE WHERE UPLOAD_ID= '" + tempUploadId + "'";
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, sSQL);

            sSQL = "DELETE FROM TEMP_CHUNK_STORAGE WHERE UPLOAD_ID= '" + tempUploadId + "'";
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, sSQL);
        }

        private void ConvertMdbToExcelAsync(ImportFileModel importFileModel, UserLogin objUserLogin, ImportFeeScheduleModel importFeeScheduleModel, string m_strBRSSourcePath, string brsClaimScheduleFolder)
        {
            ITempFileInterface objFile;
            HttpClient client = new ();
            using HttpRequestMessage request = new ();
            request.Method = HttpMethod.Post;
            request.RequestUri = new Uri(this.mdbToXlsxUrl);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(importFileModel);
            request.Content = new StringContent(requestContent, Encoding.UTF8, "application/json");
            client.Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite);
            HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult();

            if (response.IsSuccessStatusCode && response.Content != null)
            {
                //creating Zip file of converted xlsx file
                string zipFilePath = Path.Combine(m_strBRSSourcePath, importFileModel.FeeScheduleName + ".zip");
                using (ZipArchive zip = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    zip.CreateEntryFromFile(Path.Combine(m_strBRSSourcePath, importFileModel.FeeScheduleName + ".xlsx"), importFileModel.FeeScheduleName + ".xlsx", CompressionLevel.SmallestSize);
                }

                //inserting zip file in temp table

                objFile = TempFileStorageFactory.CreateInstance(StorageTypeEnumeration.TempStorageType.Database);

                if (File.Exists(zipFilePath))
                {
                    byte[] bytes = File.ReadAllBytes(zipFilePath);

                    Dictionary<string, string> parms = new()
                    {
                        { "filename", importFileModel.FeeScheduleName },
                        { "ConnString", objUserLogin.objRiskmasterDatabase.ConnectionString },
                        { "ModuleName", "" }
                    };

                    FileStorageOutPut fileStorageOutPut = objFile.Add(parms, bytes);

                    if (fileStorageOutPut.RowId > 0)
                    {
                        string uploadId = Guid.NewGuid().ToString();
                        InsertUploadIdTempTable(fileStorageOutPut.RowId, uploadId);
                        GetZipFileFromDatabase(uploadId, importFeeScheduleModel, brsClaimScheduleFolder);
                    }
                }

            }
        }

        private void UpdateUploadStatus(int feeSchtableId, int uploadStatus, int tmJobsId)
        {
            string sSQL = "UPDATE FEE_TABLES SET UPLOAD_STATUS = "+ uploadStatus + " , JOB_ID = "+ tmJobsId + " WHERE TABLE_ID = " + feeSchtableId;
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, sSQL);
        }

        private static FileDetail GetFileByUploadId(string uploadId, TempFileUploadConfig tempFileConfig)
        {
            string TableName = "TEMP_DOCUMENT_STORAGE";
            string FileConentFieldName = "FILE_CONTENT";
            FileDetail fileDetail = new()
            {
                FileContent = new MemoryStream()
            };
            List<StreamedUploadDocumentType> FileContentList = new();
            StreamedUploadDocumentType fileContent = FileStorageCommon.GetFilesFromDbByUploadId(TableName, FileConentFieldName, uploadId, tempFileConfig.ConnectionString);

            if (fileContent != null && fileContent.IsChunk)
            {
                TableName = "TEMP_CHUNK_STORAGE";
                FileContentList = FileStorageCommon.GetChunksFromDb(TableName, fileContent.UploadId, tempFileConfig.ConnectionString, tempFileConfig.ClientId);
            }
            else if (fileContent != null)
            {
                FileContentList.Add(fileContent);
            }
            foreach (var strm in FileContentList)
            {
                using MemoryStream ms = new(strm.FileContents);
                ms.CopyTo(fileDetail.FileContent);
                ms.Close();
            }

            fileDetail.FileContent.Position = 0;
            return fileDetail;
        }

        private void InsertUploadIdTempTable(int rowId, string uploadId)
        {
            string strSQL = "UPDATE TEMP_DOCUMENT_STORAGE SET UPLOAD_ID = '"+ uploadId + "' WHERE ROW_ID=" + rowId;
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, strSQL);
        }

        private static bool CheckXlsxFile(string fileName)
        {
            bool isXlsx = false;
            if (!String.IsNullOrEmpty(fileName))
            {
                string extension = fileName.Split('.').LastOrDefault();
                if (extension != null && extension.Equals("xlsx"))
                {
                    isXlsx = true;
                }
            }
            return isXlsx;
        }

        private void CreateDirectoryAndExtactFile(string subDir, string fileName,bool isXlsx, FileDetail fileDetail)
        {

            Directory.CreateDirectory(subDir);
            logger.LogInformation("File Name", fileName);

            if (isXlsx)
            {
                File.WriteAllBytes(Path.Combine(subDir, fileName), fileDetail.FileContent.ToArray());
                logger.LogInformation("xlsx file created successfully");
            }
            else
            {
                using ZipArchive archive = new(fileDetail.FileContent);
                logger.LogInformation("Unzip files");
                ExtractFiles(archive, subDir);
                logger.LogInformation("Files Unzip successfully");
            }
        }

        private static void DeleteDirectory(string subDirectoryPath)
        {
            if (Directory.Exists(subDirectoryPath))
            {
                Directory.Delete(subDirectoryPath,true);
            }
        }
    }
}