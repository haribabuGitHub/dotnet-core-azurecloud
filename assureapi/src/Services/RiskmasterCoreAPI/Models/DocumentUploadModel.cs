using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class DocumentUploadModel
    {
        public string Id { get; set; }
        public string data { get; set; }
        public string content { get; set; }
        public string title { get; set; }
        public string date { get; set; }
        public string language { get; set; }
        public string keywords { get; set; }
        public string claimId { get; set; }
        public string eventId { get; set; }
        public string policyId { get; set; }
    }
}
