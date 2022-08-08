// <copyright file="LossCodeMappingData.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// List containing the mapping data.
    /// </summary>
    public class LossCodeMappingData
    {
        public LossCodeMappingData()
        {
            this.Embedded = new MappingData();
            this.Links = new NavigationLinks();
        }

        /// <summary>Gets or sets the embedded.</summary>
        /// <value>The embedded.</value>
        [JsonProperty("_embedded")]
        public MappingData Embedded { get; set; }

        /// <summary>Gets or sets the links.</summary>
        /// <value>The links.</value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
