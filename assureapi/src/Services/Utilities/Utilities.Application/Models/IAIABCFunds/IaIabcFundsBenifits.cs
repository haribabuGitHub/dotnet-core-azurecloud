namespace Utilities.Application.Models.IAIABCFunds
{
    /// <summary>
    /// The IAIABCFundsBenifits Class.
    /// </summary>
    public class IaIabcFundsBenifits : ViewModel
    {
        /// <summary>
        /// The Benifits Row Identifier.
        /// </summary>
        public int BenefitsRowId { get; set; }

        /// <summary>
        /// The IAIABC Benefits Type Id.
        /// </summary>
        public int IAIABCBenefitTypeId { get; set; }


        /// <summary>
        /// The IAIABC Benefits Type.
        /// </summary>
        public string IAIABCBenefitType { get; set; }

        /// <summary>
        /// The IAIABC Transaction Type Id.
        /// </summary>
        public int IAIABCTransactionTypeId { get; set; }


        /// <summary>
        /// The IAIABC Transaction Type.
        /// </summary>
        public string IAIABCTransactionType { get; set; }

    }
}
