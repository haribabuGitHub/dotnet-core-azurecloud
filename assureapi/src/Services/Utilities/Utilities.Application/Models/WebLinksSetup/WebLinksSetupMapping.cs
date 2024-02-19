using Newtonsoft.Json;

namespace Utilities.Application.Models
{
    public class WebLinksSetupMapping
    {
        /// <summary>
        /// The exchangeratesetup list.
        /// </summary>
        [JsonProperty("_embedded")]
        public WebLinksSetupList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public Claims.Models.NavigationLinks Links { get; set; }

    }
}