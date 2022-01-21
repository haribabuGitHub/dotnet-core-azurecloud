// <copyright company="CSC" file="WIMSTransList.cs">
// Copyright © 2017, CSC
// [Copyright]
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Holds the Values for the Transactions List.
    /// </summary>
    public class WIMSTransList
    {
        /// <summary>
        /// Gets or sets the Control Number of the Transaction.
        /// </summary>
        public string ControlNo { get; set; }

        /// <summary>
        /// Gets or sets the Claim Number for the corresponding Transaction.
        /// </summary>
        public string ClaimNumber { get; set; }

        /// <summary>
        /// Gets or sets the Transaction Date of the Transaction.
        /// </summary>
        public string TransDate { get; set; }
    }
}