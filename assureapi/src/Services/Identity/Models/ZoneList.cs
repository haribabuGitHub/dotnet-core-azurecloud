namespace ClaimsAPI.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    public class ZoneList
    {
        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        public List<Zone> Zones { get; set; }

    }
}
