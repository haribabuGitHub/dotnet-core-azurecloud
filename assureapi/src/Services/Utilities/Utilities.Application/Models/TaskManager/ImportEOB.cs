// <copyright file="ImportPackage.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;

    /// <summary>
    /// Import EOB model class.
    /// </summary>
    public class ImportEOB
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImportEOB"/> class.
        /// </summary>
        public ImportEOB()
        {
            this.Parameters = string.Empty;
            this.Arguments = string.Empty;
            this.Base64Content = string.Empty;
            this.FileName = string.Empty;
        }

        /// <summary>
        /// Gets or sets the content of the base64.
        /// </summary>
        /// <value>
        /// The content of the base64.
        /// </value>
        public string Base64Content { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }
    }
}
