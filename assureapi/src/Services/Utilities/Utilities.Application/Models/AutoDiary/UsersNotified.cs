// <copyright file="UsersNotified.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Xml.Serialization;

    /// <summary>
    /// The UsersNotified Class.
    /// </summary>
    [XmlRoot(ElementName = "UsersNotified")]
    public class UsersNotified
    {
        /// <summary>
        /// Gets or sets UsersNotifiedLevelList.
        /// </summary>
        [XmlElement(ElementName = "UsersNotifiedLevelList")]
        public UsersNotifiedLevelList UsersNotifiedLevelList { get; set; }

        /// <summary>
        /// Get or sets UsersNotifiedIdList.
        /// </summary>
        [XmlElement(ElementName = "UsersNotifiedIdList")]
        public string UsersNotifiedIdList { get; set; }

        /// <summary>
        /// Gets or sets UsersNotifiedNameList.
        /// </summary>
        [XmlElement(ElementName = "UsersNotifiedNameList")]
        public string UsersNotifiedNameList { get; set; }
    }



}
