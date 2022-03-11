using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace ImportTool.Application.Models
{
    public class PostgreTables
    {
        public string APIRoute { get; set; }
        public string HttpVerb { get; set; }
        public List<Dictionary<string, string>> ReqParams { get; set; }
    }
}
