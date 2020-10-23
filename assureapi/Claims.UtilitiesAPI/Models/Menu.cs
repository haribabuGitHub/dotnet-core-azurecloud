using Claims.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.UtilitiesAPI.Models
{
    /// <summary>
    /// Menu Item List.
    /// </summary>
    public class MenuList
    {
        /// <summary>
        /// Gets or sets Links.
        /// </summary>
        [JsonProperty("_links")]
        public NavigationLinks Links { get; set; }

        /// <summary>
        /// Gets or sets Embedded.
        /// </summary>
        [JsonProperty("_embedded")]
        public Menu Embedded { get; set; }
    }

    /// <summary>
    /// Menu.
    /// </summary>
    public class Menu
    {
        /// <summary>
        /// Gets or sets menu list.
        /// </summary>
        public List<MenuItem> MenuList { get; set; }
    }

    /// <summary>
    /// Menu Items.
    /// </summary>
    public class MenuItem
    {
        /// <summary>
        /// Gets or sets title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Visible.
        /// </summary>
        public string Visible { get; set; }

        /// <summary>
        /// Gets or sets System Name.
        /// </summary>
        public string SystemName { get; set; }


        /// <summary>
        /// Gets or sets System Module Name.
        /// </summary>
        public string SystemModuleName { get; set; }

        /// <summary>
        /// Gets or sets Href URL.
        /// </summary>
        public string Href { get; set; }
    }

}
