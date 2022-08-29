// <copyright file="LossCodeMappingInputData.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models
{
	using System.Xml.Serialization;


	[XmlRoot(ElementName = "CaptionData")]
	public class CaptionData
	{
		[XmlAttribute(AttributeName = "PolicyName")]
		public string PolicyName { get; set; }
		[XmlAttribute(AttributeName = "PolicyLob")]
		public string PolicyLob { get; set; }
		[XmlAttribute(AttributeName = "CvgTypeCode")]
		public string CvgTypeCode { get; set; }
		[XmlAttribute(AttributeName = "LossCode")]
		public string LossCode { get; set; }
	}
}
