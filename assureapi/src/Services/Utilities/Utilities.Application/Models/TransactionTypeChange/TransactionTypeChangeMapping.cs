// <copyright file="TransactionTypeChangeMapping.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TransactionTypeChange
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    public class TransactionTypeChangeMapping
    {
        public List<TransactionTypeChangeModel> TransactionTypeChangeModel { get; set; }

        /// <summary>
        /// TransactionType dropdown
        /// </summary>
        public List<ComboItems> TransactionType { get; set; }


        /// <summary>
        /// The links object.
        /// </summary>
        [JsonProperty("_links")]
        public Claims.Models.NavigationLinks Links { get; set; }

        /// <summary>
        /// The options list.
        /// </summary>
        [JsonProperty("_options")]
        public Options Options { get; set; } = new Options();

        /// <summary>Gets or sets the Payment Control Number.</summary>
        /// <value>The Payment Control Number.</value>
        public string PaymentControlNo { get; set; }

        /// <summary>Gets or sets the Payee.</summary>
        /// <value>The Payee.</value>
        public string Payee { get; set; }


        public Claims.Models.Lookups PaymentControlNumber { get; set; }


    }
}
