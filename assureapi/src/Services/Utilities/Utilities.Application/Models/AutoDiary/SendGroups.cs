// <copyright file="SendGroups.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

	/// <summary>
	/// The SendGroups Class.
	/// </summary>
    [XmlRoot(ElementName = "SendGroups")]
	public class SendGroups
	{
		/// <summary>
		/// Gets or sets Level.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }
	}



}
