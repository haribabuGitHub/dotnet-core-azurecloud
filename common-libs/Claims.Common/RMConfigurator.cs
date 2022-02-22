// <copyright file="RMConfigurator.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Common
{
    using System.IO;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Manages configuration file settings
    /// required for file server storage paths
    /// </summary>
    public class RMConfigurator
    {
        /// <summary>
        /// Base Path in AppSetting file
        /// </summary>
        private const string BASE_PATH_NODE_NAME = "BasePath";

        private readonly IConfiguration localConfig;

        /// <summary>
        /// Static Constructor.
        /// Initialization to collect base path from AppSettings file
        /// </summary>
        public RMConfigurator(IConfiguration configJson)
        {
            localConfig = configJson;
            LoadFile();
        }

        #region Public Path properties

        /// <summary>
        /// Gets the base installation path for the application
        /// utilized throughout the Riskmaster.config file
        /// </summary>
        public string BasePath { get; private set; }

        /// <summary>
        /// Gets the appfiles path for the application
        /// utilized throughout the Riskmaster.config file
        /// </summary>
        public string AppFilesPath { get; private set; }

        /// <summary>
        /// Gets the userdata path for the application
        /// utilized throughout the Riskmaster.config file
        /// </summary>
        public string UserDataPath { get; private set; }

        /// <summary>
        /// Gets the temporary files path for the application
        /// utilized throughout the Riskmaster.config file
        /// </summary>
        public string TempPath { get; private set; }

        #endregion

        #region
        /// <summary>
        /// Combines a specified base path with a file path to get the resultant
        /// file system path
        /// </summary>
        /// <param name="strBasePath">string containing the base directory path</param>
        /// <param name="strAppendPath">string containing the ending path to a file or directory</param>
        /// <returns>string containing the full path to a file or directory</returns>
        public static string CombineFilePath(string strBasePath, string strAppendPath)
        {
            return Path.Combine(strBasePath, strAppendPath);
        }

        /// <summary>
        /// Reads base path from appsetting file. 
        /// And from that base path it will assign the directory path for appfiles, userData and temp        
        /// </summary>
        private void LoadFile()
        {
            BasePath = localConfig.GetValue<string>(BASE_PATH_NODE_NAME);
            AppFilesPath = Path.Combine(BasePath, "appfiles");
            UserDataPath = Path.Combine(BasePath, "userdata");
            TempPath = Path.Combine(BasePath, "temp");
        }
        #endregion
    }
}