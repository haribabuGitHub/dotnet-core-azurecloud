using Microsoft.Extensions.Configuration;
namespace ClaimsUtilitiesQueryDesignerTestProject
{
   public static class QueryDesignerTestHelper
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
