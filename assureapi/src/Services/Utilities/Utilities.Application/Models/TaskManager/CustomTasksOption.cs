// <copyright company="DXC" file="CustomTasksOption.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using System.Collections.Generic;

    public class CustomTasksOption
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTasksOption"/> class.
        /// </summary>
        public CustomTasksOption()
        {
            this.Name = string.Empty;
            this.Description = string.Empty;
        }

        /// <summary>
        /// Gets or sets the Task TypeId.
        /// </summary>
        /// <value>
        /// The Task TypeId.
        /// </value>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the task.
        /// </summary>
        /// <value>
        /// The name of the task.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Links.
        /// </summary>
        /// <value>
        /// The Links.
        /// </value>
        public List<Link> Links { get; set; }
    }
}
