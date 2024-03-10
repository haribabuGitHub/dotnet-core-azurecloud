namespace Claims.ExtractTool.Models
{
    public class DisplayField
    {
        public string Profile { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
        public int Length { get; set; }
        public string Type { get; set; }
        public string FieldLink { get; set; }
        public bool Visible { get; set; } 
        public bool IsRequiredField { get; set; }
        public bool IsValidRecord { get; set; }
        public string Source { get; set; }
        public string ValueFn { get; set; }
        public bool SendToSearchApi { get; set; } = true;
        public string FieldDescription { get; set; }
        public string ParentProperty { get; set; }
        public bool IsList { get; set; }
        public string JsonPropertyName { get; set; }
        public bool IsCommaListRequired { get; set; }
        public string SourceFieldName { get; set; }
        public bool DynamicSupplemental { get; set; } 
    }
}
