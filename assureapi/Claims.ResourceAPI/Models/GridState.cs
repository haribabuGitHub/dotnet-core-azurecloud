using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Claims.ResourceAPI.Models
{
    public class GridState
    {

        /// <summary>
        /// List of Columns.
        /// </summary>
        public List<GridColumn> columns { get; set; }
    }

    public class GridColumn
    {
        /// <summary>
        /// Field.
        /// </summary>
        public string field { get; set; }

        public string colId { get; set; }
        public string type { get; set; }

        public string width { get; set; }
        public string minWidth { get; set; }

        public string maxWidth { get; set; }
        public string flex { get; set; }
        public bool filter { get; set; }
        public string filterParams { get; set; }
        public bool hide { get; set; }
        public string pinned { get; set; }
        public bool lockPinned { get; set; }
        public bool lockVisible { get; set; }
        public bool lockPosition { get; set; }
        public string sort { get; set; }
        public string resizable { get; set; }
        public string headerTooltip { get; set; }
        public string tooltipField { get; set; }
        public string checkboxSelection { get; set; }
        public string cellStyle { get; set; }
        public string cellClass { get; set; }
        public bool editable { get; set; }
        public bool autoHeight { get; set; }
    }

    public class sort
    {

        /// <summary>
        /// Direction.
        /// </summary>
        public string direction { get; set; }

        /// <summary>
        /// priority.
        /// </summary>
        public string priority { get; set; }
    }
}
