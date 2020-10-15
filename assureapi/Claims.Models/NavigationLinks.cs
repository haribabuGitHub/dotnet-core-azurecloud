// <copyright file="NavigationLinks.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Claims.Models
{
    /// <summary>
    /// PageNavigationLinks class.
    /// </summary>
    public class NavigationLinks
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationLinks"/> class.
        /// </summary>
        public NavigationLinks()
        {
            this.Self = new Self();
            this.First = new First();
            this.Prev = new Prev();
            this.Next = new Next();
            this.Last = new Last();
            this.Item = new List<HrefLink>();
        }

        /// <summary>
        /// Gets or sets the self.
        /// </summary>
        /// <value>
        /// The self.
        /// </value>
        public Self Self { get; set; }


        public bool ShouldSerializeFirst()
        {
            return !string.IsNullOrEmpty(this.First.Href);
        }

        public bool ShouldSerializePrev()
        {
            return !string.IsNullOrEmpty(this.Prev.Href);
        }

        public bool ShouldSerializeNext()
        {
            return !string.IsNullOrEmpty(this.Next.Href);
        }


        public bool ShouldSerializeLast()
        {
            return !string.IsNullOrEmpty(this.Last.Href);
        }

        public bool ShouldSerializeItem()
        {
            if (ReferenceEquals(this.Item, null) || this.Item.Count <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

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

        public List<HrefLink> Item { get; set; }
    }

    /// <summary>
    /// Get set Self Page URL.
    /// </summary>
    public class Self
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Self"/> class.
        /// </summary>
        public Self()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }

    }

    /// <summary>
    /// Get set First Page URL.
    /// </summary>
    public class First
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="First"/> class.
        /// </summary>
        public First()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
         
    }

    /// <summary>
    /// Get set Prev Page URL.
    /// </summary>
    public class Prev
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Prev"/> class.
        /// </summary>
        public Prev()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Next Page URL.
    /// </summary>
    public class Next
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Next"/> class.
        /// </summary>
        public Next()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Last Page URL.
    /// </summary>
    public class Last
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Last"/> class.
        /// </summary>
        public Last()
        {
            this.Href = string.Empty;
        }

        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }

    /// <summary>
    /// HrefLink.
    /// </summary>
    public class HrefLink
    {
        /// <summary>
        /// Gets or sets the href.
        /// </summary>
        /// <value>
        /// The href.
        /// </value>
        public string Href { get; set; }
    }
}
