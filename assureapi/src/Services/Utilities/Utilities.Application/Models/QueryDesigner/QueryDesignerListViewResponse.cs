using Newtonsoft.Json;

namespace Utilities.Application.Models.QueryDesigner
{
    public class QueryDesignerListViewResponse
    {

        /// <summary>
        /// Gets or sets Embedded SearchView List.
        /// </summary>
        [JsonProperty("_embedded")]
        public QueryDesignerListCategory Embedded { get; set; }


        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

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
