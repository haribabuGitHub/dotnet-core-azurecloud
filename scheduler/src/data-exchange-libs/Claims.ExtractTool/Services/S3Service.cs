using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using System.IO;
using System.Threading.Tasks;

namespace Claims.ExtractTool.Services
{
    class S3Service :IS3Service
    {        
        private readonly Globals Globals;
        public S3Service(Globals globals)
        {            
            Globals = globals;
        }
        private async Task<int> StoreFile(string filepath)
        {
            IAmazonS3 client;
            using (client = new AmazonS3Client(RegionEndpoint.GetBySystemName(Globals.S3Region)))
            {
                //Check S3 Bucket Exists or not
                S3Bucket objS3bk = new S3Bucket
                {
                    BucketName = Globals.S3Bucket
                };
                ListBucketsResponse response = await client.ListBucketsAsync();
                if (response.Buckets.Contains(objS3bk))
                {
                    PutBucketRequest request = new PutBucketRequest();
                    request.BucketName = Globals.S3Bucket;
                    await client.PutBucketAsync(request);
                }
                PutObjectRequest objrequest = new PutObjectRequest()
                {
                    BucketName = Globals.S3Bucket,
                    Key = Globals.FileLocation + "/" + Globals.OutputFileName,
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
                return 1;
            }
        }

        public int InitiateS3(string filepath)
        {
            return StoreFile(filepath).Result;
        }        
    }
}
