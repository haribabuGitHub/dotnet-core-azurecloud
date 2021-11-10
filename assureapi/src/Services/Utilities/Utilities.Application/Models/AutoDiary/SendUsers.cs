// <copyright file="SendUsers.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

	/// <summary>
	/// The SendUsers Class.
	/// </summary>
    [XmlRoot(ElementName = "SendUsers")]
	public class SendUsers
	{
		/// <summary>
		/// Gets or sets Level.
		/// </summary>
		[XmlElement(ElementName = "level")]
		public List<Level> Level { get; set; }
	}



}
