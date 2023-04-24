using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class Optionset
    {
        public string Identifier { get; set; }
        public string Module { get; set; }
        public string SubModule { get; set; }
        public List<FilterCriteria> FilterCriteria { get; set; }

        public DiarySettings DiarySettings { get; set; }
    }

    public class OptionSetCollection
    {
        public List<Optionset> OptionSetArray { get; set; }
    }

    public class DiarySettings
    {
        public bool SendDiaryNotifications { get; set; }
        public bool SendDiaryToAdjuster { get; set; }
    }
}
