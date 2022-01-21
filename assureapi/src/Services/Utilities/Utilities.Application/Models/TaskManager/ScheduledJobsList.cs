// <copyright company="DXC" file="ScheduledJob.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Scheduled JobsList class.
    /// </summary>
    public class ScheduledJobsList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduledJobsList"/> class.
        /// </summary>
        public ScheduledJobsList()
        {
            this.Jobs = new List<Option>();
        }

        /// <summary>
        /// Gets or sets the jobs.
        /// </summary>
        /// <value>
        /// The jobs.
        /// </value>
        public List<Option> Jobs { get; set; }
    }
}
