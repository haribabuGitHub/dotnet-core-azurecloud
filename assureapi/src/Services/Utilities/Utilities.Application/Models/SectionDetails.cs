using Newtonsoft.Json;

namespace Utilities.Application.Models
{

    /// <summary>
    /// Section Details.
    /// </summary>
    public class SectionDetails
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SectionDetails"/> class.
        /// </summary>
        public SectionDetails()
        {
            this.Name = string.Empty;
            this.Href = string.Empty;
            this.Section = string.Empty;
            this.SubSection = string.Empty;
            this.Title = string.Empty;
            this.GroupName = string.Empty;
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the section.
        /// </summary>
        /// <value>
        /// The section.
        /// </value>
        public string Section { get; set; }

        /// <summary>
        /// Gets or sets the section.
        /// </summary>
        /// <value>
        /// The section.
        /// </value>
        public string SubSection { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the page identifier.
        /// </summary>
        /// <value>
        /// The page identifier.
        /// </value>
        public int PageId { get; set; }

        /// <summary>
        /// Gets or sets the sub section.
        /// </summary>
        /// <value>
        /// The sub section.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the group name.
        /// </summary>
        /// <value>
        /// The group name.
        /// </value>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the resource key.
        /// </summary>
        /// <value>
        /// The resource key.
        /// </value>
        [JsonIgnore]
        public string ResourceKey { get; set; }

        /// <summary>
        /// Gets or sets the language identifier.
        /// </summary>
        /// <value>
        /// The language identifier.
        /// </value>
        [JsonIgnore]
        public int LanguageId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is group.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is group; otherwise, <c>false</c>.
        /// </value>
        [JsonIgnore]
        public bool IsGroup { get; set; }
    }
}