// <copyright file="GlobalResources.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// GlobalResourcesResponse model class.
    /// </summary>
    public class GlobalResources
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalResources"/> class.
        /// </summary>
        public GlobalResources()
        {
            this.Embedded = new GlobalResource();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public GlobalResource Embedded { get; set; }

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
