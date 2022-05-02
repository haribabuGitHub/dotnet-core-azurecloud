namespace Claims.ExtractTool.Models
{
    public class SearchResult
    {
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>
        /// The list.
        /// </value>
        public dynamic List { get; set; }

        /// <summary>
        /// Gets or sets the additional parameters.
        /// </summary>
        /// <value>
        /// The additional parameters.
        /// </value>
        public SearchAdditionalParameters AdditionalParams { get; set; }
    }
}
