using System.Dynamic;

namespace Claims.BusinessRule.DataModel
{
    public class Digital360RulEngine : RuleEngineBaseModel
    {
        public ExpandoObject InputObject { get; set; }

        public ExpandoObject MeetingObject { get; set; }

        public string MeetingID { get; set; }

    }
}
