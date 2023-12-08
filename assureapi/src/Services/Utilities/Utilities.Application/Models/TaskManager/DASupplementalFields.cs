namespace Utilities.Application.Models.TaskManager
{
    public class DASupplementalFields
    {
        /// <summary>
        /// Gets or sets the Field Identifier
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Gets or sets the Field Name
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental Table Name
        /// </summary>
        public string SuppTableName { get; set; }

        /// <summary>
        /// Gets or Sets the DataBaseFieldSize.
        /// </summary>
        public int DataBaseFieldSize { get; set; } = 0;

        /// <summary>
        /// Gets or Sets the Field Type.
        /// </summary>
        public int FieldType { get; set; }

        /// <summary>
        /// Gets or Sets the Field Type String.
        /// </summary>
        public string FieldTypeString { get; set; }

        /// <summary>
        /// Gets or sets the MultiSelect.
        /// </summary>
        /// <value>
        /// The  MultiSelect.
        /// </value>
        public bool MultiSelect { get; set; }

        /// <summary>
        /// Gets or Sets the CodeTableId.
        /// </summary>
        public int CodeTableId { get; set; }
    }
}
