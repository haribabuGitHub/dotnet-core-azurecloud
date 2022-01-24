// <copyright company="CSC" file="SupplementalFields.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Contains the Supplemental Fields.
    /// </summary>
    public class SupplementalFields
    {
        /// <summary>
        /// Gets or sets the Field Identifier.
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Gets or sets the Field Name.
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// Gets or sets the Supplemental Table Name.
        /// </summary>
        public string SuppTableName { get; set; }
    }
}