namespace Claims.ExtractTool.Models
{
    public class ExportDetails
    {
        /// <summary>
        /// Gets or Sets the Export Format. This should be Either FIXEDLENGTH, CSV, or EXCEL
        /// </summary>
        public string ExportFormat { get; set; }

        /// <summary>
        /// Gets or Sets the File NAme. By default extract file is created with the format (module)_Export_(filename from optionset if any)_(currentdatetimestamp)
        /// if file name is provided in mapping, then the same is picked to generate file name
        /// </summary>
        public string ExportFileName { get; set; }

        /// <summary>
        /// Gets or Sets the File Extention. By default extract file extention is picked based on the exporttype but if a specific extention is provided in mapping.json, we would pick it
        /// </summary>
        public string ExportFileExtention { get; set; }

        /// <summary>
        /// Gets or Sets value for AppendDateTime. if user has provided a custom file 
        /// but rather copy the extarct file directly at the destional location, this property should be set to false
        /// </summary>
        public bool AppendDateTime { get; set; } = false;
        /// Gets or Sets the ExportFolder. IF this is not provided, extract files will be created inside JobFolder. 
        /// if this is provide, a folder with given value will be created inside job folder and extract file will be nested inside Export Folder.
        /// </summary>
        public string ExportFolder { get; set; }

        public Enums.ExportType ExportTypeEnum { get; set; }

        /// <summary>
        /// Gets or Sets value for CreateJobFolder. By default, this should be true. if for a particular extract, we dont want to create the job folder 
        /// but rather copy the extarct file directly at the destional location, this property should be set to false
        /// </summary>
        public bool CreateJobFolder { get; set; } = false;

        /// <summary>
        /// Gets or Sets value To Copy Job Files in the destination location. By default, this should be true. if for a particular extract, we want to copy only the extract file to 
        /// destination, then this property should be set to false.
        /// </summary>
        public bool CopyJobLogs { get; set; } = false;

        public string ValidationLogFileName { get; set; }
        public string InformationLogFileName { get; set; }

    }
}
