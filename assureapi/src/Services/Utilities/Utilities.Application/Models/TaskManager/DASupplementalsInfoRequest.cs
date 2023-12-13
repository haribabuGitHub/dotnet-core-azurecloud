using Claims.Security;

namespace Utilities.Application.Models.TaskManager
{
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
        
    }
}
