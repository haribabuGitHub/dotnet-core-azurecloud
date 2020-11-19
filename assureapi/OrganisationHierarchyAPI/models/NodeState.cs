//-----------------------------------------------------------------------
// <copyright file="NodeState.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Claims.OrganisationHierarchyAPI.Models
{
    /// <summary>
    /// NodeState class.
    /// </summary>
    public class NodeState
    {
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="NodeState"/> is disabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if disabled; otherwise, <c>false</c>.
        /// </value>
        public bool Disabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="NodeState"/> is opened.
        /// </summary>
        /// <value>
        ///   <c>true</c> if opened; otherwise, <c>false</c>.
        /// </value>
        public bool Opened { get; set; }
    }
}
