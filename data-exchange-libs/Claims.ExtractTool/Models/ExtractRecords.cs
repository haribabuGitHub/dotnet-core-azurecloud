using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Claims.ExtractTool.Models
{
    public class ExtractRecord
    { 
        public string ExtractIdentifier { get; set; }
        public SearchDetails SearchAPIDetails { get; set; }             
        public List<SearchField> SearchFields { get; set; }
        public List<DisplayField> DisplayFields { get; set; }

    }

    public class SearchDetails
    {
        public string SearchCategory { get; set; }
        public string SearchName { get; set; }
        public string SortColumns { get; set; }

    }

    public class ExtractPatternDetails
    {
        public string ExtractPattern { get; set; }
        public string RelationKey { get; set; }     
        
        public string ParentIdentifier { get; set; }
    }
}
