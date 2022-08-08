// <copyright file="PolicySearchMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.PolicySearch
{
    public class PolicySearchMapping
    {
        public PolicySearchMapping()
        {
            this.Embedded = new PolicySearchMappingList();
            this.Links = new NavigationLinks();
        }

        // <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public PolicySearchMappingList Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

    }
}