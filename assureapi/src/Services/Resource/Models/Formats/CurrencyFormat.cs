// <copyright file="CurrencyFormat.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Resource.API.Models.Formats
{
    /// <summary>
    /// Class containing the currency details.
    /// </summary>
    public class CurrencyFormat
    {
        /// <summary>
        /// Gets or sets the currency short code.
        /// </summary>
        public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the currency code id.
        /// </summary>
        public int CodeId { get; set; }

        /// <summary>
        /// Gets or sets the currency description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the currency symbol.
        /// </summary>
        public string CurrencySymbol { get; set; }
    }
}
