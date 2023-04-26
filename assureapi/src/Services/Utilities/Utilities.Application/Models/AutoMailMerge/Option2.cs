// <copyright file="Option2.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>
	/// Option2 Class.
	/// </summary>
	[XmlRoot(ElementName = "Option")]
	public class Option2
	{

        /// <summary>
        /// Gets or sets the short code.
        /// </summary>
        /// <value>
        /// The short code.
        /// </value>
        [XmlAttribute(AttributeName = "ShortCode")]
		public string ShortCode { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [XmlAttribute(AttributeName = "Description")]
		public string Description { get; set; }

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
