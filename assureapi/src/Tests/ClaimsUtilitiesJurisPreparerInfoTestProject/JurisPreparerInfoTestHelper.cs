// <copyright file="ClaimsUtilitiesJurisPreparerInfoTestProjectHelper.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesJurisPreparerInfoTestProject
{
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

    /// <summary>
    /// The class JurisPreparerInfoTestHelper.
    /// </summary>
    public static class JurisPreparerInfoTestHelper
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
