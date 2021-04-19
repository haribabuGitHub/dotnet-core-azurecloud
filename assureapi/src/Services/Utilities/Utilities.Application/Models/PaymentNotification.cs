// <copyright file="PaymentNotification.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    /// <summary>
    /// Payment Notification Model Class.
    /// </summary>
    public class PaymentNotification
    {
        /// <summary>
        /// Gets or sets payment Row ID.
        /// </summary>
        public int PaymentRowId { get; set; }

        /// <summary>
        /// Gets or sets user Id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets user Name.
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets lob Code.
        /// </summary>
        public int LobCode { get; set; }

        /// <summary>
        /// Gets or sets line Of Business.
        /// </summary>
        public string LineOfBusiness { get; set; }

        /// <summary>
        /// Gets or sets notify Period Id.
        /// </summary>
        public int NotifyPeriodId { get; set; }

        /// <summary>
        /// Gets or sets Notify Period.
        /// </summary>
        public string NotifyPeriod { get; set; }

        /// <summary>
        /// Gets or sets Criteria Date Id.
        /// </summary>
        public int CriteriaDateId { get; set; }

        /// <summary>
        /// Gets or sets Criteria Date.
        /// </summary>
        public string CriteriaDate { get; set; }
    }
}
