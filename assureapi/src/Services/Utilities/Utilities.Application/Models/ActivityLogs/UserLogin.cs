// <copyright file="Userlogin.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	[XmlRoot(ElementName = "userlogin")]
	public class Userlogin
	{
		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }
	}
}
