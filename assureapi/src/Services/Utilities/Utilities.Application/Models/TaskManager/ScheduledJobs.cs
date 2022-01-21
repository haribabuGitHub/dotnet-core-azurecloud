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
    /// Scheduled Jobs class.
    /// </summary>
    public class ScheduledJobs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduledJobs"/> class.
        /// </summary>
        public ScheduledJobs()
        {
            this.Embedded = new ScheduledJobsList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public ScheduledJobsList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
