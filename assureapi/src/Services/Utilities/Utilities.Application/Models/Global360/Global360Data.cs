namespace Utilities.Application.Models.Global360
{
    using Claims.Models;
    using Newtonsoft.Json;

    public class Global360Data
    {
        /// <summary>
        /// Gets or Sets the DefinitionId.
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or Sets the Value.
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class Global360DataResponse : Global360Data
    {
        /// <summary>
        /// Gets or Sets the Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
