// <copyright file="CodeTypeDetailList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;
    public class CodeTypeDetailList
    {
        public CodeTypeDetailList()
        {
            AssureClaimsCodesList = new List<ComboItems>();
            ClaimTypesList = new List<ComboItems>();
            PolicySystemInterfaceCodesList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the Assure Claims Codes list.
        /// </summary>
        /// <value>
        /// Assure Claims Codes list.
        /// </value>
        public List<ComboItems> AssureClaimsCodesList { get; set; }

        /// <summary>
        /// Gets or sets the Claim Types list.
        /// </summary>
        /// <value>
        /// Claim Types list.
        /// </value>
        public List<ComboItems> ClaimTypesList { get; set; }

        /// <summary>
        /// Gets or sets the Policy System Interface Codes list.
        /// </summary>
        /// <value>
        /// Policy System Interface Codes list.
        /// </value>
        public List<ComboItems> PolicySystemInterfaceCodesList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is claim type.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is claim type; otherwise, <c>false</c>.
        /// </value>
        public bool IsClaimType { get; set; }
    }
}
