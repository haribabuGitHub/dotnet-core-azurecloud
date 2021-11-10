// <copyright file="activity.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System.Xml.Serialization;

namespace Utilities.Application.Models.AutoDiary
{
    [XmlRoot(ElementName = "activity")]
	public class Activity
	{
		/// <summary>
		/// Gets or sets Id.
		/// </summary>
		[XmlAttribute(AttributeName = "id")]
		public int Id { get; set; }

		/// <summary>
		/// Gets or sets Text.
		/// </summary>
		[XmlText]
		public string Text { get; set; }
	}
}
