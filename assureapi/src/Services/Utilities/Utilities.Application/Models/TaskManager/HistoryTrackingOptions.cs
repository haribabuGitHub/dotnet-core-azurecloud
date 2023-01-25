// <copyright file="ReserveBalance.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// History tracking scheduler job parameters.
    /// </summary>
    public class HistoryTrackingOptions : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HistoryTrackingOptions"/> class.
        /// </summary>
        public HistoryTrackingOptions()
        {
            this.TaskManager = new TaskManagers();
            this.AdminPassword = string.Empty;
            this.AdminLogin = string.Empty;
        }

        /// <summary>
        /// Gets or sets the database admin user.
        /// </summary>
        /// <value>
        /// The admin user.
        /// </value>
        public string AdminLogin { get; set; }

        /// <summary>
        /// Gets or sets the database admin password.
        /// </summary>
        /// <value>
        /// The admin password.
        /// </value>
        public string AdminPassword { get; set; }

        /// <summary>
        /// Gets or sets the TaskManager.
        /// </summary>
        /// <value>
        /// The TaskManager.
        /// </value>
        public TaskManagers TaskManager { get; set; }

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }
    }
}
