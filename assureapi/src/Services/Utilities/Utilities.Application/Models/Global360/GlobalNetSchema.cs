using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.Global360
{
    public class GlobalNetSchema
    {
        [JsonProperty("properties")]
        public SchemaProperties SchemaProperties { get; set; }
    }

    public class SchemaProperties
    {
        public GlobalNetItemObject Contacts { get; set; }

        public GlobalNetItemObject Addresses { get; set; }
    }

    public class GlobalNetItemObject
    {
        public List<GlobalNetItemDetails> Items { get; set; }
    }
    public class GlobalNetItemDetails
    {
        public string Title { get; set; }
    }
}
