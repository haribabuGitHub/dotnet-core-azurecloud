using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class AdjusterPartyInfo
    {
        [JsonProperty("adjusterId")]
        public string? AdjusterId { get; set; }

    }
}
