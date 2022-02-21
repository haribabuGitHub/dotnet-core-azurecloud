namespace Claims.BusinessRule.DataModel
{
    /// <summary>
    /// Post Mortem Interest Data Model
    /// </summary>
    /// <seealso cref="Riskmaster.BusinessRule.DataModel.RuleEngineBaseModel" />
    public class ProceedDetailDataModel : RuleEngineBaseModel
    {
        /// <summary>
        /// Gets or sets the rc row identifier.
        /// </summary>
        /// <value>
        /// The rc row identifier.
        /// </value>
        public int RcRowId { get; set; }

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        public int StateId { get; set; }

        /// <summary>
        /// Gets or sets the payment amount.
        /// </summary>
        /// <value>
        /// The payment amount.
        /// </value>
        public double PaymentAmount { get; set; }

        /// <summary>
        /// Gets or sets the rate.
        /// </summary>
        /// <value>
        /// The rate.
        /// </value>
        public double Rate { get; set; }

        /// <summary>
        /// Gets or sets the days of interest.
        /// </summary>
        /// <value>
        /// The days of interest.
        /// </value>
        public int DaysOfInterest { get; set; }

        /// <summary>
        /// Gets or sets the type of the product.
        /// </summary>
        /// <value>
        /// The type of the product.
        /// </value>
        public int ProductType { get; set; }

        /// <summary>
        /// Gets or sets the calculation option code.
        /// </summary>
        /// <value>
        /// The calculation option code.
        /// </value>
        public string CalculationOptionCode { get; set; }

        /// <summary>
        /// Gets or sets the amount for manipulation.
        /// </summary>
        /// <value>
        /// The amount for manipulation.
        /// </value>
        public double AmountForManipulation { get; set; }
    }
}
