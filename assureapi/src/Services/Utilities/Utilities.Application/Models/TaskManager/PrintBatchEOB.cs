// <copyright file="PrintBatchEOB.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class PrintBatchEOB
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintBatchEOB"/> class.
        /// </summary>
        public PrintBatchEOB()
        {
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
            this.ProcessManualcheckFlag = false;
            this.IncludeEFTPymnts = false;
            this.IgnoreCheckNoforNonZeroPymnts = false;
            this.ExcludeClaimStatuses = new Codes();
            this.ExcludeClaimPolicyLOBs = new Codes();
            this.ExcludeClaimTypes = new Codes();
            this.ExcludeClaimStatusesCodeId = string.Empty;
            this.ExcludeClaimPolicyLOBsCodeId = string.Empty;
            this.ExcludeClaimTypesCodeId = string.Empty;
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
        /// Gets or sets a value indicating whether [process manualcheck flag].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [process manualcheck flag]; otherwise, <c>false</c>.
        /// </value>
        public bool ProcessManualcheckFlag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [include eft pymnts].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [include eft pymnts]; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeEFTPymnts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ignore check nofor non zero pymnts].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ignore check nofor non zero pymnts]; otherwise, <c>false</c>.
        /// </value>
        public bool IgnoreCheckNoforNonZeroPymnts { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim statuses code identifier.
        /// </summary>
        /// <value>
        /// The exclude claim statuses code identifier.
        /// </value>
        public string ExcludeClaimStatusesCodeId { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim policy lo bs code identifier.
        /// </summary>
        /// <value>
        /// The exclude claim policy lo bs code identifier.
        /// </value>
        public string ExcludeClaimPolicyLOBsCodeId { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim types code identifier.
        /// </summary>
        /// <value>
        /// The exclude claim types code identifier.
        /// </value>
        public string ExcludeClaimTypesCodeId { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim statuses.
        /// </summary>
        /// <value>
        /// The exclude claim statuses.
        /// </value>
        public Codes ExcludeClaimStatuses { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim policy lo bs.
        /// </summary>
        /// <value>
        /// The exclude claim policy lo bs.
        /// </value>
        public Codes ExcludeClaimPolicyLOBs { get; set; }

        /// <summary>
        /// Gets or sets the exclude claim types.
        /// </summary>
        /// <value>
        /// The exclude claim types.
        /// </value>
        public Codes ExcludeClaimTypes { get; set; }
    }
}
