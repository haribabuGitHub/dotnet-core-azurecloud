using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class HeaderRecords
    {
        public bool IsGroupHeader { get; set; }
        public List<HeaderTrailerFields> HeaderFields { get; set; }
        public HeaderRecords()
        {
            IsGroupHeader = true;
        }
    }

    public class TrailerRecords
    {
        public List<HeaderTrailerFields> TrailerFields { get; set; }
    }

}
