using Claims.Models;
using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class OptionsetField
    {
        public string FieldLink { get; set; }
        public string SearchInputValue { get; set; }
        public string Key { get; set; }
        public string Operation { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public List<CodeValue> CodeValues { get; set; }        

    }
}
