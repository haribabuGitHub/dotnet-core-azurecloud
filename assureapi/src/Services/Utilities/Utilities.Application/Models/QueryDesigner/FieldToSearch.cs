// <copyright file="FieldToSearch.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The FieldToSearch class.
    /// </summary>
    [XmlRoot(ElementName = "FieldToSearch")]
    public class FieldToSearch
    {
        /// <summary>
        /// Gets or sets name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets id.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets querytype.
        /// </summary>
        [XmlAttribute(AttributeName = "querytype")]
        public int Querytype { get; set; }

        /// <summary>
        /// Gets or sets required field.
        /// </summary>
        [XmlAttribute(AttributeName = "required")]
        public int Required { get; set; }

        /// <summary>
        /// Gets or sets suppflag.
        /// </summary>
        [XmlAttribute(AttributeName = "suppflag")]
        public int Suppflag { get; set; }

        /// <summary>
        /// Gets or sets item type.
        /// </summary>
        [XmlAttribute(AttributeName = "itemtype")]
        public int Itemtype { get; set; }
    }

}
