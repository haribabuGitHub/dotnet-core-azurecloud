using Claims.Models;
using Newtonsoft.Json;

namespace Search.API.Models
{

    public class SearchResult
    {
        [JsonProperty("_embedded")]
        public Results SearchResults { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

    }

    /// <summary>
    /// Model to fetch the results of a particular search
    /// </summary>
    public class Results
    {
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public dynamic List { get; set; }

        /// <summary>
        /// Gets or sets the additional parameters.
        /// </summary>
        /// <value>
        /// The additional parameters.
        /// </value>
        public SearchAdditionalParameters AdditionalParams { get; set; }
    }
}
