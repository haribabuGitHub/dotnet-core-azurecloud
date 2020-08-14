// <copyright file="GlobalResources.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// GlobalResources model class.
    /// </summary>
    public class GlobalResources
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalResources"/> class.
        /// </summary>
        public GlobalResources()
        {
            this.ToolbarTooltip = new Dictionary<string, string>();
            this.InlineMessages = new Dictionary<string, string>();
            this.AlertMessages = new Dictionary<string, string>();
            this.ErrorMessages = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the toolbar tooltip.
        /// </summary>
        /// <value>
        /// The toolbar tooltip.
        /// </value>
        public Dictionary<string, string> ToolbarTooltip { get; set; }

        /// <summary>
        /// Gets or sets the inline messages.
        /// </summary>
        /// <value>
        /// The inline messages.
        /// </value>
        public Dictionary<string, string> InlineMessages { get; set; }

        /// <summary>
        /// Gets or sets the alert messages.
        /// </summary>
        /// <value>
        /// The alert messages.
        /// </value>
        public Dictionary<string, string> AlertMessages { get; set; }

        /// <summary>
        /// Gets or sets the error messages.
        /// </summary>
        /// <value>
        /// The error messages.
        /// </value>
        public Dictionary<string, string> ErrorMessages { get; set; }
    }

    public class ResourcesModel
    {
        /// <summary>
        /// Gets or sets the toolbar tooltip.
        /// </summary>
        /// <value>
        /// The toolbar tooltip.
        /// </value>
        public string ResourceType { get; set; }

        /// <summary>
        /// Gets or sets the inline messages.
        /// </summary>
        /// <value>
        /// The inline messages.
        /// </value>
        public string ResourceKey { get; set; }

        /// <summary>
        /// Gets or sets the alert messages.
        /// </summary>
        /// <value>
        /// The alert messages.
        /// </value>
        public string ResourceValue { get; set; }
    }
}
