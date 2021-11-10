// <copyright file="UsersRouted.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The UsersRouted Class.
    /// </summary>
    [XmlRoot(ElementName = "UsersRouted")]
    public class UsersRouted
    {
        /// <summary>
        /// Gets or sets UserRouted Levels.
        /// </summary>
        [XmlElement(ElementName = "UsersRoutedLevels")]
        public UsersRoutedLevels UsersRoutedLevels { get; set; }

        /// <summary>
        /// Gets or sets UserRoutedId List.
        /// </summary>
        [XmlElement(ElementName = "UsersRoutedIdList")]
        public string UsersRoutedIdList { get; set; }

        /// <summary>
        /// Gets or sets UserRouted Name List.
        /// </summary>
        [XmlElement(ElementName = "UsersRoutedNameList")]
        public string UsersRoutedNameList { get; set; }

        /// <summary>
        /// Gets or sets ReRouted Days.
        /// </summary>
        [XmlElement(ElementName = "ReRoutedDays")]
        public string ReRoutedDays { get; set; }
    }



}
