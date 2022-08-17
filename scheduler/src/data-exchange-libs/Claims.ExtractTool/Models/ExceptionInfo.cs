namespace Claims.ExtractTool.Models
{
    class ExceptionInfo
    {
        public string ClassName { get; set; }
        public string MethodName { get; set; }
        public int LineNumber { get; set; }
        public string ExceptionMessage { get; set; }
    }
}
