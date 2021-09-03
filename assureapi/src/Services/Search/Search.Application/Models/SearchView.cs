namespace Search.Application.Models
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// Serach View Model.
    /// </summary>
    public class SearchView
    {
        /// <summary>
        /// Gets or Sets search view id.
        /// </summary>
        public int ViewId { get; set; }

        /// <summary>
        /// Gets or Sets search view name.
        /// </summary>
        public string SearchViewName { get; set; }

        /// <summary>
        /// Gets or Sets search view category id.
        /// </summary>
        public int CatId { get; set; }

        /// <summary>
        /// Gets or Sets search view description.
        /// </summary>
        public string ViewDesc { get; set; }

        /// <summary>
        /// Gets or Sets a value indicating wether search is marked as dynamic.
        /// </summary>
        public bool IsDynamicSearch { get; set; }

        /// <summary>
        /// Gets or sets search view options.
        /// </summary>
        public Options Options { get; set; }
    }

    /// <summary>
    /// Search View List.
    /// </summary>
    public class ViewList
    {
        /// <summary>
        /// Gets or Sets view list.
        /// </summary>
        public List<SearchView> Views { get; set; }
    }
}
