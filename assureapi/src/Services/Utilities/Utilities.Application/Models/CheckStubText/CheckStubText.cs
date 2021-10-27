// <copyright file="CheckStubText.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
    using Claims.Models;
    using System.Collections.Generic;

    /// <summary>
    /// CheckStubText Class.
    /// </summary>
    /// <seealso cref="Utilities.Application.Models.ViewModel" />
    public class CheckStubText : ViewModel
    {
        public CheckStubText()
        {
            this.ListStateCode = new List<Codes>();
            this.ListTransTypeCode = new List<Codes>();
        }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        public int RowId { get; set; }

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        public int StateId { get; set; }

        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>
        /// The state.
        /// </value>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the jurisdiction.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        public string Jurisdiction { get; set; }

        /// <summary>
        /// Gets or sets the type of the transaction.
        /// </summary>
        /// <value>
        /// The type of the transaction.
        /// </value>
        public string TransactionType { get; set; }

        /// <summary>
        /// Gets or sets the trans type identifier.
        /// </summary>
        /// <value>
        /// The trans type identifier.
        /// </value>
        public int TransTypeId { get; set; }

        /// <summary>
        /// Gets or sets the type of the trans.
        /// </summary>
        /// <value>
        /// The type of the trans.
        /// </value>
        public string TransType { get; set; }

        /// <summary>
        /// Gets or sets the stub text.
        /// </summary>
        /// <value>
        /// The stub text.
        /// </value>
        public string StubText { get; set; }

        /// <summary>
        /// Gets or sets the list trans type identifier.
        /// </summary>
        /// <value>
        /// The list trans type identifier.
        /// </value>
        public List<int> ListTransTypeId { get; set; }

        /// <summary>
        /// Gets or sets the list trans type code.
        /// </summary>
        /// <value>
        /// The list trans type code.
        /// </value>
        public List<Codes> ListTransTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the list state identifier.
        /// </summary>
        /// <value>
        /// The list state identifier.
        /// </value>
        public List<int> ListStateId { get; set; }

        /// <summary>
        /// Gets or sets the list state code.
        /// </summary>
        /// <value>
        /// The list state code.
        /// </value>
        public List<Codes> ListStateCode { get; set; }
    }
}
