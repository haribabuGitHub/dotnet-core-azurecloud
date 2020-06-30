//-----------------------------------------------------------------------
// <copyright file="OrganizationHierarchy.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using OrganisationHierarchyAPI.Models;

    /// <summary>
    /// OrganizationHierarchy class.
    /// </summary>
    public class OrganizationHierarchy
    {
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
    }
}
