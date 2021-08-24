// <copyright file="ClaimsActivityLogMapping.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ClaimActivityLog
{
    using Newtonsoft.Json;
    using Claims.Models;
    using Options = Options;

    /// <summary>
    ///   ClaimsActivityLogMapping.
    /// </summary>
    public class ClaimsActivityLogMapping
    {
        public ClaimsActivityLogMapping()
        {
            this.Embedded = new ClaimsActivityLogList();
            this.Links = new NavigationLinks();
            this.Tables = new ClaimsTableList();
        }

        /// <summary>Gets or sets the embedded.</summary>
        /// <value>The embedded.</value>
        [JsonProperty("_embedded")]
        public ClaimsActivityLogList Embedded { get; set; }

        /// <summary>Gets or sets the links.</summary>
        /// <value>The links.</value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>Gets or sets the tables.</summary>
        /// <value>The tables.</value>
        public ClaimsTableList Tables { get; set; }
    }
}