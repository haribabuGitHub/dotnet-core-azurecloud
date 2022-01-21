// <copyright file="ImportToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;

    /// <summary>
    /// ImportToolsMainTab.
    /// </summary>
    public class ImportToolsMainTab
    {
        /// <summary>
        /// Gets or sets the name of the optionset.
        /// </summary>
        /// <value>
        /// The name of the optionset.
        /// </value>
        public string OptionsetName { get; set; }


        /// <summary>
        /// Gets or sets the type of the import task.
        /// </summary>
        /// <value>
        /// The type of the import task.
        /// </value>
        public Codes ImportTaskType { get; set; }


        /// <summary>
        /// Gets or sets the mode.
        /// </summary>
        /// <value>
        /// The mode.
        /// </value>
        public string Mode { get; set; }


        /// <summary>
        /// Gets or sets the file format.
        /// </summary>
        /// <value>
        /// The file format.
        /// </value>
        public Codes FileFormat { get; set; }

        /// <summary>
        /// Gets or sets the type of the import.
        /// </summary>
        /// <value>
        /// The type of the import.
        /// </value>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [allow parallel processing].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [allow parallel processing]; otherwise, <c>false</c>.
        /// </value>
        public bool AllowParallelProcessing { get; set; }
    }
}