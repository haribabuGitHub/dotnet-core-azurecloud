using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class CreateIndexErrorModel
    {
        public Error error { get; set; }
        public int status { get; set; }
    }
    public class RootCause
    {
        public string type { get; set; }
        public string reason { get; set; }
        public string index_uuid { get; set; }
        public string index { get; set; }
    }
    public class Error
    {
        public List<RootCause> root_cause { get; set; }
        public string type { get; set; }
        public string reason { get; set; }
        public string index_uuid { get; set; }
        public string index { get; set; }
    }   
}
