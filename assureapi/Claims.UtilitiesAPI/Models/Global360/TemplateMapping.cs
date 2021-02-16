// <copyright file="TemplateMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Global360
{
    /// <summary>
    /// TemplateMapping.
    /// </summary>
    public class TemplateMapping
    {
        /// <summary>
        /// Gets or sets Value.
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets rowId.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets global360Step.
        /// </summary>
        public string Global360Step { get; set; }

        /// <summary>
        /// Gets or sets fieldId.
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// Gets or sets if field is supplemental or not.
        /// </summary>
        public bool IsSupplemental { get; set; }
    }
}
