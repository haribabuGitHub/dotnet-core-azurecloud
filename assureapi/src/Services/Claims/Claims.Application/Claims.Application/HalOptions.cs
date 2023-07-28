using Claims.Models;
using System.Collections.Generic;

namespace Claims.Application
{
    public class HalOptions
    {
        /// <summary>
        /// Create the options class instance.
        /// </summary>
        /// <param name="links"></param>
        public HalOptions(List<Link> links)
        {
            Links = links;
        }
        /// <summary>
        /// List of links for related object.
        /// </summary>
        public List<Link> Links { get; set; }

        /// <summary>
        /// The schema of resource.
        /// </summary>
        public object Properties { get; set; }

        /// <summary>
        /// The resource title.
        /// </summary>
        public string Title { get; set; }

        public bool ShouldSerializeproperties()
        {
            return !(Properties is null);
        }

        public bool ShouldSerializeTitle()
        {
            return !string.IsNullOrEmpty(Title);
        }
    }
}