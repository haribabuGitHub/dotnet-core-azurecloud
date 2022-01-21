// <copyright file="GmailSync.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// GmailSync.
    /// </summary>
    public class GmailSync
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GmailSync"/> class.
        /// </summary>
        public GmailSync()
        {
            this.Parameters = string.Empty;
            this.Arguments = string.Empty;
            this.AddProgressNote = false;
        }

        /// <summary>
        /// Gets or sets a value indicating whether [add progress note].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [add progress note]; otherwise, <c>false</c>.
        /// </value>
        public bool AddProgressNote { get; set; }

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
    }
}
