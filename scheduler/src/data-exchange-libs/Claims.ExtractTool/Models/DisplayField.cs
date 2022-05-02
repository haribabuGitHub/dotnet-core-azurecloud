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
        public bool Visible { get; set; }//rkotak
        public bool IsRequiredField { get; set; }//rkotak
        public bool IsPrimaryField { get; set; }//rkotak
        public bool IsValidRecord { get; set; }
        public string Source { get; set; }
        public string ValueFn { get; set; }

    }
}
