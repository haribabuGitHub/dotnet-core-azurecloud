// <copyright file="WorkersCompTransMappingList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>



namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;

    /// <summary>
    /// JobFile class.
    /// </summary>
    public class JobFile
    {
        public JobFile()
        {
            this.JobId = default;
            this.FileName = string.Empty;
            this.FileContents = new byte[default];
            this.Reportbase64 = string.Empty;
        }

        /// <summary>
        /// Gets or sets the job identifier.
        /// </summary>
        /// <value>
        /// The job identifier.
        /// </value>
        public long JobId { get; set; }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the file contents.
        /// </summary>
        /// <value>
        /// The file contents.
        /// </value>
        [JsonIgnore]
        public byte[] FileContents { get; set; }

        /// <summary>
        /// Report Base 64 value.
        /// </summary>
        public string Reportbase64 { get; set; }
    }
}
