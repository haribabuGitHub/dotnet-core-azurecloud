// <copyright file="Option.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>
	/// Option Class.
	/// </summary>
	[XmlRoot(ElementName = "Option")]
	public class Option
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
        /// Gets or sets the category identifier.
        /// </summary>
        /// <value>
        /// The category identifier.
        /// </value>
        [XmlAttribute(AttributeName = "CategoryID")]
		public string CategoryID { get; set; }
	}
}
