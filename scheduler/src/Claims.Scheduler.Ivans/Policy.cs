using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Policy
    {
        [JsonProperty("broadLOBCd")]
        public string? BroadLOBCd { get; set; }

        [JsonProperty("effectiveDt")]
        public string? EffectiveDt { get; set; }

        [JsonProperty("expirationDt")]
        public string? ExpirationDt { get; set; }

        [JsonProperty("lobCd")]
        public string? LobCd { get; set; }

        [JsonProperty("naicCd")]
        public string? NaicCd { get; set; }

        [JsonProperty("policyNumber")]
        public string? PolicyNumber { get; set; }
    }
}
