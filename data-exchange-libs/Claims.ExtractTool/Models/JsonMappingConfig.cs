using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class JsonMappingConfig
    {
        public Dictionary<string, Dictionary<string, JsonConfigDetails>> JsonConfig { get; set; }
    }
}
