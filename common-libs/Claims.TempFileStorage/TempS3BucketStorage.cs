// <copyright file="S3BucketStorage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Amazon.S3;
using Amazon.S3.Model;
using Amazon;
using Claims.Models;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;
using System;
using Amazon.S3.Transfer;
using System.Collections.Generic;
using Amazon.Runtime;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace Claims.TempFileStorage
{
    public class TempS3BucketStorage : ITempFileStorage
    {
        private readonly string S3Region;
        private readonly string S3SecretKey;
        private readonly string S3AccessKey;
        private readonly string S3Bucket;
        

        public TempS3BucketStorage(IConfiguration configuration)
        {
            S3Region = configuration.GetValue<string>("Region");
            S3SecretKey = configuration.GetValue<string>("AWSSecretKey");
            S3AccessKey = configuration.GetValue<string>("AWSAccessKey");
            S3Bucket = configuration.GetValue<string>("S3BucketForTempStorage");            
        }

        /// <summary>
        /// inserts the file chunk to the S3BucketStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to temp S3BucketStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse AddChunk(ChunkToUpload fileData, TempFileUploadConfig tempFileConfig)
        {
            bool result = UploadObjectAsync(fileData).Result;
            FileResponse response = new FileResponse
            {
                FileName = fileData.FileName,
                UploadId = fileData.UploadId,
                Success = result,
            };
            
            return response;            
        }

        /// <summary>
        /// inserts the file to the S3BucketStorage
        /// </summary>
        /// <param name="fileData">The filedata which needs to be added to temp S3BucketStorage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse Add(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {
            bool result = StoreFile(fileData, tempFileConfig).Result;
            FileResponse response = new FileResponse
            {
                FileName = fileData.FileName,
                Success = result,
            };
            return response;
        }

        /// <summary>
        /// merge all the chunks and create one file then inserts into the Temp Storage
        /// </summary>
        /// <param name="fileDetails">The filedata which needs to be added to Temp Storage</param>
        /// <param name="tempFileConfig">The tempFileConfig which needs to Connectionstring ,folder path </param>
        /// <returns>If the Insert is successful or not</returns>
        public FileResponse MergeChunks(UploadComplete fileDetails, TempFileUploadConfig tempFileConfig)
        {
            bool result = MultiPartUploadComplete(fileDetails).Result;
            FileResponse response = new FileResponse
            {
                FileName = fileDetails.FileName,
                Success = result,
            };
            return response;
        }

        public Guid GetUploadId(string FileName, TempFileUploadConfig tempFileConfig)
        {
            return Guid.NewGuid();
        }
        
        private async Task<bool> UploadObjectAsync(ChunkToUpload fileData)
        {
            AmazonS3Client s3Client = GetS3Client();
            string keyName = "temp/uploads/" + fileData.FileName;
            // Create list to store upload part responses.
            List<UploadPartResponse> uploadResponses = new List<UploadPartResponse>();

            try
            {
                UploadPartRequest uploadRequest = new UploadPartRequest
                {
                    BucketName = S3Bucket,
                    Key = keyName,
                    UploadId = fileData.UploadId,
                    PartNumber = 1,//fileData.ChunkNumber,
                    PartSize = fileData.ChunkSize,
                    InputStream = GetFileMemoryStrem(fileData.File)
                };

                // Track upload progress.
                uploadRequest.StreamTransferProgress +=
                    new EventHandler<StreamTransferProgressArgs>(UploadPartProgressEventCallback);

                // Upload a part and add the response to our list.
                uploadResponses.Add(await s3Client.UploadPartAsync(uploadRequest));

            }
            catch (Exception)
            {
                // Abort the upload.
                AbortMultipartUploadRequest abortMPURequest = new AbortMultipartUploadRequest
                {
                    BucketName = S3Bucket,
                    Key = keyName,
                    UploadId = fileData.UploadId
                };
                await s3Client.AbortMultipartUploadAsync(abortMPURequest);
                throw;
            }
            finally
            {
                if (s3Client != null)
                    s3Client.Dispose();
            }
            return true;
        }

        private async Task<bool> MultiPartUploadComplete(UploadComplete fileDetails)
        {
            AmazonS3Client s3Client = GetS3Client();
            string keyName = "temp/uploads/" + fileDetails.FileName;
            string uploadId = fileDetails.UploadId;
            try
            {
                List<PartETag> partTags = new List<PartETag>();
                // Setup to complete the upload.
                CompleteMultipartUploadRequest completeRequest = new CompleteMultipartUploadRequest
                {
                    BucketName = S3Bucket,
                    Key = keyName,
                    UploadId = uploadId
                };

                // We need to capture all upload part tags and send them back. For this we need to make changes at app side to capture all PartEtags. 
                // As per discssion with Deb, S3 multipart upload needs to be handled at app side only since we dont want to send load to API gateway
                // Client side multi part upload to S3 will consume the user's local bandwidh so we will not be stuck with  API gateway time limit or Lamda execution time limit for larger objects
                // since multi part will be moved to app side, we will only need single upload feature at API side. Giving it a pause to api side multipart uplaod for now.            
                // when ever we need to implement multipart at api side, we need to handle this completeRequest.AddPartETags(uploadResponses)

                // Complete the upload.                
                CompleteMultipartUploadResponse completeUploadResponse =
                    await s3Client.CompleteMultipartUploadAsync(completeRequest);
            }
            finally
            {
                if (s3Client != null)
                {
                    s3Client.Dispose();
                }
            }
            return true;
        }

        private void UploadPartProgressEventCallback(object sender, StreamTransferProgressArgs e)
        {
            // Process event. 
            Console.WriteLine("{0}/{1}", e.TransferredBytes, e.TotalBytes);
        }

        private AmazonS3Client GetS3Client()
        {
            AmazonS3Client client = null;

            try
            {
                if (!string.IsNullOrEmpty(S3SecretKey) && !string.IsNullOrEmpty(S3AccessKey))
                {
                    client = new AmazonS3Client(S3AccessKey, S3SecretKey, RegionEndpoint.GetBySystemName(S3Region));
                }
                else
                {
                    client = new AmazonS3Client(RegionEndpoint.GetBySystemName(S3Region));
                }

            }
            catch (Exception ex)
            {

            }

            return client;
        }

        private MemoryStream GetFileMemoryStrem(IFormFile fileData)
        {
            var memStream = new MemoryStream();
            fileData.CopyTo(memStream);
            return memStream;
        }

        private async Task<string> GenerateUploadId(string FileName)
        {
            AmazonS3Client s3Client = GetS3Client();
            try
            {
                string keyName = "uploads/" + FileName;

                // Setup information required to initiate the multipart upload.
                InitiateMultipartUploadRequest initiateRequest = new InitiateMultipartUploadRequest
                {
                    BucketName = S3Bucket,
                    Key = keyName
                };

                // Initiate the upload.
                InitiateMultipartUploadResponse initResponse =
                    await s3Client.InitiateMultipartUploadAsync(initiateRequest);
                return initResponse.UploadId;
            }
            finally
            {
                if (s3Client != null)
                {
                    s3Client.Dispose();
                }
            }
        }

        private async Task<bool> StoreFile(IFormFile fileData, TempFileUploadConfig tempFileConfig)
        {
            AmazonS3Client s3Client = GetS3Client();
            try
            {
                //Check S3 Bucket Exists or not
                S3Bucket objS3bk = new S3Bucket
                {
                    BucketName = S3Bucket
                };
                ListBucketsResponse response = await s3Client.ListBucketsAsync();
                if (response.Buckets.Contains(objS3bk))
                {
                    PutBucketRequest request = new PutBucketRequest();
                    request.BucketName = S3Bucket;
                    await s3Client.PutBucketAsync(request);
                }
                string Key = "uploads";
                PutObjectRequest objrequest = new PutObjectRequest()
                {
                    BucketName = S3Bucket,
                    Key = Key + "/" + fileData.FileName,
                };

                objrequest.InputStream = GetFileMemoryStrem(fileData);
                await s3Client.PutObjectAsync(objrequest);               
                return true;
            }
            finally
            {
                if (s3Client != null)
                {
                    s3Client.Dispose();
                }
            }
        }

        public FileDetail GetFile(string FileName, TempFileUploadConfig tempFileConfig)
        {
            throw new NotImplementedException();
        }
    }
}