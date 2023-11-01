using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class ElasticSearchInputRequest
    {
        public int IntDocMetaData1 { get; set; }
        public string SystemName { get; set; }
        public string ContentType { get; set; }
        public int IntDocMetaData2 { get; set; }
        public string SearchKeyword { get; set; }
        public string StrDocMetaData1 { get; set; }
    }
}
