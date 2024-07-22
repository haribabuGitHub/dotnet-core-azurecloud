using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Claims.Common;
using Claims.Security.Encryption;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;

namespace ImportTools.Helpers
{
    public class BaseHelper
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;

        //sbose34 added a paramter Globals class 
        public BaseHelper(bool bReadFile, IdatabaseCommonLayer DbLayer, ILoggingProcess Logger, Globals Globals)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
            try
            {
                if (bReadFile)
                {
                    Globals.RawConfig = new List<MappingConfigField>();
                    Globals.Metadata = new MappingConfigMetadataContent();
                    ReadConfig(Globals);
                    SetFileExtensionIfnotExist(Globals);
                    if (string.IsNullOrEmpty(Globals.ReadFileFrom))
                    {
                        Globals.ReadFileFrom = Globals.FileLocationType.ToUpper();
                    }
                    switch (Globals.FileLocationType.ToUpper())
                    {
                        case "SHAREDPATH":
                            DownloadFileFromSharedPath(Globals.FileLocation, Globals);
                            break;
                        case "SFTP":
                            if (Globals.FileLocation.Split("--").Length < 4)
                            {

                            Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.SFTPError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));

                            LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                            throw exception;

                        }
                        DownloadfileFromSFTP(Globals.FileLocation.Split("--")[0], Globals.FileLocation.Split("--")[1], Globals.FileLocation.Split("--")[2], Globals.FileLocation.Split("--")[3], Globals);
                        break;
                    case "S3AWS":
                        string[] arr = Globals.FileLocation.Split("--");
                        if (arr.Length != 5)
                        {
                            Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.S3Error", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                            LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                            throw exception;
                        }
                        else
                        {
                            Globals.S3AccessKey = arr[0];
                            Globals.S3Bucket = arr[1];
                            Globals.S3FileLocation = arr[2];
                            Globals.S3Region = arr[3];
                            Globals.S3SecretKey = arr[4];
                        }
                        DownloadfileFromAWSS3(Globals.appsettingsConfig.filedownloadpath, Globals);
                        break;
                }

                    GetFilefromUploadStorage(Globals);
                
                if (string.IsNullOrEmpty(Globals.FileName))
                {

                    Exception exception = new Exception(Globalization.GetString("Claims.Scheduler.ImportTool.ImportFileNotFound", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()));
                    LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error, Globals);
                    throw exception;
                }
                }
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

           
        }


        /// <summary>
        /// Get Temp Strorage File To Local Path.
        /// </summary>
        /// <param name="globals">globals.</param>
        /// <returns>isSavedToConfiguredPath.</returns>
        public static bool GetTempStrorageFileToLocalPath(Globals globals)
        {
          
            bool isSavedToConfiguredPath = false;
            try
            {
                string routeUrl = Path.Combine("upload", globals.UploadId);
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(globals.AssureClaimsFileUploadAPI + Path.AltDirectorySeparatorChar);
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", globals.AuthToken);
                    httpClient.DefaultRequestHeaders.Add("clientId", RMCryptography.EncryptString(globals.ClientId.ToString()));
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.SendingRequest", Convert.ToInt32(globals.ClientId), globals.LanguageCode.ToString()) + " " + httpClient.BaseAddress + "upload/" + globals.UploadId, (int)LoggingProcess.LogType.Information, globals);
                    var sResponse = httpClient.GetAsync(routeUrl);
                    if (sResponse.Result.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var result = sResponse.Result.Content.ReadAsStringAsync().Result.Replace("\"", string.Empty);
                        byte[] bytearray = Convert.FromBase64String(result);
                        if (bytearray.Length > 0)
                        {
                            string fileName = CreateFileName(globals);
                            string filePath = globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + fileName;
                            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Downloading", Convert.ToInt32(globals.ClientId), globals.LanguageCode.ToString()) + " " + globals.Inputfilename, (int)LoggingProcess.LogType.Information, globals);
                            File.WriteAllBytes(filePath, bytearray);
                            globals.FileName = filePath;
                            isSavedToConfiguredPath = true;
                        }
                    }
                    return isSavedToConfiguredPath;
                }
            }
            catch (Exception)
            {
                return isSavedToConfiguredPath;
            }
        }

        /// <summary>
        /// Delete File from Temp Path.
        /// </summary>
        /// <param name="globals">globals.</param>
        private static void DeleteFileFromUploadStorage(Globals globals)
        {
            CommonService Common = new CommonService();
            string surl = Path.Combine(globals.AssureClaimsFileUploadAPI, "upload", globals.UploadId, "files", globals.Inputfilename);
            var response = Common.CallAPI(surl, "DELETE", "", globals).Result;//sbose34 changes for RMA - 103026
            Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(response);
        }
        /// <summary>
        /// ProcessFileUploadStorage.
        /// </summary>
        /// <param name="globals">globals.</param>
        public static void GetFilefromUploadStorage(Globals globals)
        {
            if (string.IsNullOrEmpty(globals.FileName) && !string.IsNullOrEmpty(globals.UploadId))
            {
                globals.ReadFileFrom = Globalization.GetString("Claims.Scheduler.ImportTool.ReadFileDatabase", Convert.ToInt32(globals.ClientId), globals.LanguageCode.ToString());
                bool isSavedToConfiguredPath = GetTempStrorageFileToLocalPath(globals);
                if (isSavedToConfiguredPath)
                {
                    // Delete from temp location
                    DeleteFileFromUploadStorage(globals);
                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.RemovedFileFromTempFolder", Convert.ToInt32(globals.ClientId), globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, globals);
                }
            }
            // if ReadFileFromConfiguredPath checkbox on and file also uploaded on fileupload control then unused file remove from db
            if (!string.IsNullOrEmpty(globals.FileName) && !string.IsNullOrEmpty(globals.UploadId))
            {
                DeleteFileFromUploadStorage(globals);
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.RemovedFileFromTempDB", Convert.ToInt32(globals.ClientId), globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Information, globals);
            }
        }

       

        //sbose34 added a paramter Globals class 
        public static void DisposeItems(Globals Globals)
        {
            Globals.RawConfig = null;
            Globals.Metadata = null;
        }

        //sbose34 added for standalone application
        //sbose34 added a paramter Globals class 
        public static void ReadMetaData(Globals Globals)
        {

            try
            {
                ConfigurationBuilder oConfigurationBuilder = new ConfigurationBuilder();
                oConfigurationBuilder.AddJsonFile(Globals.FieldMappingfile, false, true);
                IConfiguration m_oConfig = oConfigurationBuilder.Build();
                var metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType);
                if (Globals.ImportTaskType == "CUSTOM IMPORT")
                {
                    metadata_section = metadata_section.GetSection(Globals.ImportType).GetSection("Metadata");
                }
                else
                {
                    metadata_section = metadata_section.GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Metadata");
                }
                Globals.Metadata = metadata_section.Get<MappingConfigMetadataContent>();
                var header_metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Header").GetSection("Metadata");
                Globals.HeaderMetadata = header_metadata_section.Get<HeaderMappingConfigMedataContent>();
                var trailer_metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Trailer").GetSection("Metadata");
                Globals.TrailerMetadata = trailer_metadata_section.Get<TrailerMappingConfigMedataContent>();
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }
        //sbose34 added a paramter Globals class 
        private static void DownloadFileFromSharedPath(string filepath, Globals Globals)
        {
            filepath = Path.Combine(filepath, Globals.Inputfilename);
            if (File.Exists(filepath))
            {
                byte[] filebytes = System.IO.File.ReadAllBytes(filepath);
                string filename = CreateFileName(Globals);
                CreateFile(filebytes, filename, Globals);
            }
        }

        private static void SetFileExtensionIfnotExist(Globals globals)
        {
            string fileextention;

            switch (globals.FileFormat)
            {
                case "MDB":
                case "MDBCORVEL":
                    fileextention = ".ACCDB";
                    break;

                case "XML":
                    fileextention = ".xml";
                    break;

                case "CSV":
                    fileextention = ".csv";
                    break;

                default:
                    fileextention = ".txt";
                    break;
            }

            if (!globals.Inputfilename.ToUpper().Contains(fileextention.ToUpper()))
            {
                globals.Inputfilename = globals.Inputfilename + fileextention;
            }
        }

        private static string CreateFileName(Globals globals)
        {
            return globals.Inputfilename + "."+ globals.OptionSetId;
        }
        //sbose34 added a paramter Globals class 
        private static void CreateFile(byte[] file, string filename, Globals Globals)
        {
            LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Downloading", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) +" "+ Globals.Inputfilename, (int)LoggingProcess.LogType.Information, Globals);
            File.WriteAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + filename, file);
            Globals.FileName = Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + filename;
        }
        //sbose34 added a parameter of Globals class object
        private void DownloadfileFromSFTP(string host, string username, string password, string SourceFolderPath, Globals Globals)
        {
            SftpClient sftp = null;
            try
            {
                sftp = new SftpClient(host, username, password);
                sftp.Connect();
                DownloadDirectory(sftp, SourceFolderPath, Globals.appsettingsConfig.filedownloadpath, Globals);
            }


            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {
                if (sftp != null)
                {
                    sftp.Disconnect();
                    sftp.Dispose(); 
                }
            }
        }
        //sbose34 added a paramter Globals class 
        private static bool DownloadFile(SftpClient client, SftpFile file, string directory, Globals Globals)
        {
            var SplitedFileName = Path.GetFileName(file.FullName);
            if (String.Compare(SplitedFileName.ToLower(), Globals.Inputfilename.ToLower()) == 0)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Downloading", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) +" "+ SplitedFileName, (int)LoggingProcess.LogType.Information, Globals);
                string filename = CreateFileName(Globals);
                using Stream fileStream = File.OpenWrite(Path.Combine(directory,filename));
                client.DownloadFile(file.FullName, fileStream);
                Globals.FileName = Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + filename;
                return true;
            }

            return false;
        }

        //sbose34 added a paramter Globals class 
        private static void DownloadDirectory(SftpClient client, string source, string destination, Globals Globals)
        {
            var files = client.ListDirectory(source);
            foreach (var file in files)
            {
                if (!file.IsDirectory && !file.IsSymbolicLink && DownloadFile(client, file, destination, Globals))
                {
                    break;
                }

            }
        }
        //sbose34 added a paramter Globals class 
        private static void DownloadfileFromAWSS3(string directory, Globals Globals)//psable for S3 bucket support changes
        {
            IAmazonS3 s3Client = null;
            try
            {
                string fileextention;

                switch (Globals.FileFormat)
                {
                    case "MDB":
                    case "MDBCORVEL":
                        fileextention = "ACCDB";
                        break;

                    case "XML":
                        fileextention = "xml";
                        break;

                    case "CSV":
                        fileextention = "csv";
                        break;

                    default:
                        fileextention = "txt";
                        break;
                }

                string filename = Globals.Inputfilename;

                if (!string.IsNullOrEmpty(Globals.S3AccessKey) && !string.IsNullOrEmpty(Globals.S3SecretKey))
                {
                    s3Client = new AmazonS3Client(Globals.S3AccessKey, Globals.S3SecretKey, RegionEndpoint.GetBySystemName(Globals.S3Region));
                }
                else
                {
                    s3Client = new AmazonS3Client(RegionEndpoint.GetBySystemName(Globals.S3Region));
                }

                var bucketName = Globals.S3Bucket;
                string filenameWithId = CreateFileName(Globals);
                var filePath = Path.Combine(directory, filenameWithId);
                var fileExsists = FileExistsS3Async(bucketName, Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename, s3Client);
                if (!fileExsists.Result)
                {
                    filename = Path.ChangeExtension(filename, fileextention.ToLower());
                    fileExsists = FileExistsS3Async(bucketName, Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename, s3Client);
                }

                if (fileExsists.Result)
                {
                    using TransferUtility transferUtility = new Amazon.S3.Transfer.TransferUtility(s3Client);
                    TransferUtilityDownloadRequest downloadRequest = new TransferUtilityDownloadRequest
                    {
                        BucketName = Globals.S3Bucket,
                        Key = Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename,
                        FilePath = filePath,
                    };

                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Downloading", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) +" "+ filename, (int)LoggingProcess.LogType.Information, Globals);
                    transferUtility.Download(downloadRequest);

                    Globals.FileName = Path.Combine(directory, filenameWithId);

                    LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Downloaded", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + System.IO.Path.GetFileNameWithoutExtension(filename), (int)LoggingProcess.LogType.Information, Globals);
                }

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
            finally
            {
                if (s3Client != null)
                {
                    s3Client.Dispose();
                }
            }


        }
        public static async Task<bool> FileExistsS3Async(string _bucket, string _key, IAmazonS3 client) //psable for S3 bucket support changes
        {



            GetObjectMetadataRequest request = new GetObjectMetadataRequest()
            {
                BucketName = _bucket,
                Key = _key
            };

            try
            {
                await client.GetObjectMetadataAsync(request);

                return true;
            }
            catch
            {
                return false;
            }

        }


        /// <summary>
        /// Read config files
        /// </summary>
        /// //sbose34 added a paramter Globals class 

        public void ReadConfig(Globals Globals)
        {
            ConfigurationBuilder oConfigurationBuilder;
            IConfiguration m_oConfig;
            try
            {
                oConfigurationBuilder = new ConfigurationBuilder();
                oConfigurationBuilder.AddJsonFile(Globals.FieldMappingfile, false, true);
                m_oConfig = oConfigurationBuilder.Build();
                // sbose34 changes for RMA-99901 -start
                var metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType);
                var section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType);


                if (Globals.ImportTaskType == "CUSTOM IMPORT")
                {
                    
                    metadata_section = metadata_section.GetSection(Globals.ImportType).GetSection("Metadata");
                    section = section.GetSection(Globals.ImportType).GetSection("Fields");
                }
                else
                {
                   metadata_section = metadata_section.GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Metadata");
                  section = section.GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Fields");
                }

                Globals.Metadata = metadata_section.Get<MappingConfigMetadataContent>();
                Globals.RawConfig = section.Get<List<MappingConfigField>>();

                // sbose34 changes for RMA-99901 -end
                var fieldmappingsection = m_oConfig.GetSection("Mapping").GetSection("FieldMapping").GetSection(Globals.ImportType).GetSection("Fields");
                List<FieldMapping> lstFieldMapping = fieldmappingsection.Get<List<FieldMapping>>();

                Globals.FieldsMapping = lstFieldMapping;

                //sbose34 added for RMA-99987 -start
                var headersection = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Header").GetSection("Fields");
                Globals.HeaderRawConfig = headersection.Get<List<MappingConfigField>>();

                var trailersection = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Trailer").GetSection("Fields");
                Globals.TrailerRawConfig = trailersection.Get<List<MappingConfigField>>();

                var header_metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Header").GetSection("Metadata");
                Globals.HeaderMetadata = header_metadata_section.Get<HeaderMappingConfigMedataContent>();

                var trailer_metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportTaskType).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Trailer").GetSection("Metadata");
                Globals.TrailerMetadata = trailer_metadata_section.Get<TrailerMappingConfigMedataContent>();

                if (Globals.HeaderRawConfig != null)
                {
                    HeaderConfigBuilder(lstFieldMapping, Globals);
                }
                if (Globals.TrailerRawConfig != null)
                {
                    TrailerConfigBuilder(lstFieldMapping, Globals);
                }
                //sbose34 added for RMA-99987 -end
                ConfigBuilder(lstFieldMapping, Globals);

            }

            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

        //sbose34 added for Header Record - RMA - 99987 -start
        private void HeaderConfigBuilder(List<FieldMapping> lstFieldMapping, Globals Globals)
        {
            Globals.HeaderRawConfig.AsParallel().ForAll(record =>
            {
                if (!string.IsNullOrEmpty(record.Fieldlink))
                {
                    foreach (string fieldlink in record.Fieldlink.Split(','))
                    {
                        FieldMapping mappingobject = lstFieldMapping.FirstOrDefault(x => !string.IsNullOrEmpty(x.FieldName) && string.Equals(x.FieldName.Trim(), fieldlink.Trim(), StringComparison.InvariantCultureIgnoreCase));
                        if (mappingobject != null)
                        {
                            GetParentProperty(record, mappingobject);

                        }
                    }
                }
            });
        }
        //sbose34 added for Header Record - RMA - 99987 -end

        //sbose34 added for Trailer Record- RMA - 99987 -start
        private void TrailerConfigBuilder(List<FieldMapping> lstFieldMapping, Globals Globals)
        {
            Globals.TrailerRawConfig.AsParallel().ForAll(record =>
            {
                if (!string.IsNullOrEmpty(record.Fieldlink))
                {
                    foreach (string fieldlink in record.Fieldlink.Split(','))
                    {
                        FieldMapping mappingobject = lstFieldMapping.FirstOrDefault(x => !string.IsNullOrEmpty(x.FieldName) && string.Equals(x.FieldName.Trim(), fieldlink.Trim(), StringComparison.InvariantCultureIgnoreCase));
                        if (mappingobject != null)
                        {
                            GetParentProperty(record, mappingobject);

                        }
                    }
                }
            });
        }
        //sbose34 added for Header Record - RMA - 99987 -end
        private void ConfigBuilder(List<FieldMapping> lstFieldMapping, Globals Globals)
        {
            Globals.RawConfig.AsParallel().ForAll(record =>
            {
                if (!string.IsNullOrEmpty(record.Fieldlink))
                {
                    foreach (string fieldlink in record.Fieldlink.Split(','))
                    {
                        FieldMapping mappingobject = lstFieldMapping.FirstOrDefault(x => !string.IsNullOrEmpty(x.FieldName) && string.Equals(x.FieldName.Trim(), fieldlink.Trim(), StringComparison.InvariantCultureIgnoreCase));
                        if (mappingobject != null)
                        {
                            GetParentProperty(record, mappingobject);

                        }
                    }
                }
            });
        }
        private static void GetParentProperty(MappingConfigField record, FieldMapping mappingobject)
        {
            if (string.IsNullOrEmpty(record.ParentProperty))
            {
                record.ParentProperty = mappingobject.ParentProperty;
            }
            else
            {
                record.ParentProperty = record.ParentProperty + "," + mappingobject.ParentProperty;
            }

            if (string.IsNullOrEmpty(record.PropertyName))
            {
                record.PropertyName = mappingobject.PropertyName;
            }
            else
            {
                record.PropertyName = record.PropertyName + "," + mappingobject.PropertyName;
            }
        }


        public void ValidateData(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            if (Globals.Metadata.GenericValidation == "true")
            {
                string url = Globals.ImportToolAPI + Path.AltDirectorySeparatorChar + "importtool/validation";
                string result = Common.CallAPI(url, "POST", importToolDataModel, Globals).Result;

                LoggingAPIResponse(result, importToolDataModel, Globals);
            }
            string sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "ImportToolValidation";
            string sresponse = Common.CallAPI(sURL, "POST", importToolDataModel, Globals).Result;


            ApiMessage aPIMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

            if ((aPIMessage.Message != null) && (aPIMessage.Type != null))
            {
                _Logger.WriteLoginStaging(aPIMessage.Message, Globals.ProcessLog, importToolDataModel.InputObject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
            }
            else
            {
                ImportToolDataModel response = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(sresponse);
                response.Id = importToolDataModel.Id;
                _Logger.LogValidationErrorsinStaging(response, Globals);
                _DbLayer.ReplaceCollection(response, Globals);
            }

        }
        public void LoggingAPIResponse(string result, ImportToolDataModel importToolDataModel, Globals Globals)
        {
            List<string> ErrorsList = new List<string>();
            RmAApi rmAApi = new RmAApi();
            if (!string.IsNullOrEmpty(result))
            {
                ApiMessage Message = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(result);

                if (Message.Message != null)
                {
                    _Logger.WriteLoginStaging(Message.Message, Globals.ProcessLog, importToolDataModel.InputObject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                }
                else
                {
                    ImportToolDataModel response = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(result);
                    importToolDataModel.InputObject = response.InputObject;
                    IDictionary<string, dynamic> Errors = (IDictionary<string, dynamic>)response.InputObject;
                    foreach (string error in Errors["RequiredFields"])
                    {
                        importToolDataModel.Errors.TryGetValue(Globals.ValidationErrors, out List<string> validationError);
                        if (validationError != null)
                        {
                            importToolDataModel.Errors[Globals.ValidationErrors].Add(error);
                        }
                        else
                        {
                            ErrorsList.Add(error);
                            importToolDataModel.Errors.Add(Globals.ValidationErrors, ErrorsList);
                        }
                    importToolDataModel.ClaimsRefId = "0";
                    }
                }
            }
        }
        //sbose34 added a paramter Globals class 
        public void InsertfileDataintoStaging(ExpandoObject rowObj, List<string> requiredfieldvalidation, Globals Globals, List<MappingConfigField> SourceObject)
        {
            //sbose34 created common and RmAApi class object
            
            try
            {
                ((IDictionary<String, Object>)rowObj).Remove("Sourceobject");
                ImportToolDataModel details = new ImportToolDataModel
                {
                    FileFormat = Globals.FileFormat,
                    ValidatingMachineId = CommonService.GetLocalIPAddress(),
                    InsertingMachineId = CommonService.GetLocalIPAddress(),
                    ImportingMachineId = CommonService.GetLocalIPAddress(),
                    InputObject = rowObj,
                    OptionsetName = Globals.OptionsetName,
                    DataVerification = Globals.PerformDataVerification,
                    JobId = Globals.JobId,
                    ClaimsDsnName = Globals.DSNName,
                    Sourceobject = SourceObject,
                    TaskType = Globals.ImportTaskType,
                    ImportType = Globals.ImportType,
                    ValidationDone = false,
                    FieldsMapping = Globals.FieldsMapping
                };
                details.Optionset = new Optionset
                {
                    OptionsetId = Globals.OptionSetId,
                    SelectedOptionset= Models.RmAApi.CreateOptionSet(Globals)
                };

                foreach (string serror in requiredfieldvalidation)
                {
                    CommonService.AddErrorsToDictionary(details, Globals.ValidationErrors, serror);
                }

                details.ClientId = Globals.ClientId;

                details.Id = Guid.NewGuid().ToString();
                string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(details);
                Dictionary<string, dynamic> dict = new Dictionary<string, dynamic>
                {
                    {"id" ,details.Id},
                    {"clientid",details.ClientId},
                    {"dsnname", Globals.DSNName},
                    {"validatingmachineid",details.ValidatingMachineId},
                    {"importingmachineid",details.ImportingMachineId},
                    {"validationdone",details.ValidationDone.ToString()},
                    {"isvalidating",details.IsValidating.ToString()},
                    {"isvalidobject",details.IsValidObject.ToString()},
                    {"recordimported",details.RecordImported.ToString()},
                    {"isimporting",details.IsImporting.ToString()},
                    {"importwarning",details.ImportWarning.ToString()},
                    {"importerror",details.ImportError.ToString()}
            };
                _DbLayer.SaveJsonInStagingDb(sreturnvalue, Globals, dict);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }
        //sbose34 added a paramter Globals class 
        public void UpdateDataVerificationRecord(ExpandoObject rowObj, List<string> requiredfieldvalidation, ImportToolDataModel details, Globals Globals)
        {
            //sbose34 created common class object
            try
            {
                details.InputObject = rowObj;
                foreach (string serror in requiredfieldvalidation)
                {
                    CommonService.AddErrorsToDictionary(details, Globals.ValidationErrors, serror);
                }
                details.JobId = Globals.JobId;
                details.ClientId = Globals.ClientId;
                details.IsValidating = false;
                details.IsValidObject = false;
                details.IsImporting = false;
                _DbLayer.ReplaceCollection(details, Globals);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }
        //sbose34 added a paramter Globals class 
        public ImportToolDataModel CallruleEngineforDataSave(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            try
            {
                string sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "ImportToolImportData";
                string sresponse = Common.CallAPI(sURL, "POST", importToolDataModel, Globals).Result;
                ApiMessage aPIMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

                if ((aPIMessage.Message != null) && (aPIMessage.Type != null))
                {
                    _Logger.WriteLoginStaging(aPIMessage.Message, Globals.ProcessLog, importToolDataModel.InputObject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                    return null;
                }
                else
                {
                    ImportToolDataModel output = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(sresponse);
                    return output;
                }

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }
        //sbose34 added for RMA-97360
        public ImportToolDataModel CallruleEngineforPostDataSave(ImportToolDataModel importToolDataModel, Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            try
            {
                string sURL = CommonService.GetBaseAddress(Globals) + Path.AltDirectorySeparatorChar + "ImportToolPostImportData";
                string sresponse = Common.CallAPI(sURL, "POST", importToolDataModel, Globals).Result;
                ApiMessage aPIMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

                if ((aPIMessage.Message != null) && (aPIMessage.Type != null))
                {
                    _Logger.WriteLoginStaging(aPIMessage.Message, Globals.ProcessLog, importToolDataModel.InputObject, Globals, RmAApi.GetSourceErrorField(Globals), Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.Sourceobject, Globals.Metadata.SourceErrorValue)));
                    return null;
                }
                else
                {
                    ImportToolDataModel output = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(sresponse);
                    return output;
                }

            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

        //sbose34 added for HeaderTrailer File Process- RMA-99987
        public bool CallruleEngineforFileAuthentication(ImportToolDataModel importToolDataModel, Globals Globals, IdatabaseCommonLayer _dbLayer)
        {
            CommonService Common = null;
            Common = new CommonService();
            RmAApi rmAApi = new RmAApi();
            string sresponse;
            string sURL = string.Empty;
            bool result = true;
            LoggingProcess loggingProcess = new LoggingProcess(_dbLayer);
            

            try
            {
                // Calling Rule Engine for Header Record
                sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "ImportToolFileAuthentication";
                sresponse = Common.CallAPI(sURL, "POST", importToolDataModel, Globals).Result;
                ApiMessage aPIMessageHeader = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

                if ((aPIMessageHeader.Message != null) && (aPIMessageHeader.Type != null))
                {
                    result = false;
                    _Logger.WriteLoginStaging(aPIMessageHeader.Message, Globals.ProcessLog, importToolDataModel.HeaderJson, Globals, Globals.HeaderMetadata.Sourcekeyname, Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.HeaderJson, Globals.HeaderMetadata.Sourcekeyname)));
                }
                else
                {
                    ImportToolDataModel response = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(sresponse);
                    if (response.Errors.Count > 0)
                    {
                        if (response.Errors.TryGetValue("headerValidationerrors", out List<string> headervalue))
                        {
                            loggingProcess.LogErrorsinStaging(headervalue, Globals.ValidationErrors, importToolDataModel.HeaderJson, Globals,Globals.HeaderMetadata.Sourcekeyname, Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.HeaderJson, Globals.HeaderMetadata.Sourcekeyname)));
                            result = false;
                            Common.ProcesslogforHeaderTrailer(Globals, Globals.HeaderMetadata.SourceFieldname, (rmAApi.GetPropertyValue(Globals.ImportToolDataModel.HeaderJson, Globals.HeaderMetadata.SourceFieldname).ToString()), Globals.HeaderMetadata.Sourcekeyname, (rmAApi.GetPropertyValue(Globals.ImportToolDataModel.HeaderJson, Globals.HeaderMetadata.Sourcekeyname).ToString()), "Invalid Header Record File. Please refer validation log file for more details.");
                        }
                        if (response.Errors.TryGetValue("trailerValidationerrors", out List<string> trailervalue))
                        {
                            loggingProcess.LogErrorsinStaging(trailervalue, Globals.ValidationErrors, importToolDataModel.TrailerJson, Globals,Globals.TrailerMetadata.Sourcekeyname, Convert.ToString(rmAApi.GetPropertyValue(importToolDataModel.TrailerJson, Globals.TrailerMetadata.Sourcekeyname)));
                            result = false;
                            Common.ProcesslogforHeaderTrailer(Globals, Globals.TrailerMetadata.SourceFieldname, (rmAApi.GetPropertyValue(Globals.ImportToolDataModel.TrailerJson, Globals.TrailerMetadata.SourceFieldname).ToString()), Globals.TrailerMetadata.Sourcekeyname, (rmAApi.GetPropertyValue(Globals.ImportToolDataModel.TrailerJson, Globals.TrailerMetadata.Sourcekeyname).ToString()), "Invalid Trailer Record File. Please refer validation log file for more details.");
                        }
                    }
                }


                return result;
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.Exception", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()) + ex.Message, (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }

        //DataTable column creation
        public static void ColumnCreation(List<MappingConfigField> RawConfig, DataTable DataTable,Globals Globals)
        {
            bool firstiteration = true;
            RawConfig.ForEach(config =>
            {
                DataTable.Columns.Add(config.SourceFieldName);

             firstiteration = UpdateConfigDynamicSupplemental(config, Globals,firstiteration); // to update the supplemental config
            });
        }

        //support for dynamic supplemental logic - start

        public static bool UpdateConfigDynamicSupplemental(MappingConfigField config, Globals Globals,bool firstiteration)
        {
            
            if (Globals.DynamicSupplementals.Count == 0 && firstiteration)
            {
                ReadingDynamicSupplementals(Globals);
                firstiteration= false;
            }
            MappingConfigField field = Globals.DynamicSupplementals.SingleOrDefault(data => data.SourceFieldName.Equals(config.SourceFieldName));
            
            SetConfigProperty(field, config,Globals);

            return firstiteration;
        }

        public static void SetConfigProperty(MappingConfigField field,MappingConfigField config,Globals Globals)
        {
            if (field != null)
            {
                config.IsList = "true";
                config.Fieldlink = field.Fieldlink;
                config.PropertyName = field.Fieldlink.ToString();
                config.SuppTableName = field.SuppTableName;
                config.Type = field.Type.ToLower();
                config.Format = field.Format;
                config.Required = field.Required;
                config.ParentProperty = field.ParentProperty;
                config.DataBaseFieldSize = field.DataBaseFieldSize;
                config.Delimeter = Globals.Metadata.MultiCodeSeperator;
                config.ByPassValidation = field.ByPassValidation;
                config.SuppTypeMaxLength = field.SuppTypeMaxLength;
            }
        }

        public static void ReadingDynamicSupplementals(Globals Globals)
        {
            var optionset_config = (IDictionary<string,dynamic>)Globals.ImportToolsOptionset;
            bool success = optionset_config.TryGetValue("Supplementals", out dynamic supplementalssection);
            if (success)
            {
                Globals.DynamicSupplementals = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(supplementalssection));
            }
            ConstructParentPropertyDynamicSupplementals(Globals);
        }

        public static List<MappingConfigField> ConstructParentPropertyDynamicSupplementals(Globals Globals)
        {
            Globals.DynamicSupplementals??= new List<MappingConfigField>();

            Globals.DynamicSupplementals.ForEach(field =>
            {
                if (field.SuppTableName.Equals(Globals.SupplementalMappingType))
                {
                    field.ParentProperty = "supplementals";
                    
                }
                else
                {
                    field.ParentProperty = string.Empty;
                    //to do for event. Need to check in API side for event supplemental from claim creation
                }
            });
            return Globals.DynamicSupplementals;
        }
        //support for dynamic supplemental logic - end

        //Creation of InputObject for API calling
        public static IDictionary<string, dynamic> CreateInputObject(List<MappingConfigField> RawConfig, DataRow row, Globals Globals)
        {
            CommonService Common = null;
            Common = new CommonService();
            object propertyvalue = null;
            IDictionary<string, dynamic> RowObj = new ExpandoObject();
            List<string> requiredfieldvalidation = new List<string>();

            try
            {
                RawConfig.ForEach(
                  config =>
                  {

                      if (!string.IsNullOrEmpty(config.PropertyName))
                      {
                          propertyvalue = Common.GetPropertyValue(Convert.ToString(row[config.SourceFieldName]), config, requiredfieldvalidation,Globals);
                          config.Value = Convert.ToString(row[config.SourceFieldName]);


                          if (string.IsNullOrEmpty(config.ParentProperty))
                          {

                              (RowObj).Add(config.PropertyName, propertyvalue);

                          }
                          else
                          {

                              Common.AddChildProperty(RowObj as ExpandoObject, config.PropertyName, config.ParentProperty, propertyvalue, Convert.ToBoolean(config.IsList), config, Globals);

                          }
                      }
                  });
                var SourceObject = JsonConvert.DeserializeObject<List<MappingConfigField>>(JsonConvert.SerializeObject(RawConfig));
                RowObj.Add("Sourceobject", SourceObject);
                RowObj.Add("RequiredFields", requiredfieldvalidation);
                return RowObj;
            }
            catch (Exception e)
            {
                Common.AddProcessLog(Globals, "", RowObj, message: "Error occured while reading input file: " + e.Message, errorreported: "true");
                throw;
            }
        }

        public static int CalculateConfigLength(Globals Globals)
        {
            int count = 0;
            bool success = false;
            int MaxLength = 0;
            Globals.RawConfig.ForEach(
                config =>
                {
                    if (config.Length == null)
                    {
                        string key = config.ParentProperty == "supplementals" ? config.SourceFieldName : config.Fieldlink;
                        success = ((IDictionary<string, object>)Globals.ImportToolsOptionset).TryGetValue(key, out object obj);
                        if (success)
                        {
                            count += Conversion.ConvertObjToInt(obj, Convert.ToInt32(Globals.ClientId));
                            config.Length = Convert.ToString(count);
                        }
                        
                    }
                if (config.Length != null && Convert.ToInt32(config.Length) > MaxLength)
                {
                        MaxLength = Convert.ToInt32(config.Length);
                }
                    
                });
            return MaxLength;

        }
    }
}
