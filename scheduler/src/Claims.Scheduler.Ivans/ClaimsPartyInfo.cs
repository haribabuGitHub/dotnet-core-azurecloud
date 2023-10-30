using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimsPartyInfo
    {
        [JsonProperty("claimsPartyReferenceNumber")]
        public string? ClaimsPartyReferenceNumber { get; set; }
        [JsonProperty("claimsPartyRoleCd")]
        public string? ClaimsPartyRoleCd { get; set; }
       
    }
}
