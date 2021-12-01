// <copyright file="AvlBodyParts.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.Application.Models.AutoDiary
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// The AvlBodyParts Class.
    /// </summary>
    [XmlRoot(ElementName = "AvlBodyParts")]
    public class AvlBodyParts
    {
        /// <summary>
        /// Gets or sets list of options.
        /// </summary>
        [XmlElement(ElementName = "option")]
        public List<Option> Option { get; set; }
    }


}