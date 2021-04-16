namespace Utilities.Application.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Script Discover List.
    /// </summary>
    public class ScriptModelDiscoverList
    {
        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Error Message.
        /// </summary>
        public List<APIMessage> Errors { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public Properties Embedded { get; set; }
    }
}
