using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Payee
    {
        [JsonProperty("address")]
        public List<Address>? Address { get; set; }

        [JsonProperty("communication")]
        public Communication? Communication { get; set; }

        [JsonProperty("name")]
        public Name? Name { get; set; }
    }
}
