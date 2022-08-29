using Claims.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Utilities.Application.Models
{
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
