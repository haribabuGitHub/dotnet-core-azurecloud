// <copyright file="UpdateRecentEvents.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// UpdateRecentEvents.
    /// </summary>
    public class UpdateRecentEvents
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecentEvents"/> class.
        /// </summary>
        public UpdateRecentEvents()
        {
            this.UserId = string.Empty;
            this.RecordId = string.Empty;
        }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public string UserId { get; set; }

        /// <summary>
        /// Gets or sets the record identifier.
        /// </summary>
        /// <value>
        /// The record identifier.
        /// </value>
        public string RecordId { get; set; }
    }
}
