// <copyright file="WorkersCompTransRow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.WorkersCompTrans
{
   
    /// <summary>
    /// The WorkersCompTransRow Class.
    /// </summary>
    public class WorkersCompTransRow
    {
        /// <summary>
        /// Gets or sets RowValue .
        /// </summary>
        public int RowValue { get; set; }

        /// <summary>
        /// Gets or sets WCBenefitTypeId .
        /// </summary>
        public int WCBenefitTypeId { get; set; }

        /// <summary>
        /// Gets or sets WCTransactionType .
        /// </summary>
        public string WCBenefitType { get; set; }

        /// <summary>
        /// Gets or sets WCTransactionTypeID .
        /// </summary>
        public int WCTransactionTypeID { get; set; }

        /// <summary>
        /// Gets or sets WCTransactionType .
        /// </summary>
        public string WCTransactionType { get; set; }

        /// <summary>
        /// Gets or sets UseCalc .
        /// </summary>
        public string UseCalc { get; set; }
    }
}
