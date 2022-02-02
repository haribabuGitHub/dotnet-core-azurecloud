// <copyright file="Accesstype.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
	using System;
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[Serializable]
	[XmlRoot(ElementName = "accesstype")]
	public class Accesstype
	{
		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }
	}
}
