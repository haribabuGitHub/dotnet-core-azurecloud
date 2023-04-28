// <copyright file="Step4Details.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    /// <summary>
    /// Step4Details Class.
    /// </summary>
    public class Step4Details
    {
        /// <summary>
        /// Gets or sets the send default follow up letters.
        /// </summary>
        /// <value>
        /// The send default follow up letters.
        /// </value>
        public string SendDefaultFollowUpLetters { get; set; }

        /// <summary>
        /// Gets or sets the default template for follow up identifier.
        /// </summary>
        /// <value>
        /// The default template for follow up identifier.
        /// </value>
        public string DefaultTemplateForFollowUpId { get; set; }

        /// <summary>
        /// Gets or sets the default days.
        /// </summary>
        /// <value>
        /// The default days.
        /// </value>
        public string DefaultDays { get; set; }

    }
}
