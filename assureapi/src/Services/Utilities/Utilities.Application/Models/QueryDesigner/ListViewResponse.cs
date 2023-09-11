using Newtonsoft.Json;

namespace Utilities.Application.Models.QueryDesigner
{
    public  class ListViewResponse
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [JsonProperty("_embedded")]
        public SearchItem Listrow { get; set; }

        /// <summary>
		/// Gets or sets link options.
		/// </summary>
		[JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>
        /// get or set no of records.
        /// </summary>
        public int Count { get; set; }
    }
}
