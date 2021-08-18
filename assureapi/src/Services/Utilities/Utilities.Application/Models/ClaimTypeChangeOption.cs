// <copyright file="ClaimTypeChangeOption.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using Utilities.Application.Models.ClaimTypeChange;

    public class ClaimTypeChangeOption : ViewModel
    {

        public ClaimTypeChangeOption()
        {
            this.Embedded = new ListClaimType();
            this.Links = new NavigationLinks();
        }

        [JsonProperty("_embedded")]
        public ListClaimType Embedded { get; set; }

        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

    }
}