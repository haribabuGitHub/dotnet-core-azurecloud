using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{   
    public class Optionset
    {
        public string Module { get; set; }
        public string SubModule { get; set; }
        public List<FilterCriteria> FilterCriteria { get; set; }
    }
    
    public class FilterCriteria
    {        
        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }
        public List<AdditionalSettings> AdditionalSettings { get; set; }
    }
    
}
