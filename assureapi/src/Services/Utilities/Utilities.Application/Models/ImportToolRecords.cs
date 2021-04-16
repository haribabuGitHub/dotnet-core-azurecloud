namespace Utilities.Application.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// ImportToolRecords.
    /// </summary>
    /// <typeparam name="T">Class Type.</typeparam>
    public class ImportToolRecords<T>
    {
        /// <summary>
        /// Gets or sets Records.
        /// </summary>
        public List<T> Records { get; set; }

        /// <summary>
        /// Gets or sets the options.
        /// </summary>
        /// <value>
        /// The errors.
        /// </value>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}
