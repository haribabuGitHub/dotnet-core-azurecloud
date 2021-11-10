// <copyright file="WorkActivityLevelList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The WorkActivityLevelList.
    /// </summary>
    [XmlRoot(ElementName = "WorkActivityLevelList")]
    public class WorkActivityLevelList
    {
        /// <summary>
        /// Gets or sets Level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }



}
