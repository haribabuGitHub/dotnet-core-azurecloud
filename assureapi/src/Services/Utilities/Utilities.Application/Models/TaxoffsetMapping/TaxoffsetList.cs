// <copyright file="TaxoffsetList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaxoffsetMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;
    /// <summary>
    /// The TaxoffsetList class.
    /// </summary>
    public class TaxoffsetList
    {
        /// <summary>
        /// Country.
        /// </summary>
        public int CountryId { get; set; }

        /// <summary>
        /// Country Name.
        /// </summary>
        public string Country;

        /// <summary>
        /// The CountryList.
        /// </summary>
        public List<ComboItems> CountryList { get; set; }

        /// <summary>
        /// The TaxMapValues.
        /// </summary>
        public List<StateTax> StateTaxList { get; set; }

        /// <summary>
        /// The Transactions.
        /// </summary>
        public List<ComboItems> Transactions { get; set; }

        /// <summary>
        /// The States.
        /// </summary>
        public List<ComboItems> States { get; set; }

        /// <summary>
        /// The Offsets.
        /// </summary>
        public List<Offset> Offsets { get; set; }

        /// <summary>
        /// The FederalsTax.
        /// </summary>
        public List<Federal> FederalsTaxList { get; set; }

    }
}
