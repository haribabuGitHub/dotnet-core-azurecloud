// <copyright file="AdditionalParams.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// Class AdditionalParams.
    /// </summary>
    public class AdditionalParams
    {
        /// <summary>
        /// Gets or sets the errors popup.
        /// </summary>
        /// <value>The errors popup.</value>
        public List<Option> ErrorsPopup { get; set; }

        /// <summary>
        /// FROI status.
        /// </summary>
        public int FroiStatus { get; set; }

        /// <summary>
        /// SROI status.
        /// </summary>
        public int SroiStatus { get; set; }

        /// <summary>
        /// Gets or sets the details.
        /// </summary>
        /// <value>The details.</value>
        public List<Validations> Details { get; set; }

        /// <summary>
        /// Gets or sets the started status.
        /// </summary>
        /// <value>The started status.</value>
        public int StartedStatus { get; set; }

        /// <summary>
        /// Gets or sets the in progress status.
        /// </summary>
        /// <value>The in progress status.</value>
        public int InProgressStatus { get; set; }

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
        /// Gets or sets the cancelled status.
        /// </summary>
        /// <value>The cancelled status.</value>
        public int CancelledStatus { get; set; }

        /// <summary>
        /// Gets or sets the Aborted status.
        /// </summary>
        /// <value>The Aborted status.</value>
        public int AbortedStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is hist enabled.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is hist enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsHistEnabled { get; set; }
    }
}