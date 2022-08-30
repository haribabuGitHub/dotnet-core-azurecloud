// <copyright file="MappedReserves.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;

    public class MappedReserves : ViewModel
    {
        public MappedReserves()
        {
            this.Embedded = new ReserveList();
            this.Links = new NavigationLinks();
        }

        /// <summary>Gets or sets the embedded.</summary>
        /// <value>The embedded.</value>
        [JsonProperty("_embedded")]
        public ReserveList Embedded { get; set; }

        /// <summary>Gets or sets the links.</summary>
        /// <value>The links.</value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
