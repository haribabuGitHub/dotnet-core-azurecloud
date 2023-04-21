// <copyright file="Taxoffset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaxoffsetMapping
{
    using System.Collections.Generic;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// The Taxoffset Class.
    /// </summary>
    public class Taxoffset
    {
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

    }
}