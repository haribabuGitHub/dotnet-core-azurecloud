using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.ExtractTool.Models
{
    public class ExtractToolResponse
    {
        public dynamic Response { get; set; }
        public List<string> ProcessLogs { get; set; }
        public List<string> ValidationLogs { get; set; }
    }
}
