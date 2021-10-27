// <copyright file="CheckStubTextMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// CheckStubTextMapping.
    /// </summary>
    public class CheckStubTextMapping : ViewModel
    {
        public CheckStubTextMapping()
        {
            this.Embedded = new CheckStubTextList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public CheckStubTextList Embedded { get; set; }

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
