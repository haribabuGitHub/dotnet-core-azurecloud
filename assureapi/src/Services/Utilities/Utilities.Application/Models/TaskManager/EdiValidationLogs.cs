// <copyright file="EdiValidationLogs.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Class EdiValidationLogs.
    /// </summary>
    public class EdiValidationLogs
    {
        /// <summary>
        /// Gets or sets the errors froi.
        /// </summary>
        /// <value>The errors froi.</value>
        public List<string> ErrorsFROI { get; set; }

        /// <summary>
        /// Gets or sets the errors sroi.
        /// </summary>
        /// <value>The errors sroi.</value>
        public List<string> ErrorsSROI { get; set; }

        /// <summary>
        /// Gets or sets the froi count.
        /// </summary>
        /// <value>The froi count.</value>
        public int FroiCount { get; set; }

        /// <summary>
        /// Gets or sets the sroi count.
        /// </summary>
        /// <value>The sroi count.</value>
        public int SroiCount { get; set; }
    }
}
