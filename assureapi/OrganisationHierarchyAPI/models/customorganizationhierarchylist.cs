//-----------------------------------------------------------------------
// <copyright file="customorganizationhierarchylist.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// CustomOrganizationHierarchyList class.
    /// </summary>
    public class CustomOrganizationHierarchyList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomOrganizationHierarchyList"/> class.
        /// </summary>
        public CustomOrganizationHierarchyList()
        {
            this.List = new List<CustomOrgHierarchy>();
        }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public List<CustomOrgHierarchy> List { get; set; }
    }
}
