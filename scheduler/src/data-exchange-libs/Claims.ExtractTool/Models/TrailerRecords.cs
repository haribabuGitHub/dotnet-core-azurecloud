using System.Collections.Generic;
namespace Claims.ExtractTool.Models
{
    public class TrailerRecords
    {
        public bool IsGroupTrailor { get; set; }
        public List<HeaderTrailerFields> TrailerFields { get; set; }
        public TrailerRecords()
        {
            IsGroupTrailor = true;
        }
    }
}
