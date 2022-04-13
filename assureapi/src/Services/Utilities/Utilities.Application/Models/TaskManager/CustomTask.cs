// <copyright file="Tasks.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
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
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public Dictionary<string, string> CustomParameter { get; set; }
    }
}
