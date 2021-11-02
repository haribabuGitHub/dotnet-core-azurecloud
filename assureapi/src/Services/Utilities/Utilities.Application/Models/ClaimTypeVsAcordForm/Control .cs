// <copyright file="Control.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// Control Classs.
    /// </summary>
    [XmlRoot(ElementName = "control")]
	public class Control
	{

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [XmlAttribute(AttributeName = "title")]
		public string Title { get; set; }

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
        /// Gets or sets the listhead.
        /// </summary>
        /// <value>
        /// The listhead.
        /// </value>
        [XmlElement(ElementName = "listhead")]
		public Listhead Listhead { get; set; }

        /// <summary>
        /// Gets or sets the listrow.
        /// </summary>
        /// <value>
        /// The listrow.
        /// </value>
        [XmlElement(ElementName = "listrow")]
		public List<Listrow> Listrow { get; set; }

        /// <summary>
        /// Gets or sets the radio.
        /// </summary>
        /// <value>
        /// The radio.
        /// </value>
        [XmlAttribute(AttributeName = "radio")]
		public int Radio { get; set; }
	}
}
