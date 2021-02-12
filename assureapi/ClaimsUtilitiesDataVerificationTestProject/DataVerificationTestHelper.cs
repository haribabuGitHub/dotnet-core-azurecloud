using System;
using Microsoft.Extensions.Configuration;

namespace ClaimsUtilitiesDataVerificationTestProject
{
    public static class DataVerificationTestHelper
    {
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath, string connectionString)
        {
            return new ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile("sqlconnectionstring.json", optional: true)
                .Build();
        }
    }
}
