// <copyright file="FDFToPDFConverter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.TaskManager
{
    using System.Collections.Generic;

    /// <summary>
    /// FDFToPDFConverter.
    /// </summary>
    public class FdfToPdfConverter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FdfToPdfConverter"/> class.
        /// </summary>
        public FdfToPdfConverter()
        {
            this.ListDurationorRecords = new List<ListDataBindModel>();
            this.DurationorRecords = string.Empty;
            this.NumberofRecords = string.Empty;
        }

        /// <summary>
        /// Gets or sets the list durationor records.
        /// </summary>
        /// <value>
        /// The list durationor records.
        /// </value>
        public List<ListDataBindModel> ListDurationorRecords { get; set; }

        /// <summary>
        /// Gets or sets the durationor records.
        /// </summary>
        /// <value>
        /// The durationor records.
        /// </value>
        public string DurationorRecords { get; set; }

        /// <summary>
        /// Gets or sets the numberof records.
        /// </summary>
        /// <value>
        /// The numberof records.
        /// </value>
        public string NumberofRecords { get; set; }
    }
}
