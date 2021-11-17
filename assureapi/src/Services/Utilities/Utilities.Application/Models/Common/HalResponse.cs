

namespace Utilities.Application.Models.Common
{
    using Claims.Models;
    using Newtonsoft.Json;
    public class HalResponse<T>
    {
        public HalResponse()
        {
            this.Links = new NavigationLinks();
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
        public T Embedded { get; set; }
    }
}
