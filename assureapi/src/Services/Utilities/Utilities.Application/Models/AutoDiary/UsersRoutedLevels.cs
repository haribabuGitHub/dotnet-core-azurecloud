// <copyright file="UsersRoutedLevels.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The UsersRoutedLevels Class.
    /// </summary>
    [XmlRoot(ElementName = "UsersRoutedLevels")]
    public class UsersRoutedLevels
    {
        /// <summary>
        /// Gets or sets level.
        /// </summary>
        [XmlElement(ElementName = "level")]
        public List<Level> Level { get; set; }
    }



}
