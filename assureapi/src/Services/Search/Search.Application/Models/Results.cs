// <copyright file="Results.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Search.Application.Models
{
    using Claims.ResourceAPI.Models;

    /// <summary>
    /// Model to fetch the results of a particular search.
    /// </summary>
    public class Results
    {
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public dynamic List { get; set; }

        /// <summary>
        /// Gets or sets the gridstate.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public ClaimsGridState State { get; set; }

        /// <summary>
        /// Gets or sets the additional parameters.
        /// </summary>
        /// <value>
        /// The additional parameters.
        /// </value>
        public SearchAdditionalParameters AdditionalParams { get; set; }
    }
}
