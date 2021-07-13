// <copyright file="DisplayField.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Xml.Serialization;

    /// <summary>
    /// The Display Field Class.
    /// </summary>
    [XmlRoot(ElementName = "DisplayField")]
    public class DisplayField
    {

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlAttribute(AttributeName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Field Identifier.
        /// </summary>
        [XmlAttribute(AttributeName = "id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Query Type.
        /// </summary>
        [XmlAttribute(AttributeName = "querytype")]
        public int Querytype { get; set; }

        /// <summary>
        /// Gets or sets Table name.
        /// </summary>
        [XmlAttribute(AttributeName = "tablename")]

        public string Tablename { get; set; }

        /// <summary>
        /// Gets or sets Supplemental Flag.
        /// </summary>
        [XmlAttribute(AttributeName = "suppflag")]
        public int Suppflag { get; set; }

        /// <summary>
        /// Gets or sets Selected Field Text.
        /// </summary>
        [XmlAttribute(AttributeName = "fieldtext")]

        public string SelectedFieldText { get; set; }
    }
}
