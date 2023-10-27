using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimsPartyInfo
    {
        [JsonProperty("claimsPartyReferenceNumber")]
        public string? ClaimsPartyReferenceNumber { get; set; }
        [JsonProperty("claimsPartyRoleCd")]
        public string? ClaimsPartyRoleCd { get; set; }

        public ClaimsPartyInfo() 
        {
            this.ClaimsPartyReferenceNumber = "CLM-00000011_Claimant-1055709884-2058705279";
            this.ClaimsPartyRoleCd = "CLM";
            
        }
    }
}
