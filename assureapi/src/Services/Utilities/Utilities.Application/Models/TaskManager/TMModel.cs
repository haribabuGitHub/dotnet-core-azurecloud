// <copyright file="TMModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Gets or sets the user view.
    /// </summary>
    /// <value>
    /// The user view.
    /// </value>
    public class TMModel
    {
        /// <summary>
        /// Gets or sets the Option set XML
        /// </summary>
        public string OptionSetXml { get; set; }

        /// <summary>
        /// Gets or sets the XML Settings to be saved in the RMA
        /// </summary>
        public string XmlSettingsName { get; set; }

        /// <summary>
        /// Gets or sets the option set ID for the current job
        /// </summary>
        public int OptionSetId { get; set; }

        /// <summary>
        /// Gets or sets the Task Manager XML
        /// </summary>
        public string TaskManagerXml { get; set; }

        /// <summary>
        /// Gets or sets the option set Name
        /// </summary>
        public string OptionSetName { get; set; }

        /// <summary>
        /// Gets or sets the module Name
        /// </summary>
        public string ModuleName { get; set; }
    }
}
