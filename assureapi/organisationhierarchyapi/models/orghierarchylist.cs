//-----------------------------------------------------------------------
// <copyright file="OrgHierarchyList.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    /// <summary>
    /// OrgHierarchyList class.
    /// </summary>
    public class OrgHierarchyList
    {
        /// <summary>
        /// Gets or sets the errortext.
        /// </summary>
        /// <value>
        /// The errortext.
        /// </value>
        public string Errortext { get; set; }

        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public List<OrganisationHierarchyListView> List { get; set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public long Total { get; set; }
    }

    public class OrganisationHierarchyData : OrganisationHierarchyResponse
    {
        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonPropertyName("_embedded")]
        public ListOrganisationHierarchy Embedded { get; set; }
    }

    public class ListOrganisationHierarchy
    {
        /// <summary>
        /// Gets or sets Users.
        /// </summary>
        public List<OrganisationHierarchyListView> OrgHierarchy { get; set; }
    }

    public class OrganisationHierarchyResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganisationHierarchyResponse"/> class.
        /// </summary>
        public OrganisationHierarchyResponse()
        {
            this.Links = new List<PageNavigationLinks>();
        }

        /// <summary>
        /// Gets or sets the errortext.
        /// </summary>
        /// <value>
        /// The errortext.
        /// </value>
        public string Errortext { get; set; }

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public long Count { get; set; }

        /// <summary>
        /// Gets or sets Total.
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the Current Page Number.
        /// </summary>
        public int CurrentPageNumber { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonPropertyName("_links")]
        public List<PageNavigationLinks> Links { get; set; }
    }

    /// <summary>
    /// Sort class.
    /// </summary>
    public class Sort
    {
        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the direction.
        /// </summary>
        /// <value>
        /// The direction.
        /// </value>
        public string Direction { get; set; }
    }

    /// <summary>
    /// Column class.
    /// </summary>
    public class Column
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public Sort Sort { get; set; }
    }
}