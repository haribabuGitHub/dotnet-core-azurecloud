using System.Collections.Generic;

namespace Utilities.Application.Models
{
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

        /// <summary>
        /// Gets or sets Icon Name.
        /// </summary>
        public string IconName { get; set; }

        /// <summary>
        /// Gets or sets List of SubMenu.
        /// </summary>
        public List<MenuItem> SubMenu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether hide In Small Device.
        /// </summary>
        public bool IsHideSM { get; set; }

        /// <summary>
        /// Gets or sets Css Class.
        /// </summary>
        public string CssClass { get; set; }

        /// <summary>
        /// Gets or sets Params.
        /// </summary>
        public string Params { get; set; }
    }

}
