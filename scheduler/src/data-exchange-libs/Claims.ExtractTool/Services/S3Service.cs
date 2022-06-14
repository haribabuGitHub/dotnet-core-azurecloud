using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Claims.Common;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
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
        private async Task<int> StoreFile(string filepath)
        {
            //_logService.AddProcessLog("Uploading file to S3.", (int)LogType.Information);
            _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.UploadingFile", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode.ToString()), (int)LogType.Information);
            IAmazonS3 client;
            using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(_globals.S3Region)))
            {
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
                PutObjectRequest objrequest = new PutObjectRequest()
                {
                    BucketName = _globals.S3Bucket,
                    Key = _globals.FileLocation + "/" + _globals.OutputFileName,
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
                //_logService.AddProcessLog("File Uploaded to Region-"+ _globals.S3Region + ". Location-" + _globals.FileLocation + "/" + _globals.OutputFileName + ".", (int)LogType.Information);
                _logService.AddProcessLog(Globalization.GetString("Claims.Scheduler.Extracttools.RegionFileUpload", Convert.ToInt32(_globals.ClientId), _globals.LanguageCode.ToString()) + _globals.S3Region + ". Location-" + _globals.FileLocation + "/" + _globals.OutputFileName + ".", (int)LogType.Information);
                return 1;
            }
        }

        public int InitiateS3(string filepath)
        {
            return StoreFile(filepath).Result;
        }        
    }
}
