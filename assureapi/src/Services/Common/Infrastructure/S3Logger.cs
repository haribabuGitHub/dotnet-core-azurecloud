namespace Claims.CommonAPI.Infrastructure
{
    using System;
    using System.IO;
    using System.Text;
    using Amazon;
    using Amazon.S3;
    using Amazon.S3.Model;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Primitives;

    public class S3Logger : ILogger
    {
        private readonly IConfiguration config;
        private readonly IHttpContextAccessor httpContext;

        public S3Logger(IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            this.config = config;
            this.httpContext = httpContextAccessor;
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel == LogLevel.Critical || logLevel == LogLevel.Error;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (!this.IsEnabled(logLevel))
            {
                return;
            }

            if (httpContext.HttpContext is null)
            {
                return;
            }

            const string LOG_CATEGORY_BUSINESSLAYER = "BusinessLayer";
            httpContext.HttpContext.Request.Headers.TryGetValue("clientId", out StringValues encryptedClientId);
            string clientId= Claims.Security.Encryption.RMCryptography.DecryptString(encryptedClientId);

            string BUCKET_NAME = "rmas3bucket" + clientId;
            string sRegion = config.GetValue<string>("Region");
            string accessKey = config.GetValue<string>("AWSAccessKey");
            string secretKey = config.GetValue<string>("AWSSecretKey");
            using (IAmazonS3 client = new AmazonS3Client(accessKey, secretKey, RegionEndpoint.GetBySystemName(sRegion)))
            {
                try
                {
                    StringBuilder sbMessage = new StringBuilder();
                    sbMessage.AppendFormat("Timestamp: {0}", DateTime.Now);
                    sbMessage.AppendLine();
                    sbMessage.AppendFormat("Message: {0}", exception is null ? state.ToString() : exception?.Message);
                    sbMessage.AppendLine();
                    if (exception is object && !string.IsNullOrEmpty(exception.StackTrace))
                    {
                        sbMessage.Append("StackTrace: " + exception?.StackTrace);
                        sbMessage.AppendLine();
                    }

                    sbMessage.Append("EventId: " + eventId);
                    sbMessage.AppendLine();

                    byte[] file = Encoding.ASCII.GetBytes(Convert.ToString(sbMessage));
                    string sErrorlogKey = $"rmAErrorlog_ClaimsAPI{DateTime.Now:yyyyMMddhhmmss}";
                    IAsyncResult asyncResult;
                    PutObjectRequest request = new PutObjectRequest()
                    {
                        BucketName = BUCKET_NAME,
                        Key = @"Logs/ " + LOG_CATEGORY_BUSINESSLAYER + @"/" + sErrorlogKey + ".log",
                        ContentType = "application/octet-stream",
                        InputStream = new MemoryStream(file),
                    };

                    asyncResult = client.PutObjectAsync(request);
                }
                catch (AmazonS3Exception)
                {
                }
            }
        }
    }
}