// <copyright file="LssInterfaceList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.LssInterfaceLog
{
    public class LssInterfaceList
    {

        public LssInterfaceList()
        {
            this.Embedded = new SearchResultLogList();
            this.Links = new NavigationLinks();
        }

        // <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public SearchResultLogList Embedded { get; set; }

        /// <summary>
        /// Gets or sets link options.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

    }
}