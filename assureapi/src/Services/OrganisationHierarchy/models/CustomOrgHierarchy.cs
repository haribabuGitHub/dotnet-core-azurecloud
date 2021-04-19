//-----------------------------------------------------------------------
// <copyright file="CustomOrgHierarchy.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// CustomOrgHierarchy class.
    /// </summary>
    public class CustomOrgHierarchy
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>
        /// The id.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the level name.
        /// </summary>
        /// <value>
        /// The level name.
        /// </value>
        public string Level { get; set; }
    }
}
