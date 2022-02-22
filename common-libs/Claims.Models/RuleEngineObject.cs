namespace Claims.Models
{
    using System.Collections.Generic;
    public class RuleEngineObject
    {
        public Dictionary<string, object> InputObject { get; set; }
        public int RuleEngineId { get; set; }
        public string FunctionalityName { get; set; }
        public string FunctionName { get; set; }
        public object ParameterObject { get; set; }
        public BusinessRuleMethodModelMap BusinessRuleMethodModelMapObject { get; set; }

    }
}
