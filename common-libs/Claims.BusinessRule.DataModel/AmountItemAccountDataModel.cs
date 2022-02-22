namespace Claims.BusinessRule.DataModel
{
    /// <summary>
    /// Amount Item Account Data Model
    /// </summary>
    public class AmountItemAccountDataModel : RuleEngineBaseModel
    {
        /// <summary>
        /// Gets or sets the Company Code.
        /// </summary>
        /// <value>
        /// The Company Code.
        /// </value>
        public string CompanyCode { get; set; }

        /// <summary>
        /// Gets or sets the Amount Item Type.
        /// </summary>
        /// <value>
        /// The Amount Item Type
        /// </value>
        public string AmountItemType { get; set; }

        /// <summary>
        /// Gets or sets the Account Journal.
        /// </summary>
        /// <value>
        /// The Account Journal
        /// </value>
        public string AccountJournal { get; set; }
    }    
}
