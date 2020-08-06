namespace Claims.Models
{
    public class Link
    {
        /// <summary>
        /// Gets or sets Rel.
        /// </summary>
        public string Rel { get; set; }

        /// <summary>
        /// Gets or sets Method.
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// Gets or sets Schema.
        /// </summary>
        public object Schema { get; set; }

        /// <summary>
        /// Gets or sets Href.
        /// </summary>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets Title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }
    }
}