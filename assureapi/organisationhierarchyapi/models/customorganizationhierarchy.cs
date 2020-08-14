//-----------------------------------------------------------------------
// <copyright file="customorganizationhierarchy.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Custom OrganizationHierarchy class.
    /// </summary>
    public class CustomOrganizationHierarchy
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomOrganizationHierarchy"/> class.
        /// </summary>
        public CustomOrganizationHierarchy()
        {
            this.ErrorText = string.Empty;
            this.OrgLevelList = new List<OrganisationLevelData>();
        }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public IEnumerable<OrgHierarchyElement> Data { get; set; }

        /// <summary>
        /// Gets or sets the filter selected.
        /// </summary>
        /// <value>
        /// The filter selected.
        /// </value>
        public string FilterSelected { get; set; }

        /// <summary>
        /// Gets or sets the error text.
        /// </summary>
        /// <value>
        /// The error text.
        /// </value>
        public string ErrorText { get; set; }

        /// <summary>
        /// Gets or sets the org level list.
        /// </summary>
        /// <value>
        /// The org level list.
        /// </value>
        public List<OrganisationLevelData> OrgLevelList { get; set; }
    }
}
