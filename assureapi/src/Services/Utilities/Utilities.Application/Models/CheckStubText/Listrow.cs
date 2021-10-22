// <copyright file="Listrow.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
	using System.Xml.Serialization;

    /// <summary>
    /// Listrow class.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
	public class Listrow
	{

        /// <summary>
        /// Gets or sets the state identifier.
        /// </summary>
        /// <value>
        /// The state identifier.
        /// </value>
        [XmlElement(ElementName = "StateId")]
		public StateId StateId { get; set; }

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
		public int RowId { get; set; }
	}
}
