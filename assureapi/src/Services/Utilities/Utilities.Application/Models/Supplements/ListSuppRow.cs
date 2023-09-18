// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Claims.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// ListSuppRow.
    /// </summary>
    public class ListSuppRow
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        public List<Listrow> Listrow { get; set; }

        public int RowStart { get; set; }

        public int RowEnd { get; set; }

        public int TotalRecords { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

    }
}
