// <copyright file="StateId.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
	using System.Xml.Serialization;

    /// <summary>
    /// StateId class.
    /// </summary>
    [XmlRoot(ElementName = "StateId")]
	public class StateId
	{

        /// <summary>
        /// Gets or sets the codeid.
        /// </summary>
        /// <value>
        /// The codeid.
        /// </value>
        [XmlAttribute(AttributeName = "codeid")]
		public int Codeid { get; set; }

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
