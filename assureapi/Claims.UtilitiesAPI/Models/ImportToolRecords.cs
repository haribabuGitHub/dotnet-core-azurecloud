namespace Claims.UtilitiesAPI.Models
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// ImportToolRecords.
    /// </summary>
    public class ImportToolRecords
    {
        /// <summary>
        /// Gets or sets Records.
        /// </summary>
        public List<ImportTool> Records { get; set; }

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
