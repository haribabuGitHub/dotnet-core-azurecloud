using System.Collections.Generic;

namespace Utilities.Application.Models.IAIABCFunds
{
    /// <summary>
    /// The IAIABCFundsList class.
    /// </summary>
    public class IaIabcFundsList
    {
        /// <summary>
        /// The IAIABC Benifits.
        /// </summary>
        public List<IaIabcFundsBenifits> IAIABCBenifits { get; set; }

        /// <summary>
        /// The IAIABC Paid to date.
        /// </summary>
        public List<IaIabcFundsPtdType> IAIABCPTD { get; set; }

    }
}
