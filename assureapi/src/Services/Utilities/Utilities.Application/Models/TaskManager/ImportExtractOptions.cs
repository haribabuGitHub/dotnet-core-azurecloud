// <copyright file="ImportExtractOptions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.ExtractTool.Models;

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
        public string ImportToolsOptionset { get; set; }

        /// <summary>
        /// Gets or sets the ExtractToolOptionSetCollection
        /// </summary> 

        public ExtractOptionSetCollection ExtractToolOptionSetCollection { get; set; }

        /// <summary>
        /// Gets or sets the Supplemntal User Config JSON
        /// </summary>
        public string SuppUserConfigJson { get; set; }

        /// <summary>
        /// Gets or Sets the DynamicSupplementals object from each module like PUS, DDS, HR interface that needs to save suppmental mapping in database.
        /// </summary>
        public DASupplementals DynamicSupplementals { get; set; }

        /// <summary>
        /// Gets or Sets the ProcessDynamicSupplementals.
        /// </summary>
        public bool ProcessDynamicSupplementals { get; set; } = false;

        /// <summary>
        /// Gets or Sets the DynamicSuppModuleId.
        /// </summary>
        public int DynamicSuppModuleId { get; set; }

    }
}
