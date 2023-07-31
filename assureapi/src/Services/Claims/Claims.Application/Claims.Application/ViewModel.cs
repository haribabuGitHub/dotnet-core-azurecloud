namespace Claims.Application
{

    using Claims.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    /// <summary>
    /// The view model class.
    /// </summary>
    public abstract class ViewModel
    {
        /// <summary>
        /// The links
        /// </summary>
        private List<Link> links = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewModel"/> class.
        /// </summary>
        protected ViewModel()
        {
            AssociatedEntities = new Dictionary<string, LinkObject>();
            this.Children = new();
        }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the added by user.
        /// </summary>
        /// <value>
        /// The added by user.
        /// </value>
        public string AddedByUser { get; set; }

        /// <summary>
        /// Gets or sets the associated entities.
        /// </summary>
        /// <value>
        /// The associated entities.
        /// </value>
        [JsonProperty(PropertyName = "_links")]
        public IDictionary<string, LinkObject> AssociatedEntities { get; set; }

        /// <summary>
        /// Gets or sets the children.
        /// </summary>
        /// <value>
        /// The children.
        /// </value>
        public List<Dictionary<string, object>> Children { get; set; }

        /// <summary>
        /// Gets or sets the DTTM RCD added.
        /// </summary>
        /// <value>
        /// The DTTM RCD added.
        /// </value>
        public string DttmRcdAdded { get; set; }

        /// <summary>
        /// Gets or sets the DTTM RCD last upd.
        /// </summary>
        /// <value>
        /// The DTTM RCD last upd.
        /// </value>
        public string DttmRcdLastUpd { get; set; }

        /// <summary>
        /// Gets the hal options.
        /// </summary>
        /// <value>
        /// The hal options.
        /// </value>
        [JsonProperty(PropertyName = "_options")]
        public HalOptions HalOptions => new HalOptions(Links);

        /// <summary>
        /// Gets or sets the is deleted flag.
        /// </summary>
        /// <value>
        /// The is deleted flag.
        /// </value>
        [JsonIgnore]
        public bool? IsDeletedFlag { get; set; }

        /// <summary>
        /// Gets or sets the is from ux.
        /// </summary>
        /// <value>
        /// The is from ux.
        /// </value>
        [JsonIgnore]
        public bool? IsFromUX { get; set; }

        /// <summary>
        /// Gets or sets the links.
        /// </summary>
        /// <value>
        /// The links.
        /// </value>
        public List<Link> Links
        {
            get => links ?? (links = new List<Link>());
            set => links = value;
        }

        /// <summary>
        /// Gets or sets the supplementals.
        /// </summary>
        /// <value>
        /// The supplementals.
        /// </value>
        public List<SupplementalField> Supplementals { get; set; }

        /// <summary>
        /// Gets or sets the system ex data.
        /// </summary>
        /// <value>
        /// The system ex data.
        /// </value>
        public dynamic SysExData { get; set; }

        [JsonIgnore]
        public dynamic SysExDataIC { get; set; }

        /// <summary>
        /// Gets or sets the updated by user.
        /// </summary>
        /// <value>
        /// The updated by user.
        /// </value>
        public string UpdatedByUser { get; set; }

        /// <summary>
        /// Adds the link.
        /// </summary>
        /// <param name="link">The link.</param>
        public void AddLink(Link link)
        {
            Links.Add(link);
        }

        /// <summary>
        /// Shoulds the serialize associated entities.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeAssociatedEntities()
        {
            return !ShouldSerializeHalOptions();
        }

        /// <summary>
        /// Shoulds the serialize hal links.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeHalLinks()
        {
#pragma warning disable S1125 // Boolean literals should not be redundant
            return IsFromUX.HasValue ? !IsFromUX.Value : false;
#pragma warning restore S1125 // Boolean literals should not be redundant
        }

        /// <summary>
        /// Shoulds the serialize hal options.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeHalOptions()
        {
#pragma warning disable S1125 // Boolean literals should not be redundant
            return IsFromUX.HasValue ? !IsFromUX.Value : false;
#pragma warning restore S1125 // Boolean literals should not be redundant
        }

        /// <summary>
        /// Shoulds the serialize links.
        /// </summary>
        /// <returns></returns>
        public bool ShouldSerializeLinks()
        {
            return !ShouldSerializeHalOptions();
        }
    }
}