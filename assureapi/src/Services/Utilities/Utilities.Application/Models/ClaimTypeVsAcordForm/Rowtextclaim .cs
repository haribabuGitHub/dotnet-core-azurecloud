// <copyright file="Rowtextclaim.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Xml.Serialization;

    /// <summary>
    /// Rowtextclaim class.
    /// </summary>
    [XmlRoot(ElementName = "rowtextclaim")]
	public class Rowtextclaim
	{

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
	}
}
