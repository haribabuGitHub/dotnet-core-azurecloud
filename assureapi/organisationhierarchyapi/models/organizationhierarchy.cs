//-----------------------------------------------------------------------
// <copyright file="OrganizationHierarchy.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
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
            this.ErrorText = string.Empty;
            this.OrgLevelList = new List<OrganisationLevelData>();
        }

        /// <summary>
        /// Gets or sets the client.
        /// </summary>
        /// <value>
        /// The client.
        /// </value>
        public IEnumerable<OrgHierarchyElement> Client { get; set; }

        /// <summary>
        /// Gets or sets the selectedlevel.
        /// </summary>
        /// <value>
        /// The selectedlevel.
        /// </value>
        public string Selectedlevel { get; set; }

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
