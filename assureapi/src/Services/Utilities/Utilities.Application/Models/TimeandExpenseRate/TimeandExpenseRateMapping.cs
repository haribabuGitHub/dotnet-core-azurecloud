using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.TimeandExpenseRate
{
    public class TimeandExpenseRateMapping
    {
        /// <summary>
        /// The exchangeratesetup list.
        /// </summary>
        [JsonProperty("_embedded")]
        public TimeandExpenseRateList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}