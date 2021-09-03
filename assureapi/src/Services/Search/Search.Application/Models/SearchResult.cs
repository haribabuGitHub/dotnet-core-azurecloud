using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Claims.Models;



namespace Search.Application.Models
{
    public class SearchResult
    {
        [JsonProperty("_embedded")]
        public Results SearchResults { get; set; }

        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
