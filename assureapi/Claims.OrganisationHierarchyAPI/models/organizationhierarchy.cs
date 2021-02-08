//-----------------------------------------------------------------------
// <copyright file="organizationhierarchy.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// OrganizationHierarchy class.
    /// </summary>
    public class OrganizationHierarchy
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationHierarchy"/> class.
        /// </summary>
        public OrganizationHierarchy()
        {
            this.OrgHierarchy = new List<OrgHierarchyElement>();
        }

        /// <summary>
        /// Gets or sets the org hierarchy.
        /// </summary>
        /// <value>
        /// The org hierarchy.
        /// </value>
        public IEnumerable<OrgHierarchyElement> OrgHierarchy { get; set; }
    }

    /// <summary>
    /// Organisation Level Data.
    /// </summary>
    public class OrganisationLevelData
    {
        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get; set; }
    }

}
