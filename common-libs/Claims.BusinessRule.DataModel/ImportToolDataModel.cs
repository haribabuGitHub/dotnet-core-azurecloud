using System.Dynamic;

namespace Claims.BusinessRule.DataModel
{
    public class ImportToolDataModel : RuleEngineBaseModel
    {
        public ExpandoObject InputObject { get; set; }

        public ExpandoObject OptionSet { get; set; }

        public string TaskType { get; set; }

        public string FileFormat { get; set; }

        public string ImportType { get; set; }
    }


}
