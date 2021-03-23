// <copyright file="TPACodeModel.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// TPA Code Model Class.
    /// </summary>
    public class TPACodeModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TPACodeModel"/> class.
        /// </summary>
        public TPACodeModel()
        {
            this.Embedded = new TPACodeList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public TPACodeList Embedded { get; set; }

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
