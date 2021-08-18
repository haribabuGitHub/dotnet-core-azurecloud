// <copyright file="AdmTable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.QueryDesigner
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

	/// <summary>
	/// The AdmTable Class.
	/// </summary>
	[XmlRoot(ElementName="AdmTable")]
	public class AdmTable {

		/// <summary>
		/// Gets or sets level.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }

		/// <summary>
		/// Gets or sets Sysname.
		/// </summary>
		[XmlAttribute(AttributeName="sysname")]
		public string Sysname { get; set; }
	}
}
