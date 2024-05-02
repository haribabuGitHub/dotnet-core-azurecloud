using Claims.ImportExtract.Models;
using System.Collections.Generic;
using System.Net;

namespace Claims.ExtractTool.Models
{
    public class ExtractToolResponse
    {
        public dynamic Response { get; set; }
        public List<string> ProcessLogs { get; set; }
        public Dictionary<string, List<string>> ValidationLogs { get; set; }
        public Dictionary<string, List<string>> InformationLogs { get; set; }
        public SchedulerJobStatusCodes CompletionCode { get; set; }
        public HttpStatusCode HttpResponseStatus { get; set; }

    }
}
