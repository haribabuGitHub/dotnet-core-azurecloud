using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class ExtractToolResponse
    {
        public dynamic Response { get; set; }
        public List<string> ProcessLogs { get; set; }
        //public List<string> ValidationLogs { get; set; }
        public Dictionary<string, List<string>> ValidationLogs { get; set; }
    }
}
