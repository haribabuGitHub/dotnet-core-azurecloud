// <copyright company="DXC" file="PageNavigationLinks.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
namespace Claims.OrganisationHierarchyAPI.Models
{
    /// <summary>
    /// PageNavigationLinks class.
    /// </summary>
    public class NavigationLinks
    {
        /// <summary>
        /// Gets or sets the self.
        /// </summary>
        /// <value>
        /// The self.
        /// </value>
        public Self Self { get; set; }

        /// <summary>
        /// Gets or sets the first.
        /// </summary>
        /// <value>
        /// The first.
        /// </value>
        public First First { get; set; }

        /// <summary>
        /// Gets or sets the previous.
        /// </summary>
        /// <value>
        /// The previous.
        /// </value>
        public Prev Prev { get; set; }

        /// <summary>
        /// Gets or sets the next.
        /// </summary>
        /// <value>
        /// The next.
        /// </value>
        public Next Next { get; set; }

        /// <summary>
        /// Gets or sets the last.
        /// </summary>
        /// <value>
        /// The last.
        /// </value>
        public Last Last { get; set; }
    }

    /// <summary>
    /// Get set Self Page URL
    /// </summary>
    public class Self
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set First Page URL.
    /// </summary>
    public class First
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Prev Page URL.
    /// </summary>
    public class Prev
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Next Page URL.
    /// </summary>
    public class Next
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Last Page URL.
    /// </summary>
    public class Last
    {
        public string Href { get; set; }
    }


}
