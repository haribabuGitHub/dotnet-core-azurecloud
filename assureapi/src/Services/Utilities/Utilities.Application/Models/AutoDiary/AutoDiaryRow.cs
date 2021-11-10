// <copyright file="AutoDiaryRow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Xml.Serialization;

namespace Utilities.Application.Models.AutoDiary
{

    /// <summary>
    /// The AutoDiaryRow Class.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
    public class AutoDiaryRow
    {

        /// <summary>
        /// Gets or sets AutoDiary Name.
        /// </summary>
        [XmlElement(ElementName = "AutoName")]
        public string AutoName { get; set; }

        /// <summary>
        /// Gets or sets RowId.
        /// </summary>
        [XmlElement(ElementName = "RowId")]
        public string RowId { get; set; }

    }
}