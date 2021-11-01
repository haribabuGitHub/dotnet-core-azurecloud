// <copyright file="Listrow.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Xml.Serialization;

    /// <summary>
    /// Listrow classs.
    /// </summary>
    [XmlRoot(ElementName = "listrow")]
	public class Listrow
	{
        /// <summary>
        /// Gets or sets the rowtextaccord.
        /// </summary>
        /// <value>
        /// The rowtextaccord.
        /// </value>
        [XmlElement(ElementName = "rowtextaccord")]
		public Rowtextaccord Rowtextaccord { get; set; }

        /// <summary>
        /// Gets or sets the rowtextclaim.
        /// </summary>
        /// <value>
        /// The rowtextclaim.
        /// </value>
        [XmlElement(ElementName = "rowtextclaim")]
		public Rowtextclaim Rowtextclaim { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        [XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }
	}
}
