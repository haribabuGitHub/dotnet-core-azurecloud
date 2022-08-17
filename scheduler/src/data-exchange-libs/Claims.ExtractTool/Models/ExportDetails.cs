namespace Claims.ExtractTool.Models
{
    public class ExportDetails
    {
        public string ExportFormat { get; set; }

        public string ExportFileName { get; set; }

        public string ExportFolder { get; set; }

        public Enums.ExportType ExportTypeEnum { get; set; }

    }
}
