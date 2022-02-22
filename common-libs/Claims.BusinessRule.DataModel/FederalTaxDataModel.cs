namespace Claims.BusinessRule.DataModel
{
    /// <summary>
    /// Federal Withholding Tax Data Model
    /// </summary>
    public class FederalTaxDataModel : RuleEngineBaseModel
    {
        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The State.
        /// </value>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the process date.
        /// </summary>
        /// <value>
        /// The Process Date.
        /// </value>
        public string ProcessDate { get; set; }
    }

    /// <summary>
    /// Federal Tax
    /// </summary>
    public class FederalTax
    {
        /// <summary>
        /// Gets or sets the FDRL withholding rate.
        /// </summary>
        /// <value>
        /// The FDRL withholding rate.
        /// </value>
        public double FdrlWithholdingRate { get; set; }

        /// <summary>
        /// Gets or sets the ovrrd FDRL withholding rate.
        /// </summary>
        /// <value>
        /// The ovrrd FDRL withholding rate.
        /// </value>
        public double OvrrdFdrlWithholdingRate { get; set; }

        /// <summary>
        /// Gets or sets the withholding entity.
        /// </summary>
        /// <value>
        /// The withholding entity.
        /// </value>
        public int WithholdingEntity { get; set; }
    }
}
