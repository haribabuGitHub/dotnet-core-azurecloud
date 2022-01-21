// <copyright file="CurrencyExchange.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// CurrencyExchange class.
    /// </summary>
    public class CurrencyExchange
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyExchange"/> class.
        /// </summary>
        public CurrencyExchange()
        {
            this.FileSource = string.Empty;
            this.FilePath = string.Empty;
            this.FileName = string.Empty;
            this.FTPServerName = string.Empty;
            this.FTPPort = string.Empty;
            this.FTPUserName = string.Empty;
            this.FTPPassword = string.Empty;
            this.FTPFilePath = string.Empty;
            this.FTPFileName = string.Empty;
        }

        /// <summary>
        /// Gets or sets the file source.
        /// </summary>
        /// <value>
        /// The file source.
        /// </value>
        public string FileSource { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        /// <value>
        /// The file path.
        /// </value>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the name of the FTP server.
        /// </summary>
        /// <value>
        /// The name of the FTP server.
        /// </value>
        public string FTPServerName { get; set; }

        /// <summary>
        /// Gets or sets the FTP port.
        /// </summary>
        /// <value>
        /// The FTP port.
        /// </value>
        public string FTPPort { get; set; }

        /// <summary>
        /// Gets or sets the name of the FTP user.
        /// </summary>
        /// <value>
        /// The name of the FTP user.
        /// </value>
        public string FTPUserName { get; set; }

        /// <summary>
        /// Gets or sets the FTP password.
        /// </summary>
        /// <value>
        /// The FTP password.
        /// </value>
        public string FTPPassword { get; set; }

        /// <summary>
        /// Gets or sets the FTP file path.
        /// </summary>
        /// <value>
        /// The FTP file path.
        /// </value>
        public string FTPFilePath { get; set; }

        /// <summary>
        /// Gets or sets the name of the FTP file.
        /// </summary>
        /// <value>
        /// The name of the FTP file.
        /// </value>
        public string FTPFileName { get; set; }
    }
}
