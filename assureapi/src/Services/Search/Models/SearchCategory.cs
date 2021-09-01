namespace Search.API.Models
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// Serach Category Model
    /// </summary>
    public class SearchCategory
    {
        /// <summary>
        /// Gets or sets search category id.
        /// </summary>
        public int CatId { get; set; }

        /// <summary>
        /// Gets or sets search category name.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets search category description.
        /// </summary>
        public string CategoryDescription { get; set; }

        /// <summary>
        /// Gets or sets search category options.
        /// </summary>
        public Options Options { get; set; }
    }

    /// <summary>
    /// Search Category List.
    /// </summary>
    public class CategoryList
    {
        /// <summary>
        /// Gets or Sets categories list.
        /// </summary>
        public List<SearchCategory> Categories { get; set; }
    }
}
