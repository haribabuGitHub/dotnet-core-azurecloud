using Microsoft.Extensions.Configuration;
namespace ClaimsUtilitiesSuppTestProject
{
   public static class SupplementalSetupTestHelper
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
