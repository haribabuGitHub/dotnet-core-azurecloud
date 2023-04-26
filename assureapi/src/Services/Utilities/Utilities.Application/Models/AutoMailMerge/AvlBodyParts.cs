// <copyright file="AvlBodyParts.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

	/// <summary>
	/// AvlBodyParts Class.
	/// </summary>
	[XmlRoot(ElementName = "AvlBodyParts")]
	public class AvlBodyParts
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AvlBodyParts"/> class.
        /// </summary>
        public AvlBodyParts()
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
