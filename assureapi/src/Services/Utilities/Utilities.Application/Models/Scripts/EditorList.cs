namespace Utilities.Application.Models.Scripts
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Editor List.
    /// </summary>
    public class EditorList
    {
        /// <summary>
        /// Gets or sets helps.
        /// </summary>
        public List<Script> List { get; set; }

        public int RowStart { get; set; }

        public int RowEnd { get; set; }

        public int TotalRecords { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }
    }
}
