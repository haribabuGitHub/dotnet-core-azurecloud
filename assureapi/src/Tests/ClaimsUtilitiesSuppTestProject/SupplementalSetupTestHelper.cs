// <copyright file="SupplementalSetupTestHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesSuppTestProject
{
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Supplemental setup test helper.
    /// </summary>
    public static class SupplementalSetupTestHelper
    {
        /// <summary>
        /// Configure root.
        /// </summary>
        /// <param name="outputPath">The output path.</param>
        /// <returns>Configuration root.</returns>
        public static IConfigurationRoot GetIConfigurationRoot(string outputPath)
        {
            return new ConfigurationBuilder()
                .SetBasePath(outputPath)
                .AddJsonFile("sqlconnectionstring.json", optional: true)
                .Build();
        }
    }
}