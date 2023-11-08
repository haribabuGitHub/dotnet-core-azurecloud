namespace Utilities.Application.Models.ImportFeeSchedule
{
    public class ImportFeeScheduleModel : ViewModel
    {
        /// <summary>
        /// Gets or sets the Provider.
        /// </summary>
        /// <value>
        /// The Provider identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Provider']/@value")]
        public string Provider { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleType identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleType identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeScheduleType']/@value")]
        public string FeeScheduleType { get; set; }

        /// <summary>
        /// Gets or sets the Files identifier.
        /// </summary>
        /// <value>
        /// The Files identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Files']")]
        public string Files { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleTypeIngenix identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleTypeIngenix identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeScheduleTypeIngenix']")]
        public string FeeScheduleTypeIngenix { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleTypeOWCP identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleTypeOWCP identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeScheduleTypeOWCP']")]
        public string FeeScheduleTypeOWCP { get; set; }

        /// <summary>
        /// Gets or sets the StepNo identifier.
        /// </summary>
        /// <value>
        /// The StepNo identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StepNo']")]
        public string StepNo { get; set; }

        /// <summary>
        /// Gets or sets the UploadStatus identifier.
        /// </summary>
        /// <value>
        /// The UploadStatus identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UploadStatus']")]
        public string UploadStatus { get; set; }

        /// <summary>
        /// Gets or sets the RefreshInterval identifier.
        /// </summary>
        /// <value>
        /// The RefreshInterval identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RefreshInterval']")]
        public string RefreshInterval { get; set; }

        /// <summary>
        /// Gets or sets the StatusMessage identifier.
        /// </summary>
        /// <value>
        /// The StatusMessage identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='StatusMessage']")]
        public string StatusMessage { get; set; }

        /// <summary>
        /// Gets or sets the filename identifier.
        /// </summary>
        /// <value>
        /// The filename identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='filename']")]
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the SourceDir identifier.
        /// </summary>
        /// <value>
        /// The SourceDir identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='SourceDir']")]
        public string SourceDir { get; set; }

        /// <summary>
        /// Gets or sets the TargetDir identifier.
        /// </summary>
        /// <value>
        /// The TargetDir identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TargetDir']")]
        public string TargetDir { get; set; }

        /// <summary>
        /// Gets or sets the FeeScheduleName identifier.
        /// </summary>
        /// <value>
        /// The FeeScheduleName identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FeeScheduleName']")]
        public string FeeScheduleName { get; set; }

        /// <summary>
        /// Gets or sets the CptRvu identifier.
        /// </summary>
        /// <value>
        /// The CptRvu identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CptRvu']")]
        public string CptRvu { get; set; }

        /// <summary>
        /// Gets or sets the Gpci identifier.
        /// </summary>
        /// <value>
        /// The Gpci identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Gpci']")]
        public string Gpci { get; set; }

        /// <summary>
        /// Gets or sets the Mods identifier.
        /// </summary>
        /// <value>
        /// The Mods identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Mods']")]
        public string Mods { get; set; }

        /// <summary>
        /// Gets or sets the UploadId identifier.
        /// </summary>
        /// <value>
        /// The UploadId identifier.
        /// </value>
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='UploadId']")]
        public string UploadId { get; set; }

    }
}
