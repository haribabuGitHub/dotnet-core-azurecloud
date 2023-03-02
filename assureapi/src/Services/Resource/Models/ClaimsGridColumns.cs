// <copyright file="ClaimsGridColumns.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Claims.ResourceAPI.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Grid Column details.
    /// </summary>
    public class ClaimsGridColumns
    {
        /// <summary>
        /// Gets or sets a value indicating unique column identifier.
        /// </summary>
        [JsonProperty("colId")]
        public string ColId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating column field.
        /// </summary>
        [JsonProperty("field")]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether column filter flag set or not.
        /// </summary>
        [JsonProperty("allowfilter")]
        public bool Allowfilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating column header name.
        /// </summary>
        [JsonProperty("headerName")]
        public string HeaderName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether hide column flag set or not.
        /// </summary>
        [JsonProperty("hide")]
        public bool Hide { get; set; }

        /// <summary>
        /// Gets or sets a value indicating minimum field width.
        /// </summary>
        [JsonProperty("minWidth")]
        public int MinWidth { get; set; }

        /// <summary>
        /// Gets or sets a value indicating field width.
        /// </summary>
        [JsonProperty("width")]
        public int Width { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether selection flag set or not.
        /// </summary>
        [JsonProperty("selected")]
        public bool Selected { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether selection flag set or not.
        /// </summary>
        [JsonProperty("enableHiding")]
        public bool? EnableHiding { get; set; }

        /// <summary>
        /// Gets or sets a value indicating filter.
        /// </summary>
        public dynamic Filter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets a value indicating sort.
        /// </summary>
        public Sort Sort { get; set; }

        /// <summary>
        /// Gets or sets a value indicating export to col.
        /// </summary>
        [JsonProperty("exportToCol")]
        public dynamic ExportToCol { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enablesorting flag set or not.
        /// </summary>
        public bool EnableSorting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating celltooltip.
        /// </summary>
        public string CellTooltip { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allowcellfocus flag set or not.
        /// </summary>
        public bool AllowCellFocus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enablefiltering flag set or not.
        /// </summary>
        public bool EnableFiltering { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether filterheadertemplate flag set or not.
        /// </summary>
        public string FilterHeaderTemplate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enablecolumnresizing flag set or not.
        /// </summary>
        public bool EnableColumnResizing { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enablecolumnmoving flag set or not.
        /// </summary>
        public bool EnableColumnMoving { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether cellrenderer flag set or not.
        /// </summary>
        [JsonProperty("cellRenderer")]
        public string CellRenderer { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether celleditor flag set or not.
        /// </summary>
        [JsonProperty("cellEditor")]
        public string CellEditor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether visible flag set or not.
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether displayname flag set or not.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether pinnedright flag set or not.
        /// </summary>
        public bool PinnedRight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether pinnedleft flag set or not.
        /// </summary>
        public bool PinnedLeft { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether actions flag set or not.
        /// </summary>
        [JsonProperty("actions")]
        public dynamic Actions { get; set; }
    }
}
