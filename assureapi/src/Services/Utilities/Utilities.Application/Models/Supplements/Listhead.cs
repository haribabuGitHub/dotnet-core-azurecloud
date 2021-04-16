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
    /// Listhead.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
    public class Listhead
    {
        /// <summary>
        /// Gets or sets UserTableName.
        /// </summary>
        [XmlElement(ElementName = "UserTableName")]
        public string UserTableName { get; set; }

        /// <summary>
        /// Gets or sets SysTableName.
        /// </summary>
        [XmlElement(ElementName = "SysTableName")]
        public string SysTableName { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }
    }
}
