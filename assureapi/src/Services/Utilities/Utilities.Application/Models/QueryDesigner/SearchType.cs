// <copyright file="SearchType.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

	/// <summary>
	/// The SearchType Class.
	/// </summary>
    [XmlRoot(ElementName = "SearchType")]
	public class SearchType
	{
		/// <summary>
		/// Gets or sets level list.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }
	}
}
