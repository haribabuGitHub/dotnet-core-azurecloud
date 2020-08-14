//-----------------------------------------------------------------------
// <copyright file="OrganisationHierarchyTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// OrganisationHierarchyTree model class.
    /// </summary>
    public class OrganisationHierarchyTree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchyTree"/> class.
        /// </summary>
        public OrganisationHierarchyTree()
        {
            this.ErrorText = string.Empty;
            this.OrgLevelList = new List<OrganisationLevelData>();
        }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonPropertyName("_embedded")]
        public OrganizationHierarchy Embedded { get; set; }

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

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonPropertyName("_links")]
        public NavigationLinks Links { get; set; }
    }

    /// <summary>
    /// OrganisationHierarchyUX model class.
    /// </summary>
    public class OrganisationHierarchyUX
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchyUX"/> class.
        /// </summary>
        public OrganisationHierarchyUX()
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
}
