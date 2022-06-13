// <copyright file="SupplementalGridParameter.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.SupplementalGridParameterSetup
{
    /// <summary>
    /// SupplementalGridParameter Class.
    /// </summary>
    public class SupplementalGridParameter : ViewModel
    {
        /// <summary>
        /// Gets or sets MinRows.
        /// </summary>
        public int MinRows { get; set; }

        /// <summary>
        /// Gets or sets MaxRows.
        /// </summary>

        public int MaxRows { get; set; }

        /// <summary>
        /// Gets or sets MinCols.
        /// </summary>
        public int MinCols { get; set; }

        /// <summary>
        /// Gets or sets MaxCols.
        /// </summary>
        public int MaxCols { get; set; }

    }
}
