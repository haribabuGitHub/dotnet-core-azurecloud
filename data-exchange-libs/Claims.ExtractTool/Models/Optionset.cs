using System;
using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class ExtractOptionset
    {
        public ExtractOptionset()
        {
            optionSetExtractRecordsDetails = new List<OptionSetExtractRecordsDetails>();
        }
        public string Identifier { get; set; }
        public string Module { get; set; }
        public string SubModule { get; set; }
        public List<OptionSetExtractRecordsDetails> optionSetExtractRecordsDetails { get; set; }
        public DiarySettings DiarySettings { get; set; }
        public bool IgnoreSearchExecution { get; set; } = false;
        public int OptionSetId { get; set; }
        [Obsolete("This property is not more used in this class. It is kept for backward compatibility only.")]
        public List<FilterCriteria> FilterCriteria { get; set; }
    }

    public class ExtractOptionSetCollection
    {
        public ExtractOptionSetCollection()
        {
            OptionSetArray = new List<ExtractOptionset>();
        }
        public List<ExtractOptionset> OptionSetArray { get; set; }
    }

    public class OptionSetExtractRecordsDetails
    {
        public OptionSetExtractRecordsDetails()
        {
            FilterCriteria = new List<FilterCriteria>();
        }
        public string ExtractIdentifier { get; set; }
        public List<FilterCriteria> FilterCriteria { get; set; }
    }
}
