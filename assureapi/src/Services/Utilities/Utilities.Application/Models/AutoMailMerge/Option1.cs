// <copyright file="Option1.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>Option.</summary>
	[XmlRoot(ElementName = "option")]
	public class Option1
	{

		/// <summary>Gets or sets the value.</summary>
		/// <value>The value.</value>
		[XmlAttribute(AttributeName = "value")]
		public int Value { get; set; }

		/// <summary>Gets or sets the text.</summary>
		/// <value>The text.</value>
		[XmlText]
		public string Text { get; set; }

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        public string Data { get; set; }
	}
}
