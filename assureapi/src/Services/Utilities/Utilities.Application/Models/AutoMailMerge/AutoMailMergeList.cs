// <copyright file="AutoMailMergeList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Collections.Generic;
	using System.Xml.Serialization;

    /// <summary>
    /// AutoMailMergeList Class.
    /// </summary>
	[XmlRoot(ElementName = "AutoMailMergeList")]
	public class AutoMailMergeList
	{
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeList"/> class.
        /// </summary>
        public AutoMailMergeList()
        {
			AutoMailMergeLists = new List<AutoMailMergeNameList>();
		}
        /// <summary>
        /// Gets or sets the automatic mail merge lists.
        /// </summary>
        /// <value>
        /// The automatic mail merge lists.
        /// </value>
        [XmlElement(ElementName = "List")]
		public List<AutoMailMergeNameList> AutoMailMergeLists { get; set; }

        /// <summary>
        /// Gets or sets Paging.
        /// </summary>
        [XmlElement(ElementName = "RowStart")]
        public int RowStart { get; set; }

        [XmlElement(ElementName = "RowEnd")]
        public int RowEnd { get; set; }

        [XmlElement(ElementName = "TotalRecords")]
        public int TotalRecords { get; set; }

        [XmlElement(ElementName = "PageSize")]
        public int PageSize { get; set; }

        [XmlElement(ElementName = "PageNumber")]
        public int PageNumber { get; set; }

        [XmlElement(ElementName = "TotalPages")]
        public int TotalPages { get; set; }

    }
}
