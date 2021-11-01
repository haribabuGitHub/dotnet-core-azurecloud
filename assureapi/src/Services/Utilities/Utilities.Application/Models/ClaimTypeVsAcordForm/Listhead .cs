// <copyright file="Listhead.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.ClaimTypeVsAcordForm
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// Listhead class.
    /// </summary>
    [XmlRoot(ElementName = "listhead")]
	public class Listhead
	{

        /// <summary>
        /// Gets or sets the rowhead.
        /// </summary>
        /// <value>
        /// The rowhead.
        /// </value>
        [XmlElement(ElementName = "rowhead")]
		public List<Rowhead> Rowhead { get; set; }
	}
}
