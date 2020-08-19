// <copyright file="Resources.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using Claims.Models;

    /// <summary>
    /// Resources model class.
    /// </summary>
    public class Resources
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Resources"/> class.
        /// </summary>
        public Resources()
        {
            this.Embedded = new ResourcesList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public ResourcesList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonPropertyName("_links")]
        public NavigationLinks Links { get; set; }
    }

    /// <summary>
    /// HalResources model class.
    /// </summary>
    public class HalResources
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HalResources"/> class.
        /// </summary>
        public HalResources()
        {
            this.Embedded = new ResourcesList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonPropertyName("_embedded")]
        public ResourcesList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public long Count { get; set; }

        /// <summary>
        /// Gets or sets Total.
        /// </summary>
        public long Total { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int Start { get; set; }

        /// <summary>
        /// Gets or sets the Current Page Number.
        /// </summary>
        public int CurrentPageNumber { get; set; }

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
