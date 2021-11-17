// <copyright file="CodeRelationshipType.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.NcciStates
{
    using Newtonsoft.Json;

    /// <summary>
    /// CodeRelationshipType
    /// </summary>
    public class CodeRelationshipType
    {
        /// <summary>
        /// Gets or sets the Relationship id.
        /// </summary>
        /// <value>
        /// The RelationshipType Id.
        /// </value>
        [JsonProperty("value")]
        public int Codeid { get; set; }

        /// <summary>
        /// Gets or sets the short code.
        /// </summary>
        /// <value>
        /// The Short Code.
        /// </value>
        public string Shortcode { get; set; }

        /// <summary>
        /// Gets or sets the desc.
        /// </summary>
        /// <value>
        /// The Relationship Desc.
        /// </value>
        [JsonProperty("label")]
        public string Codedesc { get; set; }
        /// <summary>
        /// Table1
        /// </summary>
        /// <value>
        /// The table1.
        /// </value>
        public string Table1 { get; set; }

        /// <summary>
        /// Table2
        /// </summary>
        /// <value>
        /// The table2.
        /// </value>
        public string Table2 { get; set; }
    }
}
