
namespace Claims.ImportExtract.Models
{
    public class WpaDiaryAct
    {
        /// <summary>
        /// Gets or sets the legacy unique identifier.
        /// </summary>
        /// <value>
        /// The legacy unique identifier.
        /// </value>
        public string? LegacyUniqueIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the activity identifier.
        /// </summary>
        /// <value>
        /// The activity identifier.
        /// </value>
        public int ActivityId { get; set; }

        /// <summary>
        /// Gets or sets the parent entry identifier.
        /// </summary>
        /// <value>
        /// The parent entry identifier.
        /// </value>
        public double ParentEntryId { get; set; }

        /// <summary>
        /// Gets or sets the act code.
        /// </summary>
        /// <value>
        /// The act code.
        /// </value>
        public int ActCode { get; set; }

        /// <summary>
        /// Gets or sets the act text.
        /// </summary>
        /// <value>
        /// The act text.
        /// </value>
        public string? ActText { get; set; }
    }
}
