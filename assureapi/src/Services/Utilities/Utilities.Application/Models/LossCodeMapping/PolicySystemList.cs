// <copyright file="PolicySystemList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Utilities.Application.Models
{
	[XmlRoot(ElementName = "PolicySystemList")]
	public class PolicySystems
	{
		[XmlElement(ElementName = "option")]
		public List<PolicySystemOptions> Option { get; set; }

		[XmlAttribute(AttributeName = "NoRequiredField")]
		public string NoRequiredField { get; set; }

		[XmlAttribute(AttributeName = "ClaimEventSetting")]
		public int ClaimEventSetting { get; set; }

		[XmlAttribute(AttributeName = "POINTCodeId")]
		public int POINTCodeId { get; set; }

		[XmlText]
		public string Text { get; set; }
	}

}
