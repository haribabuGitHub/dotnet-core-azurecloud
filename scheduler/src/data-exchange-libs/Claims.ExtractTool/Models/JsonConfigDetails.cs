using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class JsonConfigDetails
    {
        public string NodeName { get; set; }
        public bool IsList { get; set; }
        public List<ArrayRowIdentifierProperty> ArrayRowIdentifierProperties { get; set; }
        public string Parent { get; set; }
        public bool HasChildren { get; set; }
        public List<JsonConfigDetails> Children { get; set; }
    }
}
