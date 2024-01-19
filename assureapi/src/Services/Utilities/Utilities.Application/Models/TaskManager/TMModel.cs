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
        /// Gets or sets the Option set JSON
        /// </summary>
        public string OptionSetJson { get; set; }

        /// <summary>
        /// Gets or sets the ConfigJson
        /// </summary>
        public string ConfigJson { get; set; }

        /// <summary>
        /// Gets or sets the Supp ConfigJson
        /// </summary>
        public string SuppConfigJson { get; set; }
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

        /// <summary>
        /// Gets or sets the Config Id
        /// </summary>
        public int ConfigId { get; set; }

        /// <summary>
        /// Gets or sets the Config Name
        /// </summary>
        public string ConfigName { get; set; }

        /// <summary>
        /// Gets or sets the TaskTypeId
        /// </summary>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or sets the SubTaskTypeId
        /// </summary>
        public int SubTaskTypeId { get; set; }

        /// <summary>
        /// Gets or Sets SubTaskNameId
        /// </summary>
        public string SubTaskNameId { get; set; }

        /// <summary>
        /// Gets or Sets ConfigUserId
        /// </summary>
        public int ConfigUserId { get; set; }

        /// <summary>
        /// Gets or Sets UploadId
        /// </summary>
        public string UploadId { get; set; }


        /// <summary>
        /// Gets or Sets ReadFileFromConfiguredPath
        /// </summary>
        public bool ReadFileFromConfiguredPath { get; set; }

        /// <summary>
        /// Gets or Sets UploadId
        /// </summary>
        public string ImportFileName { get; set; }
    }
}
