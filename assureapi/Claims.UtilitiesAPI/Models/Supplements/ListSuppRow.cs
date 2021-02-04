// <copyright file="SupplementalsResponse.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.UtilitiesAPI.Models.Supplements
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
    }
}
