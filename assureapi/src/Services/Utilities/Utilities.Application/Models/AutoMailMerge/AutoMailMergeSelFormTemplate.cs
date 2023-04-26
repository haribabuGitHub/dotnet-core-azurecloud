// <copyright file="AutoMailMergeSelFormTemplate.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// AutoMailMergeSelFormTemplate Class.
    /// </summary>
    [XmlRoot(ElementName = "AutoMailMergeSelFormTemplate")]
    public class AutoMailMergeSelFormTemplate
    {
        /// <summary>
        /// Gets or sets the selectedname.
        /// </summary>
        /// <value>
        /// The selectedname.
        /// </value>
        [XmlAttribute(AttributeName = "selectedname")]
        public string Selectedname { get; set; }

        /// <summary>
        /// Gets or sets the selectedid.
        /// </summary>
        /// <value>
        /// The selectedid.
        /// </value>
        [XmlAttribute(AttributeName = "selectedid")]
        public string Selectedid { get; set; }
    }
}
