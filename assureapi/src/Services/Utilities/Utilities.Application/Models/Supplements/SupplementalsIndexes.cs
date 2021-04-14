// <copyright file="SupplementalsIndexResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
{
    using Claims.Models;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SuppIndexes.
    /// </summary>
    public class SuppIndex
    {
        /// <summary>
        /// Gets or sets SuppIndexes.
        /// </summary>
        public List<OptionSuppIndexResponse> SuppIndexes { get; set; }
    }
}
