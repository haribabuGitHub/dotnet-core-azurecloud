using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ClaimsAPI.Models
{
    public class ZoneList
    {
        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        public List<Zone> Zones { get; set; }

    }
}
