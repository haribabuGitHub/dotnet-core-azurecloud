// <copyright file="ColumnList.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System.Collections.Generic;
    using System.Xml.Serialization;

    [XmlRoot(ElementName = "Root")]
	public class ColumnList
	{
		[XmlElement(ElementName = "Column")]
		public List<TrackedColumn> Column { get; set; }
	}
}
