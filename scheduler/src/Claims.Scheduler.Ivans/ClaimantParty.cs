using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimantParty
    {

        public ClaimsPartyInfo? ClaimsPartyInfo { get; set; }
        [JsonProperty("generalPartyInfo")]
        public GeneralPartyInfo? GeneralPartyInfo { get; set; }

        public ClaimantParty()
        {
            ClaimsPartyInfo objClaimsPartyInfo = new();
            this.ClaimsPartyInfo = objClaimsPartyInfo;
        }
    }
}
