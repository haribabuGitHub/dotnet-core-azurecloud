namespace Claims.Scheduler.ImportFeeSchedule
{
    using Claims.Common;
    using Claims.Db;
    using Claims.Models;
    using Claims.Security;
    using Claims.TempFileStorage;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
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
                logger.LogInformation("Call Fee Schedule Conversion, Token is : {isValidToken} and MiddlwareApi : {mdbToXlsxUrl} ", isValidToken, mdbToXlsxUrl);
                if (Directory.Exists(m_strBRSSourcePath))
                {
                    foreach (var fileReturned in Directory.GetFiles(m_strBRSSourcePath).Where(fileReturned => File.Exists(fileReturned)))
                    {
                        File.Delete(fileReturned);
                    }
                }

                List<StreamedUploadDocumentType> streamedUploadDocumentTypesList = FileStorageCommon.GetChunksFromDb("TEMP_CHUNK_STORAGE", this.tempUploadId, this.userlogin.objRiskmasterDatabase.ConnectionString, this.clientId);
                CallMiddleWareApiForConvertMdbToXlsx(importFeeScheduleModel, brsClaimScheduleFolder, streamedUploadDocumentTypesList);
            }
            else
            {
                GetFileFromDatabase(this.tempUploadId, importFeeScheduleModel, brsClaimScheduleFolder);
            }
           
            logger.LogInformation("Claims.Scheduler.ImportFeeSchedule.ProcessEnd");

            UpdateUploadStatus(this.feeSchtableId, 3, this.currentJobId);

            return "Success";
        }

        private void CallMiddleWareApiForConvertMdbToXlsx(ImportFeeScheduleModel importFeeScheduleModel, string brsClaimScheduleFolder, List<StreamedUploadDocumentType> streamedUploadDocumentTypesList)
        {
            logger.LogInformation("CallMiddleWareApiForConvertMdbToXlsx");
            
            if (streamedUploadDocumentTypesList != null && streamedUploadDocumentTypesList.Count > 0)
            {
                bool requestStatusChunk = true;
                bool requestStatusMerge = false;
               
                int successResponseCount = 0;
                ChunkFileDetail chunkFileDetail;

                foreach (var strm in streamedUploadDocumentTypesList)
                {
                    if (requestStatusChunk)
                    {
                        using MemoryStream ms = new(strm.FileContents);
                        ms.Close();

                        chunkFileDetail = new()
                        {
                            UploadId = strm.UploadId,
                            FileName = strm.FileName,
                            ChunkNumber = strm.ChunkNumber,
                            FileContent = Convert.ToBase64String(strm.FileContents)
                        };

                        int ChunkNumber = strm.ChunkNumber;

                        HttpClient client = new();
                        using HttpRequestMessage request = new();
                        request.Method = HttpMethod.Post;
                        request.RequestUri = new Uri(this.mdbToXlsxUrl + "/exportFeeSchedule/uploadChunk");
                        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(chunkFileDetail);
                        request.Content = new StringContent(requestContent, Encoding.UTF8, "application/json");
                        client.Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite);
                        HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult();
                        if (response.IsSuccessStatusCode && response.Content != null)
                        {
                            logger.LogInformation("Call MiddleWareApi exportFeeSchedule/uploadChunk ,  ChunkNumber: {ChunkNumber}  requestStatusChunk : {requestStatusChunk}", ChunkNumber, requestStatusChunk); 
                            requestStatusChunk = true;
                            successResponseCount++;
                        }
                        else if (!response.StatusCode.Equals(200))
                        {
                            requestStatusChunk = false;
                        }
                    }
                }

                CallMergeChunkMiddleWareApi(streamedUploadDocumentTypesList, ref requestStatusMerge, successResponseCount);
                CallMdbToXlsxMiddleWareApi(importFeeScheduleModel, brsClaimScheduleFolder, streamedUploadDocumentTypesList, requestStatusMerge, successResponseCount);
            }
        }

        private void CallMdbToXlsxMiddleWareApi(ImportFeeScheduleModel importFeeScheduleModel, string brsClaimScheduleFolder, List<StreamedUploadDocumentType> streamedUploadDocumentTypesList, bool requestStatusMerge, int successResponseCount)
        {
            if (successResponseCount.Equals(streamedUploadDocumentTypesList.Count) && requestStatusMerge)
            {
                ImportFileModel importFileModel = new()
                {
                    FeeScheduleName = this.feeScheduleName,
                    Path = "TargetFolder",
                };

                HttpClient clientMdbToXls = new();
                using HttpRequestMessage request = new();
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(this.mdbToXlsxUrl + "/exportFeeSchedule");
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(importFileModel);
                request.Content = new StringContent(requestContent, Encoding.UTF8, "application/json");
                clientMdbToXls.Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite);
                HttpResponseMessage response = clientMdbToXls.SendAsync(request).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode && response.Content != null)
                {
                    ExportChunkDetail exportChunkDetail = JsonConvert.DeserializeObject<ExportChunkDetail>(response.Content.ReadAsStringAsync().Result);
                    if (exportChunkDetail != null && successResponseCount.Equals(streamedUploadDocumentTypesList.Count))
                    {
                        ExportChunkFromMiddleWareSaveInTempTable(importFeeScheduleModel, brsClaimScheduleFolder, exportChunkDetail);
                    }
                }
            }
        }

        private void ExportChunkFromMiddleWareSaveInTempTable(ImportFeeScheduleModel importFeeScheduleModel, string brsClaimScheduleFolder, ExportChunkDetail exportChunkDetail)
        {

            logger.LogInformation("ExportChunkFromMiddleWareSaveInTempTable");
            bool requestStatusGetChunkFromMiddleware = false;
            int totalChunkFile = exportChunkDetail.ChunkCount;
            string uploadId = exportChunkDetail.UploadID;

            for (int chunkNumber = 0; chunkNumber < totalChunkFile; chunkNumber++)
            {
                string chunkFileName = $"{this.feeScheduleName}$^${chunkNumber}$^${uploadId}.xlsx";

                ChunkFileDetail chunkFileDetail = new()
                {
                    FileName = chunkFileName,
                    UploadId = uploadId,
                    ChunkNumber = chunkNumber,
                };

                logger.LogInformation("ExportChunkFromMiddleWareSaveInTempTable  chunkFileName : {chunkFileName}", chunkFileName);

                HttpClient client = new();
                using HttpRequestMessage requestExport = new();
                requestExport.Method = HttpMethod.Post;
                requestExport.RequestUri = new Uri(this.mdbToXlsxUrl + "/exportFeeSchedule/exportChunk");
                requestExport.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestCont = Newtonsoft.Json.JsonConvert.SerializeObject(chunkFileDetail);
                requestExport.Content = new StringContent(requestCont, Encoding.UTF8, "application/json");
                client.Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite);
                HttpResponseMessage xlsxResponse = client.SendAsync(requestExport).GetAwaiter().GetResult();
                if (xlsxResponse.IsSuccessStatusCode && xlsxResponse.Content != null)
                {
                    ChunkFileDetail chunkFileDetailResponse = JsonConvert.DeserializeObject<ChunkFileDetail>(xlsxResponse.Content.ReadAsStringAsync().Result);

                    string fileNameTest = chunkFileDetailResponse.FileName;

                    logger.LogInformation("ExportChunkFromMiddleWareSaveInTempTable  chunkFileDetailResponse : {fileNameTest}", fileNameTest);
                    UploadFileInTempTable(chunkFileDetailResponse, this.userlogin);
                    logger.LogInformation("save in Temp Chunk table");

                    requestStatusGetChunkFromMiddleware = true;
                }
                else if (!xlsxResponse.StatusCode.Equals(200))
                {
                    requestStatusGetChunkFromMiddleware = false;
                }
            }

            if (requestStatusGetChunkFromMiddleware)
            {
                TempFileUploadConfig tempFileUploadConfig = new()
                {
                    ConnectionString = userlogin.objRiskmasterDatabase.ConnectionString,
                    ClientId = userlogin.ClientId,
                };
                string basefileName = $"{this.feeScheduleName}.xlsx";
                TempDatabaseStorage.TempDbStroageProcess(basefileName, Guid.Parse(uploadId), null, true, tempFileUploadConfig);
                logger.LogInformation("save in Temp Storage table");
                GetFileFromDatabase(uploadId, importFeeScheduleModel, brsClaimScheduleFolder);
            }

        }

        private void CallMergeChunkMiddleWareApi(List<StreamedUploadDocumentType> streamedUploadDocumentTypesList, ref bool requestStatusMerge, int successResponseCount)
        {
            logger.LogInformation("CallMergeChunkMiddleWareApi");
            if (successResponseCount.Equals(streamedUploadDocumentTypesList.Count))
            {
                ChunkFileDetail chunkFileDetail = new()
                {
                    UploadId = this.tempUploadId,
                    FileName = $"{this.feeScheduleName}.mdb",
                    FileStorageFolder = "TargetFolder",
                };

                logger.LogInformation("CallMergeChunkMiddleWareApi  tempUploadId: {this.tempUploadId} ", this.tempUploadId);

                HttpClient clientMerge = new();
                using HttpRequestMessage requestMerge = new();
                requestMerge.Method = HttpMethod.Post;
                requestMerge.RequestUri = new Uri(this.mdbToXlsxUrl + "/exportFeeSchedule/mergeChunk");
                requestMerge.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var requestContent = Newtonsoft.Json.JsonConvert.SerializeObject(chunkFileDetail);
                requestMerge.Content = new StringContent(requestContent, Encoding.UTF8, "application/json");
                clientMerge.Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite);
                HttpResponseMessage response = clientMerge.SendAsync(requestMerge).GetAwaiter().GetResult();
                if (response.IsSuccessStatusCode && response.Content != null)
                {
                    requestStatusMerge = true;
                    logger.LogInformation("Call MiddleWareApi exportFeeSchedule/mergeChunk ,  successResponseCount: {successResponseCount}  requestStatusMerge : {requestStatusMerge}", successResponseCount, requestStatusMerge);
                   
                }
                else if (!response.StatusCode.Equals(200))
                {
                    requestStatusMerge = false;
                }
            }
        }

        private void UploadFileInTempTable(ChunkFileDetail chunkFileDetail , UserLogin userLogin)
        {
            logger.LogInformation("call UploadFileInTempTable");

           ChunkToUpload chunk = new()
            {
                FileName = chunkFileDetail.FileName,
                UploadId = chunkFileDetail.UploadId,
                ChunkNumber = chunkFileDetail.ChunkNumber,
            };

            byte[] fileByteArray = Convert.FromBase64String(chunkFileDetail.FileContent);
            MemoryStream ms = new (fileByteArray);
            FormFile formFile = new (ms, 0, fileByteArray.Length, chunk.FileName, chunk.FileName);
            chunk.File = formFile;

            TempFileUploadConfig tempFileUploadConfig = new()
            {
                ConnectionString = userLogin.objRiskmasterDatabase.ConnectionString,
                ClientId = userLogin.ClientId,
            };

            TempDatabaseStorage tempDatabaseStorage = new();
            tempDatabaseStorage.AddChunk(chunk, tempFileUploadConfig);
        }

        private void GetFileFromDatabase(string tempUploadId, ImportFeeScheduleModel importFeeScheduleModel, string brsClaimScheduleFolder)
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
            logger.LogInformation("Call Extract Files");
            logger.LogInformation("Sub Directory: {subDir}", subDir);

            bool isSubDir = Directory.Exists(subDir);

            logger.LogInformation("Sub Directory Exist : {isSubDir}", isSubDir);

            try
            {
                if(archive.Entries != null) {
                    logger.LogInformation("archive.Entries  not null");
                }

                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string fileName = entry.Name;

                    logger.LogInformation("Call Extract File Name: {fileName}", fileName);
                    if (entry.Name != null)
                    {
                        logger.LogInformation("Befor call ExtractToFile functions");
                        entry.ExtractToFile(Path.Combine(subDir, entry.Name.ToUpper()));
                        logger.LogInformation("After call ExtractToFile functions");
                        logger.LogInformation("Successfully Extract file: {fileName}", fileName);
                    }
                }
            }
            catch (Exception ex )
            {
                logger.LogError("error : {ex}", ex.Message);
                logger.LogError("error : {ex}", ex.StackTrace);
            }
            
        }

        private void DeleteTempTableData(string tempUploadId)
        {
            string sSQL = "DELETE FROM TEMP_DOCUMENT_STORAGE WHERE UPLOAD_ID= '" + tempUploadId + "'";
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, sSQL);

            sSQL = "DELETE FROM TEMP_CHUNK_STORAGE WHERE UPLOAD_ID= '" + tempUploadId + "'";
            DbFactory.ExecuteNonQuery(this.userlogin.objRiskmasterDatabase.ConnectionString, sSQL);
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
            logger.LogInformation("File Name : {fileName}", fileName);

            if (isXlsx)
            {
                File.WriteAllBytes(Path.Combine(subDir, fileName.ToUpper()), fileDetail.FileContent.ToArray());
                logger.LogInformation("xlsx file created successfully");
            }
            else
            {
                
                ZipArchive archive = null;
                try
                {
                    archive = new(fileDetail.FileContent);
                    logger.LogInformation("Unzip files");
                    ExtractFiles(archive, subDir);
                    logger.LogInformation("Files Unzip successfully");

                }
                finally
                {
                    archive?.Dispose();
                }
               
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