namespace Claims.ExtractTool.Models
{
    public class Enums
    {
        public enum ExportType
        {
            FIXEDLENGTH,
            CSV,
            JSON,
            EXCEL,
            ADVANCEDJSON
        }

        public enum FileType
        {
            EXTRACT,
            LOG
        }

        public enum InHouseValidationExtractEvents
        {
            PREEXTRACT,
            POSTEXTRACT
        }
    }
}
