// <copyright file="Validations.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Class Validations.
    /// </summary>
    public class Validations
    {
        /// <summary>
        /// Gets or sets the type of the filing.
        /// </summary>
        /// <value>The type of the filing.</value>
        public string FilingType { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the status code.
        /// </summary>
        /// <value>The status code.</value>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the comp success status.
        /// </summary>
        /// <value>The comp success status.</value>
        public int CompSuccessStatus { get; set; }

        /// <summary>
        /// Gets or sets the comp value error status.
        /// </summary>
        /// <value>The comp value error status.</value>
        public int CompValErrStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is hist enabled.
        /// </summary>
        /// <value><c>true</c> if this instance is hist enabled; otherwise, <c>false</c>.</value>
        public bool isHistEnabled { get; set; }
    }
}
