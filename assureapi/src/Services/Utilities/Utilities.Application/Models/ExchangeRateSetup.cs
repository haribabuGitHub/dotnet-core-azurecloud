// <copyright file="ExchangeRateSetup.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
    /// <summary>
    /// The ExchangeRateSetup Class.
    /// </summary>
    public class ExchangeRateSetup : ViewModel
    {
        /// <summary>
        /// The SourceCurrency Identifier.
        /// </summary>
        public int SourceCurrencyId { get; set; }

        /// <summary>
        /// The Source Currency.
        /// </summary>
        public string SourceCurrency { get; set; }

        /// <summary>
        /// The DestinationCurrency Identifier.
        /// </summary>
        public int DestinationCurrencyId { get; set; }

        /// <summary>
        /// The Destination Currency.
        /// </summary>
        public string DestinationCurrency { get; set; }

        /// <summary>
        /// The Exchange Rate.
        /// </summary>
        public string ExchangeRate { get; set; }

        /// <summary>
        /// The Row Identifier.
        /// </summary>
        public int RowId { get; set; }

    }
}
