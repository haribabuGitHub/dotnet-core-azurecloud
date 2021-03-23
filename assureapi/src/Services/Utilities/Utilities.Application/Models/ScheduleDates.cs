// <copyright file="ScheduleDates.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Schedule Dates.
    /// </summary>
    public class ScheduleDates
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduleDates"/> class.
        /// </summary>
        public ScheduleDates()
        {
            this.Embedded = new ScheduleDateList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public ScheduleDateList Embedded { get; set; }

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
