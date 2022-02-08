// <copyright file="AutoAssignAdjusterCustomization.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjusterCustomization
{
    public class AutoAssignAdjusterCustomization : ViewModel
    {
        /// <summary>Gets or sets the LOB.</summary>
        /// <value>The LOB.</value>
        public bool LOB { get; set; }

        /// <summary>Gets or sets the Departments.</summary>
        /// <value>The Departments.</value>
        public bool Departments { get; set; }

        /// <summary>Gets or sets the Claim Type.</summary>
        /// <value>The Claim Type.</value>
        public bool ClaimType { get; set; }

        /// <summary>Gets or sets the Jurisdiction.</summary>
        /// <value>The Jurisdiction.</value>
        public bool Jurisdiction { get; set; }

        /// <summary>Gets or sets the Force Work Items.</summary>
        /// <value>The Force Work Items.</value>
        public bool ForceWorkItems { get; set; }

        /// <summary>Gets or sets the Work Items.</summary>
        /// <value>The Work Items.</value>
        public bool WorkItems { get; set; }

        /// <summary>Gets or sets the Skip Work Items.</summary>
        /// <value>The Skip Work Items.</value>
        public bool SkipWorkItems { get; set; }

        /// <summary>Gets or sets the Currently Available.</summary>
        /// <value>The Currently Available.</value>
        public bool CurrentlyAvailable { get; set; }

        /// <summary>Gets or sets the Same Criteria in Separate Parts.</summary>
        /// <value>The Same Criteria in Separate Parts.</value>
        public bool SeparateSameCriteria { get; set; }
    }
}
