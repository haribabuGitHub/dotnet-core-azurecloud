// <copyright file="AutoAssignAdjusterDetails.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// AutoAssignAdjusterDetails class.
    /// </summary>
    public class AutoAssignAdjusterDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoAssignAdjusterDetails"/> class.
        /// </summary>
        public AutoAssignAdjusterDetails()
        {
            DeptCodes = new List<Codes>();
            LOBCodes = new List<Codes>();
            ClaimTypeCodes = new List<Codes>();
            JurisdictionCodes = new List<Codes>();
            Embedded = new NonAvailPlanList();
            Adjuster = new Codes();
        }

        /// <summary>
        /// Gets or sets the automatic assign identifier.
        /// </summary>
        /// <value>
        /// The automatic assign identifier.
        /// </value>
        public string AutoAssignID { get; set; }

        /// <summary>
        /// Gets or sets the adjuster.
        /// </summary>
        /// <value>
        /// The adjuster.
        /// </value>
        public Codes Adjuster { get; set; }

        /// <summary>
        /// Gets or sets the dept codes.
        /// </summary>
        /// <value>
        /// The dept codes.
        /// </value>
        public List<Codes> DeptCodes { get; set; }

        /// <summary>
        /// Gets or sets the lob codes.
        /// </summary>
        /// <value>
        /// The lob codes.
        /// </value>
        public List<Codes> LOBCodes { get; set; }

        /// <summary>
        /// Gets or sets the claim type codes.
        /// </summary>
        /// <value>
        /// The claim type codes.
        /// </value>
        public List<Codes> ClaimTypeCodes { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction codes.
        /// </summary>
        /// <value>
        /// The jurisdiction codes.
        /// </value>
        public List<Codes> JurisdictionCodes { get; set; }

        /// <summary>
        /// Gets or sets the skip work items.
        /// </summary>
        /// <value>
        /// The skip work items.
        /// </value>
        public int SkipWorkItems { get; set; }

        /// <summary>
        /// Gets or sets the force work items.
        /// </summary>
        /// <value>
        /// The force work items.
        /// </value>
        public int ForceWorkItems { get; set; }

        /// <summary>
        /// Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public NonAvailPlanList Embedded { get; set; }

    }

}
