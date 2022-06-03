using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using ImportTools.Interfaces;
using ImportTools.Models;
using Microsoft.Extensions.Configuration;
using Renci.SshNet;
using Renci.SshNet.Sftp;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ImportTools.Helpers
{
    public class BaseHelper
    {
        readonly IdatabaseCommonLayer _DbLayer;
        readonly ILoggingProcess _Logger;
        public BaseHelper(bool bReadFile, IdatabaseCommonLayer DbLayer, ILoggingProcess Logger)
        {
            _DbLayer = DbLayer;
            _Logger = Logger;
            if (bReadFile)
            {
                Globals.RawConfig = new List<MappingConfigField>();
                Globals.Metadata = new MappingConfigMetadataContent();
                ReadConfig();
                switch (Globals.FileLocationType.ToUpper())
                {
                    case "SHAREDPATH":
                        DownloadFileFromSharedPath(Globals.FileLocation);
                        break;
                    case "SFTP":
                        if (Globals.FileLocation.Split("--").Length < 4)
                        {

                            Exception exception = new Exception("invalid SFTP path");
                            LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error);
                            throw exception;

                        }
                        DownloadfileFromSFTP(Globals.FileLocation.Split("--")[0], Globals.FileLocation.Split("--")[1], Globals.FileLocation.Split("--")[2], Globals.FileLocation.Split("--")[3]);
                        break;
                    case "S3AWS":
                        string[] arr = Globals.FileLocation.Split("--");
                        if (arr.Length != 5)
                        {
                            Exception exception1 = new Exception("Invalid configuration for S3 Bucket Storage.");
                            throw exception1;
                        }
                        else
                        {
                            Globals.S3AccessKey = arr[0];
                            Globals.S3Bucket = arr[1];
                            Globals.S3FileLocation = arr[2];
                            Globals.S3Region = arr[3];
                            Globals.S3SecretKey = arr[4];
                        }
                        _ = DownloadfileFromAWSS3Async(Globals.appsettingsConfig.filedownloadpath);
                        break;
                }

                if (string.IsNullOrEmpty(Globals.FileName))
                {

                    Exception exception = new Exception("Import file not found.");
                    LoggingProcess.ProcessLogger(exception.Message, (int)LoggingProcess.LogType.Error);
                    throw exception;
                }
            }
        }

        public void DisposeItems()
        {
            Globals.RawConfig = null;
            Globals.Metadata = null;
        }

        //sbose34 added for standalone application
        public void ReadMetaData()
        {

            try
            {
                ConfigurationBuilder oConfigurationBuilder = new ConfigurationBuilder();
                oConfigurationBuilder.AddJsonFile(Globals.FieldMappingfile, false, true);
                IConfiguration m_oConfig = oConfigurationBuilder.Build();
                var metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Metadata");
                Globals.Metadata = metadata_section.Get<MappingConfigMetadataContent>();
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }


        private void DownloadFileFromSharedPath(string filepath)
        {
            string fileextention = Globals.FileFormat.ToLower();
            if ((string.Equals(Globals.FileFormat, "MDB")) || (string.Equals(Globals.FileFormat, "MDBCORVEL")))
            {
                fileextention = "ACCDB"; //sbose34 changes for mdb
            }
            if ((string.Equals(Globals.FileFormat, "PIPEMULTIPLESPLITS")) || (string.Equals(Globals.FileFormat, "PIPECORVEL")))
            {
                fileextention = "txt"; //sbose34 changes for pipe
            }
            if (string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_10") || string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_13"))
            {
                fileextention = "txt"; //sbose34 for ppy changes
            }
            if (string.Equals(Globals.FileFormat, "XML"))
            {
                fileextention = "xml"; //sbose34 added for BEAKON
            }

            string[] files = Directory.GetFiles(filepath, "*." + fileextention);

            string filename;
            if (!Globals.IsSilentmode)
            {
                filename = Globals.Inputfilename + "_" + Globals.OptionSetId + "." + fileextention;
            }
            else
            {
                filename = Globals.Inputfilename + "." + fileextention;
            }
            foreach (string sFileName in files)
            {

                var SplitedFileName = Path.GetFileName(sFileName);
                if (String.Compare(SplitedFileName.ToLower(), filename.ToLower()) == 0)
                {
                    byte[] filebytes = System.IO.File.ReadAllBytes(sFileName);
                    FileInfo fileInfo = new FileInfo(sFileName);
                    CreateFile(filebytes, fileInfo.Name);
                    break;
                }
            }


        }
        private void CreateFile(byte[] file, string filename)
        {
            File.WriteAllBytes(Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + filename, file);

            Globals.FileName = Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + filename;


        }
        private void DownloadfileFromSFTP(string host, string username, string password, string SourceFolderPath)
        {
            using var sftp = new SftpClient(host, username, password);
            try
            {
                sftp.Connect();
                DownloadDirectory(sftp, SourceFolderPath, Globals.appsettingsConfig.filedownloadpath);
            }


            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }
            finally
            {
                sftp.Disconnect();
            }
        }
        private bool DownloadFile(SftpClient client, SftpFile file, string directory)
        {
            string fileextention = Globals.FileFormat;
            if ((string.Equals(Globals.FileFormat, "MDB")) || (string.Equals(Globals.FileFormat, "MDBCORVEL")))
            {
                fileextention = "ACCDB"; //sbose34 changes for mdb
            }
            if ((string.Equals(Globals.FileFormat, "PIPEMULTIPLESPLITS")) || (string.Equals(Globals.FileFormat, "PIPECORVEL")))
            {
                fileextention = "txt"; //sbose34 changes for pipe
            }
            if (string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_10") || string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_13"))
            {
                fileextention = "txt"; //sbose34 for ppy changes
            }
            if (string.Equals(Globals.FileFormat, "XML"))
            {
                fileextention = "xml"; //sbose34 added for BEAKON
            }
            string filename;
            if (Globals.IsSilentmode)
            {
                filename = Globals.Inputfilename + "." + fileextention.ToLower();
            }
            else
            {
                filename = Globals.Inputfilename + "_" + Globals.OptionSetId + "." + fileextention.ToLower();
            }

            var SplitedFileName = Path.GetFileName(file.FullName);

            if (String.Compare(SplitedFileName.ToLower(), filename.ToLower()) == 0)
            {
                LoggingProcess.ProcessLogger("Downloading " + file.FullName, (int)LoggingProcess.LogType.Information);
                using Stream fileStream = File.OpenWrite(Path.Combine(directory, file.Name));
                client.DownloadFile(file.FullName, fileStream);
                Globals.FileName = Globals.appsettingsConfig.filedownloadpath + Path.DirectorySeparatorChar + file.Name;
                return true;
            }

            return false;
        }
        private void DownloadDirectory(SftpClient client, string source, string destination)
        {
            var files = client.ListDirectory(source);
            foreach (var file in files)
            {
                if (!file.IsDirectory && !file.IsSymbolicLink && DownloadFile(client, file, destination))
                {
                    break;
                }

            }
        }

        private async Task DownloadfileFromAWSS3Async(string directory)//psable for S3 bucket support changes
        {
            try
            {
                string fileextention = Globals.FileFormat;
                if ((string.Equals(Globals.FileFormat, "MDB")) || (string.Equals(Globals.FileFormat, "MDBCORVEL")))
                {
                    fileextention = "ACCDB";
                }
                if ((string.Equals(Globals.FileFormat, "PIPEMULTIPLESPLITS")) || (string.Equals(Globals.FileFormat, "PIPECORVEL")))
                {
                    fileextention = "txt";
                }
                if (string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_10") || string.Equals(Globals.FileFormat, "ACCOUNT_NUMBER_LENGTH_13"))
                {
                    fileextention = "txt";
                }
                if (string.Equals(Globals.FileFormat, "XML"))
                {
                    fileextention = "xml";
                }
                string filename;
                if (Globals.IsSilentmode)
                {
                    filename = Globals.Inputfilename + "." + fileextention;
                }
                else
                {
                    filename = Globals.Inputfilename + "_" + Globals.OptionSetId + "." + fileextention;
                }

                IAmazonS3 S3client;
                using (S3client = new AmazonS3Client(RegionEndpoint.GetBySystemName(Globals.S3Region)))
                {
                    var bucketName = Globals.S3Bucket;
                    var filePath = Path.Combine(directory, filename);
                    S3Bucket objS3bk = new S3Bucket
                    {
                        BucketName = Globals.S3Bucket
                    };
                    ListBucketsResponse response = await S3client.ListBucketsAsync();
                    if (response.Buckets.Contains(objS3bk))
                    {

                        var fileExsists = FileExistsS3Async(bucketName, Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename, S3client);

                        if (!fileExsists.Result)
                        {
                            filename = Path.ChangeExtension(filename, fileextention.ToLower());
                            fileExsists = FileExistsS3Async(bucketName, Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename, S3client);
                        }


                        if (fileExsists.Result)
                        {

                            using TransferUtility transferUtility = new Amazon.S3.Transfer.TransferUtility(S3client);
                            TransferUtilityDownloadRequest downloadRequest = new TransferUtilityDownloadRequest
                            {
                                BucketName = Globals.S3Bucket,
                                Key = Globals.S3FileLocation + Path.AltDirectorySeparatorChar + filename,
                                FilePath = filePath,
                            };

                           
                            LoggingProcess.ProcessLogger("0 ^*^*^ Downloading "+ filename +" from S3 Bucket", (int)LoggingProcess.LogType.Information);
                            transferUtility.Download(downloadRequest);

                            Globals.FileName = Path.Combine(Globals.appsettingsConfig.filedownloadpath, filename);
                            
                            LoggingProcess.ProcessLogger("0 ^*^*^ Downloaded "+ filename, (int)LoggingProcess.LogType.Information);


                        }
                    }


                }

            }
            catch(Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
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
            catch (Amazon.S3.AmazonS3Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }


        /// <summary>
        /// Read config files
        /// </summary>
        private void ReadConfig()
        {
            ConfigurationBuilder oConfigurationBuilder;
            IConfiguration m_oConfig;
            try
            {
                oConfigurationBuilder = new ConfigurationBuilder();
                oConfigurationBuilder.AddJsonFile(Globals.FieldMappingfile, false, true);
                m_oConfig = oConfigurationBuilder.Build();
                var metadata_section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Metadata");
                Globals.Metadata = metadata_section.Get<MappingConfigMetadataContent>();

                var section = m_oConfig.GetSection("Mapping").GetSection("Tools").GetSection(Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode).GetSection(Globals.FileFormat).GetSection(Globals.ImportType).GetSection("Fields");
                Globals.RawConfig = section.Get<List<MappingConfigField>>();
                var fieldmappingsection = m_oConfig.GetSection("Mapping").GetSection("FieldMapping").GetSection(Globals.ImportType).GetSection("Fields");
                List<FieldMapping> lstFieldMapping = fieldmappingsection.Get<List<FieldMapping>>();

                ConfigBuilder(lstFieldMapping);

            }

            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }
        private void ConfigBuilder(List<FieldMapping> lstFieldMapping)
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
        private void GetParentProperty(MappingConfigField record, FieldMapping mappingobject)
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

        public void ValidateData(ImportToolDataModel importToolDataModel)
        {
            string sresponse = Common.CallAPI("ImportToolValidation", "POST", importToolDataModel);

            ApiMessage aPIMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

            if ((aPIMessage.Message != null) && (aPIMessage.Type != null))
            {
                _Logger.WriteLoginStaging(aPIMessage.Message, Globals.ProcessLog, importToolDataModel.InputObject);
            }
            else
            {
                ImportToolDataModel response = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportToolDataModel>(sresponse);
                response.Id = importToolDataModel.Id;
                _Logger.LogValidationErrorsinStaging(response);
                _DbLayer.ReplaceCollection(response);
            }

        }

        public void InsertfileDataintoStaging(ExpandoObject rowObj, List<string> requiredfieldvalidation)
        {
            try
            {
                ImportToolDataModel details = new ImportToolDataModel
                {
                    FileFormat = Globals.FileFormat,
                    ValidatingMachineId = Common.GetLocalIPAddress(),
                    InsertingMachineId = Common.GetLocalIPAddress(),
                    ImportingMachineId = Common.GetLocalIPAddress(),
                    InputObject = rowObj,
                    OptionsetName = Globals.ImportToolsOptionset.MainTab.OptionsetName,
                    DataVerification = Globals.ImportToolsOptionset.GlobalTab.PerformDataVerification,
                    JobId = Globals.JobId,
                    ClaimsDsnName = Globals.DSNName,
                    Sourceobject = Globals.RawConfig,
                    TaskType = Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode,
                    ImportType = Globals.ImportType,
                    ValidationDone = false,
                    FieldsmappingPath = Globals.FieldMappingfile
                };
                details.Optionset = new Optionset
                {
                    OptionsetId = Globals.OptionSetId,
                    SelectedOptionset = RmAApi.CreateOptionSet()
                };

                foreach (string serror in requiredfieldvalidation)
                {
                    Common.AddErrorsToDictionary(details, Globals.ValidationErrors, serror);
                }

                details.ClientId = Globals.ClientId;

                details.Id = Guid.NewGuid().ToString();
                string sreturnvalue = Newtonsoft.Json.JsonConvert.SerializeObject(details);
                _DbLayer.SaveJsonInStagingDb(sreturnvalue);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }

        public void UpdateDataVerificationRecord(ExpandoObject rowObj, List<string> requiredfieldvalidation, ImportToolDataModel details)
        {
            try
            {
                details.InputObject = rowObj;
                foreach (string serror in requiredfieldvalidation)
                {
                    Common.AddErrorsToDictionary(details, Globals.ValidationErrors, serror);
                }
                details.JobId = Globals.JobId;
                details.ClientId = Globals.ClientId;
                details.IsValidating = false;
                details.IsValidObject = false;
                details.IsImporting = false;
                _DbLayer.ReplaceCollection(details);
            }
            catch (Exception ex)
            {
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }
        public ImportToolDataModel CallruleEngineforDataSave(ImportToolDataModel importToolDataModel)
        {
            try
            {
                string sresponse = Common.CallAPI("ImportToolImportData", "POST", importToolDataModel);


                ApiMessage aPIMessage = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiMessage>(sresponse);

                if ((aPIMessage.Message != null) && (aPIMessage.Type != null))
                {
                    _Logger.WriteLoginStaging(aPIMessage.Message, Globals.ProcessLog, importToolDataModel.InputObject);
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
                LoggingProcess.ProcessLogger(ex.Message, (int)LoggingProcess.LogType.Error);
                throw;
            }

        }


    }
}
