using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class ApiDetails
    {
        public string Description { get; set; }
        public string SearchCategory { get; set; }
        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }
    }
}
