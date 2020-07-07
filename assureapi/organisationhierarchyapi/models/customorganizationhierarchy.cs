//-----------------------------------------------------------------------
// <copyright file="CustomOrganizationHierarchy.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// CustomOrganizationHierarchy class.
    /// </summary>
    public class CustomOrganizationHierarchy
    {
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
    }
}
