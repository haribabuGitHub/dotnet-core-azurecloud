using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models.TaxoffsetMapping
{

    public class TaxoffsetListMapping
    {
        public TaxoffsetListMapping()
        {
            this.Embedded = new Taxoffset();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// The TaxOffset.
        /// </summary>
        [JsonProperty("_embedded")]
        public Taxoffset Embedded { get; set; }

        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();
    }
}