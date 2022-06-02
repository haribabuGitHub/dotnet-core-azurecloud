// <copyright company="DXC" file="TaskManagerOption.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
using System.Collections.Generic;

namespace Utilities.Application.Models.TaskManager
{
    public class TaskOccurrence
    {

        public TaskOccurrence()
        {
            this.OccurrenceList = new List<TaskType>();
        }
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string  CronDescription { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public List<TaskType> OccurrenceList { get; set; }
    }
}
