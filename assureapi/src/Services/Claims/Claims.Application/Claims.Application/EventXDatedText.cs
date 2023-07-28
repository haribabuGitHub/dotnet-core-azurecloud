namespace Claims.Application
{
    public class EventXDatedText : ViewModel
    {
        /// <summary>
        /// Gets or sets the dated text.
        /// </summary>
        /// <value>
        /// The dated text.
        /// </value>
        public string DatedText { get; set; }

        /// <summary>
        /// Gets or sets the dated text_ HTML comments.
        /// </summary>
        /// <value>
        /// The dated text_ HTML comments.
        /// </value>
        public string DatedText_HTMLComments { get; set; }

        /// <summary>
        /// Gets or sets the date entered.
        /// </summary>
        /// <value>
        /// The date entered.
        /// </value>
        [DataType(DataType.Date)]
        public string DateEntered { get; set; }

        /// <summary>
        /// Gets or sets the entered by user.
        /// </summary>
        /// <value>
        /// The entered by user.
        /// </value>
        public string EnteredByUser { get; set; }

        /// <summary>
        /// Gets or sets the ev dt row identifier.
        /// </summary>
        /// <value>
        /// The ev dt row identifier.
        /// </value>
        public int EvDtRowId { get; set; }

        /// <summary>
        /// Gets or sets the event identifier.
        /// </summary>
        /// <value>
        /// The event identifier.
        /// </value>
        public int EventId { get; set; }
        /// <summary>
        /// Gets or sets the time entered.
        /// </summary>
        /// <value>
        /// The time entered.
        /// </value>
        [DataType(DataType.Time)]
        public string TimeEntered { get; set; }
    }
}