using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class FilterCriteria
    {
        public FilterCriteria()
        {
            SearchFields = new List<SearchField>();
            DisplayFields = new List<DisplayField>();
            AdditionalSettings = new List<AdditionalSettings>();
        }

        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }
        public List<AdditionalSettings> AdditionalSettings { get; set; }
    }
}
