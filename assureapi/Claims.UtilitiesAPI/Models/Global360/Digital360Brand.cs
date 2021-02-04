// <copyright file="Digital360Brand.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Global360
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Digital360Brand.
    /// </summary>
    public class Digital360Brand
    {
        /// <summary>
        /// Gets or Sets Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or Sets  Link.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// BrandResponse.
    /// </summary>
    public class BrandResponse
    {
        /// <summary>
        /// Gets or Sets Title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or Sets RequestForEvidence Link.
        /// </summary>
        [JsonProperty("links")]
        public List<Digital360Brand> Links { get; set; }
    }
}
