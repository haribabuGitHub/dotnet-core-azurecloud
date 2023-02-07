namespace Utilities.Application.Models
{
    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    public class HistoryTrackingPurgeModel : ViewModel
    {
        public HistoryTrackingPurgeModel()
        {
            this.Embedded = new PurgeTables();
            this.Links = new NavigationLinks();
            this.TableNames = new List<ComboItems>();
        }

        /// <summary>Gets or sets the embedded.</summary>
        /// <value>The embedded.</value>
        [JsonProperty("_embedded")]
        public PurgeTables Embedded { get; set; }

        public List<ComboItems> TableNames { get; set; }
        public string TableId { get; set; }
        public string TableName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string RecordId { get; set; }

        /// <summary>Gets or sets the links.</summary>
        /// <value>The links.</value>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }
    }
}
