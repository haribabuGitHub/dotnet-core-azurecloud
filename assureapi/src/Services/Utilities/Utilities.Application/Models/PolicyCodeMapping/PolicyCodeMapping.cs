// <copyright file="PolicyCodeMapping.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// PolicyCodeMapping class.
    /// </summary>
   public class PolicyCodeMapping
    {
        public PolicyCodeMapping()
        {
            PolicySystemList = new List<ComboItems>();
            CodeTypeList = new List<ComboItems>();
            AssureClaimsCodesList = new List<ComboItems>();
            ClaimTypesList = new List<ComboItems>();
            PolicySystemInterfaceCodesList = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the policy system list.
        /// </summary>
        /// <value>
        /// The policy system list.
        /// </value>
        public List<ComboItems> PolicySystemList { get; set; }

        /// <summary>
        /// Gets or sets the Code Type list.
        /// </summary>
        /// <value>
        /// Code Type List list.
        /// </value>
        public List<ComboItems> CodeTypeList { get; set; }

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

        /// <summary>
        /// Gets or sets the Claim Types.
        /// </summary>
        /// <value>
        /// The Claim Types.
        /// </value>
        public string ClaimTypes { get; set; }

        /// <summary>
        /// Gets or sets the Code Type
        /// </summary>
        /// <value>
        /// The Code Type.
        /// </value>
        public string CodeType { get; set; }

        /// <summary>
        /// Gets or sets the Policy System
        /// </summary>
        /// <value>
        /// The Policy System
        /// </value>
        public string PolicySystem { get; set; }

        /// <summary>
        /// Gets or sets the Assure Claims Codes
        /// </summary>
        /// <value>
        /// The Assure Claims Codes
        /// </value>
        public string AssureClaimsCodes { get; set; }

        /// <summary>
        /// Gets or sets the Policy System Interface Codes.
        /// </summary>
        /// <value>
        /// The  Policy System Interface Codes.
        /// </value>
        public string PolicySystemInterfaceCodes { get; set; }

    }
}
