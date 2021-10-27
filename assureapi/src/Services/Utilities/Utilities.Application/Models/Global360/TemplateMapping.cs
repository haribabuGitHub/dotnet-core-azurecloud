// <copyright file="TemplateMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;

namespace Utilities.Application.Models.Global360
{
    /// <summary>
    /// TemplateMapping.
    /// </summary>
    public class TemplateMapping
    {
        /// <summary>
        /// Gets or sets MappingType.
        /// </summary>
        public Codes MappingType { get; set; }

        /// <summary>
        /// Gets or sets SelectedValue.
        /// </summary>
        public object SelectedValue { get; set; }

        /// <summary>
        /// Gets or sets Label.
        /// </summary>
        public object Label { get; set; }

        /// <summary>
        /// Gets or sets rowId.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets fieldId.
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Gets or sets if field is supplemental or not.
        /// </summary>
        public bool IsSupplemental { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether field value is default  or not.
        /// </summary>
        public bool UseDefault { get; set; }
    }
}
