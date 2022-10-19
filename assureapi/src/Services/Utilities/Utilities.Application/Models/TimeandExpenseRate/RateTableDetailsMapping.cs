using Newtonsoft.Json;

namespace Utilities.Application.Models.TimeandExpenseRate
{
    public class RateTableDetailsMapping
    {
        /// <summary>
        /// The list.
        /// </summary>
        [JsonProperty("_embedded")]
        public RateTableList Embedded { get; set; }

    }
}