using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class ClaimAddress
    {

        [JsonProperty("addr1")]
        public string? Addr1 { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("postalcd")]
        public string? PostalCd { get; set; }

        [JsonProperty("stateprovcd")]
        public string? State { get; set; }

        [JsonProperty("country")]
        public string? Country { get; set; }
    }
}


