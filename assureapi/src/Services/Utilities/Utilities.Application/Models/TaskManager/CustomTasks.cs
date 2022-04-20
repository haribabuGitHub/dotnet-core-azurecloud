// <copyright company="DXC" file="CustomTasks.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Custom Tasks class.
    /// </summary>
    public class CustomTasks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTasks"/> class.
        /// </summary>
        public CustomTasks()
        {
            this.Embedded = new CustomTasksList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public CustomTasksList Embedded { get; set; }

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
