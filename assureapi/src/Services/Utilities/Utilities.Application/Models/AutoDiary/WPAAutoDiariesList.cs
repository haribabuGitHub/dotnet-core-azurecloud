// <copyright file="WpaAutoDiariesList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Utilities.Application.Models.Supplements;

    /// <summary>
    /// WPAAutoDiariesList.
    /// </summary>
    [XmlRoot(ElementName = "WPAAutoDiariesList")]
    public class WpaAutoDiariesList
    {
        /// <summary>
        /// Gets or sets Listrow.
        /// </summary>
        [XmlElement(ElementName = "listrow")]
        public List<AutoDiaryRow> Listrow { get; set; }

        /// <summary>
        /// Gets or sets Paging.
        /// </summary>
        [XmlElement(ElementName = "Paging")]
        public Paging Paging { get; set; }

    }
}