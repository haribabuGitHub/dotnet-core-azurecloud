using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public class SearchResultModel
    {
        public int took { get; set; }
        public bool terminated_early { get; set; }
        public bool timed_out { get; set; }
        public Shards _shards { get; set; }
        public Hits hits { get; set; }
        public APIMessageModel APIMessageModel { get; set;}
    }

    public class Shards
    {
        public int total { get; set; }
        public int successful { get; set; }
        public int skipped { get; set; }
        public int failed { get; set; }
    }

    public class Total
    {
        public string value { get; set; }
        public string relation { get; set; }
    }

    public class Source
    {
        public string TableName { get; set; }
        public string DocumentFileName { get; set; }
        public string DocumentId { get; set; }
        public string RecordId { get; set; }
    }

    public class Highlight
    {
        public List<string> DocumentContent { get; set; }
    }

    public class Hit
    {
        public string _index { get; set; }
        public string _type { get; set; }
        public string _id { get; set; }
        public double _score { get; set; }
        public Source _source { get; set; }
        public List<object> sort { get; set; }
        public Highlight highlight { get; set; }
    }

    public class Hits
    {
        public object total { get; set; }
        public object max_score { get; set; }
        public List<Hit> hits { get; set; }
    }
}
