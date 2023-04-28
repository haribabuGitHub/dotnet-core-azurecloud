// <copyright file="Document.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>
	/// Document Class.
	/// </summary>
	[XmlRoot(ElementName = "Document")]
	public class Document
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="Document"/> class.
        /// </summary>
        public Document()
        {
			GetPersonInvolvedList = new GetPersonInvolvedList();
        }

        /// <summary>
        /// Gets or sets the get person involved list.
        /// </summary>
        /// <value>
        /// The get person involved list.
        /// </value>
        [XmlElement(ElementName = "GetPersonInvolvedList")]
		public GetPersonInvolvedList GetPersonInvolvedList { get; set; }

        /// <summary>
        /// Gets or sets the page count.
        /// </summary>
        /// <value>
        /// The page count.
        /// </value>
        [XmlElement(ElementName = "PageCount")]
		public PageCount PageCount { get; set; }
	}
}
