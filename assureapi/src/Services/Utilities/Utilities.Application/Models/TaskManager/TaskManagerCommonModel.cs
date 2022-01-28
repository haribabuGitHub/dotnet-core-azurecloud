// <copyright file="TaskManagerCommonModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// TaskManager CommonModel class.
    /// </summary>
    public class TaskManagerCommonModel
    {
        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>
        /// The option set view.
        /// </value>
        public dynamic View { get; set; }

        public TaskManagers TaskManager { get; set; }

        [JsonProperty(PropertyName = "_links")]
        public Dictionary<string, LinkObject> HalLinks { get; set; } = new Dictionary<string, LinkObject>();

        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
