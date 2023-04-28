// <copyright file="GridLevel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// GridLevel Class.
    /// </summary>
    public class GridLevel
    {
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the name of the follow up template.
        /// </summary>
        /// <value>
        /// The name of the follow up template.
        /// </value>
        public string FollowUpTemplateName { get; set; }

        /// <summary>
        /// Gets or sets the follow up template value.
        /// </summary>
        /// <value>
        /// The follow up template value.
        /// </value>
        public string FollowUpTemplateValue { get; set; }

        /// <summary>
        /// Gets or sets the follow up template days.
        /// </summary>
        /// <value>
        /// The follow up template days.
        /// </value>
        public int FollowUpTemplateDays { get; set; }
    }
}
