// <copyright file="GlobalResourcesHalModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using Claims.Models;

    /// <summary>
    /// GlobalResourcesResponse model class.
    /// </summary>
    public class GlobalResourcesHalModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalResourcesHalModel"/> class.
        /// </summary>
        public GlobalResourcesHalModel()
        {
            this.Embedded = new GlobalResourceData();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public GlobalResourceData Embedded { get; set; }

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
