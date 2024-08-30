using Claims.Security;

namespace Utilities.Application.Models.TaskManager
{

    public enum ImportExport
    {
        IMPORT,
        EXPORT
    }

    /// <summary>
    /// DASupplementalsInfoRequest Class.
    /// </summary>
    public class DASupplementalsInfoRequest
    {
        /// <summary>
        /// Gets or Sets the Config Id.
        /// </summary>
        public int ConfigId { get; set; }

        /// <summary>
        /// Gets or Sets the TaskTypeId.
        /// </summary>
        public int TaskTypeId { get; set; }

        /// <summary>
        /// Gets or Sets the SubTaskId.
        /// </summary>
        public int SubTaskId { get; set; }

        /// <summary>
        /// Gets or Sets the TaskTypeText.
        /// </summary>
        public string TaskTypeText { get; set; }

        /// <summary>
        /// Gets or Sets the ImportType.
        /// </summary>
        public string ImportType { get; set; }

        /// <summary>
        /// Gets or Sets the FileFormat.
        /// </summary>
        public string FileFormat { get; set; }

        /// <summary>
        /// Gets or Sets the UserLogin
        /// </summary>
        public UserLogin UserLogin { get; set; }

        /// <summary>
        /// Gets or Sets the Option set id.
        /// </summary>
        public int OptionsetId { get; set; }
        
        /// <summary>
        /// Gets or Sets the Import Export Type Enum.
        /// </summary>
        public ImportExport ImportExportType { get; set; }

        /// <summary>
        /// Gets or Sets the Module Name for import export task.
        /// </summary>
        public int ModuleId { get; set; }

        /// <summary>
        /// Gets or Sets Identifier if any for Extract tool mapping array
        /// </summary>
        public string ExtractIdentifier { get; set; }
    }
}
