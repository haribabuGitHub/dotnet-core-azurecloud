namespace Utilities.Application.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// ImportToolList.
    /// </summary>
    /// <typeparam name="T">Class Type.</typeparam>
    public class ImportToolList<T>
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public ImportToolRecords<T> Embedded { get; set; } = new ImportToolRecords<T>();
    }
}
