// <copyright file="StateTax.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaxoffsetMapping
{
    using Utilities.Application.Models.Common;

    public class StateTax
    {
        /// <summary>
        /// The StateValue.
        /// </summary>
        public string StateValue { get; set; }

        /// <summary>
        /// The State Id.
        /// </summary>
        public int StateId { get; set; }

        /// <summary>
        /// The State.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// The Tax Percent.
        /// </summary>
        public double TaxPercent { get; set; }

        /// <summary>
        /// The Trans Id.
        /// </summary>
        public int TransId { get; set; }

        /// <summary>
        /// The Trans Type.
        /// </summary>
        public string TransType { get; set; }

        /// <summary>
        /// The Payee Id.
        /// </summary>
        public SearchControlItem PayeeId { get; set; }

        /// <summary>
        /// The Payee.
        /// </summary>
        public string Payee { get; set; }

        /// <summary>
        /// The State Label.
        /// </summary>
        public string StateLabel { get; set; }

    }
}