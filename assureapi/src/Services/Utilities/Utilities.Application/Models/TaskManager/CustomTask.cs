// <copyright file="Tasks.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class CustomTask : ViewModel
    {
        public CustomTask()
        {
            this.TaskManager = new TaskManagers();
            this.CustomParameter = new Dictionary<string, string>();
        }

        public TaskManagers TaskManager { get; set; }

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public Dictionary<string, string> CustomParameter { get; set; }

        /// <summary>
        /// Gets or sets the HalLinks.
        /// </summary>
        /// <value>
        /// The HalLinks.
        /// </value>
        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();
    }
}
