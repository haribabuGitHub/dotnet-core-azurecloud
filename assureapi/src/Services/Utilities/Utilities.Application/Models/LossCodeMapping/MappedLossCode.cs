// <copyright file="MappedLossCode.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Xml.Serialization;

	/// <summary>
	/// Mapped loss code.
	/// </summary>
	[Serializable]
	[XmlRoot(ElementName = "MappedCodes")]
	public class MappedLossCode
	{
		[XmlAttribute(AttributeName = "RowID")]
		public int RowID { get; set; }

		[XmlAttribute(AttributeName = "PolicyLob")]
		public string PolicyLob { get; set; }

		[XmlAttribute(AttributeName = "CvgTypeCode")]
		public string CvgTypeCode { get; set; }

		[XmlAttribute(AttributeName = "PolicyName")]
		public string PolicyName { get; set; }

		[XmlAttribute(AttributeName = "LossCode")]
		public string LossCode { get; set; }

		[XmlAttribute(AttributeName = "HiddenKey")]
		public double HiddenKey { get; set; }
	}

}
