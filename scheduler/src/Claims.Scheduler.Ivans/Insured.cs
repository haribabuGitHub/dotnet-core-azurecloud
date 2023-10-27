
using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Insured
    {
        [JsonProperty("commercialname")]
        public string? CommercialName { get; set; }
        [JsonProperty("address")]
        public Address ? Address { get; set; }
    }
}
