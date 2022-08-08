
namespace Utilities.Application.Models.PolicySystemSetup
{
    using Claims.Models;
    using Newtonsoft.Json;
    public class PolicySystemSetupMapping : ViewModel
    {
        public PolicySystemSetupMapping()
        {
            this.Embedded = new PolicySystemList();
            this.Links = new NavigationLinks();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        [JsonProperty("_embedded")]
        public PolicySystemList Embedded { get; set; }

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
