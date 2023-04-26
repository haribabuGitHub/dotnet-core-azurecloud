// <copyright file="AvailableCategory.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// AvailableCategory Class.
    /// </summary>
    [XmlRoot(ElementName = "AvailableCategory")]
    public class AvailableCategory
    {
        /// <summary>
        /// Gets or sets the available category identifier.
        /// </summary>
        /// <value>
        /// The available category identifier.
        /// </value>
        [XmlElement(ElementName = "AvailableCategoryID")]
        public string AvailableCategoryID { get; set; }

        /// <summary>
        /// Gets or sets the name of the available category.
        /// </summary>
        /// <value>
        /// The name of the available category.
        /// </value>
        [XmlElement(ElementName = "AvailableCategoryName")]
        public string AvailableCategoryName { get; set; }
    }
}
