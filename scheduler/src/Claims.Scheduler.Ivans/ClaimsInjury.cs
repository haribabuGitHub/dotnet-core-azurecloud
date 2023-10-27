using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimsInjury
    {
        [JsonProperty("bodyPartCd")]
        public string? BodyPartCd { get; set; }
        [JsonProperty("injuryNatureCd")]
        public string? InjuryNatureCd { get; set; }

    }
}
