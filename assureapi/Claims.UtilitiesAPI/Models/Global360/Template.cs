namespace Claims.UtilitiesAPI.Models.Global360
{
    /// <summary>
    /// Template Class.
    /// </summary>
    public class Template
    {
        /// <summary>
        /// Gets or sets Template title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets Template link.
        /// </summary>
        public string Href { get; set; }

        /// <summary>
        /// Gets or sets assure claims unique identifier.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets Global 360 unique identifier.
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets whether it is FNOL template or not.
        /// </summary>
        public bool IsFnolTemplate { get; set; }

        /// <summary>
        /// Gets or Sets Request of Evidence link.
        /// </summary>
        public string RFE { get; set; }

    }
}
