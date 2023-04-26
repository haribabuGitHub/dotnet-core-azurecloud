// <copyright file="AdditionalSelBodyParts.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// AdditionalSelBodyParts Class.
	/// </summary>
	[XmlRoot(ElementName = "SelBodyParts")]
	public class AdditionalSelBodyParts
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalSelBodyParts"/> class.
        /// </summary>
        public AdditionalSelBodyParts()
		{
			Option = new List<Option>();
		}

        /// <summary>
        /// Gets or sets the option.
        /// </summary>
        /// <value>
        /// The option.
        /// </value>
        [XmlElement(ElementName = "Option")]
		public List<Option> Option { get; set; }
	}
}
