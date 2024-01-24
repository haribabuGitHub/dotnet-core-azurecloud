using Newtonsoft.Json;

namespace Utilities.Application.Models.DetailSummary
{

    /// <summary>
    /// Gets Summary List.
    /// </summary>
    public class DetailSummaryList : ViewModel
    {
        /// <summary>
        /// Gets or sets the DetailSummary.
        /// </summary>
        [JsonProperty("_embedded")]
        public DetailSummary Embedded { get; set; }
    }
}