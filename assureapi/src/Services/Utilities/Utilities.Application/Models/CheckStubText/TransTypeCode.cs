// <copyright file="TransTypeCode.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
	using System.Xml.Serialization;

    /// <summary>
    /// TransTypeCode class.
    /// </summary>
    [XmlRoot(ElementName = "TransTypeCode")]
	public class TransTypeCode
	{

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        /// <value>
        /// The type.
        /// </value>
        [XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText]
		public string Text { get; set; }

        /// <summary>
        /// Gets or sets the codeid.
        /// </summary>
        /// <value>
        /// The codeid.
        /// </value>
        [XmlAttribute(AttributeName = "codeid")]
		public int Codeid { get; set; }
	}
}
