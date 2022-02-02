// <copyright file="Operation.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.ActivityLogs
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

	[System.Serializable]
	[XmlRoot(ElementName = "operation")]
	public class Operation
	{
		[XmlElement(ElementName = "option")]
		public List<Option> Option { get; set; }
	}
}
