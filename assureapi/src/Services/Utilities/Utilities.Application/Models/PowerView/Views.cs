using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.PowerView
{
    /// <summary>
    /// Views class.
    /// </summary>
    public class Views
    {
        public Views()
        {
            Links = new NavigationLinks();
            Embedded = new ViewsList();
        }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public ViewsList Embedded { get; set; }

        /// <summary>
        /// The options object.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}