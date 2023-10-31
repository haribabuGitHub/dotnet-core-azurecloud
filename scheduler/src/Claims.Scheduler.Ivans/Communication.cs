using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Communication
    {
        [JsonProperty("email")]
        public string? EmailAddress { get; set; }
        [JsonProperty("phone")]
        public List<Phone>? PhoneInfo { get; set; }
    }
}
