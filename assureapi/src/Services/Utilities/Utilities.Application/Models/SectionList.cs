namespace Utilities.Application.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Section List.
    /// </summary>
    public class SectionList
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SectionList"/> class.
        /// </summary>
        public SectionList()
        {
            this.List = new List<SectionDetails>();
        }

        /// <summary>
        /// Gets or sets the embedded.
        /// </summary>
        /// <value>
        /// The embedded.
        /// </value>
        public List<SectionDetails> List { get; set; }
    }
}