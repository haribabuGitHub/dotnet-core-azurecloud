// <copyright file="PrintBatchFROIACORD.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// Print Batch FROI ACORD.
    /// </summary>
    public class PrintBatchFroiAcord
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PrintBatchFroiAcord"/> class.
        /// </summary>
        public PrintBatchFroiAcord()
        {
            this.Arguments = string.Empty;
            this.Parameters = string.Empty;
            this.IsFroiBatch = false;
            this.IsAcordBatch = false;
        }

        /// <summary>
        /// Gets or sets the arguments.
        /// </summary>
        /// <value>
        /// The arguments.
        /// </value>
        public string Arguments { get; set; }

        /// <summary>
        /// Gets or sets the parameters.
        /// </summary>
        /// <value>
        /// The parameters.
        /// </value>
        public string Parameters { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is froi batch.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is froi batch; otherwise, <c>false</c>.
        /// </value>
        public bool IsFroiBatch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is acord batch.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is acord batch; otherwise, <c>false</c>.
        /// </value>
        public bool IsAcordBatch { get; set; }
    }
}
