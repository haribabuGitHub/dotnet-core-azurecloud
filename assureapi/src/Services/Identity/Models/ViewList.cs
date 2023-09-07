namespace ClaimsAPI.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    public class ViewList
    {
        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }

        public List<View> Views { get; set; }

        public string SystemDate { get; set; }

    }
}
