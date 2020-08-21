using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ClaimsAPI.Models
{
    public class DataSource
    {
        public int DataSourceId { get; set; }
        public string Name { get; set; }

        public bool IsSelected { get; set; }

        [JsonProperty("_links")]
        public Dictionary<string, LinkObject> Links { get; set; }
    }
}
