// <copyright file="AssureClaimFields.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Global360
{
    /// <summary>
    /// AssureClaimFields.
    /// </summary>
    public class AssureClaimFields
    {
        /// <summary>
        /// Gets or sets fieldId.
        /// </summary>
        public int FieldId { get; set; }

        /// <summary>
        /// /// Gets or sets a value indicating whether  Field is ChildObject or not. .
        /// </summary>
        public bool ChildObject { get; set; }

        /// <summary>
        /// Gets or sets if field is supplemental or not.
        /// </summary>
        public bool IsSupplemental { get; set; }

        /// <summary>
        ///  Gets or sets DisplayName.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets  Control Type.
        /// </summary>
        public string ControlType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether  Field is required or not.
        /// </summary>
        public bool Required { get; set; }

        /// <summary>
        /// Gets or sets code table.
        /// </summary>
        public string CodeTable { get; set; }
    }
}
