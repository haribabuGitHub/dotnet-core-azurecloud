// <copyright file="DocumentElement.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// DocumentElement.
    /// </summary>
    public class DocumentElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentElement"/> class.
        /// </summary>
        public DocumentElement()
        {
            this.PrintSettings = new List<PrintSettings>();
            this.PrintSettings.Add(new PrintSettings());
        }

        /// <summary>
        /// Gets or sets the print settings.
        /// </summary>
        /// <value>
        /// The print settings.
        /// </value>
        public List<PrintSettings> PrintSettings { get; set; }
    }
}
