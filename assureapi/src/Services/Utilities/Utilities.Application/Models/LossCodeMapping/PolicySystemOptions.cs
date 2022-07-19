// <copyright file="PolicySystemOptions.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
	[XmlRoot(ElementName = "option")]
	public class PolicySystemOptions
	{
		[XmlAttribute(AttributeName = "value")]
		public int Value { get; set; }

		[XmlAttribute(AttributeName = "policy_system_type")]
		public int PolicySystemType { get; set; }

		[XmlAttribute(AttributeName = "default_policy_flag")]
		public int DefaultPolicyFlag { get; set; }

		[XmlAttribute(AttributeName = "cf_lc_value")]
		public string CfLcValue { get; set; }

		[XmlText]
		public string Text { get; set; }
	}
}
