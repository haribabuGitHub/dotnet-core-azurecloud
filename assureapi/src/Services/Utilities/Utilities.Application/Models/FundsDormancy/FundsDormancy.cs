// <copyright file="FundsDormancy.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.FundsDormancy
{
    /// <summary>
    /// FundsDormancy Class.
    /// </summary>
    public class FundsDormancy : ViewModel
    {
        /// <summary>Gets or sets the Dormancy Row Id.</summary>
        /// <value>The Dormancy Row Id.</value>
        public int DormancyRowId { get; set; }

        /// <summary>Gets or sets the Jurisdiction Id.</summary>
        /// <value>The State Id.</value>
        public int JurisdictionId { get; set; }

        /// <summary>Gets or sets the Jurisdiction.</summary>
        /// <value>The State Id.</value>
        public string Jurisdiction { get; set; }

        /// <summary>Gets or sets the Unclaimed Days.</summary>
        /// <value>The Unclaimed Days.</value>
        public int UnclaimedDays { get; set; }

        /// <summary>Gets or sets the Escheat Days.</summary>
        /// <value>The Escheat Days.</value>
        public int EscheatDays { get; set; }
    }
}