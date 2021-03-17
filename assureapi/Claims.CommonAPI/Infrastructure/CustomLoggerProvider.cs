namespace Claims.CommonAPI.Infrastructure
{
    using System.Collections.Concurrent;
    using Claims.Models;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Framework = Microsoft.Extensions.Logging;

    public class CustomLoggerProvider : Framework.ILoggerProvider
    {
        private readonly IConfiguration configuration;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IConnectionStringProvider stringProvider;
        private readonly ConcurrentDictionary<string, Framework.ILogger> loggers = new ConcurrentDictionary<string, Framework.ILogger>();
        
        public CustomLoggerProvider(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            this.configuration = configuration;
            this.httpContextAccessor = httpContextAccessor;
        }

        public Framework.ILogger CreateLogger(string categoryName)
        {
            return loggers.GetOrAdd(categoryName, name => new S3Logger(this.configuration, this.httpContextAccessor));
        }

        public void Dispose()
        {
            loggers.Clear();
        }
    }
}