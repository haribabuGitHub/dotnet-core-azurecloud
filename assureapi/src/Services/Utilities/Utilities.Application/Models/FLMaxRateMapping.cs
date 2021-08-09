namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    /// <summary>
    ///   FLMaxRateMapping.
    /// </summary>
    public class FLMaxRateMapping
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MaxRateMapping"/> class.
        /// </summary>
        public FLMaxRateMapping()
        {
            this.Embedded = new FLMaxRateList();
            this.Links = new NavigationLinks();
            this.Options = new Options();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public FLMaxRateList Embedded { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>Gets or sets the options.</summary>
        /// <value>The options.</value>
        [JsonProperty("_options")]
        public Options Options { get; set; }
    }
}