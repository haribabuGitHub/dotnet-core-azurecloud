using Microsoft.Extensions.Configuration;
namespace ClaimsUtilitiesLeavePlanTestProject
{
   public static class LeavePlanTestHelper
    {
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new System.ArgumentException("message", nameof(connectionString));
            }

            return new ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile("sqlconnectionstring.json", optional: true)
                .Build();
        }
    }
}
