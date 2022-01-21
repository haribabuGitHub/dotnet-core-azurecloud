// <copyright file="PrintCheckBatch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    public class PrintCheckBatch
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintCheckBatch"/> class.
        /// </summary>
        public PrintCheckBatch()
        {
            this.Parameters = string.Empty;
            this.Arguments = string.Empty;
            this.PrintSettings = new List<PrintSettings>();
            this.PrintSettings.Add(new PrintSettings());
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

        /// <summary>
        /// Gets or sets the print settings.
        /// </summary>
        /// <value>
        /// The print settings.
        /// </value>
        public List<PrintSettings> PrintSettings { get; set; }
    }
}
