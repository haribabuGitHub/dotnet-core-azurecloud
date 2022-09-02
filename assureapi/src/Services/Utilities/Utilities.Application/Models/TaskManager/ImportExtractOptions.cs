// <copyright file="ImportExtractOptions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;

namespace Utilities.Application.Models.TaskManager
{
    // <summary>
    ///  ExtractToolOptions Class
    /// </summary>
    public class ImportExtractOptions : TMModel
    {
        /// <summary>
        /// Gets or sets the SubModule
        /// </summary>
        public string SubModule { get; set; }

        /// <summary>
        /// Gets or sets the ImportToolsOptionset
        /// </summary>
        public ImportToolsOptionset ImportToolsOptionset { get; set; }

        /// <summary>
        /// Gets or sets the ExtractToolOptionSetCollection
        /// </summary>
        public ExtractToolOptionSetCollection ExtractToolOptionSetCollection { get; set; }

    }
}
