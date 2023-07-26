// <copyright file="TransactionTypeChange.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.Models;

namespace Utilities.Application.Models.TransactionTypeChange
{
    public class TransactionTypeChangeModel
    {
        

        /// <summary>Gets or sets the Transaction Type.</summary>
        /// <value>The Transaction Type.</value>
        public string TransactionType { get; set; }

        /// <summary>Gets or sets the Reserve Data.</summary>
        /// <value>The Reserve Data.</value>
        public string ReserveData { get; set; }

        /// <summary>Gets or sets the From Date.</summary>
        /// <value>From Date.</value>
        public string FromDate { get; set; }

        /// <summary>Gets or sets the To Date.</summary>
        /// <value>To Date.</value>
        public string ToDate { get; set; }

        /// <summary>Gets or sets the Id for ReserveData.</summary>
        /// <value>The TransDetailId.</value>
        public string TransDetailId { get; set; }

        /// <summary>Gets or sets the TransCode.</summary>
        /// <value>TransCode.</value>
        public string Transcode { get; set; }

        public string FromDateDis { get; set; }

        public string ToDateDis { get; set; }


    }
}
