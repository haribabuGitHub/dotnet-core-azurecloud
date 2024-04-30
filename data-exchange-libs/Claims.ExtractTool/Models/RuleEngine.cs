using System;
using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class RuleEngine
    {
       public RuleEngine()
        {
            ChildResultList = new Dictionary<string, dynamic>(StringComparer.CurrentCultureIgnoreCase);
        }
        public dynamic ResultList { get; set; }
        public dynamic InputObject { get; set; }
        public dynamic HeaderObject { get; set; }
        public dynamic TrailerObject { get; set; }
        public dynamic OptionSet { get; set; }
        public Dictionary<string, List<string>> Errors { get; set; }
        public dynamic tmpRuleEngineObject { get; set; }
        public dynamic Mapping { get; set; }
        public dynamic ChildResultList { get; set; }       
    }
}
