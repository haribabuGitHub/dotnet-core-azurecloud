namespace Utilities.Application.Models.IAIABCFunds
{
    /// <summary>
    /// The IAIABCFunds paid to date Type class
    /// </summary>
    public class IaIabcFundsPtdType
    {

        /// <summary>
        /// The TransactionType Row Identifier.
        /// </summary>
        public int PaidToDatRowId { get; set; }

        /// <summary>
        /// The Transaction Paid to Date Type Id.
        /// </summary>
        public int IAIABCPTDTypeId { get; set; }

        /// <summary>
        /// The Transaction Paid to Date Type.
        /// </summary>
        public string IAIABCPTDType { get; set; }

        /// <summary>
        /// The IAIABC PaidToDate Transaction Type Id.
        /// </summary>
        public int IAIABCPaidToDatTransactionTypeId { get; set; }

        /// <summary>
        /// The IAIABC PaidToDate Transaction Type.
        /// </summary>
        public string IAIABCPaidToDatTransactionType { get; set; }

    }
}
