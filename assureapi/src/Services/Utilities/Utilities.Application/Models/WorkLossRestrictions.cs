// <copyright file="WorkLossRestrictions.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    /// <summary>
    /// The WorkLossRestrictions Class.
    /// </summary>
    public class WorkLossRestrictions : ViewModel
    {
        /// <summary>
        /// The LineofBusinessId.
        /// </summary>
        public int LineofBusinessId { get; set; }

        /// <summary>
        /// The LineofBusiness.
        /// </summary>
        public string LineofBusiness { get; set; }

        /// <summary>
        /// The Record Type.
        /// </summary>
        public string RecordType { get; set; }

        /// <summary>
        /// The TransactionType Id.
        /// </summary>
        public int TransactionTypeId { get; set; }

        /// <summary>
        /// The TransactionType.
        /// </summary>
        public string TransactionType { get; set; }

        /// <summary>
        /// The RowId.
        /// </summary>
        public int RowId { get; set; }

    }
}
