// <copyright file="JurisPreparerInfoTestHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesJurisPreparerInfoTestProject
{
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// The class JurisPreparerInfoTestHelper.
    /// </summary>
    public static class JurisPreparerInfoTestHelper
    {
        /// <summary>
        /// Get IConfiguration Root.
        /// </summary>
        /// <param name="outputPath">outputPath.</param>
        /// <returns>IConfigurationRoot.</returns>
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath)
        {
            return new ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile("sqlconnectionstring.json", optional: true)
                .Build();
        }
    }
}
