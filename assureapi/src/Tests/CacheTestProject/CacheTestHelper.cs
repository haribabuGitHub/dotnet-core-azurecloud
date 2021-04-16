namespace CacheTestProject
{
    using Microsoft.Extensions.Configuration;

    static class CacheTestHelper
    {
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath, string connectionString)
        {
            return new ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile(connectionString, optional: true)
                .Build();
        }
    }
}
