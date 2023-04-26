// <copyright file="SelBodyParts.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// SelBodyParts Class.
	/// </summary>
	[XmlRoot(ElementName = "SelBodyParts")]
	public class SelBodyParts
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="SelBodyParts"/> class.
        /// </summary>
        public SelBodyParts()
		{
			Option = new List<Option1>();
		}

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "option")]
		public List<Option1> Option { get; set; }
	}
}
