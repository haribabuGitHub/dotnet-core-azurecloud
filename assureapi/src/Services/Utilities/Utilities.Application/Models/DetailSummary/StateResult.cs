using Newtonsoft.Json;

namespace Utilities.Application.Models.DetailSummary
{
    /// <summary>
    /// Gets State Result.
    /// </summary>
    public class StateResult
    {
        public StateResult()
        {
            this.ColId = string.Empty;
            this.Field = string.Empty;
            this.HeaderName = string.Empty;
            this.Width = 0;
            this.MinWidth = 0;
            this.Enablehiding = false;
            this.Allowfilter = false;
        }
        /// <summary>
        /// Gets or sets the colId.
        /// </summary>
        [JsonProperty("colId")]
        public string ColId { get; set; }

        /// <summary>
        /// Gets or sets the enablehiding.
        /// </summary>
        [JsonProperty("enablehiding")]
        public bool Enablehiding { get; set; }

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        [JsonProperty("field")]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the allowfilter.
        /// </summary>
        [JsonProperty("allowfilter")]
        public bool Allowfilter { get; set; }

        /// <summary>
        /// Gets or sets the headerName.
        /// </summary>
        [JsonProperty("headerName")]
        public string HeaderName { get; set; }

        /// <summary>
        /// Gets or sets the minwidth.
        /// </summary>
        [JsonProperty("minWidth")]
        public int MinWidth { get; set; }

        /// <summary>
        /// Gets or sets the minwidth.
        /// </summary>
        [JsonProperty("width")]
        public int Width { get; set; }

    }
}