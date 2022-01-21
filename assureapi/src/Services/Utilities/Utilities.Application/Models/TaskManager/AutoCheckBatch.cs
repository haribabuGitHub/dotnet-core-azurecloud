// <copyright file="AutoCheckBatch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;

    /// <summary>
    /// AutoCheckBatch.
    /// </summary>
    public class AutoCheckBatch
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCheckBatch"/> class.
        /// </summary>
        public AutoCheckBatch()
        {
            this.IncludeDistributiontypesCodeId = string.Empty;
            this.ListAccounts = new List<ListDataBindModel>();
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
            this.UseAdjusterLimitFlag = false;
            this.IncludeCombinedPyasFlag = false;
            this.IncludeDistributiontypes = new Codes();
            this.IncludeAccounts = string.Empty;
        }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [include combined pyas flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include combined pyas flag]; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeCombinedPyasFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use adjuster limit flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [use adjuster limit flag]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAdjusterLimitFlag { get; set; }

        /// <summary>
        /// Gets or sets the list accounts.
        /// </summary>
        /// <value>
        /// The list accounts.
        /// </value>
        public List<ListDataBindModel> ListAccounts { get; set; }

        /// <summary>
        /// Gets or sets the include distributiontypes code identifier.
        /// </summary>
        /// <value>
        /// The include distributiontypes code identifier.
        /// </value>
        public string IncludeDistributiontypesCodeId { get; set; }

        /// <summary>
        /// Gets or sets the include distributiontypes.
        /// </summary>
        /// <value>
        /// The include distributiontypes.
        /// </value>
        public Codes IncludeDistributiontypes { get; set; }

        /// <summary>
        /// Gets or sets the include accounts.
        /// </summary>
        /// <value>
        /// The include accounts.
        /// </value>
        public string IncludeAccounts { get; set; }
    }
}
