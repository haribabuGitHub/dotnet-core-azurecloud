namespace Utilities.Application.Models.Global360
{
    using Claims.Models;
    using Newtonsoft.Json;

    public class Response<T>
    {
        /// <summary>
        /// Gets or sets the Embedded.
        /// </summary>
        /// <value>
        /// The Embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public T Embedded { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
