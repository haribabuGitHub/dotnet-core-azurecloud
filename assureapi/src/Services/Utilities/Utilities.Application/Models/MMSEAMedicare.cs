// <copyright file="MMSEAMedicare.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// MmseaMedicare Model.
    /// </summary>
    public class MmseaMedicare
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MmseaMedicare" /> class.
        /// </summary>
        public MmseaMedicare()
        {
            this.Embedded = new MmseaMedicareList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public MmseaMedicareList Embedded { get; set; }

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
