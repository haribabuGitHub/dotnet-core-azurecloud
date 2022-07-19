// <copyright file="MappingData.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Xml.Serialization;

	[Serializable]
	[XmlRoot(ElementName = "LossCodeMappingAdaptor")]
	public class MappingData
	{
        [XmlElement(ElementName = "MappedCodes")]
		public List<MappedLossCode> MappedCodes { get; set; }
    }
}
