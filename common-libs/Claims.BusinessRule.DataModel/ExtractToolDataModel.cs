namespace Claims.BusinessRule.DataModel
{
    using System.Dynamic;
    public class ExtractToolDataModel : RuleEngineBaseModel
    {
        public ExpandoObject InputObject { get; set; }

        public ExpandoObject OptionSet { get; set; }

        public string TaskType { get; set; }

        public string FileFormat { get; set; }

        public string ImportType { get; set; }
    }
}