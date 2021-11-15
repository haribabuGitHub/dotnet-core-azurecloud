using Claims.Models;
using Newtonsoft.Json;

namespace Utilities.Application.Models
{
    /// <summary>
    /// OSHA Reports Details class.
    /// </summary>
    public class OshaReportsSetups : ViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OshaReportsSetups"/> class.
        /// </summary>
        public OshaReportsSetups()
        {
            this.Embedded = new OshaReportsList();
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
        public OshaReportsList Embedded { get; set; }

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