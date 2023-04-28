// <copyright file="ListheadAdjuster.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Xml.Serialization;

	/// <summary>
	/// ListheadAdjuster class.
	/// </summary>
	[XmlRoot(ElementName = "listhead")]
	public class ListheadAdjuster
	{
        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlElement(ElementName = "RowId")]
		public string RowId { get; set; }

        /// <summary>
        /// Gets or sets the start date time.
        /// </summary>
        /// <value>
        /// The start date time.
        /// </value>
        [XmlElement(ElementName = "StartDateTime")]
		public StartDateTime StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the end date time.
        /// </summary>
        /// <value>
        /// The end date time.
        /// </value>
        [XmlElement(ElementName = "EndDateTime")]
		public EndDateTime EndDateTime { get; set; }
	}
}
