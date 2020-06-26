//-----------------------------------------------------------------------
// <copyright file="OrgHierarchyList.cs" company="DXC">
//     Copyright (c) DXC technology. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace OrganisationHierarchyAPI.Models
{
    using System.Collections.Generic;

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
        public long TotalCount { get; set; }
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

    /// <summary>
    /// State class.
    /// </summary>
    public class State
    {
        /// <summary>
        /// Gets or sets the columns.
        /// </summary>
        /// <value>
        /// The columns.
        /// </value>
        public List<Column> Columns { get; set; }
    }
}