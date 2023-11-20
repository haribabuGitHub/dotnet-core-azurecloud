using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class InputRequest
    {
        public string ElasticSearchURL { get; set; }
        public string LicenseType { get; set; }
        public string UserName { get; set; }
        public string SearchPwd { get; set; }
        public string IndexName { get; set; }
        public int ResultLimit { get; set; }
    }

    public class UploadDocument
    {
        public string DocumentId { get; set; }
        public string RecordId { get; set; }
        public string TableName { get; set; }
        public string DocumentFileName { get; set; }
        public string DocumentContent { get; set; }
        public string DocumentName { get; set; }
        public bool StrDocMetaData1 { get; set; }
        public string SystemName { get; set; }
        public string ContentType { get; set; }
        public List<int> ListDocMetaData1 { get; set; }
        public List<int> ListDocMetaData2 { get; set; }
        public bool DocumentExists { get; set; }
        public string DocumentSubject { get; set; }
    }
}
