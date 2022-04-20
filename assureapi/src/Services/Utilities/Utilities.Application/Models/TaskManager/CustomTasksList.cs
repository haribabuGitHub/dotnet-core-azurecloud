// <copyright company="DXC" file="CustomTasksList.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Scheduled JobsList class.
    /// </summary>
    public class CustomTasksList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTasksList"/> class.
        /// </summary>
        public CustomTasksList()
        {
            this.CustomTasks = new List<CustomTasksOption>();
        }

        /// <summary>
        /// Gets or sets the CustomTasks.
        /// </summary>
        /// <value>
        /// The CustomTasks.
        /// </value>
        public List<CustomTasksOption> CustomTasks { get; set; }
    }
}
