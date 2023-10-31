using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Producer
    {
        [JsonProperty("contractcode")]
        public string? ContractCode { get; set; }

    }
}
