// <copyright file="AutoMailMergeNameList.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoMailMerge
{
	using System.Xml.Serialization;

	/// <summary>
	/// List Class.
	/// </summary>
	[XmlRoot(ElementName = "List")]
	public class AutoMailMergeNameList
	{

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoMailMergeNameList"/> class.
        /// </summary>
        public AutoMailMergeNameList()
        {
			AutoName = string.Empty;
			RowId = 0;
		}

        /// <summary>
        /// Gets or sets the name of the automatic.
        /// </summary>
        /// <value>
        /// The name of the automatic.
        /// </value>
        [XmlAttribute(AttributeName = "AutoName")]
		public string AutoName { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>
        /// The row identifier.
        /// </value>
        [XmlAttribute(AttributeName = "RowId")]
		public int RowId { get; set; }
	}
}
