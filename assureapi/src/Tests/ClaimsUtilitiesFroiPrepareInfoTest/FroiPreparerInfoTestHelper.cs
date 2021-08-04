// <copyright file="FroiPreparerInfoTestHelper.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesFroiPrepareInfoTestProject
{
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Froi Preparer InfoTest Helper.
    /// </summary>
    public static class FroiPreparerInfoTestHelper
    {
        /// <summary>
        ///  Get IConfiguration Root.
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
