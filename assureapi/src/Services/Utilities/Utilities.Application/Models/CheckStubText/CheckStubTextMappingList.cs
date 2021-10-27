// <copyright file="CheckStubTextMappingList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.CheckStubText
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// CheckStubTextMappingList class.
    /// </summary>
    [XmlRoot(ElementName = "CheckStubTextMappingList")]
	public class CheckStubTextMappingList
	{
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
	}
}
