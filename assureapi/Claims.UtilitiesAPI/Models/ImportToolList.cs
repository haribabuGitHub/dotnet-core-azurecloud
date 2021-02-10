namespace Claims.UtilitiesAPI.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// ImportToolList.
    /// </summary>
    public class ImportToolList
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public ImportToolRecords Embedded { get; set; } = new ImportToolRecords();
    }
}
