// <copyright file="PageCount.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

    /// <summary>
    /// PageCount Class,
    /// </summary>
    [XmlRoot(ElementName = "PageCount")]
	public class PageCount
	{

        /// <summary>
        /// Gets or sets the page count.
        /// </summary>
        /// <value>
        /// The page count.
        /// </value>
        [XmlAttribute(AttributeName = "PageCount")]
		public int TotalPageCount { get; set; }
	}
}
