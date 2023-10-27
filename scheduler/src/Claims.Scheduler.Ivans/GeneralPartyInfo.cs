

using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class GeneralPartyInfo
    {
        [JsonProperty("commercialname")]
        public string? CommercialName { get; set; }
        [JsonProperty("address")]
        public Address? Address { get; set; }
        [JsonProperty("communication")]
        public Communication? Communication { get; set; }
         
    }
}
