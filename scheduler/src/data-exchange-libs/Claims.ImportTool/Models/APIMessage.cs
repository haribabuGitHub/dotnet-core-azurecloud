namespace ImportTools.Models
{
    public class ApiMessage
    {
        public string Message { get; set; }
        public string Type { get; set; }
    }
    public class StagingErrorJson
    {
        public string Recordname { get; set; }
        public string Error { get; set; }
        public string Fieldname { get; set; }
        public int Jobid { get; set; }
    }
    public class ProcessLogObject
    {
        public string Recordname { get; set; }
        public string Fieldname { get; set; }

        public string Sourcekeyname { get; set; }
        public string Sourcekeyvalue { get; set; }

        public string Message { get; set; }
        public string Recordimported { get; set; }
        public string Recordvalid { get; set; }

        public string Errorreported { get; set; }
        public int Jobid { get; set; }
    }
}
