// <copyright file="Step5Details.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// Step5Details Class.
    /// </summary>
    public class Step5Details
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Step5Details"/> class.
        /// </summary>
        public Step5Details()
        {
            SelectedAutoMailMergeFormTemplate = new Template();
        }

        /// <summary>
        /// Gets or sets a value indicating whether [send calendar invite].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [send calendar invite]; otherwise, <c>false</c>.
        /// </value>
        public bool SendCalendarInvite { get; set; }

        /// <summary>
        /// Gets or sets the selected automatic mail merge form template identifier.
        /// </summary>
        /// <value>
        /// The selected automatic mail merge form template identifier.
        /// </value>
        public string SelectedAutoMailMergeFormTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the selected automatic mail merge form template.
        /// </summary>
        /// <value>
        /// The selected automatic mail merge form template.
        /// </value>
        public Template SelectedAutoMailMergeFormTemplate { get; set; }

    }
}
