using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class RootNode
    {
        public string NodeName { get; set; }
        public bool IsList { get; set; }
        public List<ArrayRowIdentifierProperty> ArrayRowIdentifierProerties { get; set; }
        public List<JsonConfigDetails> RootChildren { get; set; }
    }
}
