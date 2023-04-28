// <copyright file="Control.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// Control class.
	/// </summary>
	[XmlRoot(ElementName = "control")]
	public class Control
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
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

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
		public string Codeid { get; set; }

        /// <summary>
        /// Gets or sets the types.
        /// </summary>
        /// <value>
        /// The types.
        /// </value>
        [XmlElement(ElementName = "Types")]
		public List<Types> Types { get; set; }

        /// <summary>
        /// Gets or sets the lookuptype.
        /// </summary>
        /// <value>
        /// The lookuptype.
        /// </value>
        [XmlAttribute(AttributeName = "lookuptype")]
		public string Lookuptype { get; set; }
	}
}
