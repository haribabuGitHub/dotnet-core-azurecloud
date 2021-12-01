// <copyright file="CodeRelationship.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.NcciStates
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// CodeRelationship.
    /// </summary>
    public class CodeRelationship
    {
        /// <summary>
        /// CodeRelationship.
        /// </summary>
        public CodeRelationship()
        {
            this.NCCI = new List<CodeRelationshipModel>();
            this.TotalCount = default;
        }

        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public List<CodeRelationshipModel> NCCI { get; set; }

        /// <summary>
        /// Gets or sets the TotalCount.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public long TotalCount { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}