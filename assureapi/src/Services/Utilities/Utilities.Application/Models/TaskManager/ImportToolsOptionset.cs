// <copyright file="ImportToolsOptionset.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using Claims.Models;

    /// <summary>
    /// ImportToolsOptionset.
    /// </summary>
    public class ImportToolsOptionset
    {
        /// <summary>
        /// Gets or sets the tm data.
        /// </summary>
        /// <value>
        /// The tm data.
        /// </value>
        public string TMData { get; set; }


        /// <summary>
        /// Gets or sets the main tab.
        /// </summary>
        /// <value>
        /// The main tab.
        /// </value>
        public ImportToolsMainTab MainTab { get; set; }


        /// <summary>
        /// Gets or sets the global tab.
        /// </summary>
        /// <value>
        /// The global tab.
        /// </value>
        public ImportToolsGlobalTab GlobalTab { get; set; }


        /// <summary>
        /// Gets or sets the payment tab.
        /// </summary>
        /// <value>
        /// The payment tab.
        /// </value>
        public ImportToolsPaymentTab PaymentTab { get; set; }
    }
}