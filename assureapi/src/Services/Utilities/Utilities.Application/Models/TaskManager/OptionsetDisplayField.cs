// <copyright file="OptionsetDisplayField.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// OptionsetDisplayField
    /// </summary>
    public class OptionsetDisplayField
    {
        /// <summary>
        /// Gets or sets the FieldLink
        /// </summary>
        public string FieldLink { get; set; }

        /// <summary>
        /// Gets or sets the FieldDescription
        /// </summary>
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the visible
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// Gets or sets the SendToSearchApi
        /// </summary>
        public bool SendToSearchApi { get; set; }
    }
}
