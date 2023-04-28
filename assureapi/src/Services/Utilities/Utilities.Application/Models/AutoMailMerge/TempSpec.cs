// <copyright file="TempSpec.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace Utilities.Application.Models.AutoMailMerge
{
    using System.Xml.Serialization;

    /// <summary>
    /// TempSpec Class.
    /// </summary>
    [XmlRoot(ElementName = "TempSpec")]
    public class TempSpec
    {

        /// <summary>
        /// Gets or sets the temporary spec filter level list.
        /// </summary>
        /// <value>
        /// The temporary spec filter level list.
        /// </value>
        [XmlElement(ElementName = "TempSpecFilterLevelList")]
        public string TempSpecFilterLevelList { get; set; }

        /// <summary>
        /// Gets or sets the temporary spec filter identifier list.
        /// </summary>
        /// <value>
        /// The temporary spec filter identifier list.
        /// </value>
        [XmlElement(ElementName = "TempSpecFilterIDList")]
        public string TempSpecFilterIDList { get; set; }

        /// <summary>
        /// Gets or sets the temporary spec filter name list.
        /// </summary>
        /// <value>
        /// The temporary spec filter name list.
        /// </value>
        [XmlElement(ElementName = "TempSpecFilterNameList")]
        public string TempSpecFilterNameList { get; set; }
    }
}
