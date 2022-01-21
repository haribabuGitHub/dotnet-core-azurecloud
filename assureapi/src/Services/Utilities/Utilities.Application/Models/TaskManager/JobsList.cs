// <copyright company="DXC" file="Jobs.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    public class JobsList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobsList"/> class.
        /// </summary>
        public JobsList()
        {
            this.Jobs = new List<JobOption>();
        }

        /// <summary>
        /// Gets or sets the jobs.
        /// </summary>
        /// <value>
        /// The jobs.
        /// </value>
        public List<JobOption> Jobs { get; set; }
    }
}
