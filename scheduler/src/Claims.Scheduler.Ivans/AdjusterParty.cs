
using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class AdjusterParty
    {
        [JsonProperty("adjusterPartyInfo")]
        public AdjusterPartyInfo? AdjusterPartyInfo { get; set; }

        [JsonProperty("generalPartyInfo")]
        public GeneralPartyInfo? GeneralPartyInfo { get; set; }
    }
}
