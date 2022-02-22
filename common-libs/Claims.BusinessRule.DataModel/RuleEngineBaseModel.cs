using Claims.Security;

namespace Claims.BusinessRule.DataModel
{
    public class RuleEngineBaseModel
    {
        public object BusinessRuleModelOut { get; set; }
        public UserLogin UserLogin { get; set; }
        public int ClientId { get; set; }
    }
}
