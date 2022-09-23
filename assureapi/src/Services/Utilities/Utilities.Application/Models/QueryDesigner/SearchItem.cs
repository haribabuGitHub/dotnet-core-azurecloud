// <copyright file="SearchItem.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// SearchItem.
    /// </summary>
    /// 
    [JsonObject(IsReference = true)]
    public class SearchItem
    {
        
        /// <summary>
        /// Gets or sets Search Name.
        /// </summary>
        public string SearchName { get; set; }

        /// <summary>
        /// Gets or sets SearchId.
        /// </summary>
        public string SearchId { get; set; }

        /// <summary>
        /// Gets or sets Category Name.
        /// </summary>
        public string CatName { get; set; }

        /// <summary>
        /// Gets or sets Category Title.
        /// </summary>
        public string CatTitle { get; set; }

        /// <summary>
        /// Gets or sets CategoryId.
        /// </summary>
        public string CatId { get; set; }
        
        /// <summary>
        /// Gets or sets List of SubMenu.
        /// </summary>
        public List<SearchItem> SearchCategoryList { get; set; }
    }
}
