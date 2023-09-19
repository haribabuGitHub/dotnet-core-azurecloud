// <copyright file="DiaryListRow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace Utilities.Application.Models.AutoDiary
{
    /// <summary>
    /// The DiaryListRow Class.
    /// </summary>
    public class DiaryListRow
    {

        /// <summary>
        /// Gets or sets AutoDiaryList.
        /// </summary>
        public List<AutoDiaryRow> AutoDiaryList { get; set; }
        public int RowStart { get; set; }

        public int RowEnd { get; set; }

        public int TotalRecords { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }
    }
}