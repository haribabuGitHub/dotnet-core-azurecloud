// <copyright file="Rowhead.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Xml.Serialization;

    /// <summary>
    /// Rowhwad class.
    /// </summary>
    [XmlRoot(ElementName = "rowhead")]
	public class Rowhead
	{

        /// <summary>
        /// Gets or sets the colname.
        /// </summary>
        /// <value>
        /// The colname.
        /// </value>
        [XmlAttribute(AttributeName = "colname")]
		public string Colname { get; set; }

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
