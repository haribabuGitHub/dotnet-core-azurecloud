// <copyright file="FieldToDisplay.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The FieldToDisplay class.
    /// </summary>
    [XmlRoot(ElementName = "FieldToDisplay")]
    public class FieldToDisplay
    {
        /// <summary>
        /// Gets or sets name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Id.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Querytype.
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
        /// Gets or sets itemtype.
        /// </summary>
        [XmlAttribute(AttributeName = "itemtype")]
        public int Itemtype { get; set; }
    }

}
