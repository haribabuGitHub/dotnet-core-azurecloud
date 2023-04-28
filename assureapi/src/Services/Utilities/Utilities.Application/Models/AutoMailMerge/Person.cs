// <copyright file="PersonList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

    /// <summary>
    /// Person Class.
    /// </summary>
    [XmlRoot(ElementName = "PersonList")]
	public class Person
	{

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [XmlAttribute(AttributeName = "Name")]
		public string Name { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [XmlAttribute(AttributeName = "ID")]
		public int ID { get; set; }
	}
}
