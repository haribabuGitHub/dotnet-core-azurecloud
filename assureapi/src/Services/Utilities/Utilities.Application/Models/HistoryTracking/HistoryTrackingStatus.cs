namespace Utilities.Application.Models
{
    using Newtonsoft.Json;

    public class HistoryTrackingStatus
    {
        public HistoryTrackingStatus()
        {
            this.Options = new Options();
        }
        /// <summary>
        /// History enable flag.
        /// </summary>
        [JsonProperty("HistoryEnableFlag")]
        public bool HistoryEnableFlag { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }
}
