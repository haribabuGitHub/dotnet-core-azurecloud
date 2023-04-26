// <copyright file="AdditionalAvlBodyParts.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// AdditionalAvlBodyParts Class.
	/// </summary>
	[XmlRoot(ElementName = "AvlBodyParts")]
	public class AdditionalAvlBodyParts
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalAvlBodyParts"/> class.
        /// </summary>
        public AdditionalAvlBodyParts()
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
