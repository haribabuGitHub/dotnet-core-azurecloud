// <copyright file="MappingLists.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.NcciStates
{
    using System.Collections.Generic;

    /// <summary>
    /// MappingLists
    /// </summary>
    public class MappingLists
    {
        /// <summary>
        /// Gets or sets the type of the relationship.
        /// </summary>
        /// <value>
        /// The type of the relationship.
        /// </value>
        public List<IDictionary<string, object>> RelationshipType { get; set; }

        /// <summary>
        /// Gets or sets the type of the relationship sub.
        /// </summary>
        /// <value>
        /// The type of the relationship sub.
        /// </value>
        public List<IDictionary<string, object>> RelationshipSubType { get; set; }

        /// <summary>
        /// Gets or sets the type of the relationship sub.
        /// </summary>
        /// <value>
        /// The type of the relationship sub.
        /// </value>
        public CodeRelationship MappingList { get; set; }
    }
}
