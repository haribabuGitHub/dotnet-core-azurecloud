// <copyright file="ListrowNonAvailPlan.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoAssignAdjuster
{
	using System.Xml.Serialization;

	/// <summary>
	/// ListrowNonAvailPlan class.
	/// </summary>
	[XmlRoot(ElementName = "listrow")]
	public class ListrowNonAvailPlan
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
		public string StartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the end date time.
        /// </summary>
        /// <value>
        /// The end date time.
        /// </value>
        [XmlElement(ElementName = "EndDateTime")]
		public string EndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the s date.
        /// </summary>
        /// <value>
        /// The s date.
        /// </value>
        [XmlElement(ElementName = "sDate")]
		public string SDate { get; set; }

        /// <summary>
        /// Gets or sets the s time.
        /// </summary>
        /// <value>
        /// The s time.
        /// </value>
        [XmlElement(ElementName = "sTime")]
		public string STime { get; set; }

        /// <summary>
        /// Gets or sets the e date.
        /// </summary>
        /// <value>
        /// The e date.
        /// </value>
        [XmlElement(ElementName = "eDate")]
		public string EDate { get; set; }

        /// <summary>
        /// Gets or sets the e time.
        /// </summary>
        /// <value>
        /// The e time.
        /// </value>
        [XmlElement(ElementName = "eTime")]
		public string ETime { get; set; }
	}
}
