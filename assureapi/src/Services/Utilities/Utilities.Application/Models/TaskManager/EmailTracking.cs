// <copyright file="EmailTracking.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class EmailTracking
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailTracking"/> class.
        /// </summary>
        public EmailTracking()
        {
            this.Parameters = string.Empty;
            this.Arguments = string.Empty;
        }

        /// <summary>
        /// Gets or sets the b parameters.
        /// </summary>
        /// <value>
        /// The b parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }
    }
}
