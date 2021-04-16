using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ClaimsAPI.Models
{
    public class ViewList
    {
        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        public List<View> Views { get; set; }

    }
}
