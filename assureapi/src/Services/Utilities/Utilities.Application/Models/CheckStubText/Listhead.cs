// <copyright file="Listhead.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
	using System.Xml.Serialization;

    /// <summary>
    /// Listhead class.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
	public class Listhead
	{
        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        [XmlElement(ElementName = "StateId")]
		public string StateId { get; set; }

        /// <summary>
        /// Gets or sets the trans type code.
        /// </summary>
        /// <value>
        /// The trans type code.
        /// </value>
        [XmlElement(ElementName = "TransTypeCode")]
		public TransTypeCode TransTypeCode { get; set; }

        /// <summary>
        /// Gets or sets the check stub text.
        /// </summary>
        /// <value>
        /// The check stub text.
        /// </value>
        [XmlElement(ElementName = "CheckStubText")]
		public string CheckStubText { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlElement(ElementName = "RowId")]
		public string RowId { get; set; }
	}
}
