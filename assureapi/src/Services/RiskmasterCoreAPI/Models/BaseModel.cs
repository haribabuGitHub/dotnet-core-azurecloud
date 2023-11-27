using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ElasticSearchAPI.Models
{
    public abstract class BaseModel
    {

    }

    public class HalOptions
    {
        /// <summary>
        /// Create the options class instance.
        /// </summary>
        /// <param name="links"></param>
        public HalOptions(List<Link> links)
        {
            this.Links = links;
        }
        /// <summary>
        /// List of links for related object.
        /// </summary>
        public List<Link> Links { get; set; }

        /// <summary>
        /// The schema of resource.
        /// </summary>
        public object properties { get; set; }

        /// <summary>
        /// The resource title.
        /// </summary>
        public string Title { get; set; }
    }

    public class Link
    {
        public string Href { get; set; }
        public string Rel { get; set; }
        public string Method { get; set; }
        public int RecordId { get; set; }
        public object Schema { get; set; }
        public string Title { get; set; }
    }
}
