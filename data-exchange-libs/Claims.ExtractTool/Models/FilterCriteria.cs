using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class FilterCriteria
    {
        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }
        public List<AdditionalSettings> AdditionalSettings { get; set; }
    }
}
