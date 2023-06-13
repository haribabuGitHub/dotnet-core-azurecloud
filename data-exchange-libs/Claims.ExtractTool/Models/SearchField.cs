using System.Collections.Generic;
using Claims.Models;
namespace Claims.ExtractTool.Models
{
    public class SearchField
    {
        public string StartCurrency { get; set; }
        public string EndCurrency { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Type { get; set; }
        public string SearchInputValue { get; set; }
        public List<CodeValue> CodeValues { get; set; }
        public string FieldLink { get; set; }
        public string Operation { get; set; }
        public string Text { get; set; }
        public string CodeList { get; set; }
        public string FieldDescription { get; set; }

        /// <summary>
        /// Gets or sets the SearchInputArray.
        /// </summary>        
        public List<SearchInputValues> SearchInputArray { get; set; }

        public string CodeTable { get; set; }
    }
}       
