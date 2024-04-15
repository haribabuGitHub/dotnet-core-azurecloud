using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Claims.ImportExtract.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Claims.ExtractTool.Services
{
    class S3Service :IS3Service
    {        
        private readonly Globals _globals;
        private readonly LogService _logService;
        public S3Service(Globals globals, LogService logservice)
        {            
            _globals = globals;
            _logService = logservice;
        }
        private async Task<int> StoreFile(string filepath, ExportDetails ExportDetails)
        {
            IAmazonS3 client = null;
            try
            {
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.UploadingFile", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode), (int)LogType.Information);
                if (!string.IsNullOrEmpty(_globals.S3SecretKey) && !string.IsNullOrEmpty(_globals.S3AccessKey))
                {
                    client = new AmazonS3Client(_globals.S3AccessKey, _globals.S3SecretKey, RegionEndpoint.GetBySystemName(_globals.S3Region));
                }
                else
                {
                    client = new AmazonS3Client(RegionEndpoint.GetBySystemName(_globals.S3Region));
                }

                //Check S3 Bucket Exists or not
                S3Bucket objS3bk = new S3Bucket
                {
                    BucketName = _globals.S3Bucket
                };
                ListBucketsResponse response = await client.ListBucketsAsync();
                if (response.Buckets.Contains(objS3bk))
                {
                    PutBucketRequest request = new PutBucketRequest();
                    request.BucketName = _globals.S3Bucket;
                    await client.PutBucketAsync(request);
                }
                string Key = string.Empty;
                if (ExportDetails.CreateJobFolder)
                {                    
                    Key = string.IsNullOrEmpty(ExportDetails.ExportFolder) ? _globals.FileLocation + "/" + _globals.JobDirectory : _globals.FileLocation + "/" + _globals.JobDirectory + "/" + ExportDetails.ExportFolder;
                }
                else
                {
                    Key = string.IsNullOrEmpty(ExportDetails.ExportFolder) ? _globals.FileLocation : _globals.FileLocation + "/" + ExportDetails.ExportFolder;
                }
                PutObjectRequest objrequest = new PutObjectRequest()
                {
                    BucketName = _globals.S3Bucket,
                    Key = Key + "/" + ExportDetails.ExportFileName,
                };
                MemoryStream ms = new MemoryStream();
                using (FileStream file = new FileStream(filepath, FileMode.Open, FileAccess.Read))
                {
                    byte[] bytes = new byte[file.Length];
                    file.Read(bytes, 0, (int)file.Length);
                    ms.Write(bytes, 0, (int)file.Length);
                }
                objrequest.InputStream = ms;
                await client.PutObjectAsync(objrequest);
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.RegionFileUpload", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + _globals.S3Region + ". Location-" + objrequest.Key, (int)LogType.Information);
            }
            catch(Exception ex)
            {
                _globals.ExtractToolCompletionCodes.Add(SchedulerJobStatusCodes.CompletedWithErrors);
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.ExtractTool.S3DetailsIncorrect", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode) + ex.Message, (int)LogType.Error);                                
            }
            finally
            {
                if (client != null)
                {
                    client.Dispose();
                }
            }
            return 1;
        }

        public int InitiateS3(string filepath, ExportDetails ExportDetails)
        {
            return StoreFile(filepath, ExportDetails).Result;
        }
    }
}
