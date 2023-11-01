using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class APIMessageModel
    {
        public string Message { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public HttpResponseMessage Response { get; set; }
        public string BasePath { get; set; }
    }
}
