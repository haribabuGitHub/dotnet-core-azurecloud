// <copyright file="ClaimTypeVsAcordForm.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
    /// <summary>Claim Type Vs Acord Form Class</summary>
    public class ClaimTypeVsAcordForm : ViewModel
    {
        /// <summary>
        /// Gets or sets the acord from.
        /// </summary>
        /// <value>
        /// The acord from.
        /// </value>
        public string AcordFrom { get; set; }

        /// <summary>
        /// Gets or sets the acord from code.
        /// </summary>
        /// <value>
        /// The acord from code.
        /// </value>
        public string AcordFromCode { get; set; }

        /// <summary>
        /// Gets or sets the type of the claim.
        /// </summary>
        /// <value>
        /// The type of the claim.
        /// </value>
        public string ClaimType { get; set; }

        /// <summary>
        /// Gets or sets the claim type code.
        /// </summary>
        /// <value>
        /// The claim type code.
        /// </value>
        public string ClaimTypeCode { get; set; }
    }
}
