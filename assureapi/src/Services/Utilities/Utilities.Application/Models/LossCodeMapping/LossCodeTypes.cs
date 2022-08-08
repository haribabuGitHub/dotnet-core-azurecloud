// <copyright file="LossTypes.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.Xml.Serialization;

	/// <summary>
	/// Contains either policy system loss codes or claim loss codes.
	/// </summary>
	[XmlRoot(ElementName = "LossTypes")]
	public class LossTypes
	{
        public LossTypes()
        {
			this.Option = new List<LossCodeOptions>();
        }
		[XmlElement(ElementName = "option")]
		public List<LossCodeOptions> Option { get; set; }
	}
}
