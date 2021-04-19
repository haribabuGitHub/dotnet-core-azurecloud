// <copyright file="SupplementalsFieldsResponse.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.Supplements
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Newtonsoft.Json;

    /// <summary>
    /// ListRowField.
    /// </summary>
    public class ListRowField
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        public List<ListRow> Listrow { get; set; }
    }
}
