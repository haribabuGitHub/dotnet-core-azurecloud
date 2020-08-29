//-----------------------------------------------------------------------
// <copyright file="orghierarchylist.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// OrgHierarchyList class.
    /// </summary>
    public class OrgHierarchyList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrgHierarchyList"/> class.
        /// </summary>
        public OrgHierarchyList()
        {
            this.Errortext = string.Empty;
            this.List = new List<OrganisationHierarchyListView>();
        }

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
        [JsonProperty("_embedded")]
        public ListOrganisationHierarchy Embedded { get; set; }
    }

    /// <summary>
    /// ListOrganisationHierarchy model class.
    /// </summary>
    public class ListOrganisationHierarchy
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ListOrganisationHierarchy"/> class.
        /// </summary>
        public ListOrganisationHierarchy()
        {
            this.OrgHierarchy = new List<OrganisationHierarchyListView>();
        }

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
            this.Errortext = string.Empty;
            this.Links = new NavigationLinks();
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
        [Newtonsoft.Json.JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets the org level list.
        /// </summary>
        /// <value>
        /// The org level list.
        /// </value>
        public List<OrganisationLevelData> OrgLevelList { get; set; }
    }

    /// <summary>
    /// OrgHierarchy tree model class.
    /// </summary>
    public class OrgHierarchyTree
    {
        /// <summary>
        /// Gets or sets the defaultlevel.
        /// </summary>
        /// <value>
        /// The defaultlevel.
        /// </value>
        public string defaultlevel { get; set; }

        /// <summary>
        /// Gets or sets the allowedlevel.
        /// </summary>
        /// <value>
        /// The allowedlevel.
        /// </value>
        public string allowedlevel { get; set; }

        /// <summary>
        /// Gets or sets the searchlevel.
        /// </summary>
        /// <value>
        /// The searchlevel.
        /// </value>
        public string searchlevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OrgHierarchyTree"/> is effdatefilter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if effdatefilter; otherwise, <c>false</c>.
        /// </value>
        public bool effdatefilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="OrgHierarchyTree"/> is isfromlookup.
        /// </summary>
        /// <value>
        ///   <c>true</c> if isfromlookup; otherwise, <c>false</c>.
        /// </value>
        public bool isfromlookup { get; set; }

        /// <summary>
        /// Gets or sets the stateid.
        /// </summary>
        /// <value>
        /// The stateid.
        /// </value>
        public string stateid { get; set; }

        /// <summary>
        /// Gets or sets the city name.
        /// </summary>
        /// <value>
        /// The city name.
        /// </value>
        public string cityname { get; set; }

        /// <summary>
        /// Gets or sets the searchlookup.
        /// </summary>
        /// <value>
        /// The searchlookup.
        /// </value>
        public string lookupstring { get; set; }

        /// <summary>
        /// Gets or sets the zipcode.
        /// </summary>
        /// <value>
        /// The zipcode.
        /// </value>
        public string zipcode { get; set; }
    }

    /// <summary>
    /// OrgHierarchy model class.
    /// </summary>
    public class OrgHierarchy
    {
        /// <summary>
        /// Gets or sets the defaultlevel.
        /// </summary>
        /// <value>
        /// The defaultlevel.
        /// </value>
        public string defaultlevel { get; set; }

        /// <summary>
        /// Gets or sets the stateid.
        /// </summary>
        /// <value>
        /// The stateid.
        /// </value>
        public string stateid { get; set; }

        /// <summary>
        /// Gets or sets the city name.
        /// </summary>
        /// <value>
        /// The city name.
        /// </value>
        public string cityname { get; set; }

        /// <summary>
        /// Gets or sets the searchlookup.
        /// </summary>
        /// <value>
        /// The searchlookup.
        /// </value>
        public string lookupstring { get; set; }

        /// <summary>
        /// Gets or sets the zipcode.
        /// </summary>
        /// <value>
        /// The zipcode.
        /// </value>
        public string zipcode { get; set; }

        /// <summary>
        /// Gets or sets Num.
        /// </summary>
        [JsonProperty("_num")]
        public int Num { get; set; }

        /// <summary>
        /// Gets or sets Start.
        /// </summary>
        [JsonProperty("_start")]
        public int Start { get; set; }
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