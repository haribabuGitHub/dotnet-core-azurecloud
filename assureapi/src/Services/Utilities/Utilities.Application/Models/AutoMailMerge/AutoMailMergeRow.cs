using Newtonsoft.Json;

namespace Utilities.Application.Models.AutoMailMerge
{
    public class AutoMailMergeListResponse
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [JsonProperty("_embedded")]
        public AutoMailMergeList Listrow { get; set; }

        /// <summary>
		/// Gets or sets link options.
		/// </summary>
		[JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>
        /// get or set no of records.
        /// </summary>
        public int Count { get; set; }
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
