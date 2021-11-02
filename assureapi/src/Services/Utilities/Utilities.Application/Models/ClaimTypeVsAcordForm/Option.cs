// <copyright file="Option.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Xml.Serialization;

    /// <summary>
    /// Option class.
    /// </summary>
    [XmlRoot(ElementName = "option")]
	public class Option
	{

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
		public string Text { get; set; }
	}
}
