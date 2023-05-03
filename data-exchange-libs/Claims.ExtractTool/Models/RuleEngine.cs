using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class RuleEngine
    {
        public dynamic ResultList { get; set; }
        public dynamic InputObject { get; set; }
        public dynamic HeaderObject { get; set; }
        public dynamic TrailerObject { get; set; }
        public dynamic OptionSet { get; set; }
        public Dictionary<string, List<string>> Errors { get; set; }
        public dynamic tmpRuleEngineObject { get; set; }
        public dynamic Mapping { get; set; }
    }
}
