// <copyright file="Tasks.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// Tasks class.
    /// </summary>
    public class Tasks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Tasks"/> class.
        /// </summary>
        public Tasks()
        {
            this.TaskId = default;
            this.TaskName = string.Empty;
            this.Arguments = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the Task Manager XML
        /// </summary>
        public string TaskManagerXml { get; set; }

        /// <summary>
        /// Gets or sets the task id.
        /// </summary>
        /// <value>
        /// The task id.
        /// </value>
        public int TaskId { get; set; }

        /// <summary>
        /// Gets or sets the task name.
        /// </summary>
        /// <value>
        /// The task name.
        /// </value>
        public string TaskName { get; set; }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public Dictionary<string, string> Arguments { get; set; }

        /// <summary>
        /// Gets or sets the Custom Task Type.
        /// </summary>
        public Codes CustomTaskType { get; set; } = new Codes();
    }
}
