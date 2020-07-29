// <copyright file="PageNavigationLinks.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.CodesAPI.Models
{
    /// <summary>
    /// Page Navigation Links.
    /// </summary>
    public class PageNavigationLinks
    {
        /// <summary>
        /// Gets or sets Self.
        /// </summary>
        public Self Self { get; set; }

        /// <summary>
        /// Gets or sets First.
        /// </summary>
        public First First { get; set; }

        /// <summary>
        /// Gets or sets Prev.
        /// </summary>
        public Prev Prev { get; set; }

        /// <summary>
        /// Gets or sets Next.
        /// </summary>
        public Next Next { get; set; }

        /// <summary>
        /// Gets or sets Last.
        /// </summary>
        public Last Last { get; set; }
    }

    /// <summary>
    /// Self.
    /// </summary>
    public class Self
    {
        /// <summary>
        /// Gets or sets Href.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    ///  First.
    /// </summary>
    public class First
    {
        /// <summary>
        /// Gets or sets page hrer.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// Prev.
    /// </summary>
    public class Prev
    {
        /// <summary>
        /// Gets or sets page hrer.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// Next.
    /// </summary>
    public class Next
    {
        /// <summary>
        /// Gets or sets page hrer.
        /// </summary>
        public string Href { get; set; }
    }

    /// <summary>
    /// Last.
    /// </summary>
    public class Last
    {
        /// <summary>
        /// Gets or sets page hrer.
        /// </summary>
        public string Href { get; set; }
    }
}
