using Newtonsoft.Json;
using System.Collections.Generic;

namespace Utilities.Application.Models.DetailSummary
{

    /// <summary>
    /// Gets Grid Column List.
    /// </summary>
    public class GridColumnResult : ViewModel
    {
        public GridColumnResult()
        {
            this.Columns = new List<StateResult> { new StateResult() };
        }
        /// <summary>
        /// Gets or sets the column list.
        /// </summary>
        [JsonProperty("columns")]
        public List<StateResult> Columns { get; set; }
    }
}