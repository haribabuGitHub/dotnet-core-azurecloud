using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimantParty
    {
        [JsonProperty("claimsPartyInfo")]
        public ClaimsPartyInfo? ClaimsPartyInfo { get; set; }
        [JsonProperty("generalPartyInfo")]
        public GeneralPartyInfo? GeneralPartyInfo { get; set; }
       
    }
}
