// <copyright file="SupplementalsIndexParams.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    /// <summary>
    /// SupplementalsIndexParams.
    /// </summary>
    public class SupplementalsIndexParams
    {
        /// <summary>
        /// Gets or sets IndexName.
        /// </summary>
        public string IndexName { get; set; }

        /// <summary>
        /// Gets or sets SelectedFieldList.
        /// </summary>
        public string SelectedFieldList { get; set; }

        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets Mode.
        /// </summary>
        public string Mode { get; set; }

        /// <summary>
        /// Gets or sets SelectedRowPosition.
        /// </summary>
        public int SelectedRowPosition { get; set; }
    }

    /// <summary>
    /// SupplementalsSwap.
    /// </summary>
    public class SupplementalsSwap
    {
        /// <summary>
        /// Gets or sets Field1.
        /// </summary>
        public int Field1 { get; set; }

        /// <summary>
        /// Gets or sets Field2.
        /// </summary>
        public int Field2 { get; set; }

        /// <summary>
        /// Gets or sets SeqNo1.
        /// </summary>
        public int SeqNo1 { get; set; }

        /// <summary>
        /// Gets or sets SeqNo2.
        /// </summary>
        public int SeqNo2 { get; set; }
    }
}
