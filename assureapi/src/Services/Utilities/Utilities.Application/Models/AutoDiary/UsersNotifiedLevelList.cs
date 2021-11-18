// <copyright file="UsersNotifiedLevelList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The UsersNotifiedLevelList Class.
    /// </summary>
    [XmlRoot(ElementName = "UsersNotifiedLevelList")]
    public class UsersNotifiedLevelList
    {
        /// <summary>
        /// Gets or sets level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }



}
