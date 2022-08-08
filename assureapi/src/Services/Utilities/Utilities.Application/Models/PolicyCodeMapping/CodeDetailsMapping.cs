// <copyright file="CodeDetailsMapping.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.PolicyCodeMapping
{
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// CodeDetailsMapping class.
    /// </summary>
    public class CodeDetailsMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CodeDetailsMapping"/> class.
        /// </summary>
        public CodeDetailsMapping()
        {
            Embedded = new CodeDetailsList();
            RMCodes = new List<ComboItems>();
            PolicySysCodes = new List<ComboItems>();
        }

        /// <summary>
        /// Gets or sets the rm codes.
        /// </summary>
        /// <value>
        /// The rm codes.
        /// </value>
        public List<ComboItems> RMCodes { get; set; }

        /// <summary>
        /// Gets or sets the policy system codes.
        /// </summary>
        /// <value>
        /// The policy system codes.
        /// </value>
        public List<ComboItems> PolicySysCodes { get; set; }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public CodeDetailsList Embedded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is claim type.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is claim type; otherwise, <c>false</c>.
        /// </value>
        public bool IsClaimType { get; set; }
    }
}