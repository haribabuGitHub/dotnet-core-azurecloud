using Newtonsoft.Json;

namespace Claims.Scheduler.Ivans
{
    internal class Phone
    {

        [JsonProperty("phone")]
        public string? PhoneNumber { get; set; }

        [JsonProperty("phonetype")]
        public string? PhoneType { get; set; }
    }
}
