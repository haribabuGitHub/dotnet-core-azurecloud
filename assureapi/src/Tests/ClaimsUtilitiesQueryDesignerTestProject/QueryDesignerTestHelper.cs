// <copyright file="QueryDesignerTestHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesQueryDesignerTestProject
{
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// The QueryDesignerTestHelper.
    /// </summary>
    public static class QueryDesignerTestHelper
    {
        /// <summary>
        /// The ConfigurationRoot.
        /// </summary>
        /// <param name="outputPath">The Output Path.</param>
        /// <param name="connectionString">The Connection string.</param>
        /// <returns>Configuration root object.</returns>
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
