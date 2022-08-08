// <copyright file="PolicyOption.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Xml.Serialization;
	using Utilities.Application.Models.Common;

	[XmlRoot(ElementName = "option")]
	public class PolicyOptions
	{
		[XmlAttribute(AttributeName = "table_name")]
		public string TableName { get; set; }

		[XmlAttribute(AttributeName = "value")]
		public int Value { get; set; }

		[XmlAttribute(AttributeName = "option_text")]
		public string OptionText { get; set; }
	}
}
